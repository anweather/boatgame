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

    public static float BurstHigh(float big, float fell) => Mathf.Min(70f, 0.6f * big + 0.45f * fell + 8f);

    public static float DomeHigh(float fell) => Mathf.Min(45f, 0.4f * fell + 10f);

    public static float CloudHigh(float fell) => Mathf.Min(90f, 0.6f * fell + 15f);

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

    public static SlabFacets Facets(int seed, CalvingShown s, in IceCalving.Block b, float[] outward, float[] up, float[] set) => new CalvingBlockFaces(seed, s, b, outward, up, set).Closed();

    public static float OutwardAt(float[] outward, float[] up, float y)
    {
        int top = IceWall.FaceRowsTop;
        for (int row = 2; row < top; row++)
            if (y <= up[row + 1]) return Mathf.Lerp(outward[row], outward[row + 1], Mathf.InverseLerp(up[row], up[row + 1], y));
        return outward[top];
    }
}
