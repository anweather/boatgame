// A dark place's light for whatever moves in it or has no corners of its own to keep it in (people, things, hands, a small house): a box of cells round the place, each knowing how much of the sky it sees, the lamps' light and the way it comes, and what the sun's beam throws there at its few moments. The cells are laid once, with the lamps' groups apart; when a group is dimmed only the sum is made again. Of a house or a ship, whose walls are thinner than a cell, the box counts within alone: each cell says whether it lies there, those outside the walls hold what is within them, and what is seen outside is lit as it was.
using System;
using UnityEngine;

public sealed class DarkBox
{
    public const int BytesACell = 12, EvenedInRock = 3;

    public readonly Vector3 low, size;
    public readonly int across, up, deep;
    readonly LaidOne[] cells;
    readonly bool[] within;
    readonly bool shell;

    public readonly Color32[] light, way, thrown;

    public int Count => cells.Length;

    public DarkBox(Vector3 low, Vector3 high, float cell, int most, LaidLight from, Func<Vector3, bool> inRock = null, Func<Vector3, bool> indoors = null)
    {
        this.low = low;
        size = high - low;
        while (Cells(size.x, cell) * (long)Cells(size.y, cell) * Cells(size.z, cell) > most) cell *= 1.05f;
        (across, up, deep) = (Cells(size.x, cell), Cells(size.y, cell), Cells(size.z, cell));
        var at = new Vector3[across * up * deep];
        for (int i = 0; i < at.Length; i++) at[i] = Middle(i);
        shell = indoors != null;
        within = Array.ConvertAll(at, p => shell ? indoors(p) : inRock == null || !inRock(p));
        cells = Asked(at, from);
        if (shell || inRock != null) Fill(Array.ConvertAll(within, w => !w));
        (light, way, thrown) = (new Color32[at.Length], new Color32[at.Length], new Color32[at.Length]);
        Sum(null);
    }

    public DarkBox(Vector3 low, Vector3 size, int across, int up, int deep, LaidCorner[] kept)
    {
        (this.low, this.size, this.across, this.up, this.deep) = (low, size, across, up, deep);
        cells = Array.ConvertAll(kept, c => c.Read());
        (light, way, thrown) = (new Color32[kept.Length], new Color32[kept.Length], new Color32[kept.Length]);
        Sum(null);
    }

    public LaidCorner[] Cells() => shell ? throw new InvalidOperationException("the box of a house or a ship is not kept, for which of its cells lie within would be lost") : LaidCorner.Of(cells);

    LaidOne[] Asked(Vector3[] at, LaidLight from)
    {
        var asked = Array.FindAll(at, p => within[CellOf(p)]);
        var laid = from.Of(asked);
        var all = new LaidOne[at.Length];
        for (int i = 0, k = 0; i < all.Length; i++)
            if (within[i]) all[i] = laid[k++];
        return all;
    }

    static int Cells(float wide, float cell) => Mathf.Max(2, Mathf.CeilToInt(wide / cell));

    public Vector3 Middle(int i) => low + new Vector3((i % across + 0.5f) / across * size.x, (i / across % up + 0.5f) / up * size.y, (i / (across * up) + 0.5f) / deep * size.z);

    void Fill(bool[] rock)
    {
        int[] steps = { 1, -1, across, -across, across * up, -across * up };
        for (int round = 0; round < EvenedInRock; round++)
        {
            var was = new bool[rock.Length];
            for (int i = 0; i < was.Length; i++) was[i] = rock[i];
            for (int i = 0; i < cells.Length; i++)
                if (was[i]) rock[i] = !Beside(i, steps, was);
        }
    }

    bool Beside(int i, int[] steps, bool[] rock)
    {
        var sum = new LaidOne();
        int many = 0;
        foreach (int step in steps)
        {
            int to = i + step;
            if (to < 0 || to >= cells.Length || rock[to]) continue;
            var c = cells[to];
            if (many++ == 0) (sum.firstGroup, sum.secondGroup) = (c.firstGroup, c.secondGroup);
            (sum.first, sum.second, sum.sky, sum.way, sum.thrown) = (sum.first + c.first, sum.second + c.second, sum.sky + c.sky, sum.way + c.way, sum.thrown + c.thrown);
        }
        if (many == 0) return false;
        (sum.first, sum.second, sum.sky, sum.way, sum.thrown) = (sum.first / many, sum.second / many, sum.sky / many, sum.way / many, sum.thrown / many);
        cells[i] = sum;
        return true;
    }

    public void Sum(float[] groups)
    {
        float Now(int g) => groups == null || g >= groups.Length ? 1f : groups[g];
        for (int i = 0; i < cells.Length; i++)
        {
            var c = cells[i];
            c.first = c.first * Now(c.firstGroup) + c.second * Now(c.secondGroup);
            c.second = Vector3.zero;
            var k = LaidCorner.Of(c);
            light[i] = k.first;
            way[i] = new Color32((byte)Mathf.RoundToInt(127.5f + 127.5f * Mathf.Clamp(c.way.x, -1f, 1f)), (byte)Mathf.RoundToInt(127.5f + 127.5f * Mathf.Clamp(c.way.y, -1f, 1f)), (byte)Mathf.RoundToInt(127.5f + 127.5f * Mathf.Clamp(c.way.z, -1f, 1f)), (byte)(shell && !within[i] ? 0 : 255));
            thrown[i] = k.thrown;
        }
    }

    public float[] Weights()
    {
        var all = new float[LaidCorner.Groups];
        foreach (var c in cells)
        {
            all[c.firstGroup] += LaidLight.Bright(c.first);
            all[c.secondGroup] += LaidLight.Bright(c.second);
        }
        return all;
    }

    public static float Together(float[] weights, float[] groups)
    {
        float lit = 0f, whole = 0f;
        for (int g = LaidSum.Everybodys + 1; g < weights.Length; g++) (lit, whole) = (lit + weights[g] * groups[g], whole + weights[g]);
        return whole > 0f ? lit / whole : 1f;
    }

    int CellOf(Vector3 p)
    {
        int Cell(float v, float from, float wide, int many) => Mathf.Clamp(Mathf.FloorToInt((v - from) / wide * many), 0, many - 1);
        return (Cell(p.z, low.z, size.z, deep) * up + Cell(p.y, low.y, size.y, up)) * across + Cell(p.x, low.x, size.x, across);
    }

    public LaidOne At(Vector3 p)
    {
        int cell = CellOf(p);
        return shell && !within[cell] ? new LaidOne { sky = 1f } : cells[cell];
    }

    public bool Holds(Vector3 p) => p.x >= low.x && p.y >= low.y && p.z >= low.z && p.x <= low.x + size.x && p.y <= low.y + size.y && p.z <= low.z + size.z;
}
