using Microsoft.Xna.Framework.Input;
using Terraria.ModLoader;
namespace CursedAscension;

public class KeybindSystem : ModSystem
{
    public static ModKeybind HealKeybind { get; private set; }
    public static ModKeybind TeleportKeybind { get; private set; }

    public override void Load()
    {
        HealKeybind = KeybindLoader.RegisterKeybind(Mod, "Heal ability", "V");
        TeleportKeybind = KeybindLoader.RegisterKeybind(Mod, "Teleport", "C");
  
    }


    public override void Unload()
    {
        HealKeybind = null;
        TeleportKeybind = null;
    }
}