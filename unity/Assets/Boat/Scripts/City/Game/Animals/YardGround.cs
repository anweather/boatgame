using System;
using System.Collections.Generic;
using UnityEngine;

// The ground a place's animals go about on (#99): a grid of what is shut to a body of a size (a wall, a fire, the sea, a thing standing there, somebody's own place), the way from one spot to another round all of it, and free spots near a place.
public sealed class YardGround
{
    public const float Cell = 0.25f, Ledge = 0.4f;

    public readonly Vector2 low;
    public readonly int wide, deep;
    public readonly Func<Vector2, float> height;
    public float ledge = Ledge, climbs = 1.3f;
    readonly bool[] shut;
    readonly float[] heights, under;
    readonly byte[] ledges;

    public YardGround(Vector2 low, Vector2 high, Func<Vector2, float> height, Func<Vector2, bool> closed)
    {
        this.low = low;
        this.height = height;
        wide = Mathf.CeilToInt((high.x - low.x) / Cell) + 1;
        deep = Mathf.CeilToInt((high.y - low.y) / Cell) + 1;
        shut = new bool[wide * deep];
        heights = new float[shut.Length];
        under = new float[shut.Length];
        ledges = new byte[shut.Length];
        System.Threading.Tasks.Parallel.For(0, deep, y =>
        {
            for (int k = y * wide; k < (y + 1) * wide; k++)
            {
                shut[k] = closed(Of(k));
                heights[k] = shut[k] ? 0f : height(Of(k));
                under[k] = shut[k] ? float.NaN : heights[k];
            }
        });
    }

    YardGround(Vector2 low, int wide, int deep, Func<Vector2, float> height, float[] under)
    {
        (this.low, this.wide, this.deep, this.height, this.under) = (low, wide, deep, height, under);
        shut = new bool[under.Length];
        heights = new float[under.Length];
        ledges = new byte[under.Length];
    }

    public static (YardGround big, YardGround small) OfOneGround(Vector2 low, Vector2 high, Func<Vector2, float> height, Func<Vector2, float> earth, Func<Vector2, float, float> over, Func<Vector2, float, bool, bool> closed)
    {
        int wide = Mathf.CeilToInt((high.x - low.x) / Cell) + 1, deep = Mathf.CeilToInt((high.y - low.y) / Cell) + 1;
        var under = new float[wide * deep];
        YardGround big = new(low, wide, deep, height, under), small = new(low, wide, deep, height, under);
        System.Threading.Tasks.Parallel.For(0, deep, y =>
        {
            for (int k = y * wide; k < (y + 1) * wide; k++)
            {
                var p = big.Of(k);
                float bare = earth(p);
                under[k] = over(p, bare);
                big.shut[k] = closed(p, bare, false);
                small.shut[k] = closed(p, bare, true);
                big.heights[k] = big.shut[k] ? 0f : under[k];
                small.heights[k] = small.shut[k] ? 0f : under[k];
            }
        });
        return (big, small);
    }

    YardGround(YardGround of, float ledge, float climbs)
    {
        (low, wide, deep, height, shut, heights, under, ledges) = (of.low, of.wide, of.deep, of.height, of.shut, of.heights, of.under, of.ledges);
        (this.ledge, this.climbs) = (ledge, climbs);
    }

    public YardGround Climbed(float ledge, float climbs) => new(this, ledge, climbs);

    public bool Within(Vector2 p) => At(p) >= 0;

    public Vector2? SquareAt(Vector2 p) => At(p) is >= 0 and var k && !shut[k] ? Of(k) : null;

    Vector2 Of(int k) => low + new Vector2(k % wide, k / wide) * Cell;

    int At(Vector2 p)
    {
        int x = Mathf.RoundToInt((p.x - low.x) / Cell), y = Mathf.RoundToInt((p.y - low.y) / Cell);
        return x < 0 || y < 0 || x >= wide || y >= deep ? -1 : y * wide + x;
    }

    public void Shut(Vector2 at, float round)
    {
        int n = Mathf.CeilToInt(round / Cell);
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
            {
                int k = At(at + new Vector2(i, j) * Cell);
                if (k >= 0 && (Of(k) - at).magnitude <= round) shut[k] = true;
            }
    }

    public bool Free(Vector2 p) => At(p) is >= 0 and var k && !shut[k];

    public bool Clear(Vector2 a, Vector2 b) => Clear(a, b, false);

    bool Clear(Vector2 a, Vector2 b, bool roundCorners)
    {
        if (roundCorners && ThroughAStep(a, b, Ledge)) return false;
        int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / (Cell * 0.5f))), was = -1;
        for (int k = 0; k <= n; k++)
        {
            int at = At(Vector2.Lerp(a, b, k / (float)n));
            if (at < 0 || shut[at] || was >= 0 && Mathf.Abs(heights[at] - heights[was]) > ledge) return false;
            was = at;
        }
        return true;
    }

    public const float Hops = 0.6f;
    const float Looks = 0.04f;

    float Under(int k) => float.IsNaN(under[k]) ? under[k] = height(Of(k)) : under[k];

    bool ByALedge(int at)
    {
        if (ledges[at] == 0) ledges[at] = (byte)(HasALedge(at) ? 2 : 1);
        return ledges[at] == 2;
    }

    bool HasALedge(int at)
    {
        int x = at % wide, y = at / wide;
        for (int k = 0; k < 8; k++)
            if (x + Dx[k] is var i && y + Dy[k] is var j && i >= 0 && j >= 0 && i < wide && j < deep && Mathf.Abs(Under(j * wide + i) - Under(at)) > Ledge) return true;
        return false;
    }

    bool ThroughAStep(Vector2 a, Vector2 b, float most)
    {
        int parts = Mathf.CeilToInt((b - a).magnitude / (Cell * 0.5f)), looks = Mathf.CeilToInt(Cell * 0.5f / Looks);
        float from = float.NaN, to = float.NaN;
        for (int k = 0; k <= parts; k++)
        {
            if (At(Vector2.Lerp(a, b, k / (float)Mathf.Max(1, parts))) is var at && (at < 0 || !ByALedge(at))) continue;
            if (float.IsNaN(from))
            {
                (from, to) = (height(a), height(b));
                if (Mathf.Abs(to - from) > most && (b - a).magnitude <= Cell * 1.5f) return true;
            }
            for (int s = 0; k < parts && s <= looks; s++)
                if ((k + s / (float)looks) / parts is var share && Mathf.Abs(height(Vector2.Lerp(a, b, share)) - Mathf.Lerp(from, to, share)) > most) return true;
        }
        return false;
    }

    public bool ThroughAStep(List<Vector2> line, float most)
    {
        for (int k = 1; k < line.Count; k++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((line[k] - line[k - 1]).magnitude / Cell));
            for (int p = 0; p < parts; p++)
                if (ThroughAStep(Vector2.Lerp(line[k - 1], line[k], p / (float)parts), Vector2.Lerp(line[k - 1], line[k], (p + 1) / (float)parts), most)) return true;
        }
        return false;
    }

    public Vector3 On(Vector2 p) => new(p.x, height(p), p.y);

    public Vector2 Nearest(Vector2 p, float within = 4f)
    {
        if (Free(p)) return p;
        var best = p;
        float least = within;
        int n = Mathf.CeilToInt(within / Cell), at = At(p);
        if (at < 0) return p;
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
            {
                int x = at % wide + i, y = at / wide + j;
                if (x < 0 || y < 0 || x >= wide || y >= deep || shut[y * wide + x]) continue;
                var q = Of(y * wide + x);
                if ((q - p).magnitude >= least) continue;
                least = (q - p).magnitude;
                best = q;
            }
        return best;
    }

    public List<Vector2> Spots(Vector2 about, float round, int count, int seed, Func<Vector2, bool> also = null)
    {
        var all = new List<Vector2>();
        for (int k = 0; k < count * 30 && all.Count < count; k++)
        {
            float a = Seeded.Unit(seed, k, 9901) * Mathf.PI * 2f, r = Mathf.Sqrt(Seeded.Unit(seed, k, 9902)) * round;
            var p = about + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            if (Free(p) && (also == null || also(p))) all.Add(p);
        }
        return all;
    }

    static readonly int[] Dx = { 1, -1, 0, 0, 1, 1, -1, -1 }, Dy = { 0, 0, 1, -1, 1, -1, 1, -1 };

    public List<Vector2> Way(Vector2 from, Vector2 to, float hops = Hops) => Way(from, to, hops, out _);

    public List<Vector2> Way(Vector2 from, Vector2 to, float hops, out bool hopsTooHigh)
    {
        var way = Way(from, to, false);
        hopsTooHigh = way != null && ThroughAStep(way, hops);
        if (!hopsTooHigh || Way(from, to, true) is not { } round) return way;
        hopsTooHigh = ThroughAStep(round, hops);
        return round;
    }

    List<Vector2> Way(Vector2 from, Vector2 to, bool roundCorners)
    {
        if (Clear(from, to, roundCorners)) return new List<Vector2> { from, to };
        int start = At(Nearest(from)), goal = At(Nearest(to));
        if (start < 0 || goal < 0 || shut[start] || shut[goal]) return null;
        var cost = new Dictionary<int, float> { [start] = 0f };
        var came = new Dictionary<int, int>();
        var done = new HashSet<int>();
        var open = new WayFinder.Heap();
        open.Push(start, 0f);
        var aim = Of(goal);
        while (open.Count > 0)
        {
            int c = open.Pop(out _);
            if (!done.Add(c)) continue;
            if (c == goal) break;
            int cx = c % wide, cy = c / wide;
            float here = cost[c], up = heights[c];
            for (int k = 0; k < 8; k++)
            {
                int x = cx + Dx[k], y = cy + Dy[k];
                if (x < 0 || y < 0 || x >= wide || y >= deep) continue;
                int o = y * wide + x;
                if (shut[o] || done.Contains(o) || k > 3 && (shut[cy * wide + x] || shut[y * wide + cx])) continue;
                float step = k > 3 ? Cell * 1.41421f : Cell, climb = Mathf.Abs(heights[o] - up);
                if (climb > step * climbs || k > 3 && (Mathf.Abs(heights[cy * wide + x] - up) > Ledge || Mathf.Abs(heights[y * wide + cx] - up) > Ledge)) continue;
                if (roundCorners && ThroughAStep(Of(c), Of(o), Ledge)) continue;
                float now = here + step + climb;
                if (cost.TryGetValue(o, out float had) && had <= now) continue;
                cost[o] = now;
                came[o] = c;
                open.Push(o, now + (Of(o) - aim).magnitude);
            }
        }
        if (!done.Contains(goal)) return null;
        var back = new List<Vector2> { to };
        for (int c = goal; c != start; c = came[c]) back.Add(Of(c));
        back.Add(Of(start));
        back.Add(from);
        back.Reverse();
        return Pulled(back, roundCorners);
    }

    List<Vector2> Pulled(List<Vector2> line, bool roundCorners)
    {
        var kept = new List<Vector2> { line[0] };
        int at = 0;
        while (at < line.Count - 1)
        {
            int next = at + 1;
            for (int k = line.Count - 1; k > next; k--)
                if (Clear(line[at], line[k], roundCorners))
                {
                    next = k;
                    break;
                }
            kept.Add(line[next]);
            at = next;
        }
        return Rounded(kept, roundCorners);
    }

    List<Vector2> Rounded(List<Vector2> line, bool roundCorners)
    {
        for (int round = 0; round < 2; round++)
        {
            var cut = new List<Vector2> { line[0] };
            for (int k = 1; k + 1 < line.Count; k++)
            {
                Vector2 a = line[k - 1], b = line[k], c = line[k + 1];
                float off = Mathf.Min(0.6f, 0.3f * Mathf.Min((a - b).magnitude, (c - b).magnitude));
                Vector2 before = b + (a - b).normalized * off, after = b + (c - b).normalized * off;
                if (Clear(before, after, roundCorners))
                {
                    cut.Add(before);
                    cut.Add(after);
                }
                else cut.Add(b);
            }
            cut.Add(line[line.Count - 1]);
            line = cut;
        }
        return line;
    }
}
