using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// One floor of a hull laid out (docs/design/studies/city-from-ground/quarters/hulks/inside/): the floor's edge as the ship's own sides give it, what stands on it as boxes set against a side or standing free, the way in, the ladder's foot and head and the floor before each thing left clear for a body as broad as the game's, and the walk by which every one of them is reached from the door. A thing is tried where it is wanted, then farther and farther along the sides, and taken only where it fits, hides no doorway and stands before no window lower than itself (sill, where a room says its windows) and leaves everything still reached; what a hull cannot hold is kept in left, which the tests hold empty.
public sealed class HulkThing
{
    public readonly string name;
    public readonly float wide, deep, high;
    public readonly Action<HulkCraft> draw;

    public HulkThing(string name, float wide, float deep, float high, Action<HulkCraft> draw)
    {
        this.name = name;
        this.wide = wide;
        this.deep = deep;
        this.high = high;
        this.draw = draw;
    }
}

public readonly struct HulkSpot
{
    public readonly HulkThing thing;
    public readonly Vector2 at;
    public readonly float turn;

    public HulkSpot(HulkThing thing, Vector2 at, float turn)
    {
        this.thing = thing;
        this.at = at;
        this.turn = turn;
    }

    public Vector2 In => new(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));
    public Vector2 Along => new(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));

    public Vector2 On(float x, float z) => at + Along * x + In * z;
}

public sealed class HulkRoom
{
    public const float Cell = 0.1f, Before = 0.34f;

    readonly struct Kept
    {
        public readonly Vector2 middle, along;
        public readonly float half, deep;

        public Kept(Vector2 middle, Vector2 along, float half, float deep)
        {
            this.middle = middle;
            this.along = along;
            this.half = half;
            this.deep = deep;
        }

        Vector2 Across => new(-along.y, along.x);

        public float Off(Vector2 p)
        {
            var d = p - middle;
            float x = Mathf.Abs(Vector2.Dot(d, along)) - half, z = Mathf.Abs(Vector2.Dot(d, Across)) - deep;
            return new Vector2(Mathf.Max(0f, x), Mathf.Max(0f, z)).magnitude + Mathf.Min(0f, Mathf.Max(x, z));
        }

        float Reach(Vector2 way) => half * Mathf.Abs(Vector2.Dot(along, way)) + deep * Mathf.Abs(Vector2.Dot(Across, way));

        public bool Meets(Kept o, float gap)
        {
            var d = o.middle - middle;
            foreach (var way in new[] { along, Across, o.along, o.Across })
                if (Mathf.Abs(Vector2.Dot(d, way)) > Reach(way) + o.Reach(way) + gap) return false;
            return true;
        }
    }

    public readonly string name;
    public readonly List<Vector2> edge;
    public readonly float floor, high, body;
    public Func<Vector2, float> roof, sill;
    public bool walled;
    public readonly List<HulkSpot> placed = new();
    public readonly List<string> left = new();
    public readonly List<(string what, Vector2 at)> uses = new();
    readonly List<Kept> kept = new(), aisles = new(), barred = new();
    public KitRoom? entry;
    readonly Vector2 from, corner;
    readonly int across, along;

    public HulkRoom(string name, IEnumerable<Vector2> edge, float floor, float high, Vector2 from, float body = KitRecipe.Body)
    {
        this.name = name;
        this.edge = edge.ToList();
        this.floor = floor;
        this.high = high;
        this.from = from;
        this.body = body;
        float turned = 0f;
        for (int i = 0; i < this.edge.Count; i++)
        {
            Vector2 a = this.edge[i], b = this.edge[(i + 1) % this.edge.Count];
            turned += a.x * b.y - b.x * a.y;
        }
        if (turned < 0f) this.edge.Reverse();
        corner = new Vector2(this.edge.Min(p => p.x), this.edge.Min(p => p.y));
        across = Mathf.CeilToInt((this.edge.Max(p => p.x) - corner.x) / Cell);
        along = Mathf.CeilToInt((this.edge.Max(p => p.y) - corner.y) / Cell);
    }

    public Vector2 Middle => new(edge.Average(p => p.x), edge.Average(p => p.y));

    public float Inside(Vector2 p)
    {
        float least = float.MaxValue;
        for (int i = 0; i < edge.Count; i++)
        {
            Vector2 a = edge[i], d = edge[(i + 1) % edge.Count] - a;
            if (d.sqrMagnitude < 1e-6f) continue;
            d = d.normalized;
            least = Mathf.Min(least, d.x * (p.y - a.y) - d.y * (p.x - a.x));
        }
        return least;
    }

    public void Keep(Vector2 middle, Vector2 way, float half, float deep) => kept.Add(new Kept(middle, way.normalized, half, deep));

    public void Leave(Vector2 middle, Vector2 way, float half, float deep) => aisles.Add(new Kept(middle, way.normalized, half, deep));

    public void Bar(Vector2 middle, Vector2 way, float half, float deep) => barred.Add(new Kept(middle, way.normalized, half, deep));

    public void Doorway(float x, float plane, float wide)
    {
        float front = plane + KitRecipe.Body + 0.1f * wide, clear = plane + KitRecipe.Body + 1.04f * wide;
        barred.Add(new Kept(new Vector2(x, clear * 0.5f + plane * 0.5f), Vector2.right, wide * 0.5f + 0.42f, (clear - plane) * 0.5f));
        entry = new KitRoom(new Vector3(x - 0.34f, floor, front), new Vector3(x + 0.34f, floor + KitRecipe.HeadRoom + 0.02f, clear + 0.4f), true);
    }

    public void Use(string what, Vector2 at) => uses.Add((what, at));

    Vector2 At(int i, int j) => corner + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell);

    float RoomRound(Vector2 p) => Mathf.Min(Mathf.Min(Over(p + Vector2.right * 0.42f), Over(p - Vector2.right * 0.42f)), Mathf.Min(Over(p + Vector2.up * 0.42f), Over(p - Vector2.up * 0.42f)));

    float Over(Vector2 p) => roof == null ? high : roof(p);

    public bool Free(Vector2 p, float room) => Inside(p) >= room && kept.All(k => k.Off(p) >= room) && Over(p) > 1.55f;

    public bool[,] Walked()
    {
        var free = new bool[across, along];
        for (int i = 0; i < across; i++)
            for (int j = 0; j < along; j++) free[i, j] = Free(At(i, j), body);
        var seen = new bool[across, along];
        var todo = new Queue<(int, int)>();
        for (int i = 0; i < across; i++)
            for (int j = 0; j < along; j++)
                if (free[i, j] && Vector2.Distance(At(i, j), from) < 0.3f)
                {
                    seen[i, j] = true;
                    todo.Enqueue((i, j));
                }
        while (todo.Count > 0)
        {
            var (i, j) = todo.Dequeue();
            foreach (var (a, b) in new[] { (i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1) })
            {
                if (a < 0 || b < 0 || a >= across || b >= along || seen[a, b] || !free[a, b]) continue;
                seen[a, b] = true;
                todo.Enqueue((a, b));
            }
        }
        return seen;
    }

    bool Got(bool[,] seen, Vector2 p, float within = 0.3f)
    {
        for (int i = Mathf.Max(0, (int)((p.x - corner.x - within) / Cell)); i < Mathf.Min(across, (int)((p.x - corner.x + within) / Cell) + 2); i++)
            for (int j = Mathf.Max(0, (int)((p.y - corner.y - within) / Cell)); j < Mathf.Min(along, (int)((p.y - corner.y + within) / Cell) + 2); j++)
                if (seen[i, j] && Vector2.Distance(At(i, j), p) <= within) return true;
        return false;
    }

    public bool Hides(Vector2 p, float over) => placed.Any(q => floor + q.thing.high > over && Mathf.Abs(Vector2.Dot(p - q.On(0f, q.thing.deep * 0.5f), q.Along)) < q.thing.wide * 0.5f + 0.2f && Mathf.Abs(Vector2.Dot(p - q.On(0f, q.thing.deep * 0.5f), q.In)) < q.thing.deep * 0.5f + 0.45f);

    public IEnumerable<string> Unreached()
    {
        var seen = Walked();
        return uses.Where(u => !Got(seen, u.at)).Select(u => u.what);
    }

    bool Taken(HulkThing t, Vector2 at, float turn, bool reached)
    {
        var spot = new HulkSpot(t, at, turn);
        foreach (float x in new[] { -0.5f, 0f, 0.5f })
            foreach (float z in new[] { 0f, 1f })
                if (Inside(spot.On(x * t.wide, z * t.deep)) < -0.015f || Over(spot.On(x * t.wide, z * t.deep)) < t.high) return false;
        if (sill != null)
            for (float x = -0.5f; x <= 0.5f; x += 0.125f)
                if (sill(spot.On(x * t.wide, 0f)) < t.high) return false;
        var box = new Kept(spot.On(0f, t.deep * 0.5f), spot.Along, t.wide * 0.5f, t.deep * 0.5f);
        if (kept.Any(k => k.Meets(box, 0.03f)) || aisles.Any(k => k.Meets(box, 0f))) return false;
        kept.Add(box);
        var use = spot.On(0f, t.deep + Before);
        uses.Add((t.name, use));
        var seen = Walked();
        if (uses.Take(reached ? uses.Count : uses.Count - 1).All(u => Got(seen, u.at)))
        {
            if (!reached) uses.RemoveAt(uses.Count - 1);
            placed.Add(spot);
            return true;
        }
        kept.RemoveAt(kept.Count - 1);
        uses.RemoveAt(uses.Count - 1);
        return false;
    }

    public bool Put(HulkThing t, Vector2 wanted, bool reached = true, bool must = true)
    {
        var tries = new List<(float off, Vector2 at, float turn)>();
        for (int i = 0; i < edge.Count; i++)
        {
            Vector2 a = edge[i], b = edge[(i + 1) % edge.Count], d = b - a;
            float long_ = d.magnitude;
            if (long_ < 0.05f) continue;
            d /= long_;
            var into = new Vector2(-d.y, d.x);
            float turn = Mathf.Atan2(into.x, into.y) * Mathf.Rad2Deg;
            for (float s = 0f; s <= long_; s += 0.14f)
                foreach (float off in roof == null || walled && Over(a + d * s + into * 0.3f) >= t.high ? new[] { 0.01f, 0.1f, 0.22f } : new[] { 0.01f, 0.1f, 0.22f, 0.4f, 0.6f, 0.8f, 1f }) tries.Add((Vector2.Distance(a + d * s, wanted) + 2f * off, a + d * s + into * off, turn));
        }
        foreach (var (_, at, turn) in tries.OrderBy(q => q.off))
            if (Taken(t, at, turn, reached)) return true;
        if (must) left.Add($"{name}: {t.name}");
        return false;
    }

    public bool Stand(HulkThing t, Vector2 at, float turn, bool must = true)
    {
        var tries = new List<Vector2>();
        for (int i = -9; i <= 9; i++)
            for (int j = -9; j <= 9; j++) tries.Add(at + new Vector2(i, j) * 0.16f);
        foreach (var p in tries.OrderBy(p => (p - at).sqrMagnitude))
            foreach (float more in new[] { 0f, 90f })
            {
                var spot = new HulkSpot(t, p, turn + more);
                if (Taken(t, spot.On(0f, -t.deep * 0.5f), turn + more, true)) return true;
            }
        if (must) left.Add($"{name}: {t.name}");
        return false;
    }

    public List<KitRoom> Clear(float head, int most = 3)
    {
        var seen = new bool[across, along];
        for (int i = 0; i < across; i++)
            for (int j = 0; j < along; j++) seen[i, j] = Inside(At(i, j)) >= 0.32f && Free(At(i, j), walled ? 0.42f : 0.14f) && barred.All(k => k.Off(At(i, j)) >= 0f) && Over(At(i, j)) >= head && (!walled || RoomRound(At(i, j)) >= head);
        var found = new List<KitRoom>();
        for (int n = 0; n < most; n++)
        {
            var tall = new int[across];
            int best = 0;
            (int i0, int i1, int j0, int j1) at = default;
            for (int j = 0; j < along; j++)
                for (int i = 0; i < across; i++)
                {
                    tall[i] = seen[i, j] ? tall[i] + 1 : 0;
                    int low = int.MaxValue;
                    for (int k = i; k >= 0 && tall[k] > 0; k--)
                    {
                        low = Mathf.Min(low, tall[k]);
                        int size = low * (i - k + 1);
                        if (low < 7 || i - k + 1 < 7 || size <= best) continue;
                        best = size;
                        at = (k, i, j - low + 1, j);
                    }
                }
            if (best < 60) break;
            Vector2 lo = corner + new Vector2(at.i0, at.j0) * Cell, hi = corner + new Vector2(at.i1 + 1, at.j1 + 1) * Cell;
            found.Add(new KitRoom(new Vector3(lo.x, floor, lo.y), new Vector3(hi.x, floor + head, hi.y), true));
            for (int i = at.i0; i <= at.i1; i++)
                for (int j = at.j0; j <= at.j1; j++) seen[i, j] = false;
        }
        return found;
    }
}
