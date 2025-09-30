using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;
namespace CursedAscension;

public class ButtonsUIState : UIState
{
    UiButton resetButton;
    UiButton talentButton;
    UiButton curseButton;
    UIEffectList talentList;
    UIEffectList curseList;
    CursedAscensionSystem sys;
    Texture2D highlight = null;


    public override void OnInitialize()
    {
        sys = ModContent.GetInstance<CursedAscensionSystem>();
        resetButton = new UiButton("Reset Effects");
        resetButton.SetPos(0, 0, 0.33f, 0.025f);
        resetButton.SetSize(100, 20);
        resetButton.OnLeftClick += ResetEffects;
        Append(resetButton);

        talentButton = new UiButton("Show Talents");
        talentButton.SetPos(0, 0, 0.43f, 0.025f);
        talentButton.SetSize(100, 20);
        talentButton.OnLeftClick += ShowTalents;
        Append(talentButton);

        curseButton = new UiButton("Show Curses");
        curseButton.SetPos(0, 0, 0.53f, 0.025f);
        curseButton.SetSize(100, 20);
        curseButton.OnLeftClick += ShowCurses;
        Append(curseButton);

        talentList = new(RewardType.Talent);
        talentList.Left.Percent = 0.25f;
        talentList.Top.Percent = 0.25f;
        talentList.Width.Set(0, 0.5f);
        talentList.Height.Set(0, 0.5f);
        talentList.Disable();
        Append(talentList);

        curseList = new(RewardType.Curse);
        curseList.Left.Percent = 0.25f;
        curseList.Top.Percent = 0.25f;
        curseList.Width.Set(0, 0.5f);
        curseList.Height.Set(0, 0.5f);
        curseList.Disable();
        Append(curseList);
    }
    
    
    
    
    void ResetEffects(UIMouseEvent evt, UIElement listeningElement)
    {
        ModContent.GetInstance<CursedAscensionSystem>().ResetProgress();
    }

    void ShowTalents(UIMouseEvent evt, UIElement listeningElement)
    {
        curseList.Disable();
        talentList.Toggle();
        if (!talentList.Disabled)
        {
            talentList.UpdateList();
        }
    }

    void ShowCurses(UIMouseEvent evt, UIElement listeningElement)
    {
        talentList.Disable();
        curseList.Toggle();
        if (!curseList.Disabled)
        {
            curseList.UpdateList();
        }
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        base.Draw(spriteBatch); // draw the normal UI first

        // Make the highlight texture if it doesn't exist
        if (highlight == null)
        {
            highlight = new Texture2D(Main.graphics.GraphicsDevice, 1, 1);
            highlight.SetData(new[] { Color.White });
        }

        //DrawElementHighlight(spriteBatch, talentList);
        // DrawElementHighlight(spriteBatch, list);;
        // DrawElementHighlight(spriteBatch, scrollbar);
    }

    void DrawElementHighlight(SpriteBatch spriteBatch, UIElement element)
    {
        if (element == null) return;

        CalculatedStyle dims = element.GetInnerDimensions();
        Rectangle hitbox = new Rectangle(
            (int)dims.X,
            (int)dims.Y,
            (int)dims.Width,
            (int)dims.Height
        );

        Color color = element.ContainsPoint(Main.MouseScreen)
            ? new Color(128, 0, 0, 100)
            : new Color(0, 0, 0, 100);

        spriteBatch.Draw(highlight, hitbox, color);

        if (element.ContainsPoint(Main.MouseScreen))
            Main.LocalPlayer.mouseInterface = true;
    }
}

class UIEffectList : DraggableUIPanel
{
    public UIList list;
    public UIScrollbar scrollbar;
    public RewardType RewardType;

    public UIEffectList(RewardType rewardType)
    {
        RewardType = rewardType;
    }

    public override void OnInitialize()
    {
        base.OnInitialize();
        
        list = new UIList();
        list.Left.Set(20, 0f);
        list.Top.Set(0, 0);
        list.Width.Set(-20, 1f);
        list.Height.Set(0, 1f);

        scrollbar = new UIScrollbar();
        scrollbar.Left.Set(0, 0f);
        scrollbar.Top.Set(0, 0);
        scrollbar.Width.Set(20, 0f);
        scrollbar.Height.Set(0, 1f);


        Append(list);
        Append(scrollbar);

        list.SetScrollbar(scrollbar);

        float height = scrollbar.GetInnerDimensions().Height;
        foreach (var kvp in CursedAscensionSystem.WorldEffects)
        {

            UIText entry = new UIText(kvp.Key.ToString());
            entry.Height.Set(height * 0.1f, 0f);
            entry.Width.Set(0, 1f);
            entry.HAlign = 0;
            list.Add(entry);
        }

    }

    public void UpdateList()
    {
        
        list.Clear();
        float height = scrollbar.GetInnerDimensions().Height;
        foreach (var kvp in CursedAscensionSystem.WorldEffects)
        {
            if (kvp.Value.Effect.RewardType == RewardType)
            {
                UIText entry = new UIText($"{EffectLibrary.EffectNames.GetValueOrDefault(kvp.Key,"Name not found")} : {kvp.Value.Count}");
                entry.Height.Set(height * 0.1f, 0f);
                entry.Width.Set(0, 1f);
                entry.HAlign = 0;
                list.Add(entry);
            }

        }
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
       // DrawDebugHitbox(new BasicDebugDrawer(Main.graphics.GraphicsDevice), 0.5f);

    }
}