using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.UI;
namespace CursedAscension;

public class ButtonsUIState : UIState
{
    UiButton talentButton;
    UiButton curseButton;
    UiButton rewardButton;
    UITextList talentList;
    UITextList curseList;
    UITextList[] lists;
    public EffectChooser EffectChooser;
    public OverlayPanel Overlay;
    CursedAscensionSystem sys;
    Texture2D highlight = null;

    // Right of the inventory
    const float ButtonsMinLeft = 580f;
    const float RewardButtonTop = 14f;
    const float EffectButtonsTop = 64f;


    public override void OnInitialize()
    {
        sys = ModContent.GetInstance<CursedAscensionSystem>();
        talentButton = new UiButton("Show Talents");
        talentButton.SetSize(100, 20);
        talentButton.OnLeftClick += (_, _) => ToggleList(talentList);

        curseButton = new UiButton("Show Curses");
        curseButton.SetSize(100, 20);
        curseButton.OnLeftClick += (_, _) => ToggleList(curseList);

        rewardButton = new UiButton("Rewards");
        rewardButton.SetSize(100, 20);
        rewardButton.OnLeftClick += OpenRewards;

        Append(new ButtonBar(config => config.EffectButtonsPosition, (config, position) => config.EffectButtonsPosition = position,
            (parent, width) => new Vector2(Math.Max(ButtonsMinLeft * UiSystem.GameUiScale / Main.UIScale, (parent.Width - width) / 2f), EffectButtonsTop), talentButton, curseButton));
        Append(new ButtonBar(config => config.RewardButtonPosition, (config, position) => config.RewardButtonPosition = position,
            (parent, width) => new Vector2((parent.Width - width) / 2f, RewardButtonTop), rewardButton));
        Overlay = new OverlayPanel();
        Append(Overlay);

        talentList = AddList(new UITextList(() => GetEffectLines(RewardType.Talent)));
        curseList = AddList(new UITextList(() => GetEffectLines(RewardType.Curse)));
        EffectChooser = AddList(new EffectChooser());
        lists = new[] { talentList, curseList };
    }

    public override void Update(GameTime gameTime)
    {
        // Only show the buttons alongside the inventory
        bool visible = Main.playerInventory;
        talentButton.Disabled = !visible;
        curseButton.Disabled = !visible;
        if (!visible)
        {
            foreach (UITextList list in lists)
            {
                list.Disable();
            }
        }
        UpdateRewardButton();
        base.Update(gameTime);
    }

    void UpdateRewardButton()
    {
        int count = ModContent.GetInstance<CursedAscensionSystem>().GetPendingCount(Main.LocalPlayer.GetModPlayer<RoguelikePlayer>());
        rewardButton.Disabled = count == 0;
        string text = $"Rewards ({count})";
        if (rewardButton.Text != text)
        {
            rewardButton.SetText(text);
            rewardButton.Recalculate();
        }
    }

    void OpenRewards(UIMouseEvent evt, UIElement listeningElement)
    {
        ModContent.GetInstance<CursedAscensionSystem>().OpenRewards(Main.LocalPlayer);
    }

    static IEnumerable<UIText> GetEffectLines(RewardType rewardType)
    {
        ModContent.GetInstance<CursedAscensionSystem>().TryGetProgress(Main.LocalPlayer, out PlayerProgress progress);
        return GetEffectLines("Personal", rewardType, progress?.Effects.Values ?? Enumerable.Empty<WorldEffect>())
            .Concat(GetEffectLines("World", rewardType, CursedAscensionSystem.WorldEffects.Values));
    }

    static IEnumerable<UIText> GetEffectLines(string header, RewardType rewardType, IEnumerable<WorldEffect> effects)
    {
        return EffectLibrary.SortByRarity(effects, effect => effect.Effect).Where(effect => effect.Effect.RewardType == rewardType)
            .Select(effect => new EffectLine(effect))
            .Prepend(new UIText($"--- {header} ---"));
    }

    T AddList<T>(T list) where T : UITextList
    {
        list.Left.Percent = 0.25f;
        list.Top.Percent = 0.25f;
        list.Width.Set(0, 0.5f);
        list.Height.Set(0, 0.5f);
        list.Disable();
        Append(list);
        return list;
    }

    void ToggleList(UITextList toggled)
    {
        foreach (UITextList list in lists)
        {
            if (list != toggled)
            {
                list.Disable();
            }
        }
        toggled.Toggle();
        if (!toggled.Disabled)
        {
            toggled.UpdateList();
        }
    }

    // The overlay is drawn separately, behind the inventory
    protected override void DrawChildren(SpriteBatch spriteBatch)
    {
        foreach (UIElement element in Elements.Where(element => element != Overlay))
        {
            element.Draw(spriteBatch);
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

public class UITextList : DraggableUIPanel
{
    public UIList list;
    public UIScrollbar scrollbar;
    protected Func<IEnumerable<UIText>> getLines;
    const float LineHeight = 50f;

    public UITextList(Func<IEnumerable<UIText>> getLines)
    {
        this.getLines = getLines;
    }

    public override void OnInitialize()
    {
        base.OnInitialize();
        
        list = new UIList();
        list.ManualSortMethod = _ => { };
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
    }

    public void UpdateList()
    {
        
        list.Clear();
        foreach (UIText entry in getLines())
        {
            entry.Height.Set(LineHeight, 0f);
            entry.Width.Set(0, 1f);
            entry.HAlign = 0;
            list.Add(entry);
        }
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (!Disabled && ContainsPoint(Main.MouseScreen))
        {
            PlayerInput.LockVanillaMouseScroll("CursedAscension/TextList");
        }
    }
}