using Terraria;
using Terraria.ModLoader;
namespace CursedAscension.Commands;

public class Blackout : ModCommand
{
    public override void Action(CommandCaller caller, string input, string[] args)
    {
        //free reset if used with map clear
        Main.Map.Clear();
        //True blind if alone
        Main.clearMap = true;
       
    }

    public override string Command => "blackout";
    public override CommandType Type => CommandType.Chat;
    public override string Description => "resets the map";
    public override string Usage => "/blackout";
}