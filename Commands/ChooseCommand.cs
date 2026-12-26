using Terraria.ModLoader;
namespace CursedAscension.Commands;

public class ChooseCommand : ModCommand
{
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (!ModContent.GetInstance<CAModConfigServer>().EnableCheatCommands)
        {
            caller.Reply("Enable cheat commands in the server config to use this");
            return;
        }
        ModContent.GetInstance<UiSystem>().buttonsUI.EffectChooser.Open();
    }

    public override string Command => "choose";
    public override CommandType Type => CommandType.Chat;
    public override string Description => "Opens a list of every talent and curse to pick one from";
    public override string Usage => "/choose";
}
