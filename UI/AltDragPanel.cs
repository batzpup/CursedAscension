using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
namespace CursedAscension;

public abstract class AltDragPanel : DraggableUIPanel
{
    static bool IsAltHeld => Main.keyState.IsKeyDown(Keys.LeftAlt) || Main.keyState.IsKeyDown(Keys.RightAlt);

    protected bool CanDrag => IsDragging || IsAltHeld;

    protected abstract Vector2 GetSavedPosition(CAModConfigClient config);
    protected abstract void SavePosition(CAModConfigClient config, Vector2 position);
    protected virtual Vector2 GetDefaultPosition(CalculatedStyle parent) => Vector2.Zero;

    public override bool ContainsPoint(Vector2 point)
    {
        return !Disabled && (CanDrag ? base.ContainsPoint(point) : Elements.Any(element => element.ContainsPoint(point)));
    }

    public override void LeftMouseDown(UIMouseEvent evt)
    {
        if (IsAltHeld)
        {
            base.LeftMouseDown(evt);
        }
    }

    public override void LeftMouseUp(UIMouseEvent evt)
    {
        bool wasDragging = IsDragging;
        base.LeftMouseUp(evt);
        if (wasDragging)
        {
            CalculatedStyle parent = Parent.GetDimensions();
            CAModConfigClient config = ModContent.GetInstance<CAModConfigClient>();
            SavePosition(config, GetDimensions().Position() / new Vector2(parent.Width, parent.Height));
            config.SaveChanges();
        }
    }

    public override void Update(GameTime gameTime)
    {
        foreach (UIElement element in Elements)
        {
            element.IgnoresMouseInteraction = CanDrag;
        }
        base.Update(gameTime);
        if (!Disabled && !IsDragging)
        {
            CalculatedStyle parent = Parent.GetDimensions();
            Vector2 saved = GetSavedPosition(ModContent.GetInstance<CAModConfigClient>());
            MoveTo(saved == Vector2.Zero ? GetDefaultPosition(parent) : saved * new Vector2(parent.Width, parent.Height));
        }
    }

    protected void Resize(float width, float height)
    {
        width += PaddingLeft + PaddingRight;
        height += PaddingTop + PaddingBottom;
        if (Math.Abs(Width.Pixels - width) > 0.5f || Math.Abs(Height.Pixels - height) > 0.5f)
        {
            Width.Set(width, 0f);
            Height.Set(height, 0f);
            Recalculate();
        }
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        if (CanDrag)
        {
            base.DrawSelf(spriteBatch);
        }
    }
}
