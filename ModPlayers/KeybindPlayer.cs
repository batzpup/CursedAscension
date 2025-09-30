using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace CursedAscension;

public class KeybindPlayer : ModPlayer
{
    public static LocalizedText HealKeybindText { get; private set; }
    public static LocalizedText TeleportKeybindText { get; private set; }
    public int healTimer = CAConfigData.HealAbilityCd * 60;
    public int teleportTimer = CAConfigData.TeleportCd * 60;
    bool hasHeal = false;
    bool hasTeleport = false;
    

    public override void SetStaticDefaults()
    {
        HealKeybindText = Mod.GetLocalization($"{nameof(KeybindPlayer)}.HealKeybind");
        TeleportKeybindText = Mod.GetLocalization($"{nameof(KeybindPlayer)}.TeleportKeybind");
    }


    public override void PostUpdateMiscEffects()
    {
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.GravityControl))
        {
            Player.gravControl2 = true;
        }
     
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.HealAbility))
        {
            hasHeal = true;
        }
        else
        {
            hasHeal = false;
        }
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.Teleport))
        {
            hasTeleport = true;
        }
        else
        {
            hasTeleport = false;
        }
    }

    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (hasHeal)
        {
            if (healTimer > CAConfigData.HealAbilityCd * 60)
            {
                if (KeybindSystem.HealKeybind.JustPressed)
                {
                    ModContent.GetInstance<RoguelikePlayer>().Player.Heal(CAConfigData.HealAbilityAmount);
                    healTimer = 0;
                }
            }
            else
            {
                healTimer++;
            }

        }
        if (hasTeleport)
        {
            if (teleportTimer > CAConfigData.TeleportCd * 60)
            {
                if (KeybindSystem.TeleportKeybind.Current)
                {
                    //From player class rod of discord teleport
                    Vector2 pointPoisition = default(Vector2);
                    pointPoisition.X = (float)Main.mouseX + Main.screenPosition.X;
                    if (Math.Abs(Player.gravDir - 1f) < Single.Epsilon)
                    {
                        pointPoisition.Y = (float)Main.mouseY + Main.screenPosition.Y - (float)Player.height;
                    }
                    else
                    {
                        pointPoisition.Y = Main.screenPosition.Y + (float)Main.screenHeight - (float)Main.mouseY;
                    }


                    pointPoisition.X -= Player.width / 2f;
                    Player.LimitPointToPlayerReachableArea(ref pointPoisition);
                    if (!(pointPoisition.X > 50f) || !(pointPoisition.X < (float)(Main.maxTilesX * 16 - 50)) || !(pointPoisition.Y > 50f) || !(pointPoisition.Y < (float)(Main.maxTilesY * 16 - 50)))
                        return;

                    int num = (int)(pointPoisition.X / 16f);
                    int num2 = (int)(pointPoisition.Y / 16f);
                    if (Collision.SolidCollision(pointPoisition, Player.width, Player.height))
                    {
                        return;
                    }
                    if (!CombinedHooks.CanBeTeleportedTo(Player, pointPoisition, num, num2, "TeleportRod"))
                    {
                        return;
                    }


                    Player.Teleport(pointPoisition, 1);
                    NetMessage.SendData(MessageID.TeleportEntity, -1, -1, null, 0, Player.whoAmI, pointPoisition.X, pointPoisition.Y, 1);
                    teleportTimer = 0;
                }
            }
            else
            {
                teleportTimer++;
            }
        }
    }
}