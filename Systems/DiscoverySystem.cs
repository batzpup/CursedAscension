using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CursedAscension;

public enum DiscoveryType : byte
{
    Material,
    Catch,
    Biome,
}

public class DiscoverySystem : ModSystem
{
    public readonly HashSet<int> Materials = new();
    public readonly HashSet<int> Catches = new();
    public readonly HashSet<string> Biomes = new();
    const string materialsTagName = "Materials";
    const string catchesTagName = "Catches";
    const string biomesTagName = "Biomes";

    public override void PostSetupContent()
    {
        foreach (ModBiome biome in ModContent.GetContent<ModBiome>())
        {
            Biome.All.Add(new Biome(biome));
        }
    }

    public override void ClearWorld()
    {
        Materials.Clear();
        Catches.Clear();
        Biomes.Clear();
    }

    public void OnHarvested(Item item)
    {
        if (item.type < ItemID.Count || !item.material || Materials.Contains(item.type))
        {
            return;
        }
        if (!Main.recipe.Any(recipe => recipe.createItem.type == item.type))
        {
            Discover(DiscoveryType.Material, item.type);
        }
    }

    public void OnCaught(Item item)
    {
        if (item.type >= ItemID.Count && item.maxStack > 1 && !item.questItem)
        {
            Discover(DiscoveryType.Catch, item.type);
        }
    }

    public void Discover(DiscoveryType type, int id)
    {
        bool isNew = type switch {
            DiscoveryType.Material => Materials.Add(id),
            DiscoveryType.Catch => Catches.Add(id),
            _ => Biomes.Add(Biome.All[id].Name)
        };
        if (isNew && Network.IsClient)
        {
            ModPacket packet = Network.CreatePacket(NetMessageType.Discovery);
            packet.Write((byte)type);
            packet.Write(id);
            packet.Send();
        }
    }

    public override void SaveWorldData(TagCompound tag)
    {
        tag[materialsTagName] = Materials.Select(type => ItemID.Search.GetName(type)).ToList();
        tag[catchesTagName] = Catches.Select(type => ItemID.Search.GetName(type)).ToList();
        tag[biomesTagName] = Biomes.ToList();
    }

    public override void LoadWorldData(TagCompound tag)
    {
        LoadItems(tag.GetList<string>(materialsTagName), Materials);
        LoadItems(tag.GetList<string>(catchesTagName), Catches);
        Biomes.UnionWith(tag.GetList<string>(biomesTagName));
    }

    static void LoadItems(IEnumerable<string> names, HashSet<int> items)
    {
        foreach (string name in names)
        {
            if (ItemID.Search.TryGetId(name, out int type))
            {
                items.Add(type);
            }
        }
    }
}
