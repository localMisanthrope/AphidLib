using AphidLib.Core;
using Hjson;
using System;
using Terraria;

namespace AphidLib.Extensions;

internal static class ItemExtensions
{
    public static bool TrytGetInstance(this Item item, out Item? result)
    {
        result = null;

        if (item.ModItem is not TemplateItem template)
            return false;

        if (!TemplateManagerContainer.TryGetInstance<TemplateItem>(out var instance))
            return false;

        if (instance is not ItemTemplateManager manager)
            return false;

        if (!manager.TryGetItemClone(template.TemplateType, out result))
            return false;

        return true;
    }

    public static IGlobalType? GetGlobalByTypeName(this Item item, string typeName)
    {
        IGlobalType? instance = null;

        foreach (var global in item.Globals)
        {
            if (global is not IGlobalType result)
                continue;

            if (result.TypeName != typeName)
                continue;

            instance = result;
            break;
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

    public static bool TryAdd(this Item item, JsonObject data)
    {
        if (!item.TryGetGlobalByTypeName(data["Name"], out var result))
            return false;

        result!.Set(data);
        return true;
    }

    public static bool TryAdd<T>(this Item item, T instance)
        where T : struct
    {
        if (!item.TryGetGlobalItem(out ItemGlobal<T> result))
            return false;

        result.Set(instance);
        return true;
    }

    public static bool TryGet<T>(this Item item, out T? instance)
        where T : struct
    {
        instance = null;

        if (!item.TryGetGlobalItem(out ItemGlobal<T> result) || !result.Enabled)
            return false;

        instance = result.Data;
        return false;
    }

    public static bool Has<T>(this Item item)
        where T : struct
        => item.TryGetGlobalItem(out ItemGlobal<T> instance) && instance.Enabled;

    public static bool HasWith<T>(this Item item, Func<T, bool> predicate)
        where T : struct
        => item.TryGetGlobalItem(out ItemGlobal<T> instance) && instance.Enabled && predicate.Invoke(instance.Data);

    public static void Remove<T>(this Item item)
        where T : struct
    {
        if (!item.TryGetGlobalItem(out ItemGlobal<T> result))
            return;

        result.Disable();
    }
}