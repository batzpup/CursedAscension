using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension.Buffs;

public abstract class AbilityCooldown : ModBuff
{
    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
        Main.persistentBuff[Type] = true;
        BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
    }
}

public class HealCooldown : AbilityCooldown
{
}

public class TeleportCooldown : AbilityCooldown
{
}
