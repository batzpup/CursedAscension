using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
namespace CursedAscension.Projectiles;

public class ProbeCompanion : BulletCompanion
{
    public override string Texture => $"Terraria/Images/NPC_{NPCID.Probe}";
    protected override RogueLikeEffectType Effect => RogueLikeEffectType.DestroyerReward;
    protected override int Ammo => ProjectileID.MiniRetinaLaser;
    protected override int Damage => CAConfigData.ProbeSwarmDamage;
    protected override float ShotsPerSecond => CAConfigData.ProbeSwarmShotsPerSecond;

    protected override int GetMaxCount(Player player)
    {
        float missingHealth = 1f - (float)player.statLife / player.statLifeMax2;
        return Math.Clamp(1 + (int)(missingHealth * CAConfigData.ProbeSwarmMaxProbes), 1, CAConfigData.ProbeSwarmMaxProbes);
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 28;
        Projectile.height = 28;
        Projectile.scale = 0.8f;
    }

    protected override Vector2 GetIdleOffset()
    {
        float side = Index % 2 == 0 ? 1f : -1f;
        return new Vector2(side * (40f + Index / 2 * 35f), -50f - Index / 2 * 20f);
    }

    protected override void Face(Vector2 direction)
    {
        // The sprite faces left
        Projectile.spriteDirection = direction.X > 0f ? -1 : 1;
        Projectile.rotation = direction.ToRotation() + (direction.X > 0f ? 0f : MathHelper.Pi);
    }
}
