using System.ComponentModel;
using Microsoft.Xna.Framework;
using Terraria.ModLoader.Config;
namespace CursedAscension;

public class CAModConfigServer : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ServerSide;


    [Header("Effects")] public string spacing = "------------";

    [DefaultValue(false)]
    public bool EnableCheatCommands;

    [Range(0, 100)] [Increment(1)] [DefaultValue(10)]
    public int StartingRerolls;

    [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int StartingBans;

    [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int HardmodeBans;

    // -1 means use world difficulty
    [Range(-1, 10)] [Increment(1)] [DefaultValue(-1)]
    public int CursesPerBoss;

    [DefaultValue(false)]
    public bool WorldCurseTurns;

    [Range(2, 4)] [Increment(1)] [DefaultValue(4)]
    public int CardsPerOffer;

    [Range(0, 5)] [Increment(1)] [DefaultValue(1)]
    public int ObjectivesPerBoss;

    [Range(0f, 200f)] [Increment(5f)] [DefaultValue(50f)]
    public float ObjectiveAmountPerPlayer;

    [DefaultValue(true)]
    public bool BossChallenges;

    [DefaultValue(true)]
    public bool CatchUpRewards;

    [Range(30, 900)] [Increment(10)] [DefaultValue(180)]
    public int ChallengeTimeLimitSeconds;

    [Range(0, 50)] [Increment(1)] [DefaultValue(5)]
    public int ChallengeMaxHits;

    [Header("Common")] [Slider] [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int FlatHealthAmount;

    [Slider] [Range(0, 100)] [Increment(1)] [DefaultValue(20)]
    public int FlatManaAmount;

    [DrawTicks] [Range(0, 1f)] [Increment(0.1f)] [DefaultValue(0.1f)]
    public float ExtraLuckAmount;


    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float CheaperShopsAmount;


    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float HealthRegenAmount;


    [Slider] [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int ManaRegenAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float KnockbackAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float FasterMiningAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float FasterPlacementAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int FishingPowerAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float LongArmsAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float HighVelocityAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float ThriftyCasterAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float LongWhipAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(4)]
    public int KeenEyeAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(4)]
    public int TurtleShellAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(3)]
    public int SharpEdgesAmount;

    //Uncommon
    [Header("Uncommon")] [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int IfritDps;

    [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int IfritDurationSeconds;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float PercentHealthAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float FasterSummonAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(1f)]
    public float EnduranceAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float MovespeedAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float ExtraCoinPercentAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float BuffDurationAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(8f)]
    public float FrenzyAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(8f)]
    public float RapidFireAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(8f)]
    public float QuickCastAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(3)]
    public int FocusFireAmount;

    //Rare
    [Header("Rare")] [Range(0, 100f)] [Increment(1f)] [DefaultValue(2f)]
    public float InstaKillChanceBase;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(1f)]
    public float InstaKillChancePerStack;

    [Range(0, 100)] [Increment(1)] [DefaultValue(1)]
    public int ExtraRerollAmount;

    [Range(0, 100_000_000)] [Increment(1)] [DefaultValue(100)]
    public int FlatMoneyMin;

    [Range(0, 100_000_000)] [Increment(1)] [DefaultValue(100_000)]
    public int FlatMoneyMax;

    [Range(0, 10000)] [Increment(1)] [DefaultValue(25)]
    public int DroneDamage;

    [Range(0.1f, 20f)] [Increment(0.1f)] [DefaultValue(1f)]
    public float DroneShotsPerSecond;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float ExtraCraftChance;

    [Slider] [Range(0, 500)] [Increment(1)] [DefaultValue(50)]
    public int HealAbilityAmount;

    [Slider] [Range(0, 100)] [Increment(1)] [DefaultValue(60)]
    public int HealAbilityCdSeconds;

    [Range(1, 200)] [Increment(1)] [DefaultValue(50)]
    public int HealAbilityRange;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float AllDamageBoostAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(1f)]
    public float BloodthirstAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(10)]
    public int BloodthirstMaxHealAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float SharpshooterAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(30)]
    public int SharpshooterRangeAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(1f)]
    public float ArcaneStockpileAmount;

    [Range(1, 400)] [Increment(1)] [DefaultValue(40)]
    public int ArcaneStockpileManaAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(15f)]
    public float BrutalCritsAmount;

    //Epic
    [Range(0, 100f)] [Increment(1f)] [DefaultValue(25f)]
    public float CastingManaRegenAmount;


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

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float ShadeChance;

    [Range(1, 600)] [Increment(1)] [DefaultValue(20)]
    public int ShadeDurationSeconds;

    [Range(1, 50)] [Increment(1)] [DefaultValue(5)]
    public int MaxShades;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(15f)]
    public float ExecutionerAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(30f)]
    public float ExecutionerHealthAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(30)]
    public int RicochetRangeAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(50f)]
    public float ChainSparkAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(15)]
    public int ChainSparkRangeAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(3f)]
    public float PackTacticsAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float EchoStrikeAmount;

    //Legendary
    [Header("Legendary")] [Range(0, 10000f)] [Increment(10f)] [DefaultValue(500f)]
    public float GodNpcDamageIncrease;

    [Range(0, 10000f)] [Increment(10f)] [DefaultValue(500f)]
    public float GodNpcASIncrease;

    [Range(0, 100)] [Increment(1)] [DefaultValue(3)]
    public int TeleportCdSeconds;

    [Range(0, 100_000_000)] [Increment(1)] [DefaultValue(100)]
    public int BillionareMinDropAmount;

    [Range(0, 100_000_000)] [Increment(1)] [DefaultValue(100)]
    public int BillionareMaxDropAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(50f)]
    public float OverkillAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(20)]
    public int OverkillRangeAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float BossHunterAmount;

    //Bosses
    [Header("Bosses")] [Range(0, 1000f)] [Increment(1f)] [DefaultValue(20f)]
    public float CrazedFrenzyBoost;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float MindGamesChance;

    [Range(1, 60)] [Increment(1)] [DefaultValue(3)]
    public int MindGamesConfuseSeconds;

    [Range(1, 200)] [Increment(1)] [DefaultValue(20)]
    public int MindGamesRange;

    [Range(1, 20)] [Increment(1)] [DefaultValue(3)]
    public int AngryHiveBees;

    [Range(0, 10000)] [Increment(1)] [DefaultValue(15)]
    public int AngryHiveDamage;

    [Range(0, 10000)] [Increment(1)] [DefaultValue(30)]
    public int BoneGuardDamage;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float ShadowHandsChance;

    [Range(1, 60)] [Increment(1)] [DefaultValue(2)]
    public int ShadowHandsDurationSeconds;

    [Range(0, 10000)] [Increment(1)] [DefaultValue(30)]
    public int ShadowHandsDamage;

    [Range(1, 200)] [Increment(1)] [DefaultValue(10)]
    public int CrystalQuakeMinFall;

    [Range(1, 200)] [Increment(1)] [DefaultValue(15)]
    public int CrystalQuakeRange;

    [Range(0, 10000)] [Increment(1)] [DefaultValue(80)]
    public int CrystalQuakeDamage;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float TwinshotChance;

    [Range(1, 20)] [Increment(1)] [DefaultValue(4)]
    public int ProbeSwarmMaxProbes;

    [Range(0, 10000)] [Increment(1)] [DefaultValue(40)]
    public int ProbeSwarmDamage;

    [Range(0.1f, 20f)] [Increment(0.1f)] [DefaultValue(1f)]
    public float ProbeSwarmShotsPerSecond;

    [Range(1, 600)] [Increment(1)] [DefaultValue(15)]
    public int CrushingBlowCdSeconds;

    [Range(1, 100)] [Increment(1)] [DefaultValue(3)]
    public int CrushingBlowMultiplier;

    [Range(0, 1000f)] [Increment(1f)] [DefaultValue(20f)]
    public float RootedDamageBoost;

    [Range(0, 1000)] [Increment(1)] [DefaultValue(10)]
    public int RootedRegen;

    [Range(0, 1000f)] [Increment(1f)] [DefaultValue(20f)]
    public float StormChaserBoost;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(20f)]
    public float PrismaticBoltsChance;

    [Range(0, 1000f)] [Increment(1f)] [DefaultValue(50f)]
    public float PrismaticBoltsDamage;

    [Range(0, 600)] [Increment(1)] [DefaultValue(5)]
    public int DecoyCdSeconds;

    [Range(1, 60)] [Increment(1)] [DefaultValue(2)]
    public int DecoyFuseSeconds;

    [Range(1, 200)] [Increment(1)] [DefaultValue(12)]
    public int DecoyRange;

    [Range(0, 10000)] [Increment(1)] [DefaultValue(200)]
    public int DecoyDamage;

    //Events
    [Header("Events")] [Range(0, 100f)] [Increment(1f)] [DefaultValue(25f)]
    public float ReforgeDiscount;

    [Range(0, 20)] [Increment(1)] [DefaultValue(2)]
    public int ExtraSentrySlots;

    [Range(0, 1000f)] [Increment(1f)] [DefaultValue(25f)]
    public float SentryDamageBoost;

    [Range(0, 1000f)] [Increment(1f)] [DefaultValue(30f)]
    public float PlunderCoinIncrease;

    [Range(0, 1000f)] [Increment(1f)] [DefaultValue(15f)]
    public float WitchingHourDamageBoost;

    [Range(0, 1000f)] [Increment(1f)] [DefaultValue(15f)]
    public float WitchingHourMovespeed;

    [Range(1, 60)] [Increment(1)] [DefaultValue(2)]
    public int ColdSnapDurationSeconds;

    [Range(0, 600)] [Increment(1)] [DefaultValue(15)]
    public int ColdSnapCdSeconds;

    [Range(1, 200)] [Increment(1)] [DefaultValue(20)]
    public int ColdSnapRange;

    [Range(1, 600)] [Increment(1)] [DefaultValue(20)]
    public int TeslaShieldCdSeconds;

    [Range(0, 10000)] [Increment(1)] [DefaultValue(200)]
    public int TeslaShieldDamage;

    [Range(1, 200)] [Increment(1)] [DefaultValue(15)]
    public int TeslaShieldRange;

    [Header("Curses")]
    //Curse
    [Range(1f, 100)]
    [Increment(0.5f)]
    [DefaultValue(20f)]
    public float ExtraManaCostMultiplier;

    [Range(1f, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float BulkUpHpIncrease;

    [Range(1, 60)] [Increment(1)] [DefaultValue(5)]
    public int BurningRageDurationSeconds;

    [Range(0, 100)] [Increment(1)] [DefaultValue(2)]
    public int BurningRageDps;

    [Range(0, 200f)] [Increment(10f)] [DefaultValue(50f)]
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

    [Range(1, 100)] [Increment(1)] [DefaultValue(5)]
    public int EliteEnemyBaseChance;

    [Range(1, 100)] [Increment(1)] [DefaultValue(5)]
    public int EliteEnemyStackChance;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float FrailAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(4)]
    public int RustyArmorAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float HeavyBootsAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float BluntedAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(5)]
    public int BadMedicineAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float BadReputationAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float CrackedGuardAmount;

    [Range(0, 1f)] [Increment(0.1f)] [DefaultValue(0.1f)]
    public float JinxedAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(8f)]
    public float SharpClawsAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(10f)]
    public float CrowdedAmount;

    [Range(0, 100)] [Increment(1)] [DefaultValue(3)]
    public int HardenedAmount;

    [Range(0, 100f)] [Increment(1f)] [DefaultValue(5f)]
    public float BossPrideAmount;

    public override void OnChanged()
    {
        CAConfigData.UpdateFromServerConfig(this);
    }
}

public class CAModConfigClient : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;


    [DefaultValue(true)]
    public bool PauseWhenSelecting;

    [DefaultValue(false)]
    public bool AutoOpenRewards;

    [DefaultValue(true)]
    public bool ShowOverlay;

    [Slider] [Range(50, 150)] [Increment(5)] [DefaultValue(100)]
    public int UiScale;

    [DefaultValue(typeof(Vector2), "0.01, 0.35")]
    public Vector2 OverlayPosition;

    // 0, 0 means use the default position
    [DefaultValue(typeof(Vector2), "0, 0")]
    public Vector2 EffectButtonsPosition;

    // 0, 0 means use the default position
    [DefaultValue(typeof(Vector2), "0, 0")]
    public Vector2 RewardButtonPosition;
}