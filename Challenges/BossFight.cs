using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
namespace CursedAscension;

public class BossFight
{
    public readonly int BossId;
    public readonly BossChallenge Challenge;
    public readonly HashSet<DamageClass> DamageClasses = new();
    public int Ticks;
    public int Hits;
    public int HealingPotions;
    public bool HasHelped;
    public bool IsFailed;
    public bool IsWinning => HasHelped && !IsFailed;
    public int Seconds => Ticks / 60;

    public BossFight(int bossId, BossChallenge challenge)
    {
        BossId = bossId;
        Challenge = challenge;
    }

    public override string ToString()
    {
        return $"{BossInfo.Find(BossId)?.Name.Value ?? Lang.GetNPCNameValue(BossId)}: {Challenge.GetText(this)}{(IsFailed ? " - Failed" : "")}";
    }
}
