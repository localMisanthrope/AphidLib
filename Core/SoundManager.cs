using Hjson;
using System.Collections.Generic;
using System.Linq;
using Terraria.Audio;
using Terraria.ModLoader;

namespace AphidLib.Core;

public sealed class SoundManager //Rework this in the future to be automatic with using sound file extensions instead of requiring prefabs.
{
    private static readonly Dictionary<string, SoundStyle> _registry = [];

    public static bool TryGetStyle(string name, out SoundStyle? style)
    {
        style = null;
        if (!_registry.TryGetValue(name, out SoundStyle result))
            return false;

        style = result;
        return true;
    }

    public static void LoadSoundInstances(Mod mod)
    {
        uint count = 0;
        var list = PrefabManager.GetPrefabs(mod, "Sound");

        if (list is null || !list.Any())
            return;

        foreach (var prefab in list)
        {
            string? soundPath = prefab.Properties?.Qstr("SoundPath");
            if (soundPath is null || soundPath == string.Empty)
                continue;

            var style = new SoundStyle(soundPath);
            _registry.Add(prefab.Name, style);
            count++;
        }

        AphidLib.Instance?.Logger.Info($"Finished loading sounds for {mod.Name} ({count}).");
    }
}