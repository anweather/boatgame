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

    static KitRecipe Made(string name, Action<Grown> draws, Quaternion? turn = null)
    {
        var r = new KitRecipe("the wing", name, default, true, 1f, 1f, 0);
        draws(new Grown(r) { turn = turn ?? Quaternion.identity });
        return r;
    }

    public static KitRecipe Flown(string name, Quaternion turn, float runs, float wet) => Made(name, g =>
    {
        Sheets(g);
        Sticks(g);
        var from = WingSeen.Tie;
        for (int k = 0; k < WingSeen.Pieces; k++)
        {
            var way = WingSeen.Streams(k, -runs * 0.35f, 11f, 3f);
            Vector3 side = Vector3.Cross(way.normalized, Vector3.forward).normalized * 0.022f, a = from, b = from + way;
            g.Leaf(1, 1, (i, j) => (j == 0 ? a : b) + side * (2f * i - 1f), PeakParts.Blue);
            from = b;
        }
        for (int i = 0; i < WingSeen.Drops; i++)
        {
            var (along, size, there) = WingSeen.Drop(i, wet, runs * 4f, runs);
            if (there) Hangs(g, new Vector3(along, BarHigh - 0.019f - size * 0.7f, BarAhead), size);
        }
    }, turn);

    public static KitRecipe Folded(string name, float yaw) => Made(name, g => Sheets(g, WingCarry.Folded), Quaternion.Euler(0f, yaw, 0f));

    public static KitRecipe Racked(float yaw) => Made(Rack, Pegs, Quaternion.Euler(0f, yaw, 0f));

    public static KitRecipe[] All() => new[] { Made(Cloth, g => Sheets(g)), Made(Frame, Sticks), Made(Ribbon, Streams), Made(Drop, g => Hangs(g, Vector3.zero, 1f)), Made(Rack, Pegs) };

    static void Sheets(Grown g, float wide = 1f)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            for (int k = 0; k < Panels; k++)
            {
                int panel = k;
                Vector3 At(int i, int j) => On((panel + (side > 0f ? i : Across - i) / (float)Across) / Panels, j / (float)Along, side * wide);
                g.Leaf(Across, Along, At, side > 0f && k == BluePanel ? PeakParts.Blue : CityLooks.SailLook);
            }
            g.Tube(Enumerable.Range(0, 9).Select(i => Vector3.Scale(Front(i / 8f), new Vector3(side * wide, 1f, 1f))).ToArray(), t => 0.03f - 0.012f * t, 7, (_, _) => CrownParts.Cane);
            PeakParts.Line(g, new Vector3(0f, 1.2f, 0.55f), new Vector3(side * wide * 3.2f, 1.5f, 0.62f), 0f, 0.026f, 1, CrownParts.Cane);
            for (int k = 1; k <= Panels; k++)
            {
                float s = k / (float)Panels;
                g.Tube(Enumerable.Range(0, 5).Select(j => On(s, j / 4f, side * wide) - Vector3.up * 0.02f).ToArray(), _ => 0.011f, 4, (_, _) => CrownParts.Cane);
            }
        }
        PeakParts.Pole(g, Nose, Tail, 0.032f, CrownParts.Cane, 7);
    }

    static void Sticks(Grown g)
    {
        Vector3 bar = new(0f, BarHigh, BarAhead), end = new(0.72f, 0f, 0f);
        foreach (float side in new[] { -1f, 1f })
        {
            PeakParts.Pole(g, Top, bar + end * side, 0.021f, CrownParts.Cane);
            foreach (var to in new[] { Nose, new Vector3(side * 3.2f, 1.5f, 0.62f), Tail }) PeakParts.Line(g, bar + end * side, to, 0f, 0.004f);
        }
        PeakParts.Pole(g, bar - end * (WingSeen.BarHalf / 0.72f), bar + end * (WingSeen.BarHalf / 0.72f), 0.019f, CrownParts.Cane, 9);
        PeakParts.Line(g, new Vector3(0f, 1.16f, 2.2f), WingSeen.Tie, 0f, 0.004f);
    }

    static void Streams(Grown g) => g.Leaf(1, 2, (i, j) => new Vector3((i - 0.5f) * 0.044f, 0.006f * Mathf.Sin(j * 1.6f), j * 0.5f * WingSeen.Piece), PeakParts.Blue);

    static void Hangs(Grown g, Vector3 at, float size) => g.Tube(new[] { 0.9f, 0.45f, -0.5f, -0.95f }.Select(y => at + Vector3.up * (y * size)).ToArray(), t => size * (t < 0.2f ? 0.25f : t < 0.5f ? 0.7f : t < 0.9f ? 1f : 0.35f), 6, (_, _) => CrownParts.Water);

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
