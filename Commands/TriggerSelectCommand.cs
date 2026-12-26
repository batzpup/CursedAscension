using System;
using Terraria.ModLoader;
namespace CursedAscension.Commands;

public class TriggerSelectCommand : ModCommand
{
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (!ModContent.GetInstance<CAModConfigServer>().EnableCheatCommands)
        {
            caller.Reply("Enable cheat commands in the server config to use this");
            return;
        }
        int amount = 1;
        bool gainCurse = true;
        if (args.Length is > 0 and <= 3)
        {
            if (args.Length > 1)
            {
                if (!int.TryParse(args[1], out amount))
                {
                    caller.Reply("Amount must be a whole number");
                    return;
                }
                amount = Math.Max(amount, 1);
            }
            if (args.Length == 3 && !bool.TryParse(args[2], out gainCurse))
            {
                caller.Reply("Gain curses must be True or False");
                return;
            }
            if (Enum.TryParse<EffectRarity>(args[0], true, out EffectRarity rarity) && rarity <= EffectRarity.Legendary)
            {
                for (int i = 0; i < amount; i++)
                {
                    RoguelikePlayer player = caller.Player.GetModPlayer<RoguelikePlayer>();
                    ModContent.GetInstance<CursedAscensionSystem>().QueueTalent(player.Player, rarity);
                    if (gainCurse)
                    {
                        ModContent.GetInstance<CursedAscensionSystem>().QueueCurses(player.Player);
                    }
                    
                }
                ModContent.GetInstance<CursedAscensionSystem>().OpenRewards(caller.Player);
            }
            else
            {
                caller.Reply("cant find that rarity");
            }

        }
        else
        {
            RoguelikePlayer player = caller.Player.GetModPlayer<RoguelikePlayer>();
            ModContent.GetInstance<CursedAscensionSystem>().QueueTalent(player.Player);
            ModContent.GetInstance<CursedAscensionSystem>().QueueCurses(player.Player);
            ModContent.GetInstance<CursedAscensionSystem>().OpenRewards(player.Player);
        }


    }

    public override string Command => "select";
    public override CommandType Type => CommandType.World;
    public override string Description => "Triggers effect selection as if you just killed a new boss";
    public override string Usage => "/select <minimum rarity> <amount> <True/False (gain curses)> ";
}