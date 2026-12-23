using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// One floor of a cap house laid out (docs/design/studies/city-from-ground/quarters/cap/inside/): the round room inside its carved wall, what stands in it as boxes on the floor, each turned with its back to the wall, the floor left to walk on by a body as broad as the game's, the places a person must reach (before a bed, a hearth, a table, the stair's foot), and the broad clear boxes of it for the game's rooms. A thing is tried at the place wanted for it and then farther and farther round the wall, and taken only where it overlaps nothing, hides no window and leaves every place still reached; what cannot be laid is kept in left.
public sealed class CapThing
{
    public readonly string name;
    public readonly float wide, deep, high;
    public readonly Action<CapCraft> draw;

    public CapThing(string name, float wide, float deep, float high, Action<CapCraft> draw)
    {
        this.name = name;
        this.wide = wide;
        this.deep = deep;
        this.high = high;
        this.draw = draw;
    }
}

public readonly struct CapThingPlace
{
    public readonly CapThing thing;
    public readonly Vector2 at;
    public readonly float turn;

    public CapThingPlace(CapThing thing, Vector2 at, float turn)
    {
        this.thing = thing;
        this.at = at;
        this.turn = turn;
    }

    public Vector2 In => new(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));

    public Vector2 Along => new(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));

    public Vector2 On(float x, float z) => at + Along * x + In * z;

    public Vector2 Front(float before) => On(0f, thing.deep + before);
}

public sealed class CapRoom
{
    public const float Cell = 0.1f, Before = 0.32f;

    readonly struct Box
    {
        public readonly Vector2 middle, along;
        public readonly float half, deep;

        public Box(Vector2 middle, Vector2 along, float half, float deep)
        {
            this.middle = middle;
            this.along = along;
            this.half = half;
            this.deep = deep;
        }

        public Vector2 Across => new(-along.y, along.x);

        public float Off(Vector2 p)
        {
            var d = p - middle;
            float x = Mathf.Abs(Vector2.Dot(d, along)) - half, z = Mathf.Abs(Vector2.Dot(d, Across)) - deep;
            return new Vector2(Mathf.Max(0f, x), Mathf.Max(0f, z)).magnitude + Mathf.Min(0f, Mathf.Max(x, z));
        }

        static float Reach(Box b, Vector2 way) => b.half * Mathf.Abs(Vector2.Dot(b.along, way)) + b.deep * Mathf.Abs(Vector2.Dot(b.Across, way));

        public bool Meets(Box o, float gap)
        {
            var d = o.middle - middle;
            foreach (var way in new[] { along, Across, o.along, o.Across })
                if (Mathf.Abs(Vector2.Dot(d, way)) > Reach(this, way) + Reach(o, way) + gap) return false;
            return true;
        }
    }

    public readonly WallForm wall;
    public readonly float floor, body;
    public readonly List<CapThingPlace> placed = new();
    public readonly List<string> left = new();
    public readonly List<(string what, Vector2 at)> uses = new();
    readonly List<Box> boxes = new(), aisles = new();
    readonly List<(float angle, float half)> windows = new();
    readonly Vector2 from;
    readonly int n;
    readonly Vector2 corner;
    readonly float[] round = new float[360];

    public CapRoom(WallForm wall, float floor, Vector2 from, float body = KitRecipe.Body)
    {
        this.wall = wall;
        this.floor = floor;
        this.from = from;
        this.body = body;
        float reach = Mathf.Max(wall.across, wall.deep) * 1.35f;
        corner = Middle - Vector2.one * reach;
        n = Mathf.CeilToInt(2f * reach / Cell);
        for (int i = 0; i < 360; i++)
        {
            round[i] = float.MaxValue;
            foreach (float up in new[] { 0.1f, 0.6f, 1.2f, 1.8f })
            {
                var p = CapGrowth.OnWall(wall, i * Mathf.Deg2Rad, floor + up, -wall.thick);
                round[i] = Mathf.Min(round[i], (new Vector2(p.x, p.z) - Middle).magnitude);
            }
        }
    }

    public Vector2 Middle
    {
        get
        {
            float t = Mathf.Clamp01((floor + 1f - wall.low) / (wall.high - wall.low));
            return new Vector2(wall.at.x + wall.lean.x * t * t, wall.at.z + wall.lean.y * t * t);
        }
    }

    public float Reach(float angle) => round[(int)Mathf.Repeat(Mathf.Round(angle * Mathf.Rad2Deg), 360f) % 360];

    public float Inside(Vector2 p)
    {
        var d = p - Middle;
        return Reach(Mathf.Atan2(d.y, d.x)) - d.magnitude;
    }

    public void Window(float angle, float half) => windows.Add((angle, half));

    public bool Windowed(float angle, float half) => windows.Any(w => Mathf.Abs(Mathf.DeltaAngle(angle * Mathf.Rad2Deg, w.angle * Mathf.Rad2Deg)) * Mathf.Deg2Rad * Reach(angle) < half + w.half + 0.06f);

    public void Keep(Vector2 middle, Vector2 along, float half, float deep) => boxes.Add(new Box(middle, along.normalized, half, deep));

    public void Leave(Vector2 middle, Vector2 along, float half, float deep) => aisles.Add(new Box(middle, along.normalized, half, deep));

    public void Use(string what, Vector2 at) => uses.Add((what, at));

    Vector2 At(int i, int j) => corner + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell);

    public bool Free(Vector2 p, float room)
    {
        if (Inside(p) < room) return false;
        foreach (var b in boxes)
            if (b.Off(p) < room) return false;
        return true;
    }

    public bool[,] Walked()
    {
        var seen = new bool[n, n];
        var todo = new Queue<(int, int)>();
        int si = Mathf.FloorToInt((from.x - corner.x) / Cell), sj = Mathf.FloorToInt((from.y - corner.y) / Cell);
        for (int i = si - 2; i <= si + 2; i++)
            for (int j = sj - 2; j <= sj + 2; j++)
            {
                if (i < 0 || j < 0 || i >= n || j >= n || !Free(At(i, j), body)) continue;
                seen[i, j] = true;
                todo.Enqueue((i, j));
            }
        while (todo.Count > 0)
        {
            var (i, j) = todo.Dequeue();
            foreach (var (a, b) in new[] { (i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1) })
            {
                if (a < 0 || b < 0 || a >= n || b >= n || seen[a, b] || !Free(At(a, b), body)) continue;
                seen[a, b] = true;
                todo.Enqueue((a, b));
            }
        }
        return seen;
    }

    bool Got(bool[,] seen, Vector2 p, float within = 0.24f)
    {
        int r = Mathf.CeilToInt(within / Cell), i0 = Mathf.FloorToInt((p.x - corner.x) / Cell), j0 = Mathf.FloorToInt((p.y - corner.y) / Cell);
        for (int i = i0 - r; i <= i0 + r; i++)
            for (int j = j0 - r; j <= j0 + r; j++)
                if (i >= 0 && j >= 0 && i < n && j < n && seen[i, j] && Vector2.Distance(At(i, j), p) <= within) return true;
        return false;
    }

    public List<string> Unreached()
    {
        var seen = Walked();
        return uses.Where(u => !Got(seen, u.at)).Select(u => u.what).ToList();
    }

    CapThingPlace Against(CapThing t, float angle)
    {
        var way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 a = Edge(angle - 0.12f), b = Edge(angle + 0.12f);
        var inward = new Vector2(a.y - b.y, b.x - a.x).normalized;
        if (Vector2.Dot(inward, way) > 0f) inward = -inward;
        float turn = Mathf.Atan2(inward.x, inward.y) * Mathf.Rad2Deg;
        var at = Edge(angle);
        for (int k = 0; k < 60; k++)
        {
            var p = new CapThingPlace(t, at, turn);
            if (Inside(p.On(-t.wide * 0.5f, 0f)) >= 0.01f && Inside(p.On(t.wide * 0.5f, 0f)) >= 0.01f && Inside(p.On(-t.wide * 0.5f, t.deep)) >= 0.01f && Inside(p.On(t.wide * 0.5f, t.deep)) >= 0.01f) return p;
            at += inward * 0.02f;
        }
        return new CapThingPlace(t, at, turn);
    }

    Vector2 Edge(float angle) => Middle + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Reach(angle);

    bool Hides(CapThing t, CapThingPlace p)
    {
        if (t.high < 1.12f) return false;
        foreach (var (angle, half) in windows)
        {
            var e = Edge(angle);
            float along = Mathf.Abs(Vector2.Dot(e - p.at, p.Along)), off = Mathf.Abs(Vector2.Dot(e - p.at, p.In));
            if (off < 0.7f && along < t.wide * 0.5f + half * 0.7f) return true;
        }
        return false;
    }

    public bool Stand(CapThing t, CapThingPlace p, bool used, float gap = 0.03f)
    {
        var box = new Box(p.On(0f, t.deep * 0.5f), p.Along, t.wide * 0.5f, t.deep * 0.5f);
        foreach (var b in boxes)
            if (box.Meets(b, gap)) return false;
        foreach (var b in aisles)
            if (box.Meets(b, 0f)) return false;
        boxes.Add(box);
        if (used) uses.Add((t.name, p.Front(Before)));
        var seen = Walked();
        if (uses.Any(u => !Got(seen, u.at)))
        {
            boxes.RemoveAt(boxes.Count - 1);
            if (used) uses.RemoveAt(uses.Count - 1);
            return false;
        }
        placed.Add(p);
        return true;
    }

    public bool Lay(CapThing t, float angle, bool used = true, bool needed = true, Func<float, bool> allowed = null)
    {
        for (int k = 0; k <= 90; k++)
        {
            float a = angle + (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 4f * Mathf.Deg2Rad;
            if (allowed != null && !allowed(a)) continue;
            var p = Against(t, a);
            if (Hides(t, p)) continue;
            if (Stand(t, p, used)) return true;
        }
        if (needed) left.Add(t.name);
        return false;
    }

    public bool LayOne(float angle, bool used, bool needed, params CapThing[] of)
    {
        foreach (var t in of)
            if (Lay(t, angle, used, false)) return true;
        if (needed) left.Add(of[0].name);
        return false;
    }

    public List<Vector2> Corners(int most, float room, int number)
    {
        var got = new List<Vector2>();
        for (int k = 0; k < 400 && got.Count < most; k++)
        {
            float a = 2f * Mathf.PI * CapGrowth.U(number, k, 8301);
            var p = Middle + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (Reach(a) - room - 0.02f - 0.22f * CapGrowth.U(number, k, 8302));
            if (!Free(p, room) || aisles.Any(b => b.Off(p) < room) || got.Any(q => Vector2.Distance(p, q) < room * 2.2f)) continue;
            boxes.Add(new Box(p, Vector2.right, room, room));
            var seen = Walked();
            if (uses.Any(u => !Got(seen, u.at))) boxes.RemoveAt(boxes.Count - 1);
            else got.Add(p);
        }
        return got;
    }

    public List<KitRoom> Clear(float high, Vector2? start = null, int most = 4)
    {
        var seen = Walked();
        var rooms = new List<KitRoom>();
        var done = new bool[n, n];
        KitRoom Best(Func<int, int, int, int, bool> take)
        {
            var best = default(KitRoom);
            float area = 0f;
            for (int i = 0; i < n; i++)
            {
                var clear = new int[n];
                for (int a = i; a < n; a++)
                {
                    for (int j = 0; j < n; j++) clear[j] += seen[a, j] ? 1 : 0;
                    int run = 0;
                    for (int j = 0; j <= n; j++)
                    {
                        if (j < n && clear[j] == a - i + 1)
                        {
                            run++;
                            continue;
                        }
                        if (run > 0 && a - i >= 5 && run >= 6 && take(i, j - run, a, j - 1))
                        {
                            float size = (a - i + 1) * run, fresh = 0f;
                            for (int x = i; x <= a; x++)
                                for (int z = j - run; z < j; z++) fresh += done[x, z] ? 0.05f : 1f;
                            if (fresh > area)
                            {
                                area = fresh;
                                Vector2 lo = At(i, j - run), hi = At(a, j - 1);
                                best = new KitRoom(new Vector3(lo.x - 0.05f, floor, lo.y - 0.05f), new Vector3(hi.x + 0.05f, floor + high, hi.y + 0.05f), true);
                            }
                        }
                        run = 0;
                    }
                }
            }
            return best;
        }
        for (int k = 0; k < most; k++)
        {
            var room = Best((i0, j0, i1, j1) =>
            {
                Vector2 lo = At(i0, j0), hi = At(i1, j1);
                if (k == 0) return start == null || lo.x <= start.Value.x - 0.2f && hi.x >= start.Value.x + 0.2f && lo.y <= start.Value.y + 0.12f && hi.y > start.Value.y;
                return rooms.Any(r => Mathf.Min(hi.x, r.hi.x) - Mathf.Max(lo.x, r.lo.x) > 0.3f && Mathf.Min(hi.y, r.hi.z) - Mathf.Max(lo.y, r.lo.z) > 0.3f);
            });
            if (room.hi.x <= room.lo.x) break;
            rooms.Add(room);
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++) done[i, j] |= room.Holds(At(i, j).x, At(i, j).y);
        }
        return rooms;
    }
}
