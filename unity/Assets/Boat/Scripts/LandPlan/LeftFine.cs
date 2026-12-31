using System;
using System.Collections.Generic;
using UnityEngine;

// What the water left near the eye, read finer than the ground's own triangles (#1819, -dirt-stays), as a path's edge is (PathNear): a metre between dots, in squares kept only where gravel or mud lies open or a stream runs. Each dot says how open the gravel is (over half where it is coarse), how open the mud, and how far inside a stream's water it is (Bank metres either way, a half its bank), so an edge follows the stream and the fan and not the four metres between two points of the ground. Drawn by Land/Shaders/WaterLeft.hlsl.
public sealed class LeftFine
{
    public const int Dots = 16, Side = Dots + 2, Across = 16;
    public const float Tile = 16f, Bank = 4f, Drowned = -3f, Least = 0.04f, Strip = 3.2f;

    public Vector2 corner;
    public int wide, rows;
    public byte[] at, dots;

    readonly Dictionary<int, List<int>> runs = new();
    readonly IReadOnlyList<Vector3> channels;

    LeftFine(ILeftByWater left) => channels = left.Channels;

    public static LeftFine On(ILeftByWater left, float[] heights, int n, float step, float half)
    {
        if (left is not { Left: true }) return null;
        var made = new LeftFine(left) { corner = -Vector2.one * half, wide = Mathf.CeilToInt(2f * half / Tile) };
        made.Streams();
        var laid = new byte[made.wide * made.wide][];
        GridRows.Each(made.wide, y =>
        {
            for (int x = 0; x < made.wide; x++) laid[y * made.wide + x] = made.Square(x, y, left, p => IslandRocks.GroundAt(heights, n, step, half, p));
        });
        made.Packed(laid);
        return made;
    }

    void Streams()
    {
        for (int k = 1; k < channels.Count; k++)
        {
            if (channels[k].z <= 0f) continue;
            float past = channels[k].z + Bank + 1f;
            Vector2 a = channels[k - 1], b = channels[k], lo = (Vector2.Min(a, b) - corner - Vector2.one * past) / Tile, hi = (Vector2.Max(a, b) - corner + Vector2.one * past) / Tile;
            int x0 = Mathf.Max(0, Mathf.FloorToInt(lo.x)), y0 = Mathf.Max(0, Mathf.FloorToInt(lo.y)), across = Mathf.Min(wide - 1, Mathf.FloorToInt(hi.x)) - x0 + 1, up = Mathf.Min(wide - 1, Mathf.FloorToInt(hi.y)) - y0 + 1;
            for (int o = 0; across > 0 && o < across * up; o++) Near((y0 + o / across) * wide + x0 + o % across).Add(k);
        }
    }

    List<int> Near(int where) => runs.TryGetValue(where, out var here) ? here : runs[where] = new List<int>();

    float Within(List<int> near, Vector2 p)
    {
        float most = -Bank;
        foreach (int k in near)
        {
            Vector2 a = channels[k - 1], ab = (Vector2)channels[k] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), half = Mathf.Lerp(channels[k - 1].z > 0f ? channels[k - 1].z : channels[k].z, channels[k].z, t);
            most = Mathf.Max(most, half - (p - a - ab * t).magnitude);
        }
        return most;
    }

    byte[] Square(int x, int y, ILeftByWater left, Func<Vector2, float> height)
    {
        var from = corner + new Vector2(x, y) * Tile;
        runs.TryGetValue(y * wide + x, out var near);
        bool any = near != null, dry = false;
        for (int k = 0; k < 25; k++)
        {
            var p = from + new Vector2(k % 5, k / 5) * (Tile / 4f);
            if (height(p) < Drowned) continue;
            dry = true;
            var open = left.Open(p);
            any |= open.x > Least || open.y > Least;
        }
        if (!any || !dry) return null;
        var to = new byte[Side * Side * 4];
        for (int d = 0; d < Side * Side; d++)
        {
            var p = from + new Vector2(d % Side - 0.5f, d / Side - 0.5f) * (Tile / Dots);
            var open = left.Open(p);
            float within = near == null ? -Bank : Within(near, p), strip = Mathf.Clamp01(1f + (within + 0.8f) / Strip) * Mathf.Clamp01(1f - open.y);
            (to[d * 4], to[d * 4 + 1], to[d * 4 + 2], to[d * 4 + 3]) = (Byte(Mathf.Max(open.x, within > -Bank ? strip : 0f) * 0.5f), Byte(open.y), Byte(0.5f + within / (2f * Bank)), 255);
        }
        return to;
    }

    void Packed(byte[][] laid)
    {
        int many = 1;
        foreach (var one in laid) if (one != null) many++;
        rows = Mathf.CeilToInt(many / (float)Across);
        at = new byte[wide * wide * 4];
        dots = new byte[Across * Side * rows * Side * 4];
        int slot = 0;
        for (int where = 0; where < laid.Length; where++)
        {
            if (laid[where] == null) continue;
            slot++;
            (at[where * 4], at[where * 4 + 1], at[where * 4 + 3]) = ((byte)(slot % Across), (byte)(slot / Across), 255);
            for (int row = 0; row < Side; row++) Array.Copy(laid[where], row * Side * 4, dots, ((slot / Across * Side + row) * Across * Side + slot % Across * Side) * 4, Side * 4);
        }
    }

    public Vector4 Rect => new(corner.x, corner.y, 1f / Tile, 0f);

    public Vector4 Size => new(wide, wide, 1f / (Across * Side), 1f / (rows * Side));

    public bool Reads(Vector2 p, out Vector3 said)
    {
        said = default;
        Vector2 on = (p - corner) / Tile;
        int x = Mathf.FloorToInt(on.x), y = Mathf.FloorToInt(on.y);
        if (x < 0 || y < 0 || x >= wide || y >= wide || at[(y * wide + x) * 4 + 3] == 0) return false;
        float u = at[(y * wide + x) * 4] * Side + 0.5f + (on.x - x) * Dots, v = at[(y * wide + x) * 4 + 1] * Side + 0.5f + (on.y - y) * Dots;
        int i = (int)u, j = (int)v;
        float Read(int c)
        {
            float On(int a, int b) => dots[((j + b) * Across * Side + i + a) * 4 + c] / 255f;
            return Mathf.Lerp(Mathf.Lerp(On(0, 0), On(1, 0), u - i), Mathf.Lerp(On(0, 1), On(1, 1), u - i), v - j);
        }
        said = new Vector3(Read(0) * 2f, Read(1), (Read(2) - 0.5f) * 2f * Bank);
        return true;
    }

    static byte Byte(float v) => (byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f);
}
