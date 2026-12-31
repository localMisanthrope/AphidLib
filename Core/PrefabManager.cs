using Hjson;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Terraria.ModLoader;

namespace AphidLib.Core;

/// <summary>
/// The <see cref="Prefab"/> struct.
/// <br/>
/// Contains information relating to a template of a particular entity. (Item, NPC, etc.)
/// </summary>
public readonly struct Prefab
{
    /// <summary>The internal name of the Prefab.</summary>
    public readonly string Name;

    /// <summary>
    /// The internal properties of this prefab. Consists of load-time data, such as texture pathing and how the entity should load.
    /// </summary>
    public readonly JsonObject Properties;

    /// <summary>
    /// Identifying labels that allow this entity to be searchable in a group of shared tags.
    /// <br/> Will be null if the array does not exist on the prefab.
    /// </summary>
    public readonly string[]? Tags;

    /// <summary>
    /// All components that this entity consists of.
    /// <br/> Will be null if the object does not exist on the prefab.
    /// </summary>
    public readonly JsonObject? ComponentData;

    internal Prefab(string name, JsonObject properties, string[]? tags = null, JsonObject? componentData = null)
    {
        Name = name;
        Properties = properties;
        Tags = tags;
        ComponentData = componentData;
    }

    internal Prefab(JsonObject data)
    {
        Name = data.Qstr(nameof(Name));
        Properties = data.Qo(nameof(Properties));
        Tags = [.. data.Qa(nameof(Tags)).Select(x => x.Qstr())];
        ComponentData = data.Qo(nameof(ComponentData));
    }
}

public sealed class PrefabManager
{
    internal const string PREFAB_EXTENSION = ".apaf";

    private static readonly Dictionary<Mod, List<Prefab>> _registry = [];
    private static readonly Dictionary<string, List<Prefab>> _byTypeRegistry = [];

    internal static void LoadPrefabs(Mod mod)
    {
        var watch = Stopwatch.StartNew();
        int count = 0;
        var list = mod.GetFileNames().Where(x => x.EndsWith(PREFAB_EXTENSION, StringComparison.OrdinalIgnoreCase));

        if (!list.Any())
        {
            AphidLib.Instance?.Logger.Debug($"Mod {mod.Name} did not contain any prefabs. Skipping...");
            return;
        }

        var prefabList = new List<Prefab>();

        foreach (var file in list)
        {
            var val = HjsonValue.Parse(Encoding.UTF8.GetString(mod.GetFileBytes(file)));
            switch (val.JsonType)
            {
                case JsonType.Object:
                    var obj = new Prefab(val.Qo());
                    string? type = obj.Properties.Qstr("Type");
                    if (type is null)
                    {
                        AphidLib.Instance?.Logger.Warn("Prefab type is missing.");
                        break;
                    }
                    if (!_byTypeRegistry.ContainsKey(type))
                        _byTypeRegistry.Add(type, []);

                    _byTypeRegistry[type].Add(obj);
                    prefabList.Add(obj);
                    count++;
                    break;

                case JsonType.Array:
                    var joiningList = ParseArray(val.Qa());
                    prefabList.AddRange(joiningList);
                    count += joiningList.Count;
                    break;

                default:
                    AphidLib.Instance?.Logger.Warn($"Prefab's JsonType at \"{file}\" is an invalid type!");
                    continue;
            }
        }

        if (!_registry.TryAdd(mod, prefabList))
            return;

        watch.Stop();
        AphidLib.Instance?.Logger.Debug($"Successfully loaded prefabs from {mod.Name} ({count}); took {watch.Elapsed.TotalMilliseconds} ms");
    }

    /// <summary>
    /// Grabs a list of prefabs categorized by their type.
    /// </summary>
    /// <param name="typeName"></param>
    /// <returns></returns>
    public static IEnumerable<Prefab>? GetPrefabs(string typeName)
    {
        if (!_byTypeRegistry.TryGetValue(typeName, out var list))
            return null;

        return list;
    }

    /// <summary>
    /// Grabs a list of prefabs categorized by their mod and type.
    /// </summary>
    /// <param name="mod"></param>
    /// <param name="typeName"></param>
    /// <returns></returns>
    public static IEnumerable<Prefab>? GetPrefabs(Mod mod, string typeName)
    {
        if (!_registry.TryGetValue(mod, out var list))
            return null;

        return list.Where(x => x.Properties.Qstr("Type").Equals(typeName, StringComparison.InvariantCultureIgnoreCase));
    }

    internal static List<Prefab> ParseArray(JsonArray data)
    {
        var list = new List<Prefab>();
        foreach (var item in data)
        {
            var val = new Prefab(item.Qo());
            string? type = val.Properties.Qstr("Type");
            if (type is null)
            {
                AphidLib.Instance?.Logger.Warn("Prefab Type property not found.");
                continue;
            }
            if (!_byTypeRegistry.ContainsKey(type))
                _byTypeRegistry.Add(type, []);

            _byTypeRegistry[type].Add(val);
            list.Add(val);
        }

        return list;
    }

    internal static void Unload()
    {
        _registry.Clear();
        _byTypeRegistry.Clear();
    }
}