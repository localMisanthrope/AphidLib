using AphidLib.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader;

namespace AphidLib.Core;

public interface IManager
{
    string TemplateTypeName { get; }

    Type InstanceType { get; }

    void LoadInstances();

    void LoadTemplates(Mod mod);
}

public abstract class InstanceManager<T> : IManager, ILoadable
    where T : notnull
{
    public uint Type;

    /// <summary>
    /// The name used to identify this item's template type. 
    /// <br/> Primarily used so <see cref="Prefab"/>s can map and load their respective templates / instances.
    /// </summary>
    public virtual string TemplateTypeName => typeof(T).Name;

    public Type InstanceType => typeof(T);

    /// <summary>
    /// The container for all the manager's registered instances of type <see cref="T"/>.
    /// </summary>
    public SparseSet<T> instances;

    internal readonly Dictionary<string, uint> nameToID = [];

    public uint Count => instances.Count;

    public abstract bool Add(T instance);

    public bool Has(string name)
    {
        if (nameToID.TryGetValue(name, out var ID))
            return false;

        return Has(ID);
    }

    public bool Has(uint ID)
        => ID < 0 && instances.Has(ID);

    public abstract T? Get(string name);

    public abstract T? Get(uint ID);

    public abstract void LoadInstances();

    public abstract void LoadTemplates(Mod mod);

    public virtual void Load(Mod mod)
    {
        instances = new(100);
        Type = InstanceManagerLoader.Add(this);
    }

    public virtual void Unload()
    {
        nameToID.Clear();
        instances.Clear();
    }
}

public sealed class InstanceManagerLoader
{
    private static readonly IDictionary<string, IManager> _registry = new Dictionary<string, IManager>();

    public static uint Count => (uint)_registry.Count;

    public static uint Add(IManager instance)
    {
        uint count = Count;
        _registry.Add(instance.TemplateTypeName, instance);
        return count;
    }

    public static bool Get(string templateTypeName, out IManager? instance)
        => _registry.TryGetValue(templateTypeName, out instance);

    public static bool Get(Type type, out IManager? result)
    {
        result = _registry.FirstOrDefault(x => x.Value.InstanceType == type).Value;
        return result != null;
    }

    public static bool Get<T>(out InstanceManager<T>? result)
        where T : notnull
    {
        result = null;
        if (!Get(typeof(T), out var manager) || manager is null)
        {
            return false;
        }

        result = (InstanceManager<T>)manager;
        return true;
    }

    public static bool Get<T>(out T? result)
        where T : IManager
    {
        result = (T)_registry.FirstOrDefault(x => x.Value.GetType() == typeof(T)).Value;
        return result != null;
    }

    public static ICollection<IManager> GetValues()
        => _registry.Values;

    public static void Unload()
        => _registry.Clear();
}