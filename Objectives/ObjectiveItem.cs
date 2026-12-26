using System.IO;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
namespace CursedAscension;

public class ObjectiveItem : GlobalItem
{
    public override bool InstancePerEntity => true;
    bool isFreshDrop = false;
    bool isHarvested = false;

    public override void OnSpawn(Item item, IEntitySource source)
    {
        isHarvested = source switch {
            EntitySource_TileBreak tileBreak => !PlacedTiles.Remove(tileBreak.TileCoords),
            EntitySource_ShakeTree => true,
            _ => false
        };
        isFreshDrop = isHarvested || source is EntitySource_Loot;
    }

    public override void NetSend(Item item, BinaryWriter writer)
    {
        writer.Write(new BitsByte(isFreshDrop, isHarvested));
    }

    public override void NetReceive(Item item, BinaryReader reader)
    {
        BitsByte flags = reader.ReadByte();
        isFreshDrop = flags[0];
        isHarvested = flags[1];
    }

    public override bool OnPickup(Item item, Player player)
    {
        if (isHarvested)
        {
            ModContent.GetInstance<DiscoverySystem>().OnHarvested(item);
        }
        if (isFreshDrop)
        {
            ModContent.GetInstance<SideObjectiveSystem>().AddProgress<GatherObjective>(item.type, item.stack);
        }
        isHarvested = false;
        isFreshDrop = false;
        return true;
    }
}
