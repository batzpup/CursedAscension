using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
namespace CursedAscension;

public static class CAConfigData
{
    public static int StartingRerolls;
    public static int StartingBans;
    public static int HardmodeBans;
    public static int CursesPerBoss;
    public static int CardsPerOffer;
    public static int ObjectivesPerBoss;
    public static float ObjectiveAmountPerPlayer;
    public static bool BossChallenges;
    public static bool CatchUpRewards;
    public static bool WorldCurseTurns;
    public static int ChallengeTimeLimit;
    public static int ChallengeMaxHits;

    //Common
    public static int FlatHealthAmount;
    public static int FlatManaAmount;
    public static int FlatHealthDisplay;
    public static float ExtraLuckAmount;
    public static float ExtraLuckDisplay;
    public static float CheaperShopsAmount;
    public static float CheaperShopsDisplay;
    public static float HealthRegenAmount;
    public static int ManaRegenAmount;
    public static float ManaRegenDisplay;
    public static float KnockbackAmount;
    public static float KnockbackDisplay;
    public static float MineSpeed;
    public static float MineSpeedDisplay;
    public static float PlaceSpeedAmount;
    public static float PlaceSpeedDisplay;
    public static int FishingPowerAmount;
    public static int FishingPowerDisplay;

//Uncommon
    public static int IfritDps;
    public static int IfritDpsDisplay;
    public static int IfritDuration;
    public static int IfritDurationDisplay;
    public static float PercentHealthAmount;
    public static float PercentHealthDisplay;
    public static float FasterSummonAmount;
    public static float FasterSummonDisplay;
    public static float EnduranceAmount;
    public static float EnduranceDisplay;
    public static float MovespeedAmount;
    public static float MovespeedDisplay;
    public static float ExtraCoinPercentAmount;
    public static float ExtraCoinPercentDisplay;
    public static float ExtraBuffDurationAmount;
    public static float BuffDurationDisplay;

//Rare
    public static float InstaKillChance;
    public static float InstaKillDisplay;
    public static int ExtraRerollAmount;
    public static float ExtraRerollDisplay;
    public static int FlatMoneyMin;
    public static string FlatMoneyMinDisplay;
    public static int FlatMoneyMax;
    public static string FlatMoneyMaxDisplay;
    public static int DroneDamage;
    public static float DroneShotsPerSecond;
    public static float ExtraCraftChance;
    public static float ExtraCraftDisplay;
    public static int HealAbilityAmount;
    public static int HealAbilityDisplay;
    public static int HealAbilityRange;
    public static int HealAbilityCd;
    public static int HealAbilityCdDisplay;
    public static float AllDamageBoostAmount;
    public static float AllDamageBoostDisplay;

//Epic
    public static float ShivaSlowMultiplier;
    public static float ShivaSlowDisplay;
    public static int ShivaDuration;
    public static int ShivaDurationDisplay;
    public static float GlassPlayerDamageBoost;
    public static float GlassPlayerDamageDisplay;
    public static float GlassPlayerMaxHealthReductionPer;
    public static float GlassPlayerMaxHealthDisplay;
    public static float FallDamageIncrease;
    public static float FallDamageDisplay;
    public static float CastingManaRegenAmount;
    public static float CastingManaRegenDisplay;
    public static float ShadeChance;
    public static float ShadeChanceDisplay;
    public static int ShadeDuration;
    public static int MaxShades;
    public static int SwarmSpawnCount;
    public static int SwarmSpawnDisplay;
    public static float SwarmHealthReduction;
    public static float SwarmHealthDisplay;

//Legendary
    public static float GodNpcDamageIncrease;
    public static float GodNpcDamageDisplay;
    public static float GodNpcASIncrease;
    public static float GodNpcASDisplay;
    public static int TeleportCd;
    public static int TeleportCdDisplay;
    public static int BillionareMinDropAmount;
    public static int BillionareMinDropDisplay;
    public static int BillionareMaxDropAmount;
    public static int BillionareMaxDropDisplay;

//Bosses
    public static float CrazedFrenzyBoost;
    public static float CrazedFrenzyBoostDisplay;
    public static float MindGamesChance;
    public static float MindGamesChanceDisplay;
    public static int MindGamesConfuse;
    public static int MindGamesRange;
    public static int AngryHiveBees;
    public static int AngryHiveDamage;
    public static int BoneGuardDamage;
    public static float ShadowHandsChance;
    public static float ShadowHandsChanceDisplay;
    public static int ShadowHandsDuration;
    public static int ShadowHandsDamage;
    public static int CrystalQuakeMinFall;
    public static int CrystalQuakeRange;
    public static int CrystalQuakeDamage;
    public static float TwinshotChance;
    public static float TwinshotChanceDisplay;
    public static int ProbeSwarmMaxProbes;
    public static int ProbeSwarmDamage;
    public static float ProbeSwarmShotsPerSecond;
    public static int CrushingBlowCd;
    public static int CrushingBlowMultiplier;
    public static float RootedDamageBoost;
    public static float RootedDamageBoostDisplay;
    public static int RootedRegen;
    public static float StormChaserBoost;
    public static float StormChaserBoostDisplay;
    public static float PrismaticBoltsChance;
    public static float PrismaticBoltsChanceDisplay;
    public static float PrismaticBoltsDamage;
    public static float PrismaticBoltsDamageDisplay;
    public static int DecoyCd;
    public static int DecoyFuse;
    public static int DecoyRange;
    public static int DecoyDamage;

//Events
    public static float ReforgeDiscount;
    public static float ReforgeDiscountDisplay;
    public static int ExtraSentrySlots;
    public static float SentryDamageBoost;
    public static float SentryDamageBoostDisplay;
    public static float PlunderCoinIncrease;
    public static float PlunderCoinIncreaseDisplay;
    public static float WitchingHourDamageBoost;
    public static float WitchingHourDamageBoostDisplay;
    public static float WitchingHourMovespeed;
    public static float WitchingHourMovespeedDisplay;
    public static int ColdSnapDuration;
    public static int ColdSnapCd;
    public static int ColdSnapRange;
    public static int TeslaShieldCd;
    public static int TeslaShieldDamage;
    public static int TeslaShieldRange;

//Curse
    public static float LongArmsAmount;
    public static float LongArmsDisplay;
    public static float HighVelocityAmount;
    public static float HighVelocityDisplay;
    public static float ThriftyCasterAmount;
    public static float ThriftyCasterDisplay;
    public static float LongWhipAmount;
    public static float LongWhipDisplay;
    public static int KeenEyeAmount;
    public static int TurtleShellAmount;
    public static int SharpEdgesAmount;
    public static float FrenzyAmount;
    public static float FrenzyDisplay;
    public static float RapidFireAmount;
    public static float RapidFireDisplay;
    public static float QuickCastAmount;
    public static float QuickCastDisplay;
    public static int FocusFireAmount;
    public static float BloodthirstAmount;
    public static float BloodthirstDisplay;
    public static int BloodthirstMaxHealAmount;
    public static float SharpshooterAmount;
    public static float SharpshooterDisplay;
    public static int SharpshooterRangeAmount;
    public static float ArcaneStockpileAmount;
    public static float ArcaneStockpileDisplay;
    public static int ArcaneStockpileManaAmount;
    public static float BrutalCritsAmount;
    public static float BrutalCritsDisplay;
    public static float ExecutionerAmount;
    public static float ExecutionerDisplay;
    public static float ExecutionerHealthAmount;
    public static float ExecutionerHealthDisplay;
    public static int RicochetRangeAmount;
    public static float ChainSparkAmount;
    public static float ChainSparkDisplay;
    public static int ChainSparkRangeAmount;
    public static float PackTacticsAmount;
    public static float PackTacticsDisplay;
    public static float EchoStrikeAmount;
    public static float EchoStrikeDisplay;
    public static float OverkillAmount;
    public static float OverkillDisplay;
    public static int OverkillRangeAmount;
    public static float BossHunterAmount;
    public static float BossHunterDisplay;
    public static float FrailAmount;
    public static float FrailDisplay;
    public static int RustyArmorAmount;
    public static float HeavyBootsAmount;
    public static float HeavyBootsDisplay;
    public static float BluntedAmount;
    public static float BluntedDisplay;
    public static int BadMedicineAmount;
    public static float BadReputationAmount;
    public static float BadReputationDisplay;
    public static float CrackedGuardAmount;
    public static float CrackedGuardDisplay;
    public static float JinxedAmount;
    public static float SharpClawsAmount;
    public static float SharpClawsDisplay;
    public static float CrowdedAmount;
    public static float CrowdedDisplay;
    public static int HardenedAmount;
    public static float BossPrideAmount;
    public static float BossPrideDisplay;
    public static float ExtraManaCostMultiplier;
    public static float ExtraManaCostDisplay;
    public static float BulkUpHpIncrease;
    public static float BulkUpHpDisplay;
    public static int BurningRageDuration;
    public static int BurningRageDurationDisplay;
    public static int BurningRageDPS;
    public static int BurningRageDPSDisplay;
    public static float FasterInfectionRate;
    public static float FasterInfectionDisplay;
    public static float HardmodeEnemyChance;
    public static float HardmodeEnemyDisplay;
    public static float EliteEnemyBase;
    public static float EliteEnemyBaseDisplay;
    public static float EliteEnemyStack;
    public static float EliteEnemiesStackDisplay;
    public static float MisfireBaseChance;
    public static float MisfireBaseDisplay;
    public static float MisfirePerStack;
    public static float MisfirePerStackDisplay;
    public static float GravFlipChance;
    public static float GravFlipDisplay;
    public static int GravFlipDuration;
    public static int GravFlipDurationDisplay;
    public static float OnHitDebuffChance;
    public static float OnHitDebuffDisplay;
    public static int OnHitDebuffDuration;
    public static float OnHitDebuffDurationDisplay;
    public static int ScreenFadeDuration;
    public static float ScreenFadeDisplay;
    public static int ScreenFadeCD;
    public static int ScreenFadeCDDisplay;
    public static float LoseMoneyChance;
    public static float LoseMoneyChanceDisplay;


    public static void UpdateFromServerConfig(CAModConfigServer cfg)
    {
        StartingRerolls = cfg.StartingRerolls;
        StartingBans = cfg.StartingBans;
        HardmodeBans = cfg.HardmodeBans;
        CursesPerBoss = cfg.CursesPerBoss;
        CardsPerOffer = cfg.CardsPerOffer;
        ObjectivesPerBoss = cfg.ObjectivesPerBoss;
        ObjectiveAmountPerPlayer = GetFractionFromPercentage(cfg.ObjectiveAmountPerPlayer);
        BossChallenges = cfg.BossChallenges;
        CatchUpRewards = cfg.CatchUpRewards;
        WorldCurseTurns = cfg.WorldCurseTurns;
        ChallengeTimeLimit = cfg.ChallengeTimeLimitSeconds;
        ChallengeMaxHits = cfg.ChallengeMaxHits;

        //Common
        FlatManaAmount = cfg.FlatManaAmount;

        FlatHealthAmount = cfg.FlatHealthAmount;
        FlatHealthDisplay = cfg.FlatHealthAmount;

        ExtraLuckAmount = cfg.ExtraLuckAmount;
        ExtraLuckDisplay = cfg.ExtraLuckAmount;

        CheaperShopsAmount = GetFractionFromPercentage(cfg.CheaperShopsAmount);
        CheaperShopsDisplay = cfg.CheaperShopsAmount;

        HealthRegenAmount = cfg.HealthRegenAmount;

        ManaRegenAmount = cfg.ManaRegenAmount;
        ManaRegenDisplay = cfg.ManaRegenAmount;

        KnockbackAmount = GetFractionFromPercentage(cfg.KnockbackAmount);
        KnockbackDisplay = cfg.KnockbackAmount;

        MineSpeed = GetFractionFromPercentage(cfg.FasterMiningAmount);
        MineSpeedDisplay = cfg.FasterMiningAmount;

        PlaceSpeedAmount = GetFractionFromPercentage(cfg.FasterPlacementAmount);
        PlaceSpeedDisplay = cfg.FasterPlacementAmount;

        FishingPowerAmount = cfg.FishingPowerAmount;
        FishingPowerDisplay = cfg.FishingPowerAmount;

        //Uncommon
        IfritDps = cfg.IfritDps;
        IfritDpsDisplay = cfg.IfritDps;

        IfritDuration = cfg.IfritDurationSeconds;
        IfritDurationDisplay = cfg.IfritDurationSeconds;

        PercentHealthAmount = GetFractionFromPercentage(cfg.PercentHealthAmount);
        PercentHealthDisplay = cfg.PercentHealthAmount;

        FasterSummonAmount = GetFractionFromPercentage(cfg.FasterSummonAmount);
        FasterSummonDisplay = cfg.FasterSummonAmount;

        EnduranceAmount = GetFractionFromPercentage(cfg.EnduranceAmount);
        EnduranceDisplay = cfg.EnduranceAmount;

        MovespeedAmount = GetFractionFromPercentage(cfg.MovespeedAmount);
        MovespeedDisplay = cfg.MovespeedAmount;

        ExtraCoinPercentAmount = GetFractionFromPercentage(cfg.ExtraCoinPercentAmount);
        ExtraCoinPercentDisplay = cfg.ExtraCoinPercentAmount;

        ExtraBuffDurationAmount = GetFractionFromPercentage(cfg.BuffDurationAmount);
        BuffDurationDisplay = cfg.BuffDurationAmount;

        //Rare
        InstaKillChance = GetFractionFromPercentage(cfg.InstaKillChanceBase);
        InstaKillDisplay = cfg.InstaKillChanceBase;

        ExtraRerollAmount = cfg.ExtraRerollAmount;
        ExtraRerollDisplay = cfg.ExtraRerollAmount;

        FlatMoneyMin = cfg.FlatMoneyMin;
        FlatMoneyMinDisplay = GetCoinText(cfg.FlatMoneyMin);

        FlatMoneyMax = cfg.FlatMoneyMax;
        FlatMoneyMaxDisplay = GetCoinText(cfg.FlatMoneyMax);

        DroneDamage = cfg.DroneDamage;

        DroneShotsPerSecond = cfg.DroneShotsPerSecond;

        ExtraCraftChance = cfg.ExtraCraftChance;
        ExtraCraftDisplay = cfg.ExtraCraftChance;

        HealAbilityAmount = cfg.HealAbilityAmount;
        HealAbilityDisplay = cfg.HealAbilityAmount;

        HealAbilityRange = cfg.HealAbilityRange;

        HealAbilityCd = cfg.HealAbilityCdSeconds;
        HealAbilityCdDisplay = cfg.HealAbilityCdSeconds;

        AllDamageBoostAmount = GetFractionFromPercentage(cfg.AllDamageBoostAmount);
        AllDamageBoostDisplay = cfg.AllDamageBoostAmount;

        //Epic
        ShivaSlowMultiplier = GetMultiplierFromPercentage(cfg.ShivaSlowMultiplier);
        ShivaSlowDisplay = cfg.ShivaSlowMultiplier;

        ShivaDuration = cfg.ShivaDurationSeconds;
        ShivaDurationDisplay = cfg.ShivaDurationSeconds;

        CastingManaRegenAmount = GetFractionFromPercentage(cfg.CastingManaRegenAmount);
        CastingManaRegenDisplay = cfg.CastingManaRegenAmount;

        ShadeChance = GetFractionFromPercentage(cfg.ShadeChance);
        ShadeChanceDisplay = cfg.ShadeChance;

        ShadeDuration = cfg.ShadeDurationSeconds;

        MaxShades = cfg.MaxShades;

        GlassPlayerDamageBoost = GetMultiplierFromPercentage(cfg.GlassPlayerDamageBoost);
        GlassPlayerDamageDisplay = cfg.GlassPlayerDamageBoost;

        GlassPlayerMaxHealthReductionPer = GetFractionFromPercentage(cfg.GlassPlayerMaxHealthReduction);
        GlassPlayerMaxHealthDisplay = cfg.GlassPlayerMaxHealthReduction;

        FallDamageIncrease = GetMultiplierFromPercentage(cfg.FallDamageIncrease);
        FallDamageDisplay = cfg.FallDamageIncrease;

        SwarmSpawnCount = cfg.SwarmAdditionalSpawnCount;
        SwarmSpawnDisplay = cfg.SwarmAdditionalSpawnCount;

        SwarmHealthReduction = GetFractionFromPercentage(cfg.SwarmHealthReduction);
        SwarmHealthDisplay = cfg.SwarmHealthReduction;

        //Legendary
        GodNpcDamageIncrease = GetFractionFromPercentage(cfg.GodNpcDamageIncrease);
        GodNpcDamageDisplay = cfg.GodNpcDamageIncrease;

        GodNpcASIncrease = GetFractionFromPercentage(cfg.GodNpcASIncrease);
        GodNpcASDisplay = cfg.GodNpcASIncrease;

        TeleportCd = cfg.TeleportCdSeconds;
        TeleportCdDisplay = cfg.TeleportCdSeconds;

        BillionareMinDropAmount = cfg.BillionareMinDropAmount;
        BillionareMinDropDisplay = cfg.BillionareMinDropAmount;

        BillionareMaxDropAmount = cfg.BillionareMaxDropAmount;
        BillionareMaxDropDisplay = cfg.BillionareMaxDropAmount;

        //Bosses
        CrazedFrenzyBoost = GetFractionFromPercentage(cfg.CrazedFrenzyBoost);
        CrazedFrenzyBoostDisplay = cfg.CrazedFrenzyBoost;

        MindGamesChance = GetFractionFromPercentage(cfg.MindGamesChance);
        MindGamesChanceDisplay = cfg.MindGamesChance;

        MindGamesConfuse = cfg.MindGamesConfuseSeconds;

        MindGamesRange = cfg.MindGamesRange;

        AngryHiveBees = cfg.AngryHiveBees;

        AngryHiveDamage = cfg.AngryHiveDamage;

        BoneGuardDamage = cfg.BoneGuardDamage;

        ShadowHandsChance = GetFractionFromPercentage(cfg.ShadowHandsChance);
        ShadowHandsChanceDisplay = cfg.ShadowHandsChance;

        ShadowHandsDuration = cfg.ShadowHandsDurationSeconds;

        ShadowHandsDamage = cfg.ShadowHandsDamage;

        CrystalQuakeMinFall = cfg.CrystalQuakeMinFall;

        CrystalQuakeRange = cfg.CrystalQuakeRange;

        CrystalQuakeDamage = cfg.CrystalQuakeDamage;

        TwinshotChance = GetFractionFromPercentage(cfg.TwinshotChance);
        TwinshotChanceDisplay = cfg.TwinshotChance;

        ProbeSwarmMaxProbes = cfg.ProbeSwarmMaxProbes;

        ProbeSwarmDamage = cfg.ProbeSwarmDamage;

        ProbeSwarmShotsPerSecond = cfg.ProbeSwarmShotsPerSecond;

        CrushingBlowCd = cfg.CrushingBlowCdSeconds;

        CrushingBlowMultiplier = cfg.CrushingBlowMultiplier;

        RootedDamageBoost = GetFractionFromPercentage(cfg.RootedDamageBoost);
        RootedDamageBoostDisplay = cfg.RootedDamageBoost;

        RootedRegen = cfg.RootedRegen;

        StormChaserBoost = GetFractionFromPercentage(cfg.StormChaserBoost);
        StormChaserBoostDisplay = cfg.StormChaserBoost;

        PrismaticBoltsChance = GetFractionFromPercentage(cfg.PrismaticBoltsChance);
        PrismaticBoltsChanceDisplay = cfg.PrismaticBoltsChance;

        PrismaticBoltsDamage = GetFractionFromPercentage(cfg.PrismaticBoltsDamage);
        PrismaticBoltsDamageDisplay = cfg.PrismaticBoltsDamage;

        DecoyCd = cfg.DecoyCdSeconds;

        DecoyFuse = cfg.DecoyFuseSeconds;

        DecoyRange = cfg.DecoyRange;

        DecoyDamage = cfg.DecoyDamage;

        //Events
        ReforgeDiscount = GetFractionFromPercentage(cfg.ReforgeDiscount);
        ReforgeDiscountDisplay = cfg.ReforgeDiscount;

        ExtraSentrySlots = cfg.ExtraSentrySlots;

        SentryDamageBoost = GetFractionFromPercentage(cfg.SentryDamageBoost);
        SentryDamageBoostDisplay = cfg.SentryDamageBoost;

        PlunderCoinIncrease = GetFractionFromPercentage(cfg.PlunderCoinIncrease);
        PlunderCoinIncreaseDisplay = cfg.PlunderCoinIncrease;

        WitchingHourDamageBoost = GetFractionFromPercentage(cfg.WitchingHourDamageBoost);
        WitchingHourDamageBoostDisplay = cfg.WitchingHourDamageBoost;

        WitchingHourMovespeed = GetFractionFromPercentage(cfg.WitchingHourMovespeed);
        WitchingHourMovespeedDisplay = cfg.WitchingHourMovespeed;

        ColdSnapDuration = cfg.ColdSnapDurationSeconds;

        ColdSnapCd = cfg.ColdSnapCdSeconds;

        ColdSnapRange = cfg.ColdSnapRange;

        TeslaShieldCd = cfg.TeslaShieldCdSeconds;

        TeslaShieldDamage = cfg.TeslaShieldDamage;

        TeslaShieldRange = cfg.TeslaShieldRange;

    LongArmsAmount = GetFractionFromPercentage(cfg.LongArmsAmount);
    LongArmsDisplay = cfg.LongArmsAmount;

    HighVelocityAmount = GetFractionFromPercentage(cfg.HighVelocityAmount);
    HighVelocityDisplay = cfg.HighVelocityAmount;

    ThriftyCasterAmount = GetFractionFromPercentage(cfg.ThriftyCasterAmount);
    ThriftyCasterDisplay = cfg.ThriftyCasterAmount;

    LongWhipAmount = GetFractionFromPercentage(cfg.LongWhipAmount);
    LongWhipDisplay = cfg.LongWhipAmount;

    KeenEyeAmount = cfg.KeenEyeAmount;

    TurtleShellAmount = cfg.TurtleShellAmount;

    SharpEdgesAmount = cfg.SharpEdgesAmount;

    FrenzyAmount = GetFractionFromPercentage(cfg.FrenzyAmount);
    FrenzyDisplay = cfg.FrenzyAmount;

    RapidFireAmount = GetFractionFromPercentage(cfg.RapidFireAmount);
    RapidFireDisplay = cfg.RapidFireAmount;

    QuickCastAmount = GetFractionFromPercentage(cfg.QuickCastAmount);
    QuickCastDisplay = cfg.QuickCastAmount;

    FocusFireAmount = cfg.FocusFireAmount;

    BloodthirstAmount = GetFractionFromPercentage(cfg.BloodthirstAmount);
    BloodthirstDisplay = cfg.BloodthirstAmount;

    BloodthirstMaxHealAmount = cfg.BloodthirstMaxHealAmount;

    SharpshooterAmount = GetFractionFromPercentage(cfg.SharpshooterAmount);
    SharpshooterDisplay = cfg.SharpshooterAmount;

    SharpshooterRangeAmount = cfg.SharpshooterRangeAmount;

    ArcaneStockpileAmount = GetFractionFromPercentage(cfg.ArcaneStockpileAmount);
    ArcaneStockpileDisplay = cfg.ArcaneStockpileAmount;

    ArcaneStockpileManaAmount = cfg.ArcaneStockpileManaAmount;

    BrutalCritsAmount = GetFractionFromPercentage(cfg.BrutalCritsAmount);
    BrutalCritsDisplay = cfg.BrutalCritsAmount;

    ExecutionerAmount = GetFractionFromPercentage(cfg.ExecutionerAmount);
    ExecutionerDisplay = cfg.ExecutionerAmount;

    ExecutionerHealthAmount = GetFractionFromPercentage(cfg.ExecutionerHealthAmount);
    ExecutionerHealthDisplay = cfg.ExecutionerHealthAmount;

    RicochetRangeAmount = cfg.RicochetRangeAmount;

    ChainSparkAmount = GetFractionFromPercentage(cfg.ChainSparkAmount);
    ChainSparkDisplay = cfg.ChainSparkAmount;

    ChainSparkRangeAmount = cfg.ChainSparkRangeAmount;

    PackTacticsAmount = GetFractionFromPercentage(cfg.PackTacticsAmount);
    PackTacticsDisplay = cfg.PackTacticsAmount;

    EchoStrikeAmount = GetFractionFromPercentage(cfg.EchoStrikeAmount);
    EchoStrikeDisplay = cfg.EchoStrikeAmount;

    OverkillAmount = GetFractionFromPercentage(cfg.OverkillAmount);
    OverkillDisplay = cfg.OverkillAmount;

    OverkillRangeAmount = cfg.OverkillRangeAmount;

    BossHunterAmount = GetFractionFromPercentage(cfg.BossHunterAmount);
    BossHunterDisplay = cfg.BossHunterAmount;

    FrailAmount = GetFractionFromPercentage(cfg.FrailAmount);
    FrailDisplay = cfg.FrailAmount;

    RustyArmorAmount = cfg.RustyArmorAmount;

    HeavyBootsAmount = GetFractionFromPercentage(cfg.HeavyBootsAmount);
    HeavyBootsDisplay = cfg.HeavyBootsAmount;

    BluntedAmount = GetFractionFromPercentage(cfg.BluntedAmount);
    BluntedDisplay = cfg.BluntedAmount;

    BadMedicineAmount = cfg.BadMedicineAmount;

    BadReputationAmount = GetFractionFromPercentage(cfg.BadReputationAmount);
    BadReputationDisplay = cfg.BadReputationAmount;

    CrackedGuardAmount = GetFractionFromPercentage(cfg.CrackedGuardAmount);
    CrackedGuardDisplay = cfg.CrackedGuardAmount;

    JinxedAmount = cfg.JinxedAmount;

    SharpClawsAmount = GetFractionFromPercentage(cfg.SharpClawsAmount);
    SharpClawsDisplay = cfg.SharpClawsAmount;

    CrowdedAmount = GetFractionFromPercentage(cfg.CrowdedAmount);
    CrowdedDisplay = cfg.CrowdedAmount;

    HardenedAmount = cfg.HardenedAmount;

    BossPrideAmount = GetFractionFromPercentage(cfg.BossPrideAmount);
    BossPrideDisplay = cfg.BossPrideAmount;

    //Curse
    ExtraManaCostMultiplier = GetFractionFromPercentage(cfg.ExtraManaCostMultiplier);
    ExtraManaCostDisplay = cfg.ExtraManaCostMultiplier;

    BulkUpHpIncrease = GetFractionFromPercentage(cfg.BulkUpHpIncrease);
    BulkUpHpDisplay = cfg.BulkUpHpIncrease;

    BurningRageDuration = cfg.BurningRageDurationSeconds;
    BurningRageDurationDisplay = cfg.BurningRageDurationSeconds;

    BurningRageDPS = cfg.BurningRageDps;
    BurningRageDPSDisplay = cfg.BurningRageDps;

    FasterInfectionRate = cfg.FasterInfectionRate;
    FasterInfectionDisplay = cfg.FasterInfectionRate;

    HardmodeEnemyChance = GetFractionFromPercentage(cfg.HardmodeEnemyChance);
    HardmodeEnemyDisplay = cfg.HardmodeEnemyChance;

    EliteEnemyBase = GetFractionFromPercentage(cfg.EliteEnemyBaseChance);
    EliteEnemyBaseDisplay = (cfg.EliteEnemyBaseChance);

    EliteEnemyStack = GetFractionFromPercentage(cfg.EliteEnemyStackChance);
    EliteEnemiesStackDisplay = (cfg.EliteEnemyStackChance);

    MisfireBaseChance = GetFractionFromPercentage(cfg.MisfireBaseChance);
    MisfireBaseDisplay = cfg.MisfireBaseChance;

    MisfirePerStack = GetFractionFromPercentage(cfg.MisfirePerStack);
    MisfirePerStackDisplay = cfg.MisfirePerStack;

    GravFlipChance = GetFractionFromPercentage(cfg.GravFlipChance);
    GravFlipDisplay = cfg.GravFlipChance;

    GravFlipDuration = cfg.GravFlipDuration;
    GravFlipDurationDisplay = cfg.GravFlipDuration;

    OnHitDebuffChance = GetFractionFromPercentage(cfg.OnHitDebuffChance);
    OnHitDebuffDisplay = cfg.OnHitDebuffChance;

    OnHitDebuffDuration = cfg.OnHitDebuffDurationSeconds;
    OnHitDebuffDurationDisplay = cfg.OnHitDebuffDurationSeconds;

    ScreenFadeDuration = cfg.ScreenFadeDurationSeconds;
    ScreenFadeDisplay = cfg.ScreenFadeDurationSeconds;

    ScreenFadeCD = cfg.ScreenFadeCDSeconds;
    ScreenFadeCDDisplay = cfg.ScreenFadeCDSeconds;
    LoseMoneyChance = GetFractionFromPercentage(cfg.LoseMoneyAmountChance);
    LoseMoneyChanceDisplay = cfg.LoseMoneyAmountChance;

}

//Not altering via config for now
public const float DamageBoostMagic = 0.1f;
public const float DamageBoostMelee = 0.1f;
public const float DamageBoostRanged = 0.1f;
public const float DamageBoostSummon = 0.1f;
public static readonly Dictionary<RogueLikeEffectType, (DamageClass damageClass, float multiplier)> DamageBoostEffects = new() {
    { RogueLikeEffectType.DamageBoostMagic, (DamageClass.Magic, DamageBoostMagic) },
    { RogueLikeEffectType.DamageBoostMelee, (DamageClass.Melee, DamageBoostMelee) },
    { RogueLikeEffectType.DamageBoostRanged, (DamageClass.Ranged, DamageBoostRanged) },
    { RogueLikeEffectType.DamageBoostSummon, (DamageClass.Summon, DamageBoostSummon) },
};


//Use when directly multiplying with number
public static float GetMultiplierFromPercentage(float percent)
{
    if (percent < 100f)
    {
        return 1f - (percent / 100f);
    }
    else
    {
        return 1f + ((percent - 100f) / 100f);
    }
}


// use when value -= value *(1 x number);
// or Rolling rand.nextfloat()
public static string GetCoinText(int copper)
{
    int[] coins = Utils.CoinsSplit(copper);
    string[] names = { "copper", "silver", "gold", "platinum" };
    List<string> parts = new();
    for (int i = coins.Length - 1; i >= 0; i--)
    {
        if (coins[i] > 0)
        {
            parts.Add($"{coins[i]} {names[i]}");
        }
    }
    return parts.Count == 0 ? "0 copper" : string.Join(" ", parts);
}

public static float GetFractionFromPercentage(float percent)
{
    return percent / 100f;
}
}