// The city under the sea as a body meets it (briefs 344 and 361): how far any place is from rock or a house, which way out, how the streets of water run there, which bell of air holds one, and the way to the nearest air through open water. Read from the kept file's grids in a byte a place; the game and its page ask the same sums.
using System.Collections.Generic;
using UnityEngine;

public struct DeepAir
{
    public Vector3 at;
    public float wide, high, sits;
}

public struct DeepRuns
{
    public Vector3 flow;
    public float off;
    public int line, along;
}

public sealed class DeepSolid
{
    public const float RockSaid = 40f, HomeSaid = 100f, Open = 3f, OnTheBench = 0.62f, BellRim = 1.36f;
    public const int NoAir = 255;

    public sealed class House
    {
        public DeepKind kind;
        public bool away;
        public Vector3 at, lo, low, high;
        public float yaw, cos, sin, round;
        public int nx, ny, nz;
        public sbyte[] d;
        public Vector3[] rooms = System.Array.Empty<Vector3>(), doors = System.Array.Empty<Vector3>(), ways = System.Array.Empty<Vector3>();

        public void Settled()
        {
            cos = Mathf.Cos(yaw * Mathf.Deg2Rad);
            sin = Mathf.Sin(yaw * Mathf.Deg2Rad);
            float x = Mathf.Max(Mathf.Abs(low.x), Mathf.Abs(high.x)), y = Mathf.Max(Mathf.Abs(low.y), Mathf.Abs(high.y)), z = Mathf.Max(Mathf.Abs(low.z), Mathf.Abs(high.z));
            round = Mathf.Sqrt(x * x + y * y + z * z);
        }
    }

    public Vector3 lo, airLo;
    public int nx, ny, nz, ax, ay, az;
    public float cell, fine, airCell, pace, wide;
    public sbyte[] rock;
    public byte[] far;
    public House[] homes;
    public DeepAir[] bells;
    public Vector3[][] lines;
    public float[] edge;
    public Vector3 hangs;
    public bool hanging;

    static float Between(sbyte[] d, int nx, int ny, float x, float y, float z)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y), k = Mathf.FloorToInt(z), slab = nx * ny, at = k * slab + j * nx + i;
        float u = x - i, v = y - j, w = z - k;
        float a = (d[at] * (1f - u) + d[at + 1] * u) * (1f - v) + (d[at + nx] * (1f - u) + d[at + nx + 1] * u) * v;
        at += slab;
        float b = (d[at] * (1f - u) + d[at + 1] * u) * (1f - v) + (d[at + nx] * (1f - u) + d[at + nx + 1] * u) * v;
        return a * (1f - w) + b * w;
    }

    public float Off(Vector3 p)
    {
        float x = (p.x - lo.x) / cell, y = (p.y - lo.y) / cell, z = (p.z - lo.z) / cell, d = Open;
        if (y < ny - 1) d = Between(rock, nx, ny, Mathf.Clamp(x, 0f, nx - 1.01f), Mathf.Clamp(y, 0f, ny - 1.01f), Mathf.Clamp(z, 0f, nz - 1.01f)) / RockSaid;
        for (int i = 0; i < homes.Length; i++) d = Mathf.Min(d, OffHouse(homes[i], p));
        return hanging ? Mathf.Min(d, OffTheBell(p)) : d;
    }

    float OffHouse(House h, Vector3 p)
    {
        float x = p.x - h.at.x, y = p.y - h.at.y, z = p.z - h.at.z;
        if (Mathf.Abs(x) > h.round || Mathf.Abs(z) > h.round || Mathf.Abs(y) > h.round) return Open;
        float a = (x * h.cos - z * h.sin - h.lo.x) / fine, b = (y - h.lo.y) / fine, c = (x * h.sin + z * h.cos - h.lo.z) / fine;
        if (a < 0f || b < 0f || c < 0f || a >= h.nx - 1 || b >= h.ny - 1 || c >= h.nz - 1) return Open;
        return Between(h.d, h.nx, h.ny, a, b, c) / HomeSaid;
    }

    float Rock(Vector3 p)
    {
        float y = (p.y - lo.y) / cell;
        return y >= ny - 1 ? Mathf.Max((p.y - lo.y) - (ny - 1) * cell, 0.2f) : Between(rock, nx, ny, Mathf.Clamp((p.x - lo.x) / cell, 0f, nx - 1.01f), Mathf.Clamp(y, 0f, ny - 1.01f), Mathf.Clamp((p.z - lo.z) / cell, 0f, nz - 1.01f)) / RockSaid;
    }

    public float RockAlong(Vector3 from, Vector3 way, float t, float whole)
    {
        while (t < whole)
        {
            float d = Rock(from + way * t);
            if (d < 0.05f) return t;
            t += Mathf.Max(d * 0.9f, 0.15f);
        }
        return whole;
    }

    public float HouseAlong(int i, Vector3 from, Vector3 way, float whole)
    {
        var h = homes[i];
        var to = h.at - from;
        float mid = Vector3.Dot(to, way), aside = h.round * h.round - (to - way * mid).sqrMagnitude;
        if (aside <= 0f) return whole;
        float half = Mathf.Sqrt(aside), t = Mathf.Max(mid - half, 0f), end = Mathf.Min(mid + half, whole);
        while (t < end)
        {
            float d = OffHouse(h, from + way * t);
            if (d < 0.05f) return t;
            t += Mathf.Clamp(d * 0.9f, 0.12f, 0.6f);
        }
        return whole;
    }

    float OffTheBell(Vector3 p)
    {
        float x = p.x - hangs.x, y = p.y - hangs.y, z = p.z - hangs.z, r = Mathf.Sqrt(x * x + z * z);
        if (r > 6f || y < -5f || y > 8f) return Open;
        if (y < 0f) return Mathf.Sqrt(y * y + (r - BellRim) * (r - BellRim)) - 0.06f;
        return Mathf.Max(Mathf.Abs(Mathf.Max((r - BellRim + 0.17f * Mathf.Min(y, 2f)) * 0.98f, y - 2.45f)) - 0.06f, -y);
    }

    public Vector3 Out(Vector3 p)
    {
        const float e = 0.12f;
        var g = new Vector3(Off(new Vector3(p.x + e, p.y, p.z)) - Off(new Vector3(p.x - e, p.y, p.z)), Off(new Vector3(p.x, p.y + e, p.z)) - Off(new Vector3(p.x, p.y - e, p.z)), Off(new Vector3(p.x, p.y, p.z + e)) - Off(new Vector3(p.x, p.y, p.z - e)));
        float m = Mathf.Sqrt(g.x * g.x + g.y * g.y + g.z * g.z);
        return m > 0f ? g / m : g;
    }

    public bool Clear(Vector3 a, Vector3 b, float room)
    {
        float m = Vector3.Distance(a, b);
        for (float s = 0f; s <= m; s += 0.2f)
            if (Off(a + (b - a) * (s / Mathf.Max(m, 1e-6f))) < room) return false;
        return true;
    }

    public DeepRuns Runs(Vector3 p)
    {
        var told = new DeepRuns { off = 1e9f, line = -1 };
        var way = Vector3.zero;
        for (int n = 0; n < lines.Length; n++)
            for (int i = 0; i + 1 < lines[n].Length; i++)
            {
                float d = Vector3.Distance(p, lines[n][i]);
                if (d >= told.off) continue;
                var on = lines[n][i + 1] - lines[n][i];
                way = on / Mathf.Max(Vector3.Distance(Vector3.zero, on), 1e-6f) + (lines[n][i] - p) * 0.12f;
                told = new DeepRuns { off = d, line = n, along = i };
            }
        told.flow = way * (pace * Mathf.Clamp01(1f - (told.off - wide * 0.5f) / wide));
        return told;
    }

    static float Pushes(float past)
    {
        float t = Mathf.Clamp01(past / 9f);
        return 3.4f * t * Mathf.Sqrt(t);
    }

    public Vector3 TurnsBack(Vector3 p)
    {
        float brink = edge[Mathf.Clamp(Mathf.RoundToInt(p.x - lo.x), 0, edge.Length - 1)];
        return new Vector3(Pushes(-104f - p.x) - Pushes(p.x - 108f), Pushes(-57f - p.y), Pushes(-70f - p.z) - Pushes(p.z - Mathf.Max(brink, 30f) - 24f));
    }

    public bool AirAt(Vector3 p, out DeepAir air)
    {
        for (int i = 0; i < bells.Length; i++)
        {
            air = bells[i];
            if (p.y > air.at.y - 0.02f && p.y < air.at.y + air.high && Level(p, air.at) < air.wide + (air.sits == OnTheBench ? 0.3f : 0f)) return true;
        }
        air = default;
        return false;
    }

    static float Level(Vector3 a, Vector3 b) => Mathf.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z));

    public bool Indoors(Vector3 p)
    {
        for (int i = 0; i < homes.Length; i++)
        {
            var h = homes[i];
            if (h.kind == DeepKind.Stall || h.kind == DeepKind.Bell) continue;
            for (int r = 0; r < h.rooms.Length; r++)
                if (Vector3.Distance(h.rooms[r], p) < 1.9f) return true;
        }
        return false;
    }

    public int FarFromAir(int x, int y, int z) => x < 0 || y < 0 || z < 0 || x >= ax || y >= ay || z >= az ? NoAir : far[(z * ay + y) * ax + x];

    Vector3 Box(int x, int y, int z) => airLo + new Vector3(x + 0.5f, y + 0.5f, z + 0.5f) * airCell;

    int BoxOf(float v, float from) => Mathf.RoundToInt((v - from) / airCell - 0.5f);

    struct At { public int x, y, z; public bool there; }

    At Near(Vector3 p, int reach, float room)
    {
        var best = new At();
        float least = NoAir;
        int half = (reach - 1) / 2;
        for (int c = 0; c < reach * reach * reach; c++)
        {
            int x = BoxOf(p.x, airLo.x) + c % reach - half, y = BoxOf(p.y, airLo.y) + c / reach % reach - half, z = BoxOf(p.z, airLo.z) + c / reach / reach - half, away = FarFromAir(x, y, z);
            if (away >= NoAir) continue;
            float whole = away + 1.2f * Vector3.Distance(Box(x, y, z), p);
            if (whole >= least || !Clear(p, Box(x, y, z), room)) continue;
            least = whole;
            best = new At { x = x, y = y, z = z, there = true };
        }
        return best;
    }

    At First(Vector3 p)
    {
        var q = Near(p, 3, 0.25f);
        if (!q.there) q = Near(p, 3, 0.12f);
        if (!q.there) q = Near(p, 5, 0.25f);
        if (!q.there) q = Near(p, 3, 0.02f);
        if (!q.there) q = Near(p, 5, 0.02f);
        return q.there ? q : Near(p, 5, -9f);
    }

    At Nearer(At q, float room)
    {
        var next = new At();
        int least = FarFromAir(q.x, q.y, q.z);
        for (int c = 0; c < 27; c++)
        {
            int x = q.x + c % 3 - 1, y = q.y + c / 3 % 3 - 1, z = q.z + c / 9 - 1, away = FarFromAir(x, y, z);
            if (away >= least || !Clear(Box(q.x, q.y, q.z), Box(x, y, z), room)) continue;
            least = away;
            next = new At { x = x, y = y, z = z, there = true };
        }
        return next;
    }

    public List<Vector3> ToAir(Vector3 p, out bool bell)
    {
        var path = new List<Vector3>();
        if (!Near(p, 3, 0.25f).there) path = WayOut(p);
        var q = First(path.Count > 0 ? path[path.Count - 1] : p);
        for (int k = 0; q.there && k < 200; k++)
        {
            path.Add(Box(q.x, q.y, q.z));
            if (FarFromAir(q.x, q.y, q.z) <= 5) break;
            var next = Nearer(q, 0.28f);
            if (!next.there) next = Nearer(q, 0.1f);
            if (!next.there) next = Nearer(q, 0.02f);
            q = next;
        }
        bell = IntoTheBell(path, p);
        return path;
    }

    bool IntoTheBell(List<Vector3> path, Vector3 p)
    {
        var end = path.Count > 0 ? path[path.Count - 1] : p;
        var bell = bells[0];
        for (int i = 1; i < bells.Length; i++)
            if (Vector3.Distance(bells[i].at, end) < Vector3.Distance(bell.at, end)) bell = bells[i];
        Vector3 under = new(bell.at.x, bell.at.y - 1.5f, bell.at.z), sits = new(bell.at.x, bell.at.y + bell.sits, bell.at.z);
        while (path.Count > 1 && Level(path[path.Count - 1], bell.at) < bell.wide + 0.4f && path[path.Count - 1].y > bell.at.y - 1.2f && path[path.Count - 1].y < bell.at.y + 4f && Level(path[path.Count - 2], bell.at) < 6f && Clear(path[path.Count - 2], under, 0.2f)) path.RemoveAt(path.Count - 1);
        if (Vector3.Distance(bell.at, end) >= 6f)
        {
            path.Add(new Vector3(end.x, DeepSwim.Float, end.z));
            return false;
        }
        path.Add(under);
        path.Add(sits);
        return true;
    }

    const float Finely = 0.32f;
    const int Reaches = 50, Named = 128;

    static int NameOf(int x, int y, int z) => ((x + 64) * Named + y + 64) * Named + z + 64;

    static Vector3 Placed(Vector3 p, int name) => p + new Vector3(name / Named / Named - 64, name / Named % Named - 64, name % Named - 64) * Finely;

    bool Leads(Vector3 at)
    {
        int x = BoxOf(at.x, airLo.x), y = BoxOf(at.y, airLo.y), z = BoxOf(at.z, airLo.z);
        return FarFromAir(x, y, z) < NoAir && Clear(at, Box(x, y, z), 0.15f);
    }

    List<Vector3> WayOut(Vector3 p)
    {
        var from = new Dictionary<int, int>();
        var ring = new List<int> { NameOf(0, 0, 0) };
        from[ring[0]] = -1;
        int last = -1;
        while (ring.Count > 0 && last < 0)
        {
            var next = new List<int>();
            for (int i = 0; i < ring.Count && last < 0; i++)
            {
                if (Leads(Placed(p, ring[i]))) last = ring[i];
                else Spread(p, ring[i], from, next);
            }
            ring = next;
        }
        var all = new List<Vector3>();
        for (int o = last; o >= 0; o = from[o]) all.Insert(0, Placed(p, o));
        return all.Count == 0 ? new List<Vector3> { p } : Straightened(all);
    }

    void Spread(Vector3 p, int o, Dictionary<int, int> from, List<int> next)
    {
        int x = o / Named / Named - 64, y = o / Named % Named - 64, z = o % Named - 64;
        for (int c = 0; c < 6; c++)
        {
            int by = (c & 1) == 1 ? 1 : -1, i = x + (c >> 1 == 0 ? by : 0), j = y + (c >> 1 == 1 ? by : 0), k = z + (c >> 1 == 2 ? by : 0), name = NameOf(i, j, k);
            if (Mathf.Abs(i) > Reaches || Mathf.Abs(j) > Reaches || Mathf.Abs(k) > Reaches || from.ContainsKey(name) || Off(Placed(p, name)) < 0.2f) continue;
            from[name] = o;
            next.Add(name);
        }
    }

    List<Vector3> Straightened(List<Vector3> all)
    {
        var kept = new List<Vector3>();
        for (int i = 0; i < all.Count - 1;)
        {
            int k = all.Count - 1;
            while (k > i + 1 && !Clear(all[i], all[k], 0.15f)) k--;
            kept.Add(all[k]);
            i = k;
        }
        return kept.Count > 0 ? kept : all;
    }
}
