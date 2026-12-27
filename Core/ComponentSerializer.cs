using Hjson;
using System;
using Terraria.ModLoader.IO;

namespace AphidLib.Core;

//To-do:
// - Change to include a source generator instead of needing to boilerplate this.

/// <summary>
/// A specialized serialzier for supporting IO functions for components.
/// <br/> A new component serializer <b>must</b> be made for each component, or else it will not load or be able to be added to any entities.
/// </summary>
/// <typeparam name="T">The component type.</typeparam>
public abstract class ComponentSerializer<T> : TagSerializer<T, TagCompound>
    where T : struct
{
    public abstract T FromJsonObject(JsonObject data);

    public abstract JsonObject ToJsonObject(T value);
}

/// <summary>
/// This attribute marks a component to generate a serializer for it.
/// This is required for all components.
/// </summary>
[AttributeUsage(AttributeTargets.Struct)]
public sealed class AphidComponentAttribute : Attribute { }

/// <summary>
/// This attribute marks a field or property to have IO functions.
/// <br/>
/// </summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class ShouldSaveAttribute : Attribute { }