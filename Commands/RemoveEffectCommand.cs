using System;
using Terraria.ModLoader;
namespace CursedAscension.Commands;

public class RemoveEffectCommand : ModCommand
{
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        int amount = 1;
        if (args.Length < 1)
        {
            caller.Reply("Need to provide a effect name");
            return;
        }
        if (args.Length == 2)
        {
            amount = int.Parse(args[1]);
        }

        if (Enum.TryParse<RogueLikeEffectType>(args[0], true, out RogueLikeEffectType result))
        {
            if (CursedAscensionSystem.WorldEffects.TryGetValue(result, out WorldEffect effect))
            {
                for (int i = 0; i < amount; i++)
                {
                    ModContent.GetInstance<CursedAscensionSystem>().RemoveEffect(effect.Effect.EffectType);
                }
            }
            else
            {
                caller.Reply("Effect is not in world effects");
            }
        }
        else
        {
            caller.Reply("Could not find effect with that name");
        }
    }

    public override string Command => "remove";
    public override CommandType Type => CommandType.Chat;
    public override string Description => "Remove a talent or curse";
    public override string Usage => "/remove <effectName>";
}