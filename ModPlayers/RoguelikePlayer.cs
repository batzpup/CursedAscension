using System;
using System.Collections.Generic;
using CursedAscension.Buffs;
using CursedAscension.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CursedAscension;

public class RoguelikePlayer : ModPlayer
{
    public Guid PlayerId;
    public bool IsCurrentlyChoosing = false;
    public readonly HashSet<int> WonChallenges = new();
    public int OwnMaxLife { get; private set; } = 100;


    int screenFadeCooldown = 0;
    int coldSnapCooldown = 0;
    int teslaShieldCooldown = 0;
    bool canPlayerRevive = true;
    bool wasDay = true;
    int lastPotionDelay = 0;
    readonly HashSet<int> currentBiomes = new();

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
        if (Network.IsClient)
        {
            ModPacket packet = Network.CreatePacket(NetMessageType.JoinWorld);
            packet.Write(PlayerId.ToByteArray());
            packet.Send();
            return;
        }
        CursedAscensionSystem modSys = ModContent.GetInstance<CursedAscensionSystem>();
        modSys.HandleNewPlayer(this);
    }

    public void SetChallengeResult(int bossId, bool isWon)
    {
        if (isWon)
        {
            WonChallenges.Add(bossId);
        }
        else
        {
            WonChallenges.Remove(bossId);
        }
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

    

    static readonly DamageClass[] MainDamageClasses = { DamageClass.Summon, DamageClass.Melee, DamageClass.Ranged, DamageClass.Magic, DamageClass.Throwing };

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        base.OnHitNPC(target, hit, damageDone);
        DamageClass damageClass = Array.Find(MainDamageClasses, hit.DamageType.CountsAsClass);
        ModContent.GetInstance<BossChallengeSystem>().UpdateFights(fight =>
        {
            fight.HasHelped = true;
            if (damageClass != null)
            {
                fight.DamageClasses.Add(damageClass);
            }
        });
        if (Player.HasEffect(RogueLikeEffectType.SlowEnemiesOnHit))
        {
            target.AddBuff(ModContent.BuffType<CurseOfShiva>(), (60 * CAConfigData.ShivaDuration), false);
        }
        if (Player.HasEffect(RogueLikeEffectType.FlammableMobs))
        {
            target.AddBuff(ModContent.BuffType<IfritsWrath>(), 60 * CAConfigData.IfritDuration, false);
        }
        if (target.life <= 0 && hit.DamageType.IsWeaponHit())
        {
            TryRaiseShade(target);
        }
    }

    public void TryRaiseShade(NPC target)
    {
        bool canRaise = Player.HasEffect(RogueLikeEffectType.ConvertDeadEnemies) && !target.friendly && target.lifeMax > 5 && !target.SpawnedFromStatue && !Enemies.IsBoss(target);
        if (!canRaise || Main.rand.NextFloat() >= CAConfigData.ShadeChance)
        {
            return;
        }
        if (Player.whoAmI == Main.myPlayer)
        {
            RaiseShade(target.type, target.Center, target.damage);
            return;
        }
        // Debuff kills happen on the server, but shades belong to the player's client
        ModPacket packet = Network.CreatePacket(NetMessageType.RaiseShade);
        packet.Write(target.type);
        packet.WriteVector2(target.Center);
        packet.Write(target.damage);
        packet.Send(Player.whoAmI);
    }

    public void RaiseShade(int npcType, Vector2 position, int npcDamage)
    {
        int shade = ModContent.ProjectileType<Shade>();
        if (Player.ownedProjectileCounts[shade] < CAConfigData.MaxShades)
        {
            int damage = (int)Player.GetTotalDamage(DamageClass.Summon).ApplyTo(Math.Max(npcDamage, 10));
            Projectile.NewProjectile(Player.GetSource_FromThis(), position, Vector2.Zero, shade, damage, 2f, Player.whoAmI, npcType);
        }
    }

    public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        if (item.fishingPole > 0 && Player.TryGetEffect(RogueLikeEffectType.MoreLures, out WorldEffect moreLures))
        {
            for (int i = 0; i < moreLures.Count; i++)
            {
                Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.3f) * Main.rand.NextFloat(0.8f, 1.1f), type, damage, knockback, Player.whoAmI);
            }
        }
        return true;
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        if (!target.boss && Player.TryGetEffect(RogueLikeEffectType.InstaKill, out WorldEffect instaKill))
        {
            if (Main.rand.NextFloat() < instaKill.Count * CAConfigData.InstaKillChance)
            {
                modifiers.SetInstantKill();
            }
        }
        if (Player.TryGetEffect(RogueLikeEffectType.Knockback, out WorldEffect knockback))
        {
            modifiers.Knockback += knockback.Count * CAConfigData.KnockbackAmount;
        }
        if (Player.TryGetEffect(RogueLikeEffectType.Misfire, out WorldEffect misfire))
        {
            float chance = CAConfigData.MisfireBaseChance + (CAConfigData.MisfirePerStack * misfire.Count);
            if (Main.rand.NextFloat() < chance)
            {
                modifiers.FinalDamage *= 0;
                CombatText.NewText(target.getRect(), Color.Red, "Oops");
            }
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
            if (Player.HasEffect(RogueLikeEffectType.HurtFriendlies))
            {
                return true;
            }
        }

        return null;
    }

    public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
    {
        base.OnHitByProjectile(proj, hurtInfo);
        // proj.owner is a player index, so the npc that fired it can't be looked up from it
        if (proj.hostile && !proj.trap)
        {
            ModContent.GetInstance<BossChallengeSystem>().UpdateFights(fight => fight.Hits++);
            ApplyOnHitCurses();
            UseColdSnap();
        }
    }


    public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
    {
        if (npc.friendly)
        {
            return;
        }
        ModContent.GetInstance<BossChallengeSystem>().UpdateFights(fight => fight.Hits++);
        ApplyOnHitCurses();
        UseColdSnap();
    }

    void ApplyOnHitCurses()
    {
        if (Player.HasEffect(RogueLikeEffectType.FlammablePlayer))
        {
            Player.AddBuff(ModContent.BuffType<BurningRage>(), 60 * CAConfigData.BurningRageDuration);
            InGameLog.Debug("Burning Rage applied!");
        }
        if (Player.TryGetEffect(RogueLikeEffectType.LoseMoneyOnHit, out WorldEffect effect))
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
        if (Player.TryGetEffect(RogueLikeEffectType.DebuffOnHit, out WorldEffect debuffOnHit))
        {
            if (Main.rand.NextFloat() < CAConfigData.OnHitDebuffChance * debuffOnHit.Count)
            {
                Player.AddBuff(CursedAscensionSystem.DebuffList[Main.rand.Next(0, CursedAscensionSystem.DebuffList.Count)], CAConfigData.OnHitDebuffDuration * 60);
            }
        }
        if (Player.TryGetEffect(RogueLikeEffectType.GravFlip, out WorldEffect gravFlip))
        {
            if (Main.rand.NextFloat() < CAConfigData.GravFlipChance * gravFlip.Count)
            {
                // Vanilla resets gravDir every tick, forcedGravity keeps it flipped and counts itself down
                Player.forcedGravity = CAConfigData.GravFlipDuration * 60;
            }
        }
    }

    
    void UseColdSnap()
    {
        if (coldSnapCooldown > 0 || !Player.HasEffect(RogueLikeEffectType.FrostMoonReward))
        {
            return;
        }
        coldSnapCooldown = CAConfigData.ColdSnapCd * 60;
        SoundEngine.PlaySound(SoundID.Item30, Player.Center);
        foreach (NPC npc in Enemies.GetInRange(Player.Center, CAConfigData.ColdSnapRange))
        {
            if (!Enemies.IsBoss(npc))
            {
                npc.AddBuff(ModContent.BuffType<FrozenSolid>(), CAConfigData.ColdSnapDuration * 60);
            }
        }
    }

    public override bool ConsumableDodge(Player.HurtInfo info)
    {
        if (teslaShieldCooldown > 0 || !Player.HasEffect(RogueLikeEffectType.MartianReward))
        {
            return false;
        }
        teslaShieldCooldown = CAConfigData.TeslaShieldCd * 60;
        Player.SetImmuneTimeForAllTypes(Player.longInvince ? 120 : 80);
        SoundEngine.PlaySound(SoundID.Item94, Player.Center);
        foreach (NPC npc in Enemies.GetInRange(Player.Center, CAConfigData.TeslaShieldRange))
        {
            Enemies.Zap(Player, Player.Center, npc, CAConfigData.TeslaShieldDamage);
        }
        return true;
    }

    public override void ModifyHitNPCWithProj(Projectile proj, NPC target, ref NPC.HitModifiers modifiers)
    {
        if ((proj.sentry || ProjectileID.Sets.SentryShot[proj.type]) && Player.HasEffect(RogueLikeEffectType.OldOnesArmyReward))
        {
            modifiers.SourceDamage += CAConfigData.SentryDamageBoost;
        }
    }

    public override bool CanConsumeAmmo(Item weapon, Item ammo)
    {
        if (Player.HasEffect(RogueLikeEffectType.InfiniteAmmo))
        {
            return false;
        }
        return base.CanConsumeAmmo(weapon, ammo);
    }

    public override void ModifyHurt(ref Player.HurtModifiers modifiers)
    {
        //Probs fall damage
        if (modifiers.DamageSource.SourceOtherIndex == 0 && modifiers.HitDirection == 0)
        {
            if (Player.HasEffect(RogueLikeEffectType.DoubleJumpAndFall))
            {
                modifiers.FinalDamage *= CAConfigData.FallDamageIncrease;
            }
        }
    }

    public override void OnHurt(Player.HurtInfo info)
    {
        TryUseSecondLife(info.Damage);
        if (Network.IsClient && Player.whoAmI == Main.myPlayer && CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.SharedHealth))
        {
            ModPacket packet = Network.CreatePacket(NetMessageType.SharedDamage);
            packet.Write(info.Damage);
            packet.Send();
        }
    }

    void TryUseSecondLife(int damage)
    {
        if (Player.statLife - damage <= 0 && canPlayerRevive && Player.HasEffect(RogueLikeEffectType.SecondLife))
        {
            Player.statLife = Player.statLifeMax2;
            canPlayerRevive = false;
        }
    }

    public void TakeSharedDamage(Player source, int damage)
    {
        if (Player.dead)
        {
            return;
        }
        TryUseSecondLife(damage);
        Player.statLife -= damage;
        CombatText.NewText(Player.getRect(), CombatText.DamagedFriendly, damage);
        if (Player.statLife <= 0)
        {
            Player.KillMe(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral($"{Player.name} shared the pain of {source.name}")), damage, 0);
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
        float manaFlat = 0f;
        if (Player.TryGetEffect(RogueLikeEffectType.BonusFlatHealth, out WorldEffect flatHealth))
        {
            healthFlat = CAConfigData.FlatHealthAmount * flatHealth.Count;
        }
        if (Player.TryGetEffect(RogueLikeEffectType.BonusFlatMana, out WorldEffect flatMana))
        {
            manaFlat = CAConfigData.FlatManaAmount * flatMana.Count;
        }
        if (Player.TryGetEffect(RogueLikeEffectType.BonusPercentHealth, out WorldEffect multHealth))
        {
            healthMultiplier = 1 + (CAConfigData.PercentHealthAmount * multHealth.Count);
        }
        if (Player.HasEffect(RogueLikeEffectType.DoubleLifeAndRegen))
        {
            healthMultiplier *= 2;
        }
        if (Player.TryGetEffect(RogueLikeEffectType.GlassPlayer, out WorldEffect glass))
        {
            healthMultiplier -= glass.Count * CAConfigData.GlassPlayerMaxHealthReductionPer;
        }
        if (healthMultiplier <= 0)
        {
            healthMultiplier = 0.1f;
        }
        healthMultiplier *= MathF.Pow(1f - CAConfigData.FrailAmount, Player.GetStacks(RogueLikeEffectType.Frail));

        health = new StatModifier(healthAdditive, healthMultiplier, healthFlat);
        // The life bar divides by the number of hearts, so there always has to be at least one
        int minLife = 20 + Player.ConsumedLifeFruit / 4;
        if (health.ApplyTo(Player.statLifeMax) < minLife)
        {
            health = new StatModifier(1f, 0f, minLife);
        }
        OwnMaxLife = (int)health.ApplyTo(Player.statLifeMax);
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.SharedHealth))
        {
            foreach (Player ally in Main.ActivePlayers)
            {
                if (ally.whoAmI != Player.whoAmI)
                {
                    health.Flat += ally.GetModPlayer<RoguelikePlayer>().OwnMaxLife;
                }
            }
        }
        mana = new StatModifier(manaAdditive, manaMultiplier, manaFlat);
    }


    public override void ModifyLuck(ref float luck)
    {
        luck += CAConfigData.ExtraLuckAmount * Player.GetStacks(RogueLikeEffectType.ExtraLuck);
        luck -= CAConfigData.JinxedAmount * Player.GetStacks(RogueLikeEffectType.Jinxed);
    }

    public override void PreUpdateBuffs()
    {
        if (Player.whoAmI != Main.myPlayer || !ModContent.GetInstance<CursedAscensionSystem>().TryGetProgress(Player, out PlayerProgress progress))
        {
            return;
        }
        foreach (int buff in progress.PermanentBuffs)
        {
            Player.AddBuff(buff, 60);
        }
    }

    public override void PostUpdateMiscEffects()
    {
        foreach (var damageBoost in CAConfigData.DamageBoostEffects)
        {
            if (Player.TryGetEffect(damageBoost.Key, out WorldEffect effect))
            {
                ref StatModifier stat = ref Player.GetDamage(damageBoost.Value.damageClass);
                stat += damageBoost.Value.multiplier * effect.Count;
            }
        }
        if (Player.TryGetEffect(RogueLikeEffectType.DamageBoostAll, out WorldEffect allDamageEffect))
        {
            ref StatModifier allStat = ref Player.GetDamage<GenericDamageClass>();
            allStat += (allDamageEffect.Count * CAConfigData.AllDamageBoostAmount);

        }
        if (Player.TryGetEffect(RogueLikeEffectType.GlassPlayer, out WorldEffect glassPlayer))
        {
            ref StatModifier generic = ref Player.GetDamage<GenericDamageClass>();
            generic *= (glassPlayer.Count * CAConfigData.GlassPlayerDamageBoost);

        }

        if (Player.TryGetEffect(RogueLikeEffectType.ExtraSummonSlot, out WorldEffect extraSummonSlot))
        {
            Player.maxMinions += extraSummonSlot.Count;
        }
        if (Player.HasEffect(RogueLikeEffectType.DoubleSummonCount))
        {
            Player.maxMinions *= 2;
          //  InGameLog.Info(Player.maxMinions.ToString());
        }
        if (Player.HasEffect(RogueLikeEffectType.ScreenFade))
        {
            if (screenFadeCooldown > 0)
            {
                screenFadeCooldown--;
            }
            else if (Player.statLife * 2 < Player.statLifeMax2)
            {
                screenFadeCooldown = CAConfigData.ScreenFadeCD * 60;
                Player.AddBuff(BuffID.Obstructed, CAConfigData.ScreenFadeDuration * 60);
            }

        }
        if (Player.TryGetEffect(RogueLikeEffectType.FasterMining, out WorldEffect fasterMining))
        {
            Player.pickSpeed /= 1f + fasterMining.Count * CAConfigData.MineSpeed;
        }
        if (Player.TryGetEffect(RogueLikeEffectType.FasterPlacing, out WorldEffect fasterPlacing))
        {
            // By this point vanilla has turned tileSpeed into a use time multiplier, so lower is faster
            Player.tileSpeed /= 1f + fasterPlacing.Count * CAConfigData.PlaceSpeedAmount;
        }
        if (Player.TryGetEffect(RogueLikeEffectType.FishingPower, out WorldEffect fishingPower))
        {
            Player.fishingSkill += fishingPower.Count * CAConfigData.FishingPowerAmount;
        }
        if (Player.TryGetEffect(RogueLikeEffectType.ManaRegen, out WorldEffect manaRegen))
        {
            // manaRegen itself is recalculated from this straight after
            Player.manaRegenBonus += manaRegen.Count * CAConfigData.ManaRegenAmount;
        }
        if (Player.TryGetEffect(RogueLikeEffectType.Endurance, out WorldEffect endurance))
        {
            Player.endurance = 1f - (1f - Player.endurance) * MathF.Pow(1f - CAConfigData.EnduranceAmount, endurance.Count);
        }
        if (Player.TryGetEffect(RogueLikeEffectType.Movespeed, out WorldEffect moveSpeed))
        {
            Player.moveSpeed *= 1f + moveSpeed.Count * CAConfigData.MovespeedAmount;
        }
        if (Player.HasEffect(RogueLikeEffectType.DoubleJumpAndFall))
        {
            Player.jump *= 2;
        }
        if (Player.HasEffect(RogueLikeEffectType.OldOnesArmyReward))
        {
            Player.maxTurrets += CAConfigData.ExtraSentrySlots;
        }
        if (!Main.dayTime && Player.HasEffect(RogueLikeEffectType.PumpkinMoonReward))
        {
            Player.GetDamage<GenericDamageClass>() += CAConfigData.WitchingHourDamageBoost;
            Player.moveSpeed *= 1f + CAConfigData.WitchingHourMovespeed;
        }
        if (coldSnapCooldown > 0)
        {
            coldSnapCooldown--;
        }
        if (teslaShieldCooldown > 0)
        {
            teslaShieldCooldown--;
        }
        else if (Player.whoAmI == Main.myPlayer && Main.rand.NextBool(10) && Player.HasEffect(RogueLikeEffectType.MartianReward))
        {
            Dust.NewDustDirect(Player.position, Player.width, Player.height, DustID.Electric, Scale: 0.5f).noGravity = true;
        }
    }
    
    
    public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
    {
        if (Player.whoAmI == Main.myPlayer)
        {
            ModContent.GetInstance<BossChallengeSystem>().UpdateFights(fight => fight.IsFailed = true);
        }
    }

    public override void PostUpdate()
    {
        if (!wasDay && Main.dayTime)
        {
            canPlayerRevive = true;
        }
        wasDay = Main.dayTime;

        if (Player.whoAmI == Main.myPlayer)
        {
            if (Player.potionDelay > lastPotionDelay)
            {
                ModContent.GetInstance<BossChallengeSystem>().UpdateFights(fight => fight.HealingPotions++);
            }
            lastPotionDelay = Player.potionDelay;
            ModContent.GetInstance<CursedAscensionSystem>().UpdateAutoOpen(this);
            UpdateVisitedBiomes();
        }
    }

    void UpdateVisitedBiomes()
    {
        for (int i = 0; i < Biome.All.Count; i++)
        {
            if (!Biome.All[i].Contains(Player))
            {
                currentBiomes.Remove(i);
            }
            else if (currentBiomes.Add(i))
            {
                ModContent.GetInstance<DiscoverySystem>().Discover(DiscoveryType.Biome, i);
                ModContent.GetInstance<SideObjectiveSystem>().AddProgress<VisitObjective>(i);
            }
        }
    }

    public override void ModifyCaughtFish(Item fish)
    {
        ModContent.GetInstance<DiscoverySystem>().OnCaught(fish);
        ModContent.GetInstance<SideObjectiveSystem>().AddProgress<CatchObjective>(fish.type, fish.stack);
    }


    public override void NaturalLifeRegen(ref float regen)
    {
        if (Player.TryGetEffect(RogueLikeEffectType.HealthRegen, out WorldEffect lifeRegen))
        {
            float amount = CAConfigData.HealthRegenAmount * lifeRegen.Count;
            regen += amount;
        }
        if (Player.HasEffect(RogueLikeEffectType.DoubleLifeAndRegen))
        {
            regen *= 2;
        }

    }
    
    

    public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
    {
        base.ModifyManaCost(item, ref reduce, ref mult);
        if (Player.TryGetEffect(RogueLikeEffectType.AdditionalManaCostPercent, out WorldEffect manaCost))
        {
            mult += manaCost.Count * CAConfigData.ExtraManaCostMultiplier;
        }
        mult *= MathF.Pow(1f - CAConfigData.ThriftyCasterAmount, Player.GetStacks(RogueLikeEffectType.ThriftyCaster));
    }
}