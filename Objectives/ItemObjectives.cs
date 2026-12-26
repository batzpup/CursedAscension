using System.Collections.Generic;
using Terraria;
using Terraria.ID;
namespace CursedAscension;

public abstract class ItemObjective : ObjectiveType
{
    protected abstract string Verb { get; }
    public override string GetText(int target) => $"{Verb} {Lang.GetItemNameValue(target)}";
    public override string SaveTarget(int target) => ItemID.Search.GetName(target);
    public override bool TryLoadTarget(string name, out int target) => ItemID.Search.TryGetId(name, out target);
}

public class GatherObjective : ItemObjective
{
    static bool IsBlock(int tile) => tile >= 0 && Main.tileSolid[tile];
    protected override string Verb => "Gather";
    public override IEnumerable<int> GetTargets() => WorldProgress.GetGatherableItems();
    public override int GetAmount(int target) => IsBlock(ContentSamples.ItemsByType[target].createTile) ? Main.rand.Next(30, 61) : Main.rand.Next(5, 16);
}

public class CatchObjective : ItemObjective
{
    protected override string Verb => "Catch";
    public override IEnumerable<int> GetTargets() => WorldProgress.GetFishableItems();
    public override int GetAmount(int target) => ItemID.Sets.IsFishingCrate[target] ? 1 : Main.rand.Next(2, 6);
}
