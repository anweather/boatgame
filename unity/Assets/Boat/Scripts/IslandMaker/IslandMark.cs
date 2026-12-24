using System.Collections.Generic;
using UnityEngine;

// One mark to an island of medium size or more (#1274, off unless IslandMarks.Lay is called): a thing on its skyline to know it by from the sea, chosen by its rock, its age and its weather side, and never the same within 15 km. A tooth of rock leaning into the weather, three uneven fingers, two horns with a saddle between them, a table top, a hill broken off to a cliff on its weather side, a stack off the weather shore, a row of stacks, an arch, a stand of tall trees on a bare hill, or one great tree. It is laid last, on ground no site, way, field, stream, lake, view or landing uses, so none of them moves; a mark with no such ground is not laid. The arch's span, the great tree and the stand of trees as one far mass are no part of the ground: Span hands them to whoever draws.
public enum MarkKind
{
    Tooth,
    Fingers,
    Horns,
    Table,
    Broken,
    Stack,
    Stacks,
    Arch,
    Trees,
    GreatTree,
}

public sealed class IslandMark
{
    public const float HoleFrom = -0.32f, HoleTo = 0.56f, SpanFrom = 0.68f, CrownFrom = 0.5f, CrownWide = 0.52f, TrunkWide = 0.055f;

    public MarkKind kind;
    public Vector2 at, axis = new Vector2(0f, 1f);
    public float radius, height, ground;
    public int seed;

    public static bool AtSea(MarkKind kind) => kind == MarkKind.Stack || kind == MarkKind.Stacks || kind == MarkKind.Arch;

    public static bool OfTrees(MarkKind kind) => kind == MarkKind.Trees || kind == MarkKind.GreatTree;

    public float Top => ground + height;

    static float Column(float s, float t, float at, float r)
    {
        float d = Mathf.Sqrt((s - at) * (s - at) + t * t) / r;
        return d >= 1f ? 0f : 1f - d * d * d * d;
    }

    static float Horn(float s, float t, float at, float r)
    {
        float d = Mathf.Sqrt((s - at) * (s - at) + t * t) / r;
        return d >= 1f ? 0f : 1f - Mathf.Pow(d, 1.25f);
    }

    public float Share(float s, float t)
    {
        switch (kind)
        {
            case MarkKind.Tooth:
            {
                float along = s < 0.35f ? Mathf.Pow(Mathf.Max(0f, (s + 1f) / 1.35f), 1.7f) : 1f - Mathf.Pow((s - 0.35f) / 0.65f, 4f);
                return Mathf.Max(0f, along) * Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(t) / 0.8f, 2.5f));
            }
            case MarkKind.Fingers: return Mathf.Max(Column(s, t + 0.35f, 0.5f, 0.36f), Mathf.Max(0.72f * Column(s, t + 0.35f, -0.5f, 0.34f), 0.5f * Column(s, t - 0.6f, 0.1f, 0.32f)));
            case MarkKind.Horns: return Mathf.Max(Mathf.Max(Horn(s, t, 0.5f, 0.5f), 0.86f * Horn(s, t, -0.5f, 0.5f)), 0.3f * Column(s, t, 0f, 0.9f));
            case MarkKind.Table:
            {
                float d = Mathf.Pow(Mathf.Pow(Mathf.Abs(s), 3f) + Mathf.Pow(Mathf.Abs(t) / 0.85f, 3f), 1f / 3f);
                return 1f - IslandShape.Edge(0.84f, 1f, d);
            }
            case MarkKind.Broken:
            {
                float along = s < 0.8f ? Mathf.Pow(Mathf.Max(0f, (s + 1f) / 1.8f), 1.2f) : 1f - IslandShape.Edge(0.8f, 1f, s);
                return along * Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(t), 3f));
            }
            case MarkKind.Stack: return Column(s, t, 0f, 1f);
            case MarkKind.Stacks: return Mathf.Max(Column(s, t, -0.68f, 0.32f), Mathf.Max(0.72f * Column(s, t, 0.05f, 0.28f), 0.45f * Column(s, t, 0.68f, 0.24f)));
            case MarkKind.Arch: return s > HoleFrom && s < HoleTo || Mathf.Abs(t) >= 0.42f || Mathf.Abs(s) >= 1f ? 0f : ArchTop(s) * (1f - IslandShape.Edge(0.3f, 0.42f, Mathf.Abs(t)));
            default: return 0f;
        }
    }

    public static float FinestShare(MarkKind kind)
    {
        switch (kind)
        {
            case MarkKind.Fingers: return 0.34f;
            case MarkKind.Horns: return 0.5f;
            case MarkKind.Stacks: return 0.28f;
            case MarkKind.Arch: return 0.4f;
            case MarkKind.Tooth: return 0.7f;
            default: return 1f;
        }
    }

    static float ArchTop(float s) => (s < 0f ? 1f : 1f - 0.18f * s) * (1f - IslandShape.Edge(0.82f, 1f, Mathf.Abs(s)));

    Vector2 Local(Vector2 p)
    {
        var d = p - at;
        return new Vector2(d.x * axis.x + d.y * axis.y, d.x * -axis.y + d.y * axis.x) / radius;
    }

    public float Apply(Vector2 p, float h)
    {
        if (OfTrees(kind) || Mathf.Abs(p.x - at.x) > radius || Mathf.Abs(p.y - at.y) > radius) return h;
        var q = Local(p);
        if (q.sqrMagnitude >= 1f) return h;
        float share = Share(q.x, q.y);
        if (share <= 0f) return h;
        if (AtSea(kind)) return Mathf.Max(h, height * share);
        return kind == MarkKind.Table ? Mathf.Max(h, Mathf.Lerp(h, Top, share)) : Mathf.Max(h, h + (Top - h) * share);
    }

    void Tree(List<Vector3> verts, List<int> tris)
    {
        const int Round = 10;
        int first = verts.Count;
        foreach (var (wide, up) in new[] { (TrunkWide, -0.05f), (TrunkWide, CrownFrom + 0.1f), (CrownWide * 0.75f, CrownFrom), (CrownWide, CrownFrom + 0.16f), (CrownWide * 0.62f, 0.93f) })
            for (int k = 0; k < Round; k++)
            {
                var way = IslandShape.Compass(k * 360f / Round);
                verts.Add(new Vector3(at.x + way.x * wide * height, ground + up * height, at.y + way.y * wide * height));
            }
        verts.Add(new Vector3(at.x, Top, at.y));
        for (int k = 0; k < 4; k++) Ring(tris, first + k * Round, first + (k + 1) * Round, Round);
        Cap(tris, first + 4 * Round, verts.Count - 1, Round);
    }

    void Wood(List<Vector3> verts, List<int> tris)
    {
        const int Round = 14;
        int first = verts.Count, row = 0;
        foreach (var (wide, up) in new[] { (0.85f, -0.1f), (0.88f, 0.5f), (0.62f, 0.85f), (0.3f, 0.95f) })
        {
            for (int k = 0; k < Round; k++)
            {
                var way = IslandShape.Compass((k + 0.5f * (row & 1)) * 360f / Round);
                float lump = row == 0 ? 1f : 0.86f + 0.28f * Seeded.Unit(seed, k, row);
                verts.Add(new Vector3(at.x + way.x * wide * radius, ground + up * height * lump, at.y + way.y * wide * radius));
            }
            row++;
        }
        verts.Add(new Vector3(at.x, Top, at.y));
        for (int a = 0; a + 1 < row; a++) Ring(tris, first + a * Round, first + (a + 1) * Round, Round);
        Cap(tris, first + (row - 1) * Round, verts.Count - 1, Round);
    }

    static void Ring(List<int> tris, int a, int b, int round)
    {
        for (int k = 0; k < round; k++)
        {
            int n = (k + 1) % round;
            tris.Add(a + k); tris.Add(b + k); tris.Add(b + n);
            tris.Add(a + k); tris.Add(b + n); tris.Add(a + n);
        }
    }

    static void Cap(List<int> tris, int a, int top, int round)
    {
        for (int k = 0; k < round; k++)
        {
            tris.Add(a + k); tris.Add(top); tris.Add(a + (k + 1) % round);
        }
    }

    public void Span(List<Vector3> verts, List<int> tris)
    {
        if (kind == MarkKind.Trees) Wood(verts, tris);
        if (kind == MarkKind.GreatTree) Tree(verts, tris);
        if (kind != MarkKind.Arch) return;
        const int Along = 8;
        var across = new Vector2(-axis.y, axis.x);
        int first = verts.Count;
        for (int k = 0; k <= Along; k++)
        {
            float u = k / (float)Along, s = Mathf.Lerp(HoleFrom - 0.12f, HoleTo + 0.12f, u);
            float under = height * SpanFrom * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow(2f * u - 1f, 2f)));
            foreach (float t in new[] { -0.32f, 0.32f })
            {
                var p = at + (axis * s + across * t) * radius;
                verts.Add(new Vector3(p.x, height * ArchTop(s), p.y));
                verts.Add(new Vector3(p.x, under, p.y));
            }
        }
        void Quad(int a, int b, int c, int d)
        {
            tris.Add(a); tris.Add(b); tris.Add(c);
            tris.Add(b); tris.Add(d); tris.Add(c);
        }
        for (int k = 0; k < Along; k++)
        {
            int a = first + k * 4, b = a + 4;
            Quad(a, a + 2, b, b + 2);
            Quad(a + 1, b + 1, a + 3, b + 3);
            Quad(a, b, a + 1, b + 1);
            Quad(a + 2, a + 3, b + 2, b + 3);
        }
    }
}
