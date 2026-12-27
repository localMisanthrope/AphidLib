using Terraria;
using Terraria.ID;

namespace AphidLib.Extensions;

internal static class PlayerExtensions
{
    public static Player GetNearest(this Player player)
    {
        if (Main.netMode == NetmodeID.SinglePlayer)
            return player;

        Player nearest = player;
        float closest = float.PositiveInfinity;

        foreach (var other in Main.ActivePlayers)
        {
            float dist = player.DistanceSQ(other.Center);
            if (dist < closest)
            {
                closest = dist;
                nearest = other;
            }
        }

        return nearest;
    }
}