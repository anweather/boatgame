using System.Collections.Generic;
using UnityEngine;

// How alike two building kit recipes are in shape alone, their looks taken away (C33): where their solids stand in their own bounds (a grid of Cells a side, the best of the four quarter turns and their mirrors), their proportions (the longer and shorter sides over the height, and the size), which kit parts and plain shapes they are made of and in what shares, and how many solids; each weighed by a setting and summed to 1 for the same shape, 0 for nothing alike. Two cities' pieces of the same kind are to be no likelier than Bound, and no two building types of one city likelier than TypeBound.
public sealed class KitShapeOf
{
    public readonly bool[] cells;
    public readonly float longSide, shortSide, high;
    public readonly float[] parts, shapes;
    public readonly int solids;

    public KitShapeOf(bool[] cells, float longSide, float shortSide, float high, float[] parts, float[] shapes, int solids)
    {
        this.cells = cells;
        this.longSide = longSide;
        this.shortSide = shortSide;
        this.high = high;
        this.parts = parts;
        this.shapes = shapes;
        this.solids = solids;
    }
}

public static class KitLikeness
{
    public const int Cells = 6, Samples = 7;
    public const float Smallest = 0.05f, ProportionScale = 1.2f;
    public const float CellsWeight = 0.4f, ProportionWeight = 0.2f, PartsWeight = 0.15f, ShapesWeight = 0.15f, CountWeight = 0.1f;
    public const float Bound = 0.65f, TypeBound = 0.8f;

    public static KitShapeOf Of(KitRecipe r)
    {
        var solids = new List<KitSolid>(r.All);
        r.Footprint(out var lo, out var hi);
        var ext = Vector3.Max(hi - lo, new Vector3(Smallest, Smallest, Smallest));
        var cells = new bool[Cells * Cells * Cells];
        foreach (var s in solids)
            for (int i = 0; i < Samples; i++)
                for (int j = 0; j < Samples; j++)
                    for (int k = 0; k < Samples; k++)
                    {
                        var l = new Vector3((i + 0.5f) / Samples - 0.5f, (j + 0.5f) / Samples - 0.5f, (k + 0.5f) / Samples - 0.5f);
                        if (!Inside(s.shape, l)) continue;
                        var p = s.at + s.turn * Vector3.Scale(l, s.size);
                        cells[Index(Cell(p.x, lo.x, ext.x), Cell(p.y, lo.y, ext.y), Cell(p.z, lo.z, ext.z))] = true;
                    }
        var parts = new float[System.Enum.GetValues(typeof(KitPart)).Length];
        foreach (var part in r.parts) parts[(int)part] += 1f;
        var shapes = new float[System.Enum.GetValues(typeof(SolidShape)).Length];
        foreach (var s in solids) shapes[(int)s.shape] += 1f;
        return new KitShapeOf(cells, Mathf.Max(ext.x, ext.z), Mathf.Min(ext.x, ext.z), ext.y, Shares(parts), Shares(shapes), solids.Count);
    }

    public static float Between(KitRecipe a, KitRecipe b) => Between(Of(a), Of(b));

    public static float Between(KitShapeOf a, KitShapeOf b) =>
        CellsWeight * CellsAlike(a, b) + ProportionWeight * ProportionsAlike(a, b) + PartsWeight * SharesAlike(a.parts, b.parts)
        + ShapesWeight * SharesAlike(a.shapes, b.shapes) + CountWeight * Mathf.Min(a.solids, b.solids) / (float)Mathf.Max(1, Mathf.Max(a.solids, b.solids));

    public static float CellsAlike(KitShapeOf a, KitShapeOf b)
    {
        float best = 0f;
        for (int turn = 0; turn < 4; turn++)
            for (int mirror = 0; mirror < 2; mirror++)
            {
                int both = 0, either = 0;
                for (int x = 0; x < Cells; x++)
                    for (int y = 0; y < Cells; y++)
                        for (int z = 0; z < Cells; z++)
                        {
                            Turned(x, z, turn, mirror == 1, out int tx, out int tz);
                            bool p = a.cells[Index(x, y, z)], q = b.cells[Index(tx, y, tz)];
                            if (p && q) both++;
                            if (p || q) either++;
                        }
                best = Mathf.Max(best, either == 0 ? 1f : both / (float)either);
            }
        return best;
    }

    public static float ProportionsAlike(KitShapeOf a, KitShapeOf b)
    {
        float d = Mathf.Abs(Mathf.Log(a.longSide / a.high) - Mathf.Log(b.longSide / b.high))
            + Mathf.Abs(Mathf.Log(a.shortSide / a.high) - Mathf.Log(b.shortSide / b.high))
            + Mathf.Abs(Mathf.Log(Mathf.Max(a.longSide, a.high) / Mathf.Max(b.longSide, b.high)));
        return Mathf.Exp(-d / ProportionScale);
    }

    static float SharesAlike(float[] a, float[] b)
    {
        float d = 0f;
        for (int i = 0; i < a.Length; i++) d += Mathf.Abs(a[i] - b[i]);
        return 1f - 0.5f * d;
    }

    static float[] Shares(float[] counts)
    {
        float sum = 0f;
        foreach (var c in counts) sum += c;
        if (sum > 0f)
            for (int i = 0; i < counts.Length; i++) counts[i] /= sum;
        return counts;
    }

    static void Turned(int x, int z, int turn, bool mirror, out int tx, out int tz)
    {
        if (mirror) x = Cells - 1 - x;
        tx = x;
        tz = z;
        for (int t = 0; t < turn; t++)
        {
            int nx = tz, nz = Cells - 1 - tx;
            tx = nx;
            tz = nz;
        }
    }

    static int Cell(float v, float lo, float ext) => Mathf.Clamp(Mathf.FloorToInt((v - lo) / ext * Cells), 0, Cells - 1);

    static int Index(int x, int y, int z) => (x * Cells + y) * Cells + z;

    static bool Inside(SolidShape shape, Vector3 l)
    {
        float taper = (0.5f - l.y) * 0.5f;
        switch (shape)
        {
            case SolidShape.Prism: return Mathf.Abs(l.x) <= taper;
            case SolidShape.Pyramid:
            case SolidShape.Thatch: return Mathf.Abs(l.x) <= taper && Mathf.Abs(l.z) <= taper;
            case SolidShape.Round:
            case SolidShape.Smooth: return l.x * l.x + l.z * l.z <= 0.25f;
            case SolidShape.Cone:
            case SolidShape.RoundThatch: return Mathf.Sqrt(l.x * l.x + l.z * l.z) <= taper;
            case SolidShape.Dome:
                float h = l.y + 0.5f;
                return 4f * (l.x * l.x + l.z * l.z) + h * h <= 1f;
            default: return true;
        }
    }
}
