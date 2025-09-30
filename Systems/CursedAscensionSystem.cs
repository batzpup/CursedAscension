using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CursedAscension;

public class CursedAscensionSystem : ModSystem
{
    public const bool IsDebug = true;
    public static Dictionary<RogueLikeEffectType, WorldEffect> WorldEffects = new();
    public static HashSet<RogueLikeEffectType> EffectExclusions = new();
    HashSet<Guid> awardedPlayers = new();
    Dictionary<Guid, Queue<RewardType>> playerPendingEffects = new();
    HashSet<int> bossesDowned = new();
    bool clearSaveTags = false;
    const string worldEffectTagName = "WorldEffects";
    const string awardedPlayersTagName = "AwardedPlayers";
    const string bossesDownedTagName = "BossesDowned";

    const string bossIdTagName = "BossId";
    const string playerTagName = "Player";
    const string effectTypeTagName = "Type";
    const string effectCountTagName = "Count";

    public static readonly List<int> PotionBuffList = new List<int>() {
        BuffID.AmmoReservation,
        BuffID.Archery,
        BuffID.Battle,
        BuffID.BiomeSight,
        BuffID.Builder,
        BuffID.Calm,
        BuffID.Crate,
        BuffID.Dangersense,
        BuffID.Endurance,
        BuffID.Featherfall,
        BuffID.Fishing,
        BuffID.Gills,
        BuffID.Gravitation,
        BuffID.Lucky,
        BuffID.Heartreach,
        BuffID.Hunter,
        BuffID.Inferno,
        BuffID.Invisibility,
        BuffID.Ironskin,
        BuffID.Lifeforce,
        BuffID.MagicPower,
        BuffID.ManaRegeneration,
        BuffID.Mining,
        BuffID.NightOwl,
        BuffID.ObsidianSkin,
        BuffID.Rage,
        BuffID.Regeneration,
        BuffID.Shine,
        BuffID.Sonar,
        BuffID.Spelunker,
        BuffID.Stinky,
        BuffID.Swiftness,
        BuffID.Thorns,
        BuffID.Titan,
        BuffID.Warmth,
        BuffID.WaterWalking,
        BuffID.Wrath,
    };

    public static readonly List<int> DebuffList = new List<int>() {
        BuffID.Poisoned,
        BuffID.Darkness,
        BuffID.Cursed,
        BuffID.OnFire,
        BuffID.Bleeding,
        BuffID.Confused,
        BuffID.Slow,
        BuffID.Weak,
        BuffID.Silenced,
        BuffID.BrokenArmor,
        BuffID.Horrified,
        BuffID.CursedInferno,
        BuffID.Frostburn,
        BuffID.Chilled,
        BuffID.Frozen,
        BuffID.Ichor,
        BuffID.Venom,
        BuffID.Blackout,
        BuffID.Electrified,
        BuffID.MoonLeech,
        BuffID.Rabies,
        BuffID.Webbed,
        BuffID.Stoned,
        BuffID.Obstructed,
        BuffID.VortexDebuff,
        BuffID.WitheredArmor,
        BuffID.WitheredWeapon,
        BuffID.OgreSpit,
        BuffID.Shimmer
    };

    public static readonly List<int> HardmodeMobs = new List<int>() {
        NPCID.AnglerFish,
        NPCID.AngryTrapper,
        NPCID.Arapaima,
        NPCID.ArmoredSkeleton,
        NPCID.ArmoredViking,
        NPCID.DesertBeast,
        NPCID.BlackRecluse,
        NPCID.BloodFeeder,
        NPCID.BloodJelly,
        NPCID.BloodMummy,
        NPCID.BlueArmoredBones,
        NPCID.BoneLee,
        NPCID.ChaosElemental,
        NPCID.Clinger,
        NPCID.BigMimicCorruption,
        NPCID.BigMimicCrimson,
        NPCID.BigMimicHallow,
        NPCID.CorruptSlime,
        NPCID.Corruptor,
        NPCID.Crimslime,
        NPCID.CrimsonAxe,
        NPCID.CultistArcherBlue,
        NPCID.CursedHammer,
        NPCID.DarkMummy,
        NPCID.Derpling,
        NPCID.DesertDjinn,
        NPCID.DiabolistRed,
        NPCID.DiabolistWhite,
        NPCID.DiggerHead,
        NPCID.DesertGhoul,
        NPCID.DesertGhoulHallow,
        NPCID.DesertGhoulCrimson,
        NPCID.DesertGhoulCorruption,
        NPCID.DuneSplicerHead,
        NPCID.DungeonSpirit,
        NPCID.EnchantedSword,
        NPCID.FloatyGross,
        NPCID.FlyingSnake,
        NPCID.FungoFish,
        NPCID.Gastropod,
        NPCID.GiantBat,
        NPCID.GiantCursedSkull,
        NPCID.GiantFlyingFox,
        NPCID.GiantFungiBulb,
        NPCID.GiantTortoise,
        NPCID.GreenJellyfish,
        NPCID.HellArmoredBones,
        NPCID.Herpling,
        NPCID.HoppinJack,
        NPCID.IceElemental,
        NPCID.IceMimic,
        NPCID.IceTortoise,
        NPCID.IchorSticker,
        NPCID.IcyMerman,
        NPCID.IlluminantBat,
        NPCID.IlluminantSlime,
        NPCID.JungleCreeper,
        NPCID.DesertLamiaDark,
        NPCID.DesertLamiaLight,
        NPCID.Lavabat,
        NPCID.LightMummy,
        NPCID.Lihzahrd,
        NPCID.MartianProbe,
        NPCID.Medusa,
        NPCID.Mimic,
        NPCID.MossHornet,
        NPCID.Moth,
        NPCID.Mummy,
        NPCID.Necromancer,
        NPCID.Paladin,
        NPCID.PigronCorruption,
        NPCID.PigronCrimson,
        NPCID.PigronHallow,
        NPCID.Pixie,
        NPCID.PossessedArmor,
        NPCID.RaggedCaster,
        NPCID.RedDevil,
        NPCID.RockGolem,
        NPCID.RuneWizard,
        NPCID.RustyArmoredBonesAxe,
        NPCID.RustyArmoredBonesFlail,
        NPCID.RustyArmoredBonesSword,
        NPCID.RustyArmoredBonesSwordNoArmor,
        NPCID.DesertScorpionWalk,
        NPCID.SkeletonArcher,
        NPCID.SkeletonCommando,
        NPCID.SkeletonSniper,
        NPCID.Slimeling,
        NPCID.Slimer,
        NPCID.TacticalSkeleton,
        NPCID.DemonTaxCollector,
        NPCID.ToxicSludge,
        NPCID.Unicorn,
        NPCID.WanderingEye,
        NPCID.Werewolf,
        NPCID.Wolf,
        NPCID.SeekerHead,
        NPCID.Wraith,
        NPCID.WyvernHead
    };


    public override void Load()
    {
        Terraria.On_Player.OnKillNPC += OnKillNpc;
    }

    public override void PostUpdateWorld()
    {
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.StopMinimapDiscovery))
        {
            Main.clearMap = true;
            Main.updateMap = false;

        }
    }


    public override void SaveWorldData(TagCompound tag)
    {

        base.SaveWorldData(tag);
        if (clearSaveTags)
        {
            ResetProgress(tag);
            return;
        }

        List<TagCompound> tagList = new List<TagCompound>();
        foreach (var kvp in WorldEffects)
        {
            tagList.Add(new TagCompound() {
                [effectTypeTagName] = kvp.Key.ToString(),
                [effectCountTagName] = kvp.Value.Count
            });
            TMLLog.Info($"Saved type {kvp.Key.ToString()}");
            TMLLog.Info($"Saved effect {kvp.Value}");
        }
        tag[worldEffectTagName] = tagList;
        TMLLog.Info("World Saved");

        tagList = new List<TagCompound>();
        foreach (var player in awardedPlayers)
        {
            tagList.Add(new TagCompound() {
                [playerTagName] = player.ToString()
            });
            TMLLog.Info($"Awarded player : {player.ToString()}");
        }
        tag[awardedPlayersTagName] = tagList;
        TMLLog.Info($"Awarded players saved");

        tagList = new List<TagCompound>();
        foreach (var bossId in bossesDowned)
        {
            tagList.Add(new TagCompound() {
                [bossIdTagName] = bossId
            });
            TMLLog.Info($"Boss Id Added : {bossId.ToString()}");
            if (NPCID.Search.TryGetName(bossId, out string name))
            {
                TMLLog.Info($"Boss Added : {name}");
            }
        }
        tag[bossesDownedTagName] = tagList;
        TMLLog.Info($"Bosses downed saved");

        if (IsDebug)
        {
            string myDocs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string path = Path.Combine(myDocs, $"world_debug_{Main.worldName}.json");
            File.WriteAllText(path, tag.ToString());
        }
        WorldEffects.Clear();
        awardedPlayers.Clear();
        bossesDowned.Clear();
        EffectExclusions.Clear();
    }

    public void ResetProgress(TagCompound tag)
    {
        tag[worldEffectTagName] = new List<TagCompound>();
        tag[awardedPlayersTagName] = new List<TagCompound>();
        tag[bossesDownedTagName] = new List<TagCompound>();

        if (IsDebug)
        {
            string myDocs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string path = Path.Combine(myDocs, $"world_debug_{Main.worldName}.json");
            File.WriteAllText(path, tag.ToString());
        }
    }

    public void ResetProgress()
    {
        EffectExclusions.Clear();
        WorldEffects.Clear();
        awardedPlayers.Clear();
        bossesDowned.Clear();
        string modDataPath = Path.ChangeExtension(Main.worldPathName, ".twld");
        if (File.Exists(modDataPath))
        {
            TagCompound worldData = TagIO.FromFile(modDataPath);
            if (worldData.ContainsKey("modData"))
            {
                var modDataList = worldData.GetList<TagCompound>("modData");
                for (int i = modDataList.Count - 1; i >= 0; i--)
                {
                    TagCompound systemData = modDataList[i];
                    if (systemData.ContainsKey("mod") && systemData.ContainsKey("name"))
                    {
                        string modName = systemData.GetString("mod");
                        string systemName = systemData.GetString("name");
                        if (modName == Mod.Name && systemName == this.Name)
                        {
                            modDataList.RemoveAt(i);
                            break;
                        }
                    }
                }
                TagIO.ToFile(worldData, modDataPath);
            }
        }
        Main.NewText("CursedAscension world data cleared!", Color.Yellow);
    }
    


    public void HandleNewPlayer(RoguelikePlayer player)
    {
        if (!playerPendingEffects.ContainsKey(player.PlayerId))
        {
            playerPendingEffects.Add(player.PlayerId, new Queue<RewardType>());
        }
        if (!awardedPlayers.Contains(player.PlayerId))
        {
            GeneratePositiveRewardsAndTriggerUi(player.Player);
            awardedPlayers.Add(player.PlayerId);
            InGameLog.Debug($"Added {player.PlayerId}/{player.Player.name} to awarded players");
        }


    }

    public override void LoadWorldData(TagCompound tag)
    {
        base.LoadWorldData(tag);
        if (tag.ContainsKey(worldEffectTagName))
        {
            WorldEffects.Clear();
            EffectExclusions.Clear();
            TMLLog.Info("Found World Effects, now loading");
            foreach (var effectTag in tag.GetList<TagCompound>(worldEffectTagName))
            {
                TMLLog.Info($"Tag Info: {effectTag}");
                if (Enum.TryParse(effectTag.GetString(effectTypeTagName), out RogueLikeEffectType type))
                {
                    WorldEffect effect = new WorldEffect(EffectLibrary.AllEffects[type], effectTag.GetInt(effectCountTagName));
                    if (effect.Effect.IsUnique)
                    {
                        EffectExclusions.Add(type);
                    }
                    WorldEffects.Add(type, effect);
                }
            }
        }
        if (tag.ContainsKey(awardedPlayersTagName))
        {
            awardedPlayers.Clear();
            TMLLog.Info("Awarded players found, now loading");
            foreach (var awardTag in tag.GetList<TagCompound>(awardedPlayersTagName))
            {
                TMLLog.Info($"Award player: {awardTag}");
                if (Guid.TryParse(awardTag.GetString(playerTagName), out Guid playerGuid))
                {
                    awardedPlayers.Add(playerGuid);
                }
            }
        }
        if (tag.ContainsKey(bossesDownedTagName))
        {
            bossesDowned.Clear();
            TMLLog.Info("Bosses down, now loading");
            foreach (var bossTag in tag.GetList<TagCompound>(bossesDownedTagName))
            {
                int bossId = bossTag.GetAsInt(bossIdTagName);
                TMLLog.Info($"Boss Tag: {bossTag}");
                if (NPCID.Search.TryGetName(bossId, out string bossName))
                {
                    TMLLog.Info($"Boss Name: {bossName}");
                }
                bossesDowned.Add(bossId);
            }
        }
        TMLLog.Info("Load world finished");

    }

    public void AddEffect(RogueLikeEffectType effectType)
    {
        if (WorldEffects.TryGetValue(effectType, out WorldEffect value))
        {
            if (!value.Effect.IsUnique)
            {
                WorldEffects[effectType].Count++;
                InGameLog.Debug($"Effect now has {WorldEffects[effectType].Count} stacks");
            }
        }
        else
        {
            WorldEffect effect = new WorldEffect(EffectLibrary.AllEffects[effectType]);
            if (WorldEffects.TryAdd(effectType, effect))
            {
                if (effect.Effect.IsUnique)
                {
                    EffectExclusions.Add(effectType);
                }
                InGameLog.Debug($"Added new Effect {effectType} ");
            }
        }

    }

    public void RemoveEffect(RogueLikeEffectType effectTypeId)
    {
        if (WorldEffects.TryGetValue(effectTypeId, out WorldEffect value))
        {
            if (value.Count == 1)
            {
                WorldEffects.Remove(effectTypeId);
                if (EffectExclusions.Contains(effectTypeId))
                {
                    EffectExclusions.Remove(effectTypeId);
                }
            }
            else
            {
                WorldEffects[effectTypeId].Count--;
            }
        }
    }

    public void OnEffectChosen(Player player, EffectDefinition chosenEffect, EffectRarity rarity = EffectRarity.Common)
    {
        AddEffect(chosenEffect.EffectType);
        RoguelikePlayer modPlayer = player.GetModPlayer<RoguelikePlayer>();
        modPlayer.IsCurrentlyChoosing = false;

        if (playerPendingEffects.TryGetValue(modPlayer.PlayerId, out Queue<RewardType> rewardQueue))
        {
            if (rewardQueue.Count > 0)
            {
                var rewardType = rewardQueue.Dequeue();
                TriggerChoiceUI(GenerateRandomRewards(rewardType));
            }
        }
        else
        {
            InGameLog.Info($"No player with ID {modPlayer.PlayerId} found");
            TMLLog.Info($"No player with ID {modPlayer.PlayerId} found");
        }



    }


    void OnKillNpc(On_Player.orig_OnKillNPC orig, Player self, ref NPCKillAttempt attempt, object externalKillingBlowSource)
    {
        int rand = Main.rand.Next(1, 1201);
        if (rand > 1199)
        {
            GeneratePositiveRewardsAndTriggerUi(self);
        }
        if (attempt.npc.boss && !bossesDowned.Contains(attempt.npc.type))
        {
            InGameLog.Write($"Boss downed: {attempt.npc.type}");
            bossesDowned.Add(attempt.npc.type);
            GeneratePositiveRewardsAndTriggerUi(self);
            GenerateCursesAndTriggerUI(self);
        }

        orig(self, ref attempt, externalKillingBlowSource);

    }

    public void GeneratePositiveRewardsAndTriggerUi(Player self, EffectRarity rarity = EffectRarity.Common)
    {
        var modPlayer = self.GetModPlayer<RoguelikePlayer>();

        if (playerPendingEffects.TryGetValue(modPlayer.PlayerId, out Queue<RewardType> rewardQueue))
        {
            rewardQueue.Enqueue(RewardType.Talent);
            if (!modPlayer.IsCurrentlyChoosing)
            {
                TriggerChoiceUI(GenerateRandomRewards(rewardQueue.Dequeue(), rarity));
            }
        }
        else
        {
            InGameLog.Info($"No player with ID {modPlayer.PlayerId} found");
            TMLLog.Info($"No player with ID {modPlayer.PlayerId} found");
        }

    }

    public void GenerateCursesAndTriggerUI(Player self)
    {
        int effectiveDifficulty;
        if (Main.GameModeInfo.IsJourneyMode)
        {
            effectiveDifficulty =
                (int)MathF.Round(CreativePowerManager.Instance.GetPower<CreativePowers.DifficultySliderPower>().StrengthMultiplierToGiveNPCs);
        }
        else
        {
            effectiveDifficulty = Main.GameMode + 1;
        }
        var modPlayer = self.GetModPlayer<RoguelikePlayer>();
        if (playerPendingEffects.TryGetValue(modPlayer.PlayerId, out Queue<RewardType> reward))
        {

            for (int i = 0; i < effectiveDifficulty; i++)
            {

                reward.Enqueue(RewardType.Curse);
            }
        }
        else
        {
            InGameLog.Info($"No player with ID {modPlayer.PlayerId} found");
            TMLLog.Info($"No player with ID {modPlayer.PlayerId} found");
        }

    }

    List<EffectDefinition> GenerateRandomRewards(RewardType rewardType, EffectRarity rarity = EffectRarity.Common, int count = 5)
    {
        return EffectLibrary.GetRandomEffect(EffectExclusions, rewardType, rarity, count);
    }


    public void TriggerChoiceUI(List<EffectDefinition> effects)
    {
        if (Main.netMode == NetmodeID.SinglePlayer)
        {
            RoguelikePlayer modPlayer = Main.LocalPlayer.GetModPlayer<RoguelikePlayer>();
            modPlayer.IsCurrentlyChoosing = true;
            UiSystem uiSystem = ModContent.GetInstance<UiSystem>();
            uiSystem.SelectionUi.UpdateSelectionValues(effects, 4);
            uiSystem.ShowSelectionUi();
        }


        //else if (Main.netMode == NetmodeID.Server)
        //{
        //    foreach (var p in Main.ActivePlayers)
        //    {
        //        ModPacket packet = Mod.GetPacket();
        //        packet.Write((byte)NetMessageType.TriggerChoice);
        //        packet.Write((byte)p.whoAmI);
        //        packet.Send(p.whoAmI);
        //    }
        //}

    }
}