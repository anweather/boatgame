using UnityEngine;

// What one reads under a wing of sailcloth with one's eyes (brief 412), plain, as the page draws it (tools/walk-page/page/cloth-wing.js): the bar that goes with the hands, where on it each hand lies, the ribbon that streams to the high side of a turn, the drops that hang under the bar and run to the low side, how the slack cloth beats, and how a wing floats after a splash. In the wing's own metres: right, up and ahead of the head that hangs under it.
public static class WingSeen
{
    public const int Drops = 18, Pieces = 9;
    public const float BarHalf = 0.74f, BarHigh = -0.4f, BarAhead = 0.8f, HandsApart = 0.34f, Piece = 0.1f, RunsOver = 1.4f, DropsFrom = 0.05f, BodyAhead = 0.5f, FloatsUnder = 1.3f;
    public static readonly Vector3 Tie = new(0f, 0.5f, 2.05f);

    public static Vector3 Bar(float bar, float lean) => new(-lean * 0.16f, BarHigh + 0.03f * Mathf.Max(0f, bar) - 0.05f * Mathf.Max(0f, -bar), BarAhead - (bar > 0f ? 0.13f : 0.12f) * bar);

    public static Vector3 Hand(int hand, float bar, float lean) => Bar(bar, lean) + Vector3.right * (hand == 0 ? -HandsApart : HandsApart);

    public static (float along, float size, bool there) Drop(int i, float wet, float runs, float quick)
    {
        float own = i * 0.618f % 1f, slid = runs * (0.7f + 0.6f * (i * 0.37f % 1f)), at = Mathf.Repeat(own + slid / 1.44f, 1f);
        bool there = wet > DropsFrom && i * 0.29f % 1f < wet * Mathf.Clamp(1f + quick * (at - 0.5f) * 6f, 0.15f, 1.6f);
        return ((at - 0.5f) * RunsOver, 0.0085f + 0.006f * (i * 0.77f % 1f), there);
    }

    public static Vector3 Streams(int piece, float ribbon, float fast, float clock)
    {
        float wind = Mathf.Min(1f, fast / 11f), aside = ribbon * 2.6f, waves = 0.16f * Mathf.Sin(clock * 13f - piece * 0.9f) * (0.3f + 0.1f * piece);
        return new Vector3(Mathf.Sin(aside) + waves * 0.6f, -0.62f - 0.6f * (1f - wind) + 0.12f * Mathf.Sin(clock * 9f - piece * 0.8f), -Mathf.Cos(aside) * 0.75f).normalized * Piece;
    }

    public static float Beats(float flutters, float clock) => 1f + (0.012f + 0.1f * flutters) * (Mathf.Sin(clock * 31f) + 0.6f * Mathf.Sin(clock * 47f));
}
