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
    public bool IsFrozen = false;
    public bool hasBossRevived = false;
    public bool IsElite = false;
    int distractedPlayer = -1;
    Vector2 distractedPlayerPosition;

    public override void ResetEffects(NPC npc)
    {
        IfritsWrath = false;
        Shiva = false;
        IsFrozen = false;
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
                    npc.netUpdate = true;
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
                    MakeElite(npc);
                }
            }
        }
        base.OnSpawn(npc, source);
    }

    void MakeElite(NPC npc)
    {
        bool isFullHealth = npc.life == npc.lifeMax;
        npc.lifeMax *= 2;
        npc.damage *= 2;
        npc.scale *= 2;
        npc.color = new Color(100, 0, 0, 128);
        if (isFullHealth)
        {
            npc.life = npc.lifeMax;
        }
        IsElite = true;
    }

    public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
    {
        bitWriter.WriteBit(IsElite);
    }

    public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
    {
        if (bitReader.ReadBit() && !IsElite)
        {
            MakeElite(npc);
        }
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

    public override bool PreAI(NPC npc)
    {
        if (IsFrozen)
        {
            npc.velocity.X = 0f;
            if (npc.noGravity)
            {
                npc.velocity.Y = 0f;
            }
            return false;
        }
        ChaseDecoy(npc);
        return base.PreAI(npc);
    }

    void ChaseDecoy(NPC npc)
    {
        if (npc.friendly || npc.CountsAsACritter)
        {
            return;
        }
        foreach (Player player in Main.ActivePlayers)
        {
            BossRewardPlayer modPlayer = player.GetModPlayer<BossRewardPlayer>();
            if (modPlayer.DecoyTime > 0 && npc.WithinRange(modPlayer.DecoyCenter, 1000f) && !Enemies.IsBoss(npc))
            {
                distractedPlayer = player.whoAmI;
                distractedPlayerPosition = player.position;
                player.Center = modPlayer.DecoyCenter;
                npc.target = player.whoAmI;
                return;
            }
        }
    }

    public override bool CanHitPlayer(NPC npc, Player target, ref int cooldownSlot)
    {
        return !IsFrozen;
    }

    public override void PostAI(NPC npc)
    {
        if (distractedPlayer != -1)
        {
            Main.player[distractedPlayer].position = distractedPlayerPosition;
            distractedPlayer = -1;
        }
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
            int dps = PlayerEffects.GetHighestStacks(RogueLikeEffectType.FlammableMobs) * CAConfigData.IfritDps;
            npc.lifeRegen -= 2 * dps;
            if (damage < dps)
            {
                damage = dps;
            }
        }
    }
}
