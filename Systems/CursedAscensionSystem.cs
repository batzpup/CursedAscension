using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CursedAscension;

public class CursedAscensionSystem : ModSystem
{
    // Enables the FPS overlay and the world_debug_*.json dump in Documents
    public static readonly bool IsDebug = false;
    public static Dictionary<RogueLikeEffectType, WorldEffect> WorldEffects = new();
    readonly Dictionary<Guid, PlayerProgress> playerProgress = new();
    int worldCurseTurn = 0;
    bool wasEmpressEnraged = false;
    bool needsSync = false;
    bool wasHardmode = false;
    bool wasBlackedOut = false;
    int requestCooldown = 0;
    HashSet<int> bossesDowned = new();
    readonly Dictionary<RogueLikeEffectType, EffectRarity> guaranteedRarities = new() {
        [RogueLikeEffectType.GuaranteeEpic] = EffectRarity.Epic,
        [RogueLikeEffectType.OopsAllLegendaries] = EffectRarity.Legendary
    };
    const string worldEffectTagName = "WorldEffects";
    const string awardedPlayersTagName = "AwardedPlayers";
    const string bossesDownedTagName = "BossesDowned";

    const string pendingRewardsTagName = "PendingRewards";

    const string bossIdTagName = "BossId";
    const string bossNameTagName = "BossName";
    const string rewardsTagName = "Rewards";
    const string pendingListTagName = "Pending";
    const string minRarityTagName = "MinRarity";
    const string offerTagName = "Offer";
    const string rerollsTagName = "Rerolls";
    const string bansTagName = "Bans";
    const string hardmodeBansGrantedTagName = "HardmodeBansGranted";
    const string bannedEffectsTagName = "BannedEffects";
    const string cursesToSkipTagName = "CursesToSkip";
    const string playerTagName = "Player";
    const string playersTagName = "Players";
    const string rewardedBossesTagName = "RewardedBosses";
    const string rewardedEventsTagName = "RewardedEvents";
    const string specialTagName = "Special";
    const string isGuaranteedTagName = "IsGuaranteed";
    const string groundMountTagName = "GroundMount";
    const string flyingMountTagName = "FlyingMount";
    const string permanentBuffsTagName = "PermanentBuffs";
    const string worldCurseTurnTagName = "WorldCurseTurn";
    const string wasEmpressEnragedTagName = "WasEmpressEnraged";
    const string hasWorldEffectsTagName = "HasWorldEffects";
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


    // World state must be cleared here and not in SaveWorldData, as autosave runs while the world is still being played
    public override void ClearWorld()
    {
        WorldEffects.Clear();
        playerProgress.Clear();
        bossesDowned.Clear();
        worldCurseTurn = 0;
        wasEmpressEnraged = false;
        wasHardmode = false;
    }

    public override void OnWorldUnload()
    {
        ClearWorld();
    }

    public override void PostUpdateWorld()
    {
        if (!Main.hardMode)
        {
            return;
        }
        foreach (RoguelikePlayer modPlayer in GetPlayers())
        {
            PlayerProgress progress = playerProgress[modPlayer.PlayerId];
            if (!progress.HasHardmodeBans)
            {
                progress.HasHardmodeBans = true;
                progress.Bans += CAConfigData.HardmodeBans;
                Sync();
            }
        }
        if (!wasHardmode)
        {
            wasHardmode = true;
            ModContent.GetInstance<SideObjectiveSystem>().FillObjectives();
            Sync();
        }
    }

    public override void PostUpdateEverything()
    {
        if (Network.IsServer)
        {
            if (needsSync)
            {
                needsSync = false;
                NetMessage.SendData(MessageID.WorldData);
            }
            return;
        }
        if (requestCooldown > 0)
        {
            requestCooldown--;
        }
        bool isBlackedOut = Main.LocalPlayer.HasEffect(RogueLikeEffectType.StopMinimapDiscovery);
        if (isBlackedOut)
        {
            Main.clearMap = true;
            Main.updateMap = false;
        }
        else if (wasBlackedOut)
        {
            // Redraws the map that was cleared during the blackout
            Main.refreshMap = true;
            Main.updateMap = true;
        }
        wasBlackedOut = isBlackedOut;
    }

    public void Sync()
    {
        needsSync = true;
    }

    public override void NetSend(BinaryWriter writer)
    {
        WriteEffects(writer, WorldEffects);
        WriteBosses(writer, bossesDowned);
        writer.Write(playerProgress.Count);
        foreach (var (playerId, progress) in playerProgress)
        {
            writer.Write(playerId.ToByteArray());
            WriteEffects(writer, progress.Effects);
            writer.Write((byte)progress.BannedEffects.Count);
            foreach (RogueLikeEffectType effect in progress.BannedEffects)
            {
                writer.Write((byte)effect);
            }
            writer.Write((short)progress.GroundMount);
            writer.Write((short)progress.FlyingMount);
            writer.Write((byte)progress.PermanentBuffs.Count);
            foreach (int buff in progress.PermanentBuffs)
            {
                writer.Write((short)buff);
            }
            writer.Write(progress.Rerolls);
            writer.Write(progress.Bans);
            writer.Write(progress.Pending.Count);
            foreach (PendingReward reward in progress.Pending)
            {
                writer.Write((byte)reward.RewardType);
                writer.Write((byte)reward.MinRarity);
                writer.Write(reward.HasWorldEffects);
                writer.Write(reward.IsDeferred);
                writer.Write((byte)reward.Offer.Count);
                foreach (EffectDefinition effect in reward.Offer)
                {
                    writer.Write((byte)effect.EffectType);
                }
            }
        }
        List<RoguelikePlayer> players = GetPlayers();
        writer.Write((byte)players.Count);
        foreach (RoguelikePlayer modPlayer in players)
        {
            writer.Write((byte)modPlayer.Player.whoAmI);
            writer.Write(modPlayer.PlayerId.ToByteArray());
        }
    }

    public override void NetReceive(BinaryReader reader)
    {
        ReadEffects(reader, WorldEffects);
        ReadBosses(reader, bossesDowned);
        playerProgress.Clear();
        int progressCount = reader.ReadInt32();
        for (int i = 0; i < progressCount; i++)
        {
            PlayerProgress progress = new();
            playerProgress.Add(new Guid(reader.ReadBytes(16)), progress);
            ReadEffects(reader, progress.Effects);
            int bannedCount = reader.ReadByte();
            for (int j = 0; j < bannedCount; j++)
            {
                progress.BannedEffects.Add((RogueLikeEffectType)reader.ReadByte());
            }
            progress.GroundMount = reader.ReadInt16();
            progress.FlyingMount = reader.ReadInt16();
            int buffCount = reader.ReadByte();
            for (int j = 0; j < buffCount; j++)
            {
                progress.PermanentBuffs.Add(reader.ReadInt16());
            }
            progress.Rerolls = reader.ReadInt32();
            progress.Bans = reader.ReadInt32();
            int pendingCount = reader.ReadInt32();
            for (int j = 0; j < pendingCount; j++)
            {
                PendingReward reward = new PendingReward((RewardType)reader.ReadByte(), (EffectRarity)reader.ReadByte(), reader.ReadBoolean()) {
                    IsDeferred = reader.ReadBoolean()
                };
                int offerCount = reader.ReadByte();
                for (int k = 0; k < offerCount; k++)
                {
                    reward.Offer.Add(EffectLibrary.AllEffects[(RogueLikeEffectType)reader.ReadByte()]);
                }
                progress.Pending.Add(reward);
            }
        }
        int playerCount = reader.ReadByte();
        for (int i = 0; i < playerCount; i++)
        {
            Main.player[reader.ReadByte()].GetModPlayer<RoguelikePlayer>().PlayerId = new Guid(reader.ReadBytes(16));
        }
    }

    static void WriteEffects(BinaryWriter writer, Dictionary<RogueLikeEffectType, WorldEffect> effects)
    {
        writer.Write((byte)effects.Count);
        foreach (var (type, effect) in effects)
        {
            writer.Write((byte)type);
            writer.Write(effect.Count);
        }
    }

    static void ReadEffects(BinaryReader reader, Dictionary<RogueLikeEffectType, WorldEffect> effects)
    {
        effects.Clear();
        int count = reader.ReadByte();
        for (int i = 0; i < count; i++)
        {
            RogueLikeEffectType type = (RogueLikeEffectType)reader.ReadByte();
            effects.Add(type, new WorldEffect(EffectLibrary.AllEffects[type], reader.ReadInt32()));
        }
    }

    static void WriteBosses(BinaryWriter writer, HashSet<int> bosses)
    {
        writer.Write(bosses.Count);
        foreach (int bossId in bosses)
        {
            writer.Write(bossId);
        }
    }

    static void ReadBosses(BinaryReader reader, HashSet<int> bosses)
    {
        bosses.Clear();
        int count = reader.ReadInt32();
        for (int i = 0; i < count; i++)
        {
            bosses.Add(reader.ReadInt32());
        }
    }


    public override void SaveWorldData(TagCompound tag)
    {
        base.SaveWorldData(tag);
        tag[worldEffectTagName] = SaveEffects(WorldEffects);
        tag[bossesDownedTagName] = bossesDowned.Select(bossId => new TagCompound() {
            [bossNameTagName] = NPCID.Search.GetName(bossId)
        }).ToList();
        tag[worldCurseTurnTagName] = worldCurseTurn;
        tag[wasEmpressEnragedTagName] = wasEmpressEnraged;
        tag[playersTagName] = playerProgress.Select(kvp => new TagCompound() {
            [playerTagName] = kvp.Key.ToString(),
            [worldEffectTagName] = SaveEffects(kvp.Value.Effects),
            [rewardedBossesTagName] = kvp.Value.RewardedBosses.Select(bossId => NPCID.Search.GetName(bossId)).ToList(),
            [rewardedEventsTagName] = kvp.Value.RewardedEvents.Select(reward => reward.ToString()).ToList(),
            [bannedEffectsTagName] = kvp.Value.BannedEffects.Select(effect => effect.ToString()).ToList(),
            [rerollsTagName] = kvp.Value.Rerolls,
            [bansTagName] = kvp.Value.Bans,
            [cursesToSkipTagName] = kvp.Value.CursesToSkip,
            [hardmodeBansGrantedTagName] = kvp.Value.HasHardmodeBans,
            [groundMountTagName] = kvp.Value.GroundMount,
            [flyingMountTagName] = kvp.Value.FlyingMount,
            [permanentBuffsTagName] = kvp.Value.PermanentBuffs.ToList(),
            [pendingListTagName] = kvp.Value.Pending.Select(reward => new TagCompound() {
                [effectTypeTagName] = reward.RewardType.ToString(),
                [minRarityTagName] = reward.MinRarity.ToString(),
                [isGuaranteedTagName] = reward.IsGuaranteed,
                [hasWorldEffectsTagName] = reward.HasWorldEffects,
                [specialTagName] = reward.Special?.EffectType.ToString() ?? "",
                [offerTagName] = reward.Offer.Select(effect => effect.EffectType.ToString()).ToList()
            }).ToList()
        }).ToList();
        TMLLog.Info("World Saved");

        if (IsDebug)
        {
            string myDocs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string path = Path.Combine(myDocs, $"world_debug_{Main.worldName}.json");
            File.WriteAllText(path, tag.ToString());
        }
    }

    static List<TagCompound> SaveEffects(Dictionary<RogueLikeEffectType, WorldEffect> effects)
    {
        return effects.Select(kvp => new TagCompound() {
            [effectTypeTagName] = kvp.Key.ToString(),
            [effectCountTagName] = kvp.Value.Count
        }).ToList();
    }

    static void LoadEffects(TagCompound tag, Dictionary<RogueLikeEffectType, WorldEffect> effects)
    {
        foreach (var effectTag in tag.GetList<TagCompound>(worldEffectTagName))
        {
            if (Enum.TryParse(effectTag.GetString(effectTypeTagName), out RogueLikeEffectType type))
            {
                effects[type] = new WorldEffect(EffectLibrary.AllEffects[type], effectTag.GetInt(effectCountTagName));
            }
        }
    }

    static void HideOffer(int toClient = -1)
    {
        if (Network.IsServer)
        {
            Network.CreatePacket(NetMessageType.HideOffer).Send(toClient);
        }
        else
        {
            ModContent.GetInstance<UiSystem>().HideSelectionUI();
        }
    }

    public void ResetPlayer(Player player)
    {
        RoguelikePlayer modPlayer = player.GetModPlayer<RoguelikePlayer>();
        HideOffer(player.whoAmI);
        playerProgress.Remove(modPlayer.PlayerId);
        Network.Say($"{player.name} reset their talents and curses", Color.Yellow);
        HandleNewPlayer(modPlayer);
    }

    public void ResetProgress()
    {
        HideOffer();
        List<RoguelikePlayer> players = GetPlayers();
        ClearWorld();
        ModContent.GetInstance<SideObjectiveSystem>().ClearWorld();
        ModContent.GetInstance<EventRewardSystem>().ClearWorld();
        Network.Say("CursedAscension world data cleared!", Color.Yellow);
        foreach (RoguelikePlayer player in players)
        {
            HandleNewPlayer(player);
        }
    }

    public void HandleNewPlayer(RoguelikePlayer player)
    {
        player.IsCurrentlyChoosing = false;
        if (!playerProgress.ContainsKey(player.PlayerId))
        {
            playerProgress.Add(player.PlayerId, new PlayerProgress());
            QueueTalent(player.Player);
        }
        UpdateRandomPicks(player.Player);
        CatchUp(player.Player, playerProgress[player.PlayerId]);
        ModContent.GetInstance<EventRewardSystem>().CatchUp(player.Player, playerProgress[player.PlayerId]);
        ModContent.GetInstance<SideObjectiveSystem>().FillObjectives();
        Sync();
        AnnounceRewards(player);
    }

    public bool TryGetProgress(Player player, out PlayerProgress progress)
    {
        return playerProgress.TryGetValue(player.GetModPlayer<RoguelikePlayer>().PlayerId, out progress);
    }

    List<RoguelikePlayer> GetPlayers()
    {
        List<RoguelikePlayer> players = new();
        foreach (Player player in Main.ActivePlayers)
        {
            RoguelikePlayer modPlayer = player.GetModPlayer<RoguelikePlayer>();
            if (playerProgress.ContainsKey(modPlayer.PlayerId))
            {
                players.Add(modPlayer);
            }
        }
        return players;
    }

    public override void LoadWorldData(TagCompound tag)
    {
        base.LoadWorldData(tag);
        WorldEffects.Clear();
        LoadEffects(tag, WorldEffects);
        foreach (var bossTag in tag.GetList<TagCompound>(bossesDownedTagName))
        {
            if (NPCID.Search.TryGetId(bossTag.GetString(bossNameTagName), out int bossId))
            {
                bossesDowned.Add(BossInfo.GetId(bossId));
            }
            else if (bossTag.ContainsKey(bossIdTagName))
            {
                bossesDowned.Add(BossInfo.GetId(bossTag.GetAsInt(bossIdTagName)));
            }
        }
        worldCurseTurn = tag.GetInt(worldCurseTurnTagName);
        wasEmpressEnraged = tag.GetBool(wasEmpressEnragedTagName);
        foreach (var playerTag in tag.GetList<TagCompound>(playersTagName))
        {
            if (Guid.TryParse(playerTag.GetString(playerTagName), out Guid playerId))
            {
                playerProgress[playerId] = LoadProgress(playerTag);
            }
        }
        foreach (var awardTag in tag.GetList<TagCompound>(awardedPlayersTagName))
        {
            if (Guid.TryParse(awardTag.GetString(playerTagName), out Guid playerId))
            {
                PlayerProgress progress = LoadProgress(tag);
                progress.Effects.Clear();
                progress.RewardedBosses.UnionWith(bossesDowned);
                foreach (var pendingTag in tag.GetList<TagCompound>(pendingRewardsTagName).Where(t => t.GetString(playerTagName) == playerId.ToString()))
                {
                    progress.Pending.AddRange(LoadPendingRewards(pendingTag));
                }
                playerProgress[playerId] = progress;
            }
        }
        TMLLog.Info("Load world finished");
    }

    static PlayerProgress LoadProgress(TagCompound tag)
    {
        PlayerProgress progress = new() {
            Rerolls = tag.TryGet(rerollsTagName, out int rerolls) ? rerolls : CAConfigData.StartingRerolls,
            Bans = tag.TryGet(bansTagName, out int bans) ? bans : CAConfigData.StartingBans,
            CursesToSkip = tag.GetInt(cursesToSkipTagName),
            HasHardmodeBans = tag.GetBool(hardmodeBansGrantedTagName),
            GroundMount = tag.TryGet(groundMountTagName, out int groundMount) ? groundMount : MountID.None,
            FlyingMount = tag.TryGet(flyingMountTagName, out int flyingMount) ? flyingMount : MountID.None
        };
        LoadEffects(tag, progress.Effects);
        progress.BannedEffects.UnionWith(ParseEffects(tag.GetList<string>(bannedEffectsTagName)).Select(effect => effect.EffectType));
        progress.RewardedEvents.UnionWith(ParseEffects(tag.GetList<string>(rewardedEventsTagName)).Select(effect => effect.EffectType));
        progress.Pending.AddRange(LoadPendingRewards(tag));
        progress.PermanentBuffs.AddRange(tag.GetList<int>(permanentBuffsTagName));
        foreach (string name in tag.GetList<string>(rewardedBossesTagName))
        {
            if (NPCID.Search.TryGetId(name, out int bossId))
            {
                progress.RewardedBosses.Add(BossInfo.GetId(bossId));
            }
        }
        return progress;
    }

    static List<PendingReward> LoadPendingRewards(TagCompound tag)
    {
        // Older saves only stored the reward types
        List<PendingReward> pending = tag.GetList<int>(rewardsTagName).Select(reward => new PendingReward((RewardType)reward)).ToList();
        foreach (var rewardTag in tag.GetList<TagCompound>(pendingListTagName))
        {
            if (Enum.TryParse(rewardTag.GetString(effectTypeTagName), out RewardType rewardType))
            {
                Enum.TryParse(rewardTag.GetString(minRarityTagName), out EffectRarity minRarity);
                bool hasWorldEffects = !rewardTag.ContainsKey(hasWorldEffectsTagName) || rewardTag.GetBool(hasWorldEffectsTagName);
                EffectDefinition special = ParseEffects(new[] { rewardTag.GetString(specialTagName) }).FirstOrDefault();
                pending.Add(new PendingReward(rewardType, minRarity, hasWorldEffects, special) {
                    Offer = ParseEffects(rewardTag.GetList<string>(offerTagName)),
                    IsGuaranteed = rewardTag.GetBool(isGuaranteedTagName)
                });
            }
        }
        return pending;
    }

    static List<EffectDefinition> ParseEffects(IEnumerable<string> names)
    {
        List<EffectDefinition> effects = new();
        foreach (string name in names)
        {
            if (Enum.TryParse(name, out RogueLikeEffectType type) && EffectLibrary.AllEffects.TryGetValue(type, out EffectDefinition effect))
            {
                effects.Add(effect);
            }
        }
        return effects;
    }

    Dictionary<RogueLikeEffectType, WorldEffect> GetEffects(EffectDefinition effect, Player player)
    {
        return effect.Scope == EffectScope.Personal && TryGetProgress(player, out PlayerProgress progress) ? progress.Effects : WorldEffects;
    }

    public void AddEffect(EffectDefinition definition, Player player = null)
    {
        if (player != null && TryUseInstantEffect(definition.EffectType, player))
        {
            return;
        }
        Dictionary<RogueLikeEffectType, WorldEffect> effects = GetEffects(definition, player);
        if (!effects.TryGetValue(definition.EffectType, out WorldEffect effect))
        {
            effect = new WorldEffect(definition, 0);
            effects.Add(definition.EffectType, effect);
        }
        if (effect.IsMaxed)
        {
            return;
        }
        effect.Count++;
        Sync();
        InGameLog.Debug($"{definition.EffectType} now has {effect.Count} stacks");
        if (player != null)
        {
            UpdateRandomPicks(player);
        }
    }

    bool TryUseInstantEffect(RogueLikeEffectType type, Player player)
    {
        switch (type)
        {
            case RogueLikeEffectType.GainMoney:
                GiveCoins(player, Main.rand.Next(CAConfigData.FlatMoneyMin, Math.Max(CAConfigData.FlatMoneyMin, CAConfigData.FlatMoneyMax) + 1));
                return true;
            case RogueLikeEffectType.ThreeCommons:
                GiveRandomTalents(player, 3, EffectRarity.Common);
                return true;
            case RogueLikeEffectType.RandomOfEachNonlegendary:
                GiveRandomTalents(player, 2, EffectRarity.Common, EffectRarity.Uncommon, EffectRarity.Rare, EffectRarity.Epic);
                return true;
            default:
                return false;
        }
    }

    static void GiveCoins(Player player, int copper)
    {
        int[] coins = Utils.CoinsSplit(copper);
        for (int i = 0; i < coins.Length; i++)
        {
            if (coins[i] > 0)
            {
                player.QuickSpawnItem(player.GetSource_FromThis(), ItemID.CopperCoin + i, coins[i]);
            }
        }
        Network.SayTo(player, $"You gained {CAConfigData.GetCoinText(copper)}", Color.Gold);
    }

    void GiveRandomTalents(Player player, int countPerRarity, params EffectRarity[] rarities)
    {
        List<EffectDefinition> talents = new();
        foreach (EffectRarity rarity in rarities)
        {
            for (int i = 0; i < countPerRarity; i++)
            {
                EffectDefinition talent = EffectLibrary.GetRandomTalent(rarity, effect => IsAvailable(player, effect), Main.rand);
                if (talent != null)
                {
                    talents.Add(talent);
                    AddEffect(talent, player);
                }
            }
        }
        Network.SayTo(player, $"You gained {string.Join(", ", talents.Select(talent => EffectLibrary.EffectNames[talent.EffectType].Trim()))}", Color.Gold);
    }

    void UpdateRandomPicks(Player player)
    {
        if (!TryGetProgress(player, out PlayerProgress progress))
        {
            return;
        }
        int groundMount = progress.GroundMount;
        int flyingMount = progress.FlyingMount;
        int buffCount = progress.PermanentBuffs.Count;
        progress.GroundMount = RandomPicks.PickMount(player, RogueLikeEffectType.GroundMount, groundMount, RandomPicks.GroundMounts);
        progress.FlyingMount = RandomPicks.PickMount(player, RogueLikeEffectType.FlyingMount, flyingMount, RandomPicks.FlyingMounts);
        RandomPicks.PickBuffs(player, progress.PermanentBuffs);
        if (progress.GroundMount != groundMount && progress.GroundMount != MountID.None)
        {
            Network.SayTo(player, $"Your ground mount is {RandomPicks.GetMountName(progress.GroundMount)}", Color.Gold);
        }
        if (progress.FlyingMount != flyingMount && progress.FlyingMount != MountID.None)
        {
            Network.SayTo(player, $"Your flying mount is {RandomPicks.GetMountName(progress.FlyingMount)}", Color.Gold);
        }
        foreach (int buff in progress.PermanentBuffs.Skip(buffCount))
        {
            Network.SayTo(player, $"You permanently gained {Lang.GetBuffName(buff)}", Color.Gold);
        }
    }

    void UseGuarantee(Player player, PendingReward reward)
    {
        if (reward.RewardType != RewardType.Talent || reward.IsGuaranteed || reward.Offer.Count > 0)
        {
            return;
        }
        foreach (var (type, rarity) in guaranteedRarities)
        {
            if (rarity >= reward.MinRarity && player.HasEffect(type))
            {
                reward.MinRarity = rarity;
                reward.IsGuaranteed = true;
                RemoveEffect(EffectLibrary.AllEffects[type], player);
                return;
            }
        }
    }

    public void RemoveEffect(EffectDefinition definition, Player player)
    {
        Dictionary<RogueLikeEffectType, WorldEffect> effects = GetEffects(definition, player);
        if (!effects.ContainsKey(definition.EffectType))
        {
            effects = WorldEffects;
        }
        if (effects.TryGetValue(definition.EffectType, out WorldEffect effect) && --effect.Count <= 0)
        {
            effects.Remove(definition.EffectType);
        }
        UpdateRandomPicks(player);
        Sync();
    }

    public void OnEffectChosen(Player player, EffectDefinition chosenEffect)
    {
        RoguelikePlayer modPlayer = player.GetModPlayer<RoguelikePlayer>();
        if (Network.IsClient)
        {
            modPlayer.IsCurrentlyChoosing = false;
            SendRequest(NetMessageType.ChooseEffect, chosenEffect);
            return;
        }
        if (!TryGetCurrentReward(player, out PlayerProgress progress, out PendingReward reward))
        {
            return;
        }
        if (reward.Offer.Contains(chosenEffect) && IsAvailable(player, chosenEffect))
        {
            AddEffect(chosenEffect, player);
            if (chosenEffect.Rarity == EffectRarity.Plague)
            {
                progress.CursesToSkip++;
            }
            if (chosenEffect.Scope == EffectScope.World && Network.IsServer)
            {
                Network.Say($"{player.name} chose {EffectLibrary.EffectNames[chosenEffect.EffectType]} for everyone", Color.Gold);
            }
            // The reward stays queued until it is chosen, so that quitting mid choice doesn't lose it
            progress.Pending.RemoveAt(0);
        }
        modPlayer.IsCurrentlyChoosing = false;
        ShowNextPendingChoice(modPlayer, reward.RewardType == RewardType.Curse);
    }

    public void ChooseCheat(Player player, EffectDefinition effect)
    {
        if (!ModContent.GetInstance<CAModConfigServer>().EnableCheatCommands)
        {
            return;
        }
        if (Network.IsClient)
        {
            SendRequest(NetMessageType.ChooseCheat, effect);
            return;
        }
        string name = EffectLibrary.EffectNames[effect.EffectType].Trim();
        if (player.TryGetEffect(effect.EffectType, out WorldEffect owned) && owned.IsMaxed)
        {
            Network.SayTo(player, $"You can't have more of {name}", Color.Yellow);
            return;
        }
        AddEffect(effect, player);
        Network.SayTo(player, $"Added {name}", Color.LightGreen);
    }

    public void DeferRewards(Player player)
    {
        if (requestCooldown > 0 || !TryGetCurrentReward(player, out PlayerProgress progress, out PendingReward current) || current.RewardType == RewardType.Curse)
        {
            return;
        }
        player.GetModPlayer<RoguelikePlayer>().IsCurrentlyChoosing = false;
        // Curses can't wait, so they move ahead of the talents
        List<PendingReward> rewards = progress.Pending.OrderByDescending(reward => reward.RewardType == RewardType.Curse).ToList();
        progress.Pending.Clear();
        progress.Pending.AddRange(rewards);
        foreach (PendingReward reward in rewards)
        {
            reward.IsDeferred = reward.RewardType == RewardType.Talent;
        }
        if (Network.IsServer)
        {
            Sync();
            return;
        }
        ModContent.GetInstance<UiSystem>().HideSelectionUI();
        if (Network.IsClient)
        {
            SendRequest(NetMessageType.DeferRewards);
        }
    }

    void SendRequest(NetMessageType type, EffectDefinition effect = null)
    {
        requestCooldown = 60;
        ModPacket packet = Network.CreatePacket(type);
        if (effect != null)
        {
            packet.Write((byte)effect.EffectType);
        }
        packet.Send();
    }

    public int GetPendingCount(RoguelikePlayer modPlayer)
    {
        return TryGetProgress(modPlayer.Player, out PlayerProgress progress) ? progress.Pending.Count : 0;
    }

    bool OwesCurse(RoguelikePlayer modPlayer)
    {
        return GetPendingCount(modPlayer) > 0 && playerProgress[modPlayer.PlayerId].Pending[0].RewardType == RewardType.Curse;
    }

    static bool CanOpenRewards(Player player)
    {
        if (player.dead)
        {
            return false;
        }
        return GetActiveBossIds().Count == 0;
    }

    public static HashSet<int> GetActiveBossIds()
    {
        HashSet<int> bossIds = new();
        foreach (NPC npc in Main.ActiveNPCs)
        {
            bool isSegment = npc.realLife != -1 && npc.realLife != npc.whoAmI;
            if ((npc.boss || npc.type == NPCID.EaterofWorldsHead) && !isSegment)
            {
                bossIds.Add(BossInfo.GetId(npc.type));
            }
        }
        return bossIds;
    }

    public bool IsBossDowned(int bossId)
    {
        return bossesDowned.Contains(bossId);
    }

    void CatchUp(Player player, PlayerProgress progress)
    {
        HashSet<int> untracked = BossInfo.All.Where(boss => boss.IsAvailable() && boss.IsDowned() && !IsBossDowned(boss.Id)).Select(boss => boss.Id).ToHashSet();
        bossesDowned.UnionWith(untracked);
        foreach (int bossId in bossesDowned)
        {
            if (progress.RewardedBosses.Add(bossId) && CAConfigData.CatchUpRewards)
            {
                QueueTalent(player, GetBossRarity(bossId), GetBossReward(bossId));
                QueueCurses(player, untracked.Contains(bossId));
            }
        }
    }

    bool TryOpenRewards(RoguelikePlayer modPlayer)
    {
        if ((modPlayer.IsCurrentlyChoosing && !Network.IsServer) || GetPendingCount(modPlayer) == 0)
        {
            return true;
        }
        if (!CanOpenRewards(modPlayer.Player))
        {
            return false;
        }
        if (Network.IsClient)
        {
            if (requestCooldown == 0)
            {
                SendRequest(NetMessageType.OpenRewards);
            }
            return true;
        }
        ShowNextPendingChoice(modPlayer);
        return true;
    }

    public void OpenRewards(Player player)
    {
        if (!TryOpenRewards(player.GetModPlayer<RoguelikePlayer>()))
        {
            Network.SayTo(player, "You can't choose rewards while dead or fighting a boss", Color.Yellow);
        }
    }

    public void UpdateAutoOpen(RoguelikePlayer modPlayer)
    {
        bool hasNewReward = TryGetProgress(modPlayer.Player, out PlayerProgress progress) && progress.Pending.Exists(reward => !reward.IsDeferred);
        if ((hasNewReward && ModContent.GetInstance<CAModConfigClient>().AutoOpenRewards) || OwesCurse(modPlayer))
        {
            TryOpenRewards(modPlayer);
        }
    }

    public void AnnounceRewards(RoguelikePlayer modPlayer)
    {
        if (Network.IsServer)
        {
            NetMessage.SendData(MessageID.WorldData, modPlayer.Player.whoAmI);
            Network.CreatePacket(NetMessageType.RewardsReady).Send(modPlayer.Player.whoAmI);
            return;
        }
        if (GetPendingCount(modPlayer) == 0 || OwesCurse(modPlayer) || ModContent.GetInstance<CAModConfigClient>().AutoOpenRewards)
        {
            return;
        }
        List<string> keys = KeybindSystem.OpenRewardsKeybind.GetAssignedKeys();
        string keyText = keys.Count > 0 ? $"press {keys[0]} or " : "";
        Main.NewText($"Reward ready, {keyText}click the Rewards button to choose", Color.Gold);
    }

    void ShowNextPendingChoice(RoguelikePlayer modPlayer, bool isAfterCurse = false)
    {
        Player player = modPlayer.Player;
        if (!TryGetProgress(player, out PlayerProgress progress))
        {
            return;
        }
        Sync();
        while (progress.Pending.Count > 0)
        {
            PendingReward reward = progress.Pending[0];
            if (isAfterCurse && reward.IsDeferred)
            {
                return;
            }
            isAfterCurse |= reward.RewardType == RewardType.Curse;
            reward.Offer.RemoveAll(effect => !IsAvailable(player, effect));
            if (reward.Offer.Count == 0 && reward.RewardType == RewardType.Curse && progress.CursesToSkip > 0)
            {
                progress.CursesToSkip--;
                progress.Pending.RemoveAt(0);
                Network.SayTo(player, "You are spared from a curse", Color.MediumPurple);
                continue;
            }
            UseGuarantee(player, reward);
            // Kept with the reward, so that leaving the world isn't a free reroll
            reward.Offer.AddRange(RollOffer(player, reward, GetCardCount(player) - reward.Offer.Count, reward.Offer.Select(effect => effect.EffectType)));
            if (reward.Offer.Count == 0)
            {
                progress.Pending.RemoveAt(0);
                Network.SayTo(player, $"There is no {reward.RewardType.ToString().ToLower()} left to choose from", Color.Yellow);
                continue;
            }
            TriggerChoiceUI(modPlayer, reward);
            return;
        }
    }

    List<EffectDefinition> RollOffer(Player player, PendingReward reward, int count, IEnumerable<RogueLikeEffectType> offered = null,
        IEnumerable<RogueLikeEffectType> avoided = null)
    {
        List<RogueLikeEffectType> taken = offered?.ToList() ?? new();
        List<EffectDefinition> offer = new();
        if (count > 0 && reward.Special != null && !taken.Contains(reward.Special.EffectType) && IsAvailable(player, reward.Special))
        {
            offer.Add(reward.Special);
            taken.Add(reward.Special.EffectType);
        }
        offer.AddRange(EffectLibrary.RollOffer(reward.RewardType, reward.MinRarity, count - offer.Count,
            effect => IsAvailable(player, effect) && (reward.HasWorldEffects || effect.Scope == EffectScope.Personal), Main.rand, taken, avoided, !reward.IsGuaranteed));
        return offer;
    }

    bool IsAvailable(Player player, EffectDefinition effect)
    {
        bool isMaxed = player.TryGetEffect(effect.EffectType, out WorldEffect owned) && owned.IsMaxed;
        bool isBanned = TryGetProgress(player, out PlayerProgress progress) && progress.BannedEffects.Contains(effect.EffectType);
        return !isMaxed && !isBanned;
    }

    static int GetCardCount(Player player)
    {
        return CAConfigData.CardsPerOffer + (player.HasEffect(RogueLikeEffectType.ExtraChoice) ? 1 : 0);
    }

    public bool CanBan(Player player, EffectDefinition effect)
    {
        return TryGetProgress(player, out PlayerProgress progress) && progress.Bans > 0
            && EffectLibrary.AllEffects.Values.Any(e => e != effect && e.RewardType == effect.RewardType && e.Scope == EffectScope.Personal
                && e.MaxStacks == EffectDefinition.InfiniteStacks && IsAvailable(player, e));
    }

    bool TryGetCurrentReward(Player player, out PlayerProgress progress, out PendingReward reward)
    {
        reward = null;
        if (TryGetProgress(player, out progress) && player.GetModPlayer<RoguelikePlayer>().IsCurrentlyChoosing && progress.Pending.Count > 0)
        {
            reward = progress.Pending[0];
        }
        return reward != null;
    }

    public void RerollOffer(Player player)
    {
        if (requestCooldown > 0 || !TryGetCurrentReward(player, out PlayerProgress progress, out PendingReward reward) || progress.Rerolls <= 0)
        {
            return;
        }
        if (Network.IsClient)
        {
            SendRequest(NetMessageType.RerollOffer);
            return;
        }
        progress.Rerolls--;
        reward.Offer = RollOffer(player, reward, GetCardCount(player), avoided: reward.Offer.Select(effect => effect.EffectType).ToList());
        TriggerChoiceUI(player.GetModPlayer<RoguelikePlayer>(), reward);
    }

    public void BanEffect(Player player, EffectDefinition effect)
    {
        if (!CanBan(player, effect) || requestCooldown > 0 || !TryGetCurrentReward(player, out PlayerProgress progress, out PendingReward reward))
        {
            return;
        }
        if (Network.IsClient)
        {
            SendRequest(NetMessageType.BanEffect, effect);
            return;
        }
        int index = reward.Offer.IndexOf(effect);
        if (index == -1)
        {
            return;
        }
        List<RogueLikeEffectType> offered = reward.Offer.Select(e => e.EffectType).ToList();
        List<EffectDefinition> replacement = RollOffer(player, reward, 1, offered);
        // Always leave something to pick
        if (replacement.Count == 0 && reward.Offer.Count == 1)
        {
            return;
        }
        progress.Bans--;
        progress.BannedEffects.Add(effect.EffectType);
        reward.Offer.RemoveAt(index);
        reward.Offer.InsertRange(index, replacement);
        TriggerChoiceUI(player.GetModPlayer<RoguelikePlayer>(), reward);
    }

    // Called from the npc's own death and not from the player's killing blow, which misses the Destroyer, Eater of Worlds,
    // Moon Lord and anything that dies to a debuff
    public void OnBossKilled(NPC npc)
    {
        int bossId = BossInfo.GetId(npc.type);
        if (BossInfo.IsEventBoss(bossId) || IsBossDowned(bossId))
        {
            return;
        }
        bossesDowned.Add(bossId);
        if (bossId == NPCID.HallowBoss)
        {
            wasEmpressEnraged = npc.AI_120_HallowBoss_IsGenuinelyEnraged();
        }
        InGameLog.Write($"Boss downed: {bossId}");
        ModContent.GetInstance<SideObjectiveSystem>().OnBossDowned();
        Sync();
        List<RoguelikePlayer> players = GetPlayers().OrderBy(modPlayer => modPlayer.PlayerId).ToList();
        EndBlackouts(players);
        for (int i = 0; i < players.Count; i++)
        {
            Player player = players[i].Player;
            PlayerProgress progress = playerProgress[players[i].PlayerId];
            progress.RewardedBosses.Add(bossId);
            if (player.TryGetEffect(RogueLikeEffectType.ExtraRerolls, out WorldEffect extraRerolls))
            {
                progress.Rerolls += extraRerolls.Count * CAConfigData.ExtraRerollAmount;
            }
            QueueTalent(player, GetBossRarity(bossId), GetBossReward(bossId));
            if (players[i].WonChallenges.Contains(bossId))
            {
                QueueTalent(player, GetBossRarity(bossId));
                Network.SayTo(player, "Challenge complete, you earned an extra talent", Color.LightGreen);
            }
            QueueCurses(player, i == worldCurseTurn % players.Count);
            AnnounceRewards(players[i]);
        }
        worldCurseTurn++;
    }

    void EndBlackouts(List<RoguelikePlayer> players)
    {
        foreach (RoguelikePlayer modPlayer in players)
        {
            if (playerProgress[modPlayer.PlayerId].Effects.ContainsKey(RogueLikeEffectType.StopMinimapDiscovery))
            {
                Network.SayTo(modPlayer.Player, "Your blackout is over, your map is back", Color.LightGreen);
            }
        }
        foreach (PlayerProgress progress in playerProgress.Values)
        {
            progress.Effects.Remove(RogueLikeEffectType.StopMinimapDiscovery);
        }
        Sync();
    }

    EffectDefinition GetBossReward(int bossId)
    {
        if (bossId == NPCID.HallowBoss && wasEmpressEnraged)
        {
            return EffectLibrary.EmpressReward;
        }
        return BossInfo.Find(bossId)?.Reward;
    }

    // The lowest rarity a boss can reward, each card can still upgrade from there
    static EffectRarity GetBossRarity(int bossId)
    {
        BossInfo boss = BossInfo.Find(bossId);
        if (boss != null)
        {
            return boss.Rarity;
        }
        // Bosses from other mods go by how far the world has progressed
        if (NPC.downedMoonlord)
        {
            return EffectRarity.Epic;
        }
        if (NPC.downedMechBossAny)
        {
            return EffectRarity.Rare;
        }
        return Main.hardMode ? EffectRarity.Uncommon : EffectRarity.Common;
    }

    public void GrantTalents()
    {
        foreach (RoguelikePlayer modPlayer in GetPlayers())
        {
            QueueTalent(modPlayer.Player);
            AnnounceRewards(modPlayer);
        }
    }

    public void GrantEventTalents(EffectDefinition special, EffectRarity minRarity)
    {
        foreach (RoguelikePlayer modPlayer in GetPlayers())
        {
            playerProgress[modPlayer.PlayerId].RewardedEvents.Add(special.EffectType);
            QueueTalent(modPlayer.Player, minRarity, special);
            AnnounceRewards(modPlayer);
        }
    }

    public void QueueTalent(Player player, EffectRarity minRarity = EffectRarity.Common, EffectDefinition special = null)
    {
        if (TryGetProgress(player, out PlayerProgress progress))
        {
            progress.Pending.Add(new PendingReward(RewardType.Talent, minRarity, special: special));
            Sync();
        }
    }

    static int GetCurseCount()
    {
        if (CAConfigData.CursesPerBoss >= 0)
        {
            return CAConfigData.CursesPerBoss;
        }
        if (Main.GameModeInfo.IsJourneyMode)
        {
            return (int)MathF.Round(CreativePowerManager.Instance.GetPower<CreativePowers.DifficultySliderPower>().StrengthMultiplierToGiveNPCs);
        }
        return Main.GameMode + 1;
    }

    public void QueueCurses(Player player, bool isWorldTurn = true)
    {
        if (TryGetProgress(player, out PlayerProgress progress))
        {
            bool hasWorldEffects = isWorldTurn || !CAConfigData.WorldCurseTurns;
            int count = GetCurseCount();
            for (int i = 0; i < count; i++)
            {
                progress.Pending.Add(new PendingReward(RewardType.Curse, hasWorldEffects: hasWorldEffects));
            }
            Sync();
        }
    }

    public void ShowOffer(RoguelikePlayer modPlayer)
    {
        requestCooldown = 0;
        if (GetPendingCount(modPlayer) > 0)
        {
            TriggerChoiceUI(modPlayer, playerProgress[modPlayer.PlayerId].Pending[0]);
        }
    }

    void TriggerChoiceUI(RoguelikePlayer modPlayer, PendingReward reward)
    {
        modPlayer.IsCurrentlyChoosing = true;
        if (Network.IsServer)
        {
            NetMessage.SendData(MessageID.WorldData, modPlayer.Player.whoAmI);
            Network.CreatePacket(NetMessageType.ShowOffer).Send(modPlayer.Player.whoAmI);
            Sync();
            return;
        }
        UiSystem uiSystem = ModContent.GetInstance<UiSystem>();
        uiSystem.SelectionUi.UpdateSelectionValues(reward, playerProgress[modPlayer.PlayerId]);
        uiSystem.ShowSelectionUi();
    }
}
