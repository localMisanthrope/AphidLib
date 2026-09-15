using AphidLib.Extensions;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace AphidLib.Commands;

//TODO:
//- Finish item search.
//- Implement custom component adding command segments.

public class GiveCommand : ModCommand
{
    public const string SELF = "@s";

    public const string NEAREST = "@n";

    public const string RANDOM = "@r";

    public const string ALL = "@a";

    public override bool IsCaseSensitive => true;

    public override string Command => "give";

    public override CommandType Type => CommandType.World;

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        var plr = caller.Player;

        if (args.Length <= 0)
            throw new UsageException();

        int stack = 1;
        if (!int.TryParse(args[3], out stack))
            throw new UsageException();

        Item item = new();

        string[] split = args[2].Split([':', '/', '\\', ';']);
        string modName = split[0];
        string itemName = split[1];

        if (modName == "Terraria")
            item = new(ItemID.Search.GetId(itemName), stack);

        else
        {
            if (!ModContent.TryFind(modName, itemName, out ModItem result))
                throw new UsageException();

            else
                item = new(result.Type, stack);
        }

        switch (args[1])
        {
            case SELF:
                GiveSelf(plr, item);
                break;
            case NEAREST:
                GiveNearest(plr, item);
                break;
            case RANDOM:
                GiveRandom(plr, item);
                break;
            case ALL:
                GiveAll(plr, item);
                break;
            default:
                GiveSpecific(plr, Main.player.First(x => x.name.Equals(args[1], StringComparison.InvariantCulture)), item);
                break;
        }
    }

    internal void GiveSelf(Player caller, Item item)
    {
        caller.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);

        if (caller == Main.LocalPlayer)
            Main.NewText("", Color.Gray);
    }

    internal void GiveNearest(Player caller, Item item)
    {
        var other = Main.netMode == NetmodeID.SinglePlayer ? caller : caller.GetNearest();
        other.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);

        if (caller == Main.LocalPlayer)
            Main.NewText("", Color.Gray);

        ChatHelper.SendChatMessageToClient(Mod.GetLocalization($"Commands.Give.Recipient")
            .ToNetworkText(item.Name, item.stack, caller.name), Color.Gray, caller.whoAmI);
    }

    internal void GiveRandom(Player caller, Item item)
    {
        var other = Main.netMode == NetmodeID.SinglePlayer ? caller : Main.rand.Next([..Main.player.Where(x => x.active && !x.dead)]);
        other.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);

        ChatHelper.SendChatMessageToClient(Mod.GetLocalization($"Commands.Give.Recipient")
            .ToNetworkText(item.Name, item.stack, caller.name), Color.Gray, caller.whoAmI);
    }

    internal void GiveAll(Player caller, Item item)
    {
        foreach (var player in Main.ActivePlayers)
        {
            player.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);
            ChatHelper.SendChatMessageToClient(Mod.GetLocalization($"Commands.Give.All")
                .ToNetworkText(caller.name, item.Name, item.stack), Color.Gray, player.whoAmI);
        }
    }

    internal void GiveSpecific(Player caller, Player? recipient, Item item)
    {
        if (recipient is null)
            throw new UsageException("");


    }
}