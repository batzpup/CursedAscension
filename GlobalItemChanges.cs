using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension;

public class GlobalItemChanges : GlobalItem
{
    public override bool ConsumeItem(Item item, Player player)
    {
        if (item.createTile == -1 && item.createWall == -1)
        {
            if (player.HasEffect(RogueLikeEffectType.InfiniteConsumables))
            {
                return false;
            }
        }
        return base.ConsumeItem(item, player);
    }

    public override bool ReforgePrice(Item item, ref int reforgePrice, ref bool canApplyDiscount)
    {
        if (Main.LocalPlayer.HasEffect(RogueLikeEffectType.GoblinArmyReward))
        {
            reforgePrice = (int)(reforgePrice * (1f - CAConfigData.ReforgeDiscount));
        }
        return true;
    }

    static bool IsBar(Item item, Recipe recipe)
    {
        bool isBarTile = item.createTile == TileID.MetalBars || (item.type >= ItemID.Count && item.createTile != -1 && Main.tileSolidTop[item.createTile]);
        return isBarTile && recipe.requiredItem.Exists(material => material.createTile != -1 && TileID.Sets.Ore[material.createTile]);
    }

    public override void OnCreated(Item item, ItemCreationContext context)
    {
        if (context is RecipeItemCreationContext smelting && IsBar(item, smelting.Recipe) && CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.DoubleBars))
        {
            item.stack *= 2;
        }
        if (Main.LocalPlayer.TryGetEffect(RogueLikeEffectType.ExtraCraft, out WorldEffect extraCraft))
        {
            if (context is RecipeItemCreationContext creationContext)
            {
                if (RandomHelper.RollRandomPercent(extraCraft.Count * CAConfigData.ExtraCraftChance))
                {
                    if (item.maxStack > 1)
                    {
                        item.stack *= 2;
                    }
                    else
                    {
                        Main.LocalPlayer.QuickSpawnItem(item.GetSource_FromThis(), item);
                    }


                    CombatText.NewText(Main.LocalPlayer.getRect(), Color.Aqua, "Extra craft");
                }
            }
        }

    }
}