using System.Collections.Generic;
using Terraria.ModLoader;
namespace CursedAscension;

public static class CAConfigData
{
    //Common
    public static int FlatHealthAmount;
    public static int FlatHealthDisplay;
    public static float ExtraLuckAmount;
    public static float ExtraLuckDisplay;
    public static float CheaperShopsAmount;
    public static float CheaperShopsDisplay;
    public static float HealthRegenAmount;
    public static float HealthRegenDisplay;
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
    public static float FasterSummonMSAmount;
    public static float FasterSummonMSDisplay;
    public static float FasterSummonASAmount;
    public static float FasterSummonASDisplay;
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
    public static float ExtraRerollAmount;
    public static float ExtraRerollDisplay;
    public static float FlatMoneyMin;
    public static float FlatMoneyMinDisplay;
    public static float FlatMoneyMax;
    public static float FlatMoneyMaxDisplay;
    public static float ExtraCraftChance;
    public static float ExtraCraftDisplay;
    public static int HealAbilityAmount;
    public static int HealAbilityDisplay;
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

//Curse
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
        //Common
        FlatHealthAmount = cfg.FlatHealthAmount;
        FlatHealthDisplay = cfg.FlatHealthAmount;

        ExtraLuckAmount = cfg.ExtraLuckAmount;
        ExtraLuckDisplay = cfg.ExtraLuckAmount;

        CheaperShopsAmount = GetFractionFromPercentage(cfg.CheaperShopsAmount);
        CheaperShopsDisplay = cfg.CheaperShopsAmount;

        HealthRegenAmount = GetMultiplierFromPercentage(cfg.HealthRegenAmount);
        HealthRegenDisplay = cfg.HealthRegenAmount;

        ManaRegenAmount = (int)GetMultiplierFromPercentage(cfg.ManaRegenAmount);
        ManaRegenDisplay = cfg.ManaRegenAmount;

        KnockbackAmount = GetMultiplierFromPercentage(cfg.KnockbackAmount);
        KnockbackDisplay = cfg.KnockbackAmount;

        MineSpeed = GetFractionFromPercentage(cfg.FasterMiningAmount);
        MineSpeedDisplay = cfg.FasterMiningAmount;

        PlaceSpeedAmount = GetMultiplierFromPercentage(cfg.FasterPlacementAmount);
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

        FasterSummonMSAmount = GetMultiplierFromPercentage(cfg.FasterSummonMSAmount);
        FasterSummonMSDisplay = cfg.FasterSummonMSAmount;

        FasterSummonASAmount = GetMultiplierFromPercentage(cfg.FasterSummonASAmount);
        FasterSummonASDisplay = cfg.FasterSummonASAmount;

        EnduranceAmount = GetMultiplierFromPercentage(cfg.EnduranceAmount);
        EnduranceDisplay = cfg.EnduranceAmount;

        MovespeedAmount = GetMultiplierFromPercentage(cfg.MovespeedAmount);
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
        FlatMoneyMinDisplay = cfg.FlatMoneyMin;

        FlatMoneyMax = cfg.FlatMoneyMax;
        FlatMoneyMaxDisplay = cfg.FlatMoneyMax;

        ExtraCraftChance = cfg.ExtraCraftChance;
        ExtraCraftDisplay = cfg.ExtraCraftChance;

        HealAbilityAmount = cfg.HealAbilityAmount;
        HealAbilityDisplay = cfg.HealAbilityAmount;

        HealAbilityCd = cfg.HealAbilityCdSeconds;
        HealAbilityCdDisplay = cfg.HealAbilityCdSeconds;

        AllDamageBoostAmount = GetMultiplierFromPercentage(cfg.AllDamageBoostAmount);
        AllDamageBoostDisplay = cfg.AllDamageBoostAmount;

        //Epic
        ShivaSlowMultiplier = GetMultiplierFromPercentage(cfg.ShivaSlowMultiplier);
        ShivaSlowDisplay = cfg.ShivaSlowMultiplier;

        ShivaDuration = cfg.ShivaDurationSeconds;
        ShivaDurationDisplay = cfg.ShivaDurationSeconds;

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

    //Curse
    ExtraManaCostMultiplier = GetMultiplierFromPercentage(cfg.ExtraManaCostMultiplier);
    ExtraManaCostDisplay = cfg.ExtraManaCostMultiplier;

    BulkUpHpIncrease = GetMultiplierFromPercentage(cfg.BulkUpHpIncrease);
    BulkUpHpDisplay = cfg.BulkUpHpIncrease;

    BurningRageDuration = cfg.BurningRageDurationSeconds;
    BurningRageDurationDisplay = cfg.BurningRageDurationSeconds;

    BurningRageDPS = cfg.BurningRageDps;
    BurningRageDPSDisplay = cfg.BurningRageDps;

    FasterInfectionRate = GetMultiplierFromPercentage(cfg.FasterInfectionRate);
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

    EffectLibrary.UpdateEffectText();
}

//Not altering via config for now
static float DamageBoostMagic = 0.1f;
static float DamageBoostMelee = 0.1f;
static float DamageBoostRanged = 0.1f;
static float DamageBoostSummon = 0.1f;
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
public static float GetFractionFromPercentage(float percent)
{
    return percent / 100f;
}
}