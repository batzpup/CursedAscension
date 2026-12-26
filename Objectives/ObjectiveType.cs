using System.Collections.Generic;
namespace CursedAscension;

public abstract class ObjectiveType
{
    public static readonly List<ObjectiveType> All = new() {
        new KillObjective(),
        new GatherObjective(),
        new CatchObjective(),
        new VisitObjective(),
    };

    public virtual bool ScalesWithPlayers => true;
    public abstract IEnumerable<int> GetTargets();
    public abstract int GetAmount(int target);
    public abstract string GetText(int target);
    public abstract string SaveTarget(int target);
    public abstract bool TryLoadTarget(string name, out int target);
}
