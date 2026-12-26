using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;
namespace CursedAscension;

public class EffectChooser : UITextList
{
    public EffectChooser() : base(null)
    {
        getLines = GetTypeLines;
    }

    public void Open()
    {
        Enable();
        Show(GetTypeLines);
    }

    // Lines are clicked here, so the panel can't be dragged by them
    public override void LeftMouseDown(UIMouseEvent evt)
    {
    }

    void Show(Func<IEnumerable<UIText>> newLines)
    {
        getLines = newLines;
        UpdateList();
        scrollbar.ViewPosition = 0f;
    }

    IEnumerable<UIText> GetTypeLines()
    {
        yield return AddClick(new UIText("Buffs") { TextColor = Color.LightGreen }, () => Show(() => GetEffectLines(RewardType.Talent)));
        yield return AddClick(new UIText("Curses") { TextColor = Color.Salmon }, () => Show(() => GetEffectLines(RewardType.Curse)));
        yield return AddClick(new UIText("Close"), Disable);
    }

    IEnumerable<UIText> GetEffectLines(RewardType rewardType)
    {
        return GetChoices(rewardType).Select(effect => AddClick(new EffectLine(effect), () => Choose(effect)))
            .Prepend(AddClick(new UIText("< Back"), () => Show(GetTypeLines)));
    }

    public static List<EffectDefinition> GetChoices(RewardType rewardType)
    {
        return EffectLibrary.SortByRarity(EffectLibrary.AllEffects.Values, effect => effect)
            .Where(effect => effect.RewardType == rewardType && effect.Rarity != EffectRarity.Debug).ToList();
    }

    static UIText AddClick(UIText line, Action onClick)
    {
        line.OnLeftClick += (_, _) => onClick();
        return line;
    }

    void Choose(EffectDefinition effect)
    {
        Disable();
        ModContent.GetInstance<CursedAscensionSystem>().ChooseCheat(Main.LocalPlayer, effect);
    }
}
