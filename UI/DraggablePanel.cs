using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
namespace CursedAscension;

// from https://github.com/tModLoader/tModLoader/blob/stable/ExampleMod/Common/UI/ExampleCoinsUI/ExampleDraggableUIPanel.cs
public class DraggableUIPanel : UIPanel
{
    public bool Disabled { get; private set; } = false;
    Vector2 offset;
    bool dragging;

    public void Disable()
    {
        Disabled = true;
        IgnoresMouseInteraction = true;
    }

    public void Enable()
    {
        Disabled = false;
        IgnoresMouseInteraction = false;
    }

    public void Toggle()
    {
        Disabled = !Disabled;
        IgnoresMouseInteraction = !IgnoresMouseInteraction;
    }


    public override void LeftMouseDown(UIMouseEvent evt)
    {
        if (Disabled)
        {
            return;
        }
        base.LeftMouseDown(evt);

        if (ContainsPoint(evt.MousePosition))
        {
            DragStart(evt);
        }
    }

    public override void LeftMouseUp(UIMouseEvent evt)
    {
        if (Disabled)
        {
            return;
        }
        base.LeftMouseUp(evt);
        if (ContainsPoint(evt.MousePosition))
        {
            DragEnd(evt);
        }
    }

    void DragStart(UIMouseEvent evt)
    {
        Vector2 panelPosition = GetDimensions().Position();
        offset = evt.MousePosition - panelPosition;

        float clampedX = Math.Clamp(offset.X, 0, Main.screenWidth);
        float clampedY = Math.Clamp(offset.Y, 0, Main.screenHeight);
        offset.X = clampedX;
        offset.Y = clampedY;
        dragging = true;
    }

    void DragEnd(UIMouseEvent evt)
    {

        Vector2 endMousePosition = evt.MousePosition;
        float clampedX = Math.Clamp(endMousePosition.X, 0, Main.screenWidth);
        float clampedY = Math.Clamp(endMousePosition.Y, 0, Main.screenHeight);
        dragging = false;

        Left.Set(clampedX - offset.X, 0f);
        Top.Set(clampedY - offset.Y, 0f);

        Recalculate();
    }

    public override void Update(GameTime gameTime)
    {
        if (Disabled)
        {
            return;
        }
        base.Update(gameTime);

        if (ContainsPoint(Main.MouseScreen))
        {
            Main.LocalPlayer.mouseInterface = true;
        }

        if (dragging)
        {
            float clampedX = Utils.Clamp(Main.mouseX, 0, Main.screenWidth - Width.Pixels);
            float clampedY = Utils.Clamp(Main.mouseY, 0, Main.screenHeight - Height.Pixels);

            Left.Set(clampedX - offset.X, 0f);
            Top.Set(clampedY - offset.Y, 0f);
            Recalculate();
        }

        var parentSpace = Parent.GetDimensions().ToRectangle();
        if (!GetDimensions().ToRectangle().Intersects(parentSpace))
        {
            Left.Pixels = Utils.Clamp(Left.Pixels, 0, parentSpace.Right - Width.Pixels);
            Top.Pixels = Utils.Clamp(Top.Pixels, 0, parentSpace.Bottom - Height.Pixels);
            Recalculate();
        }
    }


    public override void Draw(SpriteBatch spriteBatch)
    {
        if (Disabled)
        {
            return;
        }
        base.Draw(spriteBatch);
    }
}