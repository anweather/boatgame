// A piece of the world laid into columns, everything solid and its water, and the player's own body sent over them by its own measures (Play/BodyNumbers, TownStride): it steps, jumps, falls, leaps, swims, hauls itself out of the water and climbs what hangs there. A place holds when it can be got into from outside and not left again (briefs 601 and 619): BrokenCliffs looks for such places in its rock, and the check HeldPlaces everywhere. BrokenCliffs asks for thousands of such pieces one after another, so the lists they are laid by are lent from one to the next (Lent) till the asking is over (LetGo).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class WalkedColumns
{
    public const float Jumps = 1.25f, TownJumps = 1f, Head = 1.6f, TownHead = 1.7f, TooDeepToJump = 0.5f, Swims = 1.25f, Hauls = 1.9f, Steep = 0.3f, Slides = 0.03f, WallFrom = 0.5f, TownStands = 0.574f, TownSteps = 0.36f, Afloat = 0.3f, Dry = -1000f, Open = 1e6f;

    public sealed class Solid
    {
        public string name;
        public readonly List<Vector3> triangles;

        public Solid(string name, int corners = 0) => (this.name, triangles) = (name, new List<Vector3>(corners));

        public void Face(Vector3 a, Vector3 b, Vector3 c)
        {
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
        }

        public void Mesh(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris, Vector3 moved = default)
        {
            for (int t = 0; t + 2 < tris.Count; t += 3) Face(at[tris[t]] + moved, at[tris[t + 1]] + moved, at[tris[t + 2]] + moved);
        }

        public void Box(Vector3 middle, Vector3 size, Quaternion turn)
        {
            Vector3 P(int x, int y, int z) => middle + turn * new Vector3(size.x * 0.5f * x, size.y * 0.5f * y, size.z * 0.5f * z);
            void Quad(Vector3 p, Vector3 q, Vector3 r, Vector3 s)
            {
                if (Vector3.Dot(Vector3.Cross(q - p, r - p), (p + r) * 0.5f - middle) < 0f) (q, s) = (s, q);
                Face(p, q, r);
                Face(p, r, s);
            }
            foreach (int e in new[] { -1, 1 })
            {
                Quad(P(e, -1, -1), P(e, 1, -1), P(e, 1, 1), P(e, -1, 1));
                Quad(P(-1, e, -1), P(1, e, -1), P(1, e, 1), P(-1, e, 1));
                Quad(P(-1, -1, e), P(1, -1, e), P(1, 1, e), P(-1, 1, e));
            }
        }
    }

    public sealed class Asked
    {
        public string name;
        public Vector2 lo, hi;
        public float cell = 0.25f, jumps = Jumps;
        public Func<float, float, float> ground = (_, _) => float.NaN, water = (_, _) => 0f;
        public Func<float, float, bool> town = (_, _) => false;
        public List<Solid> solids = new();
        public List<(Vector3 foot, Vector3 head)> climbs = new();
        public List<Vector3> from = new(), comes = new();
        public bool edgeIsFree = true, comesAnywhere, roofsStop, slitsToo;
        public Func<Vector3, bool> free, comeTo, leaves;
        public Action<int, Action<int>> each = InTurn;

        public static readonly Action<int, Action<int>> InTurn = (many, one) =>
        {
            for (int k = 0; k < many; k++) one(k);
        };
    }

    public sealed class Held
    {
        public Vector3 at;
        public float area, short_, wide;
        public bool wet, openAbove;
        public string by;
        public Vector3 lo, hi;
        public (Vector3 from, Vector3 to)? enters, lip;
        public List<Vector3> cells = new();
    }

    public readonly Asked asked;
    public readonly int wide, deep;
    protected int[] first;
    protected float[] floor, roof, water;
    protected short[] on;
    protected bool[] fits, swims, inTown, steep;
    protected int[] wallFirst;
    protected float[] wallLo, wallHi;
    protected int[] cellOf;
    public bool[] into, outOf;
    protected readonly Dictionary<int, List<int>> up = new(), down = new();
    public int Floors => floor.Length;

    struct Mark
    {
        public int cell;
        public float lo, hi;
        public short on;
        public sbyte kind;
        public bool steep;
    }

    protected int CellAt(float x, float z)
    {
        int i = Mathf.FloorToInt((x - asked.lo.x) / asked.cell), j = Mathf.FloorToInt((z - asked.lo.y) / asked.cell);
        return i < 0 || j < 0 || i >= wide || j >= deep ? -1 : j * wide + i;
    }

    protected float X(int c) => asked.lo.x + (c % wide + 0.5f) * asked.cell;

    protected float Z(int c) => asked.lo.y + (c / wide + 0.5f) * asked.cell;

    sealed class Lists
    {
        public readonly List<Mark> marks = new();
        public readonly List<float> floors = new(), roofs = new();
        public readonly List<short> ons = new();
        public readonly List<bool> steeps = new();
        public Mark[] faces;
        public int[] from, at;
    }

    static readonly (Stack<Lists> some, Stack<Lists> wholes) spare = (new(), new());

    static Lists Lent(Stack<Lists> of)
    {
        lock (spare.some)
            if (of.Count > 0) return of.Pop();
        return new Lists();
    }

    static void Back(Lists lists, Stack<Lists> of)
    {
        lists.marks.Clear();
        lists.floors.Clear();
        lists.roofs.Clear();
        lists.ons.Clear();
        lists.steeps.Clear();
        lock (spare.some) of.Push(lists);
    }

    public static void LetGo()
    {
        lock (spare.some)
        {
            spare.some.Clear();
            spare.wholes.Clear();
        }
    }

    public WalkedColumns(Asked asked)
    {
        this.asked = asked;
        (wide, deep) = (Mathf.CeilToInt((asked.hi.x - asked.lo.x) / asked.cell), Mathf.CeilToInt((asked.hi.y - asked.lo.y) / asked.cell));
        var ground = LayGround();
        var lent = Lent(spare.wholes);
        var marks = Marked(lent.marks);
        LayWalls(marks, lent);
        LayFaces(marks, ground, lent);
        LayFloors(lent.faces, lent.from, lent);
        Back(lent, spare.wholes);
        cellOf = new int[floor.Length];
        fits = new bool[floor.Length];
        swims = new bool[floor.Length];
        asked.each(deep, FindRoom);
        foreach (var (foot, head) in asked.climbs) Climb(foot, head);
        Gaps();
        asked.each(2, k =>
        {
            if (k == 0) outOf = Reached(true);
            else into = asked.comesAnywhere ? (bool[])fits.Clone() : Reached(false);
        });
        LeapsOut();
    }

    float[] LayGround()
    {
        var ground = new float[wide * deep];
        water = new float[ground.Length];
        inTown = new bool[ground.Length];
        asked.each(deep, j =>
        {
            for (int c = j * wide; c < (j + 1) * wide; c++) (ground[c], water[c], inTown[c]) = (asked.ground(X(c), Z(c)), asked.water(X(c), Z(c)), asked.town(X(c), Z(c)));
        });
        return ground;
    }

    void LayWalls(List<Mark> marks, Lists lent)
    {
        wallFirst = new int[wide * deep + 1];
        foreach (var m in marks) if (m.kind == 0) wallFirst[m.cell + 1]++;
        for (int c = 0; c < wide * deep; c++) wallFirst[c + 1] += wallFirst[c];
        (wallLo, wallHi) = (new float[wallFirst[^1]], new float[wallFirst[^1]]);
        var at = Begun(wallFirst, lent);
        foreach (var m in marks) if (m.kind == 0) (wallLo[at[m.cell]], wallHi[at[m.cell]++]) = (m.lo, m.hi);
    }

    int[] Begun(int[] firsts, Lists lent)
    {
        var at = SkinBench.AtLeast(ref lent.at, wide * deep);
        Array.Copy(firsts, at, wide * deep);
        return at;
    }

    void LayFaces(List<Mark> marks, float[] ground, Lists lent)
    {
        var from = SkinBench.AtLeast(ref lent.from, wide * deep + 1);
        foreach (var m in marks) if (m.kind != 0) from[m.cell + 1]++;
        for (int c = 0; c < ground.Length; c++) from[c + 1] += from[c] + (float.IsNaN(ground[c]) ? 0 : 1);
        int many = from[wide * deep];
        if (lent.faces == null || lent.faces.Length < many) lent.faces = new Mark[Mathf.Max(many, (lent.faces?.Length ?? 0) * 3 / 2)];
        var faces = lent.faces;
        var at = Begun(from, lent);
        for (int c = 0; c < ground.Length; c++) if (!float.IsNaN(ground[c])) faces[at[c]++] = new Mark { cell = c, lo = ground[c], on = -1, kind = 1 };
        foreach (var m in marks) if (m.kind != 0) faces[at[m.cell]++] = m;
    }

    void LayFloors(Mark[] faces, int[] from, Lists lent)
    {
        first = new int[wide * deep + 1];
        var (floors, roofs, ons, steeps) = (lent.floors, lent.roofs, lent.ons, lent.steeps);
        for (int c = 0; c < wide * deep; c++)
        {
            first[c] = floors.Count;
            int end = from[c + 1];
            if (end - from[c] > 1) Array.Sort(faces, from[c], end - from[c], ByHeight.One);
            for (int k = from[c]; k < end; k++)
            {
                if (faces[k].kind < 0 || k + 1 < end && faces[k + 1].kind > 0) continue;
                floors.Add(faces[k].lo);
                roofs.Add(k + 1 < end ? faces[k + 1].lo : Open);
                ons.Add(faces[k].on);
                steeps.Add(faces[k].steep);
            }
        }
        first[^1] = floors.Count;
        (floor, roof, on, steep) = (floors.ToArray(), roofs.ToArray(), ons.ToArray(), steeps.ToArray());
    }

    void FindRoom(int row)
    {
        for (int c = row * wide; c < (row + 1) * wide; c++)
            for (int k = first[c]; k < first[c + 1]; k++)
            {
                cellOf[k] = c;
                swims[k] = water[c] - floor[k] > Swims && roof[k] > water[c] + Afloat;
                fits[k] = swims[k] || water[c] - floor[k] <= Swims && Fits(c, k);
            }
    }

    void Climb(Vector3 foot, Vector3 head)
    {
        if (Near(foot, 0.9f, 1.1f) is not { } low || Near(head, 0.9f, 0.7f) is not { } high) return;
        foreach (int a in low)
            foreach (int b in high)
            {
                Link(up, a, b);
                Link(down, b, a);
            }
    }

    static void Link(Dictionary<int, List<int>> links, int a, int b)
    {
        if (!links.TryGetValue(a, out var l)) links[a] = l = new List<int>();
        l.Add(b);
        if (!links.TryGetValue(b, out l)) links[b] = l = new List<int>();
        l.Add(a);
    }

    sealed class ByHeight : IComparer<Mark>
    {
        public static readonly ByHeight One = new();

        public int Compare(Mark a, Mark b) => a.lo != b.lo ? a.lo.CompareTo(b.lo) : a.kind.CompareTo(b.kind);
    }

    protected IEnumerable<int> CellsRound(Vector3 p, float within)
    {
        int r = Mathf.CeilToInt(within / asked.cell);
        for (int j = -r; j <= r; j++)
            for (int i = -r; i <= r; i++)
                if (CellAt(p.x + i * asked.cell, p.z + j * asked.cell) is var c && c >= 0) yield return c;
    }

    List<int> Near(Vector3 p, float within, float by)
    {
        var found = new List<int>();
        foreach (int c in CellsRound(p, within))
            for (int k = first[c]; k < first[c + 1]; k++)
                if (fits[k] && Mathf.Abs(High(k) - p.y) <= by) found.Add(k);
        return found.Count == 0 ? null : found;
    }

    List<Mark> Marked(List<Mark> all)
    {
        if (asked.each == Asked.InTurn)
        {
            for (int s = 0; s < asked.solids.Count; s++) Lay(s, all);
            return all;
        }
        var some = new Lists[asked.solids.Count];
        asked.each(some.Length, s => Lay(s, (some[s] = Lent(spare.some)).marks));
        foreach (var mine in some)
        {
            all.AddRange(mine.marks);
            Back(mine, spare.some);
        }
        return all;
    }

    void Lay(int s, List<Mark> into)
    {
        var v = asked.solids[s].triangles;
        for (int t = 0; t + 2 < v.Count; t += 3) Lay(v[t], v[t + 1], v[t + 2], (short)s, into);
    }

    void Lay(Vector3 p, Vector3 q, Vector3 r, short s, List<Mark> into)
    {
        float cell = asked.cell;
        var n = Vector3.Cross(q - p, r - p);
        float size = n.magnitude;
        if (size < 1e-9f) return;
        n /= size;
        Vector3 lo = Vector3.Min(p, Vector3.Min(q, r)), hi = Vector3.Max(p, Vector3.Max(q, r));
        int i0 = Mathf.Max(0, Mathf.FloorToInt((lo.x - asked.lo.x) / cell)), i1 = Mathf.Min(wide - 1, Mathf.FloorToInt((hi.x - asked.lo.x) / cell)), j0 = Mathf.Max(0, Mathf.FloorToInt((lo.z - asked.lo.y) / cell)), j1 = Mathf.Min(deep - 1, Mathf.FloorToInt((hi.z - asked.lo.y) / cell));
        if (i0 > i1 || j0 > j1) return;
        bool flat = n.y >= Slides || n.y <= -Steep;
        for (int j = j0; flat && j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                if (Beneath(p, q, r, asked.lo.x + (i + 0.5f) * cell, asked.lo.y + (j + 0.5f) * cell, out float high)) into.Add(new Mark { cell = j * wide + i, lo = high, on = s, kind = (sbyte)(n.y > 0f ? 1 : -1), steep = n.y < TownStands });
        if (flat && Mathf.Abs(n.y) >= Steep) return;
        for (int i = i0; i <= i1; i++) LayStrip(p, q, r, i, j0, j1, s, into);
    }

    static bool Beneath(Vector3 p, Vector3 q, Vector3 r, float x, float z, out float high)
    {
        float area = (q.x - p.x) * (r.z - p.z) - (r.x - p.x) * (q.z - p.z);
        float u = ((q.x - x) * (r.z - z) - (r.x - x) * (q.z - z)) / area, w = ((r.x - x) * (p.z - z) - (p.x - x) * (r.z - z)) / area, o = 1f - u - w;
        high = u * p.y + w * q.y + o * r.y;
        return u >= -1e-5f && w >= -1e-5f && o >= -1e-5f;
    }

    void LayStrip(Vector3 p, Vector3 q, Vector3 r, int i, int j0, int j1, short s, List<Mark> into)
    {
        Span<Vector3> a = stackalloc Vector3[10], b = stackalloc Vector3[10], strip = stackalloc Vector3[10];
        float cell = asked.cell, x = asked.lo.x + i * cell;
        (a[0], a[1], a[2]) = (p, q, r);
        int m = Cut(a, 3, b, true, x, true);
        m = Cut(b, m, strip, true, x + cell, false);
        if (m < 3) return;
        for (int j = j0; j <= j1; j++)
        {
            float z = asked.lo.y + j * cell;
            int k = Cut(strip, m, b, false, z, true);
            k = Cut(b, k, a, false, z + cell, false);
            if (k < 3) continue;
            float least = float.MaxValue, most = float.MinValue;
            for (int e = 0; e < k; e++) (least, most) = (Mathf.Min(least, a[e].y), Mathf.Max(most, a[e].y));
            into.Add(new Mark { cell = j * wide + i, lo = least, hi = most, on = s, kind = 0 });
        }
    }

    static int Cut(ReadOnlySpan<Vector3> from, int n, Span<Vector3> to, bool byX, float at, bool above)
    {
        int m = 0;
        for (int i = 0; i < n; i++)
        {
            Vector3 p = from[i], q = from[(i + 1) % n];
            float dp = (byX ? p.x : p.z) - at, dq = (byX ? q.x : q.z) - at;
            if (!above) (dp, dq) = (-dp, -dq);
            if (dp >= 0f) to[m++] = p;
            if (dp >= 0f != dq >= 0f) to[m++] = p + (q - p) * (dp / (dp - dq));
        }
        return m;
    }
}
