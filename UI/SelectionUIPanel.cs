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
    const int MaxCount = 5;

    public override void OnInitialize()
    {
        float boxWidth = Main.screenWidth / 7f;
        float leftover = Main.screenWidth - (boxWidth * MaxCount);
        float xPadding = leftover / (MaxCount + 1);
        for (int i = 0; i < MaxCount; i++)
        {
            EffectDisplays[i] = new EffectPanel();
            EffectDisplays[i].Id = i;
            EffectDisplays[i].OnLeftMouseDown += SelectPower;

            EffectDisplays[i].HAlign = 0f;
            EffectDisplays[i].VAlign = 0f;
            EffectDisplays[i].Width.Set(boxWidth, 0);
            EffectDisplays[i].Height.Set(0, 0.8f);
            EffectDisplays[i].Left.Set(xPadding + (boxWidth + xPadding) * i, 0);
            EffectDisplays[i].Top.Set((Main.screenHeight * 0.15f), 0);

            EffectDisplays[i].isActive = false;
            EffectDisplays[i].effectName.SetText($"My name is what?");
            EffectDisplays[i].effectRarity.SetText($"There is no cake");
            EffectDisplays[i].effectText.SetText($"I am panel {i + 1}\n");

            EffectDisplays[i].Append(EffectDisplays[i].effectName);
            EffectDisplays[i].Append(EffectDisplays[i].effectRarity);
            EffectDisplays[i].Append(EffectDisplays[i].effectText);
            Append(EffectDisplays[i]);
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

    public void UpdateSelectionValues(List<EffectDefinition> effects, int count = MaxCount)
    {
        if (count > MaxCount)
        {
            count = MaxCount;
        }
        //float boxWidth = Main.screenWidth / 7f;
        //float leftover = Main.screenWidth - (boxWidth * count);
        //float xPadding = leftover / (count + 1);
        for (int i = 0; i < MaxCount; i++)
        {
            if (i < count)
            {
                EffectDisplays[i].isActive = true;
                // EffectDisplays[i].Left.Set(xPadding + (boxWidth + xPadding) * i, 0);
                EffectDisplays[i].currentEffect = effects[i];

                RogueLikeEffectType type = effects[i].EffectType;
                InGameLog.Debug($"Index: {i}");
                InGameLog.Debug($"Effect type: {type.ToString()}");
                
                
                EffectDefinition effectDef = EffectLibrary.AllEffects.GetValueOrDefault(type, new EffectDefinition(RogueLikeEffectType.Debug,RewardType.Curse,false,EffectRarity.Debug));
                EffectDisplays[i].effectName.SetText(EffectLibrary.EffectNames.GetValueOrDefault(type,"Name not found" ));
                EffectDisplays[i].effectText.SetText(EffectLibrary.EffectText.GetValueOrDefault(type, "Text body not found"));
                EffectDisplays[i].effectRarity.SetText(effectDef.Rarity.ToString());
            }
            else
            {

                EffectDisplays[i].isActive = false;
                //  EffectDisplays[i].Left.Set(0, -1f);
            }
        }
    }


    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        base.DrawSelf(spriteBatch);
        PlayerInput.LockVanillaMouseScroll("CursedAscension/ScrollListA");
    }


    void SelectPower(UIMouseEvent evt, UIElement listeningElement)
    {
        EffectPanel pbutton = listeningElement as EffectPanel;
        if (pbutton == null)
        {
            InGameLog.Warn("listening element is no an effect panel ");
            return;
        }
        if (pbutton.currentEffect == null)
        {
            InGameLog.Warn("Panel Effect is null");
            return;
        }
        if (!pbutton.isActive)
            return;
        InGameLog.Debug($"Power Selected: {pbutton.currentEffect.EffectType}");
        CursedAscensionSystem sys = ModContent.GetInstance<CursedAscensionSystem>();
        SoundEngine.PlaySound(SoundID.MenuClose);
        ModContent.GetInstance<UiSystem>().HideSelectionUI();
        sys.OnEffectChosen(Main.LocalPlayer, pbutton.currentEffect);

    }


    public void EmptyPowerData()
    {
        foreach (EffectPanel item in EffectDisplays)
        {
            item.Id = -1;
            item.currentEffect = null;
            item.effectName.SetText(string.Empty);
            item.effectRarity.SetText(string.Empty);
            item.effectText.SetText(string.Empty);
        }
    }


    void ShowAll()
    {
        ModContent.GetInstance<UiSystem>().ShowSelectionUi();
    }
}

public class EffectPanel : UIPanel
{
    public int Id = -1;
    public EffectDefinition currentEffect = EffectLibrary.AllEffects[RogueLikeEffectType.Debug];
    public bool isActive = false;
    Texture2D _whitePixel;

    public UIText effectName = new UIText("") {

        Top = new(0, 0.02f),
        IsWrapped = true,
        Width = StyleDimension.Fill,
        HAlign = 0.5f
    };

    public UIText effectRarity = new UIText("") {
        Top = new(0, 0.07f),
        IsWrapped = true,
        Width = StyleDimension.Fill,
        HAlign = 0.5f
    };


    public UIText effectText = new UIText("") {
        Top = new(0, 0.12f),
        TextOriginX = 0f,
        IsWrapped = true,
        Width = StyleDimension.Fill
    };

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
            Texture2D tex = _whitePixel;
            spriteBatch.Draw
            (
                tex,
                hitbox,
                new Color(128, 0, 0, 100)
            );
            Main.LocalPlayer.mouseInterface = true;
        }
        else
        {
            Texture2D tex = _whitePixel;
            spriteBatch.Draw
            (
                tex,
                hitbox,
                new Color(0, 0, 0, 100)
            );
        }
    }
}