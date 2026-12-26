using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
namespace CursedAscension;

[Autoload(Side = ModSide.Client)]
public class UiSystem : ModSystem
{
    public SelectionUICanvas SelectionUi;
    public ButtonsUIState buttonsUI;
    public UserInterface userInterface;
    
    GameTime _lastUpdateUiGameTime;

    // The screen size the UI was designed for
    const float DesignWidth = 1920f;
    const float DesignHeight = 1080f;
    const float MinScreenScale = 0.6f;

    public static float GameUiScale { get; private set; } = 1f;
    public static bool IsInventoryHovered { get; private set; }
    bool wasMouseOnInterface;

    // The Main.UIScale setter also rewraps the chat, which is too slow to do every frame
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_uiScaleUsed")]
    static extern ref float UiScaleUsed(Main main);
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_uiScaleMatrix")]
    static extern ref Matrix UiScaleMatrix(Main main);

    public override void Load()
    {
        if (!Main.dedServ)
        {
            userInterface = new UserInterface();
            SelectionUi = new SelectionUICanvas();
            buttonsUI = new ButtonsUIState();
            buttonsUI.Activate();
            SelectionUi.Activate();
            userInterface?.SetState(buttonsUI);
            
        }
    }



    public override void UpdateUI(GameTime gameTime)
    {
        _lastUpdateUiGameTime = gameTime;
        // Otherwise the invisible buttons can be clicked from the main menu
        if (Main.gameMenu)
        {
            return;
        }
        if (userInterface?.CurrentState != null)
        {
            WithModScale(() => userInterface.Update(gameTime));
        }
    }

    public static float GetScale(Vector2 screenSize, int percent)
    {
        float screenScale = Math.Min(screenSize.X / DesignWidth, screenSize.Y / DesignHeight);
        return Math.Max(MinScreenScale, screenScale) * percent / 100f;
    }

    static void SetScale(float scale)
    {
        UiScaleUsed(null) = scale;
        UiScaleMatrix(null) = Matrix.CreateScale(scale, scale, 1f);
        PlayerInput.SetZoom_UI();
    }

    void WithModScale(Action action)
    {
        GameUiScale = Main.UIScale;
        SetScale(GetScale(PlayerInput.OriginalScreenSize, ModContent.GetInstance<CAModConfigClient>().UiScale));
        try
        {
            // Keep the layout correct when the resolution or UI scale changes
            CalculatedStyle screen = userInterface.GetDimensions();
            CalculatedStyle state = userInterface.CurrentState.GetDimensions();
            if (screen.Width != state.Width || screen.Height != state.Height)
            {
                userInterface.Recalculate();
            }
            action();
        }
        finally
        {
            SetScale(GameUiScale);
        }
    }

    void DrawUi(Action draw)
    {
        Main.spriteBatch.End();
        WithModScale(() =>
        {
            BeginUi();
            draw();
            Main.spriteBatch.End();
        });
        BeginUi();
    }

    static void BeginUi()
    {
        Main.spriteBatch.Begin(SpriteSortMode.Deferred, null, null, null, null, null, Main.UIScaleMatrix);
    }


    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        InsertLayer(layers, "Vanilla: Inventory", "CursedAscension: Overlay", DrawOverlay);
        InsertLayer(layers, "Vanilla: Mouse Text", "CursedAscension: MainInterface", DrawMainInterface);
    }

    void InsertLayer(List<GameInterfaceLayer> layers, string before, string name, Action draw)
    {
        int index = layers.FindIndex(layer => layer.Name.Equals(before));
        if (index != -1)
        {
            layers.Insert(index, new LegacyGameInterfaceLayer(
                name,
                delegate
                {
                    if (_lastUpdateUiGameTime != null && userInterface?.CurrentState != null)
                    {
                        draw();
                    }
                    return true;
                },
                InterfaceScaleType.UI));
        }
    }

    void DrawOverlay()
    {
        if (userInterface.CurrentState == buttonsUI)
        {
            DrawUi(() => buttonsUI.Overlay.Draw(Main.spriteBatch));
        }
        // Cleared so that DrawMainInterface can tell whether the inventory set it
        wasMouseOnInterface = Main.LocalPlayer.mouseInterface;
        Main.LocalPlayer.mouseInterface = false;
    }

    void DrawMainInterface()
    {
        IsInventoryHovered = Main.LocalPlayer.mouseInterface;
        Main.LocalPlayer.mouseInterface |= wasMouseOnInterface;
        DrawUi(() => userInterface.Draw(Main.spriteBatch, _lastUpdateUiGameTime));
    }

    public override void OnWorldUnload()
    {
        // Don't carry an open selection over into the next world
        HideSelectionUI();
        buttonsUI?.EffectChooser.Disable();
    }

    public void ShowSelectionUi()
    {
        if (Main.netMode == NetmodeID.SinglePlayer && ModContent.GetInstance<CAModConfigClient>().PauseWhenSelecting)
        {
            Main.gamePaused = true;

        }
        userInterface?.SetState(SelectionUi);
    }


    public void HideSelectionUI()
    {
        Main.gamePaused = false;
        userInterface?.SetState(null);
        userInterface?.SetState(buttonsUI);
    }
}