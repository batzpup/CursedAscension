using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension;

public class ProjectileChanges : GlobalProjectile
{

    public override bool? CanHitNPC(Projectile projectile, NPC target)
    {
        if (target.friendly && CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.HurtFriendlies))
        {
            return true;
        }
        return base.CanHitNPC(projectile, target);
    }

    public override void AI(Projectile projectile)
    {
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.InfinitePierce))
        {
            projectile.penetrate = -1;
        }
        base.AI(projectile);
    }
}