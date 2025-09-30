using Terraria;
namespace CursedAscension;

public static class RandomHelper
{
    
    public static bool RollRandomPercent(int percent)
    {
        int roll = Main.rand.Next(0, 101);
        return roll < percent;
    }
      public static bool RollRandomPercent(float percent)
    {
        float roll = Main.rand.NextFloat(0, 101);
        return roll < percent;
    }
}