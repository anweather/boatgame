using System.Collections.Generic;
using UnityEngine;

// The strokes an ordinary island's plants are made of (#202, IslandPlantShapes): stems as tapering tubes, leaves as kites (near the eye folded along the rib, with shoulders and a point) and folded blades, heads and petals as small fans, crowns of leaves over a dark lump, stones as broken lumps; each stroke's corners coloured in linear light with how the wind moves them (how far along its leaf, its phase, how long it is).
public sealed partial class PlantBrush
{
    public readonly ForestShapes.Shape shape = new();
    readonly List<Vector2> flex = new();
    readonly List<float> phase = new();
    readonly List<float> gloss = new();
    readonly int seed;
    int turn;

    public float Gloss { get; set; }

    [System.ThreadStatic] static bool near;

    public bool Near { get; } = near;

    public static ForestShapes.Shape Drawn(bool near, System.Func<ForestShapes.Shape> make)
    {
        bool was = PlantBrush.near;
        PlantBrush.near = near;
        try { return make(); }
        finally { PlantBrush.near = was; }
    }

    public PlantBrush(int seed) => this.seed = seed;

    public float U() => Seeded.Short(seed, turn++);

    public float U(float from, float to) => Mathf.Lerp(from, to, U());

    public static Vector3 Way(float around, float up) => new Vector3(Mathf.Sin(around) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Cos(around) * Mathf.Cos(up));

    static Vector3 Across(Vector3 way)
    {
        var a = Vector3.Cross(way, Vector3.up);
        return a.sqrMagnitude > 1e-4f ? a.normalized : Vector3.right;
    }

    public int Corner(Vector3 at, Vector3 n, Color c, float along = 0f, float length = 0f, float beat = 0f)
    {
        shape.verts.Add(at);
        shape.normals.Add(n);
        shape.colors.Add(c);
        flex.Add(new Vector2(along, length));
        phase.Add(beat);
        gloss.Add(Gloss);
        return shape.verts.Count - 1;
    }

    public void Tri(int a, int b, int c)
    {
        shape.tris.Add(a);
        shape.tris.Add(b);
        shape.tris.Add(c);
    }

    public void Tube(Vector3[] line, float[] radius, int sides, Color foot, Color top, float rough = 0f)
    {
        int first = shape.verts.Count;
        for (int k = 0; k < line.Length; k++)
        {
            var way = (line[Mathf.Min(k + 1, line.Length - 1)] - line[Mathf.Max(k - 1, 0)]).normalized;
            var a = Across(way);
            var b = Vector3.Cross(a, way);
            for (int s = 0; s < sides; s++)
            {
                float t = s * 2f * Mathf.PI / sides;
                var n = a * Mathf.Cos(t) + b * Mathf.Sin(t);
                Corner(line[k] + n * (radius[k] * (1f + rough * (U() - 0.5f))), n, Color.Lerp(foot, top, k / (line.Length - 1f)) * U(0.88f, 1.12f));
            }
        }
        for (int k = 0; k + 1 < line.Length; k++)
            for (int s = 0; s < sides; s++)
            {
                int a = first + k * sides + s, b = first + k * sides + (s + 1) % sides;
                Tri(a, a + sides, b);
                Tri(b, a + sides, b + sides);
            }
    }

    public void Stem(Vector3 from, Vector3 to, float wide, Color c, float along = 0f, float length = 0f)
    {
        var a = Across((to - from).normalized) * wide;
        var b = Vector3.Cross(a, (to - from).normalized);
        foreach (var side in new[] { a, b })
        {
            var n = Vector3.Cross(side, to - from).normalized + Vector3.up * 0.6f;
            int k = Corner(from - side, n, c), l = Corner(from + side, n, c), t = Corner(to, n, c, along, length);
            Tri(k, l, t);
        }
    }

    public void Kite(Vector3 at, Vector3 way, Vector3 lit, float length, float wide, Color foot, Color tip, float loose = 0.25f, float droop = 0.12f)
    {
        way = way.normalized;
        if (Near && wide > 0.2f && wide > 0.3f * length)
        {
            Leaf(at, way, lit, length, wide, foot, tip, loose, droop);
            return;
        }
        var side = Vector3.Cross(way, lit);
        side = (side.sqrMagnitude > 1e-4f ? side.normalized : Across(way)) * (wide * 0.5f);
        float beat = U() * 6.28f;
        var mid = at + way * (length * 0.45f);
        int a = Corner(at, lit, foot, 0.2f, loose, beat), b = Corner(mid - side, (lit - side.normalized * 0.4f).normalized, Color.Lerp(foot, tip, 0.5f) * 0.72f, 0.6f, loose, beat);
        int c = Corner(at + way * length + Vector3.down * (length * droop), lit, tip, 1f, loose, beat), d = Corner(mid + side, (lit + side.normalized * 0.4f).normalized, Color.Lerp(foot, tip, 0.5f) * 1.12f, 0.6f, loose, beat);
        Tri(a, b, c);
        Tri(a, c, d);
    }

    void Leaf(Vector3 at, Vector3 way, Vector3 lit, float length, float wide, Color foot, Color tip, float loose, float droop)
    {
        var side = Vector3.Cross(way, lit);
        side = side.sqrMagnitude > 1e-4f ? side.normalized : Across(way);
        var up = Vector3.Cross(side, way).normalized;
        float beat = U() * 6.28f, half = wide * 0.56f, dip = length * droop;
        var end = at + way * (length * 1.08f) + Vector3.down * dip;
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3 n = (lit + side * (s * 0.38f)).normalized, low = at + way * (length * 0.24f) + side * (s * half * 0.82f) + up * (wide * 0.1f), high = at + way * (length * 0.62f) + side * (s * half * 0.72f) + up * (wide * 0.07f) + Vector3.down * (dip * 0.4f);
            float shade = s < 0f ? 0.84f : 1.06f;
            int a = Corner(at, n, foot * (0.7f * shade), 0.2f, loose, beat), b = Corner(low, n, Color.Lerp(foot, tip, 0.3f) * shade, 0.5f, loose, beat);
            int c = Corner(high, n, Color.Lerp(foot, tip, 0.75f) * shade, 0.8f, loose, beat), d = Corner(end, n, tip * shade, 1f, loose, beat);
            Tri(a, b, c);
            Tri(a, c, d);
        }
    }

    public Vector3 Blade(Vector3 foot, Vector3 way, float length, float wide, float droop, Color low, Color tip, int parts = 2)
    {
        var side = Across(way) * (wide * 0.5f);
        var lit = (Vector3.Cross(side, way).normalized + Vector3.up).normalized;
        if (lit.y < 0f) lit = -lit;
        float beat = U() * 6.28f;
        var at = foot;
        var on = way.normalized;
        int left = Corner(at - side, lit, low, 0f, length, beat), right = Corner(at + side, lit, low, 0f, length, beat);
        for (int k = 1; k <= parts; k++)
        {
            at += on * (length / parts);
            on = (on + Vector3.down * (droop / parts)).normalized;
            float t = k / (float)parts;
            var c = Color.Lerp(low, tip, t);
            if (k == parts)
            {
                Tri(left, right, Corner(at, lit, c, t, length, beat));
                break;
            }
            float w = 1f - 0.45f * t;
            int l = Corner(at - side * w, lit, c, t, length, beat), r = Corner(at + side * w, lit, c, t, length, beat);
            Tri(left, right, r);
            Tri(left, r, l);
            left = l;
            right = r;
        }
        return at;
    }

    public void Fan(Vector3 at, Vector3 n, float radius, int petals, Color middle, Color edge, float cup = 0f, float loose = 0.3f, float notch = 1f)
    {
        n = n.normalized;
        var a = Across(n);
        var b = Vector3.Cross(a, n);
        float beat = U() * 6.28f, off = U() * 6.28f;
        int m = Corner(at, n, middle, 1f, loose, beat), first = shape.verts.Count;
        if (notch < 1f) petals *= 2;
        for (int k = 0; k < petals; k++)
        {
            float far = k % 2 == 0 ? radius : radius * notch;
            float t = off + k * 2f * Mathf.PI / petals;
            Corner(at + (a * Mathf.Cos(t) + b * Mathf.Sin(t)) * far + n * (cup * far), n, notch < 1f && k % 2 == 1 ? Color.Lerp(middle, edge, 0.5f) : edge, 1f, loose, beat);
        }
        for (int k = 0; k < petals; k++) Tri(m, first + k, first + (k + 1) % petals);
    }

    public void Bloom(Vector3 at, Vector3 n, float radius, int petals, float notch, Color middle, Color petal, float cup)
    {
        n = n.normalized;
        Vector3 a = Across(n), b = Vector3.Cross(a, n);
        float beat = U() * 6.28f, off = U() * 6.28f, each = 2f * Mathf.PI / petals;
        int m = Corner(at, n, middle, 1f, 0.3f, beat), first = shape.verts.Count;
        for (int k = 0; k < petals * 3; k++)
        {
            int part = k % 3;
            float far = part == 0 ? radius * notch : radius, t = off + (k / 3 + (part == 0 ? 0f : part == 1 ? 0.27f : 0.73f)) * each;
            Corner(at + (a * Mathf.Cos(t) + b * Mathf.Sin(t)) * far + n * (cup * far), n, part == 0 ? petal * 0.72f : petal, 1f, 0.3f, beat);
        }
        for (int k = 0; k < petals * 3; k++) Tri(m, first + k, first + (k + 1) % (petals * 3));
    }

    public void Lump(Vector3 at, Vector3 size, int round, int up, Color low, Color high, float rough, float loose = 0f, float skyward = 0f)
    {
        int first = shape.verts.Count;
        for (int j = 0; j <= up; j++)
            for (int i = 0; i < round; i++)
            {
                float a = 2f * Mathf.PI * (i + 0.5f * (j % 2)) / round, b = Mathf.PI * ((float)j / up - 0.5f);
                var n = new Vector3(Mathf.Cos(b) * Mathf.Cos(a), Mathf.Sin(b), Mathf.Cos(b) * Mathf.Sin(a));
                float r = 1f + rough * (U() - 0.5f);
                if (j == 0 || j == up) r = 1f;
                var p = at + Vector3.Scale(n, size) * r;
                Corner(p, (new Vector3(n.x / size.x, n.y / size.y, n.z / size.z).normalized + Vector3.up * skyward).normalized, Color.Lerp(low, high, Mathf.Clamp01(n.y * 0.55f + 0.45f)) * U(0.9f, 1.1f), 1f, loose);
            }
        for (int j = 0; j < up; j++)
            for (int i = 0; i < round; i++)
            {
                int a = first + j * round + i, b = first + j * round + (i + 1) % round, c = a + round, d = b + round;
                if (j % 2 == 0)
                {
                    if (j > 0) Tri(a, c, b);
                    if (j < up - 1) Tri(b, c, d);
                    else if (j == 0) Tri(b, c, d);
                }
                else
                {
                    if (j < up - 1) Tri(a, c, d);
                    Tri(a, d, b);
                }
            }
    }

    public void Stone(Vector3 at, Vector3 size, int round, int up, Color low, Color high, float rough)
    {
        int from = shape.verts.Count, tris = shape.tris.Count;
        Lump(at, size, round, up, low, high, rough);
        Faceted(from, tris);
    }

    static List<T> After<T>(List<T> all, int from)
    {
        var last = new List<T>();
        for (int i = from; i < all.Count; i++) last.Add(all[i]);
        return last;
    }

    void Faceted(int from, int trisFrom)
    {
        var tris = After(shape.tris, trisFrom);
        var verts = After(shape.verts, from);
        var normals = After(shape.normals, from);
        var colors = After(shape.colors, from);
        Back(from, trisFrom);
        for (int k = 0; k < tris.Count; k += 3)
        {
            Vector3 a = verts[tris[k] - from], b = verts[tris[k + 1] - from], c = verts[tris[k + 2] - from];
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-10f) continue;
            n = n.normalized;
            if (Vector3.Dot(n, normals[tris[k] - from] + normals[tris[k + 1] - from] + normals[tris[k + 2] - from]) < 0f) n = -n;
            var col = Color.Lerp(Color.Lerp(colors[tris[k] - from], colors[tris[k + 1] - from], 0.5f), colors[tris[k + 2] - from], 1f / 3f);
            col.a = 0f;
            Tri(Corner(a, n, col), Corner(b, n, col), Corner(c, n, col));
        }
    }

    void Back(int verts, int tris)
    {
        shape.tris.RemoveRange(tris, shape.tris.Count - tris);
        foreach (var list in new[] { shape.verts, shape.normals }) list.RemoveRange(verts, list.Count - verts);
        shape.colors.RemoveRange(verts, shape.colors.Count - verts);
        flex.RemoveRange(verts, flex.Count - verts);
        phase.RemoveRange(verts, phase.Count - verts);
        gloss.RemoveRange(verts, gloss.Count - verts);
    }

    public void Leaves(Vector3 middle, Vector3 size, int count, float length, float wide, Color deep, Color lit, float inside = 0.25f, float upward = 0.35f)
    {
        for (int k = 0; k < count; k++)
        {
            float y = 1f - 2f * (k + 0.5f) / count, r = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), a = k * 2.39996f + U() * 0.7f;
            var out2 = new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
            float into = 1f - inside * U();
            var at = middle + Vector3.Scale(out2, size) * into;
            var n = (new Vector3(out2.x / size.x, out2.y / size.y, out2.z / size.z).normalized + Vector3.up * 0.25f).normalized;
            var way = (out2 * 0.7f + new Vector3(U() - 0.5f, U() - 0.5f + upward, U() - 0.5f) * 1.5f).normalized;
            float light = Mathf.Clamp01(0.5f + 0.42f * out2.y + 0.35f * (into - 1f + inside * 0.5f) / Mathf.Max(inside, 0.01f)) * U(0.62f, 1.16f);
            var c = Color.Lerp(deep, lit, light);
            Kite(at - way * (length * 0.4f), way, n, length * U(0.75f, 1.2f), wide * U(0.8f, 1.2f), c * 0.8f, c, 0.3f);
        }
    }

    public readonly CutPieces cut = new();

    public void Lay(LeafSpray of, Color tint, float loose, float along = 1f)
    {
        shape.cutSheet = CutLeaves.SheetOf(of);
        while (shape.cut.Count < shape.verts.Count) shape.cut.Add(default);
        int first = shape.verts.Count;
        float beat = U() * 6.28f;
        for (int i = 0; i < cut.at.Count; i++)
        {
            Corner(cut.at[i], cut.normals[i], tint, along, loose, beat);
            shape.cut.Add(cut.cut[i]);
        }
        foreach (int t in cut.triangles) shape.tris.Add(first + t);
        cut.Clear();
    }

    public ForestShapes.Shape Done(float stiff)
    {
        shape.CutLast();
        float top = 0.05f;
        foreach (var v in shape.verts) top = Mathf.Max(top, v.y);
        shape.sway.Clear();
        for (int i = 0; i < shape.verts.Count; i++) shape.sway.Add(SwayPlan.Vertex(shape.verts[i].y, top, flex[i].x, phase[i], flex[i].y, stiff));
        for (int i = 0; i < shape.colors.Count; i++)
        {
            var c = shape.colors[i];
            c.a = gloss[i];
            shape.colors[i] = c;
        }
        return shape;
    }
}
