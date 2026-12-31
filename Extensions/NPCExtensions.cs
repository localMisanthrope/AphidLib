using AphidLib.Core;
using Hjson;
using Stubble.Core.Classes;
using System;
using Terraria;

namespace AphidLib.Extensions;

public static class NPCExtensions
{
    extension(NPC npc)
    {
        public IGlobalType? GetGlobal(string typeName)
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

        public bool TryGetGlobal(string typeName, out IGlobalType? instance)
        {
            instance = null;
            var result = npc.GetGlobal(typeName);
            if (result is null)
                return false;

            instance = result;
            return true;
        }

        public NPCTag? GetTag(string tag)
        {
            foreach (var global in npc!.Globals)
            {
                if (global is null || global.Name == "UnloadedGlobalItem")
                    continue;

                if (global is not NPCTag type || type.TagName != tag)
                    continue;

                return type;
            }

            AphidLib.Instance?.Logger.Warn($"Failed to locate NPCTag with tagName \"{tag}\"; does not exist or name is malformed.");
            return null;
        }

        public bool TryGetTag(string tag, out NPCTag? instance)
        {
            instance = npc.GetTag(tag);
            return instance is not null;
        }

        /// <summary>
        /// Attempts to add a component to the NPC via its <see cref="JsonObject"/>, if its respective <see cref="NPCGlobal{T}"/> exists.
        /// <br/> Utilizes <see cref="ComponentSerializer{T}.FromJsonObject(JsonObject)"/> to convert.
        /// </summary>
        /// <param name="npc"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool TryAdd(string name, JsonObject data)
        {
            if (!npc.TryGetGlobal(name, out var result))
            {
                AphidLib.Instance?.Logger.Debug($"Failed to locate NPCGlobal for component \"{name}\".");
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
        public bool TryAdd<T>(T instance)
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

        public bool TryAssignTag(string tag)
        {
            if (!npc.TryGetGlobalNPC(out NPCTagContainer container))
                return false;

            container.Add(npc, tag);
            return true;
        }

        /// <summary>
        /// Attempts to get the data from this component, if it exists and is enabled.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="npc"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        public bool TryGet<T>(out T? instance)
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
        public bool Has<T>()
            where T : struct
            => npc.TryGetGlobalNPC(out NPCGlobal<T> instance) && instance.Enabled;

        /// <summary>
        /// Checks if the NPC has a particular component enabled and if the component meets specific conditions.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="npc"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public bool HasWith<T>(Func<T, bool> predicate)
            where T : struct
            => npc.TryGetGlobalNPC(out NPCGlobal<T> instance) && instance.Enabled && predicate.Invoke(instance.Data);

        public bool HasTag(string tag)
            => npc.TryGetTag(tag, out var instance) && instance!.tagSet[npc.type];

        public void Remove<T>()
            where T : struct
        {
            if (!npc.Has<T>())
                return;

            if (!npc.TryGetGlobalNPC(out NPCGlobal<T> result))
                return;

            result.Disable();
        }

        public void RemoveTag(string tag)
        {
            if (!npc.TryGetGlobalNPC(out NPCTagContainer container))
                return;

            if (!npc.HasTag(tag))
                return;

            container.Remove(npc, tag);
        }
    }
}