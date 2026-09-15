using AphidLib.Core;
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
    }

    private void On_Load(orig_Load orig, Mod self)
    {
        if (_ignoredMods.Contains(self.Name))
        {
            orig.Invoke(self);
            return;
        }

        PrefabLoader.LoadPrefabs(self);
        Instance!.Logger.Info("Finished loading prefabs.");

        TemplateManagerContainer.LoadTemplates(self);
        Instance!.Logger.Info("Finished registering templates.");

        orig.Invoke(self);
    }

    public override void PostSetupContent()
    {
        TemplateManagerContainer.LoadTemplateInstances();

        Logger.Info("Initialization processes complete.");
        Logger.Info("Thank you for using Aphid!");
        Logger.Info("If you'd like to support the Aphid Project, please provide feedback either on Discord or GitHub!");
    }

    public override void Unload()
    {
        TemplateManagerContainer.Unload();
    }
}