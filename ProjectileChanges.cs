using System;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CursedAscension;

public class ProjectileChanges : GlobalProjectile
{
    public override bool InstancePerEntity => true;
    bool isBlessedByArtemis = false;
    uint lastSpeedUp = 0;
    int bouncesLeft = -1;
    int bouncedOff = -1;

    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        if (!CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.InfiniteEnemyPierce) || source is not EntitySource_Parent parent)
        {
            return;
        }
        isBlessedByArtemis = parent.Entity switch {
            NPC npc => !npc.friendly,
            Projectile parentProjectile => parentProjectile.GetGlobalProjectile<ProjectileChanges>().isBlessedByArtemis,
            _ => false
        };
    }

    public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
    {
        bitWriter.WriteBit(isBlessedByArtemis);
    }

    public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
    {
        isBlessedByArtemis = bitReader.ReadBit();
    }

    public override bool? CanHitNPC(Projectile projectile, NPC target)
    {
        if (target.whoAmI == bouncedOff)
        {
            return false;
        }
        if (projectile.friendly && target.friendly && Main.player[projectile.owner].HasEffect(RogueLikeEffectType.HurtFriendlies))
        {
            return true;
        }
        return base.CanHitNPC(projectile, target);
    }

    public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
    {
        Player player = Main.player[projectile.owner];
        if (bouncesLeft == -1)
        {
            bouncesLeft = player.GetStacks(RogueLikeEffectType.Ricochet);
        }
        if (bouncesLeft == 0 || projectile.owner != Main.myPlayer || player.heldProj == projectile.whoAmI || !projectile.CountsAsClass(DamageClass.Ranged))
        {
            return;
        }
        NPC next = Enemies.GetNearest(target, CAConfigData.RicochetRangeAmount).FirstOrDefault();
        if (next == null)
        {
            return;
        }
        Vector2 velocity = target.DirectionTo(next.Center) * Math.Max(projectile.velocity.Length(), 8f);
        Projectile bounce = Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), target.Center, velocity, projectile.type, projectile.damage, projectile.knockBack, projectile.owner);
        bounce.DamageType = projectile.DamageType;
        bounce.noDropItem = true;
        ProjectileChanges changes = bounce.GetGlobalProjectile<ProjectileChanges>();
        changes.bouncesLeft = bouncesLeft - 1;
        changes.bouncedOff = target.whoAmI;
        bouncesLeft = 0;
    }

    public override void AI(Projectile projectile)
    {
        if (projectile.friendly && Main.player[projectile.owner].HasEffect(RogueLikeEffectType.InfinitePierce))
        {
            projectile.penetrate = -1;
        }
        if (isBlessedByArtemis && projectile.hostile)
        {
            projectile.penetrate = -1;
            projectile.tileCollide = false;
        }
        base.AI(projectile);
    }

    public override void PostAI(Projectile projectile)
    {
        if (lastSpeedUp == Main.GameUpdateCount || !(projectile.minion || projectile.sentry) || !Main.player[projectile.owner].TryGetEffect(RogueLikeEffectType.FasterSummons, out WorldEffect fasterSummons))
        {
            return;
        }
        lastSpeedUp = Main.GameUpdateCount;
        double speed = fasterSummons.Count * CAConfigData.FasterSummonAmount;
        int extraUpdates = (int)((Main.GameUpdateCount + 1) * speed) - (int)(Main.GameUpdateCount * speed);
        if (extraUpdates <= 0)
        {
            return;
        }
        if (projectile.minion && projectile.numUpdates == -1 && projectile.type != ProjectileID.StardustDragon1 && projectile.type != ProjectileID.StardustDragon4)
        {
            Player owner = Main.player[projectile.owner];
            owner.numMinions--;
            owner.slotsMinions -= projectile.minionSlots;
        }
        projectile.numUpdates += extraUpdates;
        projectile.timeLeft += extraUpdates;
    }
}
