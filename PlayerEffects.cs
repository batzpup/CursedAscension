using Terraria;
using Terraria.ModLoader;
namespace CursedAscension;

public static class PlayerEffects
{
    public static bool HasEffect(this Player player, RogueLikeEffectType type)
    {
        return player.TryGetEffect(type, out _);
    }

    public static bool TryGetEffect(this Player player, RogueLikeEffectType type, out WorldEffect effect)
    {
        CursedAscensionSystem.WorldEffects.TryGetValue(type, out effect);
        if (ModContent.GetInstance<CursedAscensionSystem>().TryGetProgress(player, out PlayerProgress progress)
            && progress.Effects.TryGetValue(type, out WorldEffect personal))
        {
            effect = effect == null ? personal : new WorldEffect(personal.Effect, effect.Count + personal.Count);
        }
        return effect != null;
    }

    public static int GetStacks(this Player player, RogueLikeEffectType type)
    {
        return player.TryGetEffect(type, out WorldEffect effect) ? effect.Count : 0;
    }

    public static int GetWorldStacks(RogueLikeEffectType type)
    {
        return CursedAscensionSystem.WorldEffects.TryGetValue(type, out WorldEffect effect) ? effect.Count : 0;
    }

    public static bool IsWeaponHit(this DamageClass damageClass)
    {
        return damageClass != DamageClass.Generic && damageClass != DamageClass.Default;
    }

    public static int GetHighestStacks(RogueLikeEffectType type)
    {
        int highest = 0;
        foreach (Player player in Main.ActivePlayers)
        {
            if (player.TryGetEffect(type, out WorldEffect effect) && effect.Count > highest)
            {
                highest = effect.Count;
            }
        }
        return highest;
    }
}
