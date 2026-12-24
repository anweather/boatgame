// The near ground with fewer triangles from a way off (#1647): every square of a tile covered once and no more, but for its holes; its sides keeping every point, so no crack opens beside a tile of another fineness; steep squares as the whole tile has them; nothing farther off than the slack says; and far fewer triangles where the ground is smooth.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class ThinGroundTests
{
    const float Step = 3f;

    static (Vector3[] at, Vector3[] ways, Color[] colours) Tile(int w, int h, Func<float, float, float> up)
    {
        var at = new Vector3[w * h];
        var ways = new Vector3[w * h];
        var colours = new Color[w * h];
        for (int k = 0; k < at.Length; k++)
        {
            float x = k % w * Step, z = k / w * Step;
            at[k] = new Vector3(x, up(x, z), z);
            ways[k] = new Vector3(up(x - 1f, z) - up(x + 1f, z), 2f, up(x, z - 1f) - up(x, z + 1f)).normalized;
            colours[k] = new Color(0f, Mathf.Clamp01(at[k].y / 60f), 0f, 1f);
        }
        return (at, ways, colours);
    }

    static float Rolling(float x, float z) => 14f + 6f * Mathf.Sin(x * 0.02f) + 4f * Mathf.Cos(z * 0.027f) + (x > 120f ? Mathf.Min(30f, (x - 120f) * 1.6f) : 0f);

    static bool Hole(int i, int j) => i > 20 && i < 26 && j > 9 && j < 17;

    static float[] Covered(int w, int h, int[] tris, Vector3[] at, Action<int, int, float> each)
    {
        var by = new float[(w - 1) * (h - 1)];
        for (int t = 0; t < tris.Length; t += 3)
        {
            int a = tris[t], b = tris[t + 1], c = tris[t + 2];
            int ax = a % w, ay = a / w, bx = b % w, by1 = b / w, cx = c % w, cy = c / w, area = (bx - ax) * (cy - ay) - (by1 - ay) * (cx - ax);
            Assert.Less(area, 0, "every triangle faces up as the whole tile's do");
            for (int y = Math.Min(ay, Math.Min(by1, cy)); y <= Math.Max(ay, Math.Max(by1, cy)); y++)
                for (int x = Math.Min(ax, Math.Min(bx, cx)); x <= Math.Max(ax, Math.Max(bx, cx)); x++)
                {
                    float U(float px, float py) => ((bx - px) * (cy - py) - (by1 - py) * (cx - px)) / area;
                    float V(float px, float py) => ((cx - px) * (ay - py) - (cy - py) * (ax - px)) / area;
                    foreach (var (dx, dy) in new[] { (0.5f, 0.2f), (0.5f, 0.8f), (0.2f, 0.5f), (0.8f, 0.5f) })
                        if (x < w - 1 && y < h - 1 && U(x + dx, y + dy) > 0f && V(x + dx, y + dy) > 0f && U(x + dx, y + dy) + V(x + dx, y + dy) < 1f) by[y * (w - 1) + x] += 0.25f;
                    float u = U(x, y), v = V(x, y);
                    if (u >= 0f && v >= 0f && u + v <= 1f) each?.Invoke(x, y, at[y * w + x].y - (u * at[a].y + v * at[b].y + (1f - u - v) * at[c].y));
                }
        }
        return by;
    }

    [TestCase(65, 65)]
    [TestCase(65, 37)]
    [TestCase(21, 65)]
    public void ItCoversTheTileAndStaysNearIt(int w, int h)
    {
        var (at, ways, colours) = Tile(w, h, Rolling);
        var thin = new ThinGround(w, h, at, ways, colours, Hole);
        int whole = GroundTiles.Grid(w, h, Hole).Length, last = whole;
        foreach (var slack in ThinGround.Slacks)
        {
            var tris = thin.At(slack);
            var used = new HashSet<int>(tris);
            var by = Covered(w, h, tris, at, (x, y, off) => Assert.LessOrEqual(Mathf.Abs(off), slack.height * 1.001f + 1e-3f, $"the point {x}, {y} at {slack.from} m"));
            for (int k = 0; k < by.Length; k++) Assert.AreEqual(Hole(k % (w - 1), k / (w - 1)) ? 0f : 1f, by[k], 0.01f, $"the square {k % (w - 1)}, {k / (w - 1)} is covered once");
            for (int i = 0; i < w; i++) Assert.IsTrue(used.Contains(i) && used.Contains((h - 1) * w + i), "every point of its near and far sides");
            for (int j = 0; j < h; j++) Assert.IsTrue(used.Contains(j * w) && used.Contains(j * w + w - 1), "every point of its other sides");
            Assert.LessOrEqual(tris.Length, last, "no more triangles from farther off");
            last = tris.Length;
        }
        if (w == h) Assert.Less(last, whole / 2, "and far fewer than the whole tile's");
    }

    [Test]
    public void SteepGroundStaysAsItWas()
    {
        const int n = 65;
        var (at, ways, colours) = Tile(n, n, (x, z) => 5f + Mathf.Max(0f, x - 90f) * 1.5f);
        var tris = new ThinGround(n, n, at, ways, colours).At(ThinGround.Slacks[^1]);
        var known = new HashSet<(int, int, int)>();
        for (int t = 0; t < tris.Length; t += 3) known.Add((tris[t], tris[t + 1], tris[t + 2]));
        var whole = GroundTiles.Grid(n, n);
        for (int t = 0; t < whole.Length; t += 3)
            if (whole[t] % n > 31) Assert.IsTrue(known.Contains((whole[t], whole[t + 1], whole[t + 2])));
    }

    [Test]
    public void TheShoreIsHeldCloser()
    {
        const int n = 65;
        var (at, ways, colours) = Tile(n, n, (x, z) => 0.1f * Mathf.Sin(x * 0.2f));
        var tris = new ThinGround(n, n, at, ways, colours).At(new GroundSlack(0f, 0.4f, 9f, 9f));
        Covered(n, n, tris, at, (x, y, off) => Assert.LessOrEqual(Mathf.Abs(off), 0.4f * ThinGround.ShoreShare * 1.001f + 1e-3f));
    }
}
