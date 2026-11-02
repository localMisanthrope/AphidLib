using Hjson;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Terraria.GameInput;
using Terraria.ModLoader;

namespace AphidLib.Core;

//To-Do:
//- Add variant support for vanilla items.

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
    /// The Type this Prefab loads into.
    /// <br/> Should match in casing to the specified type's TemplateLoader.
    /// </summary>
    public readonly string Type;

    /// <summary>
    /// The base key for any relevant localization files.
    /// <br/> Key should follow the format "EntityType.Category".
    /// </summary>
    public readonly string LocalizationPath;

    /// <summary>
    /// The path to this entity's base texture.
    /// <br/> Paths should follow the format "ModName/SomeDir/TextureName".
    /// <br/> For Items, this texture is set to the <see cref="ModItem.Texture"/> property.
    /// </summary>
    public readonly string TexturePath;

    public readonly string[] Tags;

    public readonly JsonArray ComponentData;

    internal Prefab(string name, string type, string localPath, string texturePath, string[] tags, JsonArray componentData)
    {
        Name = name;
        Type = type;
        LocalizationPath = localPath;
        TexturePath = texturePath;
        Tags = tags;
        ComponentData = componentData;
    }

    internal Prefab(JsonObject data)
    {
        Name = data.Qstr(nameof(Name));
        Type = data.Qstr(nameof(Type));
        LocalizationPath = data.Qstr(nameof(LocalizationPath));
        TexturePath = data.Qstr(nameof(TexturePath));
        var arr = data.Qa(nameof(Tags));
        if (arr is not null)
            Tags = arr.Count == 0 ? [] : [.. data.Qa(nameof(Tags)).Select(x => x.Qstr())];

        ComponentData = data.Qa(nameof(ComponentData));
    }
}

public sealed class PrefabLoader
{
    public const string PREFAB_EXTENSION = ".aphidprefab";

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
                    prefabList.Add(new Prefab(val.Qo()));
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

        return list.Where(x => x.Type.Equals(typeName, StringComparison.InvariantCultureIgnoreCase));
    }

    public static List<Prefab> ParseArray(JsonArray data)
    {
        var list = new List<Prefab>();
        foreach (var item in data)
        {
            var val = item.Qo();
            list.Add(new Prefab(val));
        }

        return list;
    }

    public static void Unload() => _registry.Clear();
}