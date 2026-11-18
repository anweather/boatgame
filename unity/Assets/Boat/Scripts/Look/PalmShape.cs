using System.Collections.Generic;
using UnityEngine;

// A coconut palm, grown from numbers (D2: the same palm for the same number): a leaning, tapering trunk
// that curves up, and a crown of feather fronds, the young ones standing and the old ones hanging.
// Submesh 0 is the trunk, its faces outward and its normals round from its spine; 1 the fronds, each
// leaflet built twice, one face a side, so each side is lit as itself. The same palm can be built in full
// or simply (a few faces, for far off).
public static class PalmShape
{
    public static Mesh Build(int seed, float height, bool full = true)
    {
        var verts = new List<Vector3>();
        var uvs = new List<Vector2>();
        var trunk = new List<int>();
        var fronds = new List<int>();
        var round = new List<Vector3>();

        // The trunk: it leans one way from the root and straightens toward the top.
        int rings = full ? 9 : 3, sides = full ? 7 : 4;
        float leanWay = Unit(seed, 0) * Mathf.PI * 2f, lean = height * Mathf.Lerp(0.08f, 0.38f, Unit(seed, 1));
        var leanDir = new Vector3(Mathf.Cos(leanWay), 0f, Mathf.Sin(leanWay));
        Vector3 Spine(float t) => leanDir * (lean * (1f - (1f - t) * (1f - t))) + Vector3.up * (height * t);
        for (int i = 0; i <= rings; i++)
        {
            float t = i / (float)rings;
            var at = Spine(t);
            var along = (Spine(Mathf.Min(t + 0.02f, 1f)) - Spine(Mathf.Max(t - 0.02f, 0f))).normalized;
            var side = Vector3.Cross(along, leanDir.sqrMagnitude > 0f ? Vector3.Cross(leanDir, Vector3.up) : Vector3.right).normalized;
            var other = Vector3.Cross(along, side);
            float radius = Mathf.Lerp(0.19f, 0.11f, t) * (height / 7f + 0.4f) + 0.12f * Mathf.Exp(-t * 14f);
            for (int j = 0; j <= sides; j++)
            {
                float a = j / (float)sides * Mathf.PI * 2f;
                var outward = side * Mathf.Cos(a) + other * Mathf.Sin(a);
                verts.Add(at + outward * radius);
                round.Add(outward);
                uvs.Add(new Vector2(j / (float)sides, t * height * 0.5f));
            }
        }
        for (int i = 0; i < rings; i++)
            for (int j = 0; j < sides; j++)
            {
                int a = i * (sides + 1) + j, b = a + 1, c = a + sides + 1, d = c + 1;
                trunk.Add(a); trunk.Add(b); trunk.Add(c);
                trunk.Add(b); trunk.Add(d); trunk.Add(c);
            }

        // The crown: fronds all round, each a spine that bends under its own weight with a row of
        // pointed leaflets down either side.
        var top = Spine(1f);
        int count = 9 + Mathf.FloorToInt(Unit(seed, 2) * 4f);
        for (int f = 0; f < count; f++)
        {
            float way = (f + Unit(seed, 10 + f) * 0.6f) / count * Mathf.PI * 2f;
            // Young fronds stand up, old ones hang: spread through the crown.
            float rise = Mathf.Lerp(-0.25f, 1.1f, Unit(seed, 30 + f));
            float length = height * Mathf.Lerp(0.36f, 0.5f, Unit(seed, 50 + f)) + 0.6f;
            var dir = new Vector3(Mathf.Cos(way) * Mathf.Cos(rise), Mathf.Sin(rise), Mathf.Sin(way) * Mathf.Cos(rise));
            int segments = full ? 13 : 5;
            float step = length / segments;
            var at = top;
            for (int s = 0; s < segments; s++)
            {
                float t = (s + 0.5f) / segments;
                var across = Vector3.Cross(dir, Vector3.up);
                across = across.sqrMagnitude > 1e-4f ? across.normalized : Vector3.right;
                var under = Vector3.Cross(across, dir).normalized; // the frond's own "up"
                float reach = length * 0.22f * Mathf.Pow(Mathf.Sin(Mathf.PI * (0.1f + 0.86f * t)), 0.7f);
                for (int sideSign = -1; sideSign <= 1; sideSign += 2)
                {
                    var tip = at + dir * (step * 0.9f) + (across * sideSign * 0.9f - under * 0.42f).normalized * reach;
                    int v = verts.Count;
                    verts.Add(at - dir * (step * 0.32f));
                    verts.Add(at + dir * (step * 0.32f));
                    verts.Add(tip);
                    uvs.Add(new Vector2(0f, t));
                    uvs.Add(new Vector2(0.1f, t));
                    uvs.Add(new Vector2(1f, t));
                    fronds.Add(v); fronds.Add(v + 1); fronds.Add(v + 2);
                    BackFace(verts, uvs, fronds, v);
                }
                at += dir * step;
                // The weight of the frond bends it down, more toward its tip.
                dir = (dir + Vector3.down * (0.085f + 0.11f * t)).normalized;
            }
        }

        var mesh = new Mesh { name = "Palm", hideFlags = HideFlags.DontSave, subMeshCount = 2 };
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(trunk, 0);
        mesh.SetTriangles(fronds, 1);
        mesh.RecalculateNormals();
        var normals = mesh.normals;
        for (int i = 0; i < round.Count; i++) normals[i] = round[i];
        mesh.normals = normals;
        mesh.RecalculateBounds();
        return mesh;
    }

    public static void BackFace(List<Vector3> verts, List<Vector2> uvs, List<int> tris, int first)
    {
        int v = verts.Count;
        for (int i = 0; i < 3; i++)
        {
            verts.Add(verts[first + i]);
            if (uvs != null) uvs.Add(uvs[first + i]);
        }
        tris.Add(v); tris.Add(v + 2); tris.Add(v + 1);
    }

    // A fixed number in [0, 1) from the seed and an index.
    static float Unit(int seed, int i)
    {
        unchecked
        {
            uint h = (uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u;
            h ^= h >> 15;
            h *= 0x2C1B3C6Du;
            h ^= h >> 12;
            h *= 0x297A2D39u;
            h ^= h >> 15;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }
}
