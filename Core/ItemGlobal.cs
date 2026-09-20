using AphidLib.Utils;
using Hjson;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace AphidLib.Core;

public interface IGlobalType
{
    bool Enabled { get; }
    string TypeName { get; }
    void Set(JsonObject data);
}

public abstract class ItemGlobal<T> : GlobalItem, IGlobalType, ILocalizedModType
    where T : struct
{
    public virtual string LocalizationCategory => Name;

    private T _data;
    public T Data => _data;

    public string TypeName => nameof(T);

    public bool Enabled { get; set; }

    public sealed override bool InstancePerEntity { get; } = true;

    public void Set(T instance)
    {
        _data = instance;
        Enabled = true;
    }

    public void Set(JsonObject data)
    {
        if (TagSerializer.TryGetSerializer(typeof(T), out TagSerializer? result))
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
        var instance = new T();
        actor?.Invoke(ref instance);
        _data = instance;
    }

    public void Disable()
    {
        _data = default;
        Enabled = false;
    }

    public sealed override void SaveData(Item item, TagCompound tag)
    {
        tag[nameof(_data)] = _data;
        tag[nameof(Enabled)] = Enabled;
    }

    public sealed override void LoadData(Item item, TagCompound tag)
    {
        _data = tag.Get<T>(nameof(_data));
        Enabled = tag.GetBool(nameof(Enabled));
    }
}