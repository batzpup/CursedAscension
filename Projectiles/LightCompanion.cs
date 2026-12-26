using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
namespace CursedAscension.Projectiles;

public class LightCompanion : Companion
{
    public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.Wisp}";
    protected override RogueLikeEffectType Effect => RogueLikeEffectType.FreeLightPet;
    protected override int Damage => 0;
    protected override int GetMaxCount(Player player) => 1;

    public override void SetStaticDefaults()
    {
        Main.projFrames[Type] = Main.projFrames[ProjectileID.Wisp];
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 20;
        Projectile.height = 26;
    }

    public override bool? CanDamage() => false;

    protected override void Move(Player player)
    {
        Vector2 idlePosition = player.Center + new Vector2(-player.direction * 40f, -45f);
        Projectile.Center = Projectile.WithinRange(idlePosition, 2000f) ? Vector2.Lerp(Projectile.Center, idlePosition, 0.1f) : idlePosition;
        Projectile.spriteDirection = player.direction;
        Animate();
        Lighting.AddLight(Projectile.Center, 1.8f, 1.8f, 1.6f);
    }
}
