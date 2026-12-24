using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The far shape of an island that is one solid (briefs 421 and 440): a coarse skin of the same rock the near pieces are skinned from, only what shows over its ground, painted by its own colour. RockFar lays it over the island's far shape.
public static class SolidFar
{
    public static FarRock Of(Func<Vector3, float> rock, float half, float peak, float cell, Func<Vector3, bool> shows, Func<Vector3, Vector3, Color> stone, Func<Vector2, float> bare)
    {
        float size = cell * GorgeSkin.Cells;
        int m = Mathf.CeilToInt(half / size), up = Mathf.CeilToInt((peak + 20f) / size) + 1;
        var skins = new GorgeSkin[4 * m * m * up];
        LowWork.For(0, skins.Length, k => skins[k] = GorgeSkin.Made(rock, new Vector3(k % (2 * m) - m, k / (4 * m * m) - 0.1f, k / (2 * m) % (2 * m) - m) * size, cell));
        List<Vector3> verts = new(), normals = new();
        var colors = new List<Color>();
        var tris = new List<int>();
        foreach (var skin in skins) Lay(skin, shows, stone, verts, normals, colors, tris);
        return new FarRock { at = verts.ToArray(), ways = normals.ToArray(), colours = colors.ToArray(), tris = tris.ToArray(), bare = bare };
    }

    static void Lay(GorgeSkin skin, Func<Vector3, bool> shows, Func<Vector3, Vector3, Color> stone, List<Vector3> verts, List<Vector3> normals, List<Color> colors, List<int> tris)
    {
        var kept = new List<int>();
        for (int t = 0; t < skin.tris.Count; t += 3)
            if (Enumerable.Range(0, 3).Any(c => shows(skin.at[skin.tris[t + c]]))) kept.AddRange(skin.tris.GetRange(t, 3));
        if (kept.Count == 0) return;
        var place = new Dictionary<int, int>();
        var ways = new Dictionary<int, Vector3>();
        for (int t = 0; t < kept.Count; t += 3)
        {
            Vector3 a = skin.at[kept[t]], faces = Vector3.Cross(skin.at[kept[t + 1]] - a, skin.at[kept[t + 2]] - a);
            for (int c = 0; c < 3; c++) ways[kept[t + c]] = ways.GetValueOrDefault(kept[t + c]) + faces;
        }
        foreach (int v in kept)
        {
            if (!place.TryGetValue(v, out int at))
            {
                place[v] = at = verts.Count;
                verts.Add(skin.at[v]);
                normals.Add(ways[v].normalized);
                colors.Add(stone(skin.at[v], normals[^1]));
            }
            tris.Add(at);
        }
    }

    public static Vector3 Three(Vector4 v) => new(v.x, v.y, v.z);
}
