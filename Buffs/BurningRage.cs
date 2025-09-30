using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace CursedAscension.Buffs;

public class BurningRage : ModBuff
{
    
    
    public override LocalizedText Description => base.Description.WithFormatArgs(CAConfigData.BurningRageDPS);
    
    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
        Main.buffNoSave[Type] = true;
    }
    

   
    public override void Update(Player player, ref int buffIndex)
    {
        Dust.NewDust(player.position, 30, 30, DustID.Torch, 0f, 0f, 0, new Color(255, 255, 255), 1f);
        //Maybe change this to a flag on modPlayer?
        player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral("Burning Rage")), CAConfigData.BurningRageDPS, 0, false, true, 1, false, 0, 0, 0);
        base.Update(player, ref buffIndex);

    }
}