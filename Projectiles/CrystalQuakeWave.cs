using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension.Projectiles;

public class CrystalQuakeWave : ModProjectile
{
    const int duration = 30;

    public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.RainbowRodBullet}";
    float Radius => CAConfigData.CrystalQuakeRange * 16f * (1f - Projectile.timeLeft / (float)duration);

    public override void SetDefaults()
    {
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.friendly = true;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.penetrate = -1;
        Projectile.timeLeft = duration;
        Projectile.DamageType = DamageClass.Generic;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = -1;
    }

    public override void AI()
    {
        for (float i = 0; i < 1f; i += 0.025f)
        {
            Vector2 direction = (i * MathHelper.TwoPi).ToRotationVector2();
            float hue = MathHelper.Lerp(0.52f, 0.92f, (i * 3f + Projectile.timeLeft / (float)duration) % 1f);
            Dust.NewDustPerfect(Projectile.Center + direction * Radius, DustID.RainbowMk2, direction * 2f, 0, Main.hslToRgb(hue, 1f, 0.7f), 1.3f).noGravity = true;
        }
    }

    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
    {
        return Vector2.Distance(Projectile.Center, targetHitbox.ClosestPointInRect(Projectile.Center)) <= Radius;
    }

    public override bool PreDraw(ref Color lightColor) => false;
}
