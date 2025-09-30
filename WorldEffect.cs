using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terraria;
namespace CursedAscension;

public enum RogueLikeEffectType : byte
{
    //Common
    BonusFlatHealth, // Thick skin
    BonusFlatMana,
    ExtraSummonSlot, // Animal Lover 
    ExtraLuck, // Ladybugs blessing/ favourite
    CheaperShops, // Barterer
    HealthRegen, //  
    ManaRegen, // Meditation
    DamageBoostMelee, //  Roid rage
    DamageBoostRanged, // 
    DamageBoostMagic, // 
    DamageBoostSummon, // 
    Knockback, // hefty blows
    FasterMining, //  Diggy diggy hole / Dwavern might
    FasterPlacing, //  
    FishingPower, // Go fish
    MoreLures, // Mo lures ' mo fish

    //Uncommon
    FlammableMobs, // Ifrit's wrath
    BonusPercentHealth, // Gains?
    GuaranteeEpic, // Lets go gambling 
    FasterSummons, // Speedy pets
    RandomPermBuff, // Juice chugger?
    Endurance, //  Iron will??
    Movespeed, //  light steps/ quick feet, 
    RicherEnemies, // Landlords,barons ... someone rich
    LongerBuffs, // Slow metabolism 


    //Rare
    InstaKill, // Lethal strike
    ExtraRerolls, // Just to be safe
    GainMoney, // Stonks
    ExtraCraft, //  Chippy - maybe
    FreeLightPet, // let there be light
    TurretPet, // Drone strike
    HealAbility, // MEDIC!
    DamageBoostAll, // All rounder
    ExtraChoice, // Analysis Paralysis
    GroundMount, // Gain  random non flying mount

    //Epic
    SlowEnemiesOnHit, // Curse of Shiva
    GlassPlayer, // Hero of Glass
    Swarm, // swarming evil
    DoubleJumpAndFall, // The greater fall
    ThreeCommons, // Blessings of the meek
    DoubleOres, // Natures bounty
    OopsAllLegendaries, // OopsAllLegendaries
    SharedHealth, // All for one
    AlwaysRegenMana, // Spellslinger
    ConvertDeadEnemies, // Shadow Monarch
    FlyingMount, // Gain random flying mount

    //Legendary
    GodNpcs,
    GravityControl, // Master of matter?
    InfiniteAmmo,
    InfinitePierce,
    RandomOfEachNonlegendary,
    Teleport, // Only amateurs need a rod
    DoubleLifeAndRegen, // Immortal
    BillionaireEnemies, // maybe get rid of?
    SecondLife, // Only a dream (once a day)
    InfiniteConsumables, //
    DoubleSummonCount, // Demon lord?

    //Boss Specific
    //Real bosses
    FriendlySlimes, // Usurper
    EyeReward, // Crazed Frenzy
    EaterReward, //
    BrainReward, //
    BeeReward,
    SkeletronReward, //
    DeerReward, //
    WOFReward, //

    // --- Hardmode---
    QueenSlimeReward,
    TwinsRewards, // Shoot double projectiles? Twinshot?
    DestroyerReward, //Laser drone pet?
    SkeletronPrimeReward,
    PlaneterraReward, //Fast Chlorophite?
    GolemReward, // Custom item for eclipse?
    DukeFishronReward, //Permanently wet?
    EmpressReward, //Infinite flight
    LunaticReward, //Ethereal Dragon pet
    SolPillarReward,
    NPillarReward,
    VPillarReward,
    StarPillarReward,
    MoonLordReward, // 


    //MiniBosses might be culled
    DarkMageReward,
    OgreReward,
    BetsyReward,
    DutchmanReward,
    MourningWoodReward,
    PumpkingReward,
    EverscreamReward,
    SantaReward,
    IceQueenReward,
    SaucerReward,

    //Curse
    InfiniteEnemyPierce, // Artemis' fury
    AdditionalManaCostPercent, //Mana taxation
    HurtFriendlies, // What Friends
    IncreaseEnemyHp, // Bulk up
    FlammablePlayer, // Burning rage
    FasterInfection, // faster infection
    HardmodeEnemies, //  
    OneHpBoss, // One hit wonder
    EliteEnemies, // Headliners
    RespawnBoss, // Unbreakable bosses
    Misfire, //Misfire
    GravFlip, // Vertigo 
    DebuffOnHit, // Paralysing blows
    ScreenFade, // Exhaustion
    LoseMoneyOnHit, //loose pockets
    StopMinimapDiscovery, // Blackout

    //Other
    Debug,
    Size,
}

public enum EffectRarity : byte
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary,
    Boss,
    Debug,
    Debuff,
}

public class EffectDefinition
{
    public RogueLikeEffectType EffectType;
    public RewardType RewardType;
    public EffectRarity Rarity;
    public bool IsUnique = false;
    public bool IsConsumed = false;

    public EffectDefinition(RogueLikeEffectType effectTypeType, RewardType rewardType, bool isUnique, EffectRarity rarity = EffectRarity.Debug)
    {
        EffectType = effectTypeType;
        RewardType = rewardType;
        Rarity = rarity;
        IsUnique = isUnique;
    }
}

public class WorldEffect
{
    public readonly EffectDefinition Effect;
    public int Count;

    public WorldEffect(EffectDefinition definition, int count = 1)
    {
        Effect = definition;
        Count = count;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Type: {Effect.EffectType}");
        sb.AppendLine($"Is buff: {Effect.RewardType}");
        sb.AppendLine($"Rarity: {Effect.Rarity}");
        sb.AppendLine($"Is unique: {Effect.IsUnique}");
        sb.AppendLine($"Stacks: {Count}");
        return sb.ToString();
    }
}

public static class EffectLibrary
{
    static int commonUpgradeChance = 40;
    static int uncommonUpgradeChance = 25;
    static int rareUpgradeChance = 20;
    static int epicUpgradeChance = 10;

    static readonly int[] UpgradeChances = {
        commonUpgradeChance, // Common -> Uncommon
        uncommonUpgradeChance, // Uncommon -> Rare  
        rareUpgradeChance, // Rare -> Epic
        epicUpgradeChance // Epic -> Legendary
    };


    #region Common

    public static readonly EffectDefinition BonusFlatHealth = new(RogueLikeEffectType.BonusFlatHealth, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition ExtraLuck = new(RogueLikeEffectType.ExtraLuck, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition CheaperShops = new(RogueLikeEffectType.CheaperShops, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition HealthRegen = new(RogueLikeEffectType.HealthRegen, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition ManaRegen = new(RogueLikeEffectType.ManaRegen, RewardType.Talent, true, EffectRarity.Common);
    public static readonly EffectDefinition DamageBoostMelee = new(RogueLikeEffectType.DamageBoostMelee, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition DamageBoostRanged = new(RogueLikeEffectType.DamageBoostRanged, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition DamageBoostMagic = new(RogueLikeEffectType.DamageBoostMagic, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition DamageBoostSummon = new(RogueLikeEffectType.DamageBoostSummon, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition Knockback = new(RogueLikeEffectType.Knockback, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition FasterMining = new(RogueLikeEffectType.FasterMining, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition FasterPlacing = new(RogueLikeEffectType.FasterPlacing, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition FishingPower = new(RogueLikeEffectType.FishingPower, RewardType.Talent, false, EffectRarity.Common);
    public static readonly EffectDefinition MoreLures = new(RogueLikeEffectType.MoreLures, RewardType.Talent, false, EffectRarity.Common);

    #endregion

    #region Uncommon

    public static readonly EffectDefinition FlammableMobs = new(RogueLikeEffectType.FlammableMobs, RewardType.Talent, false, EffectRarity.Uncommon);
    public static readonly EffectDefinition BonusPercentHealth = new(RogueLikeEffectType.BonusPercentHealth, RewardType.Talent, false, EffectRarity.Uncommon);
    public static readonly EffectDefinition GuaranteeEpic = new(RogueLikeEffectType.GuaranteeEpic, RewardType.Talent, false, EffectRarity.Uncommon);
    public static readonly EffectDefinition FasterSummons = new(RogueLikeEffectType.FasterSummons, RewardType.Talent, false, EffectRarity.Uncommon);
    public static readonly EffectDefinition RandomPermBuff = new(RogueLikeEffectType.RandomPermBuff, RewardType.Talent, false, EffectRarity.Uncommon);
    public static readonly EffectDefinition Endurance = new(RogueLikeEffectType.Endurance, RewardType.Talent, false, EffectRarity.Uncommon);
    public static readonly EffectDefinition Movespeed = new(RogueLikeEffectType.Movespeed, RewardType.Talent, false, EffectRarity.Uncommon);
    public static readonly EffectDefinition RicherEnemies = new(RogueLikeEffectType.RicherEnemies, RewardType.Talent, false, EffectRarity.Uncommon);
    public static readonly EffectDefinition LongerBuffs = new(RogueLikeEffectType.LongerBuffs, RewardType.Talent, false, EffectRarity.Uncommon);
    public static readonly EffectDefinition ExtraSummonSlot = new(RogueLikeEffectType.ExtraSummonSlot, RewardType.Talent, false, EffectRarity.Uncommon);

    #endregion

    #region Rare

    public static readonly EffectDefinition InstaKill = new(RogueLikeEffectType.InstaKill, RewardType.Talent, false, EffectRarity.Rare);
    public static readonly EffectDefinition ExtraRerolls = new(RogueLikeEffectType.ExtraRerolls, RewardType.Talent, false, EffectRarity.Rare);
    public static readonly EffectDefinition GainMoney = new(RogueLikeEffectType.GainMoney, RewardType.Talent, false, EffectRarity.Rare);
    public static readonly EffectDefinition ExtraCraft = new(RogueLikeEffectType.ExtraCraft, RewardType.Talent, false, EffectRarity.Rare);
    public static readonly EffectDefinition FreeLightPet = new(RogueLikeEffectType.FreeLightPet, RewardType.Talent, true, EffectRarity.Rare);
    public static readonly EffectDefinition TurretPet = new(RogueLikeEffectType.TurretPet, RewardType.Talent, true, EffectRarity.Rare);
    public static readonly EffectDefinition HealAbility = new(RogueLikeEffectType.HealAbility, RewardType.Talent, true, EffectRarity.Rare);
    public static readonly EffectDefinition DamageBoostAll = new(RogueLikeEffectType.DamageBoostAll, RewardType.Talent, false, EffectRarity.Rare);
    public static readonly EffectDefinition ExtraChoice = new(RogueLikeEffectType.ExtraChoice, RewardType.Talent, true, EffectRarity.Rare);
    public static readonly EffectDefinition GroundMount = new(RogueLikeEffectType.GroundMount, RewardType.Talent, true, EffectRarity.Rare);

    #endregion

    #region Epic

    public static readonly EffectDefinition SlowEnemiesOnHit = new(RogueLikeEffectType.SlowEnemiesOnHit, RewardType.Talent, true, EffectRarity.Epic);
    public static readonly EffectDefinition GlassPlayer = new(RogueLikeEffectType.GlassPlayer, RewardType.Talent, true, EffectRarity.Epic);
    public static readonly EffectDefinition DoubleSpawnHalfHp = new(RogueLikeEffectType.Swarm, RewardType.Talent, true, EffectRarity.Epic);
    public static readonly EffectDefinition DoubleJumpAndFall = new(RogueLikeEffectType.DoubleJumpAndFall, RewardType.Talent, true, EffectRarity.Epic);
    public static readonly EffectDefinition ThreeCommons = new(RogueLikeEffectType.ThreeCommons, RewardType.Talent, true, EffectRarity.Epic);
    public static readonly EffectDefinition DoubleOres = new(RogueLikeEffectType.DoubleOres, RewardType.Talent, true, EffectRarity.Epic);
    public static readonly EffectDefinition OopsAllLegendaries = new(RogueLikeEffectType.OopsAllLegendaries, RewardType.Talent, true, EffectRarity.Epic);
    public static readonly EffectDefinition SharedHealth = new(RogueLikeEffectType.SharedHealth, RewardType.Talent, true, EffectRarity.Epic);
    public static readonly EffectDefinition AlwaysRegenMana = new(RogueLikeEffectType.AlwaysRegenMana, RewardType.Talent, true, EffectRarity.Epic);
    public static readonly EffectDefinition ConvertDeadEnemies = new(RogueLikeEffectType.ConvertDeadEnemies, RewardType.Talent, true, EffectRarity.Epic);
    public static readonly EffectDefinition FlyingMount = new(RogueLikeEffectType.FlyingMount, RewardType.Talent, true, EffectRarity.Epic);

    #endregion

    #region Legendary

    public static readonly EffectDefinition GodNpcs = new(RogueLikeEffectType.GodNpcs, RewardType.Talent, true, EffectRarity.Legendary);
    public static readonly EffectDefinition GravityControl = new(RogueLikeEffectType.GravityControl, RewardType.Talent, true, EffectRarity.Legendary);
    public static readonly EffectDefinition InfiniteAmmo = new(RogueLikeEffectType.InfiniteAmmo, RewardType.Talent, true, EffectRarity.Legendary);
    public static readonly EffectDefinition InfinitePierce = new(RogueLikeEffectType.InfinitePierce, RewardType.Talent, true, EffectRarity.Legendary);
    public static readonly EffectDefinition RandomOfEachNonlegendary = new(RogueLikeEffectType.RandomOfEachNonlegendary, RewardType.Talent, true, EffectRarity.Legendary);
    public static readonly EffectDefinition Teleport = new(RogueLikeEffectType.Teleport, RewardType.Talent, true, EffectRarity.Legendary);
    public static readonly EffectDefinition DoubleLifeAndRegen = new(RogueLikeEffectType.DoubleLifeAndRegen, RewardType.Talent, true, EffectRarity.Legendary);
    public static readonly EffectDefinition BillionaireEnemies = new(RogueLikeEffectType.BillionaireEnemies, RewardType.Talent, true, EffectRarity.Legendary);
    public static readonly EffectDefinition SecondLife = new(RogueLikeEffectType.SecondLife, RewardType.Talent, true, EffectRarity.Legendary);
    public static readonly EffectDefinition InfiniteConsumables = new(RogueLikeEffectType.InfiniteConsumables, RewardType.Talent, true, EffectRarity.Legendary);
    public static readonly EffectDefinition DoubleSummoner = new(RogueLikeEffectType.DoubleSummonCount, RewardType.Talent, true, EffectRarity.Legendary);

    #endregion

    #region Boss

    public static readonly EffectDefinition FriendlySlimes = new(RogueLikeEffectType.FriendlySlimes, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition EyeReward = new(RogueLikeEffectType.EyeReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition EaterReward = new(RogueLikeEffectType.EaterReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition BrainReward = new(RogueLikeEffectType.BrainReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition BeeReward = new(RogueLikeEffectType.BeeReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition SkeletronReward = new(RogueLikeEffectType.SkeletronReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition DeerReward = new(RogueLikeEffectType.DeerReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition WOFReward = new(RogueLikeEffectType.WOFReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition QueenSlimeReward = new(RogueLikeEffectType.QueenSlimeReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition TwinsRewards = new(RogueLikeEffectType.TwinsRewards, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition DestroyerReward = new(RogueLikeEffectType.DestroyerReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition SkeletronPrimeReward = new(RogueLikeEffectType.SkeletronPrimeReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition PlaneterraReward = new(RogueLikeEffectType.PlaneterraReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition GolemReward = new(RogueLikeEffectType.GolemReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition DukeFishronReward = new(RogueLikeEffectType.DukeFishronReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition EmpressReward = new(RogueLikeEffectType.EmpressReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition LunaticReward = new(RogueLikeEffectType.LunaticReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition SolPillarReward = new(RogueLikeEffectType.SolPillarReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition NPillarReward = new(RogueLikeEffectType.NPillarReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition VPillarReward = new(RogueLikeEffectType.VPillarReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition StarPillarReward = new(RogueLikeEffectType.StarPillarReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition MoonLordReward = new(RogueLikeEffectType.MoonLordReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition DarkMageReward = new(RogueLikeEffectType.DarkMageReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition OgreReward = new(RogueLikeEffectType.OgreReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition BetsyReward = new(RogueLikeEffectType.BetsyReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition DutchmanReward = new(RogueLikeEffectType.DutchmanReward, RewardType.Talent, true, EffectRarity.Boss);

    public static readonly EffectDefinition
        MourningWoodReward = new(RogueLikeEffectType.MourningWoodReward, RewardType.Talent, true, EffectRarity.Boss);

    public static readonly EffectDefinition PumpkingReward = new(RogueLikeEffectType.PumpkingReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition EverscreamReward = new(RogueLikeEffectType.EverscreamReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition SantaReward = new(RogueLikeEffectType.SantaReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition IceQueenReward = new(RogueLikeEffectType.IceQueenReward, RewardType.Talent, true, EffectRarity.Boss);
    public static readonly EffectDefinition SaucerReward = new(RogueLikeEffectType.SaucerReward, RewardType.Talent, true, EffectRarity.Boss);

    #endregion

    #region Curse

    public static readonly EffectDefinition InfiniteEnemyPierce = new(RogueLikeEffectType.InfiniteEnemyPierce, RewardType.Curse, true, EffectRarity.Debuff);
    public static readonly EffectDefinition AdditionalManaCostPercent = new(RogueLikeEffectType.AdditionalManaCostPercent, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition HurtFriendlies = new(RogueLikeEffectType.HurtFriendlies, RewardType.Curse, true, EffectRarity.Debuff);
    public static readonly EffectDefinition IncreaseEnemyHp = new(RogueLikeEffectType.IncreaseEnemyHp, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition FlammablePlayer = new(RogueLikeEffectType.FlammablePlayer, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition FasterInfection = new(RogueLikeEffectType.FasterInfection, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition HardmodeEnemies = new(RogueLikeEffectType.HardmodeEnemies, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition OneHpBoss = new(RogueLikeEffectType.OneHpBoss, RewardType.Curse, true, EffectRarity.Debuff);
    public static readonly EffectDefinition EliteEnemies = new(RogueLikeEffectType.EliteEnemies, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition RespawnBoss = new(RogueLikeEffectType.RespawnBoss, RewardType.Curse, true, EffectRarity.Debuff);
    public static readonly EffectDefinition Misfire = new(RogueLikeEffectType.Misfire, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition GravFlip = new(RogueLikeEffectType.GravFlip, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition DebuffOnHit = new(RogueLikeEffectType.DebuffOnHit, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition ScreenFade = new(RogueLikeEffectType.ScreenFade, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition LoseMoneyOnHit = new(RogueLikeEffectType.LoseMoneyOnHit, RewardType.Curse, false, EffectRarity.Debuff);
    public static readonly EffectDefinition DarkMinimap = new(RogueLikeEffectType.StopMinimapDiscovery, RewardType.Curse, true, EffectRarity.Debuff);

    #endregion

    #region Other

    public static readonly EffectDefinition Debug = new(RogueLikeEffectType.Debug, RewardType.Talent, true, EffectRarity.Debug);
    public static readonly EffectDefinition Size = new(RogueLikeEffectType.Size, RewardType.Talent, true, EffectRarity.Debug);

    #endregion

    public static readonly List<EffectDefinition> PositiveEffects;
    public static readonly List<EffectDefinition> NegativeEffects;

    public static readonly Dictionary<RogueLikeEffectType, EffectDefinition> AllEffects = new Dictionary<RogueLikeEffectType, EffectDefinition> {

        #region Common

        { RogueLikeEffectType.BonusFlatHealth, BonusFlatHealth },
        { RogueLikeEffectType.ExtraSummonSlot, ExtraSummonSlot },
        { RogueLikeEffectType.ExtraLuck, ExtraLuck },
        { RogueLikeEffectType.CheaperShops, CheaperShops },
        { RogueLikeEffectType.HealthRegen, HealthRegen },
        { RogueLikeEffectType.ManaRegen, ManaRegen },
        { RogueLikeEffectType.DamageBoostMelee, DamageBoostMelee },
        { RogueLikeEffectType.DamageBoostRanged, DamageBoostRanged },
        { RogueLikeEffectType.DamageBoostMagic, DamageBoostMagic },
        { RogueLikeEffectType.DamageBoostSummon, DamageBoostSummon },
        { RogueLikeEffectType.Knockback, Knockback },
        { RogueLikeEffectType.FasterMining, FasterMining },
        { RogueLikeEffectType.FasterPlacing, FasterPlacing },
        { RogueLikeEffectType.FishingPower, FishingPower },
        { RogueLikeEffectType.MoreLures, MoreLures },

        #endregion

        #region Uncommon

        { RogueLikeEffectType.FlammableMobs, FlammableMobs },
        { RogueLikeEffectType.BonusPercentHealth, BonusPercentHealth },
        { RogueLikeEffectType.GuaranteeEpic, GuaranteeEpic },
        { RogueLikeEffectType.FasterSummons, FasterSummons },
        { RogueLikeEffectType.RandomPermBuff, RandomPermBuff },
        { RogueLikeEffectType.Endurance, Endurance },
        { RogueLikeEffectType.Movespeed, Movespeed },
        { RogueLikeEffectType.RicherEnemies, RicherEnemies },
        { RogueLikeEffectType.LongerBuffs, LongerBuffs },

        #endregion

        #region Rare

        { RogueLikeEffectType.InstaKill, InstaKill },
        { RogueLikeEffectType.ExtraRerolls, ExtraRerolls },
        { RogueLikeEffectType.GainMoney, GainMoney },
        { RogueLikeEffectType.ExtraCraft, ExtraCraft },
        { RogueLikeEffectType.FreeLightPet, FreeLightPet },
        { RogueLikeEffectType.TurretPet, TurretPet },
        { RogueLikeEffectType.HealAbility, HealAbility },
        { RogueLikeEffectType.DamageBoostAll, DamageBoostAll },
        { RogueLikeEffectType.ExtraChoice, ExtraChoice },
        { RogueLikeEffectType.GroundMount, GroundMount },

        #endregion

        #region Epic

        { RogueLikeEffectType.SlowEnemiesOnHit, SlowEnemiesOnHit },
        { RogueLikeEffectType.GlassPlayer, GlassPlayer },
        { RogueLikeEffectType.Swarm, DoubleSpawnHalfHp },
        { RogueLikeEffectType.DoubleJumpAndFall, DoubleJumpAndFall },
        { RogueLikeEffectType.ThreeCommons, ThreeCommons },
        { RogueLikeEffectType.DoubleOres, DoubleOres },
        { RogueLikeEffectType.OopsAllLegendaries, OopsAllLegendaries },
        { RogueLikeEffectType.SharedHealth, SharedHealth },
        { RogueLikeEffectType.AlwaysRegenMana, AlwaysRegenMana },
        { RogueLikeEffectType.ConvertDeadEnemies, ConvertDeadEnemies },
        { RogueLikeEffectType.FlyingMount, FlyingMount },

        #endregion

        #region Legendary

        { RogueLikeEffectType.GodNpcs, GodNpcs },
        { RogueLikeEffectType.GravityControl, GravityControl },
        { RogueLikeEffectType.InfiniteAmmo, InfiniteAmmo },
        { RogueLikeEffectType.InfinitePierce, InfinitePierce },
        { RogueLikeEffectType.RandomOfEachNonlegendary, RandomOfEachNonlegendary },
        { RogueLikeEffectType.Teleport, Teleport },
        { RogueLikeEffectType.DoubleLifeAndRegen, DoubleLifeAndRegen },
        { RogueLikeEffectType.BillionaireEnemies, BillionaireEnemies },
        { RogueLikeEffectType.SecondLife, SecondLife },
        { RogueLikeEffectType.InfiniteConsumables, InfiniteConsumables },
        { RogueLikeEffectType.DoubleSummonCount, DoubleSummoner },

        #endregion

        #region Boss

        { RogueLikeEffectType.FriendlySlimes, FriendlySlimes },
        { RogueLikeEffectType.EyeReward, EyeReward },
        { RogueLikeEffectType.EaterReward, EaterReward },
        { RogueLikeEffectType.BrainReward, BrainReward },
        { RogueLikeEffectType.BeeReward, BeeReward },
        { RogueLikeEffectType.SkeletronReward, SkeletronReward },
        { RogueLikeEffectType.DeerReward, DeerReward },
        { RogueLikeEffectType.WOFReward, WOFReward },
        { RogueLikeEffectType.QueenSlimeReward, QueenSlimeReward },
        { RogueLikeEffectType.TwinsRewards, TwinsRewards },
        { RogueLikeEffectType.DestroyerReward, DestroyerReward },
        { RogueLikeEffectType.SkeletronPrimeReward, SkeletronPrimeReward },
        { RogueLikeEffectType.PlaneterraReward, PlaneterraReward },
        { RogueLikeEffectType.GolemReward, GolemReward },
        { RogueLikeEffectType.DukeFishronReward, DukeFishronReward },
        { RogueLikeEffectType.EmpressReward, EmpressReward },
        { RogueLikeEffectType.LunaticReward, LunaticReward },
        { RogueLikeEffectType.SolPillarReward, SolPillarReward },
        { RogueLikeEffectType.NPillarReward, NPillarReward },
        { RogueLikeEffectType.VPillarReward, VPillarReward },
        { RogueLikeEffectType.StarPillarReward, StarPillarReward },
        { RogueLikeEffectType.MoonLordReward, MoonLordReward },
        { RogueLikeEffectType.DarkMageReward, DarkMageReward },
        { RogueLikeEffectType.OgreReward, OgreReward },
        { RogueLikeEffectType.BetsyReward, BetsyReward },
        { RogueLikeEffectType.DutchmanReward, DutchmanReward },
        { RogueLikeEffectType.MourningWoodReward, MourningWoodReward },
        { RogueLikeEffectType.PumpkingReward, PumpkingReward },
        { RogueLikeEffectType.EverscreamReward, EverscreamReward },
        { RogueLikeEffectType.SantaReward, SantaReward },
        { RogueLikeEffectType.IceQueenReward, IceQueenReward },
        { RogueLikeEffectType.SaucerReward, SaucerReward },

        #endregion

        #region Curse

        { RogueLikeEffectType.InfiniteEnemyPierce, InfiniteEnemyPierce },
        { RogueLikeEffectType.AdditionalManaCostPercent, AdditionalManaCostPercent },
        { RogueLikeEffectType.HurtFriendlies, HurtFriendlies },
        { RogueLikeEffectType.IncreaseEnemyHp, IncreaseEnemyHp },
        { RogueLikeEffectType.FlammablePlayer, FlammablePlayer },
        { RogueLikeEffectType.FasterInfection, FasterInfection },
        { RogueLikeEffectType.HardmodeEnemies, HardmodeEnemies },
        { RogueLikeEffectType.OneHpBoss, OneHpBoss },
        { RogueLikeEffectType.EliteEnemies, EliteEnemies },
        { RogueLikeEffectType.RespawnBoss, RespawnBoss },
        { RogueLikeEffectType.Misfire, Misfire },
        { RogueLikeEffectType.GravFlip, GravFlip },
        { RogueLikeEffectType.DebuffOnHit, DebuffOnHit },
        { RogueLikeEffectType.ScreenFade, ScreenFade },
        { RogueLikeEffectType.LoseMoneyOnHit, LoseMoneyOnHit },
        { RogueLikeEffectType.StopMinimapDiscovery, DarkMinimap },

        #endregion

        #region Other

        { RogueLikeEffectType.Debug, Debug },
        { RogueLikeEffectType.Size, Size }

        #endregion

    };


    public static Dictionary<RogueLikeEffectType, string> EffectNames = new Dictionary<RogueLikeEffectType, string>() {

        #region Common

        { RogueLikeEffectType.BonusFlatHealth, "Thick skin" },
        { RogueLikeEffectType.BonusFlatMana, "Mini mind" },
        { RogueLikeEffectType.ExtraLuck, "Ladybugs blessing" },
        { RogueLikeEffectType.CheaperShops, "Barterer" },
        { RogueLikeEffectType.HealthRegen, "Adonis blood" },
        { RogueLikeEffectType.ManaRegen, "Meditation" },
        { RogueLikeEffectType.DamageBoostMelee, "Roid rage" },
        { RogueLikeEffectType.DamageBoostRanged, "Legolas' training" },
        { RogueLikeEffectType.DamageBoostMagic, "Brain power" },
        { RogueLikeEffectType.DamageBoostSummon, "Aura farming" },
        { RogueLikeEffectType.Knockback, "Hefty blows" },
        { RogueLikeEffectType.FasterMining, "Dwavern might" },
        { RogueLikeEffectType.FasterPlacing, "Lego masters" },
        { RogueLikeEffectType.FishingPower, "Go fish" },
        { RogueLikeEffectType.MoreLures, "Mo' lures mo' fish" },

        #endregion

        #region Uncommon

        { RogueLikeEffectType.ExtraSummonSlot, "Just one ant" },
        { RogueLikeEffectType.FlammableMobs, "Ifrit's wrath" },
        { RogueLikeEffectType.BonusPercentHealth, "Gains" },
        { RogueLikeEffectType.GuaranteeEpic, "Epic winning" },
        { RogueLikeEffectType.FasterSummons, "Speedy pets" },
        { RogueLikeEffectType.RandomPermBuff, "Juice chugger" },
        { RogueLikeEffectType.Endurance, "Iron will" },
        { RogueLikeEffectType.Movespeed, "Quick feet" },
        { RogueLikeEffectType.RicherEnemies, "Barony" },
        { RogueLikeEffectType.LongerBuffs, "Slow metabolism" },

        #endregion

        #region Rare

        { RogueLikeEffectType.InstaKill, "Lethal strike" },
        { RogueLikeEffectType.ExtraRerolls, "Just to be safe" },
        { RogueLikeEffectType.GainMoney, "Stonks" },
        { RogueLikeEffectType.ExtraCraft, "The great chippy" },
        { RogueLikeEffectType.FreeLightPet, "Let there be light" },
        { RogueLikeEffectType.TurretPet, "Drone strike" },
        { RogueLikeEffectType.HealAbility, "MEDIC!" },
        { RogueLikeEffectType.DamageBoostAll, "All rounder" },
        { RogueLikeEffectType.ExtraChoice, "Analysis Paralysis" },
        { RogueLikeEffectType.GroundMount, "Gain random non flying mount" },

        #endregion

        #region Epic

        { RogueLikeEffectType.SlowEnemiesOnHit, "Curse of Shiva" },
        { RogueLikeEffectType.GlassPlayer, "Hero of Glass" },
        { RogueLikeEffectType.Swarm, "swarming evil" },
        { RogueLikeEffectType.DoubleJumpAndFall, "The greater fall" },
        { RogueLikeEffectType.ThreeCommons, "Blessings of the meek" },
        { RogueLikeEffectType.DoubleOres, "Natures bounty" },
        { RogueLikeEffectType.OopsAllLegendaries, "OopsAllLegendaries" },
        { RogueLikeEffectType.SharedHealth, "All for one" },
        { RogueLikeEffectType.AlwaysRegenMana, "Spell slinger" },
        { RogueLikeEffectType.ConvertDeadEnemies, "Shadow monarch" },
        { RogueLikeEffectType.FlyingMount, "Gain random flying mount" },

        #endregion

        #region Legendary

        { RogueLikeEffectType.GodNpcs, "This is our town" },
        { RogueLikeEffectType.GravityControl, "Relativity" },
        { RogueLikeEffectType.InfiniteAmmo, "Big quiver" },
        { RogueLikeEffectType.InfinitePierce, "Armour piercing rounds" },
        { RogueLikeEffectType.RandomOfEachNonlegendary, "Lets go gambling" },
        { RogueLikeEffectType.Teleport, "Only amateurs need a rod" },
        { RogueLikeEffectType.DoubleLifeAndRegen, "Immortal" },
        { RogueLikeEffectType.BillionaireEnemies, "Maybe get rid of?" },
        { RogueLikeEffectType.SecondLife, "Only just a dream (once a day)" },
        { RogueLikeEffectType.InfiniteConsumables, "Seems like a bug" },
        { RogueLikeEffectType.DoubleSummonCount, "Demon lord" },

        #endregion

        #region Boss

        { RogueLikeEffectType.FriendlySlimes, "Usurper" },
        { RogueLikeEffectType.EyeReward, "Crazed Frenzy" },
        { RogueLikeEffectType.EaterReward, "" },
        { RogueLikeEffectType.BrainReward, "" },
        { RogueLikeEffectType.BeeReward, "" },
        { RogueLikeEffectType.SkeletronReward, "" },
        { RogueLikeEffectType.DeerReward, "" },
        { RogueLikeEffectType.WOFReward, "" },
        { RogueLikeEffectType.QueenSlimeReward, "" },
        { RogueLikeEffectType.TwinsRewards, "Shoot double projectiles? Twinshot?" },
        { RogueLikeEffectType.DestroyerReward, "Laser drone pet?" },
        { RogueLikeEffectType.SkeletronPrimeReward, "" },
        { RogueLikeEffectType.PlaneterraReward, "Fast Chlorophite?" },
        { RogueLikeEffectType.GolemReward, "Custom item for eclipse?" },
        { RogueLikeEffectType.DukeFishronReward, "Permanently wet?" },
        { RogueLikeEffectType.EmpressReward, "Infinite flight" },
        { RogueLikeEffectType.LunaticReward, "Ethereal Dragon pet" },
        { RogueLikeEffectType.SolPillarReward, "" },
        { RogueLikeEffectType.NPillarReward, "" },
        { RogueLikeEffectType.VPillarReward, "" },
        { RogueLikeEffectType.StarPillarReward, "" },
        { RogueLikeEffectType.MoonLordReward, "" },
        { RogueLikeEffectType.DarkMageReward, "" },
        { RogueLikeEffectType.OgreReward, "" },
        { RogueLikeEffectType.BetsyReward, "" },
        { RogueLikeEffectType.DutchmanReward, "" },
        { RogueLikeEffectType.MourningWoodReward, "" },
        { RogueLikeEffectType.PumpkingReward, "" },
        { RogueLikeEffectType.EverscreamReward, "" },
        { RogueLikeEffectType.SantaReward, "" },
        { RogueLikeEffectType.IceQueenReward, "" },
        { RogueLikeEffectType.SaucerReward, "" },

        #endregion

        #region Curse

        { RogueLikeEffectType.InfiniteEnemyPierce, "Artemis' fury" },
        { RogueLikeEffectType.AdditionalManaCostPercent, "Mana taxation" },
        { RogueLikeEffectType.HurtFriendlies, "What Friends" },
        { RogueLikeEffectType.IncreaseEnemyHp, "Bulk up" },
        { RogueLikeEffectType.FlammablePlayer, "Burning rage" },
        { RogueLikeEffectType.FasterInfection, "faster infection" },
        { RogueLikeEffectType.HardmodeEnemies, "Scarier on the inside" },
        { RogueLikeEffectType.OneHpBoss, "One hit wonder" },
        { RogueLikeEffectType.EliteEnemies, "Headliners" },
        { RogueLikeEffectType.RespawnBoss, "Unbreakable bosses" },
        { RogueLikeEffectType.Misfire, "Misfire" },
        { RogueLikeEffectType.GravFlip, "Vertigo" },
        { RogueLikeEffectType.DebuffOnHit, "Paralysing blows" },
        { RogueLikeEffectType.ScreenFade, "Exhaustion" },
        { RogueLikeEffectType.LoseMoneyOnHit, "Loose pockets" },
        { RogueLikeEffectType.StopMinimapDiscovery, "Blackout" },

        #endregion

        #region Other

        { RogueLikeEffectType.Debug, "" },
        { RogueLikeEffectType.Size, "" },

        #endregion

    };

    public static Dictionary<RogueLikeEffectType, string> EffectText = new Dictionary<RogueLikeEffectType, string>() {

        #region Common

        { RogueLikeEffectType.BonusFlatHealth, $"Adds {CAConfigData.FlatHealthDisplay} max HP" },
        { RogueLikeEffectType.ExtraSummonSlot, $"Provides an additional summon slot" },
        { RogueLikeEffectType.ExtraLuck, $"Increase luck by {CAConfigData.ExtraLuckDisplay}" },
        { RogueLikeEffectType.CheaperShops, $"Decrease shop prices by {CAConfigData.CheaperShopsDisplay}%" },
        { RogueLikeEffectType.HealthRegen, $"Increases health regen by {CAConfigData.HealthRegenDisplay}"},
        { RogueLikeEffectType.ManaRegen,   $"Increases mana regen by {CAConfigData.ManaRegenDisplay} "},
        { RogueLikeEffectType.DamageBoostMelee, $"Increase melee damage by {5}%" },
        { RogueLikeEffectType.DamageBoostRanged, $"Increase ranged damage by {5}%" },
        { RogueLikeEffectType.DamageBoostMagic, $"Increase magic damage by {5}%" },
        { RogueLikeEffectType.DamageBoostSummon, $"Increase summon damage by {5}%" },
        { RogueLikeEffectType.Knockback, $"Increase knockback by {CAConfigData.KnockbackDisplay}%" },
        { RogueLikeEffectType.FasterMining, $"Allows you to mine {CAConfigData.MineSpeedDisplay}% faster" },
        { RogueLikeEffectType.FasterPlacing, $"Allows you to place blocks {CAConfigData.PlaceSpeedDisplay}% faster" },
        { RogueLikeEffectType.FishingPower, $"Adds {CAConfigData.FishingPowerDisplay} fishing power" },
        { RogueLikeEffectType.MoreLures, $"Provides an extra lure when fishing" },

        #endregion

        #region Uncommon

        { RogueLikeEffectType.FlammableMobs, $"Attacks set mobs on fire for {CAConfigData.IfritDpsDisplay} damage per second for {CAConfigData.IfritDurationDisplay} seconds" },
        { RogueLikeEffectType.BonusPercentHealth, $"Gain {CAConfigData.PercentHealthDisplay}% more health" },
        { RogueLikeEffectType.GuaranteeEpic, $"Your next reward options are all epic" },
        { RogueLikeEffectType.FasterSummons, $"Your summons move and fire {CAConfigData.FasterSummonMSDisplay}% faster" },
        { RogueLikeEffectType.RandomPermBuff, $"Gain a random potion buff permanently" },
        { RogueLikeEffectType.Endurance, $"Gain {CAConfigData.EnduranceDisplay}% damage reduction" },
        { RogueLikeEffectType.Movespeed, $"Gain {CAConfigData.MovespeedDisplay}% movespeed" },
        { RogueLikeEffectType.RicherEnemies, $"Enemies drop {CAConfigData.ExtraCoinPercentDisplay}% more coins" },
        { RogueLikeEffectType.LongerBuffs, $"Buffs last {CAConfigData.BuffDurationDisplay}% longer" },

        #endregion

        #region Rare

        { RogueLikeEffectType.InstaKill, $"{CAConfigData.InstaKillDisplay}% chance to instakill a non boss" },
        { RogueLikeEffectType.ExtraRerolls, $"Gain {3} rerolls" },
        { RogueLikeEffectType.GainMoney, $"Gain between {CAConfigData.FlatMoneyMinDisplay} silver coins and {CAConfigData.FlatMoneyMaxDisplay} platinum coins" },
        { RogueLikeEffectType.ExtraCraft, $"{CAConfigData.ExtraCraftDisplay}% chance to get an extra item when crafting" },
        { RogueLikeEffectType.FreeLightPet, $"Gives you a permanent free pet that generates a lot of light" },
        { RogueLikeEffectType.TurretPet, $"Gives you a flying drone that shoots enemies" },
        { RogueLikeEffectType.HealAbility, $"Active ability that heals you and nearby allies for {CAConfigData.HealAbilityDisplay}hp ({CAConfigData.HealAbilityCdDisplay})" },
        { RogueLikeEffectType.DamageBoostAll, $"Gives a {CAConfigData.AllDamageBoostDisplay}% damage boost to all damage" },
        { RogueLikeEffectType.ExtraChoice, $"Gain a {5}th choice for future rewards" },
        { RogueLikeEffectType.GroundMount, $"Gain a toggleable permanent mount" },

        #endregion

        #region Epic

        { RogueLikeEffectType.SlowEnemiesOnHit, $"Attacks slow enemies by {CAConfigData.ShivaSlowDisplay}% for {CAConfigData.ShivaDurationDisplay} seconds" },
        { RogueLikeEffectType.GlassPlayer, $"Increases all damage by {CAConfigData.GlassPlayerDamageDisplay}% but reduces health to {CAConfigData.GlassPlayerMaxHealthDisplay}%" },
        { RogueLikeEffectType.Swarm, $"When one enemy would spawn {CAConfigData.SwarmSpawnDisplay} instead but have {CAConfigData.SwarmHealthDisplay}% health" },
        { RogueLikeEffectType.DoubleJumpAndFall, $"Double your amount of jumps but increase fall damage by {CAConfigData.FallDamageDisplay}%" },
        { RogueLikeEffectType.ThreeCommons, $"Gain {3} random common talents" },
        { RogueLikeEffectType.DoubleOres, $"All ores drop double the amount" },
        { RogueLikeEffectType.OopsAllLegendaries, $"Your next reward will all be legendaries" },
        { RogueLikeEffectType.SharedHealth, $"Combine all players health, but everyone takes damage together" },
        { RogueLikeEffectType.AlwaysRegenMana, $"Continue to regen mana even when using mana but at 25% rate. (Normal mana regen when not using mana)" },
        { RogueLikeEffectType.ConvertDeadEnemies, $"10% chance for any enemies you kill to come back as shades (Probably too ambitious)" },
        { RogueLikeEffectType.FlyingMount, $"Gain a toggleable flying mount" },

        #endregion

        #region Legendary

        { RogueLikeEffectType.GodNpcs, $"Town npcs are immune to damage and have {CAConfigData.GodNpcDamageDisplay}% increased damage, and {CAConfigData.GodNpcASDisplay}% more attack speed" },
        { RogueLikeEffectType.GravityControl, $"Gain the ability to toggle the direction of gravity" },
        { RogueLikeEffectType.InfiniteAmmo, $"Gives all projectiles infinite ammo" },
        { RogueLikeEffectType.InfinitePierce, $"Gives all projectiles infinite pierce" },
        { RogueLikeEffectType.RandomOfEachNonlegendary, $"Gain {2} Commons, {2} uncommons, {2} rares and {2} epics" },
        { RogueLikeEffectType.Teleport, $"Teleport to your mouse locations on a hotkey (cd {CAConfigData.TeleportCdDisplay} seconds)" },
        { RogueLikeEffectType.DoubleLifeAndRegen, $"Doubles max life and life regen" },
        { RogueLikeEffectType.BillionaireEnemies, $"Enemies always drop between {CAConfigData.BillionareMinDropDisplay} and {CAConfigData.BillionareMaxDropDisplay}" },
        { RogueLikeEffectType.SecondLife, $"Once per in game die health to full if you were to die" },
        { RogueLikeEffectType.InfiniteConsumables, $"Consumables are no longer consumed" },
        { RogueLikeEffectType.DoubleSummonCount, $"Gain double pet summons" },

        #endregion

        #region Boss

        { RogueLikeEffectType.FriendlySlimes, "Slimes are now your friends" },
        { RogueLikeEffectType.EyeReward, "No effect text yet" },
        { RogueLikeEffectType.EaterReward, "No effect text yet" },
        { RogueLikeEffectType.BrainReward, "No effect text yet" },
        { RogueLikeEffectType.BeeReward, "No effect text yet" },
        { RogueLikeEffectType.SkeletronReward, "No effect text yet" },
        { RogueLikeEffectType.DeerReward, "No effect text yet" },
        { RogueLikeEffectType.WOFReward, "No effect text yet" },

        { RogueLikeEffectType.QueenSlimeReward, "No effect text yet" },
        { RogueLikeEffectType.TwinsRewards, "No effect text yet" },
        { RogueLikeEffectType.DestroyerReward, "No effect text yet" },
        { RogueLikeEffectType.SkeletronPrimeReward, "No effect text yet" },
        { RogueLikeEffectType.PlaneterraReward, "No effect text yet" },
        { RogueLikeEffectType.GolemReward, "No effect text yet" },
        { RogueLikeEffectType.DukeFishronReward, "No effect text yet" },
        { RogueLikeEffectType.EmpressReward, "No effect text yet" },
        { RogueLikeEffectType.LunaticReward, "No effect text yet" },
        { RogueLikeEffectType.SolPillarReward, "No effect text yet" },
        { RogueLikeEffectType.NPillarReward, "No effect text yet" },
        { RogueLikeEffectType.VPillarReward, "No effect text yet" },
        { RogueLikeEffectType.StarPillarReward, "No effect text yet" },
        { RogueLikeEffectType.MoonLordReward, "No effect text yet" },

        { RogueLikeEffectType.DarkMageReward, "No effect text yet" },
        { RogueLikeEffectType.OgreReward, "No effect text yet" },
        { RogueLikeEffectType.BetsyReward, "No effect text yet" },
        { RogueLikeEffectType.DutchmanReward, "No effect text yet" },
        { RogueLikeEffectType.MourningWoodReward, "No effect text yet" },
        { RogueLikeEffectType.PumpkingReward, "No effect text yet" },
        { RogueLikeEffectType.EverscreamReward, "No effect text yet" },
        { RogueLikeEffectType.SantaReward, "No effect text yet" },
        { RogueLikeEffectType.IceQueenReward, "No effect text yet" },
        { RogueLikeEffectType.SaucerReward, "No effect text yet" },

        #endregion

        #region Curse

        { RogueLikeEffectType.InfiniteEnemyPierce, $"You have insulted Artemis, she now grants enemy projectiles with infinite pierce" },
        { RogueLikeEffectType.AdditionalManaCostPercent, $"Your mana costs are increased by {CAConfigData.ExtraManaCostDisplay}%" },
        { RogueLikeEffectType.HurtFriendlies, $"Lose all empathy, your attacks now hit friendly npcs" },
        { RogueLikeEffectType.IncreaseEnemyHp, $"Enemies gain {CAConfigData.BulkUpHpDisplay}% more hp ({CAConfigData.BulkUpHpDisplay/2}% for bosses)" },
        { RogueLikeEffectType.FlammablePlayer, $"Enemies have learned the ways of the underworlds, their attack will set you on fire for {CAConfigData.BurningRageDPSDisplay} hp/s for {CAConfigData.BurningRageDurationDisplay} seconds" },
        { RogueLikeEffectType.FasterInfection, $"Infection spreads {CAConfigData.FasterInfectionDisplay}% faster in hardmode" },
        { RogueLikeEffectType.HardmodeEnemies, $"On death enemies have {CAConfigData.HardmodeEnemyDisplay}% to spawn a random non event hardmode energy" },
        { RogueLikeEffectType.OneHpBoss, $"Set your current hp to {1} when you a boss spawns" },
        { RogueLikeEffectType.EliteEnemies, $"Elite enemies have {CAConfigData.EliteEnemyBaseDisplay}% +({CAConfigData.EliteEnemiesStackDisplay}% per stack) spawning, having {100}% more health and contact damage" },
        { RogueLikeEffectType.RespawnBoss, $"Bosses will go back to full HP the first time they are killed" },
        { RogueLikeEffectType.Misfire, $"{CAConfigData.MisfireBaseDisplay}% chance (+{CAConfigData.MisfirePerStackDisplay}% per stack) for your attack deal {1} damage" },
        { RogueLikeEffectType.GravFlip, $"Gravity has a {CAConfigData.GravFlipDisplay}% chance to flip for {CAConfigData.GravFlipDurationDisplay} seconds when taking damage" },
        { RogueLikeEffectType.DebuffOnHit, $"{CAConfigData.OnHitDebuffDisplay}% chance to gain a random debuff upon being hit for {CAConfigData.OnHitDebuffDurationDisplay} seconds" }, //Not working
        { RogueLikeEffectType.ScreenFade, $"Your screen will fade to black for {CAConfigData.ScreenFadeDisplay} (cd {CAConfigData.ScreenFadeCDDisplay} seconds )when below 1/2 hp" },
        { RogueLikeEffectType.LoseMoneyOnHit, $"{CAConfigData.LoseMoneyChanceDisplay}% chance to drop 10% of your gold on hit" },
        { RogueLikeEffectType.StopMinimapDiscovery, $"The mini map will no longer reveal new areas" },

        #endregion


        #region Other

        { RogueLikeEffectType.Debug, "There isn't 5 valid powers, shouldn't happen" },
        { RogueLikeEffectType.Size, "Big no no if you see this" }

        #endregion

    };

    public static void UpdateEffectText()
    {
        #region Common

        EffectText[RogueLikeEffectType.BonusFlatHealth] = $"Adds {CAConfigData.FlatHealthAmount} max HP";
        EffectText[RogueLikeEffectType.ExtraSummonSlot] = "Provides an additional summon slot";
        EffectText[RogueLikeEffectType.ExtraLuck] = $"Increase luck by {CAConfigData.ExtraLuckAmount}";
        EffectText[RogueLikeEffectType.CheaperShops] = $"Decrease shop prices by {CAConfigData.CheaperShopsDisplay}%";
        EffectText[RogueLikeEffectType.HealthRegen] = $"Increases health regen by {CAConfigData.HealthRegenDisplay}";
        EffectText[RogueLikeEffectType.ManaRegen] = $"Increases mana regen by {CAConfigData.ManaRegenDisplay} ";
        EffectText[RogueLikeEffectType.DamageBoostMelee] = $"Increase melee damage by {5}%";
        EffectText[RogueLikeEffectType.DamageBoostRanged] = $"Increase ranged damage by {5}%";
        EffectText[RogueLikeEffectType.DamageBoostMagic] = $"Increase magic damage by {5}%";
        EffectText[RogueLikeEffectType.DamageBoostSummon] = $"Increase summon damage by {5}%";
        EffectText[RogueLikeEffectType.Knockback] = $"Increase knockback by {CAConfigData.KnockbackDisplay}%";
        EffectText[RogueLikeEffectType.FasterMining] = $"Allows you to mine {CAConfigData.MineSpeedDisplay}% faster";
        EffectText[RogueLikeEffectType.FasterPlacing] = $"Allows you to place blocks {CAConfigData.PlaceSpeedDisplay}% faster";
        EffectText[RogueLikeEffectType.FishingPower] = $"Adds {CAConfigData.FishingPowerDisplay} fishing power";
        EffectText[RogueLikeEffectType.MoreLures] = "Provides an extra lure when fishing";

        #endregion

        #region Uncommon

        EffectText[RogueLikeEffectType.FlammableMobs] = $"Attacks set mobs on fire for {CAConfigData.IfritDpsDisplay} hp/s of damage for {CAConfigData.IfritDurationDisplay} seconds";
        EffectText[RogueLikeEffectType.BonusPercentHealth] = $"Gain {CAConfigData.PercentHealthDisplay}% more health";
        EffectText[RogueLikeEffectType.GuaranteeEpic] = "Your next reward options are all epic";
        EffectText[RogueLikeEffectType.FasterSummons] = $"Your summons move and fire {CAConfigData.FasterSummonMSDisplay}% faster";
        EffectText[RogueLikeEffectType.RandomPermBuff] = "Gain a random potion buff permanently";
        EffectText[RogueLikeEffectType.Endurance] = $"Gain {CAConfigData.EnduranceDisplay}% damage reduction";
        EffectText[RogueLikeEffectType.Movespeed] = $"Gain {CAConfigData.MovespeedDisplay}% movespeed";
        EffectText[RogueLikeEffectType.RicherEnemies] = $"Enemies drop {CAConfigData.ExtraCoinPercentDisplay}% more coins";
        EffectText[RogueLikeEffectType.LongerBuffs] = $"Buffs last {CAConfigData.BuffDurationDisplay}% longer";

        #endregion

        #region Rare

        EffectText[RogueLikeEffectType.InstaKill] = $"{CAConfigData.InstaKillDisplay}% chance to instakill a non boss";
        EffectText[RogueLikeEffectType.ExtraRerolls] = $"Gain {3} rerolls";
        EffectText[RogueLikeEffectType.GainMoney] = $"Gain between {CAConfigData.FlatMoneyMinDisplay} silver and {CAConfigData.FlatMoneyMaxDisplay} platinum";
        EffectText[RogueLikeEffectType.ExtraCraft] = $"5% chance to get an extra item when crafting";
        EffectText[RogueLikeEffectType.FreeLightPet] = "Gives you a permanent free pet that generates a lot of light";
        EffectText[RogueLikeEffectType.TurretPet] = "Gives you a flying drone that shoots enemies";
        EffectText[RogueLikeEffectType.HealAbility] = $"Active ability that heals you and nearby allies for {CAConfigData.HealAbilityDisplay}hp (cd {CAConfigData.HealAbilityCdDisplay} seconds)";
        EffectText[RogueLikeEffectType.DamageBoostAll] = $"Gives a {CAConfigData.AllDamageBoostDisplay}% damage boost to all damage";
        EffectText[RogueLikeEffectType.ExtraChoice] = $"Gain a {5}th choice for future rewards";
        EffectText[RogueLikeEffectType.GroundMount] = "Gain a toggleable permanent mount";

        #endregion

        #region Epic

        EffectText[RogueLikeEffectType.SlowEnemiesOnHit] = $"Attacks slow enemies by {CAConfigData.ShivaSlowDisplay}% for {CAConfigData.ShivaDurationDisplay} seconds";
        EffectText[RogueLikeEffectType.GlassPlayer] = $"Increases all damage by {CAConfigData.GlassPlayerDamageDisplay}% but reduces health to {CAConfigData.GlassPlayerMaxHealthDisplay}%";
        EffectText[RogueLikeEffectType.Swarm] = $"When one enemy would spawn {CAConfigData.SwarmSpawnDisplay} spawn instead but have {CAConfigData.SwarmHealthDisplay}% health";
        EffectText[RogueLikeEffectType.DoubleJumpAndFall] = $"Double your amount of jumps but increase fall damage by {CAConfigData.FallDamageDisplay}%";
        EffectText[RogueLikeEffectType.ThreeCommons] = $"Gain {3} random common talents";
        EffectText[RogueLikeEffectType.DoubleOres] = "All ores drop double the amount";
        EffectText[RogueLikeEffectType.OopsAllLegendaries] = "Your next reward will all be legendaries";
        EffectText[RogueLikeEffectType.SharedHealth] = "Combine all players health, but everyone takes damage together";
        EffectText[RogueLikeEffectType.AlwaysRegenMana] = "Mana regen even when casting";
        EffectText[RogueLikeEffectType.ConvertDeadEnemies] = "10% chance for any enemies you kill to come back as shades (Probably too ambitious)";
        EffectText[RogueLikeEffectType.FlyingMount] = "Gain a toggleable flying mount";

        #endregion

        #region Legendary

        EffectText[RogueLikeEffectType.GodNpcs] = "Town npcs are immune to damage and have greatly increased attack speed and health";
        EffectText[RogueLikeEffectType.GravityControl] = "Gain the ability to toggle the direction of gravity";
        EffectText[RogueLikeEffectType.InfiniteAmmo] = "Gives all projectiles infinite ammo";
        EffectText[RogueLikeEffectType.InfinitePierce] = "Gives all projectiles infinite pierce";
        EffectText[RogueLikeEffectType.RandomOfEachNonlegendary] = $"Gain {2} Commons, {2} uncommons, {2} rares and {2} epics";
        EffectText[RogueLikeEffectType.Teleport] = $"Teleport to your mouse locations on a hotkey (cd {CAConfigData.TeleportCdDisplay} seconds)";
        EffectText[RogueLikeEffectType.DoubleLifeAndRegen] = "Doubles max life and life regen";
        EffectText[RogueLikeEffectType.BillionaireEnemies] = "No effect text yet";
        EffectText[RogueLikeEffectType.SecondLife] = "Once per in game day heal to full if you were to die";
        EffectText[RogueLikeEffectType.InfiniteConsumables] = "Consumables are no longer consumed";
        EffectText[RogueLikeEffectType.DoubleSummonCount] = "Gain double pet summons";

        #endregion

        #region Curse

        EffectText[RogueLikeEffectType.InfiniteEnemyPierce] = "You have insulted Artemis, she now grants enemy projectiles with infinite pierce";
        EffectText[RogueLikeEffectType.AdditionalManaCostPercent] = $"Your mana costs are increased by {CAConfigData.ExtraManaCostDisplay}%";
        EffectText[RogueLikeEffectType.HurtFriendlies] = "Lose all empathy, your attacks now hit friendly npcs";
        EffectText[RogueLikeEffectType.IncreaseEnemyHp] = $"Enemies gain {CAConfigData.BulkUpHpDisplay}% more hp ({CAConfigData.BulkUpHpDisplay / 2}% for bosses)";
        EffectText[RogueLikeEffectType.FlammablePlayer] = $"Enemies have learned the ways of the underworlds, their attack will set you on fire for {CAConfigData.BurningRageDPSDisplay} hp/s for {CAConfigData.BurningRageDurationDisplay} seconds";
        EffectText[RogueLikeEffectType.FasterInfection] = $"Infection spreads {CAConfigData.FasterInfectionDisplay}% faster in hardmode";
        EffectText[RogueLikeEffectType.HardmodeEnemies] = $"On death enemies have a {CAConfigData.HardmodeEnemyDisplay}% to spawn a random non event hardmode energy";
        EffectText[RogueLikeEffectType.OneHpBoss] = $"Set your current hp to {1} when you a boss spawns";
        EffectText[RogueLikeEffectType.EliteEnemies] = $"Elite enemies have {CAConfigData.EliteEnemyBaseDisplay}% +({CAConfigData.EliteEnemiesStackDisplay}% per stack) spawning, having {100}% more health and contact damage";
        EffectText[RogueLikeEffectType.RespawnBoss] = "Bosses will go back to full HP the first time they are killed";
        EffectText[RogueLikeEffectType.Misfire] = $"{CAConfigData.MisfireBaseDisplay}% chance (+{CAConfigData.MisfirePerStackDisplay}% per stack) for your attack deal {1} damage";
        EffectText[RogueLikeEffectType.GravFlip] = $"Gravity has a {CAConfigData.GravFlipDisplay}% chance to flip for {CAConfigData.GravFlipDurationDisplay} seconds when taking damage";
        EffectText[RogueLikeEffectType.DebuffOnHit] = $"{CAConfigData.OnHitDebuffDisplay}% chance to gain a random debuff upon being hit for {CAConfigData.OnHitDebuffDurationDisplay} seconds";
        EffectText[RogueLikeEffectType.ScreenFade] = $"Your screen will fade to black for {CAConfigData.ScreenFadeDisplay} (cd {CAConfigData.ScreenFadeCDDisplay} seconds) when below 1/2 hp";
        EffectText[RogueLikeEffectType.LoseMoneyOnHit] = $"{CAConfigData.LoseMoneyChanceDisplay}% chance to drop 10% of your gold on hit";
        EffectText[RogueLikeEffectType.StopMinimapDiscovery] = "The mini map will no longer reveal new areas";

    #endregion
}



    static EffectLibrary()
    {
        PositiveEffects = AllEffects.Values.Where(e => e.RewardType == RewardType.Talent).ToList();
        NegativeEffects = AllEffects.Values.Where(e => e.RewardType == RewardType.Curse).ToList();
    }


    public static List<EffectDefinition> GetRandomEffect(HashSet<RogueLikeEffectType> exclusionList, RewardType rewardType, EffectRarity r = EffectRarity.Common,
        int count = 1)
    {
        List<EffectDefinition> effectPool;
        List<EffectDefinition> randomEffects;
        switch (rewardType)
        {
            case RewardType.Curse:
                effectPool = NegativeEffects.Where(e => e.Rarity == EffectRarity.Debuff).ToList();
                if (exclusionList != null)
                {
                    effectPool = effectPool.Where(e => !exclusionList.Contains(e.EffectType)).ToList();
                }
                while (effectPool.Count < 5)
                {
                    Main.NewText("Could not fine enough available curses");
                    effectPool.Add(Debug);
                }
                randomEffects = new List<EffectDefinition>();
                if (effectPool.Count == 0)
                    return randomEffects;
                break;
            case RewardType.Talent:
                EffectRarity rarity;
                if (r == EffectRarity.Common)
                {
                    rarity = GetRandomRarity();
                }
                else
                {
                    rarity = r;
                }

                //Maybe precompute a list of a thing of each rarity
                effectPool = PositiveEffects.Where(e => e.Rarity == rarity).ToList();
                if (exclusionList != null && exclusionList.Count > 0)
                {
                    effectPool = effectPool.Where(e => !exclusionList.Contains(e.EffectType)).ToList();
                }
                if (effectPool.Count < 5)
                {
                    while (effectPool.Count < 5)
                    {
                        effectPool.Add(Debug);
                        Main.NewText($"Could not fine enough available talents of {rarity}");
                    }

                }
                randomEffects = new List<EffectDefinition>();

                if (effectPool.Count == 0)
                    return randomEffects;
                break;
            default:
                throw new Exception("Bad Reward Type");
                break;

        }
        //TODO only randomly shuffle first count amount i guess
        // Shuffle  (Fisher–Yates)
        for (int i = effectPool.Count - 1; i > 0; i--)
        {
            int j = Main.rand.Next(i + 1);
            // Special c# swap some as xor swap
            (effectPool[i], effectPool[j]) = (effectPool[j], effectPool[i]);
        }
        // Take as many as we can, but not more than exist
        int take = Math.Min(count, effectPool.Count);
        for (int i = 0; i < take; i++)
        {
            randomEffects.Add(effectPool[i]);
        }
        return randomEffects;
    }

    static EffectRarity GetRandomRarity(EffectRarity startRarity = EffectRarity.Common)
    {
        EffectRarity currentRarity = startRarity;
        while (currentRarity < EffectRarity.Legendary)
        {
            int roll = Main.rand.Next(0, 101);
            if (UpgradeChances[(int)currentRarity] < roll)
            {
                break;
            }
            currentRarity++;
        }
        return currentRarity;
    }

    public static List<EffectDefinition> GetRandomPositiveEffectsOfRarity(EffectRarity rarity, List<EffectDefinition> exclusionList, int count = 1)
    {
        List<EffectDefinition> posEffectsPool = PositiveEffects.Where(e => e.Rarity == rarity).ToList();

        if (posEffectsPool.Count < 5)
        {
            posEffectsPool = new List<EffectDefinition>(PositiveEffects);
        }
        var randomEffects = new List<EffectDefinition>(count);

        if (posEffectsPool.Count == 0)
            return randomEffects;

        // Shuffle  (Fisher–Yates)
        for (int i = posEffectsPool.Count - 1; i > 0; i--)
        {
            int j = Main.rand.Next(i + 1);
            // Special c# swap some as xor swap
            (posEffectsPool[i], posEffectsPool[j]) = (posEffectsPool[j], posEffectsPool[i]);
        }

        // Take as many as we can, but not more than exist
        int take = Math.Min(count, posEffectsPool.Count);
        for (int i = 0; i < take; i++)
        {
            randomEffects.Add(posEffectsPool[i]);
        }
        return randomEffects;
    }
}