using System;
using Terraria.ModLoader;
namespace CursedAscension.Commands;

public class AddEffectCommand : ModCommand
{
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        int amount = 1;
        if (args.Length < 1)
        {
            caller.Reply("Need to provide a Effect name");
            return;
        }
        if (args.Length == 2)
        {
            amount = int.Parse(args[1]);
        }

        if (Enum.TryParse<RogueLikeEffectType>(args[0], true, out RogueLikeEffectType result))
        {
            if (EffectLibrary.AllEffects.TryGetValue(result, out EffectDefinition effect))
            {
                for (int i = 0; i < amount; i++)
                {
                    ModContent.GetInstance<CursedAscensionSystem>().AddEffect(effect.EffectType);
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
    public override CommandType Type => CommandType.Chat;
    public override string Description => "Add a talent or curse";
    public override string Usage => "/add <effectName>";
}