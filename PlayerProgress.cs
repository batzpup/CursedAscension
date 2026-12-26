using System.Collections.Generic;
using Terraria.ID;
namespace CursedAscension;

public class PlayerProgress
{
    public readonly Dictionary<RogueLikeEffectType, WorldEffect> Effects = new();
    public readonly List<PendingReward> Pending = new();
    public readonly HashSet<RogueLikeEffectType> BannedEffects = new();
    public readonly HashSet<int> RewardedBosses = new();
    public readonly HashSet<RogueLikeEffectType> RewardedEvents = new();
    public int Rerolls = CAConfigData.StartingRerolls;
    public int Bans = CAConfigData.StartingBans;
    public int CursesToSkip;
    public bool HasHardmodeBans;
    public int GroundMount = MountID.None;
    public int FlyingMount = MountID.None;
    public readonly List<int> PermanentBuffs = new();
}

public class PendingReward
{
    public readonly RewardType RewardType;
    public EffectRarity MinRarity;
    public bool IsGuaranteed = false;
    public bool IsDeferred = false;
    public readonly bool HasWorldEffects;
    public readonly EffectDefinition Special;
    // Empty until the reward is first shown
    public List<EffectDefinition> Offer = new();

    public PendingReward(RewardType rewardType, EffectRarity minRarity = EffectRarity.Common, bool hasWorldEffects = true, EffectDefinition special = null)
    {
        RewardType = rewardType;
        MinRarity = minRarity;
        HasWorldEffects = hasWorldEffects;
        Special = special;
    }
}
