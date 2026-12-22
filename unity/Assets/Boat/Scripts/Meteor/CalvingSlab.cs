using System.Collections.Generic;
using UnityEngine;

// A calving of the ice wall as plain sums (W05, IceCalvings plays it): which calvings and bites are near the eye, the slab's span, foot and drop, where its front stands, and each falling block's facets (their places, their rows on the wall's look, their depth and shade), as the seed and the world's clock say.
public class CalvingShown
{
    public IceCalving.Calving plan;
    public readonly List<double> cracks = new();
    public readonly List<double> trickles = new();
    public int crack, trickle;
    public float x0, x1, low, top, face, falls, drop;
    public bool fell, landed, ringed;
    public readonly List<IceCalving.Block> blocks = new();
    public bool[] splashed;
    public Vector3 pivot;
    public readonly List<IceBreaks.Bite> before = new();
}

public sealed class SlabFacets
{
    public Vector3 middle;
    public List<int> facets;
    public List<Vector3> points;
    public List<Vector4> paint;
    public List<Vector2> uv, look;
}

public static class CalvingSlab
{
    public const float Reach = 6000f, Step = 2.5f, Proud = 0.3f, BittenLow = 0.2f, Fresh = 1800f;

    public static long KeyOf(in IceCalving.Calving c) => ((long)c.stretch << 32) ^ c.k;

    public static void Near(int seed, float x, double now, List<IceCalving.Calving> near)
    {
        IceCalving.Near(seed, x, Reach, now - IceCalving.Lasts, now + IceCalving.CracksFor + 2.0, near);
        foreach (var b in IceBreaks.Bites)
        {
            if (b.at < now - IceCalving.Lasts || b.at > now + 2.0) continue;
            float bx = World.Near(b.x, x);
            if (Mathf.Abs(bx - x) > Reach) continue;
            near.Add(new IceCalving.Calving { stretch = -1, k = b.id, at = b.at, x = bx, width = b.width, low = BittenLow, thick = b.depth });
        }
    }

    public static float Freshness(float since) => since >= 0f ? Mathf.Clamp01(since / 1.5f) * (1f - Mathf.Clamp01(since / Fresh)) : 0f;

    public static void Begin(CalvingShown s, int seed, double now)
    {
        var c = s.plan;
        IceCalving.Cracks(seed, c, s.cracks);
        IceCalving.Trickles(seed, c, s.trickles);
        while (s.crack < s.cracks.Count && s.cracks[s.crack] < now - 0.5) s.crack++;
        while (s.trickle < s.trickles.Count && s.trickles[s.trickle] < now - 0.5) s.trickle++;
        s.x0 = Mathf.Round((c.x - c.width * 0.5f) / Step) * Step;
        s.x1 = Mathf.Max(s.x0 + 2f * Step, Mathf.Round((c.x + c.width * 0.5f) / Step) * Step);
        var outward = new float[IceWall.Rows];
        var up = new float[IceWall.Rows];
        var set = new float[IceWall.Rows];
        float top = float.MaxValue;
        for (float x = s.x0; x <= s.x1 + 0.01f; x += Step)
        {
            IceWall.ColumnAt(seed, x, outward, up, set);
            top = Mathf.Min(top, up[IceWall.FaceRowsTop]);
        }
        s.top = top;
        s.low = Mathf.Max(c.low * top, 1.5f);
        IceBreaks.Active(seed, c.x, c.width + IceBreaks.MostWide, c.at - 0.01, s.before);
        s.face = IceBreaks.Face(seed, c.x, c.at - 0.01, s.before);
        s.drop = s.low + 0.5f * (top - s.low);
        s.falls = IceCalving.FallsFor(s.drop);
        s.fell = now > c.at + 0.5;
        s.landed = now > c.at + s.falls;
        s.ringed = now > c.at;
    }

    public static long RingTick(CalvingShown s, int tps) => (long)((s.plan.at + s.falls * 0.8) * tps);

    public static void Lay(int seed, CalvingShown s, float[] outward, float[] up, float[] set)
    {
        var c = s.plan;
        float frontZ = 0f;
        int n = 0;
        for (float x = s.x0; x <= s.x1 + 0.01f; x += Step, n++)
        {
            IceWall.ColumnAt(seed, x, outward, up, set);
            frontZ += IceBreaks.Face(seed, x, c.at - 0.01, s.before) - OutwardAt(outward, up, s.low) - Proud;
        }
        frontZ /= Mathf.Max(n, 1);
        s.pivot = new Vector3(c.x, s.low, frontZ);
        IceCalving.Blocks(seed, c, s.x0, s.x1, s.low, s.top, c.thick, s.blocks);
        s.splashed = new bool[s.blocks.Count];
    }

    public static SlabFacets Facets(int seed, CalvingShown s, in IceCalving.Block b, float[] outward, float[] up, float[] set)
    {
        var c = s.plan;
        int n = Mathf.Max(3, Mathf.RoundToInt((b.y1 - b.y0) / 5f) + 1), columns = Mathf.Max(2, Mathf.RoundToInt((b.x1 - b.x0) / Step) + 1);
        var front = new Vector3[columns, n];
        var back = new Vector3[columns, n];
        var shades = new float[columns];
        var middle = s.pivot + b.middle;
        for (int i = 0; i < columns; i++)
        {
            float x = Mathf.Lerp(b.x0, b.x1, (float)i / (columns - 1));
            float face = IceBreaks.Face(seed, x, c.at - 0.01, s.before);
            shades[i] = IceWall.ColumnAt(seed, x, outward, up, set);
            for (int j = 0; j < n; j++)
            {
                float y = Mathf.Lerp(b.y0, b.y1, (float)j / (n - 1));
                float o = OutwardAt(outward, up, y);
                float broken = (j == 0 && b.y0 > s.low + 0.1f) || (j == n - 1 && b.y1 < s.top - 0.1f) ? 1.2f * (Seeded.Unit(seed, i, j, 7593) - 0.5f) : 0f;
                front[i, j] = new Vector3(x, y + broken, face - o - Proud);
                back[i, j] = new Vector3(x, y + broken, face - o + c.thick);
            }
        }
        int key = Mathf.RoundToInt(b.x0 * 4f) ^ (Mathf.RoundToInt(b.y0 * 4f) << 12);
        float Jag(int i, int j, int salt) => Seeded.Unit(seed, key + i * 977, j, salt) - 0.5f;
        for (int i = 0; i < columns; i++)
            for (int j = 0; j < n; j++)
            {
                bool endI = i == 0 || i == columns - 1, endJ = j == 0 || j == n - 1;
                var rim = new Vector3(endI ? Jag(i, j, 7597) * 1.8f : 0f, endJ ? Jag(i, j, 7598) * 1.6f : 0f, 0f);
                if (endI && endJ) rim += new Vector3(i == 0 ? 0.9f : -0.9f, j == 0 ? 0.8f : -0.8f, 0f);
                front[i, j] += rim + new Vector3(0f, 0f, -Jag(i, j, 7599) * (endI || endJ ? 0.9f : 0.45f));
                back[i, j] += rim + new Vector3(Jag(i, j, 7600) * 0.8f, Jag(i, j, 7601) * 0.8f, Jag(i, j, 7602) * 0.45f * c.thick);
            }
        var points = new List<Vector3>();
        var paint = new List<Vector3>();
        var uv = new List<Vector2>();
        var look = new List<Vector2>();
        var tris = new List<int>();
        float rowOf(float y) => Mathf.Lerp(5f, 14f, Mathf.InverseLerp(s.low, s.top, y));
        void Band(System.Func<int, int, Vector3> at, int count, System.Func<int, int, float> row, float deep)
        {
            int start = points.Count;
            for (int i = 0; i < columns; i++)
                for (int j = 0; j < count; j++)
                {
                    var p = at(i, j);
                    points.Add(p - middle);
                    paint.Add(p);
                    uv.Add(new Vector2(p.x, row(i, j)));
                    look.Add(new Vector2(deep, shades[i]));
                }
            for (int i = 1; i < columns; i++)
                for (int j = 0; j + 1 < count; j++)
                {
                    int a0 = start + (i - 1) * count + j, b0 = start + i * count + j;
                    tris.Add(a0); tris.Add(a0 + 1); tris.Add(b0);
                    tris.Add(b0); tris.Add(a0 + 1); tris.Add(b0 + 1);
                }
        }
        bool topOfSlab = b.y1 >= s.top - 0.1f;
        Band((i, j) => front[i, j], n, (i, j) => rowOf(front[i, j].y), 0f);
        Band((i, j) => j == 0 ? front[i, n - 1] : back[i, n - 1], 2, (i, j) => topOfSlab ? IceWall.SnowRow + 1f : 8f, topOfSlab ? 0f : 12f);
        Band((i, j) => back[i, n - 1 - j], n, (i, j) => 8f, 12f);
        Band((i, j) => j == 0 ? back[i, 0] : front[i, 0], 2, (i, j) => 6f, 12f);
        for (int side = 0; side < 2; side++)
        {
            int i = side == 0 ? 0 : columns - 1, start = points.Count;
            for (int j = 0; j < n; j++) { points.Add(front[i, j] - middle); paint.Add(front[i, j]); uv.Add(new Vector2(front[i, j].x, 8f)); look.Add(new Vector2(12f, shades[i])); }
            for (int j = n - 1; j >= 0; j--) { points.Add(back[i, j] - middle); paint.Add(back[i, j]); uv.Add(new Vector2(back[i, j].x, 8f)); look.Add(new Vector2(12f, shades[i])); }
            for (int k = 1; k + 1 < 2 * n; k++)
            {
                if (side == 0) { tris.Add(start); tris.Add(start + k + 1); tris.Add(start + k); }
                else { tris.Add(start); tris.Add(start + k); tris.Add(start + k + 1); }
            }
        }
        var facets = new List<int>(tris.Count);
        var fp = new List<Vector3>(tris.Count);
        var fpaint = new List<Vector4>(tris.Count);
        var fuv = new List<Vector2>(tris.Count);
        var flook = new List<Vector2>(tris.Count);
        foreach (int t in tris)
        {
            facets.Add(fp.Count);
            fp.Add(points[t]);
            fpaint.Add(new Vector4(paint[t].x, paint[t].y, paint[t].z, -1f));
            fuv.Add(uv[t]);
            flook.Add(look[t]);
        }
        return new SlabFacets { middle = middle, facets = facets, points = fp, paint = fpaint, uv = fuv, look = flook };
    }

    public static float OutwardAt(float[] outward, float[] up, float y)
    {
        int top = IceWall.FaceRowsTop;
        for (int row = 2; row < top; row++)
            if (y <= up[row + 1]) return Mathf.Lerp(outward[row], outward[row + 1], Mathf.InverseLerp(up[row], up[row + 1], y));
        return outward[top];
    }
}
