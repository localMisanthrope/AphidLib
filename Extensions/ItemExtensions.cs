using AphidLib.Core;
using Hjson;
using System;
using Terraria;

namespace AphidLib.Extensions;

internal static class ItemExtensions
{
    /// <summary>
    /// Attempts to locate the respective <see cref="ItemGlobal{T}"/> instance on the Item.
    /// <br/> Do not use this at load time, as <see cref="Item.Globals"/> is not yet populated.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="typeName"></param>
    /// <returns></returns>
    public static IGlobalType? GetGlobalByTypeName(this Item item, string typeName)
    {
        IGlobalType? instance = null;
        var list = item!.Globals;

        foreach (var global in list)
        {
            if (global is null || global.Name == "UnloadedGlobalItem")
                continue;

            if (global is not IGlobalType result || result?.TypeName != typeName)
                continue;

            instance = result;
        }

        return instance;
    }

    public static bool TryGetGlobalByTypeName(this Item item, string typeName, out IGlobalType? instance)
    {
        instance = null;
        var result = item.GetGlobalByTypeName(typeName);
        if (result is null)
            return false;

        instance = result;
        return true;
    }

    /// <summary>
    /// Attempts to add a component to the Item via its <see cref="JsonObject"/>, if its respective <see cref="ItemGlobal{T}"/> exists.
    /// <br/> Utilizes <see cref="ComponentSerializer{T}.FromJsonObject(JsonObject)"/> to convert.
    /// </summary>
    /// <param name="item"></param>
    /// <param name="data"></param>
    /// <returns></returns>
    public static bool TryAdd(this Item item, JsonObject data)
    {
        if (!item.TryGetGlobalByTypeName(data["Name"], out var result))
        {
            AphidLib.Instance?.Logger.Debug($"Failed to locate ItemGlobal for component {data["Name"]}.");
            return false;
        }

        if (result!.Enabled)
            return false;

        result!.Set(data);
        return true;
    }

    /// <summary>
    /// Attempts to add a component to the Item via a direct instance of <typeparamref name="T"/>, if its respective <see cref="ItemGlobal{T}"/> exists.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="item"></param>
    /// <param name="instance"></param>
    /// <returns></returns>
    public static bool TryAdd<T>(this Item item, T instance)
        where T : struct
    {
        if (item.Has<T>())
            return false;

        if (!item.TryGetGlobalItem(out ItemGlobal<T> result))
        {
            AphidLib.Instance?.Logger.Debug($"Failed to locate ItemGlobal for component {typeof(T).Name}.");
            return false;
        }

        result.Set(instance);
        return true;
    }

    /// <summary>
    /// Attempts to get the data from this component, if it exists and is enabled.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="item"></param>
    /// <param name="instance"></param>
    /// <returns></returns>
    public static bool TryGet<T>(this Item item, out T? instance)
        where T : struct
    {
        instance = null;

        if (!item.TryGetGlobalItem(out ItemGlobal<T> result) || !result.Enabled)
            return false;

        instance = result.Data;
        return false;
    }



    /// <summary>
    /// Checks if the Item has a particular component enabled.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="item"></param>
    /// <returns></returns>
    public static bool Has<T>(this Item item)
        where T : struct
        => item.TryGetGlobalItem(out ItemGlobal<T> instance) && instance.Enabled;

    /// <summary>
    /// Checks if the Item has a particular component enabled and if the component meets specific conditions.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="item"></param>
    /// <param name="predicate"></param>
    /// <returns></returns>
    public static bool HasWith<T>(this Item item, Func<T, bool> predicate)
        where T : struct
        => item.TryGetGlobalItem(out ItemGlobal<T> instance) && instance.Enabled && predicate.Invoke(instance.Data);

    public static void Remove<T>(this Item item)
        where T : struct
    {
        if (!item.Has<T>())
            return;

        if (!item.TryGetGlobalItem(out ItemGlobal<T> result))
            return;

        result.Disable();
    }
}