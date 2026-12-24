// An island of spires from far off (brief 406): every spire a body of its own, cut round at a dozen heights through the same solid the near rock is skinned from, so that the outline one sees from the horizon is the one that stands there when the rock itself is shown. On the great one the city's rock is a coarse skin of its solid. Bare is the land without the cores the grid holds. RockFar lays it over the island's far shape.
using System.Collections.Generic;
using UnityEngine;

public static class SpireFar
{
    public const int Sides = 12, Looks = 9;
    public const float TownCell = 20f, Sunk = 6f;
    static readonly float[] Rings = { 0f, 0.1f, 0.22f, 0.34f, 0.45f, 0.55f, 0.65f, 0.74f, 0.82f, 0.89f, 0.95f, 0.99f };

    public static FarRock Of(SpireIsle isle)
    {
        List<Vector3> verts = new(), normals = new();
        var colors = new List<Color>();
        var tris = new List<int>();
        foreach (var s in isle.spires)
            foreach (var b in s.blades) Lay(b, verts, normals, colors, tris);
        if (isle.Great)
            foreach (var skin in TownSkins()) Lay(skin, verts, normals, colors, tris);
        return new FarRock { at = verts.ToArray(), ways = normals.ToArray(), colours = colors.ToArray(), tris = tris.ToArray(), bare = p => isle.AnyNear(p) ? isle.Land(p) : float.MaxValue };
    }

    static float RoundAt(SpireBlade b, Vector2 axis, float y, Vector2 way)
    {
        float near = 0f, far = b.round * 2.6f;
        for (int k = 0; k < Looks; k++)
        {
            float middle = 0.5f * (near + far);
            if (b.Inside(new Vector3(axis.x + way.x * middle, y, axis.y + way.y * middle)) > 0f) near = middle;
            else far = middle;
        }
        return near;
    }

    static void Lay(SpireBlade b, List<Vector3> verts, List<Vector3> normals, List<Color> colors, List<int> tris)
    {
        int first = verts.Count;
        for (int r = 0; r < Rings.Length; r++)
        {
            float y = r == 0 ? b.foot - Sunk : b.foot + b.High * Rings[r];
            var axis = b.AxisAt(y);
            for (int s = 0; s < Sides; s++)
            {
                float a = 2f * Mathf.PI * s / Sides;
                var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                float off = RoundAt(b, axis, y, way);
                verts.Add(new Vector3(axis.x + way.x * off, y, axis.y + way.y * off));
                var faces = new Vector3(way.x, 0.12f, way.y).normalized;
                normals.Add(faces);
                colors.Add(Stone(verts[^1], faces));
            }
        }
        verts.Add(new Vector3(b.AxisAt(b.top).x, b.top, b.AxisAt(b.top).y));
        normals.Add(Vector3.up);
        colors.Add(Stone(verts[^1], Vector3.up));
        for (int r = 0; r + 1 < Rings.Length; r++)
            for (int s = 0; s < Sides; s++)
            {
                int a = first + r * Sides + s, c = first + r * Sides + (s + 1) % Sides;
                tris.AddRange(new[] { a, a + Sides, c, c, a + Sides, c + Sides });
            }
        int top = first + Rings.Length * Sides, last = top - Sides;
        for (int s = 0; s < Sides; s++) tris.AddRange(new[] { last + s, top, last + (s + 1) % Sides });
    }

    static GorgeSkin[] TownSkins()
    {
        const int wide = 2, high = 5;
        const float size = TownCell * GorgeSkin.Cells;
        var skins = new GorgeSkin[wide * wide * high];
        LowWork.For(0, skins.Length, k => skins[k] = GorgeSkin.Made(SpireIsle.TownRock, new Vector3(k % wide - 1, k / (wide * wide), k / wide % wide - 1) * size, TownCell));
        return skins;
    }

    static void Lay(GorgeSkin skin, List<Vector3> verts, List<Vector3> normals, List<Color> colors, List<int> tris)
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
            verts.Add(skin.at[k]);
            normals.Add(ways[k].normalized);
            colors.Add(Stone(skin.at[k], normals[^1]));
        }
        foreach (int t in skin.tris) tris.Add(first + t);
    }

    static Vector3 Three(Vector4 v) => new(v.x, v.y, v.z);

    static Color Stone(Vector3 at, Vector3 faces)
    {
        var look = CliffLook.Peak;
        float tone = 0.5f + 0.5f * PeakRock.Noise(at.x / 40f, at.y / 13f, at.z / 40f, 122);
        var c = Vector3.Lerp(Three(look.old) * (0.78f + 0.3f * tone), Three(look.dark), 0.22f);
        if (faces.y > SpireCliffs.SoilFacing) c = Vector3.Lerp(c, Three(look.turf), 0.7f);
        return new Color(c.x, c.y, c.z, 0f);
    }
}
