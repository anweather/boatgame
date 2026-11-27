using System.Collections.Generic;
using UnityEngine;

// A building kit recipe (KitRecipe, C31) as mesh data (C45, for C44 too): every shape of its near list (a box, a gable's prism, a pyramid or four-sided thatch, a round post, a cone or round thatch, a dome) laid as flat-shaded faces, outward, each face its own corners and normal, into one skin a look (KitSolid.look), its colour the look's own (ColourOf: a city look's entry's colour, or the shared looks' fixed ones) and its paint the kit's look it is drawn as (PaintOf); many recipes add into the same skins, each placed by where its plot's corner stands and its turn about the vertical, and laid mirrored if asked (left for right across the plot's street axis, x to frontage less x, its normals and winding turned with it: the user's rule, a common building's four blueprints each also mirrored). Plain sums: the Unity half (City/KitDrawn) makes the meshes.
public sealed class KitMesh
{
    public sealed class Skin
    {
        public readonly string look;
        public readonly List<Vector3> vertices = new(), normals = new();
        public readonly List<int> triangles = new();

        public Skin(string look) => this.look = look;

        public int Triangles => triangles.Count / 3;
    }

    public readonly List<Skin> skins = new();
    readonly Dictionary<string, Skin> byLook = new();
    public int recipes, solids;

    public Skin Of(string look)
    {
        if (!byLook.TryGetValue(look, out var k))
        {
            byLook[look] = k = new Skin(look);
            skins.Add(k);
        }
        return k;
    }

    public int Triangles
    {
        get
        {
            int n = 0;
            foreach (var k in skins) n += k.Triangles;
            return n;
        }
    }

    public static KitMesh Of(KitRecipe r)
    {
        var m = new KitMesh();
        m.Add(r, Vector3.zero, Quaternion.identity);
        return m;
    }

    public void Add(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored = false)
    {
        recipes++;
        foreach (var s in r.near) Add(s, corner, turn, mirrored ? r.frontage : float.NaN);
    }

    public void Add(KitSolid s, Vector3 corner, Quaternion turn, float mirrorFrontage = float.NaN)
    {
        solids++;
        var k = Of(s.look);
        foreach (var face in Faces(s.shape)) Face(k, face, s, corner, turn, mirrorFrontage);
    }

    void Face(Skin k, Vector3[] local, KitSolid s, Vector3 corner, Quaternion turn, float mirrorFrontage)
    {
        bool mirrored = !float.IsNaN(mirrorFrontage);
        var a = local[0];
        var n = Vector3.Cross(local[1] - a, local[2] - a);
        var mid = Vector3.zero;
        foreach (var p in local) mid += p;
        mid /= local.Length;
        bool outward = Vector3.Dot(n, mid) >= 0f;
        var scaled = new Vector3(Inverse(s.size.x), Inverse(s.size.y), Inverse(s.size.z));
        var inPlot = s.turn * Vector3.Scale(outward ? n : -n, scaled);
        if (mirrored) inPlot.x = -inPlot.x;
        var normal = (turn * inPlot).normalized;
        bool flip = outward == mirrored;
        int first = k.vertices.Count;
        foreach (var p in local)
        {
            var q = s.at + s.turn * Vector3.Scale(p, s.size);
            if (mirrored) q.x = mirrorFrontage - q.x;
            k.vertices.Add(corner + turn * q);
            k.normals.Add(normal);
        }
        for (int i = 1; i + 1 < local.Length; i++)
        {
            k.triangles.Add(first);
            k.triangles.Add(flip ? first + i + 1 : first + i);
            k.triangles.Add(flip ? first + i : first + i + 1);
        }
    }

    static float Inverse(float v) => Mathf.Abs(v) > 1e-6f ? 1f / v : 0f;

    public const int Sides = KitCost.RoundSides, DomeSides = KitCost.DomeSides, DomeRings = KitCost.DomeRings;

    static readonly Dictionary<SolidShape, Vector3[][]> faces = new();

    public static Vector3[][] Faces(SolidShape shape)
    {
        lock (faces)
        {
            if (!faces.TryGetValue(shape, out var f)) faces[shape] = f = Make(shape);
            return f;
        }
    }

    static Vector3 P(float x, float y, float z) => new Vector3(x, y, z);

    static Vector3[][] Make(SolidShape shape)
    {
        var f = new List<Vector3[]>();
        switch (shape)
        {
            case SolidShape.Prism:
                f.Add(new[] { P(-0.5f, -0.5f, -0.5f), P(0.5f, -0.5f, -0.5f), P(0f, 0.5f, -0.5f) });
                f.Add(new[] { P(-0.5f, -0.5f, 0.5f), P(0f, 0.5f, 0.5f), P(0.5f, -0.5f, 0.5f) });
                f.Add(new[] { P(-0.5f, -0.5f, -0.5f), P(-0.5f, -0.5f, 0.5f), P(0.5f, -0.5f, 0.5f), P(0.5f, -0.5f, -0.5f) });
                f.Add(new[] { P(-0.5f, -0.5f, -0.5f), P(0f, 0.5f, -0.5f), P(0f, 0.5f, 0.5f), P(-0.5f, -0.5f, 0.5f) });
                f.Add(new[] { P(0.5f, -0.5f, -0.5f), P(0.5f, -0.5f, 0.5f), P(0f, 0.5f, 0.5f), P(0f, 0.5f, -0.5f) });
                break;
            case SolidShape.Pyramid:
            case SolidShape.Thatch:
                var apex = P(0f, 0.5f, 0f);
                var b = new[] { P(-0.5f, -0.5f, -0.5f), P(0.5f, -0.5f, -0.5f), P(0.5f, -0.5f, 0.5f), P(-0.5f, -0.5f, 0.5f) };
                f.Add(b);
                for (int i = 0; i < 4; i++) f.Add(new[] { b[i], b[(i + 1) % 4], apex });
                break;
            case SolidShape.Round:
            case SolidShape.Cone:
            case SolidShape.RoundThatch:
                bool pointed = shape != SolidShape.Round;
                var low = Ring(-0.5f, 0.5f, Sides);
                var high = Ring(0.5f, 0.5f, Sides);
                f.Add(low);
                if (!pointed) f.Add(high);
                for (int i = 0; i < Sides; i++)
                {
                    int j = (i + 1) % Sides;
                    f.Add(pointed ? new[] { low[i], low[j], P(0f, 0.5f, 0f) } : new[] { low[i], low[j], high[j], high[i] });
                }
                break;
            case SolidShape.Dome:
                var rings = new Vector3[DomeRings][];
                for (int r = 0; r < DomeRings; r++)
                {
                    float up = Mathf.PI * 0.5f * r / DomeRings;
                    rings[r] = Ring(-0.5f + Mathf.Sin(up), 0.5f * Mathf.Cos(up), DomeSides);
                }
                f.Add(rings[0]);
                for (int r = 0; r + 1 < DomeRings; r++)
                    for (int i = 0; i < DomeSides; i++)
                    {
                        int j = (i + 1) % DomeSides;
                        f.Add(new[] { rings[r][i], rings[r][j], rings[r + 1][j], rings[r + 1][i] });
                    }
                for (int i = 0; i < DomeSides; i++) f.Add(new[] { rings[DomeRings - 1][i], rings[DomeRings - 1][(i + 1) % DomeSides], P(0f, 0.5f, 0f) });
                break;
            default:
                for (int axis = 0; axis < 3; axis++)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        var q = new Vector3[4];
                        for (int c = 0; c < 4; c++)
                        {
                            float u = (c == 1 || c == 2) ? 0.5f : -0.5f, v = c >= 2 ? 0.5f : -0.5f;
                            q[c] = axis == 0 ? P(side * 0.5f, u, v) : axis == 1 ? P(u, side * 0.5f, v) : P(u, v, side * 0.5f);
                        }
                        f.Add(q);
                    }
                break;
        }
        return f.ToArray();
    }

    static Vector3[] Ring(float y, float r, int sides)
    {
        var p = new Vector3[sides];
        for (int i = 0; i < sides; i++)
        {
            float a = 2f * Mathf.PI * i / sides;
            p[i] = new Vector3(r * Mathf.Cos(a), y, r * Mathf.Sin(a));
        }
        return p;
    }

    public static Color ColourOf(string look)
    {
        switch (look)
        {
            case CityLooks.Opening: return new Color(0.09f, 0.08f, 0.08f);
            case CityLooks.Rope: return new Color(0.62f, 0.5f, 0.33f);
            case CityLooks.Cloth: return new Color(0.86f, 0.83f, 0.74f);
            case CityLooks.SailLook: return new Color(0.88f, 0.84f, 0.72f);
            case CityLooks.WornPlank: return new Color(0.6f, 0.55f, 0.46f);
            case CityLooks.Tarred: return new Color(0.3f, 0.18f, 0.13f);
            case CityLooks.FreshPlank: return new Color(0.74f, 0.6f, 0.42f);
            case CityLooks.Stone: return new Color(0.62f, 0.6f, 0.56f);
        }
        var l = CityLooks.Of(look);
        return l != null ? l.Colour : new Color(1f, 0f, 1f);
    }

    public static string PaintOf(string look)
    {
        switch (look)
        {
            case CityLooks.Opening: return "Opening";
            case CityLooks.Rope: return "Rope";
            case CityLooks.Cloth: return "Cloth";
            case CityLooks.SailLook: return "Sail";
            case CityLooks.WornPlank: return "WornPlank";
            case CityLooks.Tarred: return "Tarred";
            case CityLooks.FreshPlank: return "FreshPlank";
            case CityLooks.Stone: return "Stone";
        }
        var l = CityLooks.Of(look);
        return l != null ? l.paint : "Stone";
    }
}
