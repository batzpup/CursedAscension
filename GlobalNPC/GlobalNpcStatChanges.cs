using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension;

public class GlobalNpcStatChanges : GlobalNPC
{
    public override void SetDefaults(NPC entity)
    {
        if (!Main.gameMenu)
        {
            bool hasIncreasedHp = CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.IncreaseEnemyHp);
            bool hasSwarm = CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.Swarm);

            if (!entity.friendly)
            {

                if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.RicherEnemies, out WorldEffect extraCoins))
                {
                    entity.value *= 1 + (extraCoins.Count * CAConfigData.ExtraCoinPercentAmount);
                }
                //Order of this to be determined
                if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.BillionaireEnemies))
                {
                    if (entity.value < CAConfigData.BillionareMinDropAmount)
                    {
                        entity.value = Main.rand.Next(CAConfigData.BillionareMinDropAmount, CAConfigData.BillionareMaxDropAmount);
                    }
                }
                if (entity.boss)
                {
                    if (hasIncreasedHp)
                    {
                        entity.lifeMax += CAConfigData.FlatHealthAmount * CursedAscensionSystem.WorldEffects[RogueLikeEffectType.IncreaseEnemyHp].Count;
                    }
                }
                else
                {
                    if (hasIncreasedHp)
                    {
                        entity.lifeMax += (int)(entity.lifeMax * (CAConfigData.BulkUpHpIncrease * CursedAscensionSystem.WorldEffects[RogueLikeEffectType.IncreaseEnemyHp].Count));
                    }

                }
                if (hasSwarm)
                {
                    entity.lifeMax -= (int)(entity.lifeMax * CAConfigData.SwarmHealthReduction);
                }
            }

        }
    }

    public override void BuffTownNPC(ref float damageMult, ref int defense)
    {
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.GodNpcs))
        {
            damageMult += CAConfigData.GodNpcDamageIncrease;
            defense += 999;

        }

    }

    public override bool CanBeHitByNPC(NPC npc, NPC attacker)
    {

        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.GodNpcs))
        {
            if (npc.townNPC)
            {
                return false;
            }
        }
        return true;

    }
}