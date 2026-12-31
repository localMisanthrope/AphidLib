using AphidLib.Extensions;
using AphidLib.Helpers;
using Hjson;
using System.Collections.Generic;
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

    public override void SetDefaults()
    {
        if (!AphidLib.IsLoading)
        {
            var tags = prefab.Tags;
            if (tags is null || tags.Length == 0)
                goto ComponentInstancing;

            foreach (var tag in tags)
                if (Item.TryAssignTag(tag))
                    continue;

        ComponentInstancing:
            JsonObject? arr = prefab.ComponentData;
            if (arr is null || arr.Count <= 0)
                return;

            foreach (var val in arr)
                if (!Item.TryAdd(val.Key, val.Value.Qo()))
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
            Add(item);
        }
    }

    public override bool Add(Item instance)
    {
        uint ID = (uint)instance.type;
        nameToID.Add(ItemID.Search.GetName(instance.type), ID);

        if (!instances.Add(ID, instance))
        {
            AphidLib.Instance!.Logger.Warn($"Failed to add instance {instance} ID {ID}; {ID} already present in container ({instances.Get(ID)})");
            return false;
        }

        return true;
    }

    public override Item? Get(uint ID)
        => instances.TryGet(ID, out var result) ? result.Clone() : null;

    public override Item? Get(string name)
    {
        if (!nameToID.TryGetValue(name, out var ID))
            return null;

        return Get(ID);
    }

    public override void LoadTemplates(Mod mod)
    {
        var count = 0;
        var watch = Stopwatch.StartNew();
        var list = PrefabManager.GetPrefabs(mod, TemplateTypeName);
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