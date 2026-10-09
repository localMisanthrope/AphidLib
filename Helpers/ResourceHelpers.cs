using Microsoft.Xna.Framework.Graphics;
using Terraria.ModLoader;

namespace AphidLib.Helpers;

public class ResourceHelpers
{
    public const string PLACEHOLDER_PATH = "AphidLib/res/texture/placeholder";

    public static Texture2D Placeholder => ModContent.Request<Texture2D>(PLACEHOLDER_PATH).Value;

    public static string ResolveTexturePath(Mod mod, string path)
        => mod.HasAsset(path) ? path : PLACEHOLDER_PATH;

    public static Texture2D ResolveTexture(Mod mod, string path)
        => mod.RequestAssetIfExists<Texture2D>(path, out var asset) ? asset.Value : Placeholder;
}