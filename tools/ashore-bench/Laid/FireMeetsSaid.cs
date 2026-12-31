// What a village's fire throws (614, FireMeets, SidesInPicture): `where <seed> --at village-night --fire-meets` counts what each of its six sides is handed today, part by part, and what is left of the village when only what the fire meets first is thrown, at the sides the picture can read; then draws the fire's shadow at its own 512 dots a side from all of the village and from what is left, and says how many dots differ.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class FireMeetsSaid
{
    public const float Reach = 18f;

    static bool Handed(Vector3 lo, Vector3 hi, Vector3 light, int side)
    {
        if ((Vector3.Max(lo, Vector3.Min(hi, light)) - light).sqrMagnitude > Reach * Reach) return false;
        var ahead = FireMeets.Ahead[side];
        var (right, up) = FireMeets.Across(side);
        float wide = Mathf.Tan(45.5f * Mathf.Deg2Rad);
        bool In(Vector3 n) => (n.x > 0f ? hi.x - light.x : lo.x - light.x) * n.x + (n.y > 0f ? hi.y - light.y : lo.y - light.y) * n.y + (n.z > 0f ? hi.z - light.z : lo.z - light.z) * n.z > 0f;
        return In(ahead) && In(ahead * wide + right) && In(ahead * wide - right) && In(ahead * wide + up) && In(ahead * wide - up);
    }

    public static void Said(ShadeCells shade, Vector3 light, List<Batch> all, Vector3 eye, Vector3 way)
    {
        Vector3 ahead = way.normalized, across = Vector3.Cross(Vector3.up, ahead).normalized, over = Vector3.Cross(ahead, across);
        float high = Mathf.Tan(30f * Mathf.Deg2Rad), wide = high * 16f / 9f;
        int seen = SidesInPicture.Seen(light, Reach, eye, ahead + across * wide + over * high, ahead - across * wide + over * high, ahead - across * wide - over * high, ahead + across * wide - over * high);
        Console.WriteLine($"the fire's light at {light}, {(light - eye).magnitude:0.0} m from the eye; its sides in the picture: {string.Join(" ", Enumerable.Range(0, 6).Select(s => (seen >> s & 1) == 1 ? s.ToString() : "-"))}");
        foreach (var part in all.Where(b => b.casts).GroupBy(b => b.part.StartsWith("the made village's shade") ? "the village" : b.part))
        {
            var sides = Enumerable.Range(0, 6).Select(s => part.Where(b => Handed(b.lo, b.hi, light, s)).ToList()).ToList();
            if (sides.All(s => s.Count == 0)) continue;
            Console.WriteLine($"  {part.Key}: {sides.Sum(s => s.Sum(b => b.Triangles)) / 1000f:0.0}k in {sides.Sum(s => s.Sum(b => b.draws))} draws, by side {string.Join(" ", sides.Select(s => (s.Sum(b => b.Triangles) / 1000f).ToString("0.0")))}");
        }
        var clock = System.Diagnostics.Stopwatch.StartNew();
        var parts = ShadeCells.Whole(shade.cells);
        var left = FireMeets.First(parts, light, Reach);
        double took = clock.Elapsed.TotalSeconds;
        var thrown = Enumerable.Range(0, 6).Select(s => left.Where(p => Handed(p.lo, p.hi, light, s)).ToList()).ToList();
        string Of(IEnumerable<int> sides) => $"{sides.Sum(s => thrown[s].Sum(p => p.tris.Length / 3)) / 1000f:0.0}k in {sides.Sum(s => thrown[s].Count)} draws";
        Console.WriteLine($"  what the fire meets first: {left.Sum(p => p.tris.Length / 3)} triangles in {left.Count} pieces, {left.Sum(p => p.at.Length)} corners, found in {took:0.00} s; handed to all sides {Of(Enumerable.Range(0, 6))}, by side {string.Join(" ", thrown.Select(s => (s.Sum(p => p.tris.Length / 3) / 1000f).ToString("0.0")))}");
        var each = Enumerable.Range(0, ShadeCells.From.Length + 1).SelectMany(l => shade.cells.SelectMany(c => new[] { c.shapes[l].tris, c.shapes[l].sheets })).Select(t => (corners: t.Distinct().Count(), tris: t.Length)).ToList();
        Console.WriteLine($"  the shapes kept for the moon's hours: {each.Sum(q => q.corners * 6L + (q.corners + 31) / 32 * 4L + q.tris * (q.corners <= ushort.MaxValue ? 2L : 4L)) / 1048576f:0.0} MB");
        var kept = left.Where(p => (seen >> p.side & 1) == 1).ToList();
        Console.WriteLine($"  and only the sides in the picture: {Enumerable.Range(0, 6).Sum(s => kept.Where(p => Handed(p.lo, p.hi, light, s)).Sum(p => p.tris.Length / 3)) / 1000f:0.0}k in {Enumerable.Range(0, 6).Sum(s => kept.Count(p => Handed(p.lo, p.hi, light, s)))} draws");
        for (int s = 0; s < 6; s++)
        {
            var (differ, any, worst) = Differs(parts, left, light, s);
            Console.WriteLine($"  side {s}: {differ} of {any} dots of the shadow another by more than 2 cm, the worst by {worst:0.00} m");
        }
    }

    static (int differ, int any, float worst) Differs(List<SunMeets.Part> parts, List<FireMeets.Piece> left, Vector3 light, int side)
    {
        const int Size = 512;
        float dots = Size * 0.5f / Mathf.Tan(45.5f * Mathf.Deg2Rad);
        var ahead = FireMeets.Ahead[side];
        var (right, up) = FireMeets.Across(side);
        var whole = new float[Size * Size];
        var cut = new float[Size * Size];
        void Lay(float[] into, IReadOnlyList<Vector3> at, int[] tris, bool front)
        {
            for (int t = 0; t < tris.Length; t += 3)
            {
                if (front && Vector3.Dot(Vector3.Cross(at[tris[t + 1]] - at[tris[t]], at[tris[t + 2]] - at[tris[t]]), light - at[tris[t]]) <= 0f) continue;
                Vector3 Seen(int c) => new(Vector3.Dot(at[tris[t + c]] - light, right), Vector3.Dot(at[tris[t + c]] - light, up), Vector3.Dot(at[tris[t + c]] - light, ahead));
                var corners = new[] { Seen(0), Seen(1), Seen(2) };
                var held = new List<Vector3>();
                for (int k = 0; k < 3; k++)
                {
                    Vector3 one = corners[k], next = corners[(k + 1) % 3];
                    if (one.z >= FireMeets.Near) held.Add(one);
                    if (one.z >= FireMeets.Near != next.z >= FireMeets.Near) held.Add(Vector3.Lerp(one, next, (FireMeets.Near - one.z) / (next.z - one.z)));
                }
                for (int k = 1; k + 1 < held.Count; k++) Fill(into, On(held[0]), On(held[k]), On(held[k + 1]));
            }
        }
        Vector3 On(Vector3 q) => new(q.x / q.z * dots + Size * 0.5f, q.y / q.z * dots + Size * 0.5f, 1f / q.z);
        void Fill(float[] into, Vector3 a, Vector3 b, Vector3 c)
        {
            float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            if (Mathf.Abs(area) < 1e-9f) return;
            int x0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - 0.5f)), x1 = Mathf.Min(Size - 1, Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - 0.5f));
            int y0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - 0.5f)), y1 = Mathf.Min(Size - 1, Mathf.FloorToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - 0.5f));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f, u = ((c.x - b.x) * (py - b.y) - (c.y - b.y) * (px - b.x)) / area, v = ((a.x - c.x) * (py - c.y) - (a.y - c.y) * (px - c.x)) / area;
                    if (u < 0f || v < 0f || u + v > 1f) continue;
                    into[y * Size + x] = Mathf.Max(into[y * Size + x], u * a.z + v * b.z + (1f - u - v) * c.z);
                }
        }
        for (int p = 0; p < parts.Count; p++) Lay(whole, parts[p].at, parts[p].tris, p % 2 == 1);
        foreach (var p in left) if (p.side == side) Lay(cut, p.at, p.tris, false);
        int differ = 0, any = 0;
        float worst = 0f;
        for (int k = 0; k < whole.Length; k++)
        {
            float across = (k % Size + 0.5f - Size * 0.5f) / dots, along = (k / Size + 0.5f - Size * 0.5f) / dots, ray = Mathf.Sqrt(1f + across * across + along * along);
            float was = whole[k] == 0f ? Reach : Mathf.Min(Reach, ray / whole[k]), now = cut[k] == 0f ? Reach : Mathf.Min(Reach, ray / cut[k]);
            if (was < Reach) any++;
            if (Mathf.Abs(was - now) <= 0.02f) continue;
            differ++;
            worst = Mathf.Max(worst, Mathf.Abs(was - now));
        }
        return (differ, any, worst);
    }
}
