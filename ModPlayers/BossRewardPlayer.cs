using CursedAscension.Buffs;
using CursedAscension.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension;

public class BossRewardPlayer : ModPlayer
{
    static readonly int[] Slimes = {
        NPCID.BlueSlime, NPCID.MotherSlime, NPCID.LavaSlime, NPCID.DungeonSlime, NPCID.CorruptSlime, NPCID.IlluminantSlime, NPCID.Slimer, NPCID.Gastropod,
        NPCID.ToxicSludge, NPCID.IceSlime, NPCID.Crimslime, NPCID.SpikedIceSlime, NPCID.SpikedJungleSlime, NPCID.UmbrellaSlime, NPCID.RainbowSlime,
        NPCID.SlimeMasked, NPCID.SlimeRibbonWhite, NPCID.SlimeRibbonYellow, NPCID.SlimeRibbonGreen, NPCID.SlimeRibbonRed, NPCID.SandSlime, NPCID.ShimmerSlime, NPCID.GoldenSlime
    };

    public Vector2 DecoyCenter;
    public int DecoyTime = 0;

    int decoyCooldown = 0;
    int crushingBlowCooldown = 0;
    int fallenTiles = 0;
    bool isHanging = false;

    public Projectile Fire(int type, Vector2 position, Vector2 velocity, int damage, float ai0 = 0f, float ai1 = 0f)
    {
        Projectile projectile = Projectile.NewProjectileDirect(Player.GetSource_FromThis(), position, velocity, type, damage, 1f, Player.whoAmI, ai0, ai1);
        projectile.DamageType = DamageClass.Generic;
        return projectile;
    }

    int GetDamage(int damage) => (int)Player.GetTotalDamage(DamageClass.Generic).ApplyTo(damage);

    public override void PreUpdate()
    {
        if (DecoyTime > 0)
        {
            DecoyTime--;
        }
        if (decoyCooldown > 0)
        {
            decoyCooldown--;
        }
        if (crushingBlowCooldown > 0)
        {
            crushingBlowCooldown--;
        }
    }

    public override void PostUpdateEquips()
    {
        if (Player.HasEffect(RogueLikeEffectType.FriendlySlimes))
        {
            foreach (int slime in Slimes)
            {
                Player.npcTypeNoAggro[slime] = true;
            }
        }
        if (Player.HasEffect(RogueLikeEffectType.EmpressReward))
        {
            Player.empressBrooch = true;
        }
    }

    public override void PostUpdateMiscEffects()
    {
        isHanging = Player.grappling[0] >= 0;
        if (Player.statLife * 2 < Player.statLifeMax2 && Player.HasEffect(RogueLikeEffectType.EyeReward))
        {
            Player.GetDamage<GenericDamageClass>() += CAConfigData.CrazedFrenzyBoost;
            Player.moveSpeed *= 1f + CAConfigData.CrazedFrenzyBoost;
        }
        if (isHanging && Player.HasEffect(RogueLikeEffectType.PlaneterraReward))
        {
            Player.GetDamage<GenericDamageClass>() += CAConfigData.RootedDamageBoost;
        }
        if (Player.HasEffect(RogueLikeEffectType.DukeFishronReward))
        {
            Player.AddBuff(BuffID.Wet, 2);
            Player.ignoreWater = true;
            if ((Player.wet && !Player.lavaWet) || Player.ZoneRain)
            {
                Player.moveSpeed *= 1f + CAConfigData.StormChaserBoost;
                Player.GetAttackSpeed<GenericDamageClass>() += CAConfigData.StormChaserBoost;
            }
        }
    }

    public override void UpdateLifeRegen()
    {
        if (isHanging && Player.HasEffect(RogueLikeEffectType.PlaneterraReward))
        {
            Player.lifeRegen += 2 * CAConfigData.RootedRegen;
        }
    }

    public override void PostUpdate()
    {
        if (Player.whoAmI != Main.myPlayer)
        {
            return;
        }
        foreach (Companion companion in Mod.GetContent<Companion>())
        {
            companion.SpawnMissing(Player);
        }
        UpdateCrystalQuake();
    }

    void UpdateCrystalQuake()
    {
        if (Player.velocity.Y != 0f)
        {
            fallenTiles = (int)((Player.position.Y / 16f - Player.fallStart) * Player.gravDir);
            return;
        }
        if (fallenTiles >= CAConfigData.CrystalQuakeMinFall && !isHanging && !Player.dead && Player.HasEffect(RogueLikeEffectType.QueenSlimeReward))
        {
            SoundEngine.PlaySound(SoundID.Item167, Player.Center);
            Fire(ModContent.ProjectileType<CrystalQuakeWave>(), Player.Bottom, Vector2.Zero, GetDamage(CAConfigData.CrystalQuakeDamage));
        }
        fallenTiles = 0;
    }

    public override bool FreeDodge(Player.HurtInfo info)
    {
        if (!Player.HasEffect(RogueLikeEffectType.BrainReward) || Main.rand.NextFloat() >= CAConfigData.MindGamesChance)
        {
            return false;
        }
        Player.SetImmuneTimeForAllTypes(Player.longInvince ? 120 : 80);
        SoundEngine.PlaySound(SoundID.Item8, Player.Center);
        foreach (NPC npc in Enemies.GetInRange(Player.Center, CAConfigData.MindGamesRange))
        {
            npc.AddBuff(BuffID.Confused, CAConfigData.MindGamesConfuse * 60);
        }
        return true;
    }

    public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
    {
        if (!npc.friendly)
        {
            UseOnHitRewards();
        }
    }

    public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
    {
        if (proj.hostile && !proj.trap)
        {
            UseOnHitRewards();
        }
    }

    void UseOnHitRewards()
    {
        if (Player.HasEffect(RogueLikeEffectType.BeeReward))
        {
            for (int i = 0; i < CAConfigData.AngryHiveBees; i++)
            {
                Fire(Player.beeType(), Player.Center, Main.rand.NextVector2Circular(4f, 4f), Player.beeDamage(GetDamage(CAConfigData.AngryHiveDamage)));
            }
        }
        if (decoyCooldown <= 0 && Player.HasEffect(RogueLikeEffectType.LunaticReward))
        {
            decoyCooldown = CAConfigData.DecoyCd * 60;
            Fire(ModContent.ProjectileType<Decoy>(), Player.Center, Vector2.Zero, 0);
        }
    }

    public override bool Shoot(Item item, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        bool canDouble = damage > 0 && !item.channel && !item.sentry && !item.CountsAsClass(DamageClass.Summon) && !ContentSamples.ProjectilesByType[type].ownerHitCheck;
        if (canDouble && Player.HasEffect(RogueLikeEffectType.TwinsRewards) && Main.rand.NextFloat() < CAConfigData.TwinshotChance)
        {
            Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.15f), type, damage, knockback, Player.whoAmI);
        }
        return true;
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        if (crushingBlowCooldown <= 0 && modifiers.DamageType.IsWeaponHit() && Player.HasEffect(RogueLikeEffectType.SkeletronPrimeReward))
        {
            crushingBlowCooldown = CAConfigData.CrushingBlowCd * 60;
            modifiers.FinalDamage *= CAConfigData.CrushingBlowMultiplier;
            CombatText.NewText(target.getRect(), Color.OrangeRed, "Crushed");
            SoundEngine.PlaySound(SoundID.Item22, target.Center);
        }
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (!hit.DamageType.IsWeaponHit() || !target.CanBeChasedBy())
        {
            return;
        }
        if (Player.HasEffect(RogueLikeEffectType.EmpressNightReward) && Main.rand.NextFloat() < CAConfigData.PrismaticBoltsChance)
        {
            int damage = (int)(damageDone * CAConfigData.PrismaticBoltsDamage);
            Fire(ModContent.ProjectileType<PrismaticBolt>(), Player.Center, Main.rand.NextVector2CircularEdge(8f, 8f), damage, target.whoAmI);
        }
        if (!Enemies.IsBoss(target) && Player.HasEffect(RogueLikeEffectType.DeerReward) && Main.rand.NextFloat() < CAConfigData.ShadowHandsChance)
        {
            target.AddBuff(ModContent.BuffType<ShadowGrip>(), CAConfigData.ShadowHandsDuration * 60);
            for (int i = 0; i < 2; i++)
            {
                Projectile.RandomizeInsanityShadowFor(target, false, out Vector2 position, out Vector2 velocity, out float ai0, out float ai1);
                Fire(ProjectileID.InsanityShadowFriendly, position, velocity, GetDamage(CAConfigData.ShadowHandsDamage), ai0, ai1);
            }
        }
    }
}
