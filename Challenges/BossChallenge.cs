using System;
using System.Collections.Generic;
namespace CursedAscension;

public class BossChallenge
{
    public static readonly List<BossChallenge> All = new() {
        new("Time", fight => $"Win within {TimeLimit} seconds ({fight.Seconds}/{TimeLimit})", fight => fight.Seconds > TimeLimit),
        new("Hits", fight => $"Take at most {CAConfigData.ChallengeMaxHits} hits ({fight.Hits}/{CAConfigData.ChallengeMaxHits})", fight => fight.Hits > CAConfigData.ChallengeMaxHits),
        new("Potions", fight => "Don't use healing potions", fight => fight.HealingPotions > 0),
        new("Damage", fight => "Use only one damage type", fight => fight.DamageClasses.Count > 1),
    };

    static int TimeLimit => CAConfigData.ChallengeTimeLimit * (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.RespawnBoss) ? 2 : 1);

    public readonly string Name;
    public readonly Func<BossFight, string> GetText;
    public readonly Func<BossFight, bool> IsBroken;

    BossChallenge(string name, Func<BossFight, string> getText, Func<BossFight, bool> isBroken)
    {
        Name = name;
        GetText = getText;
        IsBroken = isBroken;
    }
}
