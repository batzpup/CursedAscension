using System;
using System.IO;
using Terraria;
using Terraria.ModLoader;
namespace CursedAscension;

public class CursedAscension : Mod
{
    public override void HandlePacket(BinaryReader reader, int whoAmI)
    {
        NetMessageType msgType = (NetMessageType)reader.ReadByte();
        CursedAscensionSystem system = ModContent.GetInstance<CursedAscensionSystem>();
        Player player = Network.IsServer ? Main.player[whoAmI] : Main.LocalPlayer;
        RoguelikePlayer modPlayer = player.GetModPlayer<RoguelikePlayer>();
        switch (msgType)
        {
            case NetMessageType.JoinWorld:
                modPlayer.PlayerId = new Guid(reader.ReadBytes(16));
                system.HandleNewPlayer(modPlayer);
                break;
            case NetMessageType.OpenRewards:
                system.OpenRewards(player);
                break;
            case NetMessageType.ChooseEffect:
                if (EffectLibrary.AllEffects.TryGetValue((RogueLikeEffectType)reader.ReadByte(), out EffectDefinition chosen))
                {
                    system.OnEffectChosen(player, chosen);
                }
                break;
            case NetMessageType.RerollOffer:
                system.RerollOffer(player);
                break;
            case NetMessageType.BanEffect:
                if (EffectLibrary.AllEffects.TryGetValue((RogueLikeEffectType)reader.ReadByte(), out EffectDefinition banned))
                {
                    system.BanEffect(player, banned);
                }
                break;
            case NetMessageType.ChooseCheat:
                if (EffectLibrary.AllEffects.TryGetValue((RogueLikeEffectType)reader.ReadByte(), out EffectDefinition cheat))
                {
                    system.ChooseCheat(player, cheat);
                }
                break;
            case NetMessageType.DeferRewards:
                system.DeferRewards(player);
                break;
            case NetMessageType.ObjectiveProgress:
                ModContent.GetInstance<SideObjectiveSystem>().AddProgress(ObjectiveType.All[reader.ReadByte()], reader.ReadInt32(), reader.ReadInt32());
                break;
            case NetMessageType.Discovery:
                ModContent.GetInstance<DiscoverySystem>().Discover((DiscoveryType)reader.ReadByte(), reader.ReadInt32());
                break;
            case NetMessageType.ChallengeResult:
                modPlayer.SetChallengeResult(reader.ReadInt32(), reader.ReadBoolean());
                break;
            case NetMessageType.TilePlaced:
                PlacedTiles.Add(reader.ReadInt16(), reader.ReadInt16());
                break;
            case NetMessageType.SharedDamage:
                int damage = reader.ReadInt32();
                if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.SharedHealth))
                {
                    ModPacket packet = Network.CreatePacket(NetMessageType.TakeSharedDamage);
                    packet.Write((byte)whoAmI);
                    packet.Write(damage);
                    packet.Send(ignoreClient: whoAmI);
                }
                break;
            case NetMessageType.TakeSharedDamage:
                modPlayer.TakeSharedDamage(Main.player[reader.ReadByte()], reader.ReadInt32());
                break;
            case NetMessageType.RaiseShade:
                if (Network.IsClient)
                {
                    modPlayer.RaiseShade(reader.ReadInt32(), reader.ReadVector2(), reader.ReadInt32());
                }
                break;
            case NetMessageType.HealParticles:
                byte[] healed = reader.ReadBytes(reader.ReadByte());
                if (Network.IsServer)
                {
                    KeybindPlayer.SendHealParticles(healed, whoAmI);
                }
                else
                {
                    KeybindPlayer.SpawnHealParticles(healed);
                }
                break;
            case NetMessageType.ShowOffer:
                system.ShowOffer(modPlayer);
                break;
            case NetMessageType.HideOffer:
                modPlayer.IsCurrentlyChoosing = false;
                ModContent.GetInstance<UiSystem>().HideSelectionUI();
                break;
            case NetMessageType.RewardsReady:
                system.AnnounceRewards(modPlayer);
                break;
            case NetMessageType.OneHpBoss:
                if (!player.dead)
                {
                    player.statLife = 1;
                }
                break;
        }
    }
}
