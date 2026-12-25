using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The general step that makes any building kit recipe light (docs/building-kit.md, "Thinned"): what it is drawn from laid once, rows of alike boxes laid as one (KitRows), what is too small to see at its distance left out, what nobody can see left out (KitHidden: into a closed wall, under the ground, and from outside what stands in a room), and every skin left drawn with as few triangles as keep its shape within the distance's tolerance (KitCollapse). It comes out in three parts: the outside, the rooms, and what stands in a doorway or an open window in the rooms' place while they are not drawn. A tree's loose leaves (leafy) are left fewer with the distance, each larger by as much, so its crown covers what it covered. Skins alike but for a stretch, a lean or a turn are worked out once and counted as one shape placed many times (KitShapes). KitThinning is a level's numbers, all from the distance it is first seen from.
public sealed class KitThinning
{
    public const float Lines = 1440f, Fov = 60f;
    public const float TallDots = 30f;
    public readonly float from, tolerance, least, thinnest, tall;
    public readonly bool plain, rooms;
    public readonly float squared, overhead;

    public static float Pixel(float metres) => metres * 2f * Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad) / Lines;

    KitThinning(KitThinning o, float by)
    {
        (from, plain, rooms, thinnest, tall, squared, overhead) = (o.from, o.plain, o.rooms, o.thinnest, o.tall, o.squared, o.overhead);
        tolerance = o.tolerance * Mathf.Pow(by, 0.6f);
        least = o.least * by;
    }

    public KitThinning Looser(float by) => new(this, by);

    public KitThinning(float from, float pixels, bool plain, bool rooms, float leastPixels = 3f, float thinnestPixels = 0.45f, float squared = 0f, float overhead = 0f)
    {
        this.overhead = overhead;
        this.squared = squared;
        this.from = from;
        this.plain = plain;
        this.rooms = rooms;
        tolerance = Pixel(from) * pixels;
        least = Pixel(from) * leastPixels;
        thinnest = Pixel(from) * thinnestPixels;
        tall = Pixel(from) * TallDots;
    }
}

public sealed class KitShapes
{
    public sealed class Shape
    {
        public Vector3[] points;
        public List<int> triangles, looks;
        public string what;
        public int placed;
        public double[,] back;
        public Vector3 middle;
        public float scale;

        public int Triangles => triangles.Count / 3;
    }

    public const int Most = 420, Tried = 40;
    public readonly List<Shape> all = new();
    readonly Dictionary<(int, int, int, int), List<Shape>> alike = new();

    static (int, int, int, int) Key(Vector3[] points, List<int> triangles, List<string> looks, float reach)
    {
        int hash = 17;
        foreach (int i in triangles) hash = unchecked(hash * 31 + i);
        foreach (string l in looks)
            foreach (char c in l) hash = unchecked(hash * 31 + c);
        return (points.Length, triangles.Count, hash, Mathf.FloorToInt(Mathf.Log(Mathf.Max(reach, 1e-3f)) / Mathf.Log(1.3f)));
    }

    public Shape Of(Vector3[] points, List<int> triangles, List<string> looks, float reach, float tolerance, string what, Func<(List<int>, List<int>)> make)
    {
        if (points.Length > Most)
        {
            var (t, l) = make();
            var alone = new Shape { points = points, triangles = t, looks = l, what = what, placed = 1 };
            all.Add(alone);
            return alone;
        }
        var key = Key(points, triangles, looks, reach);
        if (!alike.TryGetValue(key, out var known)) alike[key] = known = new List<Shape>();
        for (int i = 0; i < known.Count && i < Tried; i++)
            if (Fits(known[i], points, tolerance))
            {
                known[i].placed++;
                return known[i];
            }
        var (tri, look) = make();
        var made = new Shape { points = points, triangles = tri, looks = look, what = what, placed = 1 };
        Prepared(made, reach);
        known.Add(made);
        all.Add(made);
        return made;
    }

    static void Prepared(Shape s, float reach)
    {
        foreach (var p in s.points) s.middle += p / s.points.Length;
        s.scale = 1f / Mathf.Max(reach, 1e-4f);
        var m = new double[4, 8];
        foreach (var p in s.points)
        {
            var q = (p - s.middle) * s.scale;
            double[] row = { q.x, q.y, q.z, 1 };
            for (int i = 0; i < 4; i++)
                for (int j = 0; j < 4; j++) m[i, j] += row[i] * row[j];
        }
        for (int i = 0; i < 4; i++)
        {
            m[i, i] += 1e-6 * s.points.Length;
            m[i, 4 + i] = 1;
        }
        for (int i = 0; i < 4; i++)
        {
            double by = 1 / m[i, i];
            for (int j = 0; j < 8; j++) m[i, j] *= by;
            for (int k = 0; k < 4; k++)
            {
                if (k == i) continue;
                double f = m[k, i];
                for (int j = 0; j < 8; j++) m[k, j] -= f * m[i, j];
            }
        }
        s.back = new double[4, 4];
        for (int i = 0; i < 4; i++)
            for (int j = 0; j < 4; j++) s.back[i, j] = m[i, 4 + j];
    }

    static bool Fits(Shape s, Vector3[] points, float tolerance)
    {
        var sum = new double[4, 3];
        for (int n = 0; n < points.Length; n++)
        {
            var q = (s.points[n] - s.middle) * s.scale;
            var p = points[n];
            for (int k = 0; k < 3; k++)
            {
                sum[0, k] += (double)q.x * p[k];
                sum[1, k] += (double)q.y * p[k];
                sum[2, k] += (double)q.z * p[k];
                sum[3, k] += p[k];
            }
        }
        var by = new double[4, 3];
        for (int i = 0; i < 4; i++)
            for (int k = 0; k < 3; k++)
                for (int j = 0; j < 4; j++) by[i, k] += s.back[i, j] * sum[j, k];
        double most = (double)tolerance * tolerance;
        for (int n = 0; n < points.Length; n++)
        {
            var q = (s.points[n] - s.middle) * s.scale;
            double off = 0;
            for (int k = 0; k < 3; k++)
            {
                double d = by[0, k] * q.x + by[1, k] * q.y + by[2, k] * q.z + by[3, k] - points[n][k];
                off += d * d;
            }
            if (off > most) return false;
        }
        return true;
    }
}

public sealed class KitThinned
{
    public sealed class Skins
    {
        readonly Dictionary<string, KitMesh.Skin> byLook = new();
        public readonly List<KitMesh.Skin> all = new();

        public KitMesh.Skin Of(string look)
        {
            if (!byLook.TryGetValue(look, out var k)) all.Add(byLook[look] = k = new KitMesh.Skin(look));
            return k;
        }

        public int Triangles
        {
            get
            {
                int n = 0;
                foreach (var k in all) n += k.Triangles;
                return n;
            }
        }
    }

    public readonly List<(Vector3 middle, bool great, bool high, Skins skins)> outside = new();
    public readonly Skins rooms = new(), shut = new();
    public int dropped, unseen;

    public int Outside
    {
        get
        {
            int n = 0;
            foreach (var o in outside) n += o.skins.Triangles;
            return n;
        }
    }
}

public sealed class KitThin
{
    readonly struct Facing
    {
        public readonly Vector3 way;
        public readonly Vector2 uv;
        public readonly string painted;

        public Facing(Vector3 way, Vector2 uv, string painted)
        {
            this.way = way;
            this.uv = uv;
            this.painted = painted;
        }

        public bool Is(Facing o) => painted == o.painted && Vector3.Dot(way, o.way) > 0.995f && (uv - o.uv).sqrMagnitude < 1e-7f;
    }

    sealed class Piece
    {
        public Vector3[] points;
        public List<List<Facing>> facing;
        public List<int> triangles = new();
        public List<string> looks = new();
        public Dictionary<string, string> under;
        public Vector3 middle;
        public float round, reach;
        public bool worked;
        public KitSolid? box;
        public float boxOff;
        public int leaf = -1;

        public int Faces => looks.Count;

        public (Vector3 a, Vector3 b, Vector3 c) At(int f) => (points[triangles[3 * f]], points[triangles[3 * f + 1]], points[triangles[3 * f + 2]]);
    }

    sealed class Net
    {
        readonly List<Vector3> points = new();
        readonly List<List<Facing>> facing = new();
        readonly Dictionary<(int, int, int), int> at = new();
        readonly List<(int a, int b, int c, string look)> faces = new();

        int Point(Vector3 p, Facing n)
        {
            var key = Place(p);
            if (!at.TryGetValue(key, out int i))
            {
                at[key] = i = points.Count;
                points.Add(p);
                facing.Add(new List<Facing>(1));
            }
            foreach (var m in facing[i])
                if (m.Is(n)) return i;
            facing[i].Add(n);
            return i;
        }

        public void Face(KitMesh.Skin k, int first, string look = null) => Face(k.vertices, k.normals, k.uvs, k.triangles, first, look ?? k.look);

        public void Face(List<Vector3> v, List<Vector3> n, List<Vector2> uvs, List<int> t, int first, string look)
        {
            Vector3 a = v[t[first]], b = v[t[first + 1]], c = v[t[first + 2]];
            if (float.IsNaN(a.sqrMagnitude + b.sqrMagnitude + c.sqrMagnitude)) return;
            string painted = uvs.Count > 0 ? KitMesh.Outdoors(look) : null;
            Facing At(int corner) => new(n[t[corner]], painted != null && t[corner] < uvs.Count ? uvs[t[corner]] : Vector2.zero, painted);
            int i = Point(a, At(first)), j = Point(b, At(first + 1)), k = Point(c, At(first + 2));
            if (i != j && j != k && i != k) faces.Add((i, j, k, look));
        }

        public Vector3 First => points.Count > 0 ? points[0] : Vector3.zero;

        static (int, int, int) Turned(int a, int b, int c) => a < b && a < c ? (a, b, c) : b < a && b < c ? (b, c, a) : (c, a, b);

        public Piece Made()
        {
            var p = new Piece { points = points.ToArray(), facing = facing };
            var known = new Dictionary<(int, int, int), string>();
            foreach (var (a, b, c, look) in faces) known[Turned(a, b, c)] = look;
            bool both = known.Count > 0;
            foreach (var (a, b, c) in known.Keys)
            {
                if (known.ContainsKey(Turned(a, c, b))) continue;
                both = false;
                break;
            }
            if (both) p.under = new Dictionary<string, string>();
            foreach (var ((a, b, c), look) in known)
            {
                if (both && b > c) continue;
                if (both) p.under[look] = known[Turned(a, c, b)];
                p.triangles.AddRange(new[] { a, b, c });
                p.looks.Add(look);
            }
            return p;
        }
    }

    static (int, int, int) Place(Vector3 p) => (Mathf.RoundToInt(p.x * 2000f), Mathf.RoundToInt(p.y * 2000f), Mathf.RoundToInt(p.z * 2000f));

    public const float Great = 7.5f, Aloft = 0.65f, Apart = 7f, DownFrom = 7f, DownHigh = 1.4f, OfItsSize = 0.0025f, WindowDark = 1.2f, Joint = 0.022f, Edge = 0.8f, BoxMiss = 0.12f, RowsMiss = 1.7f;
    public const string Shut = CityLooks.Opening;
    public const float ShutIn = 0.05f, ShutHigh = 2.35f, UnderGround = 0.03f, Narrow = 2f, Past = 0.12f, Bridged = 3f;

    readonly KitRecipe r;
    readonly Func<Vector3, float> ground;
    readonly KitHidden hidden;
    readonly KitMesh laid = new(), laidIn = new();
    readonly List<(Piece piece, KitSolid? solid)> outside = new(), rooms = new();
    readonly Dictionary<Vector2Int, List<KitSolid>> boxesBy = new();
    readonly float top;
    readonly List<KitSolid> boxes = new(), within = new();
    readonly KitThinned.Skins shut = new();
    readonly Func<string, string> as_;
    public const int CrownLeaves = 2000;

    public bool Crowned { get; }

    public bool Afar { get; set; }

    public KitThin(KitRecipe r, bool plain, Func<Vector3, float> ground = null, KitLeaf.Drawn leaves = KitLeaf.Drawn.Open, Func<string, string> as_ = null)
    {
        this.as_ = as_;
        this.r = r;
        this.ground = ground;
        laid.plainBones = laidIn.plainBones = plain;
        laid.LitFor(r);
        var solids = As(r.near);
        if (!plain && as_ == null) foreach (var l in r.Leaves) solids.AddRange(l.As(leaves));
        Solids(outside, boxes, laid, solids);
        foreach (var s in boxes)
        {
            var cell = CellOf(s.at);
            if (!boxesBy.TryGetValue(cell, out var own)) boxesBy[cell] = own = new List<KitSolid>();
            own.Add(s);
        }
        Grown(outside, As(r.grown.FindAll(g => !g.within && g.Drawn(plain))), null);
        int loose = 0;
        foreach (var (p, solid) in outside)
        {
            if (solid != null) continue;
            Boxlike(p);
            if (as_ == null && p.Faces is 2 or 4 && p.points.Length == 4 && leafy.Contains(p.looks[0])) p.leaf = loose++;
        }
        Crowned = loose > CrownLeaves && r.grown.Exists(g => g.shown == GrownShown.Plain);
        foreach (var g in r.grown)
            foreach (var v in g.vertices) top = Mathf.Max(top, v.y);
        var faces = new List<(Vector3, Vector3, Vector3)>();
        var closed = as_ == null ? ShutOf(r) : new List<KitSolid>();
        if (solids.Count > 0 || closed.Count > 0)
        {
            foreach (var (p, _) in outside)
                for (int f = 0; f < p.Faces; f++) faces.Add(p.At(f));
            foreach (var s in boxes)
                foreach (var (a, b, c, _, _, _, _) in Faced(laid, s)) faces.Add((a, b, c));
            foreach (var s in closed) Copy(shut, UnderRoof(s, faces));
            foreach (var k in shut.all)
                for (int i = 0; i < k.triangles.Count; i += 3) faces.Add((k.vertices[k.triangles[i]], k.vertices[k.triangles[i + 1]], k.vertices[k.triangles[i + 2]]));
            hidden = new KitHidden(faces);
            Seen(shut);
        }
        for (int i = outside.Count - 1; i >= 0; i--)
        {
            var (p, solid) = outside[i];
            var into = Kept(p, f => !Shown(p.At(f)) && p.looks[f].EndsWith(KitMesh.Indoors));
            Keep(p, Whole(p, f => Shown(p.At(f))));
            if (into != null) rooms.Add((into, solid));
            if (p.Faces == 0) outside.RemoveAt(i);
        }
        if (plain) return;
        var doors = KitMesh.DoorsOf(r);
        Solids(rooms, within, laidIn, As(r.within).ConvertAll(s => s.Looked(KitMesh.IndoorLook(s.look, KitMesh.FromADoor(doors, s.at)))));
        if (r.inside.Count > 0) Solids(rooms, within, laidIn, As(r.inside).ConvertAll(s => s.Looked(KitMesh.IndoorLook(s.look, KitMesh.FromADoor(doors, s.at)))));
        Grown(rooms, As(r.grown.FindAll(g => g.within && g.Drawn(plain))), as_ == null ? doors : null);
    }

    List<KitSolid> As(List<KitSolid> all) => as_ == null ? new List<KitSolid>(all) : all.FindAll(s => as_(s.look) != null).ConvertAll(s => s.Looked(as_(s.look)));

    List<GrownSkin> As(List<GrownSkin> all) => as_ == null ? all : all.FindAll(g => as_(g.look) != null).ConvertAll(g => g.Bare(as_(g.look)));

    public const float Much = 0.12f, Fewer = 0.06f;

    public static bool PlainIsAlike(KitRecipe r)
    {
        Dictionary<string, float> Shares(bool plain)
        {
            var by = new Dictionary<string, float>();
            float all = 0f;
            foreach (var g in r.grown)
            {
                if (g.within || !g.Drawn(plain)) continue;
                float area = 0f;
                for (int i = 0; i < g.triangles.Count; i += 3) area += Vector3.Cross(g.vertices[g.triangles[i + 1]] - g.vertices[g.triangles[i]], g.vertices[g.triangles[i + 2]] - g.vertices[g.triangles[i]]).magnitude;
                string look = KitMesh.Unworn(g.look);
                by[look] = by.TryGetValue(look, out float was) ? was + area : area;
                all += area;
            }
            foreach (string look in new List<string>(by.Keys)) by[look] /= Mathf.Max(all, 1e-6f);
            return by;
        }
        var whole = Shares(false);
        foreach (var (look, share) in Shares(true))
            if (share > Much && (whole.TryGetValue(look, out float has) ? has : 0f) < share * Fewer) return false;
        return true;
    }

    static void Boxlike(Piece p)
    {
        if (p.points.Length != 8 || p.Faces < 8 || p.Faces > 12 || p.under != null) return;
        foreach (string l in p.looks)
            if (l != p.looks[0]) return;
        var o = p.points[0];
        var away = new List<Vector3>();
        for (int i = 1; i < 8; i++) away.Add(p.points[i] - o);
        away.Sort((a, b) => a.sqrMagnitude.CompareTo(b.sqrMagnitude));
        var u = away[0].normalized;
        var v = Vector3.zero;
        foreach (var d in away)
            if (d.sqrMagnitude > 1e-8f && Mathf.Abs(Vector3.Dot(d.normalized, u)) < 0.3f)
            {
                v = (d - u * Vector3.Dot(d, u)).normalized;
                break;
            }
        if (u.sqrMagnitude < 0.5f || v.sqrMagnitude < 0.5f) return;
        var w = Vector3.Cross(u, v);
        Vector3 lo = Vector3.zero, hi = Vector3.zero;
        var at = new Vector3[8];
        for (int i = 0; i < 8; i++)
        {
            var d = p.points[i] - o;
            at[i] = new Vector3(Vector3.Dot(d, u), Vector3.Dot(d, v), Vector3.Dot(d, w));
            lo = Vector3.Min(lo, at[i]);
            hi = Vector3.Max(hi, at[i]);
        }
        var used = new HashSet<int>();
        Vector3 low = Vector3.zero, high = Vector3.zero, mid = (lo + hi) * 0.5f;
        foreach (var q in at)
        {
            int corner = 0;
            for (int k = 0; k < 3; k++)
                if (q[k] > mid[k])
                {
                    corner |= 1 << k;
                    high[k] += q[k] * 0.25f;
                }
                else low[k] += q[k] * 0.25f;
            if (!used.Add(corner)) return;
        }
        foreach (var q in at)
        {
            var c = new Vector3(q.x > mid.x ? high.x : low.x, q.y > mid.y ? high.y : low.y, q.z > mid.z ? high.z : low.z);
            p.boxOff = Mathf.Max(p.boxOff, (q - c).magnitude);
        }
        var wide = high - low;
        if (p.boxOff > BoxMiss * (wide.x + wide.y + wide.z - Mathf.Max(wide.x, Mathf.Max(wide.y, wide.z)) - Mathf.Min(wide.x, Mathf.Min(wide.y, wide.z)))) return;
        var m = (low + high) * 0.5f;
        p.box = new KitSolid(SolidShape.Box, p.looks[0], -1, o + u * m.x + v * m.y + w * m.z, high - low, Quaternion.LookRotation(w, v), 0, 0f, BoneForm.Plain);
    }

    bool Shown((Vector3 a, Vector3 b, Vector3 c) t, bool strict = false)
    {
        if (ground != null && t.a.y < ground(t.a) - UnderGround && t.b.y < ground(t.b) - UnderGround && t.c.y < ground(t.c) - UnderGround) return false;
        return hidden == null || hidden.Seen(t.a, t.b, t.c, strict);
    }

    static Piece Kept(Piece p, Func<int, bool> which)
    {
        Piece kept = null;
        for (int f = 0; f < p.Faces; f++)
        {
            if (!which(f)) continue;
            kept ??= new Piece { points = p.points, facing = p.facing, under = p.under };
            kept.triangles.AddRange(new[] { p.triangles[3 * f], p.triangles[3 * f + 1], p.triangles[3 * f + 2] });
            kept.looks.Add(p.looks[f]);
        }
        return kept;
    }

    static Func<int, bool> Whole(Piece p, Func<int, bool> shown)
    {
        var seen = new bool[p.Faces];
        var edges = new HashSet<(int, int)>();
        for (int f = 0; f < seen.Length; f++)
        {
            seen[f] = shown(f);
            if (!seen[f] || KitPaintings.Of(p.looks[f]) == null) continue;
            for (int k = 0; k < 3; k++) edges.Add((p.triangles[3 * f + (k + 1) % 3], p.triangles[3 * f + k]));
        }
        return f => seen[f] || KitPaintings.Of(p.looks[f]) != null && Enumerable.Range(0, 3).Any(k => edges.Contains((p.triangles[3 * f + k], p.triangles[3 * f + (k + 1) % 3])));
    }

    static void Keep(Piece p, Func<int, bool> which)
    {
        var kept = Kept(p, which);
        p.triangles = kept?.triangles ?? new List<int>();
        p.looks = kept?.looks ?? new List<string>();
    }

    void Seen(KitThinned.Skins skins)
    {
        foreach (var k in skins.all)
        {
            var kept = new List<int>();
            for (int i = 0; i < k.triangles.Count; i += 3)
                if (hidden.Seen(k.vertices[k.triangles[i]], k.vertices[k.triangles[i + 1]], k.vertices[k.triangles[i + 2]])) kept.AddRange(new[] { k.triangles[i], k.triangles[i + 1], k.triangles[i + 2] });
            k.triangles.Clear();
            k.triangles.AddRange(kept);
        }
    }

    static List<KitSolid> ShutOf(KitRecipe r)
    {
        var all = new List<KitSolid>();
        foreach (var room in r.rooms)
        {
            if (!room.walled) continue;
            float high = ShutHigh;
            foreach (var s in r.storeys)
                if (Mathf.Abs(s.lo.y - room.lo.y) < 0.3f) high = Mathf.Min(high, s.hi.y - s.lo.y - 0.05f);
            Vector3 lo = room.lo + new Vector3(ShutIn, 0f, ShutIn), hi = new Vector3(room.hi.x - ShutIn, room.lo.y + high, room.hi.z - ShutIn);
            if (hi.x - lo.x >= 0.2f && hi.z - lo.z >= 0.2f) all.Add(Dark(lo, hi));
        }
        foreach (var t in r.thresholds)
        {
            if (!r.rooms.Exists(x => x.walled && x.lo.x < t.hi.x + Past && x.hi.x > t.lo.x - Past && x.lo.z < t.hi.z + 2f * Past && x.hi.z > t.lo.z - 2f * Past)) continue;
            float z = Mathf.Lerp(t.Face, t.hi.z, 0.5f);
            all.Add(Dark(new Vector3(t.lo.x - Past, t.lo.y - Past, z - 0.01f), new Vector3(t.hi.x + Past, t.hi.y + Past, z + 0.01f)));
        }
        foreach (var l in r.storeys)
            foreach (var (at, size, _) in l.windows)
            {
                var into = new Vector3((l.lo.x + l.hi.x) * 0.5f - at.x, 0f, (l.lo.z + l.hi.z) * 0.5f - at.z).normalized;
                var behind = at + into * (size * WindowDark * 1.42f);
                Vector3 lo = Vector3.Max(behind - Vector3.one * (size * WindowDark), l.lo), hi = Vector3.Min(behind + Vector3.one * (size * WindowDark), l.hi);
                if (Mathf.Min(hi.x - lo.x, Mathf.Min(hi.y - lo.y, hi.z - lo.z)) > 0.05f) all.Add(Dark(lo, hi));
            }
        return KitRows.Merged(all, 0.05f);
    }

    const float LowerBy = 0.2f, Lowest = 0.3f;

    static KitSolid UnderRoof(KitSolid s, List<(Vector3 a, Vector3 b, Vector3 c)> faces)
    {
        Vector3 lo = s.at - s.size * 0.5f, hi = s.at + s.size * 0.5f;
        for (int k = 0; k < 4; k++)
        {
            float x = k % 2 == 0 ? lo.x : hi.x, z = k < 2 ? lo.z : hi.z;
            var over = new List<float>();
            foreach (var (a, b, c) in faces)
                if (Over(x, z, a, b, c, out float y) && y > lo.y) over.Add(y);
            if (over.Count == 0) continue;
            float roof = lo.y;
            foreach (float y in over) roof = Mathf.Max(roof, y);
            while (hi.y > roof - 0.02f && hi.y - LowerBy > lo.y + Lowest) hi.y -= LowerBy;
        }
        return Dark(lo, hi);
    }

    static bool Over(float x, float z, Vector3 a, Vector3 b, Vector3 c, out float y)
    {
        float d = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
        y = 0f;
        if (Mathf.Abs(d) < 1e-7f) return false;
        float u = ((x - a.x) * (c.z - a.z) - (c.x - a.x) * (z - a.z)) / d, v = ((b.x - a.x) * (z - a.z) - (x - a.x) * (b.z - a.z)) / d;
        y = a.y + u * (b.y - a.y) + v * (c.y - a.y);
        return u >= 0f && v >= 0f && u + v <= 1f;
    }

    static KitSolid Dark(Vector3 lo, Vector3 hi) => new(SolidShape.Box, Shut, -1, (lo + hi) * 0.5f, hi - lo, Quaternion.identity, 0, 0f, BoneForm.Plain);

    static List<(Vector3 a, Vector3 b, Vector3 c, Vector3 n, string look, KitMesh.Skin from, int first)> Faced(KitMesh laid, KitSolid s)
    {
        var all = new List<(Vector3, Vector3, Vector3, Vector3, string, KitMesh.Skin, int)>();
        Lay(laid, s);
        foreach (var k in laid.skins)
            for (int i = 0; i < k.triangles.Count; i += 3) all.Add((k.vertices[k.triangles[i]], k.vertices[k.triangles[i + 1]], k.vertices[k.triangles[i + 2]], k.normals[k.triangles[i]], k.look, k, i));
        return all;
    }

    static void Lay(KitMesh laid, KitSolid s)
    {
        foreach (var k in laid.skins)
        {
            k.vertices.Clear();
            k.normals.Clear();
            k.uvs.Clear();
            k.triangles.Clear();
        }
        laid.Add(s, Vector3.zero, Quaternion.identity);
    }

    static void Copy(KitThinned.Skins into, KitSolid s)
    {
        var m = new KitMesh();
        m.Add(s, Vector3.zero, Quaternion.identity);
        foreach (var k in m.skins)
        {
            var to = into.Of(k.look);
            int first = to.vertices.Count;
            to.vertices.AddRange(k.vertices);
            to.normals.AddRange(k.normals);
            foreach (int i in k.triangles) to.triangles.Add(first + i);
        }
    }

    static void Solids(List<(Piece, KitSolid?)> pieces, List<KitSolid> boxes, KitMesh laid, List<KitSolid> solids)
    {
        foreach (var s in solids)
        {
            if (s.shape == SolidShape.Box && laid.LaidPlain(s))
            {
                boxes.Add(s);
                continue;
            }
            Lay(laid, s);
            var net = new Net();
            foreach (var k in laid.skins)
                for (int i = 0; i < k.triangles.Count; i += 3) net.Face(k, i);
            pieces.Add((net.Made(), s));
        }
    }

    static void Grown(List<(Piece, KitSolid?)> pieces, List<GrownSkin> skins, List<Vector3> doors)
    {
        var at = new Dictionary<(int, int, int), int>();
        var root = new List<int>();
        int Root(int i)
        {
            while (root[i] != i) i = root[i] = root[root[i]];
            return i;
        }
        var ids = new List<int[]>();
        foreach (var g in skins)
        {
            var own = new int[g.vertices.Count];
            for (int i = 0; i < own.Length; i++)
            {
                var key = Place(g.vertices[i]);
                if (at.TryGetValue(key, out own[i])) continue;
                at[key] = own[i] = root.Count;
                root.Add(root.Count);
            }
            for (int i = 0; i < g.triangles.Count; i += 3)
            {
                int a = Root(own[g.triangles[i]]);
                root[Root(own[g.triangles[i + 1]])] = a;
                root[Root(own[g.triangles[i + 2]])] = a;
            }
            ids.Add(own);
        }
        var nets = new Dictionary<int, Net>();
        var order = new List<Net>();
        for (int n = 0; n < skins.Count; n++)
        {
            var g = skins[n];
            for (int i = 0; i < g.triangles.Count; i += 3)
            {
                int home = Root(ids[n][g.triangles[i]]);
                if (!nets.TryGetValue(home, out var net))
                {
                    nets[home] = net = new Net();
                    order.Add(net);
                    net.Face(g.vertices, g.normals, g.uvs, g.triangles, i, g.look);
                    if (doors != null) net = nets[home] = order[^1] = new Net();
                }
                net.Face(g.vertices, g.normals, g.uvs, g.triangles, i, doors == null ? g.look : KitMesh.IndoorLook(g.look, KitMesh.FromADoor(doors, net.First == Vector3.zero ? g.vertices[g.triangles[i]] : net.First)));
            }
        }
        foreach (var net in order) pieces.Add((net.Made(), null));
    }

    static bool TooSmall(KitSolid s, KitThinning by)
    {
        float a = Mathf.Abs(s.size.x), b = Mathf.Abs(s.size.y), c = Mathf.Abs(s.size.z), most = Mathf.Max(a, Mathf.Max(b, c)), least = Mathf.Min(a, Mathf.Min(b, c));
        return most < by.least || a + b + c - most - least < by.thinnest;
    }

    bool LooksDown((Vector3 a, Vector3 b, Vector3 c) t)
    {
        var n = Vector3.Cross(t.b - t.a, t.c - t.a);
        if (n.y > -0.8f * n.magnitude) return false;
        var top = t.a.y > t.b.y ? t.a : t.b;
        if (t.c.y > top.y) top = t.c;
        return top.y - (ground?.Invoke(top) ?? 0f) < DownHigh;
    }

    Vector3 Centre => new(r.frontage * 0.5f, 0f, r.depth * 0.5f);

    Vector2Int CellOf(Vector3 at)
    {
        var off = at - Centre;
        return new Vector2(off.x, off.z).magnitude <= Mathf.Max(Apart, Centre.magnitude) ? default : new Vector2Int(Mathf.RoundToInt(off.x / Apart), Mathf.RoundToInt(off.z / Apart));
    }

    public KitThinned At(KitThinning by, KitShapes shapes)
    {
        var made = new KitThinned();
        var homes = new Dictionary<(bool, bool, Vector2Int), KitThinned.Skins>();
        KitThinned.Skins Home(Vector3 middle, float round)
        {
            bool great = round > Great, high = great && middle.y > Aloft * top;
            var cell = great ? default : CellOf(middle);
            if (homes.TryGetValue((great, high, cell), out var home)) return home;
            homes[(great, high, cell)] = home = new KitThinned.Skins();
            made.outside.Add((great ? middle : Centre + new Vector3(cell.x, 0f, cell.y) * Apart, great, high, home));
            return home;
        }
        bool down = by.from >= DownFrom;
        var boxesNow = new Dictionary<Vector2Int, List<KitSolid>>();
        foreach (var (cell, own) in boxesBy) boxesNow[cell] = new List<KitSolid>(own);
        foreach (var (p, _) in outside)
        {
            if (p.box is not { } b || p.boxOff > by.tolerance) continue;
            if (!boxesNow.TryGetValue(CellOf(b.at), out var own)) boxesNow[CellOf(b.at)] = own = new List<KitSolid>();
            own.Add(b);
        }
        foreach (var (cell, own) in boxesNow)
            foreach (var s in KitRows.Merged(own, by.tolerance * (by.rooms ? 1f : RowsMiss)))
            {
                if (TooSmall(s, by)) made.dropped++;
                else Boxed(made, Faced(laid, Snug(s)), Home(Centre + new Vector3(cell.x, 0f, cell.y) * Apart, 0f), by, down);
            }
        foreach (var (p, solid) in outside)
        {
            if (p.box != null && p.boxOff <= by.tolerance) continue;
            if (p.leaf >= 0)
            {
                if (Leafed(p, by) is { } leaf) Lay(Home(leaf.middle, leaf.round), leaf, by);
                else made.dropped++;
                continue;
            }
            if (solid is { } s && TooSmall(s, by)) made.dropped++;
            else if (!Thinner(p, by, shapes, down)) made.dropped++;
            else Lay(Home(p.middle, p.round), p, by);
        }
        foreach (var k in shut.all)
        {
            var to = made.shut.Of(k.look);
            to.vertices.AddRange(k.vertices);
            to.normals.AddRange(k.normals);
            to.triangles.AddRange(k.triangles);
        }
        if (!by.rooms) return made;
        foreach (var s in KitRows.Merged(within, by.tolerance))
            if (!TooSmall(s, by)) Boxed(made, Faced(laidIn, s), made.rooms, by, false, true);
        foreach (var (p, _) in rooms)
            if (Thinner(p, by, shapes, false)) Lay(made.rooms, p, by);
        return made;
    }

    static readonly HashSet<string> leafy = new() { CityLooks.Flame, CityLooks.FlameDeep, CityLooks.FlameGold, CityLooks.Leaf, CityLooks.LeafLight, CityLooks.LeafDeep, CityLooks.Leafage };
    public const float HalfFrom = 7f, ThirdFrom = 20f, LeafLeast = 0.18f;

    static Piece Leafed(Piece p, KitThinning by)
    {
        int of = by.from >= ThirdFrom || by.from < HalfFrom ? 3 : 2, kept = by.from < HalfFrom ? 2 : 1;
        if (p.leaf % of >= kept) return null;
        if (!p.worked)
        {
            p.worked = true;
            Tidied(p);
        }
        if (p.reach < Mathf.Min(LeafLeast, by.least)) return null;
        float grown = Mathf.Sqrt(of / (float)kept);
        return new Piece { points = Array.ConvertAll(p.points, q => p.middle + (q - p.middle) * grown), facing = p.facing, triangles = p.triangles, looks = p.looks, under = p.under, middle = p.middle, round = p.round * grown, reach = p.reach * grown, worked = true };
    }

    KitSolid Snug(KitSolid s)
    {
        if (hidden == null) return s;
        Vector3 lo = s.size * -0.5f, hi = s.size * 0.5f;
        var faces = Faced(laid, s);
        for (int f = 0; f + 1 < faces.Count; f += 2)
        {
            var (a, b, c, n, _, _, _) = faces[f];
            var other = faces[f + 1];
            if (Shown((a, b, c), true) || Shown((other.a, other.b, other.c), true)) continue;
            for (int k = 0; k < 3; k++)
            {
                var axis = s.turn * (k == 0 ? Vector3.right : k == 1 ? Vector3.up : Vector3.forward);
                float along = Vector3.Dot(axis, n);
                if (along > 0.9f) hi[k] += Mathf.Min(Joint, 0.2f * s.size[k]);
                else if (along < -0.9f) lo[k] -= Mathf.Min(Joint, 0.2f * s.size[k]);
            }
        }
        return new KitSolid(s.shape, s.look, s.part, s.at + s.turn * ((lo + hi) * 0.5f), hi - lo, s.turn, s.tris, s.course, s.bone);
    }

    void Boxed(KitThinned made, List<(Vector3 a, Vector3 b, Vector3 c, Vector3 n, string look, KitMesh.Skin from, int first)> faces, KitThinned.Skins into, KitThinning by, bool down, bool indoors = false)
    {
        float broadest = 0f;
        foreach (var t in faces) broadest = Mathf.Max(broadest, Vector3.Cross(t.b - t.a, t.c - t.a).magnitude);
        for (int f = 0; f + 1 < faces.Count; f += 2)
        {
            var (a, b, c, n, look, from, at) = faces[f];
            var other = faces[f + 1];
            float side = Mathf.Min((b - a).magnitude, Mathf.Min((c - b).magnitude, (c - a).magnitude));
            if (!by.rooms && side < Edge * by.tolerance && Vector3.Cross(b - a, c - a).magnitude < 0.5f * broadest) continue;
            bool shown = indoors || (Shown((a, b, c), true) || Shown((other.a, other.b, other.c), true)) && !(down && LooksDown((a, b, c)));
            var to = shown ? into : by.rooms && look.EndsWith(KitMesh.Indoors) ? made.rooms : null;
            if (to == null)
            {
                made.unseen += 2;
                continue;
            }
            string drawn = by.rooms ? look : KitPaintings.SeenFrom(KitMesh.Outdoors(look), by.from);
            var skin = to.Of(drawn);
            int first = skin.vertices.Count;
            if (from.Painted && KitPaintings.Of(drawn) != null)
                for (int k = 0; k < 4; k++) GrownSkin.Lay(skin.uvs, first + k, from.UvOf(k < 3 ? from.triangles[at + k] : from.triangles[other.first + (other.b == c ? 2 : 1)]));
            skin.vertices.AddRange(new[] { a, b, c, other.b == c ? other.c : other.b });
            for (int k = 0; k < 4; k++) skin.normals.Add(n);
            skin.triangles.AddRange(new[] { first, first + 1, first + 2 });
            skin.triangles.AddRange(other.b == c ? new[] { first, first + 2, first + 3 } : new[] { first, first + 3, first + 1 });
        }
    }

    bool Thinner(Piece p, KitThinning by, KitShapes shapes, bool down)
    {
        if (p.Faces == 0) return false;
        if (down) Keep(p, f => !LooksDown(p.At(f)));
        if (p.Faces == 0) return false;
        if (!p.worked)
        {
            p.worked = true;
            Tidied(p);
        }
        if (p.reach < by.least) return false;
        float thick = Roundness(p.points, p.triangles);
        if (thick < by.thinnest * 0.5f && Across(p) < by.thinnest) return false;
        bool spar = thick >= by.thinnest * 0.5f && thick < p.reach * Slender && High(p.points) > by.tall;
        if (p.points.Length <= 8 && p.Faces <= 12) return true;
        var names = new List<string>();
        var ids = new List<int>();
        foreach (string l in p.looks)
        {
            int i = names.IndexOf(l);
            if (i < 0)
            {
                i = names.Count;
                names.Add(l);
            }
            ids.Add(i);
        }
        float tolerance = spar ? 0.5f * thick : Mathf.Max(by.tolerance * 0.5f, Mathf.Min(Mathf.Max(by.tolerance, p.reach * OfItsSize), 0.95f * thick));
        if (by.overhead > 0f && FootOf(p.points) > Aloof) tolerance = Mathf.Max(tolerance, Mathf.Min(by.overhead, 0.95f * thick));
        var shape = shapes.Of(p.points, p.triangles, p.looks, p.reach, by.tolerance * 0.5f, r.type, () =>
        {
            var (whole, looked) = KitCollapse.Filled(p.points, p.triangles, ids, by.tolerance * Bridged);
            bool painted = names.Exists(l => KitPaintings.Of(KitPaintings.SeenFrom(KitMesh.Outdoors(l), by.from)) != null);
            return KitCollapse.Of(p.points, whole, painted ? looked : KitCollapse.Repainted(p.points, whole, looked, by.tolerance * Narrow), tolerance);
        });
        if (p.reach < by.squared && shape.Triangles > 12)
        {
            Squared(p);
            return true;
        }
        p.triangles = shape.triangles;
        p.looks = shape.looks.ConvertAll(i => names[i]);
        return true;
    }

    static readonly int[] cube = { 0, 2, 3, 0, 3, 1, 4, 5, 7, 4, 7, 6, 0, 1, 5, 0, 5, 4, 2, 6, 7, 2, 7, 3, 0, 4, 6, 0, 6, 2, 1, 3, 7, 1, 7, 5 };

    static void Squared(Piece p)
    {
        Vector3 lo = p.points[0], hi = lo;
        foreach (var q in p.points) (lo, hi) = (Vector3.Min(lo, q), Vector3.Max(hi, q));
        string look = p.looks[0];
        p.points = new Vector3[8];
        p.facing = new List<List<Facing>>();
        for (int i = 0; i < 8; i++)
        {
            p.points[i] = new Vector3((i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z);
            p.facing.Add(new List<Facing> { new(Vector3.up, Vector2.zero, null) });
        }
        p.triangles = new List<int>(cube);
        p.looks = new List<string>();
        for (int i = 0; i < 12; i++) p.looks.Add(look);
        p.under = null;
    }

    const float Slender = 0.03f, Aloof = 3.4f;

    static float FootOf(Vector3[] points)
    {
        float lo = float.MaxValue;
        foreach (var q in points) lo = Mathf.Min(lo, q.y);
        return lo;
    }

    static float High(Vector3[] points)
    {
        float lo = float.MaxValue, hi = float.MinValue;
        foreach (var q in points) (lo, hi) = (Mathf.Min(lo, q.y), Mathf.Max(hi, q.y));
        return hi - lo;
    }

    static float Across(Piece p)
    {
        float area = 0f;
        for (int i = 0; i < p.triangles.Count; i += 3) area += Vector3.Cross(p.points[p.triangles[i + 1]] - p.points[p.triangles[i]], p.points[p.triangles[i + 2]] - p.points[p.triangles[i]]).magnitude * 0.5f;
        return area / (Mathf.PI * p.reach);
    }

    static void Tidied(Piece p)
    {
        var number = new Dictionary<int, int>();
        var points = new List<Vector3>();
        var facing = new List<List<Facing>>();
        var triangles = new List<int>();
        foreach (int v in p.triangles)
        {
            if (!number.TryGetValue(v, out int i))
            {
                number[v] = i = points.Count;
                points.Add(p.points[v]);
                facing.Add(p.facing[v]);
            }
            triangles.Add(i);
        }
        Vector3 lo = points[0], hi = points[0];
        foreach (var q in points)
        {
            lo = Vector3.Min(lo, q);
            hi = Vector3.Max(hi, q);
        }
        (p.points, p.facing, p.triangles) = (points.ToArray(), facing, triangles);
        (p.middle, p.round, p.reach) = ((lo + hi) * 0.5f, new Vector2(hi.x - lo.x, hi.z - lo.z).magnitude * 0.5f, (hi - lo).magnitude);
    }

    static List<Vector2> Wraps(Piece p)
    {
        var by = new List<Vector2>();
        foreach (var facing in p.facing)
            for (int i = 0; i < facing.Count; i++)
                for (int k = 0; k < i; k++)
                {
                    var off = facing[i].uv - facing[k].uv;
                    if (facing[i].painted == null || facing[i].painted != facing[k].painted || off.sqrMagnitude < 0.25f || Vector3.Dot(facing[i].way, facing[k].way) < 0.9f) continue;
                    off = new Vector2(Mathf.Round(off.x), Mathf.Round(off.y));
                    if ((facing[i].uv - facing[k].uv - off).magnitude > 2e-3f || off.x != 0f && off.y != 0f) continue;
                    if (!by.Exists(o => (o - off).sqrMagnitude < 0.1f || (o + off).sqrMagnitude < 0.1f)) by.Add(off);
                }
        return by;
    }

    const float OwnWay = 0.6f;

    static Vector2 Nearest(List<Facing> facing, string painting, Vector3 way, Vector2 by, List<Vector2> wraps)
    {
        var best = by;
        float least = float.MaxValue;
        bool own = facing.Exists(f => f.painted == painting && Vector3.Dot(f.way, way) > OwnWay);
        foreach (var f in facing)
        {
            if (f.painted != painting || own && Vector3.Dot(f.way, way) <= OwnWay) continue;
            var uv = f.uv;
            foreach (var round in wraps) uv -= round * Mathf.Round(Vector2.Dot(uv - by, round) / round.sqrMagnitude);
            float off = (uv - by).sqrMagnitude + 1e-3f * (1f - Vector3.Dot(f.way, way));
            if (off < least) (best, least) = (uv, off);
        }
        return best;
    }

    static void Lay(KitThinned.Skins into, Piece p, KitThinning by)
    {
        var placed = new Dictionary<(string, int, int, Vector2), int>();
        int flat = 0;
        var wraps = Wraps(p);
        void Corner(int a, int b, int c, string look)
        {
            if (!by.rooms) look = KitPaintings.SeenFrom(KitMesh.Outdoors(look), by.from);
            var n = Vector3.Cross(p.points[b] - p.points[a], p.points[c] - p.points[a]).normalized;
            var skin = into.Of(look);
            string painting = KitPaintings.Of(look) != null ? KitMesh.Outdoors(look) : null;
            var from = Vector2.zero;
            flat--;
            for (int k = 0; k < 3; k++)
            {
                int v = k == 0 ? a : k == 1 ? b : c, best = -1;
                var facing = p.facing[v];
                float most = facing.Count == 1 ? -0.3f : 0.3f, own = -2f;
                for (int i = 0; i < facing.Count; i++)
                {
                    float d = Vector3.Dot(facing[i].way, n);
                    if (d > most) (best, most) = (i, d);
                    if (k == 0 && painting != null && facing[i].painted == painting && d > own) (from, own) = (facing[i].uv, d);
                }
                var uv = painting == null || k == 0 ? from : Nearest(facing, painting, n, from, wraps);
                var key = (look, v, best < 0 ? flat : best, uv);
                if (!placed.TryGetValue(key, out int at))
                {
                    placed[key] = at = skin.vertices.Count;
                    skin.vertices.Add(p.points[v]);
                    skin.normals.Add(best < 0 ? n : facing[best].way);
                    if (painting != null) GrownSkin.Lay(skin.uvs, at, uv);
                }
                skin.triangles.Add(at);
            }
        }
        for (int f = 0; f < p.Faces; f++)
        {
            int a = p.triangles[3 * f], b = p.triangles[3 * f + 1], c = p.triangles[3 * f + 2];
            Corner(a, b, c, p.looks[f]);
            if (p.under != null) Corner(a, c, b, p.under.TryGetValue(p.looks[f], out string back) ? back : p.looks[f]);
        }
    }

    static float Roundness(Vector3[] points, List<int> triangles)
    {
        var sides = new Dictionary<(int, int), int>();
        double volume = 0, area = 0;
        var o = points[0];
        for (int i = 0; i < triangles.Count; i += 3)
        {
            Vector3 a = points[triangles[i]] - o, b = points[triangles[i + 1]] - o, c = points[triangles[i + 2]] - o;
            volume += Vector3.Dot(a, Vector3.Cross(b, c)) / 6f;
            area += Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            for (int k = 0; k < 3; k++)
            {
                int u = triangles[i + k], v = triangles[i + (k + 1) % 3];
                var e = u < v ? (u, v) : (v, u);
                sides[e] = sides.TryGetValue(e, out int n) ? n + 1 : 1;
            }
        }
        double open = 0;
        foreach (var ((u, v), n) in sides)
            if (n == 1) open += (points[u] - points[v]).magnitude;
        return area <= 0 ? 0f : open > 1.5 * Math.Sqrt(area) ? float.MaxValue : (float)(2 * Math.Abs(volume) / area);
    }
}
