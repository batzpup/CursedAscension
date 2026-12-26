using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
namespace CursedAscension;

public class SelectionUICanvas : UIState
{
    EffectPanel[] EffectDisplays = new EffectPanel[5];
    UiButton[] selectButtons = new UiButton[5];
    UiButton[] banButtons = new UiButton[5];
    UiButton rerollButton;
    UiButton laterButton;
    UIText header;
    const int MaxCount = 5;
    const float BoxWidth = 274f;
    const float MinBoxWidthPercent = 1f / 7f;
    const float MaxBoxWidthPercent = 0.19f;
    int shownCount;

    // Buttons ignore clicks for a moment after appearing, so attacking doesn't pick one by accident
    const int InputDelayMs = 750;
    static long inputEnabledAt;
    static bool AcceptsInput => Environment.TickCount64 >= inputEnabledAt;

    public override void OnInitialize()
    {
        for (int i = 0; i < MaxCount; i++)
        {
            EffectDisplays[i] = new EffectPanel();
            EffectDisplays[i].Id = i;
            EffectDisplays[i].HAlign = 0f;
            EffectDisplays[i].VAlign = 0f;
            EffectDisplays[i].Height.Set(0, 0.72f);
            EffectDisplays[i].Top.Set(0, 0.15f);

            EffectDisplays[i].isActive = false;
            EffectDisplays[i].effectName.SetText($"My name is what?");
            EffectDisplays[i].effectRarity.SetText($"There is no cake");
            EffectDisplays[i].effectText.SetText($"I am panel {i + 1}\n");

            EffectDisplays[i].Append(EffectDisplays[i].effectName);
            EffectDisplays[i].Append(EffectDisplays[i].effectRarity);
            EffectDisplays[i].Append(EffectDisplays[i].effectScope);
            EffectDisplays[i].Append(EffectDisplays[i].effectText);
            Append(EffectDisplays[i]);

            EffectPanel panel = EffectDisplays[i];
            selectButtons[i] = new UiButton("Select");
            selectButtons[i].SetPos(0, 0, 0, 0.885f);
            selectButtons[i].OnLeftClick += (_, _) => Select(panel);
            Append(selectButtons[i]);

            banButtons[i] = new UiButton("Ban") {
                NormalColor = Color.Firebrick,
                HoverColor = Color.Red
            };
            banButtons[i].SetPos(0, 0, 0, 0.885f);
            banButtons[i].OnLeftClick += (_, _) => Ban(panel);
            Append(banButtons[i]);
        }

        header = new UIText("", 1.2f) {
            HAlign = 0.5f,
            Top = new(0, 0.03f)
        };
        Append(header);

        rerollButton = new UiButton("Reroll");
        rerollButton.HAlign = 0.5f;
        rerollButton.SetPos(-80, 0, 0, 0.075f);
        rerollButton.SetSize(120, 40);
        rerollButton.OnLeftClick += Reroll;
        Append(rerollButton);

        laterButton = new UiButton("Decide later");
        laterButton.HAlign = 0.5f;
        laterButton.SetPos(80, 0, 0, 0.075f);
        laterButton.SetSize(120, 40);
        laterButton.OnLeftClick += DecideLater;
        Append(laterButton);

        shownCount = MaxCount;
        Recalculate();
    }

    public override void Recalculate()
    {
        base.Recalculate();
        if (shownCount > 0)
        {
            LayoutPanels();
            base.Recalculate();
        }
    }

    void LayoutPanels()
    {
        float boxWidth = Math.Clamp(BoxWidth / GetDimensions().Width, MinBoxWidthPercent, MaxBoxWidthPercent);
        float padding = (1f - boxWidth * shownCount) / (shownCount + 1);
        for (int i = 0; i < shownCount; i++)
        {
            EffectDisplays[i].Width.Set(0, boxWidth);
            EffectDisplays[i].Left.Set(0, padding + (boxWidth + padding) * i);
            selectButtons[i].SetSize(-4, 40, boxWidth / 2f);
            selectButtons[i].Left = EffectDisplays[i].Left;
            banButtons[i].SetSize(-4, 40, boxWidth / 2f);
            banButtons[i].Left.Set(4, EffectDisplays[i].Left.Percent + boxWidth / 2f);
        }
    }


    public override void OnDeactivate()
    {
        base.OnDeactivate();
        if (Main.netMode == NetmodeID.SinglePlayer)
        {
            Main.gamePaused = false;
        }
    }

    public void UpdateSelectionValues(PendingReward reward, PlayerProgress progress)
    {
        List<EffectDefinition> effects = reward.Offer;
        int count = Math.Min(effects.Count, MaxCount);
        header.SetText($"Choose a {reward.RewardType.ToString().ToLower()}    Rerolls: {progress.Rerolls}    Bans: {progress.Bans}");
        rerollButton.Disabled = progress.Rerolls <= 0;
        laterButton.Disabled = reward.RewardType == RewardType.Curse;
        inputEnabledAt = Environment.TickCount64 + InputDelayMs;
        for (int i = 0; i < MaxCount; i++)
        {
            selectButtons[i].Disabled = i >= count;
            banButtons[i].Disabled = i >= count || !ModContent.GetInstance<CursedAscensionSystem>().CanBan(Main.LocalPlayer, effects[i]);
            if (i < count)
            {
                EffectDisplays[i].isActive = true;
                EffectDisplays[i].currentEffect = effects[i];

                RogueLikeEffectType type = effects[i].EffectType;
                InGameLog.Debug($"Index: {i}");
                InGameLog.Debug($"Effect type: {type.ToString()}");
                
                
                EffectDisplays[i].effectName.SetText(EffectLibrary.EffectNames.GetValueOrDefault(type,"Name not found" ));
                string text = EffectLibrary.GetEffectText(type);
                if (effects[i].Rarity == EffectRarity.Plague)
                {
                    text += "\n\nTaking a plague skips your next curse";
                }
                EffectDisplays[i].effectText.SetText(text);
                string rarityText = effects[i].Rarity == EffectRarity.Debuff ? "Curse" : effects[i].Rarity.ToString();
                string stackText = effects[i].GetStackText(Main.LocalPlayer.GetStacks(type));
                EffectDisplays[i].effectRarity.SetText(stackText == null ? rarityText : $"{rarityText} - {stackText} stacks");
                EffectDisplays[i].effectScope.SetText(GetScopeText(effects[i].Scope));
                EffectDisplays[i].effectScope.TextColor = effects[i].Scope == EffectScope.World ? Color.Gold : Color.LightSkyBlue;
                EffectDisplays[i].effectName.TextColor = GetRarityColor(effects[i].Rarity);
                EffectDisplays[i].effectRarity.TextColor = GetRarityColor(effects[i].Rarity);
            }
            else
            {
                EffectDisplays[i].isActive = false;
            }
        }
        shownCount = count;
        Recalculate();
    }


    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        PlayerInput.LockVanillaMouseScroll("CursedAscension/ScrollListA");
    }


    static string GetScopeText(EffectScope scope)
    {
        return scope == EffectScope.World ? "World: affects everyone" : "Personal: only affects you";
    }

    public static Color GetRarityColor(EffectRarity rarity)
    {
        return rarity switch {
            EffectRarity.Uncommon => Color.LightGreen,
            EffectRarity.Rare => Color.DeepSkyBlue,
            EffectRarity.Epic => Color.Violet,
            EffectRarity.Legendary => Color.Orange,
            EffectRarity.Boss => Color.Gold,
            EffectRarity.Debuff => Color.Salmon,
            EffectRarity.Plague => Color.Red,
            _ => Color.White
        };
    }

    void Reroll(UIMouseEvent evt, UIElement listeningElement)
    {
        if (AcceptsInput)
        {
            ModContent.GetInstance<CursedAscensionSystem>().RerollOffer(Main.LocalPlayer);
        }
    }

    void Ban(EffectPanel panel)
    {
        if (AcceptsInput && panel.isActive && panel.currentEffect != null)
        {
            ModContent.GetInstance<CursedAscensionSystem>().BanEffect(Main.LocalPlayer, panel.currentEffect);
        }
    }

    void DecideLater(UIMouseEvent evt, UIElement listeningElement)
    {
        if (AcceptsInput)
        {
            ModContent.GetInstance<CursedAscensionSystem>().DeferRewards(Main.LocalPlayer);
        }
    }

    void Select(EffectPanel panel)
    {
        if (!AcceptsInput || !panel.isActive || panel.currentEffect == null)
        {
            return;
        }
        InGameLog.Debug($"Power Selected: {panel.currentEffect.EffectType}");
        SoundEngine.PlaySound(SoundID.MenuClose);
        ModContent.GetInstance<UiSystem>().HideSelectionUI();
        ModContent.GetInstance<CursedAscensionSystem>().OnEffectChosen(Main.LocalPlayer, panel.currentEffect);
    }


    public void EmptyPowerData()
    {
        foreach (EffectPanel item in EffectDisplays)
        {
            item.Id = -1;
            item.currentEffect = null;
            item.effectName.SetText(string.Empty);
            item.effectRarity.SetText(string.Empty);
            item.effectScope.SetText(string.Empty);
            item.effectText.SetText(string.Empty);
        }
    }
}

public class EffectPanel : UIPanel
{
    public int Id = -1;
    public EffectDefinition currentEffect = EffectLibrary.AllEffects[RogueLikeEffectType.Debug];
    public bool isActive = false;
    Texture2D _whitePixel;
    const float TextSpacing = 14f;
    const float MinTextScale = 0.6f;

    public UIText effectName = new UIText("") {

        IsWrapped = true,
        Width = StyleDimension.Fill,
        HAlign = 0.5f
    };

    public UIText effectRarity = new UIText("") {
        IsWrapped = true,
        Width = StyleDimension.Fill,
        HAlign = 0.5f
    };


    public UIText effectScope = new UIText("") {
        IsWrapped = true,
        Width = StyleDimension.Fill,
        HAlign = 0.5f
    };

    public UIText effectText = new UIText("") {
        TextOriginX = 0f,
        IsWrapped = true,
        Width = StyleDimension.Fill
    };

    public override void Recalculate()
    {
        base.Recalculate();
        float scale = 1f;
        while (StackTexts(scale) > GetInnerDimensions().Height && scale > MinTextScale)
        {
            scale -= 0.05f;
        }
        base.Recalculate();
    }

    float StackTexts(float scale)
    {
        float top = TextSpacing;
        foreach (UIText text in new[] { effectName, effectRarity, effectScope, effectText })
        {
            text.SetText(text.Text, scale, false);
            text.Top.Set(top, 0f);
            top += text.MinHeight.Pixels - text.WrappedTextBottomPadding * scale + TextSpacing;
        }
        return top;
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (!isActive)
            return;
        base.Draw(spriteBatch);

    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {

        base.DrawSelf(spriteBatch);

        if (_whitePixel == null)
        {
            _whitePixel = new Texture2D(Main.graphics.GraphicsDevice, 1, 1);
            _whitePixel.SetData(new[] { Color.White });
        }

        CalculatedStyle dims = GetInnerDimensions();
        Rectangle hitbox = new Rectangle
        (
            (int)dims.X,
            (int)dims.Y,
            (int)dims.Width,
            (int)dims.Height
        );

        if (ContainsPoint(Main.MouseScreen))
        {
            Main.LocalPlayer.mouseInterface = true;
        }
        spriteBatch.Draw(_whitePixel, hitbox, new Color(0, 0, 0, 100));
    }
}
