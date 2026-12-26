using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.Utilities;
namespace CursedAscension;

public class BossChallengeSystem : ModSystem
{
    public readonly List<BossFight> Fights = new();
    readonly Dictionary<int, BossChallenge> chosenChallenges = new();

    public override void ClearWorld()
    {
        Fights.Clear();
        chosenChallenges.Clear();
    }

    public override void PostUpdateNPCs()
    {
        if (Network.IsServer || !CAConfigData.BossChallenges)
        {
            return;
        }
        HashSet<int> bossIds = CursedAscensionSystem.GetActiveBossIds();
        foreach (BossFight fight in Fights.Where(fight => !bossIds.Contains(fight.BossId)).ToList())
        {
            Fights.Remove(fight);
            if (fight.IsWinning)
            {
                SendResult(fight.BossId, false);
            }
        }
        foreach (int bossId in bossIds.Where(id => !BossInfo.IsEventBoss(id)))
        {
            if (!Fights.Any(fight => fight.BossId == bossId) && !ModContent.GetInstance<CursedAscensionSystem>().IsBossDowned(bossId))
            {
                BossFight fight = new BossFight(bossId, PickChallenge(bossId));
                Fights.Add(fight);
                Main.NewText($"{fight}", Color.Orange);
            }
        }
        UpdateFights(fight => fight.Ticks++);
    }

    public override void PostAddRecipes()
    {
        BossInfo.LoadBossChecklist(Mod);
    }

    public IEnumerable<string> GetLines()
    {
        if (!CAConfigData.BossChallenges)
        {
            return Enumerable.Empty<string>();
        }
        if (Fights.Count > 0)
        {
            return Fights.Select(fight => fight.ToString());
        }
        BossInfo next = GetNextBoss();
        return next == null ? Enumerable.Empty<string>() : new[] { $"Next boss - {new BossFight(next.Id, PickChallenge(next.Id))}" };
    }

    static BossInfo GetNextBoss()
    {
        return BossInfo.All.Find(boss => boss.IsAvailable() && !ModContent.GetInstance<CursedAscensionSystem>().IsBossDowned(boss.Id));
    }

    public void SetChallenge(BossChallenge challenge)
    {
        List<int> bossIds = Fights.Select(fight => fight.BossId).ToList();
        if (bossIds.Count == 0 && GetNextBoss() is BossInfo next)
        {
            bossIds.Add(next.Id);
        }
        foreach (int bossId in bossIds)
        {
            chosenChallenges[bossId] = challenge ?? Main.rand.Next(BossChallenge.All.Where(other => other != PickChallenge(bossId)).ToList());
        }
        for (int i = 0; i < Fights.Count; i++)
        {
            if (Fights[i].IsWinning)
            {
                SendResult(Fights[i].BossId, false);
            }
            Fights[i] = new BossFight(Fights[i].BossId, PickChallenge(Fights[i].BossId));
        }
    }

    BossChallenge PickChallenge(int bossId)
    {
        if (chosenChallenges.TryGetValue(bossId, out BossChallenge chosen))
        {
            return chosen;
        }
        UnifiedRandom rand = new UnifiedRandom(Main.ActiveWorldFileData.UniqueId.GetHashCode() ^ bossId);
        return rand.Next(BossChallenge.All);
    }

    public void UpdateFights(Action<BossFight> update)
    {
        foreach (BossFight fight in Fights)
        {
            bool wasWinning = fight.IsWinning;
            update(fight);
            if (!fight.IsFailed && fight.Challenge.IsBroken(fight))
            {
                fight.IsFailed = true;
                Main.NewText("Challenge failed", Color.Salmon);
            }
            if (fight.IsWinning != wasWinning)
            {
                SendResult(fight.BossId, fight.IsWinning);
            }
        }
    }

    static void SendResult(int bossId, bool isWon)
    {
        Main.LocalPlayer.GetModPlayer<RoguelikePlayer>().SetChallengeResult(bossId, isWon);
        if (Network.IsClient)
        {
            ModPacket packet = Network.CreatePacket(NetMessageType.ChallengeResult);
            packet.Write(bossId);
            packet.Write(isWon);
            packet.Send();
        }
    }
}
