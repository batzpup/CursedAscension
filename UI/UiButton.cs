using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
namespace CursedAscension;

public class UiButton : UITextPanel<string>
{
    public Color NormalColor = Color.CornflowerBlue;
    public Color HoverColor = Color.LightGreen;

    public bool Disabled = false;

    public UiButton(string text, float textScale = 1, bool large = false) : base(text, textScale, large)
    {
        Width.Set(200f, 0);
        Height.Set(40f, 0);

    }

    public void SetPos(float xPix, float yPix, float xPer = 0, float yPer = 0)
    {
        Left.Set(xPix, xPer);
        Top.Set(yPix, yPer);

    }

    public void SetSize(float widthPix, float heightPix, float widthPer = 0, float heightPer = 0)
    {
        Width.Set(widthPix, widthPer);
        Height.Set(heightPix, heightPer);
    }

    public override bool ContainsPoint(Vector2 point)
    {
        if (Disabled)
        {
            return false;
        }
        return base.ContainsPoint(point);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        BackgroundColor = NormalColor;
        if (!IgnoresMouseInteraction && ContainsPoint(Main.MouseScreen))
        {
            BackgroundColor = HoverColor;
            Main.LocalPlayer.mouseInterface = true;
        }
        base.DrawSelf(spriteBatch);
    }


    public override void Update(GameTime gameTime)
    {
        if (Disabled)
        {
            return;
        }
        base.Update(gameTime);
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

public class UIClickableButton : UIElement
{
    // 1
    object _text;
    MouseEvent _clickAction;
    UIPanel _uiPanel;
    UIText _uiText;


    readonly Color normalColor = Color.CornflowerBlue;
    readonly Color hoverColor = Color.LightGreen;

    // 2
    public string Text
    {
        get => _uiText?.Text ?? string.Empty; // 3
        set => _text = value;
    }

    public UIClickableButton(object text, MouseEvent clickAction) : base()
    {
        // 4
        _text = text?.ToString() ?? string.Empty;
        _clickAction = clickAction;
    }

    public override void OnInitialize()
    {
        _uiPanel = new UIPanel(); // 5
        _uiPanel.Width = StyleDimension.Fill; // 5
        _uiPanel.Height = StyleDimension.Fill; // 5
        Append(_uiPanel);

        _uiText = new UIText(""); // 6
        _uiText.VAlign = _uiText.HAlign = 0.5f; // 6
        _uiPanel.Append(_uiText);
        _uiPanel.OnLeftClick += _clickAction; // 7
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        _uiPanel.BackgroundColor = normalColor;
        if (ContainsPoint(Main.MouseScreen))
        {
            _uiPanel.BackgroundColor = hoverColor;
            Main.LocalPlayer.mouseInterface = true;
        }
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime); // Propagate update to child elements.
        if (_text != null)
        {
            // 8
            _uiText.SetText(_text.ToString());
            _text = null;
            Recalculate(); // 9
            base.MinWidth = _uiText.MinWidth; // 9
            base.MinHeight = _uiText.MinHeight; // 9
        }

    }
}