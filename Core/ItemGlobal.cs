using AphidLib.Extensions;
using AphidLib.Utils;
using Hjson;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace AphidLib.Core;

public abstract class ItemGlobal<T> : GlobalItem, IGlobalType, ILocalizedModType
    where T : struct
{
    public string LocalizationCategory => "ItemGlobals";

    private T _data;
    /// <summary>
    /// The data component stored on this Global.
    /// <br/> To modify the data, use <see cref="Modify(RefAction{T}?)"/> (preferred) or <see cref="Set(T)"/>.
    /// </summary>
    public T Data => _data;

    public string TypeName => typeof(T).Name;

    public bool Enabled { get; set; }

    public sealed override bool InstancePerEntity { get; } = true;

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

    public override GlobalItem Clone(Item? from, Item to)
    {
        var clone = (ItemGlobal<T>)MemberwiseClone();
        var other = from!.GetGlobalItem(this);
        if (other.Enabled)
            clone.Set(other.Data);

        return clone;
    }

    public sealed override void SaveData(Item item, TagCompound tag)
    {
        tag[nameof(Enabled)] = Enabled;
        tag[nameof(_data)] = _data;
    }

    public sealed override void LoadData(Item item, TagCompound tag)
    {
        Enabled = tag.GetBool(nameof(Enabled));
        _data = tag.Get<T>(nameof(_data));
    }
}

internal sealed class ItemTagContainer : GlobalItem
{
    public override bool InstancePerEntity { get; } = true;

    internal List<string> container = [];

    public void Add(Item item, string tag)
    {
        var instance = item.GetTag(tag);
        container.Add(tag);
        instance?.tagSet[item.type] = true;
        instance?.OnAssign(item);
    }

    public void Remove(Item item, string tag)
    {
        var instance = item.GetTag(tag);
        container.Remove(tag);
        instance?.OnRemove(item);
        instance?.tagSet[item.type] = false;
    }

    public override void SaveData(Item item, TagCompound tag)
        => tag[nameof(container)] = container.ToArray();

    public override void LoadData(Item item, TagCompound tag)
    {
        container = [.. tag.Get<string[]>(nameof(container))];
        foreach (var name in container)
            Add(item, name);
    }

    public override void Unload()
        => container = null;
}

public abstract class ItemTag : GlobalItem, ILocalizedModType
{
    public string LocalizationCategory => "ItemTags";

    public sealed override bool InstancePerEntity { get; } = false;

    internal bool[] tagSet = [];

    public virtual string TagName => Name;

    public virtual void OnAssign(Item item) { }

    public virtual void OnRemove(Item item) { }

    public override void SetStaticDefaults()
        => tagSet = ItemID.Sets.Factory.CreateBoolSet();

    public override void Unload()
        => tagSet = null;
}