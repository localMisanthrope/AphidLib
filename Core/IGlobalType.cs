using Hjson;

namespace AphidLib.Core;

public interface IGlobalType
{
    bool Enabled { get; }
    string TypeName { get; }
    void Set(JsonObject data);
}