using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
namespace CursedAscension.Projectiles;

public class DroneCompanion : BulletCompanion
{
    public override string Texture => $"Terraria/Images/Projectile_{ProjectileID.UFOMinion}";
    protected override RogueLikeEffectType Effect => RogueLikeEffectType.TurretPet;
    protected override int Ammo => ProjectileID.Bullet;
    protected override int Damage => CAConfigData.DroneDamage;
    protected override float ShotsPerSecond => CAConfigData.DroneShotsPerSecond;
    protected override int GetMaxCount(Player player) => 1;
    protected override Vector2 GetIdleOffset() => new(0f, -80f);

    public override void SetStaticDefaults()
    {
        Main.projFrames[Type] = Main.projFrames[ProjectileID.UFOMinion];
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 32;
        Projectile.height = 24;
    }

    protected override void Face(Vector2 direction)
    {
        Projectile.rotation = direction.X * 0.15f;
        Animate();
    }
}
