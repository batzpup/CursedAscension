using System;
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
                if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.PirateReward))
                {
                    entity.value *= 1f + CAConfigData.PlunderCoinIncrease;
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
                        //Bosses get half the increase
                        entity.lifeMax += (int)(entity.lifeMax * (CAConfigData.BulkUpHpIncrease / 2f * CursedAscensionSystem.WorldEffects[RogueLikeEffectType.IncreaseEnemyHp].Count));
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

    public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
    {
        if (npc.friendly)
        {
            return;
        }
        modifiers.Defense.Flat += CAConfigData.HardenedAmount * PlayerEffects.GetWorldStacks(RogueLikeEffectType.Hardened);
        if (Enemies.IsBoss(npc))
        {
            modifiers.FinalDamage *= MathF.Pow(1f - CAConfigData.BossPrideAmount, PlayerEffects.GetWorldStacks(RogueLikeEffectType.BossPride));
        }
    }

    public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
    {
        float multiplier = 1f + CAConfigData.CrowdedAmount * PlayerEffects.GetWorldStacks(RogueLikeEffectType.Crowded);
        spawnRate = Math.Max((int)(spawnRate / multiplier), 1);
        maxSpawns = (int)MathF.Ceiling(maxSpawns * multiplier);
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