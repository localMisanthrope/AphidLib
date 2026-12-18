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
            throw new UsageException(Mod.GetLocalization("Commands.Common.NoArguments").Value);

        int stack = 1;
        if (args.Length >= 3)
        {
            if (!int.TryParse(args[2], out stack))
                throw new UsageException(UsageExceptions[0].Format(args[2]));
        }

        Item item = new();

        if (int.TryParse(args[1], out int ID))
        {
            if (!ItemID.Search.ContainsId(ID))
                throw new UsageException(Mod.GetLocalization("Commands.Common.InvalidID").Value);

            if (!InstanceManagerLoader.Get(out TemplateItemManager? manager))
                return;

            if (manager!.Has((uint)ID))
            {
                item = manager.Get((uint)ID)!;
                item.stack = stack;
                goto RecipientArgument;
            }
        }

        else
        {
            string[] split = args[1].Split([':', '/', '\\', ';']);

            if (ModContent.TryFind<TemplateItem>(split[0], split[1], out _))
            {
                if (!InstanceManagerLoader.Get(out TemplateItemManager? manager))
                    return; //Throw, as this would be a catastrophic failure.

                item = manager!.Get(split[1])!;
                item.stack = stack;
                goto RecipientArgument;
            }

            if (!ItemID.Search.TryGetId(split[0].Equals("Terraria", StringComparison.OrdinalIgnoreCase) ? split[1] : $"{split[0]}/{split[1]}", out ID))
                throw new UsageException(Mod.GetLocalization("Commands.Common.InvalidType").Value);
        }

        item = new(ID, stack);

    RecipientArgument:
        Give(args[0], plr, item);
    }

    internal static void Give(string command, Player caller, Item item)
    {
        if (command == ALL)
        {
            foreach (var player in Main.ActivePlayers)
            {
                player.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);
                ChatHelper.SendChatMessageToClient(UseResponses[3].ToNetworkText(caller.name, item.Name, item.stack), Color.Gray, caller.whoAmI);
            }

            return;
        }

        Player recipient = command switch
        {
            SELF => caller,
            NEAREST => Main.netMode == NetmodeID.SinglePlayer ? caller : caller.GetNearest(),
            RANDOM => Main.netMode == NetmodeID.SinglePlayer ? caller : Main.rand.Next([.. Main.ActivePlayers]),
            _ => Main.player.First(x => x.name.Equals(command, StringComparison.InvariantCulture)) ?? throw new UsageException(UsageExceptions[2].Format(command))
        };

        if (recipient is null || recipient.dead || !recipient.active)
            return;

        recipient.QuickSpawnItem(new EntitySource_DebugCommand("GiveCommandAttempt"), item);

        if (caller == Main.LocalPlayer)
            Main.NewText(command == SELF ? UseResponses[0].Format(item.Name, item.stack) : UseResponses[2].Format(item.Name, item.stack, recipient.name));

        if (command != SELF)
            ChatHelper.SendChatMessageToClient(UseResponses[1].ToNetworkText(item.Name, item.stack, caller.name), Color.Gray, caller.whoAmI);
    }
}