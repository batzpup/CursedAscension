using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
namespace CursedAscension;

public static class RandomPicks
{
    public static readonly int[] Buffs = {
        BuffID.ObsidianSkin,
        BuffID.Regeneration,
        BuffID.Swiftness,
        BuffID.Gills,
        BuffID.Ironskin,
        BuffID.ManaRegeneration,
        BuffID.MagicPower,
        BuffID.Spelunker,
        BuffID.Shine,
        BuffID.NightOwl,
        BuffID.Thorns,
        BuffID.Archery,
        BuffID.Hunter,
        BuffID.Mining,
        BuffID.Heartreach,
        BuffID.Builder,
        BuffID.Titan,
        BuffID.Flipper,
        BuffID.Summoning,
        BuffID.Dangersense,
        BuffID.AmmoReservation,
        BuffID.Lifeforce,
        BuffID.Endurance,
        BuffID.Rage,
        BuffID.Wrath,
        BuffID.Fishing,
        BuffID.Sonar,
        BuffID.Crate,
        BuffID.Warmth,
    };

    public static readonly int[] GroundMounts = {
        MountID.Bunny,
        MountID.Slime,
        MountID.Turtle,
        MountID.Scutlix,
        MountID.Unicorn,
        MountID.Basilisk,
        MountID.Flamingo,
        MountID.PaintedHorse,
        MountID.MajesticHorse,
        MountID.DarkHorse,
        MountID.PogoStick,
        MountID.SpookyWood,
        MountID.Santank,
        MountID.WallOfFleshGoat,
        MountID.Wolf,
    };

    public static readonly int[] FlyingMounts = {
        MountID.Rudolph,
        MountID.Pigron,
        MountID.Bee,
        MountID.UFO,
        MountID.CuteFishron,
        MountID.WitchBroom,
        MountID.PirateShip,
        MountID.DarkMageBook,
        MountID.QueenSlime,
    };

    public static string GetMountName(int mount) => Lang.GetBuffName(Mount.mounts[mount].buff);

    public static int PickMount(Player player, RogueLikeEffectType type, int current, int[] mounts)
    {
        if (!player.HasEffect(type))
        {
            return MountID.None;
        }
        return current == MountID.None ? Main.rand.Next(mounts) : current;
    }

    public static void PickBuffs(Player player, List<int> buffs)
    {
        int count = player.TryGetEffect(RogueLikeEffectType.RandomPermBuff, out WorldEffect effect) ? effect.Count : 0;
        while (buffs.Count > count)
        {
            buffs.RemoveAt(buffs.Count - 1);
        }
        while (buffs.Count < count && buffs.Count < Buffs.Length)
        {
            buffs.Add(Main.rand.Next(Buffs.Except(buffs).ToList()));
        }
    }
}
