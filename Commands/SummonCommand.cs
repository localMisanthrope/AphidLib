using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace AphidLib.Commands;

public class SummonCommand : ModCommand
{
    public const string LOCAL_KEY = "Commands.Summon";

    public override string Command => "summon";

    public override CommandType Type => CommandType.World;

    public static LocalizedText[] UseResponses;
    public static LocalizedText[] UsageErrors;

    public override bool IsCaseSensitive => true;

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        //Get the Name/ID.

        //Get the position it should spawn at.
        //Add optional component parsing.
        //Spawn.
        //Emit message.
    }
}
