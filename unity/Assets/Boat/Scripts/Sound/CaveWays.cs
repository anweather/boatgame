using System.Collections.Generic;
using UnityEngine;

// How a sound comes round corners in a cave (brief 320): the hollow's ways as points and which of them see each other, asked of the rock; a sound goes the shortest open way, loses by its metres (more of them between near walls), by every turn and by every tight place, the high of it first, and is heard from where it comes round the last corner, not from where it is: so a friend round two corners is muffled and on the wrong side. What no open way leads to is not heard at all.
public struct CaveCome
{
    public float metres, turned, dull, loud, x, y, z;
    public int corners;
    public bool comes;
}

public sealed class CaveWays
{
    public const float TurnMetres = 5f, TurnLoses = 0.42f, TurnDulls = 0.2f, FarDulls = 0.0011f, NearIs = 1f, TightUnder = 1.2f, TightLoses = 0.5f, FarSight = 200f, Fall = 0.75f, NarrowUnder = 5f, NarrowLosesDb = 0.15f;

    readonly CaveHollow rock;
    readonly float[][] points;
    readonly float[][] metres;

    public float[][] Metres => metres;

    public CaveWays(CaveHollow rock, float[][] points, float sight)
    {
        this.rock = rock;
        this.points = points;
        metres = new float[points.Length][];
        for (int i = 0; i < points.Length; i++) metres[i] = new float[points.Length];
        for (int i = 0; i < points.Length; i++)
            for (int k = i + 1; k < points.Length; k++)
            {
                float far = Far(points[i], points[k]);
                bool open = far <= sight && CaveEcho.Sees(rock, points[i][0], points[i][1], points[i][2], points[k][0], points[k][1], points[k][2]);
                metres[i][k] = metres[k][i] = open ? far : -1f;
            }
    }

    static float Far(float[] a, float[] b) => Mathf.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]) + (a[2] - b[2]) * (a[2] - b[2]));

    bool Open(float[] a, float[] b) => CaveEcho.Sees(rock, a[0], a[1], a[2], b[0], b[1], b[2]);

    static float Turn(float[] a, float[] b, float[] c)
    {
        float ab = Mathf.Max(1e-4f, Far(a, b)), bc = Mathf.Max(1e-4f, Far(b, c));
        float along = ((b[0] - a[0]) * (c[0] - b[0]) + (b[1] - a[1]) * (c[1] - b[1]) + (b[2] - a[2]) * (c[2] - b[2])) / (ab * bc);
        return Mathf.Clamp01((1f - along) * 0.5f);
    }

    public CaveCome Comes(float[] from, float[] ear)
    {
        if (Open(from, ear)) return Told(new List<float[]> { from, ear });
        int n = points.Length;
        var cost = new float[n];
        var came = new int[n];
        var done = new bool[n];
        for (int i = 0; i < n; i++)
        {
            came[i] = -1;
            cost[i] = Far(from, points[i]) < FarSight && Open(from, points[i]) ? Far(from, points[i]) : float.MaxValue;
        }
        int last = -1;
        float least = float.MaxValue;
        for (int round = 0; round < n; round++)
        {
            int at = -1;
            for (int i = 0; i < n; i++)
                if (!done[i] && cost[i] < float.MaxValue && (at < 0 || cost[i] < cost[at])) at = i;
            if (at < 0 || cost[at] >= least) break;
            done[at] = true;
            var before = came[at] < 0 ? from : points[came[at]];
            if (Far(points[at], ear) < FarSight && Open(points[at], ear))
            {
                float whole = cost[at] + Far(points[at], ear) + TurnMetres * Turn(before, points[at], ear);
                if (whole < least) (least, last) = (whole, at);
            }
            for (int i = 0; i < n; i++)
            {
                if (done[i] || metres[at][i] < 0f) continue;
                float next = cost[at] + metres[at][i] + TurnMetres * Turn(before, points[at], points[i]);
                if (next >= cost[i]) continue;
                cost[i] = next;
                came[i] = at;
            }
        }
        if (last < 0) return new CaveCome { comes = false };
        var way = new List<float[]> { ear };
        for (int at = last; at >= 0; at = came[at]) way.Insert(0, points[at]);
        way.Insert(0, from);
        return Told(way);
    }

    CaveCome Told(List<float[]> way)
    {
        var told = new CaveCome { comes = true, loud = 1f };
        float narrow = 0f;
        for (int i = 1; i < way.Count; i++)
        {
            float leg = Far(way[i - 1], way[i]);
            told.metres += leg;
            if (rock((way[i - 1][0] + way[i][0]) * 0.5f, (way[i - 1][1] + way[i][1]) * 0.5f, (way[i - 1][2] + way[i][2]) * 0.5f) < NarrowUnder) narrow += leg;
            if (i + 1 >= way.Count) continue;
            float turn = Turn(way[i - 1], way[i], way[i + 1]);
            told.turned += turn;
            if (turn > 0.12f) told.corners++;
            float wide = 2f * rock(way[i][0], way[i][1], way[i][2]), tight = Mathf.Clamp01(1f - wide / TightUnder);
            told.loud *= 1f - TightLoses * tight;
        }
        told.loud *= Mathf.Exp(-TurnLoses * 4f * told.turned) * Mathf.Pow(NearIs / Mathf.Max(NearIs, told.metres), Fall) * Mathf.Pow(10f, -NarrowLosesDb * narrow / 20f);
        told.dull = Mathf.Clamp01(TurnDulls * 4f * told.turned + FarDulls * told.metres);
        var corner = way[way.Count - 2];
        var ear = way[way.Count - 1];
        float near = Mathf.Max(1e-4f, Far(corner, ear));
        told.x = ear[0] + (corner[0] - ear[0]) / near * told.metres;
        told.y = ear[1] + (corner[1] - ear[1]) / near * told.metres;
        told.z = ear[2] + (corner[2] - ear[2]) / near * told.metres;
        return told;
    }
}
