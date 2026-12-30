using System;
using System.Collections.Generic;
using UnityEngine;

// The way somebody walks from one thing to another in a farmstead, a hamlet or a small village (HomesWalks.Line): round the houses, the beds and what stands about, up no steep bank, through no water, by the worn ways where they serve, found on a half metre grid only as far as it must look and then pulled straight. A place up a path from its shore is walked down to by that path. A walk that would go over the face of a raised yard's bank (OverABank) is looked for again round it, coming to a door from straight before it; every other walk is left as it was. The same place always gives the same way.
public sealed class HomesWalks
{
    public const float Cell = 0.5f, OnAWay = 0.62f, ClimbCost = 2.5f, SteepMost = 1.1f, Leaves = 1.3f, FromAWall = 0.3f, NearRoad = 24f;
    public const float ABank = 0.45f, StepUp = 0.3f, Looks = 0.08f, BesideABank = 0.6f, ADoorway = 2.2f, BeforeADoor = 2f, OverABankCosts = 60f;
    public const int LooksMost = 60000;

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

    public bool Free(Vector2 p)
    {
        if (Up(p) < 0.15f || laid.ground.Wet(p.x, p.y) && laid.Plan().DeckAt(p) < 0.15f) return false;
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
        return known[key] = (!Free(p) ? -1f : laid.ToWays(p) < 0.2f ? OnAWay : 1f, Up(p));
    }

    public List<Vector2> Line(Vector2 a, Vector2 b)
    {
        var line = Along(a, b, false);
        int banks = OverBanks(line);
        if (banks == 0) return line;
        var round = Round(a, b);
        return round != null && OverBanks(round) < banks ? round : line;
    }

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

    public int OverBanks(IReadOnlyList<Vector2> line)
    {
        Vector2 a = line[0], b = line[line.Count - 1];
        bool leaves = At(a) != null, comes = At(b) != null;
        int banks = 0;
        for (int i = 1; i < line.Count; i++)
            foreach (var p in Steps(line[i - 1], line[i], ABank))
                if (!(leaves && (p - a).magnitude < ADoorway) && !(comes && (p - b).magnitude < ADoorway)) banks++;
        return banks;
    }

    IEnumerable<Vector2> Steps(Vector2 a, Vector2 b, float most)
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

    bool ByABank(Vector2 p)
    {
        long key = Key(Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.y / Cell));
        if (banked.TryGetValue(key, out bool had)) return had;
        var plan = laid.Plan();
        return banked[key] = plan.pads.Exists(d => d.Outside(p) < GroundWorks.WallThick + BesideABank) || plan.DeckAt(p, BesideABank) > float.NegativeInfinity;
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

    List<Vector2> Found(Vector2 a, Vector2 b, bool round)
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
        while (open.Count > 0 && !shut[goal] && looked < LooksMost)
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
                    if (!Ends(p)) continue;
                    g = 2f;
                }
                if (round && !Level(new Vector2(x, z) * Cell, p)) g += OverABankCosts;
                float c = cost[k] + far * g * (1f + ClimbCost * Mathf.Min(climb, SteepMost));
                if (cost[next] <= c) continue;
                cost[next] = c;
                back[next] = k;
                open.Push(next, c + OnAWay * (p - b).magnitude);
            }
        }
        if (!shut[goal]) return round ? null : new List<Vector2> { a, b };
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
