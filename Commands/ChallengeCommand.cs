using System;
using System.Linq;
using Terraria.ModLoader;
namespace CursedAscension.Commands;

public class ChallengeCommand : ModCommand
{
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (!ModContent.GetInstance<CAModConfigServer>().EnableCheatCommands)
        {
            caller.Reply("Enable cheat commands in the server config to use this");
            return;
        }
        BossChallenge challenge = null;
        if (args.Length > 0)
        {
            challenge = BossChallenge.All.Find(c => c.Name.Equals(args[0], StringComparison.OrdinalIgnoreCase));
            if (challenge == null)
            {
                caller.Reply(Usage);
                return;
            }
        }
        BossChallengeSystem system = ModContent.GetInstance<BossChallengeSystem>();
        system.SetChallenge(challenge);
        caller.Reply(string.Join("\n", system.GetLines().DefaultIfEmpty("There is no boss left to challenge")));
    }

    public override string Command => "challenge";
    public override CommandType Type => CommandType.Chat;
    public override string Description => "Changes your challenge for the current or next boss";
    public override string Usage => "/challenge <time|hits|potions|damage>";
}
