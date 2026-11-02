using AphidLib.Core;
using AphidLib.Extensions;
using Microsoft.Xna.Framework;
using System;
using System.Linq;
using Terraria;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace AphidLib.Commands;

//TODO:
//- Implement custom component adding command segments.

public class GiveCommand : ModCommand
{
    public const string SELF = "@s";
    public const string NEAREST = "@n";
    public const string RANDOM = "@r";
    public const string ALL = "@a";

    public const string KEY = "Commands.Give";

    public static LocalizedText[] UseResponses;
    public static LocalizedText[] UsageExceptions;

    public override bool IsCaseSensitive => true;

    public override string Command => "give";

    public override CommandType Type => CommandType.World;

    public override void SetStaticDefaults()
    {
        UseResponses = [
            Mod.GetLocalization($"{KEY}.Self"), 
            Mod.GetLocalization($"{KEY}.Recipient"),
            Mod.GetLocalization($"{KEY}.To"),
            Mod.GetLocalization($"{KEY}.All")];

        UsageExceptions = [
            Mod.GetLocalization($"{KEY}.UsageErrors.UnknownTypeOrMod"),
            Mod.GetLocalization($"{KEY}.UsageErrors.InvalidStack"),
            Mod.GetLocalization($"{KEY}.UsageErrors.InvalidTarget"),
            ];

        base.SetStaticDefaults();
    }

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        var plr = caller.Player;

        if (args.Length <= 0)
            throw new UsageException(Mod.GetLocalization($"Commands.Common.NoArguments").Value);

        int stack = 1;
        if (args.Length >= 3)
        {
            if (!int.TryParse(args[2], out stack))
                throw new UsageException(UsageExceptions[1].Format(args[2]));
        }

        Item item = new();

        if (int.TryParse(args[1], out int ID))
        {
            if (!ItemID.Search.ContainsId(ID))
                throw new UsageException();

            item = new(ID, stack);
            goto RecipientArgument;
        }

        string[] split = args[1].Split([':', '/', '\\', ';']);
        string modName = split[0];
        string itemName = split[1];

        if (modName == "Terraria")
        {
            if (!ItemID.Search.TryGetId(itemName, out ID))
                throw new UsageException(UsageExceptions[0].Format(args[1]));

            item = new(ID, stack);
        }

        else
        {
            if (!ModContent.TryFind(modName, itemName, out ModItem result))
                throw new UsageException(UsageExceptions[0].Format(args[1]));

            if (result is TemplateItem)
            { 
                if (!InstanceManagerLoader.Get(out TemplateItemManager? itemManager))
                    return;

                var instanceResult = itemManager!.GetInstance($"{modName}/{itemName}");
                if (instanceResult is null)
                    return;

                item = instanceResult;
                item.stack = stack;
            }
        }

    RecipientArgument:

        switch (args[0])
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
                Player? recipient = Main.player.First(x => x.name.Equals(args[0], StringComparison.InvariantCulture)) ?? throw new UsageException(UsageExceptions[0].Format(args[0]));
                GiveSpecific(plr, recipient, item);
                break;
        }
    }

    internal void GiveSelf(Player caller, Item item)
    {
        caller.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);

        if (caller == Main.LocalPlayer)
            Main.NewText(UseResponses[0].Format(item.Name, item.stack), Color.Gray);
    }

    internal void GiveNearest(Player caller, Item item)
    {
        var other = Main.netMode == NetmodeID.SinglePlayer ? caller : caller.GetNearest();
        other.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);

        if (caller == Main.LocalPlayer)
            Main.NewText(UseResponses[2].Format(item.Name, item.stack, other.name));

        ChatHelper.SendChatMessageToClient(UseResponses[1].ToNetworkText(item.Name, item.stack, caller.name), Color.Gray, caller.whoAmI);
    }

    internal void GiveRandom(Player caller, Item item)
    {
        var other = Main.netMode == NetmodeID.SinglePlayer ? caller : Main.rand.Next([..Main.player.Where(x => x.active && !x.dead)]);
        other.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);

        if (caller == Main.LocalPlayer)
            Main.NewText(UseResponses[2].Format(item.Name, item.stack, other.name));

        ChatHelper.SendChatMessageToClient(UseResponses[1].ToNetworkText(item.Name, item.stack, caller.name), Color.Gray, caller.whoAmI);
    }

    internal void GiveAll(Player caller, Item item)
    {
        foreach (var player in Main.ActivePlayers)
        {
            player.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);
            ChatHelper.SendChatMessageToClient(UseResponses[3].ToNetworkText(caller.name, item.Name, item.stack), Color.Gray, caller.whoAmI);
        }
    }

    internal void GiveSpecific(Player caller, Player recipient, Item item)
    {
        recipient.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);

        if (caller == Main.LocalPlayer)
            Main.NewText(UseResponses[2].Format(item.Name, item.stack, recipient.name));

        ChatHelper.SendChatMessageToClient(UseResponses[1].ToNetworkText(item.Name, item.stack, caller.name), Color.Gray, caller.whoAmI);
    }
}