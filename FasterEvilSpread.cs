using System.Collections.Generic;
using CursedAscension;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

public class FasterEvilSpread : GlobalTile
{
    static readonly HashSet<int> EvilTiles = new HashSet<int> {
        // Corruption
        TileID.Ebonstone,
        TileID.CorruptGrass,
        TileID.Ebonsand,
        TileID.CorruptIce,

        // Crimson
        TileID.Crimstone,
        TileID.CrimsonGrass,
        TileID.Crimsand,
        TileID.FleshIce,

        // Hallow
        TileID.Pearlstone,
        TileID.HallowedGrass,
        TileID.Pearlsand,
        TileID.HallowedIce
    };

    public override void RandomUpdate(int i, int j, int type)
    {
        base.RandomUpdate(i, j, type);
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.FasterInfection))
        {
            if (!EvilTiles.Contains(type))
            {
                return;
            }
            int extraSpreads = (int)CAConfigData.FasterInfectionRate / 100;
            float remainderChance = (CAConfigData.FasterInfectionRate % 100) / 100f;
            for (int k = 0; k < extraSpreads; k++)
            {
                WorldGen.SpreadInfectionToNearbyTile(i, j, type);
            }
            if (Main.rand.NextFloat() < remainderChance)
            {
                WorldGen.SpreadInfectionToNearbyTile(i, j, type);
            }
        }

    }
}