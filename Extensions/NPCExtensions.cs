using AphidLib.Core;
using Hjson;
using System;
using Terraria;

namespace AphidLib.Extensions;

public static class NPCExtensions
{
    public static IGlobalType? GetGlobal(this NPC npc, string typeName)
    {
        IGlobalType? instance = null;
        var list = npc!.Globals;

        foreach (var global in list)
        {
            if (global is null || global.Name == "UnloadedGlobalNPC")
                continue;

            if (global is not IGlobalType result || result?.TypeName != typeName)
                continue;

            instance = result;
        }

        return instance;
    }

    public static bool TryGetGlobal(this NPC npc, string typeName, out IGlobalType? instance)
    {
        instance = null;
        var result = npc.GetGlobal(typeName);
        if (result is null)
            return false;

        instance = result;
        return true;
    }

    /// <summary>
    /// Attempts to add a component to the NPC via its <see cref="JsonObject"/>, if its respective <see cref="NPCGlobal{T}"/> exists.
    /// <br/> Utilizes <see cref="ComponentSerializer{T}.FromJsonObject(JsonObject)"/> to convert.
    /// </summary>
    /// <param name="npc"></param>
    /// <param name="data"></param>
    /// <returns></returns>
    public static bool TryAdd(this NPC npc, JsonObject data)
    {
        if (!npc.TryGetGlobal(data["Name"], out var result))
        {
            AphidLib.Instance?.Logger.Debug($"Failed to locate NPCGlobal for component {data["Name"]}.");
            return false;
        }

        if (result!.Enabled)
            return false;

        result!.Set(data);
        return true;
    }

    /// <summary>
    /// Attempts to add a component to the NPC via a direct instance of <typeparamref name="T"/>, if its respective <see cref="NPCGlobal{T}"/> exists.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="npc"></param>
    /// <param name="instance"></param>
    /// <returns></returns>
    public static bool TryAdd<T>(this NPC npc, T instance)
        where T : struct
    {
        if (npc.Has<T>())
            return false;

        if (!npc.TryGetGlobalNPC(out NPCGlobal<T> result))
        {
            AphidLib.Instance?.Logger.Debug($"Failed to locate NPCGlobal for component {typeof(T).Name}.");
            return false;
        }

        result.Set(instance);
        return true;
    }

    /// <summary>
    /// Attempts to get the data from this component, if it exists and is enabled.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="npc"></param>
    /// <param name="instance"></param>
    /// <returns></returns>
    public static bool TryGet<T>(this NPC npc, out T? instance)
        where T : struct
    {
        instance = null;

        if (!npc.TryGetGlobalNPC(out NPCGlobal<T> result) || !result.Enabled)
            return false;

        instance = result.Data;
        return false;
    }

    /// <summary>
    /// Checks if the NPC has a particular component enabled.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="npc"></param>
    /// <returns></returns>
    public static bool Has<T>(this NPC npc)
        where T : struct
        => npc.TryGetGlobalNPC(out NPCGlobal<T> instance) && instance.Enabled;

    /// <summary>
    /// Checks if the NPC has a particular component enabled and if the component meets specific conditions.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="npc"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static bool HasWith<T>(this NPC npc, Func<T, bool> predicate)
        where T : struct
        => npc.TryGetGlobalNPC(out NPCGlobal<T> instance) && instance.Enabled && predicate.Invoke(instance.Data);

    public static void Remove<T>(this NPC npc)
        where T : struct
    {
        if (!npc.Has<T>())
            return;

        if (!npc.TryGetGlobalNPC(out NPCGlobal<T> result))
            return;

        result.Disable();
    }
}