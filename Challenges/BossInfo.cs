using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace CursedAscension;

public class BossInfo
{
    public static readonly List<BossInfo> All = new() {
        new(1f, EffectRarity.Common, EffectLibrary.FriendlySlimes, () => NPC.downedSlimeKing, NPCID.KingSlime),
        new(2f, EffectRarity.Common, EffectLibrary.EyeReward, () => NPC.downedBoss1, NPCID.EyeofCthulhu),
        new(3f, EffectRarity.Common, null, () => NPC.downedBoss2, NPCID.EaterofWorldsHead, NPCID.EaterofWorldsBody, NPCID.EaterofWorldsTail) { IsAvailable = () => !WorldGen.crimson },
        new(3f, EffectRarity.Common, EffectLibrary.BrainReward, () => NPC.downedBoss2, NPCID.BrainofCthulhu) { IsAvailable = () => WorldGen.crimson },
        new(4f, EffectRarity.Uncommon, EffectLibrary.BeeReward, () => NPC.downedQueenBee, NPCID.QueenBee),
        new(5f, EffectRarity.Uncommon, EffectLibrary.SkeletronReward, () => NPC.downedBoss3, NPCID.SkeletronHead),
        new(6f, EffectRarity.Uncommon, EffectLibrary.DeerReward, () => NPC.downedDeerclops, NPCID.Deerclops),
        new(7f, EffectRarity.Uncommon, null, () => Main.hardMode, NPCID.WallofFlesh),
        new(8f, EffectRarity.Rare, EffectLibrary.QueenSlimeReward, () => NPC.downedQueenSlime, NPCID.QueenSlimeBoss),
        new(9f, EffectRarity.Rare, EffectLibrary.TwinsRewards, () => NPC.downedMechBoss2, NPCID.Retinazer, NPCID.Spazmatism) { Name = Language.GetText("Enemies.TheTwins") },
        new(10f, EffectRarity.Rare, EffectLibrary.DestroyerReward, () => NPC.downedMechBoss1, NPCID.TheDestroyer),
        new(11f, EffectRarity.Rare, EffectLibrary.SkeletronPrimeReward, () => NPC.downedMechBoss3, NPCID.SkeletronPrime),
        new(12f, EffectRarity.Rare, EffectLibrary.PlaneterraReward, () => NPC.downedPlantBoss, NPCID.Plantera),
        new(13f, EffectRarity.Rare, null, () => NPC.downedGolemBoss, NPCID.Golem),
        new(14f, EffectRarity.Epic, EffectLibrary.DukeFishronReward, () => NPC.downedFishron, NPCID.DukeFishron),
        new(15f, EffectRarity.Epic, EffectLibrary.EmpressNightReward, () => NPC.downedEmpressOfLight, NPCID.HallowBoss),
        new(17f, EffectRarity.Epic, EffectLibrary.LunaticReward, () => NPC.downedAncientCultist, NPCID.CultistBoss),
        new(18f, EffectRarity.Legendary, null, () => NPC.downedMoonlord, NPCID.MoonLordCore, NPCID.MoonLordHead, NPCID.MoonLordHand) { Name = Language.GetText("Enemies.MoonLord") },
    };

    static readonly HashSet<int> EventNpcs = new();

    public float Progression { get; private set; }
    public EffectRarity Rarity { get; private set; }
    public readonly EffectDefinition Reward;
    public readonly Func<bool> IsDowned;
    public readonly int[] NpcIds;
    public Func<bool> IsAvailable = () => true;
    public LocalizedText Name;
    public int Id => NpcIds[0];

    public BossInfo(float progression, EffectRarity rarity, EffectDefinition reward, Func<bool> isDowned, params int[] npcIds)
    {
        Progression = progression;
        Rarity = rarity;
        Reward = reward;
        IsDowned = isDowned;
        NpcIds = npcIds;
        Name = Lang.GetNPCName(npcIds[0]);
    }

    public static BossInfo Find(int npcType) => All.Find(boss => boss.NpcIds.Contains(npcType));
    public static bool IsEventBoss(int npcType) => Find(npcType) == null && (EventNpcs.Contains(npcType) || WorldProgress.IsInvasionNpc(npcType));
    public static int GetId(int npcType) => Find(npcType)?.Id ?? npcType;

    public static bool HasOtherParts(NPC npc)
    {
        BossInfo boss = Find(npc.type);
        if (boss == null || npc.type < NPCID.Count)
        {
            return false;
        }
        foreach (NPC other in Main.ActiveNPCs)
        {
            if (other.whoAmI != npc.whoAmI && other.boss && other.realLife != npc.whoAmI && boss.NpcIds.Contains(other.type))
            {
                return true;
            }
        }
        return false;
    }

    public static void LoadBossChecklist(Mod mod)
    {
        if (!ModLoader.TryGetMod("BossChecklist", out Mod bossChecklist)
            || bossChecklist.Call("GetBossInfoDictionary", mod, "1.6") is not Dictionary<string, Dictionary<string, object>> bosses)
        {
            return;
        }
        EventNpcs.UnionWith(bosses.Values.Where(entry => (bool)entry["isEvent"]).SelectMany(entry => (List<int>)entry["npcIDs"]));
        List<BossInfo> moddedBosses = new();
        foreach (Dictionary<string, object> entry in bosses.Values.Where(entry => (bool)entry["isBoss"]))
        {
            float progression = (float)entry["progression"];
            List<int> npcIds = (List<int>)entry["npcIDs"];
            BossInfo vanillaBoss = All.Find(boss => boss.NpcIds.Any(npcIds.Contains));
            if (vanillaBoss != null)
            {
                vanillaBoss.Progression = progression;
            }
            else if (npcIds.Count > 0 && npcIds.All(id => id >= NPCID.Count && !IsEventBoss(id)))
            {
                moddedBosses.Add(new BossInfo(progression, EffectRarity.Common, null, (Func<bool>)entry["downed"], npcIds.ToArray()) { Name = (LocalizedText)entry["displayName"] });
            }
        }
        List<BossInfo> vanillaBosses = All.OrderBy(boss => boss.Progression).ToList();
        foreach (BossInfo boss in moddedBosses)
        {
            boss.Rarity = vanillaBosses.LastOrDefault(vanilla => vanilla.Progression <= boss.Progression)?.Rarity ?? EffectRarity.Common;
        }
        All.AddRange(moddedBosses);
        All.Sort((a, b) => a.Progression.CompareTo(b.Progression));
    }
}
