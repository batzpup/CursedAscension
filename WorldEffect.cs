using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terraria;
using Terraria.Utilities;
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
    LongArms,
    HighVelocity,
    ThriftyCaster,
    LongWhip,
    KeenEye,
    TurtleShell,
    SharpEdges,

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
    Frenzy,
    RapidFire,
    QuickCast,
    FocusFire,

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
    Bloodthirst,
    Sharpshooter,
    ArcaneStockpile,
    Fortify,
    BrutalCrits,

    //Epic
    SlowEnemiesOnHit, // Curse of Shiva
    GlassPlayer, // Hero of Glass
    Swarm, // swarming evil
    DoubleJumpAndFall, // The greater fall
    ThreeCommons, // Blessings of the meek
    DoubleBars, // Natures bounty
    OopsAllLegendaries, // OopsAllLegendaries
    SharedHealth, // All for one
    AlwaysRegenMana, // Spellslinger
    ConvertDeadEnemies, // Shadow Monarch
    FlyingMount, // Gain random flying mount
    Executioner,
    Ricochet,
    ChainSpark,
    PackTactics,
    EchoStrike,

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
    Overkill,
    BossHunter,

    //Boss Specific
    //Real bosses
    FriendlySlimes, // Usurper
    EyeReward,
    EaterReward, //
    BrainReward,
    BeeReward,
    SkeletronReward,
    DeerReward,
    WOFReward, //

    // --- Hardmode---
    QueenSlimeReward,
    TwinsRewards,
    DestroyerReward,
    SkeletronPrimeReward,
    PlaneterraReward,
    GolemReward,
    DukeFishronReward,
    EmpressReward,
    EmpressNightReward,
    LunaticReward,
    SolPillarReward,
    NPillarReward,
    VPillarReward,
    StarPillarReward,
    MoonLordReward, // 


    //Events
    GoblinArmyReward,
    OldOnesArmyReward,
    PirateReward,
    PumpkinMoonReward,
    FrostMoonReward,
    MartianReward,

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
    Frail,
    RustyArmor,
    HeavyBoots,
    Blunted,
    BadMedicine,
    BadReputation,
    CrackedGuard,
    Jinxed,
    SharpClaws,
    Crowded,
    Hardened,
    BossPride,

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
    Plague, // Worse than a normal curse, but the next curse is skipped
}

public enum EffectScope : byte
{
    Personal,
    World,
}

public class EffectDefinition
{
    public const int InfiniteStacks = int.MaxValue;

    public RogueLikeEffectType EffectType;
    public RewardType RewardType;
    public EffectScope Scope;
    public EffectRarity Rarity;
    public int MaxStacks;

    public EffectDefinition(RogueLikeEffectType effectTypeType, RewardType rewardType, EffectScope scope, EffectRarity rarity = EffectRarity.Debug, int maxStacks = InfiniteStacks)
    {
        EffectType = effectTypeType;
        RewardType = rewardType;
        Scope = scope;
        Rarity = rarity;
        MaxStacks = maxStacks;
    }

    public string GetStackText(int count) => MaxStacks == InfiniteStacks ? null : $"{count}/{MaxStacks}";
}

public class WorldEffect
{
    public readonly EffectDefinition Effect;
    public int Count;
    public bool IsMaxed => Count >= Effect.MaxStacks;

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
        sb.AppendLine($"Max stacks: {Effect.MaxStacks}");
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

    public static readonly EffectDefinition BonusFlatHealth = new(RogueLikeEffectType.BonusFlatHealth, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition BonusFlatMana = new(RogueLikeEffectType.BonusFlatMana, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition ExtraLuck = new(RogueLikeEffectType.ExtraLuck, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition CheaperShops = new(RogueLikeEffectType.CheaperShops, RewardType.Talent, EffectScope.Personal, EffectRarity.Common, 20);
    public static readonly EffectDefinition HealthRegen = new(RogueLikeEffectType.HealthRegen, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition ManaRegen = new(RogueLikeEffectType.ManaRegen, RewardType.Talent, EffectScope.Personal, EffectRarity.Common, 1);
    public static readonly EffectDefinition DamageBoostMelee = new(RogueLikeEffectType.DamageBoostMelee, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition DamageBoostRanged = new(RogueLikeEffectType.DamageBoostRanged, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition DamageBoostMagic = new(RogueLikeEffectType.DamageBoostMagic, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition DamageBoostSummon = new(RogueLikeEffectType.DamageBoostSummon, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition Knockback = new(RogueLikeEffectType.Knockback, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition FasterMining = new(RogueLikeEffectType.FasterMining, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition FasterPlacing = new(RogueLikeEffectType.FasterPlacing, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition FishingPower = new(RogueLikeEffectType.FishingPower, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition MoreLures = new(RogueLikeEffectType.MoreLures, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition LongArms = new(RogueLikeEffectType.LongArms, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition HighVelocity = new(RogueLikeEffectType.HighVelocity, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition ThriftyCaster = new(RogueLikeEffectType.ThriftyCaster, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition LongWhip = new(RogueLikeEffectType.LongWhip, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition KeenEye = new(RogueLikeEffectType.KeenEye, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition TurtleShell = new(RogueLikeEffectType.TurtleShell, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);
    public static readonly EffectDefinition SharpEdges = new(RogueLikeEffectType.SharpEdges, RewardType.Talent, EffectScope.Personal, EffectRarity.Common);

    #endregion

    #region Uncommon

    public static readonly EffectDefinition FlammableMobs = new(RogueLikeEffectType.FlammableMobs, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition BonusPercentHealth = new(RogueLikeEffectType.BonusPercentHealth, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition GuaranteeEpic = new(RogueLikeEffectType.GuaranteeEpic, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition FasterSummons = new(RogueLikeEffectType.FasterSummons, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition RandomPermBuff = new(RogueLikeEffectType.RandomPermBuff, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon, RandomPicks.Buffs.Length);
    public static readonly EffectDefinition Endurance = new(RogueLikeEffectType.Endurance, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition Movespeed = new(RogueLikeEffectType.Movespeed, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition RicherEnemies = new(RogueLikeEffectType.RicherEnemies, RewardType.Talent, EffectScope.World, EffectRarity.Uncommon);
    public static readonly EffectDefinition LongerBuffs = new(RogueLikeEffectType.LongerBuffs, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition ExtraSummonSlot = new(RogueLikeEffectType.ExtraSummonSlot, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition Frenzy = new(RogueLikeEffectType.Frenzy, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition RapidFire = new(RogueLikeEffectType.RapidFire, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition QuickCast = new(RogueLikeEffectType.QuickCast, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);
    public static readonly EffectDefinition FocusFire = new(RogueLikeEffectType.FocusFire, RewardType.Talent, EffectScope.Personal, EffectRarity.Uncommon);

    #endregion

    #region Rare

    public static readonly EffectDefinition InstaKill = new(RogueLikeEffectType.InstaKill, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare);
    public static readonly EffectDefinition ExtraRerolls = new(RogueLikeEffectType.ExtraRerolls, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare);
    public static readonly EffectDefinition GainMoney = new(RogueLikeEffectType.GainMoney, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare);
    public static readonly EffectDefinition ExtraCraft = new(RogueLikeEffectType.ExtraCraft, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare);
    public static readonly EffectDefinition FreeLightPet = new(RogueLikeEffectType.FreeLightPet, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare, 1);
    public static readonly EffectDefinition TurretPet = new(RogueLikeEffectType.TurretPet, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare, 1);
    public static readonly EffectDefinition HealAbility = new(RogueLikeEffectType.HealAbility, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare, 1);
    public static readonly EffectDefinition DamageBoostAll = new(RogueLikeEffectType.DamageBoostAll, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare);
    public static readonly EffectDefinition ExtraChoice = new(RogueLikeEffectType.ExtraChoice, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare, 1);
    public static readonly EffectDefinition GroundMount = new(RogueLikeEffectType.GroundMount, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare, 1);
    public static readonly EffectDefinition Bloodthirst = new(RogueLikeEffectType.Bloodthirst, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare);
    public static readonly EffectDefinition Sharpshooter = new(RogueLikeEffectType.Sharpshooter, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare);
    public static readonly EffectDefinition ArcaneStockpile = new(RogueLikeEffectType.ArcaneStockpile, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare);
    public static readonly EffectDefinition Fortify = new(RogueLikeEffectType.Fortify, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare);
    public static readonly EffectDefinition BrutalCrits = new(RogueLikeEffectType.BrutalCrits, RewardType.Talent, EffectScope.Personal, EffectRarity.Rare);

    #endregion

    #region Epic

    public static readonly EffectDefinition SlowEnemiesOnHit = new(RogueLikeEffectType.SlowEnemiesOnHit, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic, 1);
    public static readonly EffectDefinition GlassPlayer = new(RogueLikeEffectType.GlassPlayer, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic, 1);
    public static readonly EffectDefinition DoubleSpawnHalfHp = new(RogueLikeEffectType.Swarm, RewardType.Talent, EffectScope.World, EffectRarity.Epic, 1);
    public static readonly EffectDefinition DoubleJumpAndFall = new(RogueLikeEffectType.DoubleJumpAndFall, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic, 1);
    public static readonly EffectDefinition ThreeCommons = new(RogueLikeEffectType.ThreeCommons, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic);
    public static readonly EffectDefinition DoubleOres = new(RogueLikeEffectType.DoubleBars, RewardType.Talent, EffectScope.World, EffectRarity.Epic, 1);
    public static readonly EffectDefinition OopsAllLegendaries = new(RogueLikeEffectType.OopsAllLegendaries, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic);
    public static readonly EffectDefinition SharedHealth = new(RogueLikeEffectType.SharedHealth, RewardType.Talent, EffectScope.World, EffectRarity.Epic, 1);
    public static readonly EffectDefinition AlwaysRegenMana = new(RogueLikeEffectType.AlwaysRegenMana, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic, 1);
    public static readonly EffectDefinition ConvertDeadEnemies = new(RogueLikeEffectType.ConvertDeadEnemies, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic, 1);
    public static readonly EffectDefinition FlyingMount = new(RogueLikeEffectType.FlyingMount, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic, 1);
    public static readonly EffectDefinition Executioner = new(RogueLikeEffectType.Executioner, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic);
    public static readonly EffectDefinition Ricochet = new(RogueLikeEffectType.Ricochet, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic);
    public static readonly EffectDefinition ChainSpark = new(RogueLikeEffectType.ChainSpark, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic);
    public static readonly EffectDefinition PackTactics = new(RogueLikeEffectType.PackTactics, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic);
    public static readonly EffectDefinition EchoStrike = new(RogueLikeEffectType.EchoStrike, RewardType.Talent, EffectScope.Personal, EffectRarity.Epic);

    #endregion

    #region Legendary

    public static readonly EffectDefinition GodNpcs = new(RogueLikeEffectType.GodNpcs, RewardType.Talent, EffectScope.World, EffectRarity.Legendary, 1);
    public static readonly EffectDefinition GravityControl = new(RogueLikeEffectType.GravityControl, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary, 1);
    public static readonly EffectDefinition InfiniteAmmo = new(RogueLikeEffectType.InfiniteAmmo, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary, 1);
    public static readonly EffectDefinition InfinitePierce = new(RogueLikeEffectType.InfinitePierce, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary, 1);
    public static readonly EffectDefinition RandomOfEachNonlegendary = new(RogueLikeEffectType.RandomOfEachNonlegendary, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary);
    public static readonly EffectDefinition Teleport = new(RogueLikeEffectType.Teleport, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary, 1);
    public static readonly EffectDefinition DoubleLifeAndRegen = new(RogueLikeEffectType.DoubleLifeAndRegen, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary, 1);
    public static readonly EffectDefinition BillionaireEnemies = new(RogueLikeEffectType.BillionaireEnemies, RewardType.Talent, EffectScope.World, EffectRarity.Legendary, 1);
    public static readonly EffectDefinition SecondLife = new(RogueLikeEffectType.SecondLife, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary, 1);
    public static readonly EffectDefinition InfiniteConsumables = new(RogueLikeEffectType.InfiniteConsumables, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary, 1);
    public static readonly EffectDefinition DoubleSummoner = new(RogueLikeEffectType.DoubleSummonCount, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary, 1);
    public static readonly EffectDefinition Overkill = new(RogueLikeEffectType.Overkill, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary);
    public static readonly EffectDefinition BossHunter = new(RogueLikeEffectType.BossHunter, RewardType.Talent, EffectScope.Personal, EffectRarity.Legendary);

    #endregion

    #region Boss

    public static readonly EffectDefinition FriendlySlimes = new(RogueLikeEffectType.FriendlySlimes, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition EyeReward = new(RogueLikeEffectType.EyeReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition EaterReward = new(RogueLikeEffectType.EaterReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition BrainReward = new(RogueLikeEffectType.BrainReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition BeeReward = new(RogueLikeEffectType.BeeReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition SkeletronReward = new(RogueLikeEffectType.SkeletronReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition DeerReward = new(RogueLikeEffectType.DeerReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition WOFReward = new(RogueLikeEffectType.WOFReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition QueenSlimeReward = new(RogueLikeEffectType.QueenSlimeReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition TwinsRewards = new(RogueLikeEffectType.TwinsRewards, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition DestroyerReward = new(RogueLikeEffectType.DestroyerReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition SkeletronPrimeReward = new(RogueLikeEffectType.SkeletronPrimeReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition PlaneterraReward = new(RogueLikeEffectType.PlaneterraReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition GolemReward = new(RogueLikeEffectType.GolemReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition DukeFishronReward = new(RogueLikeEffectType.DukeFishronReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition EmpressReward = new(RogueLikeEffectType.EmpressReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition EmpressNightReward = new(RogueLikeEffectType.EmpressNightReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition LunaticReward = new(RogueLikeEffectType.LunaticReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition SolPillarReward = new(RogueLikeEffectType.SolPillarReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition NPillarReward = new(RogueLikeEffectType.NPillarReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition VPillarReward = new(RogueLikeEffectType.VPillarReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition StarPillarReward = new(RogueLikeEffectType.StarPillarReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition MoonLordReward = new(RogueLikeEffectType.MoonLordReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition GoblinArmyReward = new(RogueLikeEffectType.GoblinArmyReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition OldOnesArmyReward = new(RogueLikeEffectType.OldOnesArmyReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition PirateReward = new(RogueLikeEffectType.PirateReward, RewardType.Talent, EffectScope.World, EffectRarity.Boss, 1);
    public static readonly EffectDefinition PumpkinMoonReward = new(RogueLikeEffectType.PumpkinMoonReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition FrostMoonReward = new(RogueLikeEffectType.FrostMoonReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);
    public static readonly EffectDefinition MartianReward = new(RogueLikeEffectType.MartianReward, RewardType.Talent, EffectScope.Personal, EffectRarity.Boss, 1);

    #endregion

    #region Curse

    public static readonly EffectDefinition InfiniteEnemyPierce = new(RogueLikeEffectType.InfiniteEnemyPierce, RewardType.Curse, EffectScope.World, EffectRarity.Debuff, 1);
    public static readonly EffectDefinition AdditionalManaCostPercent = new(RogueLikeEffectType.AdditionalManaCostPercent, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition HurtFriendlies = new(RogueLikeEffectType.HurtFriendlies, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff, 1);
    public static readonly EffectDefinition IncreaseEnemyHp = new(RogueLikeEffectType.IncreaseEnemyHp, RewardType.Curse, EffectScope.World, EffectRarity.Debuff);
    public static readonly EffectDefinition FlammablePlayer = new(RogueLikeEffectType.FlammablePlayer, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff, 1);
    public static readonly EffectDefinition FasterInfection = new(RogueLikeEffectType.FasterInfection, RewardType.Curse, EffectScope.World, EffectRarity.Debuff, 1);
    public static readonly EffectDefinition HardmodeEnemies = new(RogueLikeEffectType.HardmodeEnemies, RewardType.Curse, EffectScope.World, EffectRarity.Debuff, 1);
    public static readonly EffectDefinition OneHpBoss = new(RogueLikeEffectType.OneHpBoss, RewardType.Curse, EffectScope.Personal, EffectRarity.Plague, 1);
    public static readonly EffectDefinition EliteEnemies = new(RogueLikeEffectType.EliteEnemies, RewardType.Curse, EffectScope.World, EffectRarity.Debuff);
    public static readonly EffectDefinition RespawnBoss = new(RogueLikeEffectType.RespawnBoss, RewardType.Curse, EffectScope.World, EffectRarity.Plague, 1);
    public static readonly EffectDefinition Misfire = new(RogueLikeEffectType.Misfire, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition GravFlip = new(RogueLikeEffectType.GravFlip, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition DebuffOnHit = new(RogueLikeEffectType.DebuffOnHit, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition ScreenFade = new(RogueLikeEffectType.ScreenFade, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff, 1);
    public static readonly EffectDefinition LoseMoneyOnHit = new(RogueLikeEffectType.LoseMoneyOnHit, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition DarkMinimap = new(RogueLikeEffectType.StopMinimapDiscovery, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff, 1);
    public static readonly EffectDefinition Frail = new(RogueLikeEffectType.Frail, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition RustyArmor = new(RogueLikeEffectType.RustyArmor, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition HeavyBoots = new(RogueLikeEffectType.HeavyBoots, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition Blunted = new(RogueLikeEffectType.Blunted, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition BadMedicine = new(RogueLikeEffectType.BadMedicine, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition BadReputation = new(RogueLikeEffectType.BadReputation, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition CrackedGuard = new(RogueLikeEffectType.CrackedGuard, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition Jinxed = new(RogueLikeEffectType.Jinxed, RewardType.Curse, EffectScope.Personal, EffectRarity.Debuff);
    public static readonly EffectDefinition SharpClaws = new(RogueLikeEffectType.SharpClaws, RewardType.Curse, EffectScope.World, EffectRarity.Debuff);
    public static readonly EffectDefinition Crowded = new(RogueLikeEffectType.Crowded, RewardType.Curse, EffectScope.World, EffectRarity.Debuff);
    public static readonly EffectDefinition Hardened = new(RogueLikeEffectType.Hardened, RewardType.Curse, EffectScope.World, EffectRarity.Debuff);
    public static readonly EffectDefinition BossPride = new(RogueLikeEffectType.BossPride, RewardType.Curse, EffectScope.World, EffectRarity.Debuff);

    #endregion

    #region Other

    public static readonly EffectDefinition Debug = new(RogueLikeEffectType.Debug, RewardType.Talent, EffectScope.Personal, EffectRarity.Debug, 1);
    public static readonly EffectDefinition Size = new(RogueLikeEffectType.Size, RewardType.Talent, EffectScope.Personal, EffectRarity.Debug, 1);

    #endregion

    public static readonly List<EffectDefinition> PositiveEffects;
    public static readonly List<EffectDefinition> NegativeEffects;

    public static readonly Dictionary<RogueLikeEffectType, EffectDefinition> AllEffects = new Dictionary<RogueLikeEffectType, EffectDefinition> {

        #region Common

        { RogueLikeEffectType.BonusFlatHealth, BonusFlatHealth },
        { RogueLikeEffectType.BonusFlatMana, BonusFlatMana },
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
        { RogueLikeEffectType.LongArms, LongArms },
        { RogueLikeEffectType.HighVelocity, HighVelocity },
        { RogueLikeEffectType.ThriftyCaster, ThriftyCaster },
        { RogueLikeEffectType.LongWhip, LongWhip },
        { RogueLikeEffectType.KeenEye, KeenEye },
        { RogueLikeEffectType.TurtleShell, TurtleShell },
        { RogueLikeEffectType.SharpEdges, SharpEdges },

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
        { RogueLikeEffectType.Frenzy, Frenzy },
        { RogueLikeEffectType.RapidFire, RapidFire },
        { RogueLikeEffectType.QuickCast, QuickCast },
        { RogueLikeEffectType.FocusFire, FocusFire },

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
        { RogueLikeEffectType.Bloodthirst, Bloodthirst },
        { RogueLikeEffectType.Sharpshooter, Sharpshooter },
        { RogueLikeEffectType.ArcaneStockpile, ArcaneStockpile },
        { RogueLikeEffectType.Fortify, Fortify },
        { RogueLikeEffectType.BrutalCrits, BrutalCrits },

        #endregion

        #region Epic

        { RogueLikeEffectType.SlowEnemiesOnHit, SlowEnemiesOnHit },
        { RogueLikeEffectType.GlassPlayer, GlassPlayer },
        { RogueLikeEffectType.Swarm, DoubleSpawnHalfHp },
        { RogueLikeEffectType.DoubleJumpAndFall, DoubleJumpAndFall },
        { RogueLikeEffectType.ThreeCommons, ThreeCommons },
        { RogueLikeEffectType.DoubleBars, DoubleOres },
        { RogueLikeEffectType.OopsAllLegendaries, OopsAllLegendaries },
        { RogueLikeEffectType.SharedHealth, SharedHealth },
        { RogueLikeEffectType.AlwaysRegenMana, AlwaysRegenMana },
        { RogueLikeEffectType.ConvertDeadEnemies, ConvertDeadEnemies },
        { RogueLikeEffectType.FlyingMount, FlyingMount },
        { RogueLikeEffectType.Executioner, Executioner },
        { RogueLikeEffectType.Ricochet, Ricochet },
        { RogueLikeEffectType.ChainSpark, ChainSpark },
        { RogueLikeEffectType.PackTactics, PackTactics },
        { RogueLikeEffectType.EchoStrike, EchoStrike },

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
        { RogueLikeEffectType.Overkill, Overkill },
        { RogueLikeEffectType.BossHunter, BossHunter },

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
        { RogueLikeEffectType.EmpressNightReward, EmpressNightReward },
        { RogueLikeEffectType.LunaticReward, LunaticReward },
        { RogueLikeEffectType.SolPillarReward, SolPillarReward },
        { RogueLikeEffectType.NPillarReward, NPillarReward },
        { RogueLikeEffectType.VPillarReward, VPillarReward },
        { RogueLikeEffectType.StarPillarReward, StarPillarReward },
        { RogueLikeEffectType.MoonLordReward, MoonLordReward },
        { RogueLikeEffectType.GoblinArmyReward, GoblinArmyReward },
        { RogueLikeEffectType.OldOnesArmyReward, OldOnesArmyReward },
        { RogueLikeEffectType.PirateReward, PirateReward },
        { RogueLikeEffectType.PumpkinMoonReward, PumpkinMoonReward },
        { RogueLikeEffectType.FrostMoonReward, FrostMoonReward },
        { RogueLikeEffectType.MartianReward, MartianReward },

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
        { RogueLikeEffectType.Frail, Frail },
        { RogueLikeEffectType.RustyArmor, RustyArmor },
        { RogueLikeEffectType.HeavyBoots, HeavyBoots },
        { RogueLikeEffectType.Blunted, Blunted },
        { RogueLikeEffectType.BadMedicine, BadMedicine },
        { RogueLikeEffectType.BadReputation, BadReputation },
        { RogueLikeEffectType.CrackedGuard, CrackedGuard },
        { RogueLikeEffectType.Jinxed, Jinxed },
        { RogueLikeEffectType.SharpClaws, SharpClaws },
        { RogueLikeEffectType.Crowded, Crowded },
        { RogueLikeEffectType.Hardened, Hardened },
        { RogueLikeEffectType.BossPride, BossPride },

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
        { RogueLikeEffectType.LongArms, "Long arms" },
        { RogueLikeEffectType.HighVelocity, "High velocity" },
        { RogueLikeEffectType.ThriftyCaster, "Thrifty caster" },
        { RogueLikeEffectType.LongWhip, "Long whip" },
        { RogueLikeEffectType.KeenEye, "Keen eye" },
        { RogueLikeEffectType.TurtleShell, "Turtle shell" },
        { RogueLikeEffectType.SharpEdges, "Sharp edges" },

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
        { RogueLikeEffectType.Frenzy, "Frenzy" },
        { RogueLikeEffectType.RapidFire, "Rapid fire" },
        { RogueLikeEffectType.QuickCast, "Quick cast" },
        { RogueLikeEffectType.FocusFire, "Focus fire" },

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
        { RogueLikeEffectType.Bloodthirst, "Bloodthirst" },
        { RogueLikeEffectType.Sharpshooter, "Sharpshooter" },
        { RogueLikeEffectType.ArcaneStockpile, "Arcane stockpile" },
        { RogueLikeEffectType.Fortify, "Fortify" },
        { RogueLikeEffectType.BrutalCrits, "Brutal crits" },

        #endregion

        #region Epic

        { RogueLikeEffectType.SlowEnemiesOnHit, "Curse of Shiva" },
        { RogueLikeEffectType.GlassPlayer, "Hero of Glass" },
        { RogueLikeEffectType.Swarm, "swarming evil" },
        { RogueLikeEffectType.DoubleJumpAndFall, "The greater fall" },
        { RogueLikeEffectType.ThreeCommons, "Blessings of the meek" },
        { RogueLikeEffectType.DoubleBars, "Pagma's successor " },
        { RogueLikeEffectType.OopsAllLegendaries, "Oops All Legendaries" },
        { RogueLikeEffectType.SharedHealth, "All for one" },
        { RogueLikeEffectType.AlwaysRegenMana, "Spell slinger" },
        { RogueLikeEffectType.ConvertDeadEnemies, "Shadow monarch" },
        { RogueLikeEffectType.FlyingMount, "Gain random flying mount" },
        { RogueLikeEffectType.Executioner, "Executioner" },
        { RogueLikeEffectType.Ricochet, "Ricochet" },
        { RogueLikeEffectType.ChainSpark, "Chain spark" },
        { RogueLikeEffectType.PackTactics, "Pack tactics" },
        { RogueLikeEffectType.EchoStrike, "Echo strike" },

        #endregion

        #region Legendary

        { RogueLikeEffectType.GodNpcs, "This is our town" },
        { RogueLikeEffectType.GravityControl, "Relativity" },
        { RogueLikeEffectType.InfiniteAmmo, "Big quiver" },
        { RogueLikeEffectType.InfinitePierce, "Armour piercing rounds" },
        { RogueLikeEffectType.RandomOfEachNonlegendary, "Lets go gambling" },
        { RogueLikeEffectType.Teleport, "Only amateurs need a rod" },
        { RogueLikeEffectType.DoubleLifeAndRegen, "Immortal" },
        { RogueLikeEffectType.BillionaireEnemies, "Eat the rich" },
        { RogueLikeEffectType.SecondLife, "Only just a dream (once a day)" },
        { RogueLikeEffectType.InfiniteConsumables, "Seems like a bug" },
        { RogueLikeEffectType.DoubleSummonCount, "Demon lord" },
        { RogueLikeEffectType.Overkill, "Overkill" },
        { RogueLikeEffectType.BossHunter, "Boss hunter" },

        #endregion

        #region Boss

        { RogueLikeEffectType.FriendlySlimes, "Usurper" },
        { RogueLikeEffectType.EyeReward, "Crazed Frenzy" },
        { RogueLikeEffectType.EaterReward, "Not Implemented Yet" }, //ghost crawlers crawl through blocks?
        { RogueLikeEffectType.BrainReward, "Mind Games" },
        { RogueLikeEffectType.BeeReward, "Angry Hive" },
        { RogueLikeEffectType.SkeletronReward, "Bone Guard" },
        { RogueLikeEffectType.DeerReward, "Shadow Hands" },
        { RogueLikeEffectType.WOFReward, "Not Implemented Yet" },
        { RogueLikeEffectType.QueenSlimeReward, "Crystal Quake" },
        { RogueLikeEffectType.TwinsRewards, "Twinshot" },
        { RogueLikeEffectType.DestroyerReward, "Probe Swarm" },
        { RogueLikeEffectType.SkeletronPrimeReward, "Crushing Blow" },
        { RogueLikeEffectType.PlaneterraReward, "Rooted" },
        { RogueLikeEffectType.GolemReward, "Not Implemented Yet" },
        { RogueLikeEffectType.DukeFishronReward, "Storm Chaser" },
        { RogueLikeEffectType.EmpressReward, "Infinite Flight" },
        { RogueLikeEffectType.EmpressNightReward, "Prismatic Bolts" },
        { RogueLikeEffectType.LunaticReward, "Decoy" },
        { RogueLikeEffectType.SolPillarReward, "Not Implemented Yet" },
        { RogueLikeEffectType.NPillarReward, "Not Implemented Yet" },
        { RogueLikeEffectType.VPillarReward, "Not Implemented Yet" },
        { RogueLikeEffectType.StarPillarReward, "Not Implemented Yet" },
        { RogueLikeEffectType.MoonLordReward, "Not Implemented Yet" },
        { RogueLikeEffectType.GoblinArmyReward, "Master Tinkerer" },
        { RogueLikeEffectType.OldOnesArmyReward, "Eternia's Garrison" },
        { RogueLikeEffectType.PirateReward, "Plunder" },
        { RogueLikeEffectType.PumpkinMoonReward, "Witching Hour" },
        { RogueLikeEffectType.FrostMoonReward, "Cold Snap" },
        { RogueLikeEffectType.MartianReward, "Tesla Shield" },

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
        { RogueLikeEffectType.Frail, "Frail" },
        { RogueLikeEffectType.RustyArmor, "Rusty armour" },
        { RogueLikeEffectType.HeavyBoots, "Heavy boots" },
        { RogueLikeEffectType.Blunted, "Blunted" },
        { RogueLikeEffectType.BadMedicine, "Bad medicine" },
        { RogueLikeEffectType.BadReputation, "Bad reputation" },
        { RogueLikeEffectType.CrackedGuard, "Cracked guard" },
        { RogueLikeEffectType.Jinxed, "Jinxed" },
        { RogueLikeEffectType.SharpClaws, "Sharp claws" },
        { RogueLikeEffectType.Crowded, "Crowded" },
        { RogueLikeEffectType.Hardened, "Hardened" },
        { RogueLikeEffectType.BossPride, "Boss's pride" },

        #endregion

        #region Other

        { RogueLikeEffectType.Debug, "DEBUG" },
        { RogueLikeEffectType.Size, "SIZE" },

        #endregion

    };

    public static Dictionary<RogueLikeEffectType, Func<int, string>> EffectText = new Dictionary<RogueLikeEffectType, Func<int, string>>() {

        #region Common

        { RogueLikeEffectType.BonusFlatHealth, stacks => $"Adds {Total(CAConfigData.FlatHealthAmount, stacks)} max HP" },
        { RogueLikeEffectType.BonusFlatMana, stacks => $"Adds {Total(CAConfigData.FlatManaAmount, stacks)} max mana" },
        { RogueLikeEffectType.ExtraLuck, stacks => $"Increase luck by {Total(CAConfigData.ExtraLuckAmount, stacks)}" },
        { RogueLikeEffectType.CheaperShops, stacks => $"Decrease shop prices by {Percent(CAConfigData.CheaperShopsDisplay, stacks)}" },
        { RogueLikeEffectType.HealthRegen, stacks => $"Heal for {FormatStacks(GetHealPerSecond(stacks), GetHealPerSecond(1), stacks, "")} health per second at your current max health" },
        { RogueLikeEffectType.ManaRegen, stacks => $"Increases mana regen by {Total(CAConfigData.ManaRegenDisplay, stacks)} " },
        { RogueLikeEffectType.DamageBoostMelee, stacks => $"Increase melee damage by {Percent(CAConfigData.DamageBoostMelee * 100, stacks)}" },
        { RogueLikeEffectType.DamageBoostRanged, stacks => $"Increase ranged damage by {Percent(CAConfigData.DamageBoostRanged * 100, stacks)}" },
        { RogueLikeEffectType.DamageBoostMagic, stacks => $"Increase magic damage by {Percent(CAConfigData.DamageBoostMagic * 100, stacks)}" },
        { RogueLikeEffectType.DamageBoostSummon, stacks => $"Increase summon damage by {Percent(CAConfigData.DamageBoostSummon * 100, stacks)}" },
        { RogueLikeEffectType.Knockback, stacks => $"Increase knockback by {Percent(CAConfigData.KnockbackDisplay, stacks)}" },
        { RogueLikeEffectType.FasterMining, stacks => $"Allows you to mine {Percent(CAConfigData.MineSpeedDisplay, stacks)} faster" },
        { RogueLikeEffectType.FasterPlacing, stacks => $"Allows you to place blocks {Percent(CAConfigData.PlaceSpeedDisplay, stacks)} faster" },
        //interaction range?
        { RogueLikeEffectType.FishingPower, stacks => $"Adds {Total(CAConfigData.FishingPowerDisplay, stacks)} fishing power" },
        { RogueLikeEffectType.MoreLures, stacks => stacks == 1 ? "Provides an extra lure when fishing" : $"Provides {stacks} extra lures when fishing" },
        { RogueLikeEffectType.LongArms, stacks => $"Your melee weapons are {Percent(CAConfigData.LongArmsDisplay, stacks)} bigger" },
        { RogueLikeEffectType.HighVelocity, stacks => $"Your ranged projectiles fly {Percent(CAConfigData.HighVelocityDisplay, stacks)} faster" },
        { RogueLikeEffectType.ThriftyCaster, stacks => $"Your spells cost {Shrinking(CAConfigData.ThriftyCasterDisplay, stacks)} less mana" },
        { RogueLikeEffectType.LongWhip, stacks => $"Your whips reach {Percent(CAConfigData.LongWhipDisplay, stacks)} further" },
        { RogueLikeEffectType.KeenEye, stacks => $"Increase crit chance by {Percent(CAConfigData.KeenEyeAmount, stacks)}" },
        { RogueLikeEffectType.TurtleShell, stacks => $"Gain {Total(CAConfigData.TurtleShellAmount, stacks)} defense" },
        { RogueLikeEffectType.SharpEdges, stacks => $"Your attacks ignore {Total(CAConfigData.SharpEdgesAmount, stacks)} defense" },

        #endregion

        #region Uncommon

        { RogueLikeEffectType.FlammableMobs, stacks => $"Attacks set mobs on fire for {Total(CAConfigData.IfritDpsDisplay, stacks)} hp/s of damage for {CAConfigData.IfritDurationDisplay} seconds" },
        { RogueLikeEffectType.BonusPercentHealth, stacks => $"Gain {Percent(CAConfigData.PercentHealthDisplay, stacks)} more health" },
        { RogueLikeEffectType.ExtraSummonSlot, stacks => stacks == 1 ? "Provides an additional summon slot" : $"Provides {stacks} additional summon slots" },
        { RogueLikeEffectType.GuaranteeEpic, stacks => stacks == 1 ? "Your next talent options are all epic" : $"Your next {stacks} talent choices are all epic" },
        { RogueLikeEffectType.FasterSummons, stacks => $"Your summons move and fire {Percent(CAConfigData.FasterSummonDisplay, stacks)} faster" },
        { RogueLikeEffectType.RandomPermBuff, stacks => stacks == 1 ? "Gain a random potion buff permanently" : $"Gain {stacks} random potion buffs permanently" },
        { RogueLikeEffectType.Endurance, stacks => $"Take {Shrinking(CAConfigData.EnduranceDisplay, stacks)} less damage" },
        { RogueLikeEffectType.Movespeed, stacks => $"Gain {Percent(CAConfigData.MovespeedDisplay, stacks)} movespeed" },
        { RogueLikeEffectType.RicherEnemies, stacks => $"Enemies drop {Percent(CAConfigData.ExtraCoinPercentDisplay, stacks)} more coins" },
        { RogueLikeEffectType.LongerBuffs, stacks => $"Buffs last {Percent(CAConfigData.BuffDurationDisplay, stacks)} longer" },
        { RogueLikeEffectType.Frenzy, stacks => $"Attack {Percent(CAConfigData.FrenzyDisplay, stacks)} faster with melee weapons" },
        { RogueLikeEffectType.RapidFire, stacks => $"Attack {Percent(CAConfigData.RapidFireDisplay, stacks)} faster with ranged weapons" },
        { RogueLikeEffectType.QuickCast, stacks => $"Attack {Percent(CAConfigData.QuickCastDisplay, stacks)} faster with magic weapons" },
        { RogueLikeEffectType.FocusFire, stacks => $"Your summons deal {Total(CAConfigData.FocusFireAmount, stacks)} more damage to enemies hit by your whips" },

        #endregion

        #region Rare

        { RogueLikeEffectType.InstaKill, stacks => $"{Chance(CAConfigData.InstaKillDisplay, stacks)} chance to instakill a non boss" },
        { RogueLikeEffectType.ExtraRerolls, stacks => $"Gain {Total(CAConfigData.ExtraRerollDisplay, stacks)} rerolls per new boss killed" },
        { RogueLikeEffectType.GainMoney, _ => $"Gain between {CAConfigData.FlatMoneyMinDisplay} and {CAConfigData.FlatMoneyMaxDisplay}" },
        { RogueLikeEffectType.ExtraCraft, stacks => $"{Chance(CAConfigData.ExtraCraftDisplay, stacks)} chance to get an extra item when crafting" },
        { RogueLikeEffectType.FreeLightPet, _ => "Gives you a permanent free pet that generates a lot of light" },
        { RogueLikeEffectType.TurretPet, _ => $"Gives you a flying drone that shoots enemies for {CAConfigData.DroneDamage} damage" },
        { RogueLikeEffectType.HealAbility, _ => $"Active ability that heals you and nearby allies for {CAConfigData.HealAbilityDisplay}hp (cd {CAConfigData.HealAbilityCdDisplay} seconds)" },
        { RogueLikeEffectType.DamageBoostAll, stacks => $"Gives a {Percent(CAConfigData.AllDamageBoostDisplay, stacks)} damage boost to all damage" },
        { RogueLikeEffectType.ExtraChoice, _ => "Gain an extra choice for future rewards" },
        { RogueLikeEffectType.GroundMount, _ => "Gain a random ground mount, toggled with its own key" },
        { RogueLikeEffectType.Bloodthirst, stacks => $"Heal for {Percent(CAConfigData.BloodthirstDisplay, stacks)} of your melee damage, up to {CAConfigData.BloodthirstMaxHealAmount} health per second" },
        { RogueLikeEffectType.Sharpshooter, stacks => $"Deal {Percent(CAConfigData.SharpshooterDisplay, stacks)} more ranged damage to enemies more than {CAConfigData.SharpshooterRangeAmount} tiles away" },
        { RogueLikeEffectType.ArcaneStockpile, stacks => $"Gain {Percent(CAConfigData.ArcaneStockpileDisplay, stacks)} magic damage for every {CAConfigData.ArcaneStockpileManaAmount} max mana" },
        { RogueLikeEffectType.Fortify, stacks => stacks == 1 ? "Provides an additional sentry slot" : $"Provides {stacks} additional sentry slots" },
        { RogueLikeEffectType.BrutalCrits, stacks => $"Your crits deal {Percent(CAConfigData.BrutalCritsDisplay, stacks)} more damage" },

        #endregion

        #region Epic

        { RogueLikeEffectType.SlowEnemiesOnHit, _ => $"Attacks slow enemies by {CAConfigData.ShivaSlowDisplay}% for {CAConfigData.ShivaDurationDisplay} seconds" },
        { RogueLikeEffectType.GlassPlayer, _ => $"Increases all damage by {CAConfigData.GlassPlayerDamageDisplay}% but reduces max health by {CAConfigData.GlassPlayerMaxHealthDisplay}%" },
        { RogueLikeEffectType.Swarm, _ => $"When one enemy would spawn {CAConfigData.SwarmSpawnDisplay} extra will spawn, but enemies have {CAConfigData.SwarmHealthDisplay}% less health" },
        { RogueLikeEffectType.DoubleJumpAndFall, _ => $"Double your amount of jumps but increase fall damage by {CAConfigData.FallDamageDisplay}%" },
        { RogueLikeEffectType.ThreeCommons, _ => $"Gain {3} random common talents" },
        { RogueLikeEffectType.DoubleBars, _ => "Smelting ore gives double the bars" },
        { RogueLikeEffectType.OopsAllLegendaries, stacks => stacks == 1 ? "Your next talent options are all legendary" : $"Your next {stacks} talent choices are all legendary" },
        { RogueLikeEffectType.SharedHealth, _ => "Combine all players health, but everyone takes damage together" },
        { RogueLikeEffectType.AlwaysRegenMana, _ => $"Your mana regenerates without delay, at {CAConfigData.CastingManaRegenDisplay}% speed while casting" },
        { RogueLikeEffectType.ConvertDeadEnemies, _ => $"Enemies you kill have a {CAConfigData.ShadeChanceDisplay}% chance to come back as shades that fight for you for {CAConfigData.ShadeDuration} seconds, scaling with summon damage" },
        { RogueLikeEffectType.FlyingMount, _ => "Gain a random flying mount, toggled with its own key" },
        { RogueLikeEffectType.Executioner, stacks => $"Deal {Percent(CAConfigData.ExecutionerDisplay, stacks)} more melee damage to enemies below {CAConfigData.ExecutionerHealthDisplay}% health" },
        { RogueLikeEffectType.Ricochet, stacks => $"Your ranged projectiles bounce to {(stacks == 1 ? "another enemy" : $"{stacks} other enemies")} within {CAConfigData.RicochetRangeAmount} tiles" },
        { RogueLikeEffectType.ChainSpark, stacks => $"Your magic hits arc to {(stacks == 1 ? "another enemy" : $"{stacks} other enemies")} within {CAConfigData.ChainSparkRangeAmount} tiles for {CAConfigData.ChainSparkDisplay}% of their damage" },
        { RogueLikeEffectType.PackTactics, stacks => $"Gain {Percent(CAConfigData.PackTacticsDisplay, stacks)} summon damage for every minion slot in use" },
        { RogueLikeEffectType.EchoStrike, stacks => $"Your hits have a {Percent(CAConfigData.EchoStrikeDisplay, stacks)} chance to land twice" },

        #endregion

        #region Legendary

        { RogueLikeEffectType.GodNpcs, _ => "Town npcs are immune to damage and have greatly increased attack speed and health" },
        { RogueLikeEffectType.GravityControl, _ => "Gain the ability to toggle the direction of gravity" },
        { RogueLikeEffectType.InfiniteAmmo, _ => "Gives all projectiles infinite ammo" },
        { RogueLikeEffectType.InfinitePierce, _ => "Gives all projectiles infinite pierce" },
        { RogueLikeEffectType.RandomOfEachNonlegendary, _ => $"Gain {2} Commons, {2} uncommons, {2} rares and {2} epics" },
        { RogueLikeEffectType.Teleport, _ => $"Teleport to your mouse locations on a hotkey (cd {CAConfigData.TeleportCdDisplay} seconds)" },
        { RogueLikeEffectType.DoubleLifeAndRegen, _ => "Doubles max life and life regen" },
        { RogueLikeEffectType.BillionaireEnemies, _ => $"Enemies always drop at least {CAConfigData.BillionareMinDropDisplay} to {CAConfigData.BillionareMaxDropDisplay} copper worth of coins" },
        { RogueLikeEffectType.SecondLife, _ => "Once per in game day heal to full if you were to die" },
        { RogueLikeEffectType.InfiniteConsumables, _ => "Consumables are no longer consumed" },
        { RogueLikeEffectType.DoubleSummonCount, _ => "Gain double pet summons" },
        { RogueLikeEffectType.Overkill, stacks => $"{Percent(CAConfigData.OverkillDisplay, stacks)} of the excess damage of a kill hits the nearest enemy within {CAConfigData.OverkillRangeAmount} tiles" },
        { RogueLikeEffectType.BossHunter, stacks => $"Deal {Percent(CAConfigData.BossHunterDisplay, stacks)} more damage to bosses" },

        #endregion

        #region Boss

        { RogueLikeEffectType.FriendlySlimes, _ => "Slimes are now your friends" },
        { RogueLikeEffectType.EyeReward, _ => $"Below half health you deal {CAConfigData.CrazedFrenzyBoostDisplay}% more damage and gain {CAConfigData.CrazedFrenzyBoostDisplay}% movespeed" },
        { RogueLikeEffectType.EaterReward, _ => "No effect text yet" },
        { RogueLikeEffectType.BrainReward, _ => $"{CAConfigData.MindGamesChanceDisplay}% chance to dodge a hit and confuse nearby enemies for {CAConfigData.MindGamesConfuse} seconds" },
        { RogueLikeEffectType.BeeReward, _ => $"Getting hit releases {CAConfigData.AngryHiveBees} homing bees" },
        { RogueLikeEffectType.SkeletronReward, _ => $"Two bone hands circle you and hit enemies for {CAConfigData.BoneGuardDamage} damage" },
        { RogueLikeEffectType.DeerReward, _ => $"Your hits have a {CAConfigData.ShadowHandsChanceDisplay}% chance to summon shadow hands that hurt a non boss enemy and hold it in place for {CAConfigData.ShadowHandsDuration} seconds" },
        { RogueLikeEffectType.WOFReward, _ => "No effect text yet" },

        { RogueLikeEffectType.QueenSlimeReward, _ => $"Landing after falling {CAConfigData.CrystalQuakeMinFall} tiles sends out a rainbow wave for {CAConfigData.CrystalQuakeDamage} damage" },
        { RogueLikeEffectType.TwinsRewards, _ => $"{CAConfigData.TwinshotChanceDisplay}% chance to fire a second projectile" },
        { RogueLikeEffectType.DestroyerReward, _ => $"A probe fires lasers at enemies, up to {CAConfigData.ProbeSwarmMaxProbes} join you the lower your health is" },
        { RogueLikeEffectType.SkeletronPrimeReward, _ => $"Every {CAConfigData.CrushingBlowCd} seconds your next hit deals {CAConfigData.CrushingBlowMultiplier}x damage" },
        { RogueLikeEffectType.PlaneterraReward, _ => $"While hanging from a grappling hook you deal {CAConfigData.RootedDamageBoostDisplay}% more damage and regenerate {CAConfigData.RootedRegen} health per second" },
        { RogueLikeEffectType.GolemReward, _ => "No effect text yet" },
        { RogueLikeEffectType.DukeFishronReward, _ => $"You are always wet, and move and attack {CAConfigData.StormChaserBoostDisplay}% faster in water or rain" },
        { RogueLikeEffectType.EmpressReward, _ => "Your wings and rocket boots never run out" },
        { RogueLikeEffectType.EmpressNightReward, _ => $"Your hits have a {CAConfigData.PrismaticBoltsChanceDisplay}% chance to release a homing rainbow bolt for {CAConfigData.PrismaticBoltsDamageDisplay}% of their damage" },
        { RogueLikeEffectType.LunaticReward, _ => $"Getting hit leaves a decoy that non boss enemies chase, it explodes after {CAConfigData.DecoyFuse} seconds for {CAConfigData.DecoyDamage} damage (cd {CAConfigData.DecoyCd} seconds)" },
        { RogueLikeEffectType.SolPillarReward, _ => "No effect text yet" },
        { RogueLikeEffectType.NPillarReward, _ => "No effect text yet" },
        { RogueLikeEffectType.VPillarReward, _ => "No effect text yet" },
        { RogueLikeEffectType.StarPillarReward, _ => "No effect text yet" },
        { RogueLikeEffectType.MoonLordReward, _ => "No effect text yet" },

        { RogueLikeEffectType.GoblinArmyReward, _ => $"Reforging costs {CAConfigData.ReforgeDiscountDisplay}% less" },
        { RogueLikeEffectType.OldOnesArmyReward, _ => $"Gain {CAConfigData.ExtraSentrySlots} sentry slots and your sentries deal {CAConfigData.SentryDamageBoostDisplay}% more damage" },
        { RogueLikeEffectType.PirateReward, _ => $"Enemies drop {CAConfigData.PlunderCoinIncreaseDisplay}% more coins" },
        { RogueLikeEffectType.PumpkinMoonReward, _ => $"At night you deal {CAConfigData.WitchingHourDamageBoostDisplay}% more damage and gain {CAConfigData.WitchingHourMovespeedDisplay}% movespeed" },
        { RogueLikeEffectType.FrostMoonReward, _ => $"Getting hit freezes nearby non boss enemies for {CAConfigData.ColdSnapDuration} seconds (cd {CAConfigData.ColdSnapCd} seconds)" },
        { RogueLikeEffectType.MartianReward, _ => $"Every {CAConfigData.TeslaShieldCd} seconds gain a shield that blocks a hit and shocks nearby enemies for {CAConfigData.TeslaShieldDamage} damage" },

        #endregion

        #region Curse

        { RogueLikeEffectType.InfiniteEnemyPierce, _ => "You have insulted Artemis, she now grants enemy projectiles infinite pierce, even through blocks" },
        { RogueLikeEffectType.AdditionalManaCostPercent, stacks => $"Your mana costs are increased by {Percent(CAConfigData.ExtraManaCostDisplay, stacks)}" },
        { RogueLikeEffectType.HurtFriendlies, _ => "Lose all empathy, your attacks now hit friendly npcs" },
        { RogueLikeEffectType.IncreaseEnemyHp, stacks => $"Enemies gain {Percent(CAConfigData.BulkUpHpDisplay, stacks)} more hp ({CAConfigData.BulkUpHpDisplay * stacks / 2:0.##}% for bosses)" },
        { RogueLikeEffectType.FlammablePlayer, _ => $"Enemies have learned the ways of the underworlds, their attack will set you on fire for {CAConfigData.BurningRageDPSDisplay} hp/s for {CAConfigData.BurningRageDurationDisplay} seconds" },
        { RogueLikeEffectType.FasterInfection, _ => $"Infection spreads {CAConfigData.FasterInfectionDisplay}% faster in hardmode" },
        { RogueLikeEffectType.HardmodeEnemies, _ => $"On death enemies have a {CAConfigData.HardmodeEnemyDisplay}% to spawn a random non event hardmode energy" },
        { RogueLikeEffectType.OneHpBoss, _ => $"Set your current hp to {1} when you a boss spawns" },
        { RogueLikeEffectType.EliteEnemies, stacks => $"Elite enemies have a {Math.Min(CAConfigData.EliteEnemyBaseDisplay + CAConfigData.EliteEnemiesStackDisplay * (stacks - 1), 100f):0.##}% (+{CAConfigData.EliteEnemiesStackDisplay}% per stack) chance of spawning, having {100}% more health and contact damage" },
        { RogueLikeEffectType.RespawnBoss, _ => "Bosses will go back to full HP the first time they are killed" },
        { RogueLikeEffectType.Misfire, stacks => $"{Math.Min(CAConfigData.MisfireBaseDisplay + CAConfigData.MisfirePerStackDisplay * stacks, 100f):0.##}% chance (+{CAConfigData.MisfirePerStackDisplay}% per stack) for your attack to deal {1} damage" },
        { RogueLikeEffectType.GravFlip, stacks => $"Gravity has a {Chance(CAConfigData.GravFlipDisplay, stacks)} chance to flip for {CAConfigData.GravFlipDurationDisplay} seconds when taking damage" },
        { RogueLikeEffectType.DebuffOnHit, stacks => $"{Chance(CAConfigData.OnHitDebuffDisplay, stacks)} chance to gain a random debuff upon being hit for {CAConfigData.OnHitDebuffDurationDisplay} seconds" },
        { RogueLikeEffectType.ScreenFade, _ => $"Your screen will fade to black for {CAConfigData.ScreenFadeDisplay} (cd {CAConfigData.ScreenFadeCDDisplay} seconds) when below 1/2 hp" },
        { RogueLikeEffectType.LoseMoneyOnHit, stacks => $"{Chance(CAConfigData.LoseMoneyChanceDisplay, stacks)} chance to drop 10% of your gold on hit" },
        { RogueLikeEffectType.StopMinimapDiscovery, _ => "The mini map will no longer reveal new areas until the next new boss is killed" },
        { RogueLikeEffectType.Frail, stacks => $"You have {Shrinking(CAConfigData.FrailDisplay, stacks)} less max health" },
        { RogueLikeEffectType.RustyArmor, stacks => $"You have {Total(CAConfigData.RustyArmorAmount, stacks)} less defense" },
        { RogueLikeEffectType.HeavyBoots, stacks => $"You move {Shrinking(CAConfigData.HeavyBootsDisplay, stacks)} slower" },
        { RogueLikeEffectType.Blunted, stacks => $"You deal {Shrinking(CAConfigData.BluntedDisplay, stacks)} less damage" },
        { RogueLikeEffectType.BadMedicine, stacks => $"Your healing potion cooldown is {Total(CAConfigData.BadMedicineAmount, stacks)} seconds longer" },
        { RogueLikeEffectType.BadReputation, stacks => $"Shops charge you {Percent(CAConfigData.BadReputationDisplay, stacks)} more" },
        { RogueLikeEffectType.CrackedGuard, stacks => $"You are invincible for {Shrinking(CAConfigData.CrackedGuardDisplay, stacks)} less time after a hit" },
        { RogueLikeEffectType.Jinxed, stacks => $"Decrease luck by {Total(CAConfigData.JinxedAmount, stacks)}" },
        { RogueLikeEffectType.SharpClaws, stacks => $"Enemies deal {Percent(CAConfigData.SharpClawsDisplay, stacks)} more damage" },
        { RogueLikeEffectType.Crowded, stacks => $"Enemies spawn {Percent(CAConfigData.CrowdedDisplay, stacks)} more often" },
        { RogueLikeEffectType.Hardened, stacks => $"Enemies gain {Total(CAConfigData.HardenedAmount, stacks)} defense" },
        { RogueLikeEffectType.BossPride, stacks => $"Bosses take {Shrinking(CAConfigData.BossPrideDisplay, stacks)} less damage" },

        #endregion


        #region Other

        { RogueLikeEffectType.Debug, _ => "There isn't 5 valid powers, shouldn't happen" },
        { RogueLikeEffectType.Size, _ => "Big no no if you see this" },

        #endregion

    };

    public static IEnumerable<T> SortByRarity<T>(IEnumerable<T> items, Func<T, EffectDefinition> getEffect)
    {
        return items.OrderBy(item => getEffect(item).Rarity).ThenBy(item => EffectNames[getEffect(item).EffectType]);
    }

    public static string GetEffectText(RogueLikeEffectType type, int stacks = 1)
    {
        return EffectText.TryGetValue(type, out Func<int, string> getText) ? getText(stacks) : "Text body not found";
    }

    // Vanilla scales natural regen by max health, and 2 regen is 1 health per second
    static float GetHealPerSecond(int stacks)
    {
        Player player = Main.LocalPlayer;
        float regen = CAConfigData.HealthRegenAmount * stacks * (player.statLifeMax2 / 400f * 0.85f + 0.15f);
        return MathF.Round(player.HasEffect(RogueLikeEffectType.DoubleLifeAndRegen) ? regen * 2f : regen) / 2f;
    }

    static string Total(float perStack, int stacks) => FormatStacks(perStack * stacks, perStack, stacks, "");

    static string Percent(float perStack, int stacks) => FormatStacks(perStack * stacks, perStack, stacks, "%");

    static string Chance(float perStack, int stacks) => FormatStacks(Math.Min(perStack * stacks, 100f), perStack, stacks, "%");

    static string Shrinking(float perStack, int stacks) => FormatStacks(100f - 100f * MathF.Pow(1f - perStack / 100f, stacks), perStack, stacks, "%");

    static string FormatStacks(float total, float perStack, int stacks, string unit)
    {
        return $"{total:0.##}{unit}" + (stacks > 1 ? $" ({perStack:0.##}{unit} per stack)" : "");
    }

    static EffectLibrary()
    {
        PositiveEffects = AllEffects.Values.Where(e => e.RewardType == RewardType.Talent).ToList();
        NegativeEffects = AllEffects.Values.Where(e => e.RewardType == RewardType.Curse).ToList();
    }


    // Rolls every card separately. May return fewer than count if there aren't enough effects left.
    // offered can't be rolled again, avoided is only rolled when there is nothing else (the cards that were just rerolled)
    public static List<EffectDefinition> RollOffer(RewardType rewardType, EffectRarity minRarity, int count, Func<EffectDefinition, bool> isAvailable,
        UnifiedRandom rand, IEnumerable<RogueLikeEffectType> offered = null, IEnumerable<RogueLikeEffectType> avoided = null, bool canUpgrade = true)
    {
        HashSet<RogueLikeEffectType> taken = new(offered ?? Enumerable.Empty<RogueLikeEffectType>());
        HashSet<RogueLikeEffectType> avoid = new(avoided ?? Enumerable.Empty<RogueLikeEffectType>());
        List<EffectDefinition> pool = GetPool(rewardType).Where(isAvailable).ToList();
        List<EffectDefinition> offer = new();
        for (int i = 0; i < count; i++)
        {
            List<EffectDefinition> available = pool.Where(e => !taken.Contains(e.EffectType)).ToList();
            EffectDefinition card = rewardType == RewardType.Talent
                ? RollTalent(available, avoid, canUpgrade ? GetRandomRarity(rand, minRarity) : minRarity, rand)
                : PickRandom(available, avoid, rand);
            if (card == null)
            {
                break;
            }
            taken.Add(card.EffectType);
            offer.Add(card);
        }
        return offer;
    }

    public static EffectDefinition GetRandomTalent(EffectRarity rarity, Func<EffectDefinition, bool> isAvailable, UnifiedRandom rand)
    {
        List<EffectDefinition> talents = GetPool(RewardType.Talent).Where(e => e.Rarity == rarity && isAvailable(e)).ToList();
        return talents.Count == 0 ? null : talents[rand.Next(talents.Count)];
    }

    static IEnumerable<EffectDefinition> GetPool(RewardType rewardType)
    {
        return rewardType switch {
            RewardType.Talent => PositiveEffects.Where(e => e.Rarity <= EffectRarity.Legendary),
            RewardType.Curse => NegativeEffects,
            _ => throw new ArgumentOutOfRangeException(nameof(rewardType))
        };
    }

    // Falls back to lower rarities when a rarity has run out, and only then to higher ones
    static EffectDefinition RollTalent(List<EffectDefinition> available, HashSet<RogueLikeEffectType> avoid, EffectRarity rarity, UnifiedRandom rand)
    {
        for (int r = (int)rarity; r >= (int)EffectRarity.Common; r--)
        {
            EffectDefinition card = PickRandom(available.Where(e => e.Rarity == (EffectRarity)r).ToList(), avoid, rand);
            if (card != null)
            {
                return card;
            }
        }
        return PickRandom(available, avoid, rand);
    }

    static EffectDefinition PickRandom(List<EffectDefinition> candidates, HashSet<RogueLikeEffectType> avoid, UnifiedRandom rand)
    {
        List<EffectDefinition> preferred = candidates.Where(e => !avoid.Contains(e.EffectType)).ToList();
        if (preferred.Count > 0)
        {
            candidates = preferred;
        }
        return candidates.Count == 0 ? null : candidates[rand.Next(candidates.Count)];
    }

    static EffectRarity GetRandomRarity(UnifiedRandom rand, EffectRarity startRarity)
    {
        EffectRarity currentRarity = startRarity;
        while (currentRarity < EffectRarity.Legendary && rand.Next(100) < UpgradeChances[(int)currentRarity])
        {
            currentRarity++;
        }
        return currentRarity;
    }
}
