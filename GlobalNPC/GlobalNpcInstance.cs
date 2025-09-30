using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using System.IO;
using System.Text;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CursedAscension;

public class GlobalNpcInstance : GlobalNPC
{
    public override bool InstancePerEntity => true;
    public bool IfritsWrath = false;
    public bool Shiva = false;
    public bool hasBossRevived = false;
    public bool IsElite = false;

    public override void ResetEffects(NPC npc)
    {
        IfritsWrath = false;
        Shiva = false;
    }


    public override bool CheckDead(NPC npc)
    {
        if (npc.boss)
        {
            if (CursedAscensionSystem.WorldEffects.ContainsKey(RogueLikeEffectType.RespawnBoss))
            {
                if (npc.life <= 0 && !hasBossRevived)
                {
                    npc.life = npc.lifeMax;
                    hasBossRevived = true;
                    return false;
                }
            }
        }
        return base.CheckDead(npc);
    }

    public override void OnSpawn(NPC npc, IEntitySource source)
    {
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.EliteEnemies, out WorldEffect EliteEnemy))
        {
            if (!npc.friendly && !npc.boss)
            {
                float chance = CAConfigData.EliteEnemyBase + (CAConfigData.EliteEnemyStack * (EliteEnemy.Count - 1));
                if (Main.rand.NextFloat() < chance)
                {
                    npc.lifeMax *= 2;
                    npc.damage *= 2;
                    npc.scale *= 2;
                    npc.color = new Color(100, 0, 0, 128);
                    npc.life = npc.lifeMax;
                    IsElite = true;
                }
            }
        }
        base.OnSpawn(npc, source);
    }
    public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        base.PostDraw(npc, spriteBatch, screenPos, drawColor);
        
        if (IsElite)
        {
            StringBuilder stringBuilder = new();
            stringBuilder.Append($"Elite {npc.TypeName}");
            Vector2 size = FontAssets.MouseText.Value.MeasureString($"Elite {npc.TypeName}");
            Vector2 position = (npc.Top - screenPos) + new Vector2(-size.X / 2f, -size.Y / 2) + new Vector2(0, -npc.Size.Y - 20); ;
            spriteBatch.DrawString(FontAssets.MouseText.Value, stringBuilder, position + Vector2.One, Color.Black);
            spriteBatch.DrawString(FontAssets.MouseText.Value, stringBuilder, position, Color.White);
        }
    }

    public override void PostAI(NPC npc)
    {
        if (Shiva)
        {
            npc.velocity *= CAConfigData.ShivaSlowMultiplier;
        }
        base.PostAI(npc);
    }


    public override void UpdateLifeRegen(NPC npc, ref int damage)
    {
        if (IfritsWrath)
        {
            if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.FlammableMobs, out WorldEffect value))
            {
                npc.lifeRegen -= value.Count * 2 * CAConfigData.IfritDps;
                if (damage < value.Count * CAConfigData.IfritDps)
                {
                    damage = value.Count * CAConfigData.IfritDps;
                }
            }
        }
    }

    public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
    {
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.Misfire, out WorldEffect misfire))
        {
            float chance = CAConfigData.MisfireBaseChance + (CAConfigData.MisfirePerStack * misfire.Count);
            if (Main.rand.NextFloat() < chance)
            {
                modifiers.FinalDamage *= 0;
                CombatText.NewText(npc.getRect(), Microsoft.Xna.Framework.Color.Red, "Oops");
            }
        }

    }

    public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
    {
        if (CursedAscensionSystem.WorldEffects.TryGetValue(RogueLikeEffectType.Misfire, out WorldEffect misfire))
        {
            float chance = CAConfigData.MisfireBaseChance + (CAConfigData.MisfirePerStack * misfire.Count);
            if (Main.rand.NextFloat() < chance)
            {
                modifiers.FinalDamage *= 0;
                CombatText.NewText(npc.getRect(), Microsoft.Xna.Framework.Color.Red, "Oops");
            }
        }
    }
}