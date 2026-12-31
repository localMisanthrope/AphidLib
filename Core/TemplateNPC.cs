using AphidLib.Extensions;
using AphidLib.Helpers;
using Hjson;
using System.Diagnostics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AphidLib.Core;

[Autoload(false)]
public sealed class TemplateNPC(Prefab prefab) : ModNPC
{
    [CloneByReference]
    public Prefab Data => prefab;

    protected sealed override bool CloneNewInstances => true;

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
                if (!NPC.TryAssignTag(tag))
                    continue;

        ComponentInstancing:
            JsonObject? arr = prefab.ComponentData;
            if (arr is null || arr.Count <= 0)
                return;

            foreach (var val in arr)
                if (!NPC.TryAdd(val.Key, val.Value.Qo()))
                    continue;
        }

        base.SetDefaults();
    }
}

public sealed class NPCTemplateManager : InstanceManager<NPC>
{
    public override string TemplateTypeName => "NPC";

    public override bool Add(NPC instance)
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

    public override NPC? Get(string name)
    {
        return null;
    }

    public override NPC? Get(uint ID)
    {
        return null;
    }

    public override void LoadInstances()
    {
        foreach (var template in ModContent.GetContent<TemplateNPC>())
        {
            if (!NPCID.Search.TryGetId($"{template.Mod.Name}/{template.Name}", out var ID))
                continue;

            var npc = new NPC();
            npc.SetDefaults(ID);


            Add(npc);
        }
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
            mod.AddContent(new TemplateNPC(prefab));
            count++;
        }

        watch.Stop();
        AphidLib.Instance?.Logger.Info($"Finished loading {TemplateTypeName} templates for {mod.Name} ({count}); took {watch.Elapsed.TotalMilliseconds} ms");
    }
}