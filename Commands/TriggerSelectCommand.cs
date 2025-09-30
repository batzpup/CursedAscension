using System;
using Terraria.ModLoader;
namespace CursedAscension.Commands;

public class TriggerSelectCommand : ModCommand
{
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        int amount = 1;
        bool gainCurse = true;
        if (args.Length is > 0 and <= 3)
        {
            if (args.Length > 1)
            {
                amount = int.Parse(args[1]);
                amount = Math.Max(amount, 1);
            }
            if (args.Length == 3)
            {
                gainCurse = bool.Parse(args[2]);
            }
            if (Enum.TryParse<EffectRarity>(args[0], true, out EffectRarity rarity))
            {
                for (int i = 0; i < amount; i++)
                {
                    RoguelikePlayer player = caller.Player.GetModPlayer<RoguelikePlayer>();
                    ModContent.GetInstance<CursedAscensionSystem>().GeneratePositiveRewardsAndTriggerUi(player.Player, rarity);
                    if (gainCurse)
                    {
                        ModContent.GetInstance<CursedAscensionSystem>().GenerateCursesAndTriggerUI(player.Player);
                    }
                    
                }
            }
            else
            {
                caller.Reply("cant find that rarity");
            }

        }
        else
        {
            RoguelikePlayer player = caller.Player.GetModPlayer<RoguelikePlayer>();
            ModContent.GetInstance<CursedAscensionSystem>().GeneratePositiveRewardsAndTriggerUi(player.Player);
            ModContent.GetInstance<CursedAscensionSystem>().GenerateCursesAndTriggerUI(player.Player);
        }


    }

    public override string Command => "select";
    public override CommandType Type => CommandType.Chat;
    public override string Description => "Triggers effect selection as if you just killed a new boss";
    public override string Usage => "/select <rarity> <amount> <True/False (gain curses)> ";
}