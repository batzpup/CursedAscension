using Terraria;
using Terraria.ModLoader;
namespace CursedAscension.Commands;

public class ResetCommand : ModCommand
{
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (Network.IsServer && !NetMessage.DoesPlayerSlotCountAsAHost(caller.Player.whoAmI) && !ModContent.GetInstance<CAModConfigServer>().EnableCheatCommands)
        {
            caller.Reply("Only the host can reset progress");
            return;
        }
        switch (string.Join(" ", args).ToLower())
        {
            case "confirm":
                ModContent.GetInstance<CursedAscensionSystem>().ResetPlayer(caller.Player);
                break;
            case "all confirm":
                ModContent.GetInstance<CursedAscensionSystem>().ResetProgress();
                break;
            case "all":
                caller.Reply("This removes all talents, curses and boss progress for everyone in this world, use /reset all confirm to continue");
                break;
            case "":
                caller.Reply("This removes your personal talents, curses, bans and rerolls, use /reset confirm to continue, or /reset all to reset everyone");
                break;
            default:
                caller.Reply(Usage);
                break;
        }
    }

    public override string Command => "reset";
    public override CommandType Type => CommandType.World;
    public override string Description => "Resets your own Cursed Ascension progress, or everyone's";
    public override string Usage => "/reset <confirm|all confirm>";
}