using System.Collections.Generic;
using System.IO;
using CursedAscension.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension;

public class DebuffOwners : GlobalNPC
{
    static readonly HashSet<int> DamagingDebuffs = new() {
        BuffID.Poisoned,
        BuffID.OnFire,
        BuffID.OnFire3,
        BuffID.Frostburn,
        BuffID.Frostburn2,
        BuffID.CursedInferno,
        BuffID.ShadowFlame,
        BuffID.Venom,
        BuffID.Daybreak,
        BuffID.BoneJavelin,
        BuffID.BloodButcherer,
        BuffID.TentacleSpike,
        BuffID.StardustMinionBleed,
        BuffID.DryadsWardDebuff,
    };

    static bool isDebuffDamage = false;
    // The newest is last
    readonly List<(int debuff, int player)> owners = new();
    public override bool InstancePerEntity => true;

    public override void Load()
    {
        On_NPC.UpdateNPC_BuffApplyDOTs += OnDebuffDamage;
    }

    static void OnDebuffDamage(On_NPC.orig_UpdateNPC_BuffApplyDOTs orig, NPC self)
    {
        isDebuffDamage = true;
        try
        {
            orig(self);
        }
        finally
        {
            isDebuffDamage = false;
        }
    }

    static bool IsDamaging(int debuff)
    {
        // Other mods don't say which of their debuffs deal damage, so all of them count
        return DamagingDebuffs.Contains(debuff) || debuff == ModContent.BuffType<IfritsWrath>()
            || (debuff >= BuffID.Count && ModContent.GetModBuff(debuff).Mod is not CursedAscension);
    }

    public override void ResetEffects(NPC npc)
    {
        owners.RemoveAll(owner => !npc.HasBuff(owner.debuff));
    }

    public void SetOwner(int debuff, int player)
    {
        owners.RemoveAll(owner => owner.debuff == debuff);
        owners.Add((debuff, player));
    }

    public int GetKiller(NPC npc)
    {
        int index = owners.FindLastIndex(owner => npc.HasBuff(owner.debuff) && IsDamaging(owner.debuff));
        return index == -1 ? npc.lastInteraction : owners[index].player;
    }

    public override void OnKill(NPC npc)
    {
        if (!isDebuffDamage)
        {
            return;
        }
        int killer = GetKiller(npc);
        if (killer < Main.maxPlayers && Main.player[killer].active)
        {
            Main.player[killer].GetModPlayer<RoguelikePlayer>().TryRaiseShade(npc);
        }
    }
}

// Singleplayer doesn't need this, as only one player can own a debuff
public class DebuffOwnerSystem : ModSystem
{
    public override bool HijackGetData(ref byte messageType, ref BinaryReader reader, int playerNumber)
    {
        if (Network.IsServer && messageType == MessageID.AddNPCBuff)
        {
            long start = reader.BaseStream.Position;
            int index = reader.ReadInt16();
            int debuff = reader.ReadUInt16();
            reader.BaseStream.Position = start;
            if (index >= 0 && index < Main.maxNPCs && Main.npc[index].TryGetGlobalNPC(out DebuffOwners owners))
            {
                owners.SetOwner(debuff, playerNumber);
            }
        }
        return false;
    }
}
