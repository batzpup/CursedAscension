using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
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
        if (userInterface?.CurrentState != null)
        {
            userInterface.Update(gameTime);
        }
    }


    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int mouseTextIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
        if (mouseTextIndex != -1)
        {
            layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer(
                "CursedAscension: MainInterface",
                delegate
                {
                    if (_lastUpdateUiGameTime != null && userInterface?.CurrentState != null)
                    {
                        userInterface.Draw(Main.spriteBatch, _lastUpdateUiGameTime);
                    }
                    return true;
                },
                InterfaceScaleType.UI));
        }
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