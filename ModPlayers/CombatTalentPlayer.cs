using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension;

public class CombatTalentPlayer : ModPlayer
{
    float healPool = 0f;
    float healedThisSecond = 0f;
    bool isEchoing = false;

    public override void PostUpdateMiscEffects()
    {
        Player.GetCritChance<GenericDamageClass>() += CAConfigData.KeenEyeAmount * Player.GetStacks(RogueLikeEffectType.KeenEye);
        Player.GetArmorPenetration<GenericDamageClass>() += CAConfigData.SharpEdgesAmount * Player.GetStacks(RogueLikeEffectType.SharpEdges);
        Player.GetAttackSpeed(DamageClass.Melee) += CAConfigData.FrenzyAmount * Player.GetStacks(RogueLikeEffectType.Frenzy);
        Player.GetAttackSpeed(DamageClass.Ranged) += CAConfigData.RapidFireAmount * Player.GetStacks(RogueLikeEffectType.RapidFire);
        Player.GetAttackSpeed(DamageClass.Magic) += CAConfigData.QuickCastAmount * Player.GetStacks(RogueLikeEffectType.QuickCast);
        Player.GetDamage(DamageClass.Magic) += CAConfigData.ArcaneStockpileAmount * Player.GetStacks(RogueLikeEffectType.ArcaneStockpile) * (Player.statManaMax2 / CAConfigData.ArcaneStockpileManaAmount);
        Player.statDefense += CAConfigData.TurtleShellAmount * Player.GetStacks(RogueLikeEffectType.TurtleShell);
        Player.whipRangeMultiplier += CAConfigData.LongWhipAmount * Player.GetStacks(RogueLikeEffectType.LongWhip);
        Player.maxTurrets += Player.GetStacks(RogueLikeEffectType.Fortify);
        if (Player.TryGetEffect(RogueLikeEffectType.PackTactics, out WorldEffect packTactics))
        {
            Player.GetDamage(DamageClass.Summon) += CAConfigData.PackTacticsAmount * packTactics.Count * (int)GetUsedMinionSlots();
        }
        if (Main.GameUpdateCount % 60 == 0)
        {
            healedThisSecond = 0f;
        }
    }

    float GetUsedMinionSlots()
    {
        float slots = 0f;
        foreach (Projectile projectile in Main.ActiveProjectiles)
        {
            if (projectile.minion && projectile.owner == Player.whoAmI)
            {
                slots += projectile.minionSlots;
            }
        }
        return slots;
    }

    public override void ModifyItemScale(Item item, ref float scale)
    {
        if (item.CountsAsClass(DamageClass.Melee))
        {
            scale *= 1f + CAConfigData.LongArmsAmount * Player.GetStacks(RogueLikeEffectType.LongArms);
        }
    }

    public override void ModifyShootStats(Item item, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
    {
        if (item.CountsAsClass(DamageClass.Ranged))
        {
            velocity *= 1f + CAConfigData.HighVelocityAmount * Player.GetStacks(RogueLikeEffectType.HighVelocity);
        }
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        if (!modifiers.DamageType.IsWeaponHit())
        {
            return;
        }
        modifiers.CritDamage += CAConfigData.BrutalCritsAmount * Player.GetStacks(RogueLikeEffectType.BrutalCrits);
        if (Enemies.IsBoss(target))
        {
            modifiers.SourceDamage += CAConfigData.BossHunterAmount * Player.GetStacks(RogueLikeEffectType.BossHunter);
        }
        if (modifiers.DamageType.CountsAsClass(DamageClass.Melee) && target.life < target.lifeMax * CAConfigData.ExecutionerHealthAmount)
        {
            modifiers.SourceDamage += CAConfigData.ExecutionerAmount * Player.GetStacks(RogueLikeEffectType.Executioner);
        }
        if (modifiers.DamageType.CountsAsClass(DamageClass.Ranged) && !target.WithinRange(Player.Center, CAConfigData.SharpshooterRangeAmount * 16))
        {
            modifiers.SourceDamage += CAConfigData.SharpshooterAmount * Player.GetStacks(RogueLikeEffectType.Sharpshooter);
        }
    }

    public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
    {
        if (proj.IsMinionOrSentryRelated && target.buffType.Any(buff => BuffID.Sets.IsATagBuff[buff]))
        {
            modifiers.FlatBonusDamage += CAConfigData.FocusFireAmount * Player.GetStacks(RogueLikeEffectType.FocusFire) * ProjectileID.Sets.SummonTagDamageMultiplier[proj.type];
        }
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (!hit.DamageType.IsWeaponHit() || target.friendly || target.immortal)
        {
            return;
        }
        if (hit.DamageType.CountsAsClass(DamageClass.Melee))
        {
            StealLife(damageDone);
        }
        if (hit.DamageType.CountsAsClass(DamageClass.Magic))
        {
            foreach (NPC npc in Enemies.GetNearest(target, CAConfigData.ChainSparkRangeAmount).Take(Player.GetStacks(RogueLikeEffectType.ChainSpark)))
            {
                Enemies.Zap(Player, target.Center, npc, (int)(damageDone * CAConfigData.ChainSparkAmount));
            }
        }
        if (target.life < 0)
        {
            SpreadOverkill(target);
        }
        else if (target.life > 0)
        {
            Echo(target, hit);
        }
    }

    void StealLife(int damage)
    {
        float amount = damage * CAConfigData.BloodthirstAmount * Player.GetStacks(RogueLikeEffectType.Bloodthirst);
        amount = Math.Min(amount, CAConfigData.BloodthirstMaxHealAmount - healedThisSecond);
        healedThisSecond += amount;
        healPool += amount;
        int heal = (int)healPool;
        if (heal > 0)
        {
            healPool -= heal;
            Player.Heal(heal);
        }
    }

    void SpreadOverkill(NPC target)
    {
        int damage = (int)(-target.life * CAConfigData.OverkillAmount * Player.GetStacks(RogueLikeEffectType.Overkill));
        NPC next = Enemies.GetNearest(target, CAConfigData.OverkillRangeAmount).FirstOrDefault();
        if (damage > 0 && next != null)
        {
            Enemies.Zap(Player, target.Center, next, damage);
        }
    }

    void Echo(NPC target, NPC.HitInfo hit)
    {
        if (isEchoing)
        {
            return;
        }
        isEchoing = true;
        int echoes = (int)(CAConfigData.EchoStrikeAmount * Player.GetStacks(RogueLikeEffectType.EchoStrike) + Main.rand.NextFloat());
        for (int i = 0; i < echoes && target.active && target.life > 0; i++)
        {
            Player.StrikeNPCDirect(target, hit);
        }
        isEchoing = false;
    }
}
