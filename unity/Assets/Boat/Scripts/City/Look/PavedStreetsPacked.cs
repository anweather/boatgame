using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The kerbs of a great city's paved streets (Kerb: which side of which piece has one, and across which mouths), and every piece and kerb given a place of its own in the one map of stones (Pack), a kerb a single course whose first and last stones end where it does (Seated); a place in that map is turned back into a place in the city (World), so that each stone, and each weed, knows where it lies. And how high the paving stands at a place, and where two pieces meet (Top, Meetings).
public sealed partial class PavedStreets
{
    void Kept(Block b)
    {
        blocks.Add(b);
        if (b.inlaid)
        {
            patternMetres += b.kerbAlong[b.kerbAlong.Length - 1];
            return;
        }
        kerbs++;
        kerbMetres += b.kerbAlong[b.kerbAlong.Length - 1];
    }

    void Kerb(Piece p, List<Block> into)
    {
        if (p.slabbed) return;
        if (p.square)
        {
            int n = p.shelf != null ? SquareShelf.Bearings : Spokes(p.half);
            var at = new List<Vector2>();
            var on = new List<bool>();
            for (int k = 0; k <= n; k++)
            {
                float a = 2f * Mathf.PI * (k % n) / n;
                var q = p.line[0] + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (p.Rim(new Vector2(Mathf.Cos(a), Mathf.Sin(a))) - KerbWide * 0.5f);
                at.Add(q);
                on.Add(Kerbed(p, q, 0f));
            }
            Runs(p, at, on, null, into);
            if (p.form == null && p.Inner >= PatternFrom) Pattern(p, into);
            return;
        }
        foreach (float sign in new[] { -1f, 1f })
        {
            var at = new List<Vector2>();
            var on = new List<bool>();
            for (int k = 0; k < p.line.Length; k++)
            {
                var q = p.line[k] + p.Side(k) * (sign * (p.half - KerbWide * 0.5f));
                at.Add(q);
                on.Add(p.kerbed && Kerbed(p, q, p.along[k]) || Mouth(p, p.line[k] + p.Side(k) * (sign * (p.half + 0.4f)), q, p.along[k]));
            }
            if (!p.kerbed) Widened(on, 2);
            Runs(p, at, on, p.rows, into);
        }
        for (int end = 0; end < 2; end++)
        {
            int k = end == 0 ? 0 : p.line.Length - 1;
            var ahead = p.way[k] * (end == 0 ? -1f : 1f);
            var at = new List<Vector2>();
            var on = new List<bool>();
            int n = Mathf.Max(2, Mathf.CeilToInt(p.half * 2f / Fine));
            for (int j = 0; j <= n; j++)
            {
                var q = p.line[k] + p.Side(k) * (p.half * (2f * j / n - 1f)) - ahead * (KerbWide * 0.5f);
                at.Add(q);
                on.Add(Mouth(p, q + ahead * (KerbWide * 0.5f + 0.4f), q, p.along[k]));
            }
            Runs(p, at, on, null, into);
        }
    }

    public const float PatternFrom = 7.5f, DrainAt = 0.95f, StarFrom = 0.2f, StarTo = 0.44f, StarPast = 0.6f, OuterRing = 0.68f, PatternAge = 0.98f, PatternKept = 0.82f;
    const int Points = 8;

    void Pattern(Piece p, List<Block> into)
    {
        Ring(p, DrainAt, into);
        Ring(p, p.Inner * StarFrom, into);
        Ring(p, p.Inner * OuterRing, into);
        Ring(p, p.Inner * OuterRing + KerbWide + 0.02f, into);
        for (int k = 0; k < Points; k++)
        {
            var way = Turned(p.way[0], 2f * Mathf.PI * k / Points);
            Inlaid(p, p.line[0] + way * (p.Inner * StarFrom + KerbWide * 0.6f), p.line[0] + way * (p.Inner * (k % 2 == 0 ? StarPast : StarTo)), into);
        }
        for (int k = 0; k < Points; k++)
            foreach (int hand in new[] { -1, 1 })
                if (k % 2 == 0) Inlaid(p, p.line[0] + Turned(p.way[0], 2f * Mathf.PI * k / Points) * (p.Inner * StarPast), p.line[0] + Turned(p.way[0], 2f * Mathf.PI * (k + hand * 0.5f) / Points) * (p.Inner * StarFrom * 1.5f), into);
    }

    static Vector2 Turned(Vector2 way, float by) => new(way.x * Mathf.Cos(by) - way.y * Mathf.Sin(by), way.x * Mathf.Sin(by) + way.y * Mathf.Cos(by));

    void Ring(Piece p, float round, List<Block> into)
    {
        int n = Mathf.Max(16, Mathf.CeilToInt(2f * Mathf.PI * round / 0.7f));
        var at = new List<Vector2>();
        for (int k = 0; k <= n; k++) at.Add(p.line[0] + Turned(p.way[0], 2f * Mathf.PI * (k % n) / n) * round);
        Laid(p, at, into);
    }

    void Inlaid(Piece p, Vector2 from, Vector2 to, List<Block> into)
    {
        int n = Mathf.Max(2, Mathf.CeilToInt((to - from).magnitude / Fine));
        var at = new List<Vector2>();
        for (int k = 0; k <= n; k++) at.Add(Vector2.Lerp(from, to, k / (float)n));
        Laid(p, at, into);
    }

    void Laid(Piece p, List<Vector2> at, List<Block> into)
    {
        int first = into.Count;
        Runs(p, at, at.ConvertAll(q => Kerbed(p, q, 0f)), null, into);
        for (int k = first; k < into.Count; k++) into[k].inlaid = true;
    }

    static void Widened(List<bool> on, int by)
    {
        var was = on.ToArray();
        for (int k = 0; k < was.Length; k++)
            for (int j = Mathf.Max(0, k - by); j <= Mathf.Min(was.Length - 1, k + by) && !on[k]; j++) on[k] = was[j];
    }

    bool Kerbed(Piece p, Vector2 q, float along) => FromWalls(q) > KerbWide * 0.5f + 0.2f && Under(p, q, along, About(q)) < 0.1f;

    bool Mouth(Piece p, Vector2 beyond, Vector2 q, float along)
    {
        if (!Kerbed(p, q, along)) return false;
        var mine = new Hit { piece = p, along = along };
        foreach (var h in About(beyond))
            if (h.piece != p && h.edge > 0f && Wins(mine, h)) return true;
        return false;
    }

    void Runs(Piece p, List<Vector2> at, List<bool> on, List<int> rows, List<Block> into)
    {
        for (int k = 0; k < at.Count;)
        {
            if (!on[k])
            {
                k++;
                continue;
            }
            var run = new List<Vector2> { at[k] };
            int from = k;
            float length = 0f;
            for (k++; k < at.Count && on[k] && length < (KerbStones - 4) * how.wide; k++)
            {
                length += (at[k] - at[k - 1]).magnitude;
                run.Add(at[k]);
            }
            if (k < at.Count && on[k]) k--;
            if (length < how.wide * 0.8f) continue;
            var b = new Block { piece = p, kerb = run.ToArray(), kerbWay = new Vector2[run.Count], kerbAlong = new float[run.Count], deep = 3, rows = Enumerable.Range(0, run.Count).Where(i => rows == null || i == 0 || i == run.Count - 1 || rows.BinarySearch(from + i) >= 0).ToList() };
            for (int i = 1; i < run.Count; i++) b.kerbAlong[i] = b.kerbAlong[i - 1] + (run[i] - run[i - 1]).magnitude;
            for (int i = 0; i < run.Count; i++) b.kerbWay[i] = (run[Mathf.Min(i + 1, run.Count - 1)] - run[Mathf.Max(i - 1, 0)]).normalized;
            b.wide = Mathf.Max(1, Mathf.RoundToInt(length / how.wide)) + 4;
            into.Add(b);
        }
    }

    void Pack()
    {
        foreach (var p in all)
        {
            float wide = (p.half + Skirt) * 2f, deep = p.square ? wide : p.Length + 1f;
            blocks.Add(new Block { piece = p, wide = Mathf.CeilToInt(wide / how.wide) + 3, deep = Mathf.CeilToInt(deep / how.deep) + 3 });
        }
        packedDeep = Mathf.Max(256, blocks.Max(b => b.deep));
        packedDeep = Mathf.Max(packedDeep, Mathf.CeilToInt(Mathf.Sqrt(blocks.Sum(b => (float)b.wide * b.deep))));
        int x = 0, y = 0, shelf = 0;
        foreach (var b in blocks.OrderByDescending(b => b.wide).ThenByDescending(b => b.deep))
        {
            if (y + b.deep > packedDeep)
            {
                x += shelf;
                y = shelf = 0;
            }
            (b.x, b.y) = (x, y);
            y += b.deep;
            shelf = Mathf.Max(shelf, b.wide);
            if (b.kerb != null) Seated(b);
            else b.from = new Vector2((b.x + b.wide * 0.5f) * how.wide, b.piece.square ? (b.y + b.deep * 0.5f) * how.deep : (b.y + 1.5f) * how.deep);
        }
        packedWide = x + shelf;
        owner = new Block[packedWide * packedDeep];
        foreach (var b in blocks)
            for (int j = 0; j < b.deep; j++)
                for (int i = 0; i < b.wide; i++) owner[(b.y + j) * packedWide + b.x + i] = b;
    }

    void Seated(Block b)
    {
        int row = b.y + 1;
        var first = PavingPattern.Bounds(how, new Vector2Int(b.x + 1, row));
        var last = PavingPattern.Bounds(how, new Vector2Int(b.x + b.wide - 4, row));
        b.from = first.min;
        b.scale = (last.max.x - first.min.x) / b.kerbAlong[b.kerbAlong.Length - 1];
    }

    Vector2 World(Vector2 local, out bool found, out bool kerb, out bool inlaid)
    {
        int i = Mathf.FloorToInt(local.x / how.wide), j = Mathf.FloorToInt(local.y / how.deep);
        var b = i < 0 || j < 0 || i >= packedWide || j >= packedDeep ? null : owner[j * packedWide + i];
        found = b != null;
        kerb = found && b.kerb != null;
        inlaid = kerb && b.inlaid;
        if (!found) return default;
        var off = local - b.from;
        if (kerb) return Along(b.kerb, b.kerbWay, b.kerbAlong, off.x / b.scale, KerbWide * 0.5f - off.y, out found);
        var p = b.piece;
        if (p.square) return p.line[0] + new Vector2(p.way[0].y, -p.way[0].x) * off.x + p.way[0] * off.y;
        return Along(p.line, p.way, p.along, off.y, off.x, out found);
    }

    static Vector2 Along(Vector2[] line, Vector2[] way, float[] along, float s, float side, out bool found)
    {
        int last = line.Length - 1;
        found = s > -1f && s < along[last] + 1f;
        int k = Array.BinarySearch(along, s);
        if (k < 0) k = ~k;
        k = Mathf.Clamp(k, 1, last);
        float t = Mathf.Clamp01((s - along[k - 1]) / Mathf.Max(1e-6f, along[k] - along[k - 1])), past = s < 0f ? s : Mathf.Max(0f, s - along[last]);
        var toward = Vector2.Lerp(way[k - 1], way[k], t).normalized;
        return Vector2.Lerp(line[k - 1], line[k], t) + toward * past + new Vector2(toward.y, -toward.x) * side;
    }

    PavingAt Lies(Vector2 local)
    {
        var p = World(local, out bool found, out bool kerb, out bool inlaid);
        if (!found) return new PavingAt(-9f, 1f, 0f, 1f);
        float walls = FromWalls(p);
        var here = At(p, About(p), walls);
        if (inlaid) return new PavingAt(walls < WallClear ? -1f : 0.6f, 0.6f, PatternAge, PatternKept);
        return kerb ? new PavingAt(walls < WallClear ? -1f : Mathf.Max(here.edge, 0.3f), 0.6f, here.age, Mathf.Max(here.upkeep, 0.45f + 0.5f * here.upkeep), here.damp) : here;
    }

    public Vector3 On(Vector2 local, out bool found)
    {
        var p = World(local, out found, out _, out _);
        return new Vector3(p.x, found ? ground(p) + Over : 0f, p.y);
    }

    bool Falls(Piece p, Vector2 at, float along) => p.level != null && ground(at) < Height(p, at, along) - 0.2f;

    public IEnumerable<(PavingGrowth growth, Vector3 at, Vector2 slope)> Growths()
    {
        var rows = new List<(PavingGrowth, Vector3, Vector2)>[laid.deep];
        LowWork.For(0, laid.deep, j => rows[j] = GrowthsOf(j));
        return rows.SelectMany(r => r);
    }

    List<(PavingGrowth, Vector3, Vector2)> GrowthsOf(int row)
    {
        var grown = new List<(PavingGrowth, Vector3, Vector2)>();
        foreach (var g in laid.GrowthsOf(row))
        {
            var p = World(g.at, out bool found, out bool kerb, out _);
            if (!found || kerb) continue;
            float walls = FromWalls(p);
            if (walls < 0.05f) continue;
            var block = owner[Mathf.FloorToInt(g.at.y / how.deep) * packedWide + Mathf.FloorToInt(g.at.x / how.wide)];
            if (block.piece.slabbed) continue;
            float along = block.piece.square ? 0f : g.at.y - block.from.y;
            var about = About(p);
            if (Under(block.piece, p, along, about) > 0f || At(p, about, walls).edge < (Falls(block.piece, p, along) ? 0.35f * g.size : -0.2f)) continue;
            float high = Mathf.Max(Drawn(block, g.at - block.from, out var slope), ground(p));
            grown.Add((g, new Vector3(p.x, high - laid.DropAt(g.at) - Rooted, p.y), slope));
        }
        return grown;
    }

    public const float Within = 0.05f;

    public bool Top(Vector2 p, out float y)
    {
        y = 0f;
        var best = Owner(About(p));
        if (best.piece == null || FromWalls(p) < WallClear || !drawnOn.TryGetValue(best.piece, out var on)) return false;
        y = Drawn(on, Off(best, p), out _);
        return true;
    }

    public IEnumerable<(Vector2 at, float apart)> Meetings()
    {
        var of = blocks.Where(b => b.kerb == null).ToDictionary(b => b.piece);
        foreach (var b in of.Values.Where(b => !b.piece.square))
            for (int r = 0; r < b.sets.GetLength(0); r++)
                for (int c = 2; c < b.sets.GetLength(1) - 2; c++)
                {
                    var at = b.sets[r, c].at;
                    var p = new Vector2(at.x, at.z);
                    float along = b.piece.along[b.piece.rows[r]];
                    var over = Above(b.piece, p, along);
                    if (over.piece == null || over.edge < -0.3f || over.edge > 0.1f || FromWalls(p) < 0f || b.piece.level == null) continue;
                    yield return (p, at.y - Drawn(of[over.piece], Off(over, p), out _));
                }
    }

    Hit Above(Piece piece, Vector2 p, float along)
    {
        var mine = new Hit { piece = piece, along = along };
        var most = new Hit { edge = -9f };
        foreach (var h in About(p))
            if (h.piece != piece && h.edge > most.edge && Wins(h, mine)) most = h;
        return most;
    }

    static Vector2 Off(in Hit h, Vector2 p)
    {
        var o = h.piece;
        if (o.square) return new Vector2(Vector2.Dot(p - o.line[0], new Vector2(o.way[0].y, -o.way[0].x)), Vector2.Dot(p - o.line[0], o.way[0]));
        int k = Mathf.Max(1, SetAt(o.along, h.along));
        return new Vector2(Vector2.Dot(p - o.line[k], o.Side(k)), h.along);
    }
}
