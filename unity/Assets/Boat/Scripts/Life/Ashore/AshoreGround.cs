using System.Collections.Generic;
using UnityEngine;

// What the animals are told of an island (#246): its ground as raised, its broken cliffs' new top, its trunks, rocks and houses, its fresh water, its landing, its lee, and the easiest way a goat finds from one place to another. Places are from the island's middle. Slow to make: a worker's.
public sealed class AshoreGround
{
    public const float RouteCell = 5f, SolidCell = 6f, WaterCell = 6f, Steepest = 0.95f;

    public readonly PlantedIsland planted;
    public readonly IMadeGround made;
    public readonly float[] heights;
    public readonly int n, seed;
    public readonly float step, half, radius;
    public readonly string biome;
    public readonly List<PlantedPiece> tall;
    readonly IBrokenRock rock;
    public readonly List<Vector2> fresh = new();
    public readonly Vector2 landing, view, lee;
    readonly Dictionary<long, List<Vector3>> solids = new();

    public AshoreGround(PlantedIsland planted, IMadeGround made, float[] heights, int n, float step, float half, float radius, List<PlantedPiece> tall, List<Vector3> solid, IBrokenRock rock = null)
    {
        this.planted = planted;
        this.made = made;
        this.heights = heights;
        this.n = n;
        this.step = step;
        this.half = half;
        this.radius = radius;
        this.tall = tall;
        this.rock = rock;
        biome = planted.biome;
        seed = unchecked(planted.seed * 13 + 2461);
        lee = -planted.weatherFrom.normalized;
        foreach (var s in solid) Block(new Vector2(s.x, s.y), s.z);
        foreach (var b in planted.built) Block(b.at, b.reach);
        foreach (var t in tall) Block(t.Local, Mathf.Max(t.stem, 0.25f));
        landing = planted.landing ?? (planted.trodden.Count > 0 ? planted.trodden[0][0] : planted.rounds.Count > 0 ? planted.rounds[0].at : Shore(Vector2.up));
        view = planted.view ?? Vector2.zero;
        int across = Mathf.CeilToInt(half * 2f / WaterCell);
        for (int j = 0; j < across; j++)
            for (int i = 0; i < across; i++)
            {
                var p = new Vector2(-half + (i + 0.5f) * WaterCell, -half + (j + 0.5f) * WaterCell);
                if (Height(p) > 0.25f && Water(p)) fresh.Add(p);
            }
        fresh.Sort((a, b) =>
        {
            int near = (a - landing).sqrMagnitude.CompareTo((b - landing).sqrMagnitude);
            return near != 0 ? near : a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y);
        });
    }

    static long Key(int i, int j) => ((long)i << 32) ^ (uint)j;

    void Block(Vector2 p, float r)
    {
        long key = Key(Mathf.FloorToInt(p.x / SolidCell), Mathf.FloorToInt(p.y / SolidCell));
        if (!solids.TryGetValue(key, out var list)) solids[key] = list = new List<Vector3>();
        list.Add(new Vector3(p.x, p.y, r));
    }

    public float Clear(Vector2 p)
    {
        float best = SolidCell;
        int i = Mathf.FloorToInt(p.x / SolidCell), j = Mathf.FloorToInt(p.y / SolidCell);
        for (int y = j - 1; y <= j + 1; y++)
            for (int x = i - 1; x <= i + 1; x++)
                if (solids.TryGetValue(Key(x, y), out var list))
                    foreach (var s in list) best = Mathf.Min(best, (new Vector2(s.x, s.y) - p).magnitude - s.z);
        return best;
    }

    public float Height(Vector2 p)
    {
        float high = BeachPlants.GroundAt(heights, n, step, half, p);
        return rock != null && rock.Changed(p.x, p.y) ? high + rock.TopAt(p.x, p.y) - rock.Drawn(p.x, p.y) : high;
    }

    public Vector2 Rise(Vector2 p, float over = 1f) =>
        new Vector2(Height(p + new Vector2(over, 0f)) - Height(p - new Vector2(over, 0f)), Height(p + new Vector2(0f, over)) - Height(p - new Vector2(0f, over))) / (2f * over);

    public float Slope(Vector2 p) => Rise(p, 1.5f).magnitude;

    public Vector3 Up(Vector2 p)
    {
        var r = Rise(p, 0.6f);
        return new Vector3(-r.x, 1f, -r.y).normalized;
    }

    public bool Water(Vector2 p) => MadeLooks.Water(made.GroundAt(p)) || MadeLooks.Water(made.UnderAt(p, out _));

    public bool Stands(Vector2 p, float room, float steepest) => Height(p) > 0.45f && Slope(p) < steepest && Clear(p) > room && !Water(p);

    public bool Sand(Vector2 p) => made.GroundAt(p) == MadeLook.Beach;

    public float ToSea(Vector2 p, Vector2 way, float furthest, float below = 0f)
    {
        for (float d = 0f; d < furthest; d += 1f)
            if (Height(p + way * d) < below) return d;
        return furthest;
    }

    public Vector2 Seaward(Vector2 p)
    {
        Vector2 best = p.sqrMagnitude > 1f ? p.normalized : Vector2.up;
        float nearest = float.MaxValue;
        for (int k = 0; k < 24; k++)
        {
            float a = k * Mathf.PI / 12f;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            float d = ToSea(p, way, 90f, -0.6f);
            if (d >= nearest) continue;
            nearest = d;
            best = way;
        }
        return best;
    }

    public Vector2 Shore(Vector2 way)
    {
        way = way.normalized;
        for (float d = half * 0.98f; d > 2f; d -= 1f)
            if (Height(way * d) > 0.7f) return way * d;
        return Vector2.zero;
    }

    public bool Best(int salt, Vector2 about, float from, float to, System.Func<Vector2, float> score, out Vector2 best, int tries = 420)
    {
        best = about;
        float most = 0f;
        for (int k = 0; k < tries; k++)
        {
            float a = (k + Seeded.Unit(seed, salt, 1)) * 2.39996f, r = Mathf.Sqrt(Mathf.Lerp(from * from, to * to, (k + 0.5f) / tries));
            var p = about + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            if (Mathf.Abs(p.x) > half * 0.97f || Mathf.Abs(p.y) > half * 0.97f) continue;
            float s = score(p);
            if (s <= most) continue;
            most = s;
            best = p;
        }
        return most > 0f;
    }

    public List<Vector2> Easiest(Vector2 from, Vector2 to)
    {
        int wide = Mathf.CeilToInt(half * 2f / RouteCell);
        int Of(Vector2 p) => Mathf.Clamp(Mathf.FloorToInt((p.y + half) / RouteCell), 0, wide - 1) * wide + Mathf.Clamp(Mathf.FloorToInt((p.x + half) / RouteCell), 0, wide - 1);
        Vector2 At(int c) => new(-half + (c % wide + 0.5f) * RouteCell, -half + (c / wide + 0.5f) * RouteCell);
        int start = Of(from), goal = Of(to);
        var cost = new float[wide * wide];
        var before = new int[wide * wide];
        var ground = new float[wide * wide];
        System.Array.Fill(cost, float.MaxValue);
        System.Array.Fill(before, -1);
        System.Array.Fill(ground, float.NaN);
        float High(int c)
        {
            if (float.IsNaN(ground[c])) ground[c] = Height(At(c)) > 0.4f && !Water(At(c)) && Clear(At(c)) > 0.3f ? Height(At(c)) : float.NegativeInfinity;
            return ground[c];
        }
        var open = new SortedSet<(float, int)>();
        cost[start] = 0f;
        open.Add((0f, start));
        while (open.Count > 0)
        {
            var first = open.Min;
            open.Remove(first);
            int c = first.Item2;
            if (c == goal) break;
            for (int k = 0; k < 8; k++)
            {
                int dx = k < 3 ? -1 : k < 5 ? 0 : 1, dy = k is 0 or 3 or 5 ? -1 : k is 1 or 6 ? 0 : 1, x = c % wide + dx, y = c / wide + dy;
                if (x < 0 || y < 0 || x >= wide || y >= wide) continue;
                int d = y * wide + x;
                if (d != goal && float.IsNegativeInfinity(High(d))) continue;
                float run = RouteCell * (dx != 0 && dy != 0 ? 1.41421f : 1f), rise = Mathf.Abs((d == goal ? Height(to) : High(d)) - (c == start ? Height(from) : High(c))) / run;
                if (rise > Steepest) continue;
                float next = cost[c] + run * (1f + rise * rise * 45f);
                if (next >= cost[d]) continue;
                if (cost[d] < float.MaxValue) open.Remove((cost[d], d));
                cost[d] = next;
                before[d] = c;
                open.Add((next, d));
            }
        }
        if (goal != start && before[goal] < 0) return null;
        var line = new List<Vector2> { to };
        for (int c = before[goal]; c >= 0 && c != start; c = before[c]) line.Add(At(c));
        line.Add(from);
        line.Reverse();
        return line;
    }
}
