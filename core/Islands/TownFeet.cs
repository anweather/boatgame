// A body that walks a town on what it is given (chore/walked-towns' TownWalk, its body the game's feet in a town, TownStride: 0.36 m wide, 1.7 m tall, a step of 0.36 m): every triangle laid into columns 8 cm wide (a column keeps only the heights something is at, a tile only where the town has something), the ground under them, and a person sent from where they are set down over all they can come to, each start a part of its own; it says where they stood and what stopped them.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class TownFeet
{
    public const float Cell = 0.08f, Wide = 0.36f, Tall = 1.7f, Knee = 0.36f, Step = 0.36f, Steepest = 1.5f, Wades = 0.6f, Thin = 0.03f;
    public const int Side = 32, Bare = -1, Sparse = 4;
    const int GroundEvery = 4;

    public sealed class Tile
    {
        public int x, z;
        public int[] first;
        public float[] lo, hi;
        public int[] source;
        public float[] ground;
        public byte[] stood, groundStood;
        public ushort[] reached, groundReached;
        public bool clear;
    }

    readonly Dictionary<long, Tile> tiles = new();
    readonly Tile[] near;
    readonly int x0, z0, wide, deep;
    readonly List<(int x, int z)> disc = new();
    readonly Func<float, float, float> height;
    readonly float water, tall;

    static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

    static int Of(float v) => (int)Math.Floor(v / Cell);

    static int Tiled(int c) => c >> 5;

    static int Within(int cx, int cz) => (cx & (Side - 1)) * Side + (cz & (Side - 1));

    readonly struct Laid
    {
        public readonly int column, source;
        public readonly float lo, hi;

        public Laid(int column, float lo, float hi, int source)
        {
            this.column = column;
            this.lo = lo;
            this.hi = hi;
            this.source = source;
        }
    }

    public TownFeet(IReadOnlyList<(int source, List<Vector3> triangles)> drawn, IEnumerable<(Vector2 lo, Vector2 hi)> trodden, Func<float, float, float> height, float water, float tall = Tall)
    {
        this.height = height;
        this.water = water;
        this.tall = tall;
        int r = Mathf.CeilToInt(Wide * 0.5f / Cell);
        for (int x = -r; x <= r; x++)
            for (int z = -r; z <= r; z++)
                if (Mathf.Sqrt(x * x + z * z) * Cell <= Wide * 0.5f) disc.Add((x, z));
        var parts = new Dictionary<long, List<Laid>>[drawn.Count];
        Parallel.For(0, drawn.Count, i => parts[i] = Rastered(drawn[i].triangles, drawn[i].source));
        var laid = new Dictionary<long, List<List<Laid>>>();
        void Hold(long k)
        {
            if (!laid.ContainsKey(k)) laid[k] = new List<List<Laid>>();
        }
        foreach (var p in parts)
            foreach (var (k, list) in p)
            {
                Hold(k);
                laid[k].Add(list);
            }
        foreach (var (lo, hi) in trodden)
            for (int x = Tiled(Of(lo.x)); x <= Tiled(Of(hi.x)); x++)
                for (int z = Tiled(Of(lo.y)); z <= Tiled(Of(hi.y)); z++) Hold(Key(x, z));
        var keys = laid.Keys.ToArray();
        var made = new Tile[keys.Length];
        Parallel.For(0, keys.Length, i => made[i] = Settled((int)(keys[i] >> 32), (int)(uint)keys[i], laid[keys[i]]));
        for (int i = 0; i < keys.Length; i++) tiles[keys[i]] = made[i];
        if (made.Length == 0) return;
        (x0, z0) = (made.Min(t => t.x), made.Min(t => t.z));
        (wide, deep) = (made.Max(t => t.x) - x0 + 1, made.Max(t => t.z) - z0 + 1);
        near = new Tile[wide * deep];
        foreach (var t in made) near[(t.z - z0) * wide + t.x - x0] = t;
        foreach (var t in made)
        {
            t.clear = true;
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++) t.clear &= At((t.x + x) * Side, (t.z + z) * Side) is not { } by || by.lo.Length == 0;
        }
    }

    public int Tiles => tiles.Count;

    public int Spans => tiles.Values.Sum(t => t.lo.Length);

    static Dictionary<long, List<Laid>> Rastered(List<Vector3> v, int source)
    {
        var into = new Dictionary<long, List<Laid>>();
        long lastKey = long.MinValue;
        List<Laid> last = null;
        void Put(int cx, int cz, float lo, float hi)
        {
            long k = Key(Tiled(cx), Tiled(cz));
            if (k != lastKey)
            {
                if (!into.TryGetValue(k, out last)) into[k] = last = new List<Laid>();
                lastKey = k;
            }
            last.Add(new Laid(Within(cx, cz), lo, hi, source));
        }
        var a = new Vector3[10];
        var b = new Vector3[10];
        for (int t = 0; t + 2 < v.Count; t += 3)
        {
            Vector3 p = v[t], q = v[t + 1], s = v[t + 2];
            int x0 = Of(Math.Min(p.x, Math.Min(q.x, s.x))), x1 = Of(Math.Max(p.x, Math.Max(q.x, s.x))), z0 = Of(Math.Min(p.z, Math.Min(q.z, s.z))), z1 = Of(Math.Max(p.z, Math.Max(q.z, s.z)));
            if (x0 == x1 && z0 == z1)
            {
                Put(x0, z0, Math.Min(p.y, Math.Min(q.y, s.y)), Math.Max(p.y, Math.Max(q.y, s.y)));
                continue;
            }
            for (int x = x0; x <= x1; x++)
            {
                a[0] = p;
                a[1] = q;
                a[2] = s;
                int n = Cut(a, 3, b, 0, x * Cell, true);
                n = Cut(b, n, a, 0, (x + 1) * Cell, false);
                if (n < 3) continue;
                float zl = float.MaxValue, zh = float.MinValue;
                for (int i = 0; i < n; i++)
                {
                    zl = Math.Min(zl, a[i].z);
                    zh = Math.Max(zh, a[i].z);
                }
                var strip = new Vector3[10];
                Array.Copy(a, strip, n);
                int from = Of(zl), to = Of(zh);
                for (int z = from; z <= to; z++)
                {
                    int m = Cut(strip, n, b, 2, z * Cell, true);
                    m = Cut(b, m, a, 2, (z + 1) * Cell, false);
                    if (m < 3) continue;
                    float lo = float.MaxValue, hi = float.MinValue;
                    for (int i = 0; i < m; i++)
                    {
                        lo = Math.Min(lo, a[i].y);
                        hi = Math.Max(hi, a[i].y);
                    }
                    Put(x, z, lo, hi);
                }
            }
        }
        return into;
    }

    static int Cut(Vector3[] from, int n, Vector3[] to, int axis, float at, bool above)
    {
        int m = 0;
        for (int i = 0; i < n; i++)
        {
            var p = from[i];
            var q = from[(i + 1) % n];
            float dp = (axis == 0 ? p.x : p.z) - at, dq = (axis == 0 ? q.x : q.z) - at;
            if (!above)
            {
                dp = -dp;
                dq = -dq;
            }
            if (dp >= 0f) to[m++] = p;
            if (dp >= 0f != dq >= 0f) to[m++] = p + (q - p) * (dp / (dp - dq));
        }
        return m;
    }

    Tile Settled(int tx, int tz, List<List<Laid>> laid)
    {
        var t = new Tile { x = tx, z = tz, first = new int[Side * Side + 1] };
        var all = new Laid[laid.Sum(l => l.Count)];
        int at = 0;
        foreach (var l in laid)
        {
            l.CopyTo(all, at);
            at += l.Count;
        }
        Array.Sort(all, (p, q) => p.column != q.column ? p.column.CompareTo(q.column) : p.lo.CompareTo(q.lo));
        var los = new List<float>();
        var his = new List<float>();
        var sources = new List<int>();
        int i = 0;
        for (int c = 0; c < Side * Side; c++)
        {
            t.first[c] = los.Count;
            bool open = false;
            for (; i < all.Length && all[i].column == c; i++)
            {
                int k = los.Count - 1;
                if (open && all[i].lo <= his[k] + Thin && (all[i].source == sources[k] || all[i].lo <= his[k]))
                {
                    if (all[i].hi <= his[k]) continue;
                    his[k] = all[i].hi;
                    sources[k] = all[i].source;
                    continue;
                }
                los.Add(all[i].lo);
                his.Add(all[i].hi);
                sources.Add(all[i].source);
                open = true;
            }
        }
        t.first[Side * Side] = los.Count;
        t.lo = los.ToArray();
        t.hi = his.ToArray();
        t.source = sources.ToArray();
        t.stood = new byte[los.Count];
        t.reached = new ushort[los.Count];
        t.groundStood = new byte[Side * Side];
        t.groundReached = new ushort[Side * Side];
        const int posts = Side / GroundEvery + 1;
        var post = new float[posts * posts];
        for (int x = 0; x < posts; x++)
            for (int z = 0; z < posts; z++) post[x * posts + z] = height((tx * Side + x * GroundEvery) * Cell, (tz * Side + z * GroundEvery) * Cell);
        t.ground = new float[Side * Side];
        for (int x = 0; x < Side; x++)
            for (int z = 0; z < Side; z++)
            {
                float u = (x + 0.5f) / GroundEvery, w = (z + 0.5f) / GroundEvery;
                int j = (int)u, k = (int)w;
                u -= j;
                w -= k;
                t.ground[x * Side + z] = Mathf.Lerp(Mathf.Lerp(post[j * posts + k], post[(j + 1) * posts + k], u), Mathf.Lerp(post[j * posts + k + 1], post[(j + 1) * posts + k + 1], u), w);
            }
        return t;
    }

    Tile At(int cx, int cz)
    {
        int x = Tiled(cx) - x0, z = Tiled(cz) - z0;
        return x < 0 || z < 0 || x >= wide || z >= deep ? null : near[z * wide + x];
    }

    float Clear(Tile t, int c, int span, float y)
    {
        for (int k = span + 1; k < t.first[c + 1]; k++)
            if (t.lo[k] > y + Thin) return t.lo[k] - y;
            else if (t.hi[k] > y + Thin) return 0f;
        return span == Bare || t.ground[c] < y + Thin ? 99f : t.ground[c] - y;
    }

    bool Free(int cx, int cz, float y)
    {
        foreach (var (dx, dz) in disc)
        {
            var t = At(cx + dx, cz + dz);
            if (t == null) continue;
            int c = Within(cx + dx, cz + dz);
            if (t.ground[c] > y + Knee) return false;
            for (int k = t.first[c]; k < t.first[c + 1]; k++)
            {
                if (t.lo[k] >= y + tall) break;
                if (t.hi[k] > y + Knee) return false;
            }
        }
        return true;
    }

    bool Stands(Tile t, int cx, int cz, int span)
    {
        int c = Within(cx, cz);
        ref byte said = ref span == Bare ? ref t.groundStood[c] : ref t.stood[span];
        if (said != 0) return said == 1;
        float y = span == Bare ? t.ground[c] : t.hi[span];
        if (t.clear)
        {
            said = (byte)(y > water - Wades ? 1 : 2);
            return said == 1;
        }
        bool yes = y > water - Wades && (span == Bare || y > t.ground[c] - Thin);
        if (yes)
        {
            int from = span == Bare ? t.first[c] - 1 : span;
            for (int k = from + 1; yes && k < t.first[c + 1]; k++) yes = t.hi[k] <= y + 1e-3f || t.lo[k] >= y + tall;
        }
        yes = yes && Free(cx, cz, y);
        said = (byte)(yes ? 1 : 2);
        return yes;
    }

    public string Stopped(Vector3 at)
    {
        int cx = Of(at.x), cz = Of(at.z);
        foreach (var (dx, dz) in disc.OrderBy(d => d.x * d.x + d.z * d.z))
        {
            var t = At(cx + dx, cz + dz);
            if (t == null) continue;
            int c = Within(cx + dx, cz + dz);
            if (t.ground[c] > at.y + Knee) return $"ground {t.ground[c] - at.y:0.00} up";
            for (int k = t.first[c]; k < t.first[c + 1]; k++)
                if (t.lo[k] < at.y + tall && t.hi[k] > at.y + (dx == 0 && dz == 0 ? 0.001f : Knee)) return $"{t.source[k]}: {t.lo[k] - at.y:0.00} to {t.hi[k] - at.y:0.00} over, {dx} {dz} off";
        }
        return at.y <= water - Wades ? "under water" : "under the ground";
    }

    public bool waded;

    static bool Took(Tile t, int c, int span) => (span == Bare ? t.groundReached[c] : t.reached[span]) != 0;

    public ushort part;
    public int taken;

    readonly Queue<(int x, int z, int span)> open = new();

    bool Enter(Tile t, int cx, int cz, int span)
    {
        int c = Within(cx, cz);
        if (Took(t, c, span) || !Stands(t, cx, cz, span)) return false;
        if (span == Bare) t.groundReached[c] = part;
        else t.reached[span] = part;
        taken += span == Bare ? 1 : 8;
        if (span == Bare && t.ground[c] < water - Wades * 0.7f) waded = true;
        open.Enqueue((cx, cz, span));
        return true;
    }

    public bool SetDown(Vector3 at, float within, float up)
    {
        int cx = Of(at.x), cz = Of(at.z), r = Mathf.CeilToInt(within / Cell);
        for (int ring = 0; ring <= r; ring++)
            for (int x = -ring; x <= ring; x++)
                for (int z = -ring; z <= ring; z++)
                {
                    if (Math.Max(Math.Abs(x), Math.Abs(z)) != ring) continue;
                    var t = At(cx + x, cz + z);
                    if (t == null) continue;
                    int c = Within(cx + x, cz + z);
                    for (int k = t.first[c]; k < t.first[c + 1]; k++)
                        if (Math.Abs(t.hi[k] - at.y) <= up && (Took(t, c, k) || Enter(t, cx + x, cz + z, k))) return true;
                    if (Math.Abs(t.ground[c] - at.y) <= up && (Took(t, c, Bare) || Enter(t, cx + x, cz + z, Bare))) return true;
                }
        return false;
    }

    static readonly (int x, int z)[] Round = { (1, 0), (-1, 0), (0, 1), (0, -1) };

    public void Walk()
    {
        while (open.Count > 0)
        {
            var (x, z, span) = open.Dequeue();
            var here = At(x, z);
            float y = span == Bare ? here.ground[Within(x, z)] : here.hi[span];
            foreach (var (dx, dz) in Round)
            {
                var t = At(x + dx, z + dz);
                if (t == null) continue;
                int c = Within(x + dx, z + dz);
                float ground = t.ground[c];
                if (Math.Abs(ground - y) <= (span == Bare ? Cell * Steepest * 1.1f : Step)) Enter(t, x + dx, z + dz, Bare);
                for (int k = t.first[c]; k < t.first[c + 1]; k++)
                {
                    if (t.hi[k] < y - Step) continue;
                    if (t.hi[k] > y + Step) break;
                    Enter(t, x + dx, z + dz, k);
                }
            }
        }
    }

    public readonly struct Spot
    {
        public readonly Vector3 at;
        public readonly int source;
        public readonly bool stands;
        public readonly ushort part;
        public readonly float clear;

        public bool reached => part != 0;

        public Spot(Vector3 at, int source, bool stands, ushort part, float clear)
        {
            this.at = at;
            this.source = source;
            this.stands = stands;
            this.part = part;
            this.clear = clear;
        }
    }

    public IEnumerable<Spot> Spots(Vector2 lo, Vector2 hi, float from, float to)
    {
        for (int x = Of(lo.x); x <= Of(hi.x); x++)
            for (int z = Of(lo.y); z <= Of(hi.y); z++)
            {
                var t = At(x, z);
                if (t == null) continue;
                int c = Within(x, z);
                Vector3 P(float y) => new((x + 0.5f) * Cell, y, (z + 0.5f) * Cell);
                if (t.ground[c] >= from && t.ground[c] <= to) yield return new Spot(P(t.ground[c]), Bare, Stands(t, x, z, Bare), t.groundReached[c], Clear(t, c, t.first[c] - 1, t.ground[c]));
                for (int k = t.first[c]; k < t.first[c + 1]; k++)
                    if (t.hi[k] >= from && t.hi[k] <= to) yield return new Spot(P(t.hi[k]), t.source[k], Stands(t, x, z, k), t.reached[k], Clear(t, c, k, t.hi[k]));
            }
    }

    public ushort PartAt(Vector3 at) => Near(at, 0.1f, 0.03f, 0.03f).Select(s => s.part).DefaultIfEmpty((ushort)0).Max();

    public IEnumerable<Spot> Stood(float every, float from, float to)
    {
        var taken = new HashSet<(int, int, int)>();
        foreach (var t in tiles.Values)
            for (int c = 0; c < Side * Side; c++)
            {
                int x = t.x * Side + c / Side, z = t.z * Side + c % Side;
                if (x % Sparse != 0 || z % Sparse != 0) continue;
                for (int k = t.first[c] - 1; k < t.first[c + 1]; k++)
                {
                    int span = k < t.first[c] ? Bare : k;
                    float y = span == Bare ? t.ground[c] : t.hi[k];
                    if (y < from || y > to || !Stands(t, x, z, span)) continue;
                    var at = new Vector3((x + 0.5f) * Cell, y, (z + 0.5f) * Cell);
                    if (!taken.Add((Mathf.FloorToInt(at.x / every), Mathf.FloorToInt(at.z / every), span == Bare ? 0 : 1))) continue;
                    yield return new Spot(at, span == Bare ? Bare : t.source[k], true, span == Bare ? t.groundReached[c] : t.reached[k], 0f);
                }
            }
    }

    public IEnumerable<Spot> Near(Vector3 at, float within, float below, float above) =>
        Spots(new Vector2(at.x - within, at.z - within), new Vector2(at.x + within, at.z + within), at.y - below, at.y + above).Where(s => new Vector2(s.at.x - at.x, s.at.z - at.z).magnitude <= within);

    public bool Been(Vector3 at, float within = 0.35f, float up = 0.2f) => Near(at, within, up, up).Any(s => s.reached);

    public (float y, int source)? Over(Vector3 at, float from, float to)
    {
        int cx = Of(at.x), cz = Of(at.z);
        var t = At(cx, cz);
        if (t == null) return null;
        int c = Within(cx, cz);
        for (int k = t.first[c]; k < t.first[c + 1]; k++)
            if (t.lo[k] < at.y + to && t.hi[k] > at.y + from) return (Math.Max(t.lo[k], at.y + from), t.source[k]);
        return null;
    }

    public IEnumerable<(Vector3 at, int source)> Within(Vector2 lo, Vector2 hi, float from, float to)
    {
        for (int x = Of(lo.x); x <= Of(hi.x); x++)
            for (int z = Of(lo.y); z <= Of(hi.y); z++)
            {
                var t = At(x, z);
                if (t == null) continue;
                int c = Within(x, z);
                for (int k = t.first[c]; k < t.first[c + 1]; k++)
                    if (t.lo[k] < to && t.hi[k] > from) yield return (new Vector3((x + 0.5f) * Cell, Mathf.Clamp((t.lo[k] + t.hi[k]) * 0.5f, from, to), (z + 0.5f) * Cell), t.source[k]);
            }
    }

    public float Area => tiles.Values.Sum(t => t.reached.Count(r => r != 0) + t.groundReached.Count(r => r != 0)) * Cell * Cell;
}
