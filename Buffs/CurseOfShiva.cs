using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace CursedAscension.Buffs;

public class CurseOfShiva : ModBuff
{
    public override LocalizedText Description => base.Description.WithFormatArgs(CAConfigData.ShivaSlowDisplay);

    public override void Update(NPC npc, ref int buffIndex)
    {
        Dust.NewDust(npc.position, 10, 10, DustID.Ice, 0f, 5f, 0, new Color(255, 255, 255), 1f);
        Dust.NewDust(npc.position, 10, 10, DustID.Ice, 0f, 10f, 0, new Color(255, 255, 255), 1f);
        npc.GetGlobalNPC<GlobalNpcInstance>().Shiva = true;
        
    }
}