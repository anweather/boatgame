using System.Collections.Generic;
using UnityEngine;

// The edges of what people cut level in a face of rock (#1794, brief 630): a gallery, a stair and a house's floor keep their own ground, and past it the rock falls away over a rounded lip and climbs behind from a foot of broken stone, more here and less there, so no edge is a straight drop that the ground's grid would draw as a row of even teeth. Nearest what is kept decides: where two lie close over each other the drop is half way between them. Then every such face is leant as far as its room lets it, for a sheer one is drawn in even pleats, and juts here and there. With that the rock holds itself, and the straight walls laid along the cuts are taken away; a square, which is built, keeps its own.
public sealed class BrokenLedges
{
    public const float Keeps = 0.5f, HouseKeeps = 0.6f, CourtKeeps = 1.2f, WallKeeps = 1.1f, Reach = 4f, Falls = 0.28f, Climbs = 0.75f, Bends = 2.3f, Uneven = 0.55f, Wide = 3.7f, Small = 1.3f, SmallShare = 0.4f, Juts = 0.45f, Lip = 0.6f, ShelfMost = 1.6f, ShelfRough = 0.35f, ShelfFine = 1.3f, SteepMost = 5f;
    public const int Leans = 14;
    const int Salt = 630;

    readonly Levelled level;
    readonly LandField ground;
    readonly int[] nearest;

    public BrokenLedges(Levelled level, List<FreshPlot> plots)
    {
        this.level = level;
        ground = level.ground;
        nearest = new int[ground.v.Length];
        System.Array.Fill(nearest, -1);
        Kept(plots);
        Spread(1);
        Spread(-1);
        Broken();
        Leant();
        foreach (var r in level.runs)
            if (!OfASquare(r)) level.held.Remove(r);
        level.runs.RemoveAll(r => !OfASquare(r));
    }

    void Kept(List<FreshPlot> plots)
    {
        foreach (var w in level.ways) Kept(w);
        foreach (var p in plots) Kept(p);
        foreach (var r in level.runs)
            if (OfASquare(r))
                foreach (var q in r.line) Kept(new Vector2(q.x, q.z), WallKeeps);
        foreach (var c in level.courts)
            foreach (int o in level.Round(c.at, c.radius + CourtKeeps))
                if (c.Off(ground.At(o)) < CourtKeeps) nearest[o] = o;
        foreach (var c in level.corners)
            Kept(c.at, c.radius + CourtKeeps);
    }

    bool OfASquare(EarthRun r) => level.courts.Exists(c => r.line.TrueForAll(q => c.Reaches(new Vector2(q.x, q.z), c.ring + CourtKeeps)));

    void Kept(Vector2 at, float round)
    {
        foreach (int o in level.Round(at, round)) nearest[o] = o;
    }

    void Kept(FreshPlot p)
    {
        var box = new SquareOblong(p.at, p.front, p.wide, p.deep);
        foreach (int o in level.Round(p.at, (p.wide + p.deep) * 0.5f + 1f))
            if (box.Off(ground.At(o)) < HouseKeeps) nearest[o] = o;
    }

    void Kept(FreshWay w)
    {
        for (int k = 1; k < w.line.Count; k++)
        {
            Vector2 a = w.Flat(k - 1), b = w.Flat(k);
            foreach (int o in level.Round((a + b) * 0.5f, (b - a).magnitude * 0.5f + w.half + Keeps))
                if (FreshLines.Off(ground.At(o), a, b) < w.half + Keeps) nearest[o] = o;
        }
    }

    void Spread(int way)
    {
        int wide = ground.wide, all = nearest.Length;
        for (int n = 0; n < all; n++)
        {
            int o = way > 0 ? n : all - 1 - n, x = o % wide, y = o / wide;
            if (x == 0 || y == 0 || x == wide - 1 || y == wide - 1) continue;
            Nearer(o, o - way);
            Nearer(o, o - way * wide);
            Nearer(o, o - way * (wide + 1));
            Nearer(o, o - way * (wide - 1));
        }
    }

    float Off(int o, int from) => new Vector2(o % ground.wide - from % ground.wide, o / ground.wide - from / ground.wide).magnitude * ground.cell;

    void Nearer(int o, int by)
    {
        int from = nearest[by];
        if (from < 0 || nearest[o] == o || Off(o, from) is var off && off > Reach) return;
        if (nearest[o] < 0 || off < Off(o, nearest[o])) nearest[o] = from;
    }

    void Broken()
    {
        for (int o = 0; o < nearest.Length; o++)
        {
            int from = nearest[o];
            if (from < 0 || from == o || level.before.v[o] < Levelled.Shows) continue;
            float past = Past(o), y = ground.v[from];
            ground.v[o] = Mathf.Clamp(ground.v[o], y - past * Falls, y + past * Climbs);
        }
    }

    float Shelf(int o) => ShelfMost * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-ShelfRough, ShelfRough, Rough(ground.At(o) * ShelfFine)));

    float Past(int o) => Mathf.Pow(Mathf.Max(0f, Off(o, nearest[o]) - Shelf(o)) * (1f + Uneven * Rough(ground.At(o))), Bends);

    void Leant()
    {
        var face = new List<int>();
        for (int o = 0; o < nearest.Length; o++)
            if (nearest[o] >= 0 && nearest[o] != o && level.before.v[o] >= Levelled.Shows) face.Add(o);
        var to = new float[face.Count];
        for (int turn = 0; turn < Leans; turn++)
        {
            for (int k = 0; k < to.Length; k++) to[k] = Round(face[k]);
            for (int k = 0; k < to.Length; k++) ground.v[face[k]] = to[k];
        }
        for (int k = 0; k < to.Length; k++) to[k] = Mathf.Min(Steep(face[k]), SteepMost) * Rough(ground.At(face[k]) + Vector2.one * Salt) * Juts * Mathf.Clamp01(Off(face[k], nearest[face[k]]) - ground.cell);
        for (int k = 0; k < to.Length; k++)
            if (face[k] is var o) ground.v[o] = Mathf.Max(ground.v[o] + to[k], Off(o, nearest[o]) < Shelf(o) + Lip ? ground.v[nearest[o]] - Past(o) * Falls : float.MinValue);
    }

    float Round(int o)
    {
        int up = ground.wide;
        var v = ground.v;
        return v[o] * 0.25f + (v[o - 1] + v[o + 1] + v[o - up] + v[o + up]) * 0.125f + (v[o - up - 1] + v[o - up + 1] + v[o + up - 1] + v[o + up + 1]) * 0.0625f;
    }

    float Steep(int o) => new Vector2(ground.v[o + 1] - ground.v[o - 1], ground.v[o + ground.wide] - ground.v[o - ground.wide]).magnitude / (ground.cell * 2f);

    static float Rough(Vector2 p) => (IslandPlan.Noise(p / Wide) * (1f - SmallShare) + IslandPlan.Noise(p / Small + Vector2.one * Salt) * SmallShare) * 2f;
}
