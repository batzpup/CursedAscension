using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CursedAscension;

public class EventRewardSystem : ModSystem
{
    readonly HashSet<RogueLikeEffectType> completedEvents = new();
    readonly List<(string name, EffectDefinition reward, EffectRarity minRarity, Func<bool> isCompleted)> events;
    const string completedEventsTagName = "CompletedEvents";
    bool hasCaughtUp = false;
    bool wasPumpkinMoon = false;
    bool wasFrostMoon = false;
    bool pumpkinMoonSurvived = false;
    bool frostMoonSurvived = false;

    public EventRewardSystem()
    {
        events = new() {
            ("Goblin Army", EffectLibrary.GoblinArmyReward, EffectRarity.Common, () => NPC.downedGoblins),
            ("Old One's Army", EffectLibrary.OldOnesArmyReward, EffectRarity.Uncommon, () => DD2Event.DownedInvasionAnyDifficulty),
            ("Pirate Invasion", EffectLibrary.PirateReward, EffectRarity.Rare, () => NPC.downedPirates),
            ("Martian Madness", EffectLibrary.MartianReward, EffectRarity.Rare, () => NPC.downedMartians),
            ("Pumpkin Moon", EffectLibrary.PumpkinMoonReward, EffectRarity.Epic, () => pumpkinMoonSurvived),
            ("Frost Moon", EffectLibrary.FrostMoonReward, EffectRarity.Epic, () => frostMoonSurvived),
        };
    }

    public override void ClearWorld()
    {
        completedEvents.Clear();
        hasCaughtUp = false;
        wasPumpkinMoon = false;
        wasFrostMoon = false;
        pumpkinMoonSurvived = false;
        frostMoonSurvived = false;
    }

    public override void PostUpdateWorld()
    {
        if (!hasCaughtUp)
        {
            return;
        }
        pumpkinMoonSurvived |= wasPumpkinMoon && !Main.pumpkinMoon && Main.dayTime;
        frostMoonSurvived |= wasFrostMoon && !Main.snowMoon && Main.dayTime;
        wasPumpkinMoon = Main.pumpkinMoon;
        wasFrostMoon = Main.snowMoon;
        foreach (var (name, reward, minRarity, isCompleted) in events)
        {
            if (isCompleted() && completedEvents.Add(reward.EffectType))
            {
                Network.Say($"{name} beaten for the first time", Color.Gold);
                ModContent.GetInstance<CursedAscensionSystem>().GrantEventTalents(reward, minRarity);
            }
        }
    }

    public void CatchUp(Player player, PlayerProgress progress)
    {
        hasCaughtUp = true;
        foreach (var (_, reward, minRarity, isCompleted) in events)
        {
            if (isCompleted())
            {
                completedEvents.Add(reward.EffectType);
            }
            if (completedEvents.Contains(reward.EffectType) && progress.RewardedEvents.Add(reward.EffectType) && CAConfigData.CatchUpRewards)
            {
                ModContent.GetInstance<CursedAscensionSystem>().QueueTalent(player, minRarity, reward);
            }
        }
    }

    public override void SaveWorldData(TagCompound tag)
    {
        tag[completedEventsTagName] = completedEvents.Select(reward => reward.ToString()).ToList();
    }

    public override void LoadWorldData(TagCompound tag)
    {
        foreach (string name in tag.GetList<string>(completedEventsTagName))
        {
            if (Enum.TryParse(name, out RogueLikeEffectType reward))
            {
                completedEvents.Add(reward);
            }
        }
    }
}
