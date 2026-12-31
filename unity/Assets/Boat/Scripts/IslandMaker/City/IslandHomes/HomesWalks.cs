using System;
using System.Collections.Generic;
using UnityEngine;

// The way somebody walks from one thing to another in a farmstead, a hamlet or a small village (HomesWalks.Line): round the houses, the beds and what stands about, up no steep bank, through no water, by the worn ways where they serve, found on a half metre grid only as far as it must look and then pulled straight. A place up a path from its shore is walked down to by that path. A walk that would go over the face of a raised yard's bank (OverABank) is looked for again round it, from ten metres before to ten past it (then twenty-five), coming to a door from straight before it, and taken where it goes over fewer banks than the walk did; every other walk is left as it was. A place shut in by beds, things or steep ground is come to between them (squeezes), never through a house. The same place always gives the same way.
public sealed class HomesWalks
{
    public const float Cell = 0.5f, OnAWay = 0.62f, ClimbCost = 2.5f, SteepMost = 1.1f, Leaves = 1.3f, FromAWall = 0.3f, NearRoad = 24f;
    public const float ABank = 0.45f, StepUp = 0.3f, Looks = 0.08f, BesideABank = 0.6f, Beside = 0.1f, ADoorway = 2.2f, BeforeADoor = 2f, OverABankCosts = 600f, ThroughAHouseCosts = 40f, SqueezesBy = 4f, SqueezesUp = 2f;
    public const int LooksMost = 60000, LooksRound = 9000;

    readonly HomesLaid laid;
    readonly Dictionary<long, (float going, float up)> known = new();
    readonly Dictionary<long, bool> banked = new();

    public HomesWalks(HomesLaid laid)
    {
        this.laid = laid;
        laid.Plan();
    }

    static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;

    float Up(Vector2 p) => laid.level(p);

    public bool Free(Vector2 p) => Free(p, Up(p));

    bool Free(Vector2 p, float up)
    {
        if (up < 0.15f || laid.ground.Wet(p.x, p.y) && laid.Plan().DeckAt(p) < 0.15f) return false;
        foreach (var h in laid.houses)
            if (h.Outside(p) < FromAWall) return false;
        foreach (var b in laid.beds)
            if (b.Outside(p) < 0f) return false;
        foreach (var s in laid.spots)
            if ((s.at - p).sqrMagnitude < s.reach * s.reach * 0.64f) return false;
        return true;
    }

    (float going, float up) Read(int x, int z)
    {
        long key = Key(x, z);
        if (known.TryGetValue(key, out var had)) return had;
        var p = new Vector2(x, z) * Cell;
        float up = Up(p);
        return known[key] = (!Free(p, up) ? -1f : laid.ToWays(p) < 0.2f ? OnAWay : 1f, up);
    }

    readonly Dictionary<(Vector2 a, Vector2 b), List<Vector2>> walked = new();

    public List<Vector2> Line(Vector2 a, Vector2 b) => walked.TryGetValue((a, b), out var line) ? line : walked[(a, b)] = OverNoBank(a, b);

    List<Vector2> OverNoBank(Vector2 a, Vector2 b)
    {
        var line = Along(a, b, false);
        float from = 0f;
        for (int k = 0; k < BanksMost; k++)
        {
            float bank = FirstBank(line, from);
            if (bank < 0f) return line;
            from = bank + ABankPast;
            List<Vector2> best = null;
            float bestLo = 0f, bestHi = 0f;
            int fewest = int.MaxValue;
            foreach (float round in roundIt)
            {
                float lo = Mathf.Max(0f, bank - round), hi = Mathf.Min(Long(line), bank + round);
                if (Round(PointAt(line, lo), PointAt(line, hi)) is not { } way) continue;
                int left = FirstBank(way, 0f) < 0f ? 0 : 1 + 2 * StepsOver(way);
                if (left >= fewest || left > 1 && left > 2 * StepsOver(PartOf(line, lo, hi))) continue;
                (best, bestLo, bestHi, fewest) = (way, lo, hi, left);
                if (left == 0) break;
            }
            if (best == null) continue;
            from = bestLo + Long(best);
            line = Spliced(line, bestLo, bestHi, best);
        }
        return line;
    }

    static List<Vector2> PartOf(List<Vector2> line, float lo, float hi)
    {
        var part = new List<Vector2> { PointAt(line, lo) };
        float along = 0f;
        for (int i = 1; i < line.Count; i++)
        {
            along += (line[i] - line[i - 1]).magnitude;
            if (along > lo + Same && along < hi - Same) part.Add(line[i]);
        }
        part.Add(PointAt(line, hi));
        return part;
    }

    int StepsOver(List<Vector2> line)
    {
        int over = 0;
        for (int i = 1; i < line.Count; i++)
            foreach (var _ in StepsAlong(line[i - 1], line[i], UnderABank)) over++;
        return over;
    }

    const int BanksMost = 8;
    const float UnderABank = 0.36f;
    const float ABankPast = 1f;
    static readonly float[] roundIt = { 10f, 25f };

    static float Long(List<Vector2> line)
    {
        float sum = 0f;
        for (int i = 1; i < line.Count; i++) sum += (line[i] - line[i - 1]).magnitude;
        return sum;
    }

    static Vector2 PointAt(List<Vector2> line, float along)
    {
        for (int i = 1; i < line.Count; i++)
        {
            float length = (line[i] - line[i - 1]).magnitude;
            if (along < length) return along <= 0f ? line[i - 1] : Vector2.Lerp(line[i - 1], line[i], along / length);
            along -= length;
        }
        return line[line.Count - 1];
    }

    static List<Vector2> Spliced(List<Vector2> line, float lo, float hi, List<Vector2> way)
    {
        var all = new List<Vector2>();
        float along = 0f;
        for (int i = 0; i < line.Count; i++)
        {
            if (i > 0) along += (line[i] - line[i - 1]).magnitude;
            if (along < lo - Same) all.Add(line[i]);
            if (along >= hi - Same && way != null)
            {
                all.AddRange(way);
                way = null;
            }
            if (along > hi + Same) all.Add(line[i]);
        }
        if (way != null) all.AddRange(way);
        return all;
    }

    const float Same = 1e-3f;

    List<Vector2> Round(Vector2 a, Vector2 b)
    {
        Vector2 from = Before(a), to = Before(b);
        var line = Along(from, to, true);
        if (line == null) return null;
        if (from != a) line.Insert(0, a);
        if (to != b) line.Add(b);
        return line;
    }

    HomesHouse At(Vector2 p) => laid.houses.Find(h => (h.Door(laid.hand) - p).sqrMagnitude < 0.25f);

    Vector2 Before(Vector2 p)
    {
        if (At(p) is not { } house) return p;
        var before = house.Door(laid.hand) + house.front * BeforeADoor;
        return Free(before) ? before : p;
    }

    float FirstBank(List<Vector2> line, float from)
    {
        Vector2 a = line[0], b = line[line.Count - 1];
        bool leaves = At(a) != null, comes = At(b) != null;
        bool Counts(Vector2 p) => !(leaves && (p - a).magnitude < ADoorway) && !(comes && (p - b).magnitude < ADoorway);
        float along = 0f;
        for (int i = 1; i < line.Count; i++)
        {
            float length = (line[i] - line[i - 1]).magnitude, first = along + length < from ? float.MaxValue : FirstBank(line[i - 1], line[i], from - along, Counts);
            if (first < float.MaxValue) return along + first;
            along += length;
        }
        return -1f;
    }

    float FirstBank(Vector2 a, Vector2 b, float from, Predicate<Vector2> counts)
    {
        float first = float.MaxValue;
        foreach (var p in Steps(a, b, ABank))
            if ((p - a).magnitude is var at && at >= from && at < first && counts(p)) first = at;
        return first;
    }

    IEnumerable<Vector2> Steps(Vector2 a, Vector2 b, float most)
    {
        var way = (b - a).normalized;
        var side = new Vector2(way.y, -way.x) * Beside;
        foreach (var p in StepsAlong(a, b, most)) yield return p;
        foreach (var p in StepsAlong(a + side, b + side, most)) yield return p;
        foreach (var p in StepsAlong(a - side, b - side, most)) yield return p;
    }

    IEnumerable<Vector2> StepsAlong(Vector2 a, Vector2 b, float most)
    {
        float length = (b - a).magnitude, was = float.NaN;
        int parts = Mathf.Max(1, Mathf.CeilToInt(length / Looks)), each = Mathf.Max(1, Mathf.FloorToInt(BesideABank * 0.5f / Looks));
        for (int from = 0; from < parts; from += each)
        {
            if (!ByABank(Vector2.Lerp(a, b, (from + each * 0.5f) / parts)))
            {
                was = float.NaN;
                continue;
            }
            for (int k = from; k <= Mathf.Min(parts, from + each); k++)
            {
                var p = Vector2.Lerp(a, b, k / (float)parts);
                float up = Up(p);
                if (Mathf.Abs(up - was) > most) yield return p;
                was = up;
            }
        }
    }

    bool Breaks(int x, int z)
    {
        float here = Read(x, z).up;
        for (int k = 0; k < 9; k++)
            if (Mathf.Abs(Read(x + k % 3 - 1, z + k / 3 - 1).up - here) > ABank) return true;
        return false;
    }

    bool ByABank(Vector2 p)
    {
        long key = Key(Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.y / Cell));
        if (banked.TryGetValue(key, out bool had)) return had;
        var plan = laid.Plan();
        return banked[key] = plan.pads.Exists(d => d.Outside(p) < GroundWorks.WallThick + BesideABank) || plan.DeckAt(p, BesideABank) > float.NegativeInfinity || Breaks(Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.y / Cell));
    }

    readonly Dictionary<(int x, int z, int way), bool> edges = new();

    bool Level(int x, int z, int way, Vector2 to)
    {
        if (edges.TryGetValue((x, z, way), out bool level)) return level;
        return edges[(x, z, way)] = Level(new Vector2(x, z) * Cell, to);
    }

    bool Level(Vector2 a, Vector2 b)
    {
        foreach (var _ in Steps(a, b, StepUp)) return false;
        return true;
    }

    List<Vector2> Along(Vector2 a, Vector2 b, bool round)
    {
        if (laid.road == null) return Found(a, b, round);
        int from = Nearest(a, out float offA), to = Nearest(b, out float offB);
        if (Mathf.Abs(from - to) < 2 || offA > NearRoad || offB > NearRoad || (a - b).magnitude < 60f) return Found(a, b, round);
        var line = Found(a, laid.road[from], round);
        for (int k = from; k != to; k += to > from ? 1 : -1) line?.Add(laid.road[k]);
        var last = Found(laid.road[to], b, round);
        if (line == null || last == null) return null;
        line.AddRange(last);
        return line;
    }

    int Nearest(Vector2 p, out float off)
    {
        int best = 0;
        off = float.MaxValue;
        for (int k = 0; k < laid.road.Length; k++)
            if ((laid.road[k] - p).magnitude is var d && d < off)
            {
                off = d;
                best = k;
            }
        return best;
    }

    (int x, int z) CellOf(Vector2 p, bool level)
    {
        int x = Mathf.RoundToInt(p.x / Cell), z = Mathf.RoundToInt(p.y / Cell);
        var best = (x, z);
        if (!level || Level(p, new Vector2(x, z) * Cell)) return best;
        float least = float.MaxValue;
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++)
            {
                var q = new Vector2(x + i, z + j) * Cell;
                if ((q - p).sqrMagnitude is var off && (off >= least || !Free(q) || !Level(p, q))) continue;
                (best, least) = ((x + i, z + j), off);
            }
        return best;
    }

    List<Vector2> Found(Vector2 a, Vector2 b, bool round, bool squeezes = false)
    {
        (int x, int z) from = CellOf(a, round), to = CellOf(b, round);
        var ids = new Dictionary<long, int>();
        var cells = new List<(int x, int z)>();
        var cost = new List<float>();
        var back = new List<int>();
        var shut = new List<bool>();
        int Id(int x, int z)
        {
            long key = Key(x, z);
            if (ids.TryGetValue(key, out int id)) return id;
            ids[key] = id = cells.Count;
            cells.Add((x, z));
            cost.Add(float.MaxValue);
            back.Add(-1);
            shut.Add(false);
            return id;
        }
        int first = Id(from.x, from.z), goal = Id(to.x, to.z), looked = 0;
        cost[first] = 0f;
        var open = new WayFinder.Heap();
        open.Push(first, 0f);
        bool Ends(Vector2 p) => (p - a).sqrMagnitude < Leaves * Leaves || (p - b).sqrMagnitude < Leaves * Leaves;
        while (open.Count > 0 && !shut[goal] && looked < (round ? LooksRound : LooksMost))
        {
            int k = open.Pop(out _);
            if (shut[k]) continue;
            shut[k] = true;
            looked++;
            var (x, z) = cells[k];
            float here = Read(x, z).up;
            for (int d = 0; d < 8; d++)
            {
                int dx = d < 4 ? (d == 0 ? 1 : d == 1 ? -1 : 0) : d < 6 ? 1 : -1, dz = d < 4 ? (d == 2 ? 1 : d == 3 ? -1 : 0) : d % 2 == 0 ? 1 : -1;
                int next = Id(x + dx, z + dz);
                if (shut[next]) continue;
                var p = new Vector2(x + dx, z + dz) * Cell;
                var (g, up) = Read(x + dx, z + dz);
                float far = d < 4 ? Cell : Cell * 1.4142f, climb = Mathf.Abs(up - here) / far;
                if (g < 0f || climb > SteepMost)
                {
                    bool ends = Ends(p), house = g < 0f && laid.houses.Exists(h => h.Outside(p) < 0f);
                    if (!ends && (squeezes ? house || up < 0.15f || climb > SqueezesUp : !round || g < 0f)) continue;
                    g = house ? ThroughAHouseCosts : squeezes && !ends ? SqueezesBy * (1f + climb) : round && climb > SteepMost && !ends ? OverABankCosts : 2f;
                }
                if (round && !Level(x, z, d, p)) g += OverABankCosts;
                float c = cost[k] + far * g * (1f + ClimbCost * Mathf.Min(climb, SteepMost));
                if (cost[next] <= c) continue;
                cost[next] = c;
                back[next] = k;
                open.Push(next, c + (squeezes ? 1f : OnAWay) * (p - b).magnitude);
            }
        }
        if (!shut[goal]) return round ? null : squeezes ? new List<Vector2> { a, b } : Found(a, b, false, true);
        var found = new List<Vector2> { b };
        for (int k = back[goal]; k >= 0 && k != first; k = back[k]) found.Add(new Vector2(cells[k].x, cells[k].z) * Cell);
        found.Add(a);
        found.Reverse();
        return Pulled(found, round);
    }

    List<Vector2> Pulled(List<Vector2> line, bool round)
    {
        var kept = new List<Vector2> { line[0] };
        int at = 0;
        while (at < line.Count - 1)
        {
            int next = at + 1;
            for (int k = Mathf.Min(line.Count - 1, at + 14); k > next; k--)
                if (Clear(line[at], line[k]) && (!round || Level(line[at], line[k])))
                {
                    next = k;
                    break;
                }
            kept.Add(line[next]);
            at = next;
        }
        return kept;
    }

    bool Clear(Vector2 a, Vector2 b)
    {
        int n = Mathf.CeilToInt((b - a).magnitude / (Cell * 0.5f));
        for (int k = 0; k <= n; k++)
            if (!Free(Vector2.Lerp(a, b, (float)k / n))) return false;
        return true;
    }
}
