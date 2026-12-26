using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace CursedAscension.Buffs;

public class IfritsWrath : ModBuff
{
    public override LocalizedText Description => base.Description.WithFormatArgs(CAConfigData.IfritDpsDisplay);

    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
        Main.buffNoSave[Type] = true;
    }
    public override void Update(NPC npc, ref int buffIndex)
    {
        Dust.NewDust(npc.position, 30, 30, DustID.Torch, 0f, 0f, 0, new Color(255, 255, 255), 1f);
        Dust.NewDust(npc.position, 30, 30, DustID.Torch, 0f, 0f, 0, new Color(255, 255, 255), 1f);
       
        npc.GetGlobalNPC<GlobalNpcInstance>().IfritsWrath = true;
        base.Update(npc, ref buffIndex);
    }


}