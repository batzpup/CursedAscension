using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
namespace CursedAscension;

public class GlobalNpcOnBossSpawn : GlobalNPC
{
    public override void OnSpawn(NPC npc, IEntitySource source)
    {
        base.OnSpawn(npc, source);
        if (!npc.boss)
        {
            return;
        }
        foreach (var player in Main.player)
        {
            if (!player.active || !player.HasEffect(RogueLikeEffectType.OneHpBoss))
            {
                continue;   
            }
            player.statLife = 1;
            if (Network.IsServer)
            {
                Network.CreatePacket(NetMessageType.OneHpBoss).Send(player.whoAmI);
            }
        }
    }
}