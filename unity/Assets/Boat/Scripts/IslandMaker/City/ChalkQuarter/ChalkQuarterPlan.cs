using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The chalk quarter's plan as plain data and the questions asked of it: its ways, squares and greens, its buildings with the way each opens on, its bank with the gates and towers on it; what the ground under it becomes (Worked: ways and squares graded, floors cut and filled, the bank thrown up and its ditch dug), what a place is paved or trodden with (Surface), whether a tree may stand there (Free). Everything near a point is kept in cells, so the ground can be asked a million times.
public sealed class ChalkQuarterPlan
{
    public readonly struct House
    {
        public readonly SettlementBuilding building;
        public readonly string way;
        public readonly int people;

        public House(SettlementBuilding building, string way, int people)
        {
            this.building = building;
            this.way = way;
            this.people = people;
        }
    }

    public const float BankHalf = 2.2f, BankHigh = 1.7f, DitchOff = 5.4f, DitchHalf = 2.3f, DitchDeep = 1.5f, FloorOver = 0.14f;

    public readonly List<ChalkWay> ways = new();
    public readonly List<ChalkSquare> squares = new(), greens = new();
    public readonly List<House> buildings = new();
    public readonly List<Vector2> towers = new();
    public Vector2[] bank = Array.Empty<Vector2>();

    public ChalkWay Way(string name) => ways.Find(w => w.name == name) ?? throw new KeyNotFoundException($"the chalk quarter has no way {name}");

    public ChalkSquare Square(string name) => squares.Concat(greens).FirstOrDefault(s => s.name == name) ?? throw new KeyNotFoundException($"the chalk quarter has no square {name}");

    public SettlementBuilding Named(string name) => buildings.First(b => b.building.household.name == name).building;

    public int People => buildings.Sum(b => b.people);

    const float Cell = 8f;
    const int Across = 80;

    sealed class Near
    {
        public readonly List<(ChalkWay way, int i)> ways = new();
        public readonly List<ChalkSquare> squares = new(), greens = new();
        public readonly List<SettlementBuilding> buildings = new();
        public readonly List<int> bank = new();
        public bool Any => ways.Count + squares.Count + greens.Count + buildings.Count + bank.Count > 0;
    }

    Near[] cells;

    Near[] Cells
    {
        get
        {
            if (cells != null) return cells;
            var all = new Near[Across * Across];
            for (int k = 0; k < all.Length; k++) all[k] = new Near();
            void Over(Vector2 lo, Vector2 hi, float by, Action<Near> into)
            {
                for (int j = Mathf.Max(0, (int)((lo.y - by) / Cell)); j <= Mathf.Min(Across - 1, (int)((hi.y + by) / Cell)); j++)
                    for (int i = Mathf.Max(0, (int)((lo.x - by) / Cell)); i <= Mathf.Min(Across - 1, (int)((hi.x + by) / Cell)); i++) into(all[j * Across + i]);
            }
            foreach (var w in ways.OrderBy(w => w.rank switch { ChalkRank.Path => 0, ChalkRank.Lane => 1, ChalkRank.Stair => 2, ChalkRank.Street => 3, ChalkRank.Main => 4, _ => 5 }))
                for (int i = 1; i < w.line.Length; i++)
                {
                    int at = i;
                    Over(Vector2.Min(w.line[i - 1], w.line[i]), Vector2.Max(w.line[i - 1], w.line[i]), w.half + 6f, c => c.ways.Add((w, at)));
                }
            foreach (var s in squares) Over(s.at - s.reach, s.at + s.reach, 6f, c => c.squares.Add(s));
            foreach (var s in greens) Over(s.at - s.reach, s.at + s.reach, 6f, c => c.greens.Add(s));
            foreach (var h in buildings)
            {
                var b = h.building;
                var half = Vector2.one * new Vector2(b.wide, b.deep).magnitude * 0.5f;
                Over(b.at - half, b.at + half, 5f, c => c.buildings.Add(b));
            }
            for (int i = 1; i < bank.Length; i++)
            {
                int at = i;
                Over(Vector2.Min(bank[i - 1], bank[i]), Vector2.Max(bank[i - 1], bank[i]), 9f, c => c.bank.Add(at));
            }
            return cells = all;
        }
    }

    Near At(float x, float z) => Cells[Mathf.Clamp((int)(z / Cell), 0, Across - 1) * Across + Mathf.Clamp((int)(x / Cell), 0, Across - 1)];

    static float Ease(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    public static float Outside(SettlementBuilding b, Vector2 p)
    {
        var d = p - b.at;
        float x = Mathf.Abs(Vector2.Dot(d, b.Across)) - b.wide * 0.5f, z = Mathf.Abs(Vector2.Dot(d, b.front)) - b.deep * 0.5f;
        return x < 0f && z < 0f ? Mathf.Max(x, z) : new Vector2(Mathf.Max(0f, x), Mathf.Max(0f, z)).magnitude;
    }

    (float off, bool out_) Bank(Near near, Vector2 p)
    {
        float best = float.MaxValue;
        bool out_ = false;
        foreach (int i in near.bank)
        {
            Vector2 a = bank[i - 1], d = bank[i] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude), off = Vector2.Distance(p, a + d * t);
            if (off >= best) continue;
            best = off;
            out_ = d.x * (p.y - a.y) - d.y * (p.x - a.x) < 0f;
        }
        return (best, out_);
    }

    public static bool OutOfDoors(ChalkRank rank) => rank == ChalkRank.Path;

    public float Worked(float x, float z, float bare)
    {
        if (x < 0f || z < 0f || x > ChalkQuarterGround.Span || z > ChalkQuarterGround.Span || bare < -0.02f) return bare;
        var near = At(x, z);
        if (!near.Any) return bare;
        var p = new Vector2(x, z);
        float h = bare;
        if (near.bank.Count > 0)
        {
            var (off, out_) = Bank(near, p);
            h += BankHigh * Ease((BankHalf + 1.2f - off) / 2.4f);
            if (out_) h -= DitchDeep * Ease((DitchHalf + 1f - Mathf.Abs(off - DitchOff)) / 1.8f);
        }
        foreach (var s in near.greens) h = Mathf.Lerp(h, s.Level(p), 1f - Ease((s.Off(p) + 0.5f) / 4f));
        float inside = float.MaxValue, floor = 0f;
        foreach (var b in near.buildings)
        {
            float o = Outside(b, p);
            if (o < inside) (inside, floor) = (o, b.floor);
        }
        if (inside < 3.6f) h = Mathf.Lerp(h, floor - 0.12f, 1f - Ease((inside - 0.5f) / 3.1f));
        ChalkWay on = null;
        float level = 0f, best = float.MaxValue;
        void Lay()
        {
            if (on == null) return;
            float w = 1f - Ease((best - on.half - 0.35f) / (on.rank is ChalkRank.Main or ChalkRank.Quay ? 3.6f : 2f));
            h = Mathf.Lerp(h, level, w);
        }
        foreach (var (w, i) in near.ways)
        {
            if (w != on)
            {
                Lay();
                (on, best) = (w, float.MaxValue);
            }
            float d = w.Off(i, p, out float t);
            if (d < best) (best, level) = (d, Mathf.Lerp(w.level[i - 1], w.level[i], t));
        }
        Lay();
        foreach (var s in near.squares) h = Mathf.Lerp(h, s.Level(p), 1f - Ease((s.Off(p) + 0.4f) / 3f));
        return inside < -0.06f ? Mathf.Min(h, floor - 0.12f) : h;
    }

    public (float paved, float trod) Surface(Vector2 p)
    {
        if (p.x < 0f || p.y < 0f || p.x > ChalkQuarterGround.Span || p.y > ChalkQuarterGround.Span) return (0f, 0f);
        var near = At(p.x, p.y);
        float paved = 0f, trod = 0f;
        foreach (var (w, i) in near.ways)
        {
            float d = w.Off(i, p, out _) - w.half;
            paved = Mathf.Max(paved, (w.rank == ChalkRank.Path ? 0.75f : 1f) * Mathf.Clamp01(0.5f - d * 2f));
            trod = Mathf.Max(trod, 0.9f * Mathf.Clamp01(1f - d / (w.rank == ChalkRank.Path ? 0.7f : 1.6f)));
        }
        foreach (var s in near.squares) paved = Mathf.Max(paved, Mathf.Clamp01(0.5f - s.Off(p) * 2f));
        foreach (var b in near.buildings)
        {
            float o = Outside(b, p);
            if (o < 1.2f) trod = Mathf.Max(trod, 0.62f * (1f - o / 1.2f));
        }
        return (paved, trod);
    }

    public float Ditch(Vector2 p)
    {
        if (p.x < 0f || p.y < 0f || p.x > ChalkQuarterGround.Span || p.y > ChalkQuarterGround.Span) return 0f;
        var near = At(p.x, p.y);
        if (near.bank.Count == 0) return 0f;
        var (off, out_) = Bank(near, p);
        return out_ ? Mathf.Clamp01((DitchHalf + 0.5f - Mathf.Abs(off - DitchOff + 0.6f)) * 2f) : 0f;
    }

    public bool Free(Vector2 p, float by)
    {
        var near = At(p.x, p.y);
        foreach (var (w, i) in near.ways) if (w.Off(i, p, out _) < w.half + by) return false;
        foreach (var s in near.squares) if (s.Off(p) < by) return false;
        foreach (var s in near.greens) if (s.Off(p) < 0f) return false;
        foreach (var b in near.buildings) if (Outside(b, p) < by) return false;
        return near.bank.Count == 0 || Bank(near, p).off > 7f + by;
    }
}
