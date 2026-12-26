using System.Collections.Generic;
using Terraria;
using Terraria.ID;
namespace CursedAscension;

public class KillObjective : ObjectiveType
{
    public override IEnumerable<int> GetTargets() => WorldProgress.GetKillableMobs();
    public override int GetAmount(int target) => Main.rand.Next(10, 31);
    public override string GetText(int target) => $"Kill {Lang.GetNPCNameValue(target)}";
    public override string SaveTarget(int target) => NPCID.Search.GetName(target);
    public override bool TryLoadTarget(string name, out int target) => NPCID.Search.TryGetId(name, out target);

    public static int GetBannerMob(NPC npc) => Item.BannerToNPC(Item.NPCtoBanner(npc.BannerID()));
}
