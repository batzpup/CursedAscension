using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
namespace CursedAscension.Projectiles;

public abstract class Companion : ModProjectile
{
    protected abstract RogueLikeEffectType Effect { get; }
    protected abstract int Damage { get; }
    protected abstract int GetMaxCount(Player player);
    protected abstract void Move(Player player);

    protected int Index => (int)Projectile.ai[0];

    protected void Animate()
    {
        if (++Projectile.frameCounter >= 5)
        {
            Projectile.frameCounter = 0;
            Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
        }
    }

    public override void SetDefaults()
    {
        Projectile.friendly = true;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.netImportant = true;
        Projectile.penetrate = -1;
        Projectile.DamageType = DamageClass.Generic;
    }

    public int GetCount(Player player)
    {
        return player.dead || !player.HasEffect(Effect) ? 0 : GetMaxCount(player);
    }

    public void SpawnMissing(Player player)
    {
        int count = GetCount(player);
        if (player.ownedProjectileCounts[Type] >= count)
        {
            return;
        }
        bool[] isTaken = new bool[count];
        foreach (Projectile projectile in Main.ActiveProjectiles)
        {
            if (projectile.owner == player.whoAmI && projectile.type == Type && projectile.ai[0] < count)
            {
                isTaken[(int)projectile.ai[0]] = true;
            }
        }
        for (int i = 0; i < count; i++)
        {
            if (!isTaken[i])
            {
                Projectile.NewProjectile(player.GetSource_FromThis(), player.Center, Vector2.Zero, Type, Damage, 2f, player.whoAmI, i);
            }
        }
    }

    public override void AI()
    {
        Player player = Main.player[Projectile.owner];
        if (!player.active || (Projectile.owner == Main.myPlayer && Index >= GetCount(player)))
        {
            Projectile.Kill();
            return;
        }
        Projectile.timeLeft = 2;
        Projectile.damage = (int)player.GetTotalDamage(DamageClass.Generic).ApplyTo(Damage);
        Move(player);
    }
}
