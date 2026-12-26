using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
namespace CursedAscension;

public class OverlayPanel : AltDragPanel
{
    readonly List<OverlayLine> lines = new();
    readonly HashSet<string> hiddenKeys = new();

    protected override Vector2 GetSavedPosition(CAModConfigClient config) => config.OverlayPosition;
    protected override void SavePosition(CAModConfigClient config, Vector2 position) => config.OverlayPosition = position;

    // The inventory is drawn on top, so it gets the clicks
    public override bool ContainsPoint(Vector2 point)
    {
        return (IsDragging || !UiSystem.IsInventoryHovered) && base.ContainsPoint(point);
    }

    public override void Update(GameTime gameTime)
    {
        // Hidden lines come back with the inventory open, so that they can be shown again
        List<(string key, string text)> shown = GetLines().Where(line => Main.playerInventory || !hiddenKeys.Contains(line.key)).ToList();
        if (shown.Count == 0 || !ModContent.GetInstance<CAModConfigClient>().ShowOverlay)
        {
            Disable();
            return;
        }
        Enable();
        UpdateLines(shown);
        base.Update(gameTime);
    }

    void UpdateLines(List<(string key, string text)> shown)
    {
        while (lines.Count > shown.Count)
        {
            lines[^1].Remove();
            lines.RemoveAt(lines.Count - 1);
        }
        while (lines.Count < shown.Count)
        {
            OverlayLine line = new(ToggleLine);
            lines.Add(line);
            Append(line);
        }
        for (int i = 0; i < shown.Count; i++)
        {
            lines[i].SetLine(shown[i].key, shown[i].text, hiddenKeys.Contains(shown[i].key), i * OverlayLine.LineHeight);
        }
        Resize(lines.Max(line => line.Width.Pixels), lines.Count * OverlayLine.LineHeight);
    }

    void ToggleLine(string key)
    {
        if (!hiddenKeys.Remove(key))
        {
            hiddenKeys.Add(key);
        }
    }

    static IEnumerable<(string key, string text)> GetLines()
    {
        return ModContent.GetInstance<BossChallengeSystem>().GetLines().Select(text => ("Boss challenge", text))
            .Concat(ModContent.GetInstance<SideObjectiveSystem>().GetLines());
    }
}
