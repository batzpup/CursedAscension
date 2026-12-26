using System;
using System.Linq;
using Terraria.ModLoader;
namespace CursedAscension.Commands;

public class ObjectiveCommand : ModCommand
{
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (!ModContent.GetInstance<CAModConfigServer>().EnableCheatCommands)
        {
            caller.Reply("Enable cheat commands in the server config to use this");
            return;
        }
        SideObjectiveSystem system = ModContent.GetInstance<SideObjectiveSystem>();
        string option = args.Length > 0 ? args[0].ToLower() : "";
        ObjectiveType type = ObjectiveType.All.Find(t => t.GetType().Name.Equals(option + "Objective", StringComparison.OrdinalIgnoreCase));
        int count = system.Objectives.Count;
        switch (option)
        {
            case "":
                system.AddObjective();
                break;
            case "complete":
                foreach (SideObjective objective in system.Objectives.Where(o => !o.IsComplete).ToList())
                {
                    system.AddProgress(objective.Type, objective.Target, objective.Amount);
                }
                return;
            case "clear":
                system.Objectives.Clear();
                ModContent.GetInstance<CursedAscensionSystem>().Sync();
                caller.Reply("Objectives cleared");
                return;
            default:
                if (type == null)
                {
                    caller.Reply(Usage);
                    return;
                }
                system.AddObjective(type);
                break;
        }
        ModContent.GetInstance<CursedAscensionSystem>().Sync();
        caller.Reply(system.Objectives.Count > count ? system.Objectives[^1].ToString() : "There is nothing left to pick");
    }

    public override string Command => "objective";
    public override CommandType Type => CommandType.World;
    public override string Description => "Adds a side objective, or completes or clears all of them";
    public override string Usage => "/objective <kill|gather|catch|visit|complete|clear>";
}
