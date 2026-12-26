using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension.Projectiles;

public class PrismaticBolt : ModProjectile
{
    const int duration = 240;
    const int homingDelay = 15;

    public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.RainbowRodBullet}";
    static Color RainbowColor => Main.hslToRgb(Main.GlobalTimeWrappedHourly % 1f, 1f, 0.6f);

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.TrailCacheLength[Type] = 20;
        ProjectileID.Sets.TrailingMode[Type] = 3;
        ProjectileID.Sets.CultistIsResistantTo[Type] = true;
    }

    public override void SetDefaults()
    {
        Projectile.width = 16;
        Projectile.height = 16;
        Projectile.friendly = true;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.timeLeft = duration;
        Projectile.DamageType = DamageClass.Generic;
    }

    public override void AI()
    {
        Projectile.rotation = Projectile.velocity.ToRotation();
        Lighting.AddLight(Projectile.Center, RainbowColor.ToVector3() * 0.6f);
        if (duration - Projectile.timeLeft < homingDelay)
        {
            return;
        }
        NPC target = Main.npc[(int)Projectile.ai[0]];
        if (!target.CanBeChasedBy(Projectile))
        {
            int newTarget = Projectile.FindTargetWithLineOfSight();
            if (newTarget == -1)
            {
                return;
            }
            Projectile.ai[0] = newTarget;
            target = Main.npc[newTarget];
        }
        Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(target.Center) * 18f, 0.12f);
    }

    public override bool PreDraw(ref Color lightColor)
    {
        default(RainbowRodDrawer).Draw(Projectile);
        Texture2D texture = TextureAssets.Projectile[Type].Value;
        Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, RainbowColor with { A = 0 }, Projectile.rotation, texture.Size() / 2f, 1f, SpriteEffects.None);
        return false;
    }

    public override void OnKill(int timeLeft)
    {
        for (float i = 0; i < 1f; i += 0.1f)
        {
            Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, (i * MathHelper.TwoPi).ToRotationVector2() * 3f, 0, Main.hslToRgb(i, 1f, 0.6f)).noGravity = true;
        }
    }
}
