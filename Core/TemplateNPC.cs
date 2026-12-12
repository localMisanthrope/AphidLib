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
}

public sealed class NPCTemplateManager : InstanceManager<NPC>
{
    public override string TemplateTypeName => "NPC";

    public override bool AddInstance(NPC instance)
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

    public override NPC? GetInstance(string name)
    {
        return null;
    }

    public override NPC? GetInstance(uint ID)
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


            AddInstance(npc);
        }

        //Compensate for vanilla/other modded here.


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
            if (prefab.Properties.Qb("ModifiesExisting"))
            {
                //Add to list.
                continue;
            }

            mod.AddContent(new TemplateNPC(prefab));
            count++;
        }

        watch.Stop();
        AphidLib.Instance?.Logger.Info($"Finished loading {TemplateTypeName} templates for {mod.Name} ({count}); took {watch.Elapsed.TotalMilliseconds} ms");
    }
}