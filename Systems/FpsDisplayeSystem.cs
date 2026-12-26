using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
namespace CursedAscension;

public class FpsDisplaySystem : ModSystem
{
    public override void PostDrawInterface(SpriteBatch spriteBatch)
    {
        if (!CursedAscensionSystem.IsDebug)
        {
            return;
        }
        int fps = Main.frameRate;
        string text = $"FPS: {fps}";
        Vector2 position = new Vector2(10, 10); // top-left corner

        Utils.DrawBorderString(spriteBatch, text, position, Color.White);
    }
}