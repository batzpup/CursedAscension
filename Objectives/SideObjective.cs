namespace CursedAscension;

public class SideObjective
{
    public readonly ObjectiveType Type;
    public readonly int Target;
    public readonly int Amount;
    public int Progress;
    public bool IsComplete => Progress >= Amount;

    public SideObjective(ObjectiveType type, int target, int amount, int progress = 0)
    {
        Type = type;
        Target = target;
        Amount = amount;
        Progress = progress;
    }

    public override string ToString()
    {
        return $"{Type.GetText(Target)} : {Progress}/{Amount}";
    }
}
