using System;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.UI;
namespace CursedAscension;

public class ButtonBar : AltDragPanel
{
    const float spacing = 10f;
    readonly UiButton[] buttons;
    readonly Func<CAModConfigClient, Vector2> getPosition;
    readonly Action<CAModConfigClient, Vector2> setPosition;
    readonly Func<CalculatedStyle, float, Vector2> getDefault;

    public ButtonBar(Func<CAModConfigClient, Vector2> getPosition, Action<CAModConfigClient, Vector2> setPosition, Func<CalculatedStyle, float, Vector2> getDefault, params UiButton[] buttons)
    {
        this.getPosition = getPosition;
        this.setPosition = setPosition;
        this.getDefault = getDefault;
        this.buttons = buttons;
        SetPadding(6f);
        foreach (UiButton button in buttons)
        {
            Append(button);
        }
    }

    protected override Vector2 GetSavedPosition(CAModConfigClient config) => getPosition(config);
    protected override void SavePosition(CAModConfigClient config, Vector2 position) => setPosition(config, position);
    protected override Vector2 GetDefaultPosition(CalculatedStyle parent) => getDefault(parent, GetDimensions().Width);

    public override void Update(GameTime gameTime)
    {
        if (buttons.All(button => button.Disabled))
        {
            Disable();
            return;
        }
        Enable();
        LayoutButtons();
        base.Update(gameTime);
    }

    // Uses the real widths, as buttons grow to fit their text
    void LayoutButtons()
    {
        float left = 0f;
        foreach (UiButton button in buttons)
        {
            if (button.Left.Pixels != left)
            {
                button.Left.Set(left, 0f);
                button.Recalculate();
            }
            left += button.GetDimensions().Width + spacing;
        }
        Resize(left - spacing, buttons.Max(button => button.GetDimensions().Height));
    }
}
