using Hjson;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Terraria.ModLoader;

namespace AphidLib.Core;

public record struct Prefab
{
    public string Name { get; set; }

    public string Type { get; set; }

    public string LocalizationPath { get; set; }

    public string TexturePath { get; set; }

    public JsonObject ComponentData { get; set; }

    public Prefab()
    {
        Name = "";
        Type = "";
        LocalizationPath = "";
        TexturePath = "";
        ComponentData = [];
    }

    public Prefab(string name, string type, string localPath, string texturePath)
    {
        Name = name;
        Type = type;
        LocalizationPath = localPath;
        TexturePath = texturePath;
        ComponentData = [];
    }

    public Prefab(JsonObject data)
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
                    var joiningList = ParseArray(val);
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

    public static IEnumerable<Prefab> GetPrefabs(Mod mod, string typeName)
        => registry[mod].Where(x => x.Type.Equals(typeName, StringComparison.InvariantCultureIgnoreCase));

    public static List<Prefab> ParseArray(JsonObject data)
    {
        var arr = data.Qa();
        var list = new List<Prefab>();
        foreach (var item in arr)
        {
            var val = item.Qo();
            list.Add(new Prefab(val));
        }

        return list;
    }

    public static void Unload() => registry.Clear();
}