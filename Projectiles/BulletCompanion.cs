using Microsoft.Xna.Framework;
using Terraria;
namespace CursedAscension.Projectiles;

public abstract class BulletCompanion : Companion
{
    protected abstract int Ammo { get; }
    protected abstract float ShotsPerSecond { get; }
    protected abstract Vector2 GetIdleOffset();
    protected abstract void Face(Vector2 direction);

    public override bool? CanDamage() => false;

    protected override void Move(Player player)
    {
        Vector2 idlePosition = player.Center + GetIdleOffset();
        Projectile.Center = Projectile.WithinRange(idlePosition, 2000f) ? Vector2.Lerp(Projectile.Center, idlePosition, 0.12f) : idlePosition;
        int target = Projectile.FindTargetWithLineOfSight();
        Vector2 direction = target == -1 ? new Vector2(player.direction, 0f) : Projectile.DirectionTo(Main.npc[target].Center);
        Face(direction);
        if (target == -1 || Projectile.owner != Main.myPlayer || ++Projectile.localAI[0] < 60f / ShotsPerSecond)
        {
            return;
        }
        Projectile.localAI[0] = 0f;
        player.GetModPlayer<BossRewardPlayer>().Fire(Ammo, Projectile.Center, direction * 12f, Projectile.damage);
    }
}
