using UnityEngine;

// A place a tester can jump to (Castaway's skips), as a button of the debug panel (F2, DebugPanel) with its key, and as a row of the Debug page (DebugMenu).
public sealed class SkipRow
{
    readonly System.Func<Castaway, string> panel, page;

    public readonly System.Func<Castaway, bool> here;
    public readonly System.Action<Castaway> go;
    public readonly Rect button;

    SkipRow(Rect button, System.Func<Castaway, string> panel, System.Func<Castaway, string> page, System.Action<Castaway> go, System.Func<Castaway, bool> here = null)
    {
        this.button = button;
        this.panel = panel;
        this.page = page;
        this.go = go;
        this.here = here ?? (_ => true);
    }

    const float FirstLine = 3f, SecondLine = 26f, High = 20f;

    static readonly Rect NoButton = new();

    public static readonly SkipRow[] All =
    {
        new(new Rect(80f, FirstLine, 92f, High), _ => "raft built F6", _ => "Jump to the raft built", c => c.SkipToRaft(), c => !c.Done),
        new(new Rect(175f, FirstLine, 84f, High), _ => "village F7", _ => "Jump to the village", c => c.SkipToVillage()),
        new(new Rect(262f, FirstLine, 84f, High), _ => "storm F8", _ => "Jump to a storm", c => c.SkipToStorm()),
        new(new Rect(349f, FirstLine, 60f, High), _ => "sea F9", _ => "Jump to the open sea", c => c.SkipToOpenSea()),
        new(new Rect(412f, FirstLine, 52f, High), _ => "flax F11", _ => "Jump to the flax", c => c.SkipToFlax()),
        new(new Rect(80f, SecondLine, 200f, High), c => "glass sea, " + CastawayPlaces.GlassNames[c.GlassNext] + " (Shift F9)", c => "Jump to a glass sea, " + CastawayPlaces.GlassNames[c.GlassNext], c => c.SkipToGlass()),
        new(new Rect(283f, SecondLine, 140f, High), _ => "forest island (Shift F7)", _ => "Jump to the forest island", c => c.SkipToForest()),
        new(NoButton, null, _ => "Jump to the valley isle", c => c.SkipToValley(), c => CastawayPlaces.ValleyHere(c.seed)),
        new(new Rect(426f, SecondLine, 120f, High), _ => "crossing (Shift F8)", _ => "Jump to the crossing", c => c.SkipToCrossing()),
    };

    public bool HasButton => panel != null;

    public string OnPanel(Castaway c) => panel(c);

    public string OnPage(Castaway c) => page(c);
}
