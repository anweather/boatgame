// What grows on a hand-shaped island as plain meshes (#1625): the game's own palms (PalmShape, painted by FrondPlan), trees and plants (GardenShapes, ShoreShapes, ZoneShapes, ForestShapes, PlantShapes), each a unit high at three distances: whole, plain, and past those a dozen faces with the plain one's outline and mean colour.
using System.Collections.Generic;
using UnityEngine;

public sealed class Solid
{
    public Vector3[] at, normal;
    public Color[] colour;
    public int[] tris;
    public bool[] leaf;
}

public static class Shapes
{
    public const int Varieties = 3;
    static readonly Dictionary<(Plant, int, int), Solid> made = new();

    public static Solid Of(Plant plant, int shape, int far)
    {
        lock (made)
        {
            if (made.TryGetValue((plant, shape, far), out var kept)) return kept;
            return made[(plant, shape, far)] = plant == Plant.Palm ? Palm(shape, far) : AsGame && plant == Plant.Broadleaf ? Unit(shape == DeadTree ? ForestShapes.Snag(far == 0) : ForestShapes.Of((ForestTrees.Kind)shape, far == 0)) : far == 2 && !AsGame ? Blob(Of(plant, shape, 1)) : Make(plant, shape, far == 0);
        }
    }

    public static bool AsGame;
    const int DeadTree = 100;

    public static int Wild(ForestTrees.Tree t) => TrueSize.On && t.kind == ForestTrees.Kind.Timber && TrueSize.Dead(t.tip.x, t.tip.z) ? DeadTree : (int)t.kind;

    static Solid Palm(int shape, int far)
    {
        const float High = 9f;
        var m = PalmShape.Build(4100 + shape * 7, High, (PalmShape.Detail)far);
        var s = new Solid { at = m.vertices.ToArray(), normal = m.normals, colour = new Color[m.vertices.Count], leaf = new bool[m.vertices.Count] };
        for (int k = 0; k < s.at.Length; k++) s.at[k] = s.at[k] * (1f / High);
        var tris = new List<int>();
        foreach (int k in m.triangles[0])
        {
            tris.Add(k);
            float up = m.uv[k].y * PalmPlan.BarkLength, shade = 0.55f + 0.45f * PalmPlan.TrunkShade(up);
            s.colour[k] = new Color(0.44f * shade, 0.37f * shade, 0.29f * shade).linear;
        }
        foreach (int k in m.triangles[1])
        {
            tris.Add(k);
            s.leaf[k] = true;
            s.colour[k] = FrondPlan.Painted(m.uv[k].x, m.uv[k].y).linear;
        }
        s.tris = tris.ToArray();
        return s;
    }

    static Solid Make(Plant plant, int shape, bool whole) => plant switch
    {
        Plant.Dome => Painted(GardenShapes.Make(FloraKind.Breadfruit, 0, whole)),
        Plant.Tiers => Painted(ShoreShapes.Make(FloraKind.TropicalAlmond, shape % 2, whole)),
        Plant.Spreading => Painted(shape == 0 ? ShoreShapes.Make(FloraKind.TreeHeliotrope, 0, whole) : ZoneShapes.Make(FloraKind.BeachHibiscus, 0, whole)),
        Plant.Broadleaf => Unit(ForestShapes.Timber(whole)),
        Plant.Bush => shape == 0 ? Painted(ShoreShapes.Make(FloraKind.Naupaka, 0, true)) : Unit(ForestShapes.Bush(true)),
        Plant.Flowering => Painted(GardenShapes.Make(shape == 0 ? FloraKind.Frangipani : FloraKind.RedHibiscus, 0, true)),
        Plant.Fern => Unit(ForestShapes.Fern(whole)),
        Plant.Tuft => Unit(PlantShapes.SeaGrass()),
        _ => Boulder(shape),
    };

    static Solid Unit(ForestShapes.Shape of)
    {
        float top = 1e-4f;
        foreach (var v in of.verts) top = Mathf.Max(top, v.y);
        int n = of.verts.Count;
        var s = new Solid { at = new Vector3[n], normal = of.normals.ToArray(), colour = new Color[n], leaf = new bool[n], tris = of.tris.ToArray() };
        for (int k = 0; k < n; k++)
        {
            s.at[k] = of.verts[k] * (1f / top);
            s.colour[k] = of.colors[k];
            s.leaf[k] = of.colors[k].g > of.colors[k].r * 1.15f;
        }
        return s;
    }

    static Solid Painted(ForestShapes.Shape of)
    {
        var s = Unit(of);
        for (int k = 0; k < s.colour.Length; k++) s.colour[k] = s.colour[k].linear;
        return s;
    }

    static Solid Blob(Solid of)
    {
        float r = 0f, low = 1f;
        var mean = new Color(0f, 0f, 0f);
        int leaves = 0;
        for (int k = 0; k < of.at.Length; k++)
        {
            if (!of.leaf[k]) continue;
            leaves++;
            mean = new Color(mean.r + of.colour[k].r, mean.g + of.colour[k].g, mean.b + of.colour[k].b);
            low = Mathf.Min(low, of.at[k].y);
            r += new Vector2(of.at[k].x, of.at[k].z).magnitude;
        }
        leaves = Mathf.Max(leaves, 1);
        mean = mean * (1f / leaves);
        r = r / leaves * 1.35f;
        const int Round = 6;
        var at = new List<Vector3> { new(0f, 1f, 0f), new(0f, low, 0f) };
        foreach (var (up, wide) in new[] { (0.82f, 0.72f), (0.45f, 1f) })
            for (int k = 0; k < Round; k++)
            {
                float a = (k + (up > 0.6f ? 0.5f : 0f)) * 2f * Mathf.PI / Round;
                at.Add(new Vector3(Mathf.Cos(a) * r * wide, Mathf.Lerp(low, 1f, up), Mathf.Sin(a) * r * wide));
            }
        var tris = new List<int>();
        for (int k = 0; k < Round; k++)
        {
            int a = 2 + k, b = 2 + (k + 1) % Round, c = a + Round, d = b + Round;
            tris.AddRange(new[] { 0, b, a, a, b, d, a, d, c, 1, c, d });
        }
        var s = new Solid { at = at.ToArray(), tris = tris.ToArray(), colour = new Color[at.Count], normal = new Vector3[at.Count], leaf = new bool[at.Count] };
        var middle = new Vector3(0f, Mathf.Lerp(low, 1f, 0.35f), 0f);
        for (int k = 0; k < at.Count; k++)
        {
            s.normal[k] = (at[k] - middle).normalized;
            s.colour[k] = mean * (0.75f + 0.4f * at[k].y);
            s.leaf[k] = true;
        }
        return OnATrunk(s, of, Mathf.Lerp(low, 1f, 0.2f));
    }

    static Solid OnATrunk(Solid crown, Solid of, float to)
    {
        const int Sides = 3;
        const float Foot = 0.12f;
        var bark = new Color(0f, 0f, 0f);
        int wood = 0;
        float thick = 0f;
        for (int k = 0; k < of.at.Length; k++)
        {
            if (of.leaf[k]) continue;
            bark = new Color(bark.r + of.colour[k].r, bark.g + of.colour[k].g, bark.b + of.colour[k].b);
            wood++;
            if (of.at[k].y <= Foot) thick = Mathf.Max(thick, new Vector2(of.at[k].x, of.at[k].z).magnitude);
        }
        if (wood == 0 || thick <= 0f) return crown;
        bark *= 1f / wood;
        int first = crown.at.Length;
        var at = new List<Vector3>(crown.at);
        var normal = new List<Vector3>(crown.normal);
        var colour = new List<Color>(crown.colour);
        var leaf = new List<bool>(crown.leaf);
        var tris = new List<int>(crown.tris);
        foreach (var (y, share) in new[] { (0f, 1f), (to, 0.6f) })
            for (int k = 0; k < Sides; k++)
            {
                float a = k * 2f * Mathf.PI / Sides;
                var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                at.Add(way * (thick * share) + Vector3.up * y);
                normal.Add(way);
                colour.Add(bark);
                leaf.Add(false);
            }
        for (int k = 0; k < Sides; k++)
        {
            int a = first + k, b = first + (k + 1) % Sides;
            tris.AddRange(new[] { a, a + Sides, b, b, a + Sides, b + Sides });
        }
        return new Solid { at = at.ToArray(), normal = normal.ToArray(), colour = colour.ToArray(), leaf = leaf.ToArray(), tris = tris.ToArray() };
    }

    static Solid Boulder(int shape)
    {
        const int Round = 9, Up = 6;
        var at = new List<Vector3>();
        var tris = new List<int>();
        for (int j = 0; j <= Up; j++)
            for (int i = 0; i <= Round; i++)
            {
                float a = i % Round * 2f * Mathf.PI / Round, u = Mathf.PI * j / Up;
                var way = new Vector3(Mathf.Cos(a) * Mathf.Sin(u), Mathf.Cos(u), Mathf.Sin(a) * Mathf.Sin(u));
                float r = 0.5f * (1f + 0.3f * Shaping.Noise(way.x * 1.7f + 5f * shape, way.z * 1.7f + way.y * 1.3f, 31) + 0.12f * Shaping.Noise(way.x * 4f, way.z * 4f + way.y * 3f, 32 + shape));
                at.Add(new Vector3(way.x * r * 1.25f, way.y * r * 0.85f + 0.22f, way.z * r));
            }
        for (int j = 0; j < Up; j++)
            for (int i = 0; i < Round; i++)
            {
                int a = j * (Round + 1) + i, b = a + 1, c = a + Round + 1, d = c + 1;
                tris.AddRange(new[] { a, b, d, a, d, c });
            }
        var s = new Solid { at = at.ToArray(), tris = tris.ToArray(), colour = new Color[at.Count], normal = new Vector3[at.Count], leaf = new bool[at.Count] };
        for (int k = 0; k < tris.Count; k += 3)
        {
            var n = Vector3.Cross(at[tris[k + 1]] - at[tris[k]], at[tris[k + 2]] - at[tris[k]]);
            if (Vector3.Dot(n, at[tris[k]] - new Vector3(0f, 0.22f, 0f)) < 0f) n = -n;
            for (int c = 0; c < 3; c++) s.normal[tris[k + c]] += n;
        }
        for (int k = 0; k < at.Count; k++)
        {
            s.normal[k] = s.normal[k].normalized;
            s.colour[k] = Color.white * (0.75f + 0.35f * Shaping.Unit(k, shape, 33));
        }
        return s;
    }
}
