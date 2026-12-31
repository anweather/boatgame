using System.Collections.Generic;
using UnityEngine;

// The ground of a city on dikes as it lies in the end (#1794): all its people levelled, streets, house plots and squares, is raised over the flats by a bank of Slope; what the dikes shut in on every side is a salt pan, its floor smooth and a hand under the tide's reach, and what is open to the sea is the flat as the tide left it. Dry land keeps its own height. Each pan is told as the widest oblong of level floor in it.
public sealed class DikesAndPans
{
    public const float Floor = 0.42f, Slope = 1.1f, LeastPan = 6f, FromTheBank = 0.6f, Beside = 1.6f, Behind = 1.4f, BehindAWall = 0.75f, Hollow = 0.5f;

    readonly Levelled level;
    readonly List<FreshPlot> kept;
    readonly LandField ground;
    readonly float[] off, top;
    readonly bool[] open;
    readonly int wide;
    public readonly List<SquareOblong> pans = new();

    public DikesAndPans(Levelled level, List<FreshPlot> plots)
    {
        this.level = level;
        kept = plots;
        ground = level.ground;
        wide = ground.wide;
        off = new float[ground.v.Length];
        open = new bool[ground.v.Length];
        for (int o = 0; o < off.Length; o++) off[o] = level.owner[o] is >= 1000 and < 2000 || level.read.land.bed[ground.At(o)] > BoardedGround.Level - 0.2f ? 0f : 1e6f;
        foreach (var w in level.ways)
            for (int k = 1; k < w.line.Count; k++) Raised((w.Flat(k - 1) + w.Flat(k)) * 0.5f, (w.Flat(k) - w.Flat(k - 1)).magnitude * 0.5f + w.half + Beside, q => FreshLines.Off(q, w.Flat(k - 1), w.Flat(k)) < w.half + Beside);
        foreach (var p in kept)
        {
            var box = new SquareOblong(p.at, p.front, p.wide, p.deep);
            Raised(p.at + p.front * 1.5f, (p.wide + p.deep) * 0.5f + 5f, q => box.Off(q) < Behind || new SquareOblong(p.at + p.front * 2f, p.front, p.wide, p.deep).Off(q) < Behind);
        }
        top = Tops();
        Spread();
        Opened();
        for (int o = 0; o < off.Length; o++)
        {
            if (off[o] <= 0f) continue;
            float bed = open[o] ? level.read.land.bed[ground.At(o)] : Floor;
            ground.v[o] = Mathf.Max(bed, top[o] - off[o] / Slope);
        }
        level.KeepWalls((on, outward) => on.y - ground[new Vector2(on.x, on.z) - outward * BehindAWall] < Hollow);
        Told();
    }

    void Raised(Vector2 at, float round, System.Func<Vector2, bool> on)
    {
        foreach (int o in level.Round(at, round))
            if (off[o] > 0f && on(ground.At(o))) off[o] = 0f;
    }

    void Spread()
    {
        float one = ground.cell, slant = one * 1.4142f;
        for (int o = wide + 1; o < off.Length - wide - 1; o++)
        {
            From(o, o - 1, one);
            From(o, o - wide, one);
            From(o, o - wide - 1, slant);
            From(o, o - wide + 1, slant);
        }
        for (int o = off.Length - wide - 2; o > wide; o--)
        {
            From(o, o + 1, one);
            From(o, o + wide, one);
            From(o, o + wide + 1, slant);
            From(o, o + wide - 1, slant);
        }
    }

    void From(int o, int beside, float far)
    {
        if (off[beside] + far < off[o]) (off[o], top[o]) = (off[beside] + far, top[beside]);
    }

    float[] Tops()
    {
        var top = new float[off.Length];
        for (int o = 0; o < top.Length; o++) top[o] = off[o] <= 0f ? ground.v[o] : BoardedGround.Level;
        return top;
    }

    void Opened()
    {
        var next = new Queue<int>();
        void Ask(int o)
        {
            if (open[o] || off[o] <= 0f) return;
            open[o] = true;
            next.Enqueue(o);
        }
        for (int k = 0; k < wide; k++)
        {
            Ask(k);
            Ask(off.Length - 1 - k);
            Ask(k * wide);
            Ask(k * wide + wide - 1);
        }
        while (next.Count > 0)
        {
            int o = next.Dequeue(), x = o % wide, y = o / wide;
            if (x > 0) Ask(o - 1);
            if (x < wide - 1) Ask(o + 1);
            if (y > 0) Ask(o - wide);
            if (y < wide - 1) Ask(o + wide);
        }
    }

    void Told()
    {
        var d = level.main.districts;
        int far = Mathf.CeilToInt(Levelled.Edge / level.Recipe.terraces.twoRows);
        for (int i = -far; i <= far; i++)
            for (int j = 0; j <= far; j++)
            {
                Vector2 mid = DikeGrid.At(d, new Vector2(i + 0.5f, j + 0.5f)), up = -d.seaward, side = new(up.y, -up.x);
                if (Deep(mid)) Widened(mid, up, side);
            }
    }

    bool Deep(Vector2 p) => ground.Holds(p) && ground.CellOf(p) is var c && !open[c] && off[c] > (top[c] - Floor) * Slope + FromTheBank;

    void Widened(Vector2 mid, Vector2 up, Vector2 side)
    {
        float left = 0f, right = 0f, down = 0f, over = 0f;
        bool Row(Vector2 a, Vector2 b)
        {
            for (float t = 0f; t <= 1f; t += 0.1f)
                if (!Deep(Vector2.Lerp(a, b, t))) return false;
            return true;
        }
        for (int again = 0; again < 120; again++)
        {
            Vector2 P(float x, float y) => mid + side * x + up * y;
            bool more = false;
            if (Row(P(right + 0.5f, -down), P(right + 0.5f, over))) (right, more) = (right + 0.5f, true);
            if (Row(P(-left - 0.5f, -down), P(-left - 0.5f, over))) (left, more) = (left + 0.5f, true);
            if (Row(P(-left, over + 0.5f), P(right, over + 0.5f))) (over, more) = (over + 0.5f, true);
            if (Row(P(-left, -down - 0.5f), P(right, -down - 0.5f))) (down, more) = (down + 0.5f, true);
            if (!more) break;
        }
        if (left + right > LeastPan && down + over > LeastPan) pans.Add(new SquareOblong(mid + side * ((right - left) * 0.5f) + up * ((over - down) * 0.5f), up, left + right, down + over));
    }
}
