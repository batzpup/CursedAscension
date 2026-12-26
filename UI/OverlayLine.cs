using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader.UI;
using Terraria.UI;
namespace CursedAscension;

public class OverlayLine : UIElement
{
    public const float LineHeight = 24f;
    const float TextLeft = 22f;
    readonly UIImageButton eye = new(TextureAssets.InventoryTickOn) { VAlign = 0.5f };
    readonly UIText text = new("") { VAlign = 0.5f };
    string key;
    bool isHidden;

    public OverlayLine(Action<string> toggle)
    {
        Height.Set(LineHeight, 0f);
        eye.SetVisibility(1f, 0.7f);
        eye.OnLeftClick += (_, _) => toggle(key);
        text.Left.Set(TextLeft, 0f);
        Append(eye);
        Append(text);
    }

    public override bool ContainsPoint(Vector2 point) => eye.ContainsPoint(point);

    public void SetLine(string key, string newText, bool isHidden, float top)
    {
        this.key = key;
        this.isHidden = isHidden;
        eye.SetImage(isHidden ? TextureAssets.InventoryTickOff : TextureAssets.InventoryTickOn);
        text.TextColor = isHidden ? Color.Gray : Color.White;
        if (text.Text != newText || Top.Pixels != top)
        {
            text.SetText(newText);
            Width.Set(TextLeft + text.MinWidth.Pixels, 0f);
            Top.Set(top, 0f);
            Recalculate();
        }
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        if (eye.IsMouseHovering)
        {
            UICommon.TooltipMouseText(isHidden ? "Show" : "Hide, open your inventory to show it again");
        }
    }
}
