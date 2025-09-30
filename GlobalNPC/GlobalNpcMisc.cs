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
            if (!npc.friendly && !npc.boss)
            {
                if (!(source is DuplicateSource))
                {
                    return;
                }
                for (int i = 0; i < CAConfigData.SwarmSpawnCount; i++)
                {
                    float randomX = Main.rand.NextFloat(-9, 10);
                    NPC.NewNPC(
                        new DuplicateSource(source),
                        (int)(npc.position.X + randomX),
                        (int)npc.position.Y,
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