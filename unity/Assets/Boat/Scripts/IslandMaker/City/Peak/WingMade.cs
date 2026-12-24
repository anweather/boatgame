using System;
using System.Linq;
using UnityEngine;

// The wing of sailcloth as building kit recipes (brief 412), by the page's own numbers (tools/walk-page/page/cloth-wing.js): undyed cloth in panels on two bent poles and bamboo ribs with one panel of the city's deep blue; the frame and the bar under it; one piece of its blue ribbon; a drop; and the rack two of them lie folded on. In the wing's own metres: right, up and ahead of the head that hangs under it.
public static class WingMade
{
    public const string Cloth = "the wing's cloth", Frame = "the wing's frame", Ribbon = "a piece of ribbon", Drop = "a drop", Rack = "the wings' rack";
    public const float TipOut = 4.6f, BarHigh = WingSeen.BarHigh, BarAhead = WingSeen.BarAhead;
    const int Panels = 6, Across = 4, Along = 7, BluePanel = 2;
    static readonly Vector3 Nose = new(0f, 1.18f, 2.55f), Tail = new(0f, 1.32f, -1.75f), Top = new(0f, 1.2f, 0.3f);

    public static Vector3 Front(float s) => new(s * TipOut, 1.18f + 0.62f * Mathf.Pow(s, 1.6f), 2.55f - 3.05f * Mathf.Pow(s, 1.25f));

    public static Vector3 Behind(float s) => new(s * TipOut, 1.34f + 0.5f * Mathf.Pow(s, 1.6f), -1.88f + 0.95f * Mathf.Pow(s, 1.5f) + 0.13f * Mathf.Abs(Mathf.Sin(s * Mathf.PI * Panels)));

    public static Vector3 On(float s, float v, float side)
    {
        var p = Vector3.Lerp(Front(s), Behind(s), v);
        float loose = 0.7f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Min(1f, v * 1.02f))), 0.8f) * Mathf.Abs(Mathf.Sin(s * Mathf.PI * Panels)) + 0.3f * Mathf.Sin(Mathf.PI * v);
        p.y += 0.17f * Mathf.Sin(Mathf.PI * Mathf.Sqrt(v)) * (1f - 0.35f * s) + 0.13f * loose;
        p.x *= side;
        return p;
    }

    static KitRecipe Made(string name, Action<Grown> draws)
    {
        var r = new KitRecipe("the wing", name, default, true, 1f, 1f, 0);
        draws(new Grown(r) { thrifty = true });
        return r;
    }

    public static KitRecipe[] All() => new[] { Made(Cloth, Sheets), Made(Frame, Sticks), Made(Ribbon, Streams), Made(Drop, Bead), Made(Rack, Pegs) };

    static void Sheets(Grown g)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            for (int k = 0; k < Panels; k++)
            {
                int panel = k;
                Vector3 At(int i, int j) => On((panel + (side > 0f ? i : Across - i) / (float)Across) / Panels, j / (float)Along, side);
                g.Leaf(Across, Along, At, side > 0f && k == BluePanel ? PeakParts.Blue : PeakParts.Cloth);
            }
            g.Tube(Enumerable.Range(0, 9).Select(i => Vector3.Scale(Front(i / 8f), new Vector3(side, 1f, 1f))).ToArray(), t => 0.03f - 0.012f * t, 7, (_, _) => PeakParts.Cane);
            PeakParts.Line(g, new Vector3(0f, 1.2f, 0.55f), new Vector3(side * 3.2f, 1.5f, 0.62f), 0f, 0.026f);
            for (int k = 1; k <= Panels; k++)
            {
                float s = k / (float)Panels;
                g.Tube(Enumerable.Range(0, 5).Select(j => On(s, j / 4f, side) - Vector3.up * 0.02f).ToArray(), _ => 0.011f, 4, (_, _) => PeakParts.Cane);
            }
        }
        PeakParts.Pole(g, Nose, Tail, 0.032f, PeakParts.Cane, 7);
    }

    static void Sticks(Grown g)
    {
        Vector3 bar = new(0f, BarHigh, BarAhead), end = new(0.72f, 0f, 0f);
        foreach (float side in new[] { -1f, 1f })
        {
            PeakParts.Pole(g, Top, bar + end * side, 0.021f);
            foreach (var to in new[] { Nose, new Vector3(side * 3.2f, 1.5f, 0.62f), Tail }) PeakParts.Line(g, bar + end * side, to, 0f, 0.004f);
        }
        PeakParts.Pole(g, bar - end * (WingSeen.BarHalf / 0.72f), bar + end * (WingSeen.BarHalf / 0.72f), 0.019f, PeakParts.Cane, 9);
        PeakParts.Line(g, new Vector3(0f, 1.16f, 2.2f), WingSeen.Tie, 0f, 0.004f);
    }

    static void Streams(Grown g) => g.Leaf(1, 2, (i, j) => new Vector3((i - 0.5f) * 0.044f, 0.006f * Mathf.Sin(j * 1.6f), j * 0.5f * WingSeen.Piece), PeakParts.Blue);

    static void Bead(Grown g) => g.Tube(new[] { new Vector3(0f, 0.9f, 0f), new Vector3(0f, 0.45f, 0f), new Vector3(0f, -0.5f, 0f), new Vector3(0f, -0.95f, 0f) }, t => t < 0.2f ? 0.25f : t < 0.5f ? 0.7f : t < 0.9f ? 1f : 0.35f, 6, (_, _) => CityLooks.Window);

    static void Pegs(Grown g)
    {
        foreach (float z in new[] { -1.3f, 1.7f })
        {
            PeakParts.Pole(g, new Vector3(-0.42f, 0f, z), new Vector3(-0.42f, 2.75f, z), 0.06f, PeakParts.Timber);
            for (int k = 0; k < WingKeeping.Wings; k++)
            {
                float y = PlaceWings.FirstShelf + PlaceWings.Shelf * k;
                PeakParts.Pole(g, new Vector3(-0.44f, y - 0.05f, z), new Vector3(0.42f, y - 0.01f, z), 0.035f, PeakParts.Timber);
                PeakParts.Pole(g, new Vector3(0.4f, y - 0.03f, z), new Vector3(0.42f, y + 0.14f, z), 0.025f, PeakParts.Timber);
            }
        }
        PeakParts.Pole(g, new Vector3(-0.42f, 2.6f, -1.5f), new Vector3(-0.42f, 2.6f, 1.9f), 0.045f, PeakParts.Timber);
        PeakParts.Line(g, new Vector3(-0.36f, 2.55f, -0.6f), new Vector3(-0.36f, 2.5f, 0.6f), 0.35f, 0.02f);
    }
}
