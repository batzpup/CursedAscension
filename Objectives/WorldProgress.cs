using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using BiomeTags = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using EventTags = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Events;
using InvasionTags = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions;
namespace CursedAscension;

public static class WorldProgress
{
    const float MinDropRate = 0.1f;

    static readonly IBestiaryInfoElement[] InvasionSpawns = {
        InvasionTags.Goblins, InvasionTags.Pirates, InvasionTags.Martian, InvasionTags.PumpkinMoon, InvasionTags.FrostMoon, InvasionTags.OldOnesArmy,
    };

    static readonly IBestiaryInfoElement[] EventSpawns = {
        EventTags.BloodMoon, EventTags.Eclipse, EventTags.Rain, EventTags.Blizzard, EventTags.WindyDay, EventTags.SlimeRain,
        EventTags.Sandstorm, EventTags.Halloween, EventTags.Christmas, EventTags.Party,
    };

    static readonly (int item, Biome biome)[] Fish = {
        (ItemID.Bass, null),
        (ItemID.AtlanticCod, Biome.Snow),
        (ItemID.FrostMinnow, Biome.Snow),
        (ItemID.Trout, Biome.Ocean),
        (ItemID.Tuna, Biome.Ocean),
        (ItemID.RedSnapper, Biome.Ocean),
        (ItemID.DoubleCod, Biome.Jungle),
        (ItemID.NeonTetra, Biome.Jungle),
        (ItemID.VariegatedLardfish, Biome.UndergroundJungle),
        (ItemID.ArmoredCavefish, Biome.Caverns),
        (ItemID.SpecularFish, Biome.Caverns),
        (ItemID.Damselfish, Biome.Space),
        (ItemID.Ebonkoi, Biome.Corruption),
        (ItemID.Hemopiranha, Biome.Crimson),
        (ItemID.CrimsonTigerfish, Biome.Crimson),
        (ItemID.PrincessFish, Biome.Hallow),
    };

    static readonly (int item, int hardmodeItem, Biome biome)[] Crates = {
        (ItemID.WoodenCrate, ItemID.WoodenCrateHard, null),
        (ItemID.IronCrate, ItemID.IronCrateHard, null),
        (ItemID.GoldenCrate, ItemID.GoldenCrateHard, null),
        (ItemID.JungleFishingCrate, ItemID.JungleFishingCrateHard, Biome.Jungle),
        (ItemID.FrozenCrate, ItemID.FrozenCrateHard, Biome.Snow),
        (ItemID.OceanCrate, ItemID.OceanCrateHard, Biome.Ocean),
        (ItemID.OasisCrate, ItemID.OasisCrateHard, Biome.Desert),
        (ItemID.CorruptFishingCrate, ItemID.CorruptFishingCrateHard, Biome.Corruption),
        (ItemID.CrimsonFishingCrate, ItemID.CrimsonFishingCrateHard, Biome.Crimson),
        (ItemID.DungeonFishingCrate, ItemID.DungeonFishingCrateHard, Biome.Dungeon),
        (ItemID.FloatingIslandFishingCrate, ItemID.FloatingIslandFishingCrateHard, Biome.Space),
        (ItemID.HallowedFishingCrate, ItemID.HallowedFishingCrateHard, Biome.Hallow),
        (ItemID.LavaCrate, ItemID.LavaCrateHard, Biome.Underworld),
    };

    static readonly (int item, Biome biome)[] Harvestables = {
        (ItemID.Wood, Biome.Forest),
        (ItemID.StoneBlock, Biome.Forest),
        (ItemID.Mushroom, Biome.Forest),
        (ItemID.Daybloom, Biome.Forest),
        (ItemID.ClayBlock, Biome.Forest),
        (ItemID.Blinkroot, Biome.Underground),
        (ItemID.Cobweb, Biome.Underground),
        (ItemID.Marble, Biome.Caverns),
        (ItemID.Granite, Biome.Caverns),
        (ItemID.Amethyst, Biome.Caverns),
        (ItemID.Topaz, Biome.Caverns),
        (ItemID.Sapphire, Biome.Caverns),
        (ItemID.Emerald, Biome.Caverns),
        (ItemID.Ruby, Biome.Caverns),
        (ItemID.Diamond, Biome.Caverns),
        (ItemID.BorealWood, Biome.Snow),
        (ItemID.Shiverthorn, Biome.Snow),
        (ItemID.IceBlock, Biome.Snow),
        (ItemID.SnowBlock, Biome.Snow),
        (ItemID.Cactus, Biome.Desert),
        (ItemID.Waterleaf, Biome.Desert),
        (ItemID.HardenedSand, Biome.UndergroundDesert),
        (ItemID.Sandstone, Biome.UndergroundDesert),
        (ItemID.DesertFossil, Biome.UndergroundDesert),
        (ItemID.PalmWood, Biome.Ocean),
        (ItemID.Coral, Biome.Ocean),
        (ItemID.Seashell, Biome.Ocean),
        (ItemID.Starfish, Biome.Ocean),
        (ItemID.RichMahogany, Biome.Jungle),
        (ItemID.Moonglow, Biome.Jungle),
        (ItemID.BambooBlock, Biome.Jungle),
        (ItemID.MudBlock, Biome.UndergroundJungle),
        (ItemID.JungleSpores, Biome.UndergroundJungle),
        (ItemID.GlowingMushroom, Biome.Mushroom),
        (ItemID.Cloud, Biome.Space),
        (ItemID.RainCloud, Biome.Space),
        (ItemID.Ebonwood, Biome.Corruption),
        (ItemID.VileMushroom, Biome.Corruption),
        (ItemID.Deathweed, Biome.Corruption),
        (ItemID.EbonstoneBlock, Biome.Corruption),
        (ItemID.Shadewood, Biome.Crimson),
        (ItemID.ViciousMushroom, Biome.Crimson),
        (ItemID.Deathweed, Biome.Crimson),
        (ItemID.CrimstoneBlock, Biome.Crimson),
        (ItemID.Hellstone, Biome.Underworld),
        (ItemID.Obsidian, Biome.Underworld),
        (ItemID.Fireblossom, Biome.Underworld),
        (ItemID.AshBlock, Biome.Underworld),
        (ItemID.AshWood, Biome.Underworld),
        (ItemID.Pearlwood, Biome.Hallow),
        (ItemID.CrystalShard, Biome.Hallow),
        (ItemID.PearlstoneBlock, Biome.Hallow),
    };

    public static bool IsInvasionNpc(int type)
    {
        return Main.BestiaryDB.FindEntryByNPCID(type).Info.Any(InvasionSpawns.Contains);
    }

    public static HashSet<int> GetKillableMobs()
    {
        HashSet<int> mobs = new();
        List<Biome> openBiomes = Biome.All.Where(biome => biome.IsOpen()).ToList();
        for (int type = 1; type < NPCLoader.NPCCount; type++)
        {
            NPC npc = ContentSamples.NpcsByNetId[type];
            int banner = Item.NPCtoBanner(npc.BannerID());
            if (banner <= 0 || npc.rarity > 0 || Item.BannerToNPC(banner) != type)
            {
                continue;
            }
            List<IBestiaryInfoElement> info = Main.BestiaryDB.FindEntryByNPCID(type).Info;
            if (info.Any(EventSpawns.Contains) || info.Any(InvasionSpawns.Contains))
            {
                continue;
            }
            if (type >= NPCID.Count)
            {
                if (NPC.killCount[banner] > 0)
                {
                    mobs.Add(type);
                }
                continue;
            }
            if (!openBiomes.Any(biome => info.Contains(biome.BestiaryTag)))
            {
                continue;
            }
            if (CursedAscensionSystem.HardmodeMobs.Contains(type) && !(info.Contains(BiomeTags.TheDungeon) ? NPC.downedPlantBoss : Main.hardMode))
            {
                continue;
            }
            mobs.Add(type);
        }
        return mobs;
    }

    public static HashSet<int> GetGatherableItems()
    {
        HashSet<int> items = Harvestables.Where(h => h.biome.IsOpen()).Select(h => h.item).ToHashSet();
        items.UnionWith(GetOres());
        items.UnionWith(ModContent.GetInstance<DiscoverySystem>().Materials);
        foreach (int mob in GetKillableMobs())
        {
            List<DropRateInfo> drops = new();
            foreach (IItemDropRule rule in Main.ItemDropsDB.GetRulesForNPCID(mob, false))
            {
                rule.ReportDroprates(drops, new DropRateInfoChainFeed(1f));
            }
            items.UnionWith(drops.Where(d => d.dropRate >= MinDropRate && d.conditions == null && ContentSamples.ItemsByType[d.itemId].material).Select(d => d.itemId));
        }
        items.RemoveWhere(item => ContentSamples.ItemsByType[item].createTile >= 0 && TileID.Sets.Falling[ContentSamples.ItemsByType[item].createTile]);
        return items;
    }

    static IEnumerable<int> GetOres()
    {
        List<int> tiles = new() {
            WorldGen.SavedOreTiers.Copper,
            WorldGen.SavedOreTiers.Iron,
            WorldGen.SavedOreTiers.Silver,
            WorldGen.SavedOreTiers.Gold,
            WorldGen.crimson ? TileID.Crimtane : TileID.Demonite,
        };
        if (NPC.downedBoss2)
        {
            tiles.Add(TileID.Meteorite);
        }
        if (Main.hardMode)
        {
            tiles.Add(WorldGen.SavedOreTiers.Cobalt);
            tiles.Add(WorldGen.SavedOreTiers.Mythril);
            tiles.Add(WorldGen.SavedOreTiers.Adamantite);
        }
        if (NPC.downedMechBoss1 && NPC.downedMechBoss2 && NPC.downedMechBoss3)
        {
            tiles.Add(TileID.Chlorophyte);
        }
        return tiles.Where(tile => tile >= 0).Select(tile => TileLoader.GetItemDropFromTypeAndStyle(tile)).Where(item => item > 0);
    }

    public static IEnumerable<int> GetFishableItems()
    {
        return Fish.Where(f => f.biome == null || f.biome.IsOpen()).Select(f => f.item)
            .Concat(Crates.Where(c => c.biome == null || c.biome.IsOpen()).Select(c => Main.hardMode ? c.hardmodeItem : c.item))
            .Concat(ModContent.GetInstance<DiscoverySystem>().Catches);
    }
}
