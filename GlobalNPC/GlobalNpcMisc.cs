using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CursedAscension;

public class GlobalNpcMisc : GlobalNPC
{

    public override void OnKill(NPC npc)
    {
        if (npc.boss && !BossInfo.HasOtherParts(npc))
        {
            ModContent.GetInstance<CursedAscensionSystem>().OnBossKilled(npc);
        }
        if (npc.AnyInteractions() && !npc.SpawnedFromStatue)
        {
            ModContent.GetInstance<SideObjectiveSystem>().AddProgress<KillObjective>(KillObjective.GetBannerMob(npc));
        }
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.HardmodeEnemies))
        {
            if (Main.rand.NextFloat() < CAConfigData.HardmodeEnemyChance)
            {
                int mobToSpawn = Main.rand.Next(0, CursedAscensionSystem.HardmodeMobs.Count);
                NPC.NewNPC(npc.GetSource_FromThis(), (int)npc.position.X, (int)npc.position.Y, CursedAscensionSystem.HardmodeMobs[mobToSpawn]);
            }
        }
    }

  

    public override void OnSpawn(NPC npc, IEntitySource source)
    {
        if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.Swarm))
        {
            if (!npc.friendly && !npc.boss && !npc.CountsAsACritter)
            {
                // Only natural spawns, this skips our own duplicates as well as worm segments and boss parts
                if (source is not EntitySource_SpawnNPC)
                {
                    return;
                }
                for (int i = 0; i < CAConfigData.SwarmSpawnCount; i++)
                {
                    float randomX = Main.rand.NextFloat(-9, 10);
                    NPC.NewNPC(
                        new DuplicateSource(source),
                        (int)(npc.Center.X + randomX),
                        (int)npc.Bottom.Y,
                        npc.type
                    );
                }
            }
        }

    }

    public class DuplicateSource : IEntitySource
    {
        public IEntitySource Parent { get; }
        public DuplicateSource(IEntitySource parent) => Parent = parent;

        public string Context { get; set; }
    }
}