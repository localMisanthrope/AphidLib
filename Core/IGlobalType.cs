using Hjson;

namespace AphidLib.Core;

public interface IGlobalType
{
    /// <summary>
    /// Whether or not this global type is enabled on this entity.
    /// </summary>
    bool Enabled { get; }
    string TypeName { get; }
    void Set(JsonObject data);
}