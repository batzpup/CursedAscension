using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension.Projectiles;

public class Shade : ModProjectile
{
    public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.RainbowRodBullet}";
    int NpcType => (int)Projectile.ai[0];

    public override void SetDefaults()
    {
        Projectile.width = 30;
        Projectile.height = 30;
        Projectile.friendly = true;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.netImportant = true;
        Projectile.penetrate = -1;
        Projectile.timeLeft = CAConfigData.ShadeDuration * 60;
        Projectile.DamageType = DamageClass.Generic;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 30;
    }

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];
        if (!player.active || player.dead)
        {
            Projectile.Kill();
            return;
        }
        int target = Projectile.FindTargetWithLineOfSight();
        Vector2 destination = target == -1 ? player.Center + new Vector2(0f, -60f) : Main.npc[target].Center;
        if (!Projectile.WithinRange(player.Center, 2000f))
        {
            Projectile.Center = player.Center;
        }
        if (target != -1 || !Projectile.WithinRange(destination, 80f))
        {
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, Projectile.DirectionTo(destination) * 9f, 0.06f);
        }
        Projectile.spriteDirection = Projectile.velocity.X > 0f ? 1 : -1;
        if (++Projectile.frameCounter >= 6)
        {
            Projectile.frameCounter = 0;
            Projectile.frame = (Projectile.frame + 1) % Main.npcFrameCount[NpcType];
        }
        Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Shadowflame, Alpha: 150).noGravity = true;
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Main.instance.LoadNPC(NpcType);
        Texture2D texture = TextureAssets.Npc[NpcType].Value;
        Rectangle frame = texture.Frame(1, Main.npcFrameCount[NpcType], 0, Projectile.frame);
        SpriteEffects effects = Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, new Color(45, 10, 80, 180), 0f, frame.Size() / 2f, 1f, effects);
        return false;
    }
}
