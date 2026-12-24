using System.Collections.Generic;
using UnityEngine;

// An island on a stem from far off (brief 420): the same solid the near rock is skinned from, skinned coarse and whole, so the outline on the horizon is the one that stands there when the rock itself is shown; its top wears the wood's green.
public static class StemFar
{
    public const float Cell = 14f, Wood = 7f;

    public static FarRock Of(StemIsle isle)
    {
        const float size = Cell * GorgeSkin.Cells;
        int m = Mathf.CeilToInt((isle.reach + Cell) / size), up = Mathf.CeilToInt((isle.peak + Cell) / size), wide = 2 * m;
        var skins = new GorgeSkin[wide * wide * (up + 1)];
        float Solid(Vector3 p) => isle.Rock(p, true);
        LowWork.For(0, skins.Length, k => skins[k] = GorgeSkin.Made(Solid, new Vector3(k % wide - m, k / (wide * wide) - 1, k / wide % wide - m) * size, Cell));
        List<Vector3> verts = new(), normals = new();
        var colors = new List<Color>();
        var tris = new List<int>();
        foreach (var skin in skins) Lay(isle, skin, verts, normals, colors, tris);
        return new FarRock { at = verts.ToArray(), ways = normals.ToArray(), colours = colors.ToArray(), tris = tris.ToArray(), bare = p => float.MaxValue };
    }

    static void Lay(StemIsle isle, GorgeSkin skin, List<Vector3> verts, List<Vector3> normals, List<Color> colors, List<int> tris)
    {
        int first = verts.Count;
        var ways = new Vector3[skin.at.Count];
        for (int t = 0; t < skin.tris.Count; t += 3)
        {
            Vector3 a = skin.at[skin.tris[t]], faces = Vector3.Cross(skin.at[skin.tris[t + 1]] - a, skin.at[skin.tris[t + 2]] - a);
            for (int c = 0; c < 3; c++) ways[skin.tris[t + c]] += faces;
        }
        for (int k = 0; k < skin.at.Count; k++)
        {
            var faces = ways[k].normalized;
            bool wood = faces.y > StemCliffs.SoilFacing && skin.at[k].y > isle.low;
            verts.Add(skin.at[k] + (wood ? Vector3.up * Wood : Vector3.zero));
            normals.Add(faces);
            colors.Add(Stone(skin.at[k], faces, wood));
        }
        foreach (int t in skin.tris) tris.Add(first + t);
    }

    static Color Stone(Vector3 at, Vector3 faces, bool wood)
    {
        var look = CliffLook.Stem;
        float tone = 0.5f + 0.5f * PeakRock.Noise(at.x / 40f, at.y / 9f, at.z / 40f, 122);
        Vector3 Three(Vector4 v) => new(v.x, v.y, v.z);
        var c = Vector3.Lerp(Three(look.old) * (0.78f + 0.3f * tone), Three(look.dark), 0.22f) * (faces.y < -0.3f ? 0.45f : 1f);
        if (wood) c = Vector3.Lerp(Three(look.turf), new Vector3(0.05f, 0.085f, 0.028f), 0.7f) * (0.8f + 0.4f * tone);
        return new Color(c.x, c.y, c.z, 0f);
    }
}
