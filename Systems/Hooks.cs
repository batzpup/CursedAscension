using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;
namespace CursedAscension;

public class Hooks : ModSystem
{
    public override void Load()
    {
        Terraria.On_Player.AddBuff += OnPlayerBuffAdded;
        Terraria.On_Player.ApplyDamageToNPC += OnDamageNpc;
        Terraria.On_Main.CanPauseGame += OnMainOnCanPauseGame;
        On_ShopHelper.GetShoppingSettings += OnShopSettings;
        On_Player.UpdateManaRegen += onUpdateManaRegen;
        On_WorldGen.ReplaceTile += OnReplaceTile;
       
        
        ShoppingSettings OnShopSettings(On_ShopHelper.orig_GetShoppingSettings orig, ShopHelper self, Player player, NPC npc)
        {
            ShoppingSettings settings = orig(self, player, npc);

            settings.PriceAdjustment += CAConfigData.BadReputationAmount * player.GetStacks(RogueLikeEffectType.BadReputation);
            if (player.TryGetEffect(RogueLikeEffectType.CheaperShops, out WorldEffect cheaperShops))
            {
                float amount = CAConfigData.CheaperShopsAmount * cheaperShops.Count;
                settings.PriceAdjustment -= amount;
                settings.PriceAdjustment = Math.Max(settings.PriceAdjustment, 0);
            }
            return settings;
        }
    }

    void onUpdateManaRegen(On_Player.orig_UpdateManaRegen orig, Player self)
    {
        if (!self.HasEffect(RogueLikeEffectType.AlwaysRegenMana))
        {
            orig(self);
            return;
        }
        self.manaRegenDelay = 0;
        orig(self);
        if (self.ItemAnimationActive && self.HeldItem.mana > 0)
        {
            self.manaRegenCount -= (int)(self.manaRegen * (1f - CAConfigData.CastingManaRegenAmount));
        }
    }

    bool OnReplaceTile(On_WorldGen.orig_ReplaceTile orig, int x, int y, ushort targetType, int targetStyle)
    {
        bool isReplaced = orig(x, y, targetType, targetStyle);
        if (isReplaced)
        {
            PlacedTiles.Add(x, y);
        }
        return isReplaced;
    }

    bool OnMainOnCanPauseGame(On_Main.orig_CanPauseGame orig)
    {
        if (Main.netMode == NetmodeID.SinglePlayer && ModContent.GetInstance<CAModConfigClient>().PauseWhenSelecting)
        {
            if (ModContent.GetInstance<UiSystem>().userInterface.CurrentState is SelectionUICanvas)
            {
                return true;
            }
        }
        return orig();
    }

    void OnPlayerBuffAdded(On_Player.orig_AddBuff orig, Player self, int type, int timeToAdd, bool quiet, bool foodHack)
    {
        if (!Main.debuff[type] && self.TryGetEffect(RogueLikeEffectType.LongerBuffs, out WorldEffect longerBuffs))
        {
            float multiplier = 1f + (longerBuffs.Count * CAConfigData.ExtraBuffDurationAmount);
            timeToAdd = (int)(timeToAdd * multiplier);
        }
        orig(self, type, timeToAdd, quiet, foodHack);
    }

    void OnDamageNpc(On_Player.orig_ApplyDamageToNPC orig, Player self, NPC npc, int damage, float knockback, int direction, bool crit,
        DamageClass damageType, bool damageVariation)
    {
        orig(self, npc, damage, knockback, direction, crit, damageType, damageVariation);
    }
}