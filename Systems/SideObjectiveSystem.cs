using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CursedAscension;

public class SideObjectiveSystem : ModSystem
{
    public readonly List<SideObjective> Objectives = new();
    const string objectivesTagName = "SideObjectives";
    const string typeTagName = "Type";
    const string targetTagName = "Target";
    const string amountTagName = "Amount";
    const string progressTagName = "Progress";

    int bossesPending = 0;

    public override void ClearWorld()
    {
        Objectives.Clear();
        PlacedTiles.Clear();
        bossesPending = 0;
    }

    public override void PostUpdateWorld()
    {
        if (bossesPending > 0)
        {
            Objectives.RemoveAll(o => o.IsComplete);
            FillObjectives(Objectives.Count + bossesPending * CAConfigData.ObjectivesPerBoss);
            bossesPending = 0;
            ModContent.GetInstance<CursedAscensionSystem>().Sync();
        }
    }

    public IEnumerable<(string key, string text)> GetLines()
    {
        return Objectives.Where(o => !o.IsComplete).Select(o => (o.Type.GetText(o.Target), o.ToString()));
    }

    public void OnBossDowned()
    {
        bossesPending++;
    }

    public void FillObjectives()
    {
        FillObjectives(Math.Max(Objectives.Count, CAConfigData.ObjectivesPerBoss));
    }

    public void AddObjective()
    {
        FillObjectives(Objectives.Count + 1);
    }

    public void AddObjective(ObjectiveType type)
    {
        List<int> targets = type.GetTargets().Except(Objectives.Where(o => o.Type == type).Select(o => o.Target)).ToList();
        if (targets.Count > 0)
        {
            Objectives.Add(CreateObjective(type, Main.rand.Next(targets)));
        }
    }

    static SideObjective CreateObjective(ObjectiveType type, int target)
    {
        float amount = type.GetAmount(target);
        if (type.ScalesWithPlayers)
        {
            int extraPlayers = Math.Max(0, Main.player.Take(Main.maxPlayers).Count(player => player.active) - 1);
            amount *= 1f + CAConfigData.ObjectiveAmountPerPlayer * extraPlayers;
        }
        return new SideObjective(type, target, (int)MathF.Round(amount, MidpointRounding.AwayFromZero));
    }

    void FillObjectives(int count)
    {
        Dictionary<ObjectiveType, List<int>> targets = ObjectiveType.All.ToDictionary(type => type, type => type.GetTargets().Distinct().ToList());
        Objectives.RemoveAll(o => !o.IsComplete && !targets[o.Type].Contains(o.Target));
        foreach (SideObjective objective in Objectives)
        {
            targets[objective.Type].Remove(objective.Target);
        }
        List<ObjectiveType> types = new();
        while (Objectives.Count < count)
        {
            if (types.Count == 0)
            {
                types.AddRange(ObjectiveType.All.Where(type => targets[type].Count > 0));
            }
            if (types.Count == 0)
            {
                return;
            }
            ObjectiveType type = Main.rand.Next(types);
            types.Remove(type);
            int target = Main.rand.Next(targets[type]);
            targets[type].Remove(target);
            Objectives.Add(CreateObjective(type, target));
        }
    }

    public void AddProgress<T>(int target, int amount = 1) where T : ObjectiveType
    {
        ObjectiveType type = ObjectiveType.All.Find(t => t is T);
        if (!Network.IsClient)
        {
            AddProgress(type, target, amount);
            return;
        }
        if (Objectives.Any(o => !o.IsComplete && o.Type == type && o.Target == target))
        {
            ModPacket packet = Network.CreatePacket(NetMessageType.ObjectiveProgress);
            packet.Write((byte)ObjectiveType.All.IndexOf(type));
            packet.Write(target);
            packet.Write(amount);
            packet.Send();
        }
    }

    public void AddProgress(ObjectiveType type, int target, int amount)
    {
        foreach (SideObjective objective in Objectives)
        {
            if (objective.IsComplete || objective.Type != type || objective.Target != target)
            {
                continue;
            }
            objective.Progress = Math.Min(objective.Progress + amount, objective.Amount);
            ModContent.GetInstance<CursedAscensionSystem>().Sync();
            if (objective.IsComplete)
            {
                Network.Say($"Objective complete: {objective.Type.GetText(target)}", Color.LightGreen);
                ModContent.GetInstance<CursedAscensionSystem>().GrantTalents();
            }
        }
    }

    public override void NetSend(BinaryWriter writer)
    {
        writer.Write(Objectives.Count);
        foreach (SideObjective objective in Objectives)
        {
            writer.Write((byte)ObjectiveType.All.IndexOf(objective.Type));
            writer.Write(objective.Target);
            writer.Write(objective.Amount);
            writer.Write(objective.Progress);
        }
    }

    public override void NetReceive(BinaryReader reader)
    {
        Objectives.Clear();
        int count = reader.ReadInt32();
        for (int i = 0; i < count; i++)
        {
            Objectives.Add(new SideObjective(ObjectiveType.All[reader.ReadByte()], reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32()));
        }
    }

    public override void SaveWorldData(TagCompound tag)
    {
        tag[objectivesTagName] = Objectives.Select(o => new TagCompound() {
            [typeTagName] = o.Type.GetType().Name,
            [targetTagName] = o.Type.SaveTarget(o.Target),
            [amountTagName] = o.Amount,
            [progressTagName] = o.Progress
        }).ToList();
    }

    public override void LoadWorldData(TagCompound tag)
    {
        Objectives.Clear();
        foreach (var objectiveTag in tag.GetList<TagCompound>(objectivesTagName))
        {
            ObjectiveType type = ObjectiveType.All.Find(t => t.GetType().Name == objectiveTag.GetString(typeTagName));
            if (type != null && type.TryLoadTarget(objectiveTag.GetString(targetTagName), out int target))
            {
                int savedAmount = objectiveTag.GetInt(amountTagName);
                int savedProgress = objectiveTag.GetInt(progressTagName);
                int amount = type is VisitObjective ? type.GetAmount(target) : savedAmount;
                Objectives.Add(new SideObjective(type, target, amount, savedProgress >= savedAmount ? amount : Math.Min(savedProgress, amount - 1)));
            }
        }
    }
}
