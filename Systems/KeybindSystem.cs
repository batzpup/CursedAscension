using Microsoft.Xna.Framework.Input;
using Terraria.ModLoader;
namespace CursedAscension;

public class KeybindSystem : ModSystem
{
    public static ModKeybind HealKeybind { get; private set; }
    public static ModKeybind TeleportKeybind { get; private set; }
    public static ModKeybind OpenRewardsKeybind { get; private set; }
    public static ModKeybind GroundMountKeybind { get; private set; }
    public static ModKeybind FlyingMountKeybind { get; private set; }

    public override void Load()
    {
        HealKeybind = KeybindLoader.RegisterKeybind(Mod, "Heal ability", "V");
        TeleportKeybind = KeybindLoader.RegisterKeybind(Mod, "Teleport", "C");
        OpenRewardsKeybind = KeybindLoader.RegisterKeybind(Mod, "Open rewards", "K");
        GroundMountKeybind = KeybindLoader.RegisterKeybind(Mod, "Ground mount", "N");
        FlyingMountKeybind = KeybindLoader.RegisterKeybind(Mod, "Flying mount", "L");
  
    }


    public override void Unload()
    {
        HealKeybind = null;
        TeleportKeybind = null;
        OpenRewardsKeybind = null;
        GroundMountKeybind = null;
        FlyingMountKeybind = null;
    }
}