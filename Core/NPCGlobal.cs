using AphidLib.Extensions;
using AphidLib.Utils;
using Hjson;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace AphidLib.Core;

public abstract class NPCGlobal<T> : GlobalNPC, IGlobalType
    where T : struct
{
    public string LocalizationCategory => Name;

    private T _data;
    public T Data => _data;

    public string TypeName => typeof(T).Name;

    public bool Enabled { get; set; }

    public sealed override bool InstancePerEntity => true;

    public void Set(T instance)
    {
        _data = instance;
        Enabled = true;
    }

    public void Set(JsonObject data)
    {
        if (!TagSerializer.TryGetSerializer(typeof(T), out TagSerializer? result))
        {
            AphidLib.Instance!.Logger.Warn($"Failed to locate ComponentSerializer for type \"{typeof(T)}\"");
            return;
        }

        var serializer = (ComponentSerializer<T>)result!;
        T instance = serializer.FromJsonObject(data);
        _data = instance;
        Enabled = true;
    }

    public void Modify(RefAction<T>? actor = null)
    {
        var instance = _data;
        actor?.Invoke(ref instance);
        _data = instance;
    }

    public void Disable()
    {
        _data = default;
        Enabled = false;
    }

    public override GlobalNPC Clone(NPC? from, NPC to)
    {
        var clone = (NPCGlobal<T>)MemberwiseClone();
        var other = from!.GetGlobalNPC(this);
        if (other.Enabled)
            clone.Set(other.Data);

        return clone;
    }

    public sealed override void SaveData(NPC npc, TagCompound tag)
    {
        tag[nameof(_data)] = _data;
        tag[nameof(Enabled)] = Enabled;
    }

    public sealed override void LoadData(NPC npc, TagCompound tag)
    {
        _data = tag.Get<T>(nameof(_data));
        Enabled = tag.GetBool(nameof(Enabled));
    }
}

public sealed class NPCTagContainer : GlobalNPC
{
    internal List<string> container = [];

    public void Add(NPC npc, string tag)
    {
        var instance = npc.GetTag(tag);
        container.Add(tag);
        instance?.tagSet[npc.type] = true;
        instance?.OnAssign(npc);
    }

    public void Remove(NPC npc, string tag)
    {
        var instance = npc.GetTag(tag);
        instance?.OnRemove(npc);
        instance?.tagSet[npc.type] = true;
        container.Remove(tag);
    }

    public override void SaveData(NPC npc, TagCompound tag)
         => tag[nameof(container)] = container.ToArray();

    public override void LoadData(NPC npc, TagCompound tag)
    {
        container = [.. tag.Get<string[]>(nameof(container))];
        foreach (var name in container)
            Add(npc, name);
    }

    public override void Unload()
        => container = null;
}

public abstract class NPCTag : GlobalNPC, ILocalizedModType
{
    public string LocalizationCategory => "NPCTags";

    internal bool[] tagSet = [];

    public virtual string TagName => Name;

    public sealed override bool InstancePerEntity { get; } = false;

    public virtual void OnAssign(NPC npc) { }

    public virtual void OnRemove(NPC npc) { }

    public override void SetStaticDefaults()
        => tagSet = NPCID.Sets.Factory.CreateBoolSet();

    public override void Unload()
        => tagSet = null;
}