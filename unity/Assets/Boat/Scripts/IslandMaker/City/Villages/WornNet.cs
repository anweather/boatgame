using System;
using System.Collections.Generic;
using UnityEngine;

// The ways feet wear in a settlement (#1616, from the trial #1320): any maker hands it a ground (WayField: its heights, how hard each place is to go over or that it is closed, the walls and fences no way crosses, the retaining walls a way may climb by a flight of steps, and where the ways lead) and its doors, and gets the net of ways worn from them. The farthest door goes first; a step costs its length grown with its slope (WayWalker.easy is the grade that doubles it), dearer again where it is steep enough for steps, and never steeper than WayWalker.steepest but up a wall that can take a flight; ground already worn is cheaper, and a way that meets a worn one joins it and follows it to the end, so the net is a tree. Each stretch counts the doors it carries, which set its width and its wear; its line is straightened where the straight line keeps off what is closed, is no steeper than WayWalker.straight and costs a walker hardly more. No seed: the order and every cost come from the ground and the doors.
public readonly struct WayDoor
{
    public readonly Vector2 door, step;

    public WayDoor(Vector2 door, Vector2 step)
    {
        this.door = door;
        this.step = step;
    }
}

public readonly struct WayWalker
{
    public readonly float easy, straight, steepest;

    public WayWalker(float easy, float straight, float steepest = float.MaxValue)
    {
        this.easy = easy;
        this.straight = straight;
        this.steepest = steepest;
    }

    public const float StepsFrom = 0.5f, StepsCost = 6f;

    public float Cost(float length, float rise)
    {
        float grade = Mathf.Abs(rise) / length;
        float cost = length * (1f + grade / easy * (grade / easy));
        return grade > StepsFrom ? cost + length * StepsCost * grade : cost;
    }
}

public sealed class WayField
{
    public const float Cell = 1f, Closed = -1f, BarrierRoom = 0.45f;

    public readonly Vector2 from;
    public readonly int across, up;
    public readonly Func<float, float, float> height;
    public readonly float[] going;
    readonly float[] half;
    public readonly bool[] leads;
    readonly List<(Vector2 a, Vector2 b)> barriers = new(), climbs = new();
    readonly Dictionary<int, List<int>> near = new(), climbsNear = new();

    public WayField(Vector2 min, Vector2 max, Func<float, float, float> height, Func<Vector2, float> going, Func<Vector2, bool> leads, IEnumerable<(Vector2 a, Vector2 b)> barriers = null, IEnumerable<(Vector2 a, Vector2 b)> climbs = null)
    {
        from = min;
        across = Mathf.CeilToInt((max.x - min.x) / Cell);
        up = Mathf.CeilToInt((max.y - min.y) / Cell);
        this.height = height;
        this.going = new float[across * up];
        this.leads = new bool[across * up];
        half = new float[(across * 2 + 1) * (up * 2 + 1)];
        for (int k = 0; k < half.Length; k++)
        {
            var p = from + new Vector2(k % (across * 2 + 1), k / (across * 2 + 1)) * (Cell * 0.5f);
            half[k] = height(p.x, p.y);
        }
        for (int k = 0; k < this.going.Length; k++)
        {
            var p = At(k);
            this.going[k] = going(p);
            this.leads[k] = leads(p);
        }
        foreach (var (a, b) in barriers ?? Array.Empty<(Vector2, Vector2)>()) Bar(a, b, this.barriers, near, true);
        foreach (var (a, b) in climbs ?? Array.Empty<(Vector2, Vector2)>()) Bar(a, b, this.climbs, climbsNear, false);
    }

    void Bar(Vector2 a, Vector2 b, List<(Vector2 a, Vector2 b)> into, Dictionary<int, List<int>> cells, bool closes)
    {
        int n = into.Count;
        into.Add((a, b));
        const float reach = BarrierRoom + 2.5f * Cell;
        int i0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.x, b.x) - reach - from.x) / Cell)), i1 = Mathf.Min(across - 1, Mathf.CeilToInt((Mathf.Max(a.x, b.x) + reach - from.x) / Cell));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((Mathf.Min(a.y, b.y) - reach - from.y) / Cell)), j1 = Mathf.Min(up - 1, Mathf.CeilToInt((Mathf.Max(a.y, b.y) + reach - from.y) / Cell));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                int k = j * across + i;
                float d = WornNet.Segment(At(k), a, b);
                if (closes && d < BarrierRoom) going[k] = Closed;
                if (d > reach) continue;
                if (!cells.TryGetValue(k, out var list)) cells[k] = list = new List<int>();
                list.Add(n);
            }
    }

    public Vector2 At(int k) => from + new Vector2(k % across + 0.5f, k / across + 0.5f) * Cell;

    public int CellOf(Vector2 p)
    {
        int i = Mathf.FloorToInt((p.x - from.x) / Cell), j = Mathf.FloorToInt((p.y - from.y) / Cell);
        return i < 0 || j < 0 || i >= across || j >= up ? -1 : j * across + i;
    }

    public bool Open(int k) => k >= 0 && going[k] > 0f;

    float Halfway(int i, int j) => half[j * (across * 2 + 1) + i];

    public (float first, float second) Rises(int k, int di, int dj)
    {
        int i = (k % across) * 2 + 1, j = (k / across) * 2 + 1;
        float middle = Halfway(i + di, j + dj);
        return (middle - Halfway(i, j), Halfway(i + di * 2, j + dj * 2) - middle);
    }

    public bool Barred(Vector2 p, Vector2 q) => Across(p, q, barriers, near);

    public bool Climbs(Vector2 p, Vector2 q) => Across(p, q, climbs, climbsNear);

    bool Across(Vector2 p, Vector2 q, List<(Vector2 a, Vector2 b)> lines, Dictionary<int, List<int>> cells)
    {
        int k = CellOf(p);
        if (k < 0 || !cells.TryGetValue(k, out var list)) return false;
        foreach (int n in list)
            if (WaysThroughWalls.Crosses(p, q, lines[n].a, lines[n].b, out _)) return true;
        return false;
    }

    static readonly (int di, int dj, float len)[] Steps =
    {
        (1, 0, 1f), (-1, 0, 1f), (0, 1, 1f), (0, -1, 1f), (1, 1, 1.4142f), (1, -1, 1.4142f), (-1, 1, 1.4142f), (-1, -1, 1.4142f),
        (2, 1, 2.2361f), (1, 2, 2.2361f), (-2, 1, 2.2361f), (-1, 2, 2.2361f), (2, -1, 2.2361f), (1, -2, 2.2361f), (-2, -1, 2.2361f), (-1, -2, 2.2361f),
    };

    public IEnumerable<(int to, float cost)> Beside(int k, WayWalker walker)
    {
        int i = k % across, j = k / across;
        foreach (var (di, dj, len) in Steps)
        {
            int ni = i + di, nj = j + dj;
            if (ni < 0 || nj < 0 || ni >= across || nj >= up) continue;
            int m = nj * across + ni;
            if (going[m] <= 0f) continue;
            var (first, second) = Rises(k, di, dj);
            float run = len * WayField.Cell;
            bool whole = run < 1.2f * WayField.Cell;
            float steepest = whole ? Mathf.Abs(first + second) / run : Mathf.Max(Mathf.Abs(first), Mathf.Abs(second)) / (run * 0.5f);
            if (steepest > walker.steepest && !Climbs(At(k), At(m))) continue;
            if (Mathf.Abs(di) + Mathf.Abs(dj) == 3 && !(going[(j + dj / 2) * across + i + di / 2] > 0f && going[(j + dj - dj / 2) * across + i + di - di / 2] > 0f)) continue;
            if (Barred(At(k), At(m))) continue;
            yield return (m, (whole ? walker.Cost(run, first + second) : walker.Cost(run * 0.5f, first) + walker.Cost(run * 0.5f, second)) * going[m]);
        }
    }

    public float[] Far(WayWalker walker)
    {
        var cost = new float[going.Length];
        Array.Fill(cost, float.MaxValue);
        var open = new WayFinder.Heap();
        for (int k = 0; k < cost.Length; k++)
            if (leads[k])
            {
                cost[k] = 0f;
                open.Push(k, 0f);
            }
        while (open.Count > 0)
        {
            int k = open.Pop(out float c);
            if (c > cost[k]) continue;
            foreach (var (m, step) in Beside(k, walker))
            {
                if (c + step >= cost[m]) continue;
                cost[m] = c + step;
                open.Push(m, cost[m]);
            }
        }
        return cost;
    }

    public float Grade(Vector2 p, Vector2 q) => Mathf.Abs(height(q.x, q.y) - height(p.x, p.y)) / Mathf.Max(0.01f, Vector2.Distance(p, q));
}

public sealed class WornStretch
{
    public readonly Vector2[] line;
    public readonly int carried;
    public readonly bool fromDoor, toEnd;

    public WornStretch(Vector2[] line, int carried, bool fromDoor, bool toEnd)
    {
        this.line = line;
        this.carried = carried;
        this.fromDoor = fromDoor;
        this.toEnd = toEnd;
    }

    public const float HalfLeast = 0.45f, HalfADoor = 0.22f, HalfMost = 1.2f, WearLeast = 0.45f, WearADoor = 0.15f;

    public float Half => Mathf.Min(HalfMost, HalfLeast + HalfADoor * Mathf.Sqrt(carried));
    public float Wear => Mathf.Min(1f, WearLeast + WearADoor * Mathf.Sqrt(carried));

    public float Length
    {
        get
        {
            float l = 0f;
            for (int i = 1; i < line.Length; i++) l += Vector2.Distance(line[i - 1], line[i]);
            return l;
        }
    }

    public WornPath AsPath(PathGround ground, int seed) => WornPath.Along(line, Half, Wear, ground, seed);
}

public sealed class WornNet
{
    public const float WornShare = 0.35f, StraightCostsMost = 1.1f, Stride = 1f, SampleStep = 0.25f, StartSteep = 20f;

    public readonly WayField ground;
    public readonly WayWalker walker;
    public readonly List<WornStretch> stretches = new();
    public readonly List<int> unreached = new();
    public readonly float[] walks;
    readonly int[] next, carried, kids;
    readonly float[] rest;
    readonly int[] startOf;

    WornNet(WayField ground, WayWalker walker, int doors)
    {
        this.ground = ground;
        this.walker = walker;
        int n = ground.across * ground.up;
        next = new int[n];
        carried = new int[n];
        kids = new int[n];
        rest = new float[n];
        walks = new float[doors];
        startOf = new int[doors];
        Array.Fill(next, -1);
    }

    public static WornNet Lay(WayField ground, IReadOnlyList<WayDoor> doors, WayWalker walker)
    {
        var net = new WornNet(ground, walker, doors.Count);
        var far = ground.Far(walker);
        var order = new List<int>();
        for (int d = 0; d < doors.Count; d++)
        {
            net.startOf[d] = net.Start(doors[d]);
            order.Add(d);
        }
        float Of(int d) => net.startOf[d] < 0 ? float.MaxValue : far[net.startOf[d]];
        order.Sort((a, b) => Of(b).CompareTo(Of(a)) != 0 ? Of(b).CompareTo(Of(a)) : a.CompareTo(b));
        foreach (int d in order)
            if (net.startOf[d] < 0 || !net.Walk(net.startOf[d])) net.unreached.Add(d);
        net.unreached.Sort();
        net.Stretch(doors);
        return net;
    }

    int Start(WayDoor door)
    {
        int best = -1;
        float least = float.MaxValue;
        for (int dj = -2; dj <= 2; dj++)
            for (int di = -2; di <= 2; di++)
            {
                int c = ground.CellOf(door.step + new Vector2(di, dj) * WayField.Cell);
                if (!ground.Open(c) || ground.Barred(ground.At(c), door.door)) continue;
                float far = Vector2.Distance(ground.At(c), door.step);
                float steep = Mathf.Max(0f, Steepest(new[] { door.door, ground.At(c) }, ground.height) - walker.straight);
                if (far + StartSteep * steep >= least) continue;
                least = far + StartSteep * steep;
                best = c;
            }
        return best;
    }

    bool Worn(int k) => carried[k] > 0;

    bool Walk(int start)
    {
        var cost = new Dictionary<int, float> { [start] = 0f };
        var back = new Dictionary<int, int>();
        var open = new WayFinder.Heap();
        open.Push(start, 0f);
        int end = -1;
        float least = float.MaxValue;
        while (open.Count > 0)
        {
            int k = open.Pop(out float c);
            if (c >= least) break;
            if (c > cost[k]) continue;
            if (ground.leads[k] || Worn(k))
            {
                float whole = c + (Worn(k) ? rest[k] * WornShare : 0f);
                if (whole < least)
                {
                    least = whole;
                    end = k;
                }
                continue;
            }
            foreach (var (m, step) in ground.Beside(k, walker))
            {
                float to = c + step;
                if (cost.TryGetValue(m, out float had) && had <= to) continue;
                cost[m] = to;
                back[m] = k;
                open.Push(m, to);
            }
        }
        if (end < 0) return false;
        if (end != start) kids[end]++;
        for (int k = end; k != start; k = back[k])
        {
            int before = back[k];
            next[before] = k;
            rest[before] = rest[k] + cost[k] - cost[before];
            if (before != start) kids[before] = 1;
        }
        for (int k = start; k >= 0; k = next[k]) carried[k]++;
        return true;
    }

    void Stretch(IReadOnlyList<WayDoor> doors)
    {
        var starts = new HashSet<int>();
        for (int d = 0; d < doors.Count; d++)
            if (!unreached.Contains(d)) starts.Add(startOf[d]);
        bool Meets(int k) => kids[k] + (starts.Contains(k) ? 1 : 0) > 1 || next[k] < 0;
        var laid = new HashSet<int>();
        for (int d = 0; d < doors.Count; d++)
        {
            if (unreached.Contains(d)) continue;
            int start = startOf[d];
            bool shared = false;
            for (int o = 0; o < d; o++) shared |= startOf[o] == start && !unreached.Contains(o);
            if (Meets(start) || shared)
            {
                stretches.Add(new WornStretch(new[] { doors[d].door, ground.At(start) }, 1, true, next[start] < 0));
                From(start, null, laid, Meets);
            }
            else From(start, doors[d].door, laid, Meets);
            walks[d] = WalkFrom(d, doors[d].door);
        }
    }

    void From(int start, Vector2? door, HashSet<int> laid, Func<int, bool> meets)
    {
        while (start >= 0 && laid.Add(start) && next[start] >= 0)
        {
            var points = new List<Vector2>();
            if (door != null) points.Add(door.Value);
            points.Add(ground.At(start));
            int k = next[start];
            points.Add(ground.At(k));
            while (!meets(k))
            {
                k = next[k];
                points.Add(ground.At(k));
            }
            stretches.Add(new WornStretch(Straightened(points), carried[start], door != null, next[k] < 0));
            door = null;
            start = k;
        }
    }

    float WalkFrom(int d, Vector2 door)
    {
        float l = Vector2.Distance(door, ground.At(startOf[d]));
        for (int k = startOf[d]; next[k] >= 0; k = next[k]) l += Vector2.Distance(ground.At(k), ground.At(next[k]));
        return l;
    }

    Vector2[] Straightened(List<Vector2> points)
    {
        var kept = new List<Vector2> { points[0] };
        for (int i = 0; i < points.Count - 1;)
        {
            int to = i + 1;
            for (int t = points.Count - 1; t > i + 1; t--)
                if (Straight(points, i, t))
                {
                    to = t;
                    break;
                }
            kept.Add(points[to]);
            i = to;
        }
        return kept.ToArray();
    }

    bool Straight(List<Vector2> points, int a, int b)
    {
        float hardest = 0f, run = 0f;
        var own = new HashSet<int>();
        for (int k = a; k <= b; k++)
        {
            int c = ground.CellOf(points[k]);
            float going = c < 0 ? 0f : ground.going[c];
            hardest = Mathf.Max(hardest, going);
            own.Add(c);
            if (k > a) run += Cost(points[k - 1], points[k]);
        }
        return Clear(points[a], points[b], hardest, a == 0) && Alone(points[a], points[b], own) && Cost(points[a], points[b]) <= run * StraightCostsMost;
    }

    const float MeetingRoom = 1.5f;

    bool Alone(Vector2 a, Vector2 b, HashSet<int> own)
    {
        foreach (var laid in stretches)
            for (int i = 1; i < laid.line.Length; i++)
                if (WaysThroughWalls.Crosses(a, b, laid.line[i - 1], laid.line[i], out var at) && Vector2.Distance(at, a) > 0.05f && Vector2.Distance(at, b) > 0.05f) return false;
        float length = Vector2.Distance(a, b);
        for (float s = MeetingRoom; s <= length - MeetingRoom; s += SampleStep)
        {
            int c = ground.CellOf(Vector2.Lerp(a, b, s / length));
            if (c >= 0 && Worn(c) && !own.Contains(c)) return false;
        }
        return true;
    }

    bool Clear(Vector2 a, Vector2 b, float hardest, bool atDoor)
    {
        float length = Vector2.Distance(a, b);
        int n = Mathf.Max(1, Mathf.CeilToInt(length / SampleStep)), stride = Mathf.RoundToInt(Stride / SampleStep);
        for (int k = 0; k <= n; k++)
        {
            var p = Vector2.Lerp(a, b, k / (float)n);
            int c = ground.CellOf(p);
            bool own = atDoor && k * SampleStep < Stride * 1.5f;
            if (!own && (!ground.Open(c) || ground.going[c] > hardest)) return false;
            if (k > 0 && ground.Barred(Vector2.Lerp(a, b, (k - 1) / (float)n), p)) return false;
            if (k >= stride && ground.Grade(Vector2.Lerp(a, b, (k - stride) / (float)n), p) > walker.straight) return false;
        }
        return n >= stride || ground.Grade(a, b) <= walker.straight;
    }

    float Cost(Vector2 a, Vector2 b)
    {
        float length = Vector2.Distance(a, b), sum = 0f;
        if (length < 1e-4f) return 0f;
        int n = Mathf.Max(1, Mathf.RoundToInt(length / Stride));
        for (int k = 1; k <= n; k++)
        {
            var p = Vector2.Lerp(a, b, (k - 1) / (float)n);
            var q = Vector2.Lerp(a, b, k / (float)n);
            int c = ground.CellOf(q);
            sum += walker.Cost(length / n, ground.height(q.x, q.y) - ground.height(p.x, p.y)) * (ground.Open(c) ? ground.going[c] : 1f);
        }
        return sum;
    }

    public static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
        return Vector2.Distance(p, a + ab * t);
    }

    public static IEnumerable<(Vector2 from, Vector2 to, float grade)> Strides(Vector2[] line, Func<float, float, float> height, float stride = Stride)
    {
        var walked = WaysThroughWalls.Walked(line, stride * 0.25f);
        var along = new float[walked.Count];
        for (int k = 1; k < walked.Count; k++) along[k] = along[k - 1] + Vector2.Distance(walked[k - 1], walked[k]);
        for (int k = 1, back = 0; k < walked.Count; k++)
        {
            while (back + 1 < k && along[k] - along[back + 1] >= stride - 1e-3f) back++;
            float run = along[k] - along[back];
            if (run < stride - 1e-3f) continue;
            yield return (walked[back], walked[k], Mathf.Abs(height(walked[k].x, walked[k].y) - height(walked[back].x, walked[back].y)) / run);
        }
    }

    public static float Steepest(Vector2[] line, Func<float, float, float> height)
    {
        float most = 0f;
        foreach (var (_, _, grade) in Strides(line, height)) most = Mathf.Max(most, grade);
        return most;
    }
}
