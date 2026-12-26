using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
namespace CursedAscension.Projectiles;

public class BoneHand : Companion
{
    public override string Texture => $"Terraria/Images/NPC_{NPCID.SkeletronHand}";
    protected override RogueLikeEffectType Effect => RogueLikeEffectType.SkeletronReward;
    protected override int Damage => CAConfigData.BoneGuardDamage;
    protected override int GetMaxCount(Player player) => 2;

    public override void SetDefaults()
    {
        base.SetDefaults();
        Projectile.width = 32;
        Projectile.height = 32;
        Projectile.scale = 0.6f;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = 30;
    }

    protected override void Move(Player player)
    {
        float angle = player.miscCounterNormalized * MathHelper.TwoPi * 2f + Index * MathHelper.Pi;
        Projectile.Center = player.Center + angle.ToRotationVector2() * 80f;
        Projectile.rotation = angle + MathHelper.PiOver2;
        Projectile.spriteDirection = Index == 0 ? 1 : -1;
    }
}
