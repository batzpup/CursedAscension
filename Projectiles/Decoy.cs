using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension.Projectiles;

public class Decoy : ModProjectile
{
    const float Opacity = 0.8f;
    public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.RainbowRodBullet}";

    public override void SetDefaults()
    {
        Projectile.width = Player.defaultWidth;
        Projectile.height = Player.defaultHeight;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.penetrate = -1;
        Projectile.timeLeft = CAConfigData.DecoyFuse * 60;
    }

    public override void AI()
    {
        BossRewardPlayer modPlayer = Main.player[Projectile.owner].GetModPlayer<BossRewardPlayer>();
        modPlayer.DecoyCenter = Projectile.Center;
        modPlayer.DecoyTime = 2;
    }

    public override void OnKill(int timeLeft)
    {
        SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
        for (int i = 0; i < 40; i++)
        {
            Dust.NewDustPerfect(Projectile.Center, DustID.IceTorch, Main.rand.NextVector2Circular(10f, 10f), Scale: 2f).noGravity = true;
        }
        if (Projectile.owner != Main.myPlayer)
        {
            return;
        }
        Player player = Main.player[Projectile.owner];
        foreach (NPC npc in Enemies.GetInRange(Projectile.Center, CAConfigData.DecoyRange))
        {
            player.ApplyDamageToNPC(npc, CAConfigData.DecoyDamage, 6f, npc.Center.X < Projectile.Center.X ? -1 : 1);
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Player player = Main.player[Projectile.owner];
        (float opacity, int immuneAlpha, bool invis) = (player.opacityForAnimation, player.immuneAlpha, player.invis);
        // Vanilla hides the skin, eyes and hair of see-through players unless this is set, and blinks them after a hit
        player.opacityForAnimation = Opacity;
        player.immuneAlpha = 0;
        player.invis = false;
        Main.PlayerRenderer.DrawPlayer(Main.Camera, player, Projectile.position, 0f, player.fullRotationOrigin, 1f - Opacity);
        (player.opacityForAnimation, player.immuneAlpha, player.invis) = (opacity, immuneAlpha, invis);
        return false;
    }
}
