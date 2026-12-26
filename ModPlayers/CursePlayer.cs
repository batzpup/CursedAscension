using System;
using Terraria;
using Terraria.ModLoader;
namespace CursedAscension;

public class CursePlayer : ModPlayer
{
    const int minImmuneTime = 15;

    // Any later and vanilla thinks the longer cooldown ended, and shortens the running one every tick
    public override void UpdateEquips()
    {
        Player.PotionDelayModifier.Flat += CAConfigData.BadMedicineAmount * 60 * Player.GetStacks(RogueLikeEffectType.BadMedicine);
    }

    public override void PostUpdateMiscEffects()
    {
        Player.statDefense -= CAConfigData.RustyArmorAmount * Player.GetStacks(RogueLikeEffectType.RustyArmor);
        Player.moveSpeed *= MathF.Pow(1f - CAConfigData.HeavyBootsAmount, Player.GetStacks(RogueLikeEffectType.HeavyBoots));
        Player.GetDamage<GenericDamageClass>() *= MathF.Pow(1f - CAConfigData.BluntedAmount, Player.GetStacks(RogueLikeEffectType.Blunted));
    }

    public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
    {
        modifiers.SourceDamage += CAConfigData.SharpClawsAmount * Player.GetStacks(RogueLikeEffectType.SharpClaws);
    }

    public override void ModifyHitByProjectile(Projectile proj, ref Player.HurtModifiers modifiers)
    {
        if (proj.hostile && !proj.trap)
        {
            modifiers.SourceDamage += CAConfigData.SharpClawsAmount * Player.GetStacks(RogueLikeEffectType.SharpClaws);
        }
    }

    public override void PostHurt(Player.HurtInfo info)
    {
        if (!Player.TryGetEffect(RogueLikeEffectType.CrackedGuard, out WorldEffect crackedGuard))
        {
            return;
        }
        ref int immuneTime = ref Player.immuneTime;
        if (info.CooldownCounter >= 0)
        {
            immuneTime = ref Player.hurtCooldowns[info.CooldownCounter];
        }
        int reduced = (int)(immuneTime * MathF.Pow(1f - CAConfigData.CrackedGuardAmount, crackedGuard.Count));
        immuneTime = Math.Max(reduced, Math.Min(immuneTime, minImmuneTime));
    }
}
