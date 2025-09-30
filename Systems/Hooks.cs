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
       
        
        ShoppingSettings OnShopSettings(On_ShopHelper.orig_GetShoppingSettings orig, ShopHelper self, Player player, NPC npc)
        {
            ShoppingSettings settings = orig(self, player, npc);

            if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.CheaperShops))
            {
                float amount = CAConfigData.CheaperShopsAmount * CursedAscensionSystem.WorldEffects[RogueLikeEffectType.CheaperShops].Count;
                settings.PriceAdjustment -= amount;
                settings.PriceAdjustment = Math.Max(settings.PriceAdjustment, 0);
            }
            return settings;
        }
    }


    //TODO review formula
    void onUpdateManaRegen(On_Player.orig_UpdateManaRegen orig, Player self)
    {
        orig(self);
        if (!CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.AlwaysRegenMana))
            return;
        if (self.manaRegenDelay > 0)
        {
            self.manaRegenDelay = 0;
            float fullRegenEstimate = self.statManaMax2 / 3f + 1f + self.manaRegenBonus;
            const float fraction = 0.25f;
            int add = (int)Math.Floor(fullRegenEstimate * fraction);

            if (add < 1)
            {
                add = 1;
            }
            self.manaRegenCount += add;
            while (self.manaRegenCount >= 1200)
            {
                self.manaRegenCount -= 1200;
                if (self.statMana < self.statManaMax2)
                {
                    self.statMana++;
                }
            }
        }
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
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.LongerBuffs, out WorldEffect longerBuffs))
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