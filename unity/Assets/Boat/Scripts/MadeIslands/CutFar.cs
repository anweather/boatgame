using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// An island laid in layers from far off (briefs 421 and 441): a coarse skin of the same solid the near rock is skinned from, so that the outline, and the day through the cut, are the ones that stand there when the rock itself is shown. The rock holds the top in a broad band behind every wall, where the far ground's wide squares would hang out of it; there the far ground is let down (Bare). RockFar lays it over the island's far shape.
public static class CutFar
{
    public const float Cell = 13f, Band = 70f;

    public static FarRock Of(ILayeredIsle isle)
    {
        float Rock(Vector3 p) => isle.Rock(p, Band);
        const float size = Cell * GorgeSkin.Cells;
        int m = Mathf.CeilToInt(isle.Half / size), up = Mathf.CeilToInt((isle.Highest + 20f) / size) + 1;
        var skins = new GorgeSkin[4 * m * m * up];
        LowWork.For(0, skins.Length, k => skins[k] = GorgeSkin.Made(Rock, new Vector3(k % (2 * m) - m, k / (4 * m * m) - 0.1f, k / (2 * m) % (2 * m) - m) * size, Cell));
        List<Vector3> verts = new(), normals = new();
        var colors = new List<Color>();
        var tris = new List<int>();
        foreach (var skin in skins) Lay(isle, skin, verts, normals, colors, tris);
        return new FarRock { at = verts.ToArray(), ways = normals.ToArray(), colours = colors.ToArray(), tris = tris.ToArray(), bare = p => Bare(isle, p) };
    }

    static float Bare(ILayeredIsle isle, Vector2 p)
    {
        float ground = isle.Ground(p, Band - 20f);
        return ground < isle.TopAt(p) - 3f ? ground : float.MaxValue;
    }

    static void Lay(ILayeredIsle isle, GorgeSkin skin, List<Vector3> verts, List<Vector3> normals, List<Color> colors, List<int> tris)
    {
        var kept = new List<int>();
        for (int t = 0; t < skin.tris.Count; t += 3)
            if (Enumerable.Range(0, 3).Any(c => Shows(isle, skin.at[skin.tris[t + c]]))) kept.AddRange(skin.tris.GetRange(t, 3));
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
                colors.Add(Stone(isle, skin.at[v], normals[^1]));
            }
            tris.Add(at);
        }
    }

    static bool Shows(ILayeredIsle isle, Vector3 p) => p.y > isle.Ground(new Vector2(p.x, p.z), Band - 20f) - 8f;

    static Vector3 Three(Vector4 v) => new(v.x, v.y, v.z);

    static Color Stone(ILayeredIsle isle, Vector3 at, Vector3 faces)
    {
        var look = isle.Look;
        var c = Vector3.Lerp(Three(look.old) * (0.7f + 0.45f * isle.Tone(at)), Three(look.dark), Mathf.Max(0.2f, isle.Shaded(at)));
        if (faces.y > CutCliffs.SoilFacing) c = Vector3.Lerp(c, Three(look.turf), 0.7f);
        return new Color(c.x, c.y, c.z, 0f);
    }
}
