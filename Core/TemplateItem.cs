using AphidLib.Extensions;
using AphidLib.Helpers;
using Hjson;
using System.Diagnostics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AphidLib.Core;

[Autoload(false)]
public sealed class TemplateItem(Prefab prefab) : ModItem
{
    [CloneByReference]
    public Prefab Data => prefab;

    protected override bool CloneNewInstances => true;

    public override string LocalizationCategory => prefab.Properties.Qstr(nameof(LocalizationCategory));

    public override string Name => prefab.Name;

    public override string Texture => ResourceHelpers.ResolveTexturePath(Mod, prefab.Properties.Qstr(nameof(Texture)));

    public void QuickInit()
    {
        foreach (var component in Data.ComponentData)
        {
            var componentObject = component.Qo();
            if (!Item.TryAdd(componentObject))
                continue;
        }
    }
}

public sealed class TemplateItemManager : InstanceManager<Item>
{
    public override string TemplateTypeName => "Item";

    public override void LoadInstances()
    {
        foreach (var result in ModContent.GetContent<TemplateItem>())
        {
            if (!ItemID.Search.TryGetId($"{result.Mod.Name}/{result.Name}", out var ID))
                continue;

            var item = new Item(ID);
            (item.ModItem as TemplateItem)!.QuickInit();
            AddInstance(item);
        }

        //Add vanilla/modded modification compensation.
    }

    public override bool AddInstance(Item instance)
    {
        uint next = Count;
        nameToID.Add(ItemID.Search.GetName(instance.type), next);

        if (!instances.Add(next, instance))
        {
            AphidLib.Instance!.Logger.Warn($"Failed to add instance {instance} ID {next}; {next} already present in container ({instances.Get(next)})");
            return false;
        }

        return true;
    }

    public override Item? GetInstance(uint ID)
        => instances.TryGet(ID, out var result) ? result.Clone() : null;

    public override Item? GetInstance(string name)
    {
        if (!nameToID.TryGetValue(name, out var ID))
            return null;

        return GetInstance(ID);
    }

    public override void LoadTemplates(Mod mod)
    {
        var count = 0;
        var watch = Stopwatch.StartNew();
        var list = PrefabLoader.GetPrefabs(mod, TemplateTypeName);
        if (list is null)
            return;

        foreach (var prefab in list)
        {


            mod.AddContent(new TemplateItem(prefab));
            count++;
        }

        watch.Stop();
        AphidLib.Instance?.Logger.Info($"Finished loading {TemplateTypeName} templates for {mod.Name} ({count}); took {watch.Elapsed.TotalMilliseconds} ms");
    }
}