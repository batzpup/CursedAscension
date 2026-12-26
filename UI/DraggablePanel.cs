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
    protected bool IsDragging { get; private set; }

    public void Disable()
    {
        Disabled = true;
        IsDragging = false;
        IgnoresMouseInteraction = true;
    }

    public void Enable()
    {
        Disabled = false;
        IgnoresMouseInteraction = false;
    }

    public void Toggle()
    {
        if (Disabled)
        {
            Enable();
        }
        else
        {
            Disable();
        }
    }


    public override void LeftMouseDown(UIMouseEvent evt)
    {
        if (Disabled)
        {
            return;
        }
        base.LeftMouseDown(evt);

        // Clicks bubble up from children, dragging the scrollbar shouldn't move the panel
        if (evt.Target is not UIScrollbar && ContainsPoint(evt.MousePosition))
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
        IsDragging = false;
    }

    void DragStart(UIMouseEvent evt)
    {
        Vector2 panelPosition = GetDimensions().Position();
        offset = evt.MousePosition - panelPosition;

        float clampedX = Math.Clamp(offset.X, 0, Main.screenWidth);
        float clampedY = Math.Clamp(offset.Y, 0, Main.screenHeight);
        offset.X = clampedX;
        offset.Y = clampedY;
        IsDragging = true;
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

        if (IsDragging)
        {
            MoveTo(Main.MouseScreen - offset);
        }
        else
        {
            MoveTo(GetDimensions().Position());
        }
    }


    // Moves the panel while keeping all of it on screen
    protected void MoveTo(Vector2 position)
    {
        CalculatedStyle parent = Parent.GetDimensions();
        CalculatedStyle panel = GetDimensions();
        float x = Math.Clamp(position.X, 0, Math.Max(0, parent.Width - panel.Width));
        float y = Math.Clamp(position.Y, 0, Math.Max(0, parent.Height - panel.Height));
        float floatTolerance = 0.5f;
        if (Math.Abs(x - panel.X) < floatTolerance && Math.Abs(y - panel.Y) < floatTolerance)
        {
            return;
        }
        Left.Set(x, 0f);
        Top.Set(y, 0f);
        Recalculate();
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