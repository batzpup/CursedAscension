using System.Collections.Generic;
using System.Linq;
namespace CursedAscension;

public class VisitObjective : ObjectiveType
{
    public override bool ScalesWithPlayers => false;
    public override IEnumerable<int> GetTargets() => Biome.All.Where(biome => biome != Biome.Forest && biome.IsOpen()).Select(biome => Biome.All.IndexOf(biome));
    public override int GetAmount(int target) => 1;
    public override string GetText(int target) => $"Visit {Biome.All[target].DisplayName}";
    public override string SaveTarget(int target) => Biome.All[target].Name;

    public override bool TryLoadTarget(string name, out int target)
    {
        target = Biome.All.FindIndex(biome => biome.Name == name);
        return target != -1;
    }
}
