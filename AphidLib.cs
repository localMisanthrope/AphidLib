using AphidLib.Core;
using MonoMod.Cil;
using System;
using System.Linq;
using System.Reflection;
using Terraria.ModLoader;

namespace AphidLib;

public class AphidLib : Mod
{
    private readonly string[] _ignoredMods = ["ModLoader", "AphidLib"];

    private delegate void orig_Load(Mod self);

    private static AphidLib? _instance;
    public static AphidLib? Instance => _instance ?? throw new NullReferenceException("Aphid instance has not yet been set.");

    private static bool _isLoading;
    /// <summary>
    /// Whether or not Aphid is currently loading.
    /// <br/> Content instances should not be accessed unless this is false.
    /// </summary>
    public static bool IsLoading => _isLoading;

    public AphidLib() 
    {
        _instance = this;
        _isLoading = true;
        MonoModHooks.Add(typeof(Mod).GetMethod(nameof(Load), BindingFlags.Public | BindingFlags.Instance), On_Load);
        MonoModHooks.Modify(typeof(ModContent).GetMethod("Load", BindingFlags.NonPublic | BindingFlags.Static), ModContentLoad_IL);
    }

    private void On_Load(orig_Load orig, Mod self) //Removing reflection (outside of the detour) was the best decision I ever made.
    {
        if (_ignoredMods.Contains(self.Name))
        {
            orig.Invoke(self);
            return;
        }

        PrefabManager.LoadPrefabs(self);

        foreach (var manager in InstanceManagerLoader.GetValues())
            manager?.LoadTemplates(self);

        orig.Invoke(self);
    }

    private void ModContentLoad_IL(ILContext context) //IL here to load instances after all content is finalized.
    {
        var methodInfo = typeof(LocalizationLoader).GetMethod("FinishSetup", BindingFlags.NonPublic | BindingFlags.Static);
        if (methodInfo is null)
            return;

        try
        {
            ILCursor cursor = new(context);

            cursor.GotoNext(MoveType.After, x => x.MatchCall(methodInfo));
            cursor.EmitDelegate(() =>
            {
                _isLoading = false;

                foreach (var manager in InstanceManagerLoader.GetValues())
                    manager?.LoadInstances();

                
            });
        } catch (Exception)
        {
            MonoModHooks.DumpIL(Instance, context);
        }
    }

    public override void Unload()
    {
        PrefabManager.Unload();
        InstanceManagerLoader.Unload();
    }
}