using Hjson;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Terraria.ModLoader;

namespace AphidLib.Core;

public readonly struct Prefab
{
    public readonly string Name;

    public readonly string Type;

    public readonly string LocalizationPath;

    public readonly string TexturePath;

    public readonly JsonObject ComponentData;

    internal Prefab(string name, string type, string localPath, string texturePath)
    {
        Name = name;
        Type = type;
        LocalizationPath = localPath;
        TexturePath = texturePath;
        ComponentData = [];
    }

    internal Prefab(JsonObject data)
    {
        Name = data.Qstr(nameof(Name));
        Type = data.Qstr(nameof(Type));
        LocalizationPath = data.Qstr(nameof(LocalizationPath));
        TexturePath = data.Qstr(nameof(TexturePath));
        ComponentData = data.Qo(nameof(ComponentData));
    }
}

public sealed class PrefabLoader
{
    public const string PREFAB_EXTENSION = ".aphidprefab";

    public static readonly Dictionary<Mod, List<Prefab>> registry = [];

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
            var val = HjsonValue.Parse(Encoding.UTF8.GetString(mod.GetFileBytes(file))).Qo();
            switch (val.JsonType)
            {
                case JsonType.Object:
                    prefabList.Add(new Prefab(val));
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

        if (!registry.TryAdd(mod, prefabList))
            return;

        watch.Stop();
        AphidLib.Instance?.Logger.Debug($"Successfully loaded prefabs from {mod.Name} ({count}); took {watch.Elapsed.TotalMilliseconds} ms");
    }

    public static IEnumerable<Prefab>? GetPrefabs(Mod mod, string typeName)
    {
        if (!registry.TryGetValue(mod, out var list))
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

    public static void Unload() => registry.Clear();
}