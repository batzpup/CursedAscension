using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension.Buffs;

public class FrozenSolid : ModBuff
{
    public override string Texture => $"Terraria/Images/Buff_{BuffID.Frozen}";

    public override void Update(NPC npc, ref int buffIndex)
    {
        Dust.NewDust(npc.position, npc.width, npc.height, DustID.Ice);
        npc.GetGlobalNPC<GlobalNpcInstance>().IsFrozen = true;
    }
}
