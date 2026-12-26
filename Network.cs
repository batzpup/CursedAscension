using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace CursedAscension;

public static class Network
{
    public static bool IsClient => Main.netMode == NetmodeID.MultiplayerClient;
    public static bool IsServer => Main.netMode == NetmodeID.Server;

    public static ModPacket CreatePacket(NetMessageType type)
    {
        ModPacket packet = ModContent.GetInstance<CursedAscension>().GetPacket();
        packet.Write((byte)type);
        return packet;
    }

    public static void Say(string text, Color color)
    {
        if (IsServer)
        {
            ChatHelper.BroadcastChatMessage(NetworkText.FromLiteral(text), color);
            return;
        }
        Main.NewText(text, color);
    }

    public static void SayTo(Player player, string text, Color color)
    {
        if (IsServer)
        {
            ChatHelper.SendChatMessageToClient(NetworkText.FromLiteral(text), color, player.whoAmI);
            return;
        }
        Main.NewText(text, color);
    }
}
