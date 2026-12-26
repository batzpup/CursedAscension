using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension;

public class PlacedTiles : GlobalTile
{
    static readonly HashSet<Point> tiles = new();

    public override void PlaceInWorld(int i, int j, int type, Item item)
    {
        if (!Network.IsClient)
        {
            Add(i, j);
            return;
        }
        ModPacket packet = Network.CreatePacket(NetMessageType.TilePlaced);
        packet.Write((short)i);
        packet.Write((short)j);
        packet.Send();
    }

    public static void Add(int x, int y)
    {
        if (!WorldGen.InWorld(x, y))
        {
            return;
        }
        int type = Main.tile[x, y].TileType;
        if (type != TileID.ImmatureHerbs && !TileID.Sets.CommonSapling[type])
        {
            tiles.Add(new Point(x, y));
        }
    }

    public static bool Remove(Point position) => tiles.Remove(position);
    public static void Clear() => tiles.Clear();
}
