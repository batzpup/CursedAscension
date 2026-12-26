using System;
using System.Collections.Generic;
using CursedAscension.Buffs;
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
    const int HealParticleCount = 25;
    bool hasHeal = false;
    bool hasTeleport = false;
    

    public override void SetStaticDefaults()
    {
        HealKeybindText = Mod.GetLocalization($"{nameof(KeybindPlayer)}.HealKeybind");
        TeleportKeybindText = Mod.GetLocalization($"{nameof(KeybindPlayer)}.TeleportKeybind");
    }


    public override void PostUpdateMiscEffects()
    {
        if (Player.HasEffect(RogueLikeEffectType.GravityControl))
        {
            Player.gravControl2 = true;
        }
     
        if (Player.HasEffect(RogueLikeEffectType.HealAbility))
        {
            hasHeal = true;
        }
        else
        {
            hasHeal = false;
        }
        if (Player.HasEffect(RogueLikeEffectType.Teleport))
        {
            hasTeleport = true;
        }
        else
        {
            hasTeleport = false;
        }
    }

    void ToggleMount(int mount)
    {
        if (Player.mount.Active)
        {
            Player.mount.Dismount(Player);
            return;
        }
        bool isStuck = Player.dead || Player.frozen || Player.tongued || Player.webbed || Player.stoned || Player.noItems || Player.gravDir < 0f;
        if (!isStuck && Player.mount.CanMount(mount, Player))
        {
            Player.mount.SetMount(mount, Player);
            SoundEngine.PlaySound(SoundID.Item79, Player.Center);
        }
    }

    void HealAllies()
    {
        List<byte> healed = new() { (byte)Player.whoAmI };
        foreach (Player ally in Main.ActivePlayers)
        {
            bool isEnemy = Player.hostile && ally.hostile && (Player.team == 0 || Player.team != ally.team);
            if (ally.whoAmI != Player.whoAmI && !ally.dead && !isEnemy && ally.WithinRange(Player.Center, CAConfigData.HealAbilityRange * 16))
            {
                ally.HealEffect(CAConfigData.HealAbilityAmount, false);
                NetMessage.SendData(MessageID.SpiritHeal, -1, -1, null, ally.whoAmI, CAConfigData.HealAbilityAmount);
                healed.Add((byte)ally.whoAmI);
            }
        }
        SpawnHealParticles(healed.ToArray());
        if (Network.IsClient)
        {
            SendHealParticles(healed.ToArray());
        }
    }

    public static void SendHealParticles(byte[] healed, int ignoreClient = -1)
    {
        ModPacket packet = Network.CreatePacket(NetMessageType.HealParticles);
        packet.Write((byte)healed.Length);
        packet.Write(healed);
        packet.Send(ignoreClient: ignoreClient);
    }

    public static void SpawnHealParticles(byte[] healed)
    {
        foreach (byte index in healed)
        {
            Player player = Main.player[index];
            Vector2 feet = player.gravDir > 0f ? player.Bottom : player.Top;
            for (int i = 0; i < HealParticleCount; i++)
            {
                Vector2 position = feet + new Vector2(Main.rand.NextFloat(-player.width, player.width), 0f);
                Vector2 velocity = new Vector2(Main.rand.NextFloat(-0.5f, 0.5f), -player.gravDir * Main.rand.NextFloat(1f, 3f));
                Dust.NewDustPerfect(position, DustID.GoldFlame, velocity, Scale: Main.rand.NextFloat(1f, 1.6f)).noGravity = true;
            }
        }
    }

    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (KeybindSystem.OpenRewardsKeybind.JustPressed)
        {
            ModContent.GetInstance<CursedAscensionSystem>().OpenRewards(Player);
        }
        if (ModContent.GetInstance<CursedAscensionSystem>().TryGetProgress(Player, out PlayerProgress progress))
        {
            if (KeybindSystem.GroundMountKeybind.JustPressed && progress.GroundMount != MountID.None)
            {
                ToggleMount(progress.GroundMount);
            }
            if (KeybindSystem.FlyingMountKeybind.JustPressed && progress.FlyingMount != MountID.None)
            {
                ToggleMount(progress.FlyingMount);
            }
        }
        if (hasHeal && KeybindSystem.HealKeybind.JustPressed && !Player.HasBuff<HealCooldown>())
        {
            Player.Heal(CAConfigData.HealAbilityAmount);
            HealAllies();
            Player.AddBuff(ModContent.BuffType<HealCooldown>(), CAConfigData.HealAbilityCd * 60);
        }
        if (hasTeleport && KeybindSystem.TeleportKeybind.Current && !Player.HasBuff<TeleportCooldown>())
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
            Player.AddBuff(ModContent.BuffType<TeleportCooldown>(), CAConfigData.TeleportCd * 60);
        }
    }
}