using System;
using System.Collections.Generic;
using UnityEngine;

// How much of an island a walker reaches from its beaches (#1475): the ground on a grid, flooded from each landing over steps the sailor walks (SailorDeeds.Stepped: a rise under a grade of 1.5, or a scramble), the pieces left unreached and what walls each, and walks straight uphill from the reached ground counted by where they stop: the summit, a lower top or the rim of a cliff; and the quickest way on foot from one place to every other (#1555, Quickest), over the same steps at the going's pace (Footing.Climb).
public sealed class WalkerReach
{
    public const float Grid = 1f, Scramble = 0.45f, SummitWithin = 1f, Diagonal = 1.41421356f, KnollRing = 15f, KnollRise = 2f;
    public const int Walks = 300, StartsAround = 3, Salt = 14750;

    public enum End
    {
        Summit,
        LowerTop,
        CliffRim,
    }

    public sealed class Piece
    {
        public int cells;
        public float top, lowestWall;
        public bool bySea;
    }

    public const byte Sea = 0, Reached = 1, Unreached = 2;

    public readonly int width;
    public readonly Vector2 origin;
    public readonly float[] h;
    public readonly byte[] state;
    public readonly List<Piece> pieces = new();
    public readonly int[] ends = new int[3];
    public readonly List<float> lowerTops = new();
    public int knolls;
    public int land, reached, topCell;

    public float Share => land > 0 ? reached / (float)land : 0f;
    public bool TopReached => state[topCell] == Reached;
    public float TopHeight => h[topCell];
    public int WalksTaken => ends[0] + ends[1] + ends[2];

    public static bool Steps(float from, float to, float run) => SailorDeeds.Stepped(false, true, from, to, new Vector3(run, 0f, 0f), from, Scramble);

    WalkerReach(Func<Vector2, float> height, float reach)
    {
        width = Mathf.CeilToInt(reach * 2f / Grid) + 1;
        origin = new Vector2(-reach, -reach);
        h = new float[width * width];
        state = new byte[width * width];
        int n = width;
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) h[j * n + i] = height(origin + new Vector2(i * Grid, j * Grid));
        });
    }

    public Vector2 At(int c) => origin + new Vector2(c % width * Grid, c / width * Grid);

    public static WalkerReach Of(Func<Vector2, float> height, float reach, IList<Vector2> beaches, int seed)
    {
        var w = new WalkerReach(height, reach);
        w.Flood(beaches);
        w.Count();
        w.FindPieces();
        w.WalkUphill(seed);
        return w;
    }

    static readonly (int dx, int dy, float run)[] Ways = { (1, 0, 1f), (-1, 0, 1f), (0, 1, 1f), (0, -1, 1f), (1, 1, Diagonal), (-1, 1, Diagonal), (1, -1, Diagonal), (-1, -1, Diagonal) };

    bool Land(int c) => h[c] > 0f;

    void Flood(IList<Vector2> beaches)
    {
        for (int c = 0; c < h.Length; c++) state[c] = Land(c) ? Unreached : Sea;
        var queue = new int[h.Length];
        int head = 0, tail = 0;
        foreach (var b in beaches)
        {
            int x = Mathf.RoundToInt((b.x - origin.x) / Grid), y = Mathf.RoundToInt((b.y - origin.y) / Grid);
            for (int dy = -StartsAround; dy <= StartsAround; dy++)
                for (int dx = -StartsAround; dx <= StartsAround; dx++)
                {
                    int ox = x + dx, oy = y + dy;
                    if (ox < 0 || oy < 0 || ox >= width || oy >= width) continue;
                    int c = oy * width + ox;
                    if (state[c] != Unreached) continue;
                    state[c] = Reached;
                    queue[tail++] = c;
                }
        }
        while (head < tail)
        {
            int c = queue[head++], x = c % width, y = c / width;
            foreach (var (dx, dy, run) in Ways)
            {
                int ox = x + dx, oy = y + dy;
                if (ox < 0 || oy < 0 || ox >= width || oy >= width) continue;
                int o = oy * width + ox;
                if (state[o] != Unreached || !Steps(h[c], h[o], run * Grid)) continue;
                state[o] = Reached;
                queue[tail++] = o;
            }
        }
    }

    public const float Bucket = 0.2f;

    public static WalkerReach Quickest(Func<Vector2, float> height, float reach, Vector2 from, float speed)
    {
        var w = new WalkerReach(height, reach);
        w.Flood(new[] { from });
        w.Hurry(w.CellOf(from), speed);
        return w;
    }

    public float[] seconds;
    int[] cameFrom;

    public int CellOf(Vector2 at) => Mathf.RoundToInt((at.y - origin.y) / Grid) * width + Mathf.RoundToInt((at.x - origin.x) / Grid);

    void Hurry(int start, float speed)
    {
        if (Bucket > Grid / speed) throw new ArgumentException($"a step at {speed} m/s is shorter than a bucket");
        seconds = new float[h.Length];
        cameFrom = new int[h.Length];
        for (int c = 0; c < h.Length; c++) seconds[c] = float.MaxValue;
        seconds[start] = 0f;
        cameFrom[start] = -1;
        var buckets = new List<List<int>> { new() { start } };
        for (int b = 0; b < buckets.Count; b++)
        {
            foreach (int c in buckets[b])
            {
                if ((int)(seconds[c] / Bucket) != b) continue;
                int x = c % width, y = c / width;
                foreach (var (dx, dy, run) in Ways)
                {
                    int ox = x + dx, oy = y + dy;
                    if (ox < 0 || oy < 0 || ox >= width || oy >= width) continue;
                    int o = oy * width + ox;
                    if (state[o] != Reached || !Steps(h[c], h[o], run * Grid)) continue;
                    float t = seconds[c] + run * Grid / (speed * Footing.Climb((h[o] - h[c]) / (run * Grid)));
                    if (t >= seconds[o]) continue;
                    seconds[o] = t;
                    cameFrom[o] = c;
                    int into = (int)(t / Bucket);
                    while (buckets.Count <= into) buckets.Add(new List<int>());
                    buckets[into].Add(o);
                }
            }
            buckets[b] = null;
        }
    }

    public List<Vector2> WayTo(Vector2 at)
    {
        var way = new List<Vector2>();
        int c = CellOf(at);
        if (seconds[c] == float.MaxValue) return way;
        for (; c >= 0; c = cameFrom[c]) way.Add(At(c));
        way.Reverse();
        return way;
    }

    void Count()
    {
        for (int c = 0; c < h.Length; c++)
        {
            if (state[c] == Sea) continue;
            land++;
            if (state[c] == Reached) reached++;
            if (h[c] > h[topCell]) topCell = c;
        }
    }

    void FindPieces()
    {
        var seen = new bool[h.Length];
        var stack = new Stack<int>();
        for (int s = 0; s < h.Length; s++)
        {
            if (state[s] != Unreached || seen[s]) continue;
            var p = new Piece { lowestWall = float.MaxValue, bySea = true };
            seen[s] = true;
            stack.Push(s);
            while (stack.Count > 0)
            {
                int c = stack.Pop(), x = c % width, y = c / width;
                p.cells++;
                p.top = Mathf.Max(p.top, h[c]);
                foreach (var (dx, dy, _) in Ways)
                {
                    int ox = x + dx, oy = y + dy;
                    if (ox < 0 || oy < 0 || ox >= width || oy >= width) continue;
                    int o = oy * width + ox;
                    if (state[o] == Reached)
                    {
                        p.bySea = false;
                        p.lowestWall = Mathf.Min(p.lowestWall, h[c] - h[o]);
                    }
                    else if (state[o] == Unreached && !seen[o])
                    {
                        seen[o] = true;
                        stack.Push(o);
                    }
                }
            }
            pieces.Add(p);
        }
        pieces.Sort((a, b) => b.cells.CompareTo(a.cells));
    }

    public End Uphill(int c, out int stop)
    {
        while (true)
        {
            int x = c % width, y = c / width, best = -1;
            float bestGrade = 0f, bestRun = 1f;
            foreach (var (dx, dy, run) in Ways)
            {
                int ox = x + dx, oy = y + dy;
                if (ox < 0 || oy < 0 || ox >= width || oy >= width) continue;
                int o = oy * width + ox;
                float grade = (h[o] - h[c]) / run;
                if (grade <= bestGrade) continue;
                bestGrade = grade;
                best = o;
                bestRun = run;
            }
            stop = c;
            if (best < 0) return h[c] >= h[topCell] - SummitWithin ? End.Summit : End.LowerTop;
            if (!Steps(h[c], h[best], bestRun * Grid)) return End.CliffRim;
            c = best;
        }
    }

    public float Stands(int c)
    {
        int x = c % width, y = c / width, r = Mathf.RoundToInt(KnollRing / Grid);
        float low = h[c];
        for (int k = -r; k <= r; k++)
            foreach (var (ox, oy) in new[] { (x + k, y - r), (x + k, y + r), (x - r, y + k), (x + r, y + k) })
                if (ox >= 0 && oy >= 0 && ox < width && oy < width) low = Mathf.Min(low, h[oy * width + ox]);
        return h[c] - low;
    }

    void WalkUphill(int seed)
    {
        if (reached == 0) return;
        for (int k = 0, taken = 0; k < Walks * 40 && taken < Walks; k++)
        {
            int c = Mathf.Min(h.Length - 1, (int)(Seeded.Unit(seed, Salt, k) * h.Length));
            if (state[c] != Reached) continue;
            taken++;
            var end = Uphill(c, out int stop);
            ends[(int)end]++;
            if (end != End.LowerTop) continue;
            lowerTops.Add(h[stop]);
            if (Stands(stop) >= KnollRise) knolls++;
        }
    }
}
