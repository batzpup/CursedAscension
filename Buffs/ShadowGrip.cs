using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension.Buffs;

public class ShadowGrip : ModBuff
{
    public override string Texture => $"Terraria/Images/Buff_{BuffID.ShadowFlame}";

    public override void Update(NPC npc, ref int buffIndex)
    {
        Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.Shadowflame).noGravity = true;
        npc.GetGlobalNPC<GlobalNpcInstance>().IsFrozen = true;
    }
}
