using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ModLoader;
using BiomeTags = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
namespace CursedAscension;

public class Biome
{
    public static readonly Biome Forest = new(nameof(Forest), "the forest", BiomeTags.Surface, p => p.ZoneForest);
    public static readonly Biome Underground = new(nameof(Underground), "the underground", BiomeTags.Underground, p => p.ZoneNormalUnderground);
    public static readonly Biome Caverns = new(nameof(Caverns), "the caverns", BiomeTags.Caverns, p => p.ZoneNormalCaverns);
    public static readonly Biome Snow = new(nameof(Snow), "the snow", BiomeTags.Snow, p => p.ZoneSnow && p.ZoneOverworldHeight);
    public static readonly Biome IceCaves = new(nameof(IceCaves), "the ice caves", BiomeTags.UndergroundSnow, p => p.ZoneSnow && !p.ZoneOverworldHeight);
    public static readonly Biome Desert = new(nameof(Desert), "the desert", BiomeTags.Desert, p => p.ZoneDesert && !p.ZoneUndergroundDesert);
    public static readonly Biome UndergroundDesert = new(nameof(UndergroundDesert), "the underground desert", BiomeTags.UndergroundDesert, p => p.ZoneUndergroundDesert);
    public static readonly Biome Ocean = new(nameof(Ocean), "the ocean", BiomeTags.Ocean, p => p.ZoneBeach);
    public static readonly Biome Jungle = new(nameof(Jungle), "the jungle", BiomeTags.Jungle, p => p.ZoneJungle && p.ZoneOverworldHeight);
    public static readonly Biome UndergroundJungle = new(nameof(UndergroundJungle), "the underground jungle", BiomeTags.UndergroundJungle, p => p.ZoneJungle && !p.ZoneOverworldHeight);
    public static readonly Biome Mushroom = new(nameof(Mushroom), "a glowing mushroom biome", BiomeTags.UndergroundMushroom, p => p.ZoneGlowshroom);
    public static readonly Biome Space = new(nameof(Space), "space", BiomeTags.Sky, p => p.ZoneSkyHeight);
    public static readonly Biome Corruption = new(nameof(Corruption), "the corruption", BiomeTags.TheCorruption, p => p.ZoneCorrupt, () => !WorldGen.crimson);
    public static readonly Biome Crimson = new(nameof(Crimson), "the crimson", BiomeTags.TheCrimson, p => p.ZoneCrimson, () => WorldGen.crimson);
    public static readonly Biome Underworld = new(nameof(Underworld), "the underworld", BiomeTags.TheUnderworld, p => p.ZoneUnderworldHeight, () => NPC.downedBoss2 || Main.hardMode);
    public static readonly Biome Dungeon = new(nameof(Dungeon), "the dungeon", BiomeTags.TheDungeon, p => p.ZoneDungeon, () => NPC.downedBoss3);
    public static readonly Biome Hallow = new(nameof(Hallow), "the hallow", BiomeTags.TheHallow, p => p.ZoneHallow, () => Main.hardMode);
    public static readonly Biome Temple = new(nameof(Temple), "the jungle temple", BiomeTags.TheTemple, p => p.ZoneLihzhardTemple, () => NPC.downedPlantBoss);

    public static readonly List<Biome> All = new() {
        Forest,
        Underground,
        Caverns,
        Snow,
        IceCaves,
        Desert,
        UndergroundDesert,
        Ocean,
        Jungle,
        UndergroundJungle,
        Mushroom,
        Space,
        Corruption,
        Crimson,
        Underworld,
        Dungeon,
        Hallow,
        Temple,
    };

    public readonly string Name;
    public readonly string DisplayName;
    public readonly IBestiaryInfoElement BestiaryTag;
    public readonly Func<Player, bool> Contains;
    public readonly Func<bool> IsOpen;

    Biome(string name, string displayName, IBestiaryInfoElement bestiaryTag, Func<Player, bool> contains, Func<bool> isOpen = null)
    {
        Name = name;
        DisplayName = displayName;
        BestiaryTag = bestiaryTag;
        Contains = contains;
        IsOpen = isOpen ?? (() => true);
    }

    public Biome(ModBiome biome)
    {
        Name = biome.FullName;
        DisplayName = biome.DisplayName.Value;
        BestiaryTag = biome.ModBiomeBestiaryInfoElement;
        Contains = player => player.InModBiome(biome);
        IsOpen = () => ModContent.GetInstance<DiscoverySystem>().Biomes.Contains(Name);
    }
}
