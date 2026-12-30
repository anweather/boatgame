using System;
using System.Collections.Generic;
using UnityEngine;

// How each of the castle town's people gets from their own door to where they are by day (#1824), found on the very floors a body stands on (CastleWalk): the shortest way that keeps an arm off the walls, up stairs and over bridges, drawn straight wherever nothing is between. Worked out once by the town's own tool and kept (CastleKept), for it takes a minute.
public sealed class CastleErrands
{
    public const float Every = 1.4f, Heads = 4f;
    const float Beside = 1.6f, Near = 0.5f, Climbs = 1.2f;

    readonly CastlePlan plan;
    readonly CastleWalk walk;
    readonly int[] cellOf;
    readonly float[] cost;
    readonly int[] from, seenIn;
    readonly byte[] tight;
    int turn;

    public CastleErrands(CastlePlan plan, CastleWalk walk)
    {
        (this.plan, this.walk) = (plan, walk);
        int n = walk.floors.Count;
        cellOf = new int[n];
        for (int c = 0; c + 1 < walk.starts.Length; c++)
            for (int k = walk.starts[c]; k < walk.starts[c + 1]; k++) cellOf[k] = c;
        (cost, from, seenIn, tight) = (new float[n], new int[n], new int[n], new byte[n]);
    }

    int On(int cell, float y)
    {
        if (cell < 0 || cell >= CastleWalk.Wide * CastleWalk.Deep) return -1;
        int best = -1;
        float least = CastleWalk.Knee;
        for (int k = walk.starts[cell]; k < walk.starts[cell + 1]; k++)
            if (walk.ReachedFloor(k) && Mathf.Abs(walk.floors[k] - y) is var off && off <= least) (best, least) = (k, off);
        return best;
    }

    public int Stands(Vector2 at, float y, float within = 2.2f)
    {
        int best = -1, far = Mathf.CeilToInt(within / CastleWalk.Cell);
        float least = float.MaxValue;
        for (int j = -far; j <= far; j++)
            for (int i = -far; i <= far; i++) Nearest(CastleWalk.CellAt(at + new Vector2(i, j) * CastleWalk.Cell), at, y, ref best, ref least);
        return least < within + 1.5f ? best : -1;
    }

    void Nearest(int cell, Vector2 at, float y, ref int best, ref float least)
    {
        for (int k = walk.starts[cell]; k < walk.starts[cell + 1]; k++)
        {
            if (!walk.ReachedFloor(k)) continue;
            float off = (CastleWalk.Middle(cell) - at).magnitude + 1.5f * Mathf.Abs(walk.floors[k] - y);
            if (off < least) (best, least) = (k, off);
        }
    }

    float Tight(int k)
    {
        if (tight[k] == 0) tight[k] = (byte)(Shut(cellOf[k], walk.floors[k]) + 1);
        return tight[k] == 3 ? Beside : tight[k] == 2 ? Near : 0f;
    }

    int Shut(int cell, float y)
    {
        int shut = 0;
        for (int j = -2; j <= 2 && shut < 2; j++)
            for (int i = -2; i <= 2; i++)
                if (On(cell + i + j * CastleWalk.Wide, y) < 0) shut = Mathf.Max(shut, Mathf.Max(Mathf.Abs(i), Mathf.Abs(j)) == 1 ? 2 : 1);
        return shut;
    }

    readonly List<(float key, int floor)> heap = new();

    void Push(float key, int floor)
    {
        heap.Add((key, floor));
        for (int i = heap.Count - 1; i > 0 && heap[(i - 1) / 2].key > heap[i].key; i = (i - 1) / 2) (heap[i], heap[(i - 1) / 2]) = (heap[(i - 1) / 2], heap[i]);
    }

    int Pop()
    {
        int top = heap[0].floor, last = heap.Count - 1;
        heap[0] = heap[last];
        heap.RemoveAt(last);
        for (int i = 0; ;)
        {
            int c = i * 2 + 1;
            if (c >= last) return top;
            if (c + 1 < last && heap[c + 1].key < heap[c].key) c++;
            if (heap[i].key <= heap[c].key) return top;
            (heap[i], heap[c]) = (heap[c], heap[i]);
            i = c;
        }
    }

    static readonly (int x, int z)[] ways = { (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1) };

    public List<Vector3> Way(int begin, int end)
    {
        if (begin < 0 || end < 0) return null;
        turn++;
        heap.Clear();
        Vector2 goal = CastleWalk.Middle(cellOf[end]);
        (cost[begin], from[begin], seenIn[begin]) = (0f, -1, turn);
        Push(0f, begin);
        while (heap.Count > 0)
        {
            int k = Pop();
            if (k == end) return Straight(Back(end));
            if (seenIn[k] == -turn) continue;
            seenIn[k] = -turn;
            float y = walk.floors[k];
            foreach (var (x, z) in ways)
            {
                int cell = cellOf[k], to = On(cell + x + z * CastleWalk.Wide, y);
                if (to < 0 || seenIn[to] == -turn || x != 0 && z != 0 && (On(cell + x, y) < 0 || On(cell + z * CastleWalk.Wide, y) < 0)) continue;
                float c = cost[k] + (x != 0 && z != 0 ? 1.414f : 1f) * (1f + Tight(to)) + Climbs * Mathf.Abs(walk.floors[to] - y);
                if (seenIn[to] == turn && cost[to] <= c) continue;
                (cost[to], from[to], seenIn[to]) = (c, k, turn);
                Push(c + (CastleWalk.Middle(cellOf[to]) - goal).magnitude / CastleWalk.Cell, to);
            }
        }
        return null;
    }

    List<int> Back(int end)
    {
        var all = new List<int>();
        for (int k = end; k >= 0; k = from[k]) all.Add(k);
        all.Reverse();
        return all;
    }

    Vector3 At(int k)
    {
        Vector2 p = CastleWalk.Middle(cellOf[k]);
        return new Vector3(p.x, walk.floors[k], p.y);
    }

    bool Sees(int a, int b, List<Vector3> into = null)
    {
        Vector3 p = At(a), q = At(b);
        float y = p.y, far = new Vector2(q.x - p.x, q.z - p.z).magnitude;
        int many = Mathf.Max(1, Mathf.CeilToInt(far / (CastleWalk.Cell * 0.5f)));
        float last = 0f;
        for (int i = 1; i <= many; i++)
        {
            Vector2 at = Vector2.Lerp(new Vector2(p.x, p.z), new Vector2(q.x, q.z), i / (float)many);
            int k = On(CastleWalk.CellAt(at), y);
            if (k < 0 || into == null && tight[k] == 3 && Tight(a) < Beside && Tight(b) < Beside) return false;
            bool steps = Mathf.Abs(walk.floors[k] - y) > 0.09f;
            y = walk.floors[k];
            if (into == null || i != many && !steps && far * i / many - last < Every) continue;
            last = far * i / many;
            into.Add(new Vector3(at.x, y, at.y));
        }
        return Mathf.Abs(y - q.y) < 0.12f;
    }

    List<Vector3> Straight(List<int> cells)
    {
        var line = new List<Vector3> { At(cells[0]) };
        for (int i = 0; i + 1 < cells.Count;)
        {
            int to = i + 1;
            for (int far = 2; i + far < cells.Count && far < 90; far += far < 8 ? 1 : 3)
                if (Sees(cells[i], cells[i + far])) to = i + far;
            if (!Sees(cells[i], cells[to], line)) line.Add(At(cells[to]));
            i = to;
        }
        return line;
    }

    public static readonly Vector2[] BarrackDoors = { new(-267.5f, 111.9f), new(-284.5f, 111.9f) };

    sealed class Home
    {
        public Vector2 at;
        public float y, left;
        public int floor;
    }

    public List<CastlePerson> Whole(Action<string> says = null)
    {
        var homes = new List<Home>();
        foreach (var p in plan.plots)
        {
            if (p.homes == 0) continue;
            Vector2 at = p.Front + p.facing * 0.9f;
            int floor = Stands(at, plan.ground.High(at), 1.8f);
            if (floor >= 0) homes.Add(new Home { at = at, y = walk.floors[floor], floor = floor, left = p.homes * Heads });
        }
        foreach (var d in BarrackDoors) homes.Add(new Home { at = d, y = plan.recipe.castle.ground, floor = Stands(d, plan.recipe.castle.ground), left = 75f });
        var all = new List<CastlePerson>();
        int none = 0;
        foreach (var p in plan.folk)
        {
            var one = p.Copy();
            all.Add(one);
            if (one.route != null) one.walks = Round(one.route);
            if (one.room == CastleFolk.Shop)
            {
                Vector2 ahead = new Vector2(Mathf.Sin(one.turn * Mathf.Deg2Rad), Mathf.Cos(one.turn * Mathf.Deg2Rad)) * 0.5f;
                one.way = new List<Vector3> { new(one.at.x - ahead.x, one.high, one.at.y - ahead.y), new(one.at.x, one.high, one.at.y) };
                continue;
            }
            Vector3 stood = one.walks != null ? one.walks[0] : new Vector3(one.at.x, one.high, one.at.y);
            List<Vector3> To(int post) => post < 0 ? null : InTheHouse(one) ? Way(Tower(one), post) : FromHome(homes, stood, post, p.indoors);
            int post = Stands(new Vector2(stood.x, stood.z), stood.y);
            one.way = To(post);
            for (int k = 0; k < 40 && one.way == null && one.role != CastleRole.Guard; k++)
            {
                Vector2 beside = new Vector2(stood.x, stood.z) + CastleMason.Round(0.8f + k / 8 * 1.3f, 45f * k);
                one.way = To(Stands(beside, stood.y));
            }
            if (one.way == null)
            {
                none++;
                says?.Invoke($"no way home: {one.role}, {one.act}, at {stood.x} {stood.z}{(post < 0 ? ", who stands on no floor" : "")}");
            }
            else if (one.walks == null) one.way.Add(stood);
        }
        says?.Invoke($"{all.Count} people, {none} of them with no way home");
        return all;
    }

    public List<CastleBeast> Beasts()
    {
        var all = new List<CastleBeast>();
        foreach (var beast in plan.beasts)
        {
            var b = beast;
            b.spots = Spots(b).ToArray();
            all.Add(b);
        }
        return all;
    }

    List<Vector3> Spots(CastleBeast b)
    {
        float reach = b.kind == CastleBeastKind.Sheep ? 8f : b.kind == CastleBeastKind.Dog ? 4f : 2.2f;
        var spots = new List<Vector3>();
        int home = Stands(new Vector2(b.at.x, b.at.z), b.at.y, 0.7f);
        for (int k = 0; k < 40 && spots.Count < 7; k++)
        {
            Vector2 to = new Vector2(b.at.x, b.at.z) + CastleMason.Round(reach * (0.35f + 0.65f * Seeded.Unit(b.seed, k, 18271)), 360f * Seeded.Unit(b.seed, k, 18272));
            if (home < 0)
            {
                if (b.kind == CastleBeastKind.Sheep && plan.townWall.Off(to) > 20f && plan.land.stream.Off(to) > 4f && plan.plots.TrueForAll(p => !p.Holds(to, 1f))) spots.Add(new Vector3(to.x, plan.ground.High(to), to.y));
                continue;
            }
            int end = Stands(to, b.at.y, 0.5f);
            if (end >= 0 && Tight(end) < Beside && Sees(home, end)) spots.Add(At(end));
        }
        return spots;
    }

    bool InTheHouse(CastlePerson p) => (p.at - plan.middle).magnitude < CastleHouse.Half && p.indoors;

    int Tower(CastlePerson p)
    {
        Vector2 off = p.at - plan.middle, at = plan.middle + new Vector2(Mathf.Sign(off.x), Mathf.Sign(off.y)) * CastleHouse.TowerAt;
        float first = plan.recipe.castle.ground + CastleHouse.Base;
        return Stands(at, first + Mathf.Floor((p.high - first + 0.5f) / CastleHouse.Storey) * CastleHouse.Storey, 3f);
    }

    List<Vector3> FromHome(List<Home> homes, Vector3 stood, int post, bool notNext)
    {
        var at = new Vector2(stood.x, stood.z);
        homes.Sort((a, b) => ((a.at - at).sqrMagnitude + (a.left < 1f ? 1e6f : 0f)).CompareTo((b.at - at).sqrMagnitude + (b.left < 1f ? 1e6f : 0f)));
        for (int k = 0; k < Mathf.Min(6, homes.Count); k++)
        {
            if (notNext && (homes[k].at - at).magnitude < 13f) continue;
            if (Way(homes[k].floor, post) is not { } way || Length(way) > 60f + 3f * (homes[k].at - at).magnitude) continue;
            homes[k].left--;
            return way;
        }
        return null;
    }

    public static float Length(List<Vector3> way)
    {
        float sum = 0f;
        for (int k = 1; k < way.Count; k++) sum += (way[k] - way[k - 1]).magnitude;
        return sum;
    }

    List<Vector3> Round(Vector2[] route)
    {
        var line = new List<Vector3>();
        float y = plan.ground.High(route[0]);
        for (int k = 0; k + 1 < route.Length; k++)
        {
            int begin = Stands(route[k], k == 0 ? y : line[^1].y, 1.2f), end = Stands(route[k + 1], begin < 0 ? y : walk.floors[begin], 1.2f);
            if (begin < 0 || end < 0) continue;
            if (Way(begin, end) is not { } part || Length(part) > 9f) continue;
            if (line.Count > 0 && (part[0] - line[^1]).magnitude < 0.5f) part.RemoveAt(0);
            line.AddRange(part);
        }
        return line.Count > 3 ? line : null;
    }
}
