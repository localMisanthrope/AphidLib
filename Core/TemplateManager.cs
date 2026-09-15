using AphidLib.Utils;
using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader;

namespace AphidLib.Core;

public interface ITemplateManager
{
    string TypeName { get; }
    void RegisterInstances();
    void LoadTemplates(Mod mod);
}

public abstract class TemplateManager<T> : ITemplateManager, ILoadable
    where T : notnull, ILoadable
{
    //internal Dictionary<string, List<Prefab>> variantRegistry;

    internal SparseSet<T> instanceRegistry;

    public uint Type { get; set; }

    public virtual string TypeName => typeof(T).Name;

    public virtual bool TryGetInstance(uint type, out T? instance) 
        => instanceRegistry.TryGet(type, out instance);

    public abstract void RegisterInstances();

    public abstract void LoadTemplates(Mod mod);

    public void Load(Mod mod)
    {
        Type = TemplateManagerContainer.Register(this);
        instanceRegistry = [];
    }

    public void Unload()
    {
        instanceRegistry.Clear();
    }
}

public sealed class TemplateManagerContainer
{
    private static readonly List<ITemplateManager> _registry = [];

    public static uint Count => (uint)_registry.Count;

    public static uint Register(ITemplateManager instance)
    {
        uint count = Count;
        _registry.Add(instance);
        return count;
    }

    public static bool TryGetInstance<T>(out TemplateManager<T>? instance)
        where T : notnull, ILoadable
    {
        instance = null;
        var result = _registry.FirstOrDefault(x => x.TypeName == typeof(T).Name);
        if (result is null)
        {
            AphidLib.Instance!.Logger.Warn($"Failed to locate TemplateManager for type \"{typeof(T)}\"; missing or does not exist!");
            return false;
        }

        instance = (TemplateManager<T>)result;
        return instance is not null;
    }

    public static bool TryGetInstance(string typeName, out ITemplateManager? instance)
    {
        instance = null;
        var result = _registry.FirstOrDefault(x => x.TypeName == typeName);
        if (result is null)
        {
            AphidLib.Instance!.Logger.Warn($"Failed to locate TemplateManager for type name \"{typeName}\"; missing or improper spelling!");
            return false;
        }

        instance = result;
        return true;
    }

    internal static void LoadTemplateInstances()
    {
        _registry.ForEach(x => x.RegisterInstances());
    }

    internal static void LoadTemplates(Mod mod)
    {
        _registry.ForEach(x => x.LoadTemplates(mod));
    }

    public static void Unload() => _registry.Clear();
}