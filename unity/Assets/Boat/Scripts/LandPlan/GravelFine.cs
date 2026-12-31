using System;
using System.Collections.Generic;
using UnityEngine;

// The gravel beds along an island's streams (#1819, -gravel-streams) read finer than the ground's own triangles: a metre between dots, in squares kept only where a stream runs. Each dot says how thick the gravel lies, how far inside the water it is (Bank metres either way, a half its edge), how quick the water runs and how far inland it is; and beside it what turf would grow there (its colour's root, its grain in the alpha) and how far down the stream and how far across, so ripples run with it. Where the ground as it is drawn drops from one facet to the next the water runs quick and breaks (Lips), so its edge is a lip of white water and not a crease. Drawn by Look/Shaders/StreamBanks.hlsl and StreamWater.hlsl; Cells are the ground's cells a stream comes near, which alone are drawn with them. OverTheSea is the ground's points under such a stream that lie no higher than the sea does, as high as the sea is to take them for, so that it does not show through the stream's bed as a wedge of its own where the last metres dip below it.
public sealed class GravelFine
{
    public const int Dots = 16, Side = Dots + 2, Across = 16, MostSquares = 256 * Across;
    public const float Tile = 16f, Bank = 4f, Beside = 7.5f, Climbs = 0.35f, WaterClimbs = 0.9f;

    public Vector2 corner;
    public int wide, rows, squares;
    public byte[] at, dots, turf;
    public float[] lines;

    readonly IReadOnlyList<StreamStation> stations;
    readonly Dictionary<int, List<int>> runs = new();
    readonly HashSet<(int, int)> cells = new();

    GravelFine(IReadOnlyList<StreamStation> stations) => this.stations = stations;

    public static GravelFine On(IStreamBanks banks, Func<Vector2, float> height, float half)
    {
        if (banks?.Stations is not { Count: > 0 } stations) return null;
        var made = new GravelFine(Lips(stations, height)) { corner = -Vector2.one * half, wide = Mathf.CeilToInt(2f * half / Tile) };
        made.Spread();
        var where = new List<int>(made.runs.Keys);
        where.Sort();
        if (where.Count == 0) return null;
        if (where.Count > MostSquares) where.RemoveRange(MostSquares, where.Count - MostSquares);
        var laid = new (byte[] dots, byte[] turf, float[] lines)[where.Count];
        LowWork.For(0, where.Count, k => laid[k] = made.Square(where[k], banks, height));
        made.Packed(where, laid);
        return made;
    }

    public static GravelFine On(IMadeGround ground, float[] heights, int n, float step, float half) => ground is IStreamBanks { Graveled: true } banks ? On(banks, p => IslandRocks.GroundAt(heights, n, step, half, p), half) : null;

    public static Func<int, int, bool> CellsOf(GravelFine gravel) => gravel == null ? null : gravel.Near;

    public const float SeaDips = 0.6f, SeaTakesFor = 0.7f;

    public static List<(int at, float high)> OverTheSea(IMadeGround ground, float[] heights, int n, float step, float half)
    {
        var lifted = new List<(int, float)>();
        if (ground is not IStreamBanks { Graveled: true, Stations: { } stations }) return lifted;
        var met = new HashSet<int>();
        foreach (var s in stations)
        {
            if (s.inland < 0.5f || s.top > SeaDips + Bank) continue;
            var reach = Vector2.one * (s.half + step);
            foreach (var (i, j) in Within(s.at + Vector2.one * half - reach, s.at + Vector2.one * half + reach, step))
            {
                int k = j * n + i;
                if (i < 0 || j < 0 || i >= n || j >= n || heights[k] > SeaDips || heights[k] < -2f * SeaDips || !met.Add(k)) continue;
                lifted.Add((k, SeaTakesFor));
            }
        }
        return lifted;
    }

    public bool InWater(Vector2 p) => Reads(p, out var here) && here.within > -0.2f && here.inland > 0f;

    public const float LipFrom = 0.045f, LipWhole = 0.13f;
    const int LipAhead = 2;

    static StreamStation[] Lips(IReadOnlyList<StreamStation> stations, Func<Vector2, float> height)
    {
        var told = new StreamStation[stations.Count];
        var high = new float[stations.Count];
        for (int k = 0; k < told.Length; k++) (told[k], high[k]) = (stations[k], height(stations[k].at));
        for (int k = 0; k + LipAhead < told.Length; k++)
        {
            if (told[k + 1].first || told[k + LipAhead].first) continue;
            float falls = (high[k] - high[k + LipAhead]) / Mathf.Max(told[k + LipAhead].along - told[k].along, 1f), breaks = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LipFrom, LipWhole, falls));
            for (int o = 0; o <= LipAhead; o++) told[k + o].quick = Mathf.Max(told[k + o].quick, breaks);
        }
        return told;
    }

    void Spread()
    {
        for (int k = 1; k < stations.Count; k++)
        {
            if (stations[k].first || stations[k].inland <= 0f && stations[k - 1].inland <= 0f) continue;
            float past = stations[k].half + Beside;
            Vector2 a = stations[k - 1].at, b = stations[k].at, lo = Vector2.Min(a, b) - Vector2.one * past, hi = Vector2.Max(a, b) + Vector2.one * past;
            foreach (var cell in Within(lo, hi, UnderfootWide)) cells.Add(cell);
            foreach (var (x, y) in Within(lo - corner, hi - corner, Tile))
                if (x >= 0 && y >= 0 && x < wide && y < wide) Run(y * wide + x).Add(k);
        }
    }

    List<int> Run(int where) => runs.TryGetValue(where, out var here) ? here : runs[where] = new List<int>();

    static IEnumerable<(int, int)> Within(Vector2 lo, Vector2 hi, float every)
    {
        int x0 = Mathf.FloorToInt(lo.x / every), y0 = Mathf.FloorToInt(lo.y / every), across = Mathf.FloorToInt(hi.x / every) - x0 + 1, many = across * (Mathf.FloorToInt(hi.y / every) - y0 + 1);
        for (int o = 0; o < many; o++) yield return (x0 + o % across, y0 + o / across);
    }

    public const float UnderfootWide = 32f;

    public bool Near(int x, int z) => cells.Contains((x, z));

    public struct Here
    {
        public float gravel, within, quick, inland, along, across;
    }

    Here Read(List<int> near, Vector2 p, float height)
    {
        var here = new Here { within = -Bank };
        float nearest = float.MaxValue;
        foreach (int k in near)
        {
            StreamStation a = stations[k - 1], b = stations[k];
            Vector2 ab = b.at - a.at, off = p - a.at;
            float t = Mathf.Clamp01(Vector2.Dot(off, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), half = Mathf.Lerp(a.half, b.half, t), away = (off - ab * t).magnitude, within = Mathf.Min(half - away, Mathf.Max(Mathf.Lerp(a.top, b.top, t) + WaterClimbs - height, -Bank));
            float side = ab.x * off.y - ab.y * off.x, broad = side < 0f ? Mathf.Lerp(a.right, b.right, t) : Mathf.Lerp(a.left, b.left, t), inland = Mathf.Lerp(a.inland, b.inland, t);
            float gravel = Mathf.Clamp01(1f + within / Mathf.Max(broad, 0.05f)) * Mathf.Clamp01(1f + (Mathf.Lerp(a.top, b.top, t) + Climbs - height) * 1.6f) * inland;
            if (within > 0f) gravel = Mathf.Max(gravel, inland);
            here.gravel = Mathf.Max(here.gravel, gravel);
            if (-within >= nearest) continue;
            nearest = -within;
            (here.within, here.quick, here.inland) = (within, Mathf.Lerp(a.quick, b.quick, t), inland);
            (here.along, here.across) = (Mathf.Lerp(a.along, b.along, t), side < 0f ? away : -away);
        }
        return here;
    }

    (byte[], byte[], float[]) Square(int where, IStreamBanks banks, Func<Vector2, float> height)
    {
        var from = corner + new Vector2(where % wide, where / wide) * Tile;
        var near = runs[where];
        var to = new byte[Side * Side * 4];
        var line = new float[Side * Side * 2];
        var grown = new byte[Side * Side * 4];
        var points = new Dictionary<(int, int), Color>();
        Color Point(int i, int j) => points.TryGetValue((i, j), out var known) ? known : points[(i, j)] = banks.TurfAt(corner + new Vector2(i, j) * banks.PointsApart);
        Color Turf(Vector2 p)
        {
            var on = (p - corner) / banks.PointsApart;
            int i = Mathf.FloorToInt(on.x), j = Mathf.FloorToInt(on.y);
            return Color.Lerp(Color.Lerp(Point(i, j), Point(i + 1, j), on.x - i), Color.Lerp(Point(i, j + 1), Point(i + 1, j + 1), on.x - i), on.y - j);
        }
        for (int d = 0; d < Side * Side; d++)
        {
            var p = from + new Vector2(d % Side - 0.5f, d / Side - 0.5f) * (Tile / Dots);
            var h = Read(near, p, height(p));
            float gravel = h.gravel > 0f ? h.gravel * banks.OpenToGravel(p) : 0f;
            (to[d * 4], to[d * 4 + 1], to[d * 4 + 2], to[d * 4 + 3]) = (Byte(gravel), Byte(0.5f + h.within / (2f * Bank)), Byte(h.quick), Byte(h.inland));
            (line[d * 2], line[d * 2 + 1]) = (h.along, h.across);
            var turf = Turf(p);
            (grown[d * 4], grown[d * 4 + 1], grown[d * 4 + 2], grown[d * 4 + 3]) = (Byte(Mathf.Sqrt(turf.r)), Byte(Mathf.Sqrt(turf.g)), Byte(Mathf.Sqrt(turf.b)), Byte(turf.a * 0.5f));
        }
        return (to, grown, line);
    }

    void Packed(List<int> where, (byte[] dots, byte[] turf, float[] lines)[] laid)
    {
        squares = where.Count;
        rows = Mathf.CeilToInt(squares / (float)Across);
        at = new byte[wide * wide * 4];
        dots = new byte[Across * Side * rows * Side * 4];
        turf = new byte[dots.Length];
        lines = new float[Across * Side * rows * Side * 2];
        for (int slot = 0; slot < squares; slot++)
        {
            int o = where[slot] * 4;
            (at[o], at[o + 1], at[o + 3]) = ((byte)(slot % Across), (byte)(slot / Across), 255);
            for (int row = 0; row < Side; row++)
            {
                int to = (slot / Across * Side + row) * Across * Side + slot % Across * Side;
                Array.Copy(laid[slot].dots, row * Side * 4, dots, to * 4, Side * 4);
                Array.Copy(laid[slot].turf, row * Side * 4, turf, to * 4, Side * 4);
                Array.Copy(laid[slot].lines, row * Side * 2, lines, to * 2, Side * 2);
            }
        }
    }

    public Vector4 Rect => new(corner.x, corner.y, 1f / Tile, 0f);

    public Vector4 Size => new(wide, wide, 1f / (Across * Side), 1f / (rows * Side));

    public bool Reads(Vector2 p, out Here said)
    {
        said = default;
        Vector2 on = (p - corner) / Tile;
        int x = Mathf.FloorToInt(on.x), y = Mathf.FloorToInt(on.y);
        if (x < 0 || y < 0 || x >= wide || y >= wide || at[(y * wide + x) * 4 + 3] == 0) return false;
        float u = at[(y * wide + x) * 4] * Side + 0.5f + (on.x - x) * Dots, v = at[(y * wide + x) * 4 + 1] * Side + 0.5f + (on.y - y) * Dots;
        int i = (int)u, j = (int)v;
        float Between(Func<int, float> of)
        {
            int o = j * Across * Side + i;
            return Mathf.Lerp(Mathf.Lerp(of(o), of(o + 1), u - i), Mathf.Lerp(of(o + Across * Side), of(o + Across * Side + 1), u - i), v - j);
        }
        said = new Here { gravel = Between(o => dots[o * 4] / 255f), within = (Between(o => dots[o * 4 + 1] / 255f) - 0.5f) * 2f * Bank, quick = Between(o => dots[o * 4 + 2] / 255f), inland = Between(o => dots[o * 4 + 3] / 255f), along = Between(o => lines[o * 2]), across = Between(o => lines[o * 2 + 1]) };
        return true;
    }

    static byte Byte(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);
}
