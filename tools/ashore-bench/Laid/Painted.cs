// How often a dot is painted (582): solid meshes laid into one picture of 2560x1440 in the very order they are handed over, four samples a dot and dots worked out in blocks of two by two as a card does, so that what each order of drawing makes the card work out can be told apart: as handed over, a square of the place at a time from the nearest, and after a first laying of depth alone.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class Painted
{
    public const int Wide = 2560, High = 1440;
    const float Behind = 0.99999f;
    const string LaidFirst = "after a laying of depth alone";
    static readonly (float x, float y)[] Samples = { (0.375f, 0.125f), (0.875f, 0.375f), (0.125f, 0.625f), (0.625f, 0.875f) };

    readonly Vector3 eye, right, up, ahead;
    readonly float along;
    readonly float[] depth = new float[Wide * High * 4];

    readonly int[] owner = new int[Wide * High * 4];
    int face;

    readonly byte[] times = new byte[Wide * High];

    public long blocks, dots;

    public Painted(Vector3 eye, Vector3 at, float fov)
    {
        this.eye = eye;
        ahead = (at - eye).normalized;
        right = Vector3.Cross(Vector3.up, ahead).normalized;
        up = Vector3.Cross(ahead, right);
        along = High * 0.5f / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
    }

    Vector3 To(Vector3 p)
    {
        var d = p - eye;
        return new Vector3(Vector3.Dot(d, right), Vector3.Dot(d, up), Vector3.Dot(d, ahead));
    }

    public void Lay(IReadOnlyList<Vector3> corners, IReadOnlyList<int> tris, bool depthAlone = false)
    {
        Span<Vector3> kept = stackalloc Vector3[4];
        for (int t = 0; t + 2 < tris.Count; t += 3)
        {
            face++;
            Vector3 a = To(corners[tris[t]]), b = To(corners[tris[t + 1]]), c = To(corners[tris[t + 2]]);
            if (a.z <= SeenFrame.Near && b.z <= SeenFrame.Near && c.z <= SeenFrame.Near) continue;
            if (a.z > SeenFrame.Near && b.z > SeenFrame.Near && c.z > SeenFrame.Near)
            {
                Triangle(a, b, c, depthAlone);
                continue;
            }
            int n = 0;
            Clip(a, b, kept, ref n);
            Clip(b, c, kept, ref n);
            Clip(c, a, kept, ref n);
            for (int k = 2; k < n; k++) Triangle(kept[0], kept[k - 1], kept[k], depthAlone);
        }
    }

    static void Clip(Vector3 from, Vector3 to, Span<Vector3> kept, ref int n)
    {
        bool a = from.z > SeenFrame.Near, b = to.z > SeenFrame.Near;
        if (a) kept[n++] = from;
        if (a != b) kept[n++] = Vector3.Lerp(from, to, (SeenFrame.Near * 1.0001f - from.z) / (to.z - from.z));
    }

    void Triangle(Vector3 a, Vector3 b, Vector3 c, bool depthAlone)
    {
        (float x, float y, float z) At(Vector3 p) => (Wide * 0.5f + along * p.x / p.z, High * 0.5f - along * p.y / p.z, 1f / p.z);
        var (ax, ay, az) = At(a);
        var (bx, by, bz) = At(b);
        var (cx, cy, cz) = At(c);
        float area = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax);
        if (area < 1e-9f) return;
        int x0 = Math.Max(0, (int)MathF.Floor(MathF.Min(ax, MathF.Min(bx, cx)))) & ~1, x1 = (int)MathF.Min(Wide - 1, MathF.Floor(MathF.Max(ax, MathF.Max(bx, cx))));
        int y0 = Math.Max(0, (int)MathF.Floor(MathF.Min(ay, MathF.Min(by, cy)))) & ~1, y1 = (int)MathF.Min(High - 1, MathF.Floor(MathF.Max(ay, MathF.Max(by, cy))));
        for (int y = y0; y <= y1; y += 2)
            for (int x = x0; x <= x1; x += 2)
            {
                bool block = false;
                for (int q = 0; q < 4; q++)
                {
                    int px = x + (q & 1), py = y + (q >> 1);
                    bool dot = false;
                    for (int s = 0; s < 4; s++)
                    {
                        float sx = px + Samples[s].x, sy = py + Samples[s].y;
                        float u = (cx - bx) * (sy - by) - (cy - by) * (sx - bx), v = (ax - cx) * (sy - cy) - (ay - cy) * (sx - cx), w = (bx - ax) * (sy - ay) - (by - ay) * (sx - ax);
                        if (u < 0f || v < 0f || w < 0f) continue;
                        float z = (u * az + v * bz + w * cz) / area;
                        int at = ((py * Wide) + px) * 4 + s;
                        if (z < depth[at]) continue;
                        depth[at] = depthAlone ? z * Behind : z;
                        owner[at] = depthAlone ? -1 : face;
                        dot = true;
                    }
                    if (!dot || depthAlone) continue;
                    block = true;
                    dots++;
                }
                if (!block) continue;
                blocks++;
                for (int q = 0; q < 4; q++)
                {
                    int one = (y + (q >> 1)) * Wide + x + (q & 1);
                    if (times[one] < byte.MaxValue) times[one]++;
                }
            }
    }

    public long Covered()
    {
        long any = 0;
        for (int p = 0; p < Wide * High; p++)
            if (depth[p * 4] > 0f || depth[p * 4 + 1] > 0f || depth[p * 4 + 2] > 0f || depth[p * 4 + 3] > 0f) any++;
        return any;
    }

    public static void Said(IReadOnlyList<Batch> meshes, Vector3 eye, Vector3 at, float fov)
    {
        long covered = 0;
        int[] was = null;
        string into = Environment.GetEnvironmentVariable("PAINTED_TO");
        void Row(string how, Action<Painted> lay)
        {
            var one = new Painted(eye, at, fov);
            lay(one);
            if (covered == 0) covered = one.Covered();
            if (into != null && (was == null || how == LaidFirst)) Kept(System.IO.Path.Combine(into, was == null ? "as-handed-over.pgm" : "depth-first.pgm"), one.times);
            was ??= one.owner;
            if (how == LaidFirst) Console.WriteLine($"the picture's samples painted by another triangle than before: {Differs(was, one.owner, one.face / 2)}");
            Console.WriteLine($"| {how} | {one.dots / 1000} | {one.dots / (double)covered:0.0} | {one.blocks * 4 / 1000} | {one.blocks * 4.0 / covered:0.0} |");
        }
        Console.WriteLine($"| the houses painted, thousand dots of {Wide * High / 1000} | dots | times | with their blocks | times |\n|---|---|---|---|---|");
        Row("as handed over, a mesh a look", p => { foreach (var m in meshes) p.Lay(m.corners, m.tris); });
        Row("the same, the other way round", p => { foreach (var m in meshes.Reverse()) p.Lay(m.corners, m.tris); });
        var squares = meshes.SelectMany(m => BySquare(m, eye).Select(s => (s.away, m, s.tris))).ToList();
        Row("each mesh from the nearest of its squares", p => { foreach (var m in meshes) foreach (var s in BySquare(m, eye).OrderBy(s => s.away)) p.Lay(m.corners, s.tris); });
        Row("every square of every mesh, the nearest first", p => { foreach (var s in squares.OrderBy(s => s.away)) p.Lay(s.m.corners, s.tris); });
        Row(LaidFirst, p =>
        {
            foreach (var m in meshes) p.Lay(m.corners, m.tris, true);
            foreach (var m in meshes) p.Lay(m.corners, m.tris);
        });
        Console.WriteLine($"the houses cover {covered / 1000} thousand dots, {100.0 * covered / (Wide * High):0} in the hundred");
    }

    static void Kept(string file, byte[] times)
    {
        using var to = System.IO.File.Create(file);
        to.Write(System.Text.Encoding.ASCII.GetBytes($"P5 {Wide} {High} 255\n"));
        to.Write(times);
    }

    static long Differs(int[] was, int[] now, int laidBefore)
    {
        long many = 0;
        for (int k = 0; k < was.Length; k++)
            if (was[k] != (now[k] == 0 ? 0 : now[k] - laidBefore)) many++;
        return many;
    }

    static IEnumerable<(float away, List<int> tris)> BySquare(Batch m, Vector3 eye)
    {
        var by = new Dictionary<(int, int), (Vector3 lo, Vector3 hi, List<int> tris)>();
        for (int t = 0; t + 2 < m.tris.Count; t += 3)
        {
            Vector3 a = m.corners[m.tris[t]], b = m.corners[m.tris[t + 1]], c = m.corners[m.tris[t + 2]];
            var key = (Mathf.FloorToInt((a.x + b.x + c.x) / 3f / SquaresBoxed.Square), Mathf.FloorToInt((a.z + b.z + c.z) / 3f / SquaresBoxed.Square));
            if (!by.TryGetValue(key, out var s)) s = (Vector3.one * float.MaxValue, Vector3.one * float.MinValue, new List<int>());
            s.lo = Vector3.Min(s.lo, Vector3.Min(a, Vector3.Min(b, c)));
            s.hi = Vector3.Max(s.hi, Vector3.Max(a, Vector3.Max(b, c)));
            for (int k = 0; k < 3; k++) s.tris.Add(m.tris[t + k]);
            by[key] = s;
        }
        foreach (var s in by.Values) yield return ((Vector3.Max(s.lo, Vector3.Min(s.hi, eye)) - eye).magnitude, s.tris);
    }
}
