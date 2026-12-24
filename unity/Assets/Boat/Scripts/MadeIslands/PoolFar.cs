// An island of pools from far off (brief 419): its pale stone as a sheet laid over the slope and on it the front of every basin that can be told from there: a white rim, the blue shade under it, its foot white or rusty as the water runs, its water the sky's, and the rock round the cleft as a coarse skin of its solid; so that from the horizon the slope shines as it does near by. RockFar lays it over the island's far shape.
using System.Collections.Generic;
using UnityEngine;

public static class PoolFar
{
    public const float Every = 11f, FromRound = 5.2f, Lip = 0.5f, CragCell = 12f;

    public static FarRock Of(PoolIsle isle)
    {
        List<Vector3> at = new(), ways = new();
        var colours = new List<Color>();
        var tris = new List<int>();
        Sheet(isle, at, ways, colours, tris);
        foreach (var b in isle.basins)
            if (!b.hangs && b.round > FromRound) Front(isle, b, at, ways, colours, tris);
        Crag(isle, at, ways, colours, tris);
        return new FarRock { at = at.ToArray(), ways = ways.ToArray(), colours = colours.ToArray(), tris = tris.ToArray(), bare = p => isle.Fan(p) > -Every ? isle.Height(p) - 3f : float.MaxValue };
    }

    static void Sheet(PoolIsle isle, List<Vector3> at, List<Vector3> ways, List<Color> colours, List<int> tris)
    {
        int m = Mathf.CeilToInt(isle.half / Every), wide = 2 * m + 1;
        var placed = new int[wide * wide];
        var high = new float[wide * wide];
        Vector2 Place(int k) => new Vector2(k % wide - m, k / wide - m) * Every;
        LowWork.For(0, high.Length, k => high[k] = isle.Fan(Place(k)) > -Every && isle.Inland(Place(k)) > -Every ? isle.Cloth(Place(k)) : float.NaN);
        for (int k = 0; k < high.Length; k++)
        {
            float here = high[k];
            placed[k] = -1;
            if (float.IsNaN(here)) continue;
            float Near(int o) => o >= 0 && o < high.Length && !float.IsNaN(high[o]) ? high[o] : here;
            placed[k] = at.Count;
            at.Add(new Vector3(Place(k).x, here, Place(k).y));
            ways.Add(new Vector3(Near(k - 1) - Near(k + 1), 2f * Every, Near(k - wide) - Near(k + wide)).normalized);
            colours.Add(Stone(isle, Place(k)));
        }
        for (int j = 0; j + 1 < wide; j++)
            for (int i = 0; i + 1 < wide; i++)
            {
                int a = placed[j * wide + i], b = placed[j * wide + i + 1], c = placed[(j + 1) * wide + i], d = placed[(j + 1) * wide + i + 1];
                if (a < 0 || b < 0 || c < 0 || d < 0) continue;
                tris.AddRange(new[] { a, c, b, b, c, d });
            }
    }

    const int Parts = 7;
    static readonly Color Rim = new(0.92f, 0.91f, 0.87f), Shade = new(0.52f, 0.67f, 0.84f), Foot = new(0.8f, 0.77f, 0.68f), Slow = new(0.74f, 0.5f, 0.25f), Dry = new(0.36f, 0.335f, 0.29f), DryShade = new(0.17f, 0.16f, 0.145f), Mirror = new(0.42f, 0.72f, 0.86f);

    static Color Flat(Color c) => new(c.r, c.g, c.b, 0f);

    static void Front(PoolIsle isle, PoolBasin b, List<Vector3> at, List<Vector3> ways, List<Color> colours, List<int> tris)
    {
        int first = at.Count;
        float warm = Mathf.Clamp01(b.old * 1.5f);
        Color rim = b.Wet ? Color.Lerp(Rim, Slow, 0.4f * warm) : Dry, foot = b.Wet ? Color.Lerp(Foot, Slow, warm) : Dry * 0.85f;
        for (int k = 0; k <= Parts; k++)
        {
            float turned = Mathf.Lerp(-1.75f, 1.75f, k / (float)Parts), edge = b.Edge(turned);
            var to = b.Way(turned);
            float drop = Mathf.Max(b.Rim - isle.Cloth(b.at + to * (edge + 1f)) + 0.5f, 1.2f);
            var way = new Vector3(to.x, 0.45f, to.y).normalized;
            void Put(float off, float down, Vector3 faces, Color c)
            {
                var p = b.at + to * (edge + off);
                at.Add(new Vector3(p.x, b.Rim - down, p.y));
                ways.Add(faces);
                colours.Add(Flat(c));
            }
            Put(0f, 0f, Vector3.up, b.Wet ? Mirror : Dry);
            Put(0f, 0f, way, rim);
            Put(0.15f, Lip, way, rim);
            Put(0.15f, Lip, way, b.Wet ? Shade : DryShade);
            Put(0.3f * drop, drop, way, foot);
            if (k == 0) continue;
            int o = at.Count - 10, p1 = at.Count - 5;
            foreach (int r in new[] { 1, 3 }) tris.AddRange(new[] { o + r, p1 + r + 1, o + r + 1, o + r, p1 + r, p1 + r + 1 });
            tris.AddRange(new[] { o, first + 5 * (Parts + 1), p1 });
        }
        at.Add(new Vector3(b.at.x, b.Rim, b.at.y));
        ways.Add(Vector3.up);
        colours.Add(Flat(b.Wet ? Mirror : Dry));
    }

    static Color Stone(PoolIsle isle, Vector2 p)
    {
        float wet = isle.Wet(p), dark = 0.88f + 0.12f * isle.Noise(p.x / 14f, 0f, p.y / 14f, 545);
        var laid = Color.Lerp(new Color(0.72f, 0.61f, 0.44f), new Color(0.86f, 0.84f, 0.78f), Mathf.Clamp01(wet * 1.8f - 0.3f));
        var c = Color.Lerp(new Color(0.3f, 0.28f, 0.245f), laid, Mathf.InverseLerp(0.1f, 0.3f, wet)) * dark;
        return new Color(c.r, c.g, c.b, 0f);
    }

    static void Crag(PoolIsle isle, List<Vector3> at, List<Vector3> ways, List<Color> colours, List<int> tris)
    {
        const float size = CragCell * GorgeSkin.Cells;
        var lo = new Vector3(isle.source.x - size * 0.5f, isle.head - 60f, isle.source.y - size * 0.5f);
        var skin = GorgeSkin.Made(isle.Crag, lo, CragCell);
        int first = at.Count;
        var faces = new Vector3[skin.at.Count];
        for (int t = 0; t < skin.tris.Count; t += 3)
        {
            Vector3 a = skin.at[skin.tris[t]], way = Vector3.Cross(skin.at[skin.tris[t + 1]] - a, skin.at[skin.tris[t + 2]] - a);
            for (int c = 0; c < 3; c++) faces[skin.tris[t + c]] += way;
        }
        for (int k = 0; k < skin.at.Count; k++)
        {
            at.Add(skin.at[k]);
            ways.Add(faces[k].normalized);
            colours.Add(new Color(0.27f, 0.25f, 0.215f, 0f));
        }
        foreach (int t in skin.tris) tris.Add(first + t);
    }
}
