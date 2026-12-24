// An island of pools from far off (brief 419): its pale stone as a sheet laid a little over the slope, a square every few metres at the height the basins really stand, shaded by them, and the rock round the cleft as a coarse skin of its solid; so that from the horizon the slope shines as it does near by. RockFar lays it over the island's far shape.
using System.Collections.Generic;
using UnityEngine;

public static class PoolFar
{
    public const float Every = 9f, CragCell = 12f;

    public static FarRock Of(PoolIsle isle)
    {
        List<Vector3> at = new(), ways = new();
        var colours = new List<Color>();
        var tris = new List<int>();
        Sheet(isle, at, ways, colours, tris);
        Crag(isle, at, ways, colours, tris);
        return new FarRock { at = at.ToArray(), ways = ways.ToArray(), colours = colours.ToArray(), tris = tris.ToArray(), bare = p => isle.Fan(p) > -Every ? isle.Height(p) - 3f : float.MaxValue };
    }

    static void Sheet(PoolIsle isle, List<Vector3> at, List<Vector3> ways, List<Color> colours, List<int> tris)
    {
        int m = Mathf.CeilToInt(isle.half / Every), wide = 2 * m + 1;
        var placed = new int[wide * wide];
        var high = new float[wide * wide];
        Vector2 Place(int k) => new Vector2(k % wide - m, k / wide - m) * Every;
        LowWork.For(0, high.Length, k => high[k] = isle.Fan(Place(k)) > -Every && isle.Inland(Place(k)) > -Every ? isle.Top(Place(k)) : float.NaN);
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
