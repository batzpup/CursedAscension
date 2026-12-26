using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
namespace CursedAscension;

public static class Enemies
{
    public static bool IsBoss(NPC npc)
    {
        return npc.boss || npc.realLife != -1 || NPCID.Sets.ShouldBeCountedAsBoss[npc.type] || BossInfo.Find(npc.type) != null;
    }

    public static IEnumerable<NPC> GetNearest(NPC target, int tiles)
    {
        return GetInRange(target.Center, tiles).Where(npc => npc.whoAmI != target.whoAmI).OrderBy(npc => npc.DistanceSQ(target.Center));
    }

    public static void Zap(Player player, Vector2 from, NPC npc, int damage)
    {
        for (float i = 0; i < 1f; i += 0.05f)
        {
            Dust.NewDustPerfect(Vector2.Lerp(from, npc.Center, i), DustID.Electric, Vector2.Zero).noGravity = true;
        }
        player.ApplyDamageToNPC(npc, damage, 0f, player.direction);
    }

    public static List<NPC> GetInRange(Vector2 center, int tiles)
    {
        List<NPC> enemies = new();
        foreach (NPC npc in Main.ActiveNPCs)
        {
            if (npc.CanBeChasedBy() && npc.WithinRange(center, tiles * 16))
            {
                enemies.Add(npc);
            }
        }
        return enemies;
    }
}
