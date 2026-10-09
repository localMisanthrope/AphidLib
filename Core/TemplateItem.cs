using AphidLib.Extensions;
using AphidLib.Helpers;
using Hjson;
using System.Diagnostics;
using Terraria;
using Terraria.ModLoader;

namespace AphidLib.Core;

[Autoload(false)]
public sealed class TemplateItem(Prefab prefab) : ModItem
{
    [CloneByReference]
    public Prefab PrefabData => prefab;

    protected override bool CloneNewInstances => true;

    public override string LocalizationCategory => prefab.LocalizationPath;

    public override string Name => prefab.Name;

    public override string Texture => ResourceHelpers.ResolveTexturePath(Mod, prefab.TexturePath);

    public void QuickInit(int stack = 1)
    {
        Item.stack = stack;
        foreach (var component in PrefabData.ComponentData)
        {
            var componentObject = component.Qo();
            if (!Item.TryAdd(componentObject))
                continue;
        }
    }
}

public sealed class TemplateItemLoader
{
    public static string typeName = "Item";

    public static void LoadTemplates(Mod mod)
    {
        var count = 0;
        var watch = Stopwatch.StartNew();
        var list = PrefabLoader.GetPrefabs(mod, typeName);
        if (list is null)
            return;

         foreach (var prefab in list)
        {
            mod.AddContent(new TemplateItem(prefab));
            count++;
        }

        watch.Stop();
        AphidLib.Instance?.Logger.Info($"Finished loading templates for {mod.Name} ({count}); took {watch.Elapsed.TotalMilliseconds} ms");
    }
}