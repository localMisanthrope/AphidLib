using AphidLib.Core;
using Hjson;
using System;
using Terraria;

namespace AphidLib.Extensions;

internal static class ItemExtensions
{
    extension(Item item)
    {
        /// <summary>
        /// Attempts to locate the respective <see cref="ItemGlobal{T}"/> instance on the Item.
        /// <br/> Do not use this at load time, as <see cref="Item.Globals"/> is not yet populated.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="typeName"></param>
        /// <returns></returns>
        public IGlobalType? GetGlobal(string typeName)
        {
            foreach (var global in item!.Globals)
            {
                if (global is null || global.Name == "UnloadedGlobalItem")
                    continue;

                if (global is not IGlobalType result || result?.TypeName != typeName)
                    continue;

                return result;
            }

            AphidLib.Instance?.Logger.Warn($"Failed to locate ItemGlobal \"{typeName}\"; does not exist or name is malformed.");
            return null;
        }

        public bool TryGetGlobal(string typeName, out IGlobalType? instance)
        {
            instance = item.GetGlobal(typeName);
            return instance is not null;
        }

        public ItemTag? GetTag(string tag)
        {
            foreach (var global in item!.Globals)
            {
                if (global is null || global.Name == "UnloadedGlobalItem")
                    continue;

                if (global is not ItemTag type || type.TagName != tag)
                    continue;

                return type;
            }

            AphidLib.Instance?.Logger.Warn($"Failed to locate ItemTag with tagName \"{tag}\"; does not exist or name is malformed.");
            return null;
        }

        public bool TryGetTag(string tag, out ItemTag? instance)
        {
            instance = item.GetTag(tag);
            return instance is not null;
        }

        /// <summary>
        /// Attempts to add a component to the Item via its <see cref="JsonObject"/>, if its respective <see cref="ItemGlobal{T}"/> exists.
        /// <br/> Utilizes <see cref="ComponentSerializer{T}.FromJsonObject(JsonObject)"/> to convert.
        /// </summary>
        /// <param name="item"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryAdd(string name, JsonObject data)
        {
            if (!item.TryGetGlobal(name, out var result))
            {
                AphidLib.Instance?.Logger.Debug($"Failed to locate ItemGlobal for component \"{name}\".");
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
        public bool TryAdd<T>(T instance)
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

        public bool TryAssignTag(string tag)
        {
            if (!item.TryGetGlobalItem(out ItemTagContainer container))
                return false;

            if (item.HasTag(tag))
                return false;

            container.Add(item, tag);
            return true;
        }

        /// <summary>
        /// Attempts to get the data from this component, if it exists and is enabled.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        public bool TryGet<T>(out T? instance)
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
        public bool Has<T>()
            where T : struct
            => item.TryGetGlobalItem(out ItemGlobal<T> instance) && instance.Enabled;

        public bool HasTag(string tag)
            => item.TryGetTag(tag, out var instance) && instance!.tagSet[item.type];

        /// <summary>
        /// Checks if the Item has a particular component enabled and if the component meets specific conditions.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public bool HasWith<T>(Func<T, bool> predicate)
            where T : struct
            => item.TryGetGlobalItem(out ItemGlobal<T> instance) && instance.Enabled && predicate.Invoke(instance.Data);

        public void Remove<T>()
            where T : struct
        {
            if (!item.Has<T>())
                return;

            if (!item.TryGetGlobalItem(out ItemGlobal<T> result))
                return;

            result.Disable();
        }

        public void RemoveTag(string tag)
        {
            if (!item.TryGetGlobalItem(out ItemTagContainer container))
                return;

            if (!item.HasTag(tag))
                return;

            container.Remove(item, tag);
        }
    }
}