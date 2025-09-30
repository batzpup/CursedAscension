using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension;

public class GlobalNpcOnBossSpawn : GlobalNPC
{
    public override void OnSpawn(NPC npc, IEntitySource source)
    {
        base.OnSpawn(npc, source);
        if (!npc.boss || !CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.OneHpBoss))
        {
            return;
        }
        foreach (var player in Main.player)
        {
            if (!player.active)
            {
                continue;   
            }
            player.statLife = 1;

            if (Main.netMode == NetmodeID.Server)
            {
                NetMessage.SendData(MessageID.PlayerLifeMana, -1, -1, null, player.whoAmI);
            }

        }
    }
}