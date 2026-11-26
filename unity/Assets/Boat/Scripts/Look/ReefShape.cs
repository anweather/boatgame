using System.Collections.Generic;
using UnityEngine;

// The things that grow on a reef and a lagoon's bed, made from numbers into one mesh for a patch of
// sea bed (Reef.cs): branching coral, boulders of brain coral, tables, sea fans, tufts of sea grass,
// and rocks. Each point carries its colour, and in its uv how much it sways (x: 0 stiff, 1 the tip of
// a blade of grass) and when (y: a phase), which Reef.shader moves it by.
public sealed class ReefShape
{
    public readonly List<Vector3> verts = new();
    public readonly List<Color> colors = new();
    public readonly List<Vector2> sway = new();
    public readonly List<int> tris = new();

    uint scatter;

    public ReefShape(int seed) => scatter = (uint)seed * 2654435761u + 1u;

    public void Again(int seed)
    {
        verts.Clear();
        colors.Clear();
        sway.Clear();
        tris.Clear();
        scatter = (uint)seed * 2654435761u + 1u;
    }

    // The next number of this patch's fixed scatter, 0 to 1 (no dice, D2).
    public float Next()
    {
        scatter ^= scatter << 13;
        scatter ^= scatter >> 17;
        scatter ^= scatter << 5;
        return (scatter >> 8) / 16777216f;
    }

    int Point(Vector3 p, Color c, float swing, float phase)
    {
        verts.Add(p);
        colors.Add(c);
        sway.Add(new Vector2(swing, phase));
        return verts.Count - 1;
    }

    void Face(int a, int b, int c)
    {
        tris.Add(a); tris.Add(b); tris.Add(c);
    }

    // A tapering limb of five sides from one place to another.
    void Limb(Vector3 from, Vector3 to, float thick, float thin, Color c, float swingFrom, float swingTo, float phase)
    {
        var along = (to - from).normalized;
        var side = Vector3.Cross(along, Mathf.Abs(along.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
        var other = Vector3.Cross(along, side);
        int first = verts.Count;
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 0.4f;
            var round = side * Mathf.Cos(a) + other * Mathf.Sin(a);
            Point(from + round * thick, c * 0.75f, swingFrom, phase);
            Point(to + round * thin, c, swingTo, phase);
        }
        int tip = Point(to + along * thin * 0.6f, c * 1.1f, swingTo, phase);
        for (int i = 0; i < 5; i++)
        {
            int a = first + i * 2, b = first + (i + 1) % 5 * 2;
            Face(a, a + 1, b);
            Face(b, a + 1, b + 1);
            Face(a + 1, tip, b + 1);
        }
    }

    /// <summary>Branching coral: a stem that forks and forks again, each fork thinner and shorter.</summary>
    public void Branching(Vector3 at, float size, Color c)
    {
        float phase = Next() * 6.28f;
        void Grow(Vector3 from, Vector3 way, float length, float thick, int forks)
        {
            var to = from + way * length;
            Limb(from, to, thick, thick * 0.7f, c, 0f, 0.03f, phase);
            if (forks == 0) return;
            int n = 2 + (Next() < 0.4f ? 1 : 0);
            for (int i = 0; i < n; i++)
            {
                float a = (i + Next() * 0.6f) / n * Mathf.PI * 2f, lean = 0.5f + 0.5f * Next();
                var next = (way + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * lean).normalized;
                Grow(to, next, length * (0.62f + 0.2f * Next()), thick * 0.68f, forks - 1);
            }
        }
        Grow(at - Vector3.up * 0.05f, (Vector3.up + new Vector3(Next() - 0.5f, 0f, Next() - 0.5f) * 0.3f).normalized, size * 0.3f, size * 0.07f, 2);
    }

    /// <summary>A boulder (brain coral, or a rock): a lumpy dome.</summary>
    public void Boulder(Vector3 at, float size, Color c, float lumps)
    {
        const int around = 7, up = 3;
        int first = verts.Count;
        float turn = Next() * 6.28f;
        for (int j = 0; j <= up; j++)
        {
            float lift = j / (float)up * Mathf.PI * 0.5f;
            for (int i = 0; i < around; i++)
            {
                float a = i * Mathf.PI * 2f / around + turn;
                float r = size * (1f + lumps * (Next() - 0.5f)) * Mathf.Cos(lift);
                Point(at + new Vector3(Mathf.Cos(a) * r, size * 0.75f * Mathf.Sin(lift) * (1f + lumps * 0.5f * (Next() - 0.5f)) - 0.05f, Mathf.Sin(a) * r),
                    c * (0.65f + 0.45f * j / up + 0.15f * Next()), 0f, 0f);
            }
        }
        for (int j = 0; j < up; j++)
            for (int i = 0; i < around; i++)
            {
                int a = first + j * around + i, b = first + j * around + (i + 1) % around, c2 = a + around, d = b + around;
                Face(a, c2, b);
                Face(b, c2, d);
            }
    }

    /// <summary>Table coral: a flat plate on a short stem.</summary>
    public void Table(Vector3 at, float size, Color c)
    {
        var top = at + Vector3.up * size * 0.45f;
        Limb(at - Vector3.up * 0.05f, top, size * 0.09f, size * 0.07f, c * 0.8f, 0f, 0f, 0f);
        int middle = Point(top - Vector3.up * size * 0.04f, c * 0.8f, 0f, 0f), first = verts.Count;
        for (int i = 0; i < 9; i++)
        {
            float a = i * Mathf.PI * 2f / 9f, r = size * (0.5f + 0.12f * Next());
            Point(top + new Vector3(Mathf.Cos(a) * r, size * 0.05f, Mathf.Sin(a) * r), c * (0.95f + 0.2f * Next()), 0.02f, a);
        }
        for (int i = 0; i < 9; i++)
        {
            Face(middle, first + (i + 1) % 9, first + i); // (one face each: the shader draws both sides)
        }
    }

    /// <summary>A sea fan: a flat lacy fan across the water's surge, swaying.</summary>
    public void Fan(Vector3 at, float size, Color c)
    {
        float turn = Next() * Mathf.PI, phase = Next() * 6.28f;
        var across = new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
        int foot = Point(at - Vector3.up * 0.05f, c * 0.6f, 0f, phase), first = verts.Count;
        for (int i = 0; i <= 6; i++)
        {
            float a = (i / 6f - 0.5f) * 2.2f, r = size * (0.75f + 0.25f * Next());
            Point(at + across * (Mathf.Sin(a) * r) + Vector3.up * (Mathf.Cos(a) * r), c * (0.9f + 0.25f * Next()), 0.35f, phase);
        }
        for (int i = 0; i < 6; i++)
        {
            Face(foot, first + i, first + i + 1);
        }
    }

    /// <summary>A tuft of sea grass: a few thin blades that stream and sway.</summary>
    public void Grass(Vector3 at, float size, Color c)
    {
        int blades = 4 + (int)(Next() * 4f);
        for (int b = 0; b < blades; b++)
        {
            float a = Next() * 6.28f, tall = size * (0.6f + 0.6f * Next()), wide = 0.025f + 0.02f * Next(), phase = Next() * 6.28f;
            var foot = at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (0.12f * Next()) - Vector3.up * 0.04f;
            var across = new Vector3(Mathf.Cos(a + 1.3f), 0f, Mathf.Sin(a + 1.3f)) * wide;
            var lean = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * tall * 0.25f;
            int first = verts.Count;
            for (int k = 0; k <= 3; k++)
            {
                float f = k / 3f;
                var mid = foot + Vector3.up * (tall * f) + lean * f * f;
                var shade = c * (0.6f + 0.6f * f);
                Point(mid - across * (1f - 0.7f * f), shade, f * f, phase);
                Point(mid + across * (1f - 0.7f * f), shade, f * f, phase);
            }
            for (int k = 0; k < 3; k++)
            {
                int q = first + k * 2;
                Face(q, q + 2, q + 1); Face(q + 1, q + 2, q + 3);
            }
        }
    }

    public Mesh Build(string name)
    {
        Mesh mesh = null;
        var steps = Building(name, m => mesh = m);
        while (steps.MoveNext()) { }
        return mesh;
    }

    public System.Collections.IEnumerator Building(string name, System.Action<Mesh> made)
    {
        var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        made(mesh);
        mesh.SetVertices(verts);
        mesh.SetColors(colors);
        mesh.SetUVs(0, sway);
        yield return null;
        mesh.SetTriangles(tris, 0);
        yield return null;
        mesh.RecalculateNormals();
        yield return null;
        mesh.RecalculateBounds();
        var b = mesh.bounds;
        b.Expand(SwaysOut);
        mesh.bounds = b;
    }

    public const float SwaysOut = 1f;
}
