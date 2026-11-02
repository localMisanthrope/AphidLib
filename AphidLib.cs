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

    public AphidLib() 
    {
        _instance = this;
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

        PrefabLoader.LoadPrefabs(self);

        if (InstanceManagerLoader.Get(out TemplateItemManager? itemManager))
            itemManager!.LoadTemplates(self);

        orig.Invoke(self);
    }

    private void ModContentLoad_IL(ILContext context)
    {
        try
        {
            ILCursor cursor = new(context);

            var methodInfo = typeof(LocalizationLoader).GetMethod("FinishSetup", BindingFlags.NonPublic | BindingFlags.Static);
            if (methodInfo is null)
                return;

            cursor.GotoNext(MoveType.After, x => x.MatchCall(methodInfo));
            cursor.EmitDelegate(() =>
            {
                if (InstanceManagerLoader.Get(out TemplateItemManager? result))
                    result?.LoadItemInstances();
            });
        }
        catch (Exception)
        {
            MonoModHooks.DumpIL(Instance, context);
        }
    }

    public override void Unload()
    {
        PrefabLoader.Unload();
        InstanceManagerLoader.Unload();
    }
}