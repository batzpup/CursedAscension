using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
namespace CursedAscension;

public class GlobalItemChanges : GlobalItem
{
    public override bool ConsumeItem(Item item, Player player)
    {
        if (item.createTile == -1 && item.createWall == -1)
        {
            if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.InfiniteConsumables))
            {
                return false;
            }
        }
        return base.ConsumeItem(item, player);
    }

    //TODO only works on single player atm, needs to work in multiplayer eventually,
    //Probably needs different method this is client only, or send mod message?
    public override void OnCreated(Item item, ItemCreationContext context)
    {
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.ExtraCraft, out WorldEffect extraCraft))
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
                        Item.NewItem(item.GetSource_FromThis(),Main.LocalPlayer.getRect(),item,false,true);
                    }


                    CombatText.NewText(Main.LocalPlayer.getRect(), Color.Aqua, "Extra craft");
                }
            }
        }

    }
}