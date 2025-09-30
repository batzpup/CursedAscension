using System.ComponentModel;
using Terraria.ModLoader.Config;
namespace CursedAscension;

public class CAModConfigServer : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;


    [Header("Effects")] public string spacing = "------------";

    [Header("Common")] [Slider] [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int FlatHealthAmount;

    [DrawTicks] [Range(0, 1f)] [Increment(0.1f)] [DefaultValue(0.1f)]
    public float ExtraLuckAmount;


    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5)]
    public float CheaperShopsAmount;


    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float HealthRegenAmount;


    [Slider] [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int ManaRegenAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float KnockbackAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float FasterMiningAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float FasterPlacementAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int FishingPowerAmount;

    //Uncommon
    [Header("Uncommon")] [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int IfritDps;

    [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int IfritDurationSeconds;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float PercentHealthAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float FasterSummonMSAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float FasterSummonASAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(1f)]
    public float EnduranceAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float MovespeedAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float ExtraCoinPercentAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float BuffDurationAmount;

    //Rare
    [Header("Rare")] [Range(0, 100f)] [Increment(1f)] [DefaultValue(2f)]
    public float InstaKillChanceBase;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(1f)]
    public float InstaKillChancePerStack;

    [Range(0, 100f)] [Increment(1)] [DefaultValue(3)]
    public int ExtraRerollAmount;

    [Range(0, 100_000_000)] [Increment(1)] [DefaultValue(100)]
    public int FlatMoneyMin;

    [Range(0, 100_000_000)] [Increment(1)] [DefaultValue(100_000)]
    public int FlatMoneyMax;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float ExtraCraftChance;

    [Slider] [Range(0, 500)] [Increment(1)] [DefaultValue(50)]
    public int HealAbilityAmount;

    [Slider] [Range(0, 100)] [Increment(1)] [DefaultValue(60)]
    public int HealAbilityCdSeconds;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float AllDamageBoostAmount;

    //Epic

    [Header("Epic")] [Range(1f, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float ShivaSlowMultiplier = 0.6f;

    [Range(1, 60)] [Increment(1)] [DefaultValue(5)]
    public int ShivaDurationSeconds;


    [Range(0, 10000f)] [Increment(5f)] [DefaultValue(500f)]
    public float GlassPlayerDamageBoost;

    [Range(0, 99f)] [Increment(1f)] [DefaultValue(90f)]
    public float GlassPlayerMaxHealthReduction;

    [Range(0, 99)] [Increment(1)] [DefaultValue(1)]
    public int SwarmAdditionalSpawnCount;

    [Range(0, 99f)] [Increment(1f)] [DefaultValue(50f)]
    public float SwarmHealthReduction;

    [Range(0, 10000f)] [Increment(10f)] [DefaultValue(100f)]
    public float FallDamageIncrease;

    //Legendary
    [Header("Legendary")] [Range(0, 10000f)] [Increment(10f)] [DefaultValue(500f)]
    public float GodNpcDamageIncrease;

    [Range(0, 10000f)] [Increment(10f)] [DefaultValue(500f)]
    public float GodNpcASIncrease;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(3f)]
    public int TeleportCdSeconds;

    [Range(0, 100_000_000)] [Increment(1)] [DefaultValue(100)]
    public int BillionareMinDropAmount;

    [Range(0, 100_000_000)] [Increment(1)] [DefaultValue(100)]
    public int BillionareMaxDropAmount;


    //Boss

    [Header("Curses")]
    //Curse
    [Range(1f, 100)]
    [Increment(0.5f)]
    [DefaultValue(20f)]
    public float ExtraManaCostMultiplier;

    [Range(1f, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float BulkUpHpIncrease;

    [Range(1f, 60f)] [Increment(1f)] [DefaultValue(5f)]
    public int BurningRageDurationSeconds;

    [Range(0, 100)] [Increment(1f)] [DefaultValue(2f)]
    public int BurningRageDps;

    [Range(0, 200)] [Increment(10f)] [DefaultValue(50f)]
    public float FasterInfectionRate;

    [Range(1f, 100)] [Increment(0.5f)] [DefaultValue(5f)]
    public float HardmodeEnemyChance;

    [Range(1f, 100)] [Increment(0.5f)] [DefaultValue(5f)]
    public float MisfireBaseChance;

    [Range(1f, 100)] [Increment(0.5f)] [DefaultValue(2f)]
    public float MisfirePerStack;

    [Range(1f, 100)] [Increment(0.5f)] [DefaultValue(3f)]
    public float GravFlipChance;

    [Range(1, 600)] [Increment(1)] [DefaultValue(4)]
    public int GravFlipDuration;

    [Range(1f, 100)] [Increment(0.5f)] [DefaultValue(10f)]
    public float OnHitDebuffChance;

    [Range(1, 60)] [Increment(1)] [DefaultValue(5)]
    public int OnHitDebuffDurationSeconds;

    [Range(1, 100)] [Increment(1)] [DefaultValue(5)]
    public int ScreenFadeDurationSeconds;

    [Slider] [Range(1, 3600)] [Increment(1)] [DefaultValue(300)]
    public int ScreenFadeCDSeconds;

    [Range(1f, 100)] [Increment(1f)] [DefaultValue(10f)]
    public float LoseMoneyAmountChance;

    [Range(1f, 100)] [Increment(1f)] [DefaultValue(5f)]
    public int EliteEnemyBaseChance;

    [Range(1f, 100)] [Increment(1f)] [DefaultValue(5f)]
    public int EliteEnemyStackChance;


    public override void OnChanged()
    {
        CAConfigData.UpdateFromServerConfig(this);
    }
}

public class CAModConfigClient : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;


    public bool PauseWhenSelecting = true;
}