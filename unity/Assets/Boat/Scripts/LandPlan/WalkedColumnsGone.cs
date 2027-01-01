// How a player gets about in the columns (WalkedColumns): from which floor to which it steps, jumps, falls, leaps or swims, what it comes to from outside, what it gets out of again, and the hollows that are come to and not left, each with its lowest lip.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public partial class WalkedColumns
{
    protected Vector3 Spot(int k) => new(X(cellOf[k]), High(k), Z(cellOf[k]));

    float HeadOf(int c) => inTown[c] ? TownHead : Head;

    bool Fits(int c, int k)
    {
        if (roof[k] - floor[k] < HeadOf(c)) return false;
        if (!inTown[c]) return !WalledIn(c, floor[k] + Jumps, floor[k] + Head);
        int r = Mathf.CeilToInt(0.18f / asked.cell), x = c % wide, z = c / wide;
        for (int j = -r; j <= r; j++)
            for (int i = -r; i <= r; i++)
                if (Mathf.Sqrt(i * i + j * j) * asked.cell <= 0.18f && x + i >= 0 && z + j >= 0 && x + i < wide && z + j < deep && WalledIn(c + j * wide + i, floor[k] + WallFrom, floor[k] + TownHead)) return false;
        return true;
    }

    protected bool WalledIn(int c, float from, float to)
    {
        for (int w = wallFirst[c]; w < wallFirst[c + 1]; w++)
            if (wallHi[w] > from && wallLo[w] < to) return true;
        return false;
    }

    protected float High(int k) => swims[k] ? water[cellOf[k]] - 0.1f : floor[k];

    float Rises(int k)
    {
        int c = cellOf[k];
        if (swims[k]) return Hauls;
        float deep = water[c] - floor[k];
        return deep > TooDeepToJump ? deep + Hauls : inTown[c] ? TownJumps : asked.jumps;
    }

    const float Drops = 1f, Under = 0.6f, Over = 0.05f;

    bool Wide(int c, float low, float high)
    {
        if (!inTown[c]) return true;
        for (int k = 0; k < 4; k++)
        {
            int i = c % wide - k % 2, j = c / wide - k / 2;
            if (i >= 0 && j >= 0 && i + 1 < wide && j + 1 < deep && Falls(j * wide + i) && Falls(j * wide + i + 1) && Falls((j + 1) * wide + i) && Falls((j + 1) * wide + i + 1)) return true;
        }
        return false;

        bool Falls(int o)
        {
            for (int g = first[o]; g < first[o + 1]; g++) if (floor[g] > low + Under && floor[g] <= high + Over) return false;
            return true;
        }
    }

    protected bool Goes(int a, int b)
    {
        if (!fits[b]) return false;
        float from = high[a], to = high[b];
        if (noTown && !swims[a] && !swims[b]) return to - from <= rises[a] && roof[b] >= Mathf.Max(from, to) + Head && !(asked.roofsStop && roof[a] < to);
        if (from - to > Drops && !Wide(cellOf[b], to, from)) return false;
        if (asked.roofsStop && roof[a] < to) return false;
        if (swims[a] && swims[b]) return to - from < Hauls;
        if (swims[b] && water[cellOf[b]] - from <= Swims + 0.5f) return roof[b] >= Mathf.Max(from, to) + (from > water[cellOf[b]] ? HeadOf(cellOf[b]) : Afloat);
        if (to - from > (inTown[cellOf[b]] && (steep[a] || steep[b]) && !swims[a] ? TownSteps : Rises(a))) return false;
        return roof[b] >= Mathf.Max(from, to) + (swims[a] || swims[b] ? Afloat : HeadOf(cellOf[b]));
    }

    const float Leaps = 1.1f;
    bool[] byGap;
    (int x, int z, (int x, int z)[] over)[] far;

    void Gaps()
    {
        byGap = new bool[wide * deep];
        var stood = new bool[wide * deep];
        asked.each(deep, j =>
        {
            for (int o = j * wide; o < (j + 1) * wide; o++)
                for (int g = first[o]; g < first[o + 1] && !stood[o]; g++) stood[o] = fits[g];
        });
        asked.each(deep, j =>
        {
            for (int i = 0; i < wide; i++) byGap[j * wide + i] = GapBeside(stood, i, j);
        });
        lock (leapsBy)
            if (!leapsBy.TryGetValue(asked.cell, out far)) leapsBy[asked.cell] = far = LeapsAt(asked.cell);
    }

    bool GapBeside(bool[] stood, int i, int j)
    {
        for (int b = Mathf.Max(0, j - 1); b <= Mathf.Min(deep - 1, j + 1); b++)
            for (int a = Mathf.Max(0, i - 1); a <= Mathf.Min(wide - 1, i + 1); a++)
                if (!stood[b * wide + a]) return true;
        return false;
    }

    static readonly Dictionary<float, (int x, int z, (int x, int z)[] over)[]> leapsBy = new();

    static (int x, int z, (int x, int z)[] over)[] LeapsAt(float cell)
    {
        var all = new List<(int, int, (int, int)[])>();
        int r = Mathf.FloorToInt(Leaps / cell);
        for (int z = -r; z <= r; z++)
            for (int x = -r; x <= r; x++)
            {
                if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < 2 || (x * x + z * z) * cell * cell > Leaps * Leaps) continue;
                int steps = 2 * Mathf.Max(Mathf.Abs(x), Mathf.Abs(z));
                all.Add((x, z, Enumerable.Range(1, steps - 1).Select(k => (Mathf.RoundToInt(x * k / (float)steps), Mathf.RoundToInt(z * k / (float)steps))).Where(c => c != (0, 0) && c != (x, z)).Distinct().ToArray()));
            }
        return all.ToArray();
    }

    bool Leapt(int a, int b, (int x, int z)[] over, int x, int z)
    {
        if (swims[a] || !Goes(a, b)) return false;
        float top = Mathf.Max(High(a), High(b));
        foreach (var (dx, dz) in over)
        {
            int o = (z + dz) * wide + x + dx;
            if (WalledIn(o, top + 0.1f, top + HeadOf(o))) return false;
            for (int g = first[o]; g < first[o + 1]; g++)
                if (floor[g] > top + 0.1f && floor[g] < top + HeadOf(o) || floor[g] <= top && roof[g] > top + 0.1f && roof[g] < top + HeadOf(o)) return false;
        }
        return true;
    }

    int Beside(int c, int x, int z)
    {
        int i = c % wide + x, j = c / wide + z;
        return i < 0 || j < 0 || i >= wide || j >= deep ? -1 : j * wide + i;
    }

    protected bool AtTheEdge(int c) => c < wide || c >= wide * (deep - 1) || c % wide == 0 || c % wide == wide - 1;

    IEnumerable<int> Starts(bool back)
    {
        var goes = back ? asked.leaves : asked.comeTo;
        for (int c = 0; asked.edgeIsFree && c < wide * deep; c += AtTheEdge(c + 1) ? 1 : wide - 1)
            for (int k = first[c]; k < first[c + 1]; k++)
                if (fits[k] && (goes == null || goes(Spot(k)))) yield return k;
        foreach (int k in (back ? asked.from : asked.from.Concat(asked.comes)).SelectMany(p => Near(p, 0.6f, 0.6f) ?? new List<int>())) yield return k;
        for (int k = 0; asked.free != null && k < floor.Length; k++)
            if (fits[k] && asked.free(Spot(k))) yield return k;
    }

    bool[] Reached(bool back)
    {
        var been = new bool[floor.Length];
        var todo = new Queue<int>();
        void Take(int k)
        {
            if (been[k]) return;
            been[k] = true;
            todo.Enqueue(k);
        }
        foreach (int k in Starts(back)) Take(k);
        while (todo.TryDequeue(out int k))
        {
            Steps(k, back, been, todo);
            if (byGap[cellOf[k]]) foreach (var leap in far) LeapsBy(k, leap, back, been, todo);
            if (up.TryGetValue(k, out var ups)) foreach (int g in ups) Take(g);
            if (down.TryGetValue(k, out var downs)) foreach (int g in downs) Take(g);
        }
        return been;
    }

    void Steps(int k, bool back, bool[] been, Queue<int> todo)
    {
        int c = cellOf[k], j = c / wide, i = c - j * wide;
        for (int b = Mathf.Max(0, j - 1); b <= Mathf.Min(deep - 1, j + 1); b++)
            for (int a = Mathf.Max(0, i - 1); a <= Mathf.Min(wide - 1, i + 1); a++)
                if (b * wide + a != c) StepsTo(b * wide + a, k, back, been, todo);
    }

    void StepsTo(int o, int k, bool back, bool[] been, Queue<int> todo)
    {
        for (int g = first[o]; g < first[o + 1]; g++)
        {
            if (been[g] || !fits[g] || !(back ? Goes(g, k) : Goes(k, g))) continue;
            been[g] = true;
            todo.Enqueue(g);
        }
    }

    void LeapsBy(int k, (int x, int z, (int x, int z)[] over) leap, bool back, bool[] been, Queue<int> todo)
    {
        int c = cellOf[k], o = Beside(c, leap.x, leap.z);
        if (o < 0 || !byGap[o]) return;
        for (int g = first[o]; g < first[o + 1]; g++)
        {
            if (been[g] || !fits[g] || !(back ? Leapt(g, k, leap.over, c % wide, c / wide) : Leapt(k, g, leap.over, c % wide, c / wide))) continue;
            been[g] = true;
            todo.Enqueue(g);
        }
    }

    bool[] goings;

    protected List<int> Goings(int k)
    {
        var todo = new Queue<int>();
        goings ??= new bool[floor.Length];
        Steps(k, false, goings, todo);
        if (byGap[cellOf[k]]) foreach (var leap in far) LeapsBy(k, leap, false, goings, todo);
        foreach (int g in todo) goings[g] = false;
        if (up.TryGetValue(k, out var ups)) ups.ForEach(todo.Enqueue);
        if (down.TryGetValue(k, out var downs)) downs.ForEach(todo.Enqueue);
        return new List<int>(todo);
    }

    void LeapsOut()
    {
        var todo = new Queue<int>();
        do
        {
            while (todo.TryDequeue(out int k)) Follows(k, todo);
            for (int k = 0; k < floor.Length; k++)
            {
                if (!into[k] || outOf[k] || !fits[k] || !LeapsFrom(k)) continue;
                outOf[k] = true;
                todo.Enqueue(k);
            }
        }
        while (todo.Count > 0);
    }

    void Follows(int k, Queue<int> todo)
    {
        for (int d = 0; d < 9; d++)
        {
            int o = d == 4 ? -1 : Beside(cellOf[k], d % 3 - 1, d / 3 - 1);
            for (int g = o < 0 ? 0 : first[o]; o >= 0 && g < first[o + 1]; g++)
            {
                if (!into[g] || outOf[g] || !fits[g] || !Goes(g, k)) continue;
                outOf[g] = true;
                todo.Enqueue(g);
            }
        }
    }

    bool LeapsFrom(int k)
    {
        int c = cellOf[k];
        foreach (var (dx, dz, over) in far)
        {
            int o = Beside(c, dx, dz);
            for (int g = o < 0 ? 0 : first[o]; o >= 0 && g < first[o + 1]; g++) if (outOf[g] && fits[g] && Leapt(k, g, over, c % wide, c / wide)) return true;
        }
        return false;
    }

    sealed class Hollow
    {
        public readonly List<int> all = new();
        public float rim = float.MaxValue, drops = float.MaxValue;
        public (Vector3, Vector3)? enters, lip;
    }

    public List<Held> Places(int least = 4)
    {
        var all = new List<Held>();
        var seen = new bool[floor.Length];
        for (int s = 0; s < floor.Length; s++)
        {
            if (seen[s] || !into[s] || outOf[s]) continue;
            var hollow = Together(s, seen);
            if (hollow.all.Count >= least && (asked.slitsToo || Broad(hollow.all))) all.Add(Told(hollow));
        }
        return all.OrderByDescending(h => h.area).ToList();
    }

    Hollow Together(int from, bool[] seen)
    {
        var hollow = new Hollow();
        hollow.all.Add(from);
        seen[from] = true;
        for (int at = 0; at < hollow.all.Count; at++)
        {
            int k = hollow.all[at];
            for (int d = 0; d < 9; d++)
            {
                int o = Beside(cellOf[k], d % 3 - 1, d / 3 - 1);
                for (int g = o < 0 ? 0 : first[o]; o >= 0 && g < first[o + 1]; g++) Meets(hollow, k, g, seen);
            }
            if (byGap[cellOf[k]]) foreach (var leap in far) LeapsIn(hollow, k, leap);
        }
        return hollow;
    }

    void Meets(Hollow hollow, int k, int g, bool[] seen)
    {
        if (into[g] && !outOf[g])
        {
            if (seen[g] || !Goes(k, g) && !Goes(g, k)) return;
            seen[g] = true;
            hollow.all.Add(g);
            return;
        }
        if (!outOf[g] || !Goes(g, k)) return;
        if (High(g) - High(k) < hollow.rim) (hollow.rim, hollow.lip) = (High(g) - High(k), (Spot(k), Spot(g)));
        if (into[g]) Enters(hollow, g, k);
    }

    void Enters(Hollow hollow, int from, int to)
    {
        if (High(from) - High(to) >= hollow.drops) return;
        (hollow.drops, hollow.enters) = (High(from) - High(to), (Spot(from), Spot(to)));
    }

    void LeapsIn(Hollow hollow, int k, (int x, int z, (int x, int z)[] over) leap)
    {
        int o = Beside(cellOf[k], leap.x, leap.z);
        if (o < 0 || !byGap[o]) return;
        for (int g = first[o]; g < first[o + 1]; g++)
            if (into[g] && outOf[g] && High(g) - High(k) < hollow.drops && Leapt(g, k, leap.over.Select(c => (c.x - leap.x, c.z - leap.z)).ToArray(), o % wide, o / wide)) Enters(hollow, g, k);
    }

    Held Told(Hollow hollow)
    {
        var some = hollow.all;
        var h = new Held { openAbove = some.Count(k => roof[k] >= Open) * 2 > some.Count, enters = hollow.enters, lip = hollow.lip, area = some.Count * asked.cell * asked.cell, short_ = hollow.rim, wet = some.Count(k => swims[k] || water[cellOf[k]] > floor[k] + TooDeepToJump) * 2 > some.Count, lo = Vector3.one * Open, hi = Vector3.one * -Open };
        foreach (int k in some)
        {
            var p = Spot(k);
            h.cells.Add(p);
            (h.lo, h.hi) = (Vector3.Min(h.lo, p), Vector3.Max(h.hi, p));
        }
        h.at = h.cells.OrderBy(p => (p - (h.lo + h.hi) * 0.5f).sqrMagnitude).First();
        h.by = string.Join(", ", some.GroupBy(k => Name(on[k])).OrderByDescending(g => g.Count()).Take(3).Select(g => g.Key));
        return h;
    }

    public bool LeftNear(Vector3 p, float within)
    {
        foreach (int c in CellsRound(p, within))
            for (int k = first[c]; k < first[c + 1]; k++) if (outOf[k] && fits[k] && Mathf.Abs(High(k) - p.y) < within) return true;
        return false;
    }

    public bool Left(Vector3 p, float by)
    {
        int c = CellAt(p.x, p.z);
        for (int k = c < 0 ? 0 : first[c]; c >= 0 && k < first[c + 1]; k++)
            if (into[k] && outOf[k] && fits[k] && !swims[k] && Mathf.Abs(High(k) - p.y) < by) return true;
        return false;
    }

    bool Broad(List<int> some)
    {
        var cells = some.Select(k => cellOf[k]).ToHashSet();
        return cells.Any(c => cells.Contains(c + 1) && cells.Contains(c + wide) && cells.Contains(c + wide + 1));
    }

    public string Name(int s) => s < 0 ? "ground" : asked.solids[s].name;
}
