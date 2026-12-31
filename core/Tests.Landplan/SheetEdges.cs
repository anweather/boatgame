// Where a river's or a brook's water sheet ends in sight (brief 628): every edge that belongs to one triangle alone, with how much of the sheet Boat/River Water still draws there, by that shader's own fades said again in plain sums (its noise taken at its worst). An edge that is drawn, over dry sand or over the sea, is a sheet cut off: the sawtooth at a mouth. Read by RiverMouthTests and by the ashore bench (`sheet-edges`).
using System.Collections.Generic;
using UnityEngine;

public static class SheetEdges
{
    public const float Hand = 0.1f, Seen = 0.06f, Uneven = 0.06f, SeaWithin = 0.6f, Joined = 0.03f;

    public struct Edge
    {
        public Vector3 from, to;
        public float shown, deep, sand;

        public float Long => (to - from).magnitude;

        public Vector3 Middle => (from + to) * 0.5f;
    }

    static float Step(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    public static float Shown(Vector4 more, Vector4 way, float high)
    {
        float deep = more.x, sandy = more.z, over = -deep, up = over - Uneven, shows = Step(-0.012f, 0.03f - 0.024f * sandy, deep);
        float water = shows * Mathf.Max(1f - Mathf.Exp(-Mathf.Max(deep, 0f) * 2.5f), 0.3f * Step(0f, 0.06f - 0.045f * sandy, deep));
        float soaked = Step(Mathf.Lerp(0.12f, 0.23f, sandy), 0f, up), ends = Step(0.36f, 0.31f, over) * (1f - Mathf.Clamp01(way.z));
        float left = sandy > 0.35f && over > 0.06f ? Mathf.Max(Step(0.045f, 0f, Mathf.Abs(over - 0.245f) - Uneven), 0.45f * Step(0.025f, 0f, Mathf.Abs(over - 0.15f) - Uneven)) * Step(0.35f, 0.7f, sandy) : 0f;
        float film = deep > 0f ? 0f : Mathf.Max(0.56f * soaked, 0.8f * left) * ends;
        return Mathf.Max(water, film) * Step(-0.13f, 0.04f, high - Mathf.Max(deep, 0f) * sandy + Uneven);
    }

    public static (int through, int asked) Through(RiverLand land, List<RiverWater.Piece> pieces)
    {
        const float Fine = RiverWater.Fine, OnSand = 0.99f;
        int through = 0, asked = 0;
        foreach (var piece in pieces)
        {
            if (piece.falls) continue;
            for (int t = 0; t < piece.tris.Count; t += 3)
            {
                int i = piece.tris[t], j = piece.tris[t + 1], k = piece.tris[t + 2];
                if (piece.more[i].z < OnSand || piece.more[j].z < OnSand || piece.more[k].z < OnSand || piece.way[i].z > 0.5f || piece.way[j].z > 0.5f || piece.way[k].z > 0.5f) continue;
                Vector3 a = piece.at[i], b = piece.at[j], c = piece.at[k];
                float low = Mathf.Min(a.x, Mathf.Min(b.x, c.x)), near = Mathf.Min(a.z, Mathf.Min(b.z, c.z));
                if (Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - low > Fine * 1.01f) continue;
                float Ground(int x, int z) => land.At(new Vector2(low + x * Fine, near + z * Fine)).ground;
                float p = Ground(0, 0), q = Ground(1, 0), r = Ground(0, 1), d = Ground(1, 1), ground = Mathf.Abs(p - d) < Mathf.Abs(q - r) ? (p + d) * 0.5f : (q + r) * 0.5f;
                asked++;
                if (Halfway(a, b, c) < ground) through++;
            }
        }
        return (through, asked);
    }

    static float Halfway(Vector3 a, Vector3 b, Vector3 c)
    {
        float Flat(Vector3 u, Vector3 v) => (u.x - v.x) * (u.x - v.x) + (u.z - v.z) * (u.z - v.z);
        float ab = Flat(a, b), bc = Flat(b, c), ca = Flat(c, a);
        return ab > bc && ab > ca ? (a.y + b.y) * 0.5f : bc > ca ? (b.y + c.y) * 0.5f : (c.y + a.y) * 0.5f;
    }

    static Vector4 Mix(Vector4 a, Vector4 b, float t) => a * (1f - t) + b * t;

    static (int, int) At(Vector3 p) => (Mathf.RoundToInt(p.x * 50f), Mathf.RoundToInt(p.z * 50f));

    public static List<Edge> Of(List<RiverWater.Piece> pieces, bool brook)
    {
        var once = new Dictionary<((int, int), (int, int)), (Edge edge, int times)>();
        foreach (var p in pieces)
        {
            if (p.falls) continue;
            for (int t = 0; t < p.tris.Count; t += 3)
                for (int e = 0; e < 3; e++)
                {
                    int a = p.tris[t + e], b = p.tris[t + (e + 1) % 3];
                    int parts = brook ? 1 : Mathf.Max(1, Mathf.RoundToInt(Mathf.Max(Mathf.Abs(p.at[a].x - p.at[b].x), Mathf.Abs(p.at[a].z - p.at[b].z)) / RiverWater.Fine));
                    for (int n = 0; n < parts; n++)
                    {
                        float u = n / (float)parts, v = (n + 1f) / parts;
                        Vector3 from = Vector3.Lerp(p.at[a], p.at[b], u), to = Vector3.Lerp(p.at[a], p.at[b], v);
                        var (i, j) = (At(from), At(to));
                        if (i.CompareTo(j) > 0) (i, j) = (j, i);
                        if (once.TryGetValue((i, j), out var known))
                        {
                            once[(i, j)] = (known.edge, known.times + 1);
                            continue;
                        }
                        float Seen(float w) => Shown(Mix(p.more[a], p.more[b], w), Mix(p.way[a], p.way[b], w), Mathf.Lerp(p.at[a].y, p.at[b].y, w));
                        var more = Mix(p.more[a], p.more[b], (u + v) * 0.5f);
                        once[(i, j)] = (new Edge { from = from, to = to, shown = Mathf.Max(Seen((u + v) * 0.5f), Mathf.Min(Seen(u), Seen(v))), deep = more.x, sand = more.z }, 1);
                    }
                }
        }
        var alone = new List<Edge>();
        foreach (var (edge, times) in once.Values)
            if (times == 1) alone.Add(edge);
        return alone.FindAll(e => e.shown > Seen && e.Long > Hand && !(brook && Meets(alone, e)));
    }

    static bool Meets(List<Edge> alone, Edge e) => alone.Exists(o => !(o.from == e.from && o.to == e.to) && Off(e.Middle, o) < Joined);

    static float Off(Vector3 p, Edge e)
    {
        p.y = e.from.y;
        var along = e.to - e.from;
        float t = Mathf.Clamp01(Vector3.Dot(p - e.from, along) / Mathf.Max(along.sqrMagnitude, 1e-6f));
        return (e.from + along * t - p).magnitude;
    }

    public static List<Edge> AtTheMouth(List<Edge> edges) => edges.FindAll(e => e.sand > 0.3f || e.Middle.y < SeaWithin);

    public static float Long(List<Edge> edges)
    {
        float sum = 0f;
        foreach (var e in edges) sum += e.Long;
        return sum;
    }
}
