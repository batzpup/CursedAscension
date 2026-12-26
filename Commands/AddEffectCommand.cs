using System;
using Terraria.ModLoader;
namespace CursedAscension.Commands;

public class AddEffectCommand : ModCommand
{
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (!ModContent.GetInstance<CAModConfigServer>().EnableCheatCommands)
        {
            caller.Reply("Enable cheat commands in the server config to use this");
            return;
        }
        int amount = 1;
        if (args.Length < 1)
        {
            caller.Reply("Need to provide a Effect name");
            return;
        }
        if (args.Length == 2 && !int.TryParse(args[1], out amount))
        {
            caller.Reply("Amount must be a whole number");
            return;
        }

        if (Enum.TryParse<RogueLikeEffectType>(args[0], true, out RogueLikeEffectType result))
        {
            if (EffectLibrary.AllEffects.TryGetValue(result, out EffectDefinition effect))
            {
                for (int i = 0; i < amount; i++)
                {
                    ModContent.GetInstance<CursedAscensionSystem>().AddEffect(effect, caller.Player);
                }

            }
            else
            {
                caller.Reply("Effect is not in effect library");
            }
        }
        else
        {
            caller.Reply("Could not find effect with that name");
        }
    }

    public override string Command => "add";
    public override CommandType Type => CommandType.World;
    public override string Description => "Add a talent or curse";
    public override string Usage => "/add <effectName>";
}