using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader.UI;
namespace CursedAscension;

public class EffectLine : UIText
{
    const float TooltipWidth = 400f;
    readonly string tooltip;

    public EffectLine(WorldEffect effect) : base($"{EffectLibrary.EffectNames.GetValueOrDefault(effect.Effect.EffectType, "Name not found")} : {effect.Effect.GetStackText(effect.Count) ?? effect.Count.ToString()}")
    {
        tooltip = EffectLibrary.GetEffectText(effect.Effect.EffectType, effect.Count);
        TextColor = SelectionUICanvas.GetRarityColor(effect.Effect.Rarity);
    }

    public EffectLine(EffectDefinition effect) : base(EffectLibrary.EffectNames.GetValueOrDefault(effect.EffectType, "Name not found"))
    {
        if (effect.GetStackText(Main.LocalPlayer.GetStacks(effect.EffectType)) is string stackText)
        {
            SetText($"{Text} : {stackText}");
        }
        tooltip = EffectLibrary.GetEffectText(effect.EffectType);
        TextColor = SelectionUICanvas.GetRarityColor(effect.Rarity);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        if (IsMouseHovering)
        {
            UICommon.TooltipMouseText(FontAssets.MouseText.Value.CreateWrappedText(tooltip, TooltipWidth));
        }
    }
}
