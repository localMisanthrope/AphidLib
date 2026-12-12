using Hjson;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Terraria.ModLoader;

namespace AphidLib.Core;

//To-Do:
//- Add variant support for vanilla items (?).

/// <summary>
/// The <see cref="Prefab"/> struct.
/// <br/>
/// Contains information relating to a template of a particular entity. (Item, NPC, etc.)
/// </summary>
public readonly struct Prefab
{
    /// <summary>The internal name of the Prefab.</summary>
    public readonly string Name;

    public readonly JsonObject Properties;

    public readonly string[]? Tags;

    public readonly JsonArray ComponentData;

    internal Prefab(string name, JsonObject properties, string[] tags, JsonArray componentData)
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
        ComponentData = data.Qa(nameof(ComponentData));
    }
}

public sealed class PrefabLoader
{
    public const string PREFAB_EXTENSION = ".apaf";

    private static readonly Dictionary<Mod, List<Prefab>> _registry = [];

    public static void LoadPrefabs(Mod mod)
    {
        var watch = Stopwatch.StartNew();
        int count = 0;
        var list = mod.GetFileNames().Where(x => x.EndsWith(PREFAB_EXTENSION));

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
                    if (obj.Properties.Qstr("Type") is null)
                    {
                        AphidLib.Instance?.Logger.Warn("Prefab type is missing.");
                        break;
                    }

                    prefabList.Add(obj);
                    count++;
                    break;

                case JsonType.Array:
                    var joiningList = ParseArray(val.Qa());
                    prefabList.AddRange(joiningList);
                    count += joiningList.Count;
                    break;

                default:
                    AphidLib.Instance?.Logger.Warn($"Prefab at \"{file}\" is an invalid type!");
                    continue;
            }
        }

        if (!_registry.TryAdd(mod, prefabList))
            return;

        watch.Stop();
        AphidLib.Instance?.Logger.Debug($"Successfully loaded prefabs from {mod.Name} ({count}); took {watch.Elapsed.TotalMilliseconds} ms");
    }

    public static IEnumerable<Prefab>? GetPrefabs(Mod mod, string typeName)
    {
        if (!_registry.TryGetValue(mod, out var list))
            return null;

        return list.Where(x => x.Properties.Qstr("Type").Equals(typeName, StringComparison.InvariantCultureIgnoreCase));
    }

    public static List<Prefab> ParseArray(JsonArray data)
    {
        var list = new List<Prefab>();
        foreach (var item in data)
        {
            var val = new Prefab(item.Qo());
            if (val.Properties.Qstr("Type") is null)
            {
                AphidLib.Instance?.Logger.Warn("Prefab Type property not found.");
                continue;
            }

            list.Add(val);
        }

        return list;
    }

    public static void Unload() => _registry.Clear();
}