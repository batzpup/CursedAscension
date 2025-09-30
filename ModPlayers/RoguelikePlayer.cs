using System;
using System.Collections.Generic;
using CursedAscension.Buffs;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CursedAscension;

public class RoguelikePlayer : ModPlayer
{
    public Guid PlayerId;
    public bool IsCurrentlyChoosing = false;


    int screenFadeTimer = 0;
    bool canPlayerRevive = true;
    bool wasDay = true;

    public override void Initialize()
    {
        if (PlayerId == Guid.Empty)
        {
            PlayerId = Guid.NewGuid();
        }
    }


    public override void OnEnterWorld()
    {

        base.OnEnterWorld();
        CursedAscensionSystem modSys = ModContent.GetInstance<CursedAscensionSystem>();
        modSys.HandleNewPlayer(this);
    }

    public override void SaveData(TagCompound tag)
    {
        base.SaveData(tag);
        tag["PlayerId"] = PlayerId.ToString();
    }

    public override void LoadData(TagCompound tag)
    {
        if (tag.ContainsKey("PlayerId"))
        {
            PlayerId = Guid.Parse(tag.GetString("PlayerId"));
        }
    }

    

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.InstaKill, out WorldEffect instaKill))
        {
            if (RandomHelper.RollRandomPercent(instaKill.Count * CAConfigData.InstaKillChance))
            {
                hit.InstantKill = true;
                return;
            }
        }

        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.SlowEnemiesOnHit))
        {
            target.AddBuff(ModContent.BuffType<CurseOfShiva>(), (60 * CAConfigData.ShivaDuration), false);
        }
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.FlammableMobs))
        {
            target.AddBuff(ModContent.BuffType<IfritsWrath>(), 60 * CAConfigData.IfritDuration, false);
        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.Knockback, out WorldEffect knockback))
        {
            hit.Knockback *= knockback.Count * CAConfigData.KnockbackAmount;
        }

    }


    public override bool? CanHitNPCWithItem(Item item, NPC target)
    {
        if (target.friendly)
        {
            if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.GodNpcs))
            {
                return false;
            }
            if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.HurtFriendlies))
            {
                return true;
            }
        }

        return null;
    }

    public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
    {
        if (!Main.npc[proj.owner].friendly)
        {
            OnHitByNPC(Main.npc[proj.owner], hurtInfo);
            return;
        }
        base.OnHitByProjectile(proj, hurtInfo);
    }


    public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
    {
        if (npc.friendly)
        {
            return;
        }
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.FlammablePlayer))
        {
            Player.AddBuff(ModContent.BuffType<BurningRage>(), 60 * CAConfigData.BurningRageDuration);
            Main.NewText("Burning Rage applied!");
        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.LoseMoneyOnHit, out WorldEffect effect))
        {
            if (Main.rand.NextFloat() < effect.Count * CAConfigData.LoseMoneyChance)
            {
                for (int i = 0; i < 59; i++)
                {
                    if (Player.inventory[i].IsACoin)
                    {
                        IEntitySource itemSource_Death = new EntitySource_Death(Player);
                        int newItem = Item.NewItem(itemSource_Death, (int)Player.position.X, (int)Player.position.Y, Player.width, Player.height, Player.inventory[i].type);
                        int numberToDrop = Math.Max(1, Player.inventory[i].stack / 10);
                        Player.inventory[i].stack -= numberToDrop;

                        if (Player.inventory[i].stack <= 0)
                        {
                            Player.inventory[i] = new Item();
                        }
                        Main.item[newItem].stack = numberToDrop;
                        Main.item[newItem].velocity.Y = Main.rand.Next(-20, 1) * 0.2f;
                        Main.item[newItem].velocity.X = Main.rand.Next(-20, 21) * 0.2f;
                        Main.item[newItem].noGrabDelay = 60 * 10;
                        if (Main.netMode == NetmodeID.MultiplayerClient)
                            NetMessage.SendData(MessageID.SyncItem, -1, -1, null, newItem);
                        if (i == 58)
                            Main.mouseItem = Player.inventory[i].Clone();
                    }
                }
            }

        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.DebuffOnHit, out WorldEffect debuffOnHit))
        {
            if (Main.rand.NextFloat() < CAConfigData.OnHitDebuffChance * debuffOnHit.Count)
            {
                Player.AddBuff(CursedAscensionSystem.DebuffList[Main.rand.Next(0, CursedAscensionSystem.DebuffList.Count)], CAConfigData.OnHitDebuffDuration * 60);
            }
        }
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.GravFlip))
        {
            if (Player.gravDir == 1f)
            {
                Player.gravDir = -1f;
            }
            else if (Player.gravDir == -1f)
            {
                Player.gravDir = 1f;
            }
            else
            {
                InGameLog.Warn("Gravity error not 1 or -1");
            }
        }
    }

    
    public override bool CanConsumeAmmo(Item weapon, Item ammo)
    {
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.InfiniteAmmo))
        {
            return false;
        }
        return base.CanConsumeAmmo(weapon, ammo);
    }

    public override void OnHurt(Player.HurtInfo info)
    {

        //Probs fall damage
        if (info.DamageSource.SourceOtherIndex == 0 && info.HitDirection == 0)
        {
            if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.DoubleJumpAndFall))
            {
                info.Damage = (int)(info.Damage * CAConfigData.FallDamageIncrease);
            }
        }
        if (Player.statLife - info.Damage <= 0)
        {
            if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.SecondLife) && canPlayerRevive)
            {
                Player.statLife = Player.statLifeMax2;
                canPlayerRevive = false;
            }

        }
    }


    public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
    {
        base.ModifyMaxStats(out health, out mana);
        float healthAdditive = 1f;
        float healthMultiplier = 1f;
        float healthFlat = 0f;
        float manaAdditive = 1f;
        float manaMultiplier = 1f;
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.BonusFlatHealth, out WorldEffect flatHealth))
        {
            healthFlat = CAConfigData.FlatHealthAmount * flatHealth.Count;
        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.BonusPercentHealth, out WorldEffect multHealth))
        {
            healthMultiplier = 1 + (CAConfigData.PercentHealthAmount * multHealth.Count);
        }
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.DoubleLifeAndRegen))
        {
            healthMultiplier += 2;
        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.GlassPlayer, out WorldEffect glass))
        {
            healthMultiplier -= glass.Count * CAConfigData.GlassPlayerMaxHealthReductionPer;
        }
        if (healthMultiplier <= 0)
        {
            healthMultiplier = 0.1f;
        }

        health = new StatModifier(healthAdditive, healthMultiplier, healthFlat);
        mana = new StatModifier(manaAdditive, manaMultiplier);
    }


    public override void PostUpdateMiscEffects()
    {
        foreach (var damageBoost in CAConfigData.DamageBoostEffects)
        {
            if (CursedAscensionSystem.WorldEffects.TryGetValue(damageBoost.Key, out WorldEffect effect))
            {
                ref StatModifier stat = ref Player.GetDamage(damageBoost.Value.damageClass);
                stat += damageBoost.Value.multiplier * effect.Count;
            }
        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.DamageBoostAll, out WorldEffect allDamageEffect))
        {
            ref StatModifier allStat = ref Player.GetDamage<GenericDamageClass>();
            allStat += (allDamageEffect.Count * CAConfigData.AllDamageBoostAmount);

        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.GlassPlayer, out WorldEffect glassPlayer))
        {
            ref StatModifier generic = ref Player.GetDamage<GenericDamageClass>();
            generic *= (glassPlayer.Count * CAConfigData.GlassPlayerDamageBoost);

        }

        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.ExtraLuck, out WorldEffect ExtraLuck))
        {
            float amount = CAConfigData.ExtraLuckAmount * ExtraLuck.Count;
            Player.luck += amount;
            Player.luckMinimumCap += amount;

        }
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.DoubleSummonCount))
        {
            Player.maxMinions *= 2;
            InGameLog.Info(Player.maxMinions.ToString());
        }
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.ScreenFade))
        {
            if (screenFadeTimer >= CAConfigData.ScreenFadeCD && Player.statLifeMax2 / Player.statLife >= 2)
            {
                Player.AddBuff(BuffID.Obstructed, CAConfigData.ScreenFadeDuration * 60);
            }

        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.FasterMining, out WorldEffect fasterMining))
        {
            Player.pickSpeed -= fasterMining.Count * CAConfigData.MineSpeed;

        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.FasterPlacing, out WorldEffect fasterPlacing))
        {
            Player.tileSpeed -= fasterPlacing.Count * CAConfigData.PlaceSpeedAmount;
        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.FishingPower, out WorldEffect fishingPower))
        {
            Player.fishingSkill *= fishingPower.Count * CAConfigData.FishingPowerAmount;
        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.ManaRegen, out WorldEffect manaRegen))
        {
            Player.manaRegen *= manaRegen.Count * CAConfigData.ManaRegenAmount;
        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.Endurance, out WorldEffect endurance))
        {
            Player.endurance *= endurance.Count * CAConfigData.EnduranceAmount;
        }
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.Movespeed, out WorldEffect moveSpeed))
        {
            Player.moveSpeed *= moveSpeed.Count * CAConfigData.MovespeedAmount;
        }
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.DoubleJumpAndFall))
        {
            Player.jump *= 2;
        }
    }
    
    
    public override void PostUpdate()
    {
        if (!wasDay && Main.dayTime)
        {
            canPlayerRevive = true;
        }
        wasDay = Main.dayTime;

    }


    public override void NaturalLifeRegen(ref float regen)
    {
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.HealthRegen, out WorldEffect lifeRegen))
        {
            float amount = CAConfigData.HealthRegenAmount * lifeRegen.Count;
            regen += amount;
        }
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.DoubleLifeAndRegen))
        {
            regen *= 2;
        }

    }
    
    

    public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
    {
        base.ModifyManaCost(item, ref reduce, ref mult);
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.AdditionalManaCostPercent, out WorldEffect manaCost))
        {
            mult += manaCost.Count * CAConfigData.ExtraManaCostMultiplier;
        }
    }
}