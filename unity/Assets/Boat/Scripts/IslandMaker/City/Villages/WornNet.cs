using System;
using System.Collections.Generic;
using UnityEngine;

// The ways feet wear in a settlement (#1616, from the trial #1320): any maker hands it a ground (WayField: its heights, how hard each place is to go over or that it is closed, the walls and fences no way crosses, the retaining walls a way may climb by a flight of steps, and where the ways lead) and its doors, and gets the net of ways worn from them. The farthest door goes first; a step costs its length grown with its slope (WayWalker.easy is the grade that doubles it), dearer again where it is steep enough for steps, and never steeper than WayWalker.steepest but up a wall that can take a flight; ground already worn is cheaper, and a way that meets a worn one joins it and follows it to the end, so the net is a tree. Each stretch counts the doors it carries, which set its width and its wear; its line is straightened where the straight line keeps off what is closed, is no steeper than WayWalker.straight and costs a walker hardly more. No seed: the order and every cost come from the ground and the doors.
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
