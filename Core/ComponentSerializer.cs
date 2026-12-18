using Hjson;
using Terraria.ModLoader.IO;

namespace AphidLib.Core;

//Option: include packet conversion?

/// <summary>
/// A specialized serialzier for supporting IO functions for components.
/// <br/> A new component serializer <b>must</b> be made for each component, or else it will not load or be able to be added to any entities.
/// </summary>
/// <typeparam name="T">The component type.</typeparam>
public abstract class ComponentSerializer<T> : TagSerializer<T, TagCompound>
    where T : struct
{
    public abstract T FromJsonObject(JsonObject data);

    public abstract JsonObject ToJsonObject(T instance);
}