using System;
using System.Collections.Generic;
using UnityEngine;

// Where a person's feet get to in the castle town (#1824), asked of the very faces that are drawn: the ground is cut in squares of 0.4 m, every solid face laid in them, a floor is a top with room for a body over it, and from the quay one steps from floor to floor, never more than a knee's height. What is not reached so is not reached.
public sealed class CastleWalk
{
    public const float Cell = 0.4f, West = -446f, South = -152f, Knee = 0.45f, Head = 1.8f, StepOver = 0.36f, Flattest = 0.62f;
    public const int Wide = 2438, Deep = 760;

    readonly CastlePlan plan;
    readonly int[] heads = new int[Wide * Deep];
    int[] next = new int[1 << 22];
    float[] low = new float[1 << 22], high = new float[1 << 22];
    bool[] floor = new bool[1 << 22];
    int many = 1;

    public readonly int[] starts = new int[Wide * Deep + 1];
    public readonly List<float> floors = new();
    readonly bool[] reached;

    public CastleWalk(CastlePlan plan, IReadOnlyList<CastleFace> faces, Vector2 from)
    {
        this.plan = plan;
        var clip = new Clipped();
        foreach (var f in faces)
        {
            if (!f.solid || (f.seen & CastleSeen.Near) == 0 || f.step == CastleGatehouse.Up) continue;
            bool top = Mathf.Abs(f.normal.y) > Flattest;
            Lay(clip, f.a, f.b, f.c, top);
            if (!f.triangle) Lay(clip, f.a, f.c, f.d, top);
        }
        Stood();
        reached = From(from);
    }

    sealed class Clipped
    {
        public Vector3[] now = new Vector3[16], then = new Vector3[16];
        public int count;

        public void Cut(int axis, float at, float side)
        {
            int made = 0;
            for (int k = 0; k < count; k++)
            {
                Vector3 a = now[k], b = now[(k + 1) % count];
                float u = (a[axis] - at) * side, v = (b[axis] - at) * side;
                if (u >= 0f) then[made++] = a;
                if (u >= 0f != v >= 0f) then[made++] = Vector3.LerpUnclamped(a, b, u / (u - v));
            }
            count = made;
            (now, then) = (then, now);
        }
    }

    void Lay(Clipped clip, Vector3 a, Vector3 b, Vector3 c, bool top)
    {
        int i0 = Math.Max(0, Column(Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - West)), i1 = Math.Min(Wide - 1, Column(Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - West));
        int j0 = Math.Max(0, Column(Mathf.Min(a.z, Mathf.Min(b.z, c.z)) - South)), j1 = Math.Min(Deep - 1, Column(Mathf.Max(a.z, Mathf.Max(b.z, c.z)) - South));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                clip.now[0] = a;
                clip.now[1] = b;
                clip.now[2] = c;
                clip.count = 3;
                clip.Cut(0, West + i * Cell, 1f);
                if (clip.count > 0) clip.Cut(0, West + (i + 1) * Cell, -1f);
                if (clip.count > 0) clip.Cut(2, South + j * Cell, 1f);
                if (clip.count > 0) clip.Cut(2, South + (j + 1) * Cell, -1f);
                if (clip.count > 0) Put(j * Wide + i, clip, top);
            }
    }

    static int Column(float metres) => Mathf.FloorToInt(metres / Cell);

    void Put(int cell, Clipped clip, bool top)
    {
        float lo = float.MaxValue, hi = float.MinValue;
        for (int k = 0; k < clip.count; k++)
        {
            lo = Mathf.Min(lo, clip.now[k].y);
            hi = Mathf.Max(hi, clip.now[k].y);
        }
        if (many == next.Length)
        {
            Array.Resize(ref next, many * 2);
            Array.Resize(ref low, many * 2);
            Array.Resize(ref high, many * 2);
            Array.Resize(ref floor, many * 2);
        }
        next[many] = heads[cell];
        low[many] = lo;
        high[many] = hi;
        floor[many] = top;
        heads[cell] = many++;
    }

    public static Vector2 Middle(int cell) => new(West + (cell % Wide + 0.5f) * Cell, South + (cell / Wide + 0.5f) * Cell);

    void Stood()
    {
        var here = new List<float>();
        for (int cell = 0; cell < heads.Length; cell++)
        {
            starts[cell] = floors.Count;
            Vector2 at = Middle(cell);
            float ground = plan.ground.High(at);
            here.Clear();
            if (Dry(at, ground)) here.Add(ground);
            for (int k = heads[cell]; k != 0; k = next[k])
                if (floor[k] && high[k] > ground - 0.04f) here.Add(high[k]);
            here.Sort();
            float last = float.MinValue;
            foreach (float y in here)
            {
                if (y - last < 0.05f || !Room(cell, y)) continue;
                floors.Add(y);
                last = y;
            }
        }
        starts[heads.Length] = floors.Count;
    }

    bool Dry(Vector2 at, float ground)
    {
        if (ground < 0.35f || plan.land.stream.Off(at) < CastleGround.StreamHalf + 0.3f) return false;
        if (CastleGround.WetSide(plan.recipe, at) && plan.ground.DitchOut(at, false) is > 0f and < 14f && ground < plan.recipe.town.water + 0.1f) return false;
        float x = plan.ground.High(at + new Vector2(0.5f, 0f)) - plan.ground.High(at - new Vector2(0.5f, 0f)), y = plan.ground.High(at + new Vector2(0f, 0.5f)) - plan.ground.High(at - new Vector2(0f, 0.5f));
        return x * x + y * y < 0.85f;
    }

    bool Room(int cell, float y)
    {
        for (int k = heads[cell]; k != 0; k = next[k])
            if (high[k] > y + StepOver && low[k] < y + Head) return false;
        return true;
    }

    public bool[] From(Vector2 from, Func<Vector2, bool> shut = null)
    {
        var got = new bool[floors.Count];
        var queue = new Queue<(int cell, int floor)>();
        int begin = CellAt(from);
        for (int k = starts[begin]; k < starts[begin + 1]; k++)
        {
            got[k] = true;
            queue.Enqueue((begin, k));
        }
        var ways = new[] { 1, -1, Wide, -Wide };
        while (queue.Count > 0)
        {
            var (cell, at) = queue.Dequeue();
            foreach (int way in ways) Step(cell, cell + way, floors[at], got, queue, shut);
        }
        return got;
    }

    void Step(int cell, int to, float y, bool[] got, Queue<(int, int)> queue, Func<Vector2, bool> shut)
    {
        if (to < 0 || to >= heads.Length || Math.Abs(to % Wide - cell % Wide) > 1 || shut != null && shut(Middle(to))) return;
        for (int k = starts[to]; k < starts[to + 1]; k++)
        {
            if (got[k] || Mathf.Abs(floors[k] - y) > Knee) continue;
            got[k] = true;
            queue.Enqueue((to, k));
        }
    }

    public static int CellAt(Vector2 p) => Mathf.Clamp(Column(p.y - South), 0, Deep - 1) * Wide + Mathf.Clamp(Column(p.x - West), 0, Wide - 1);

    public bool Reached(Vector2 at, float y, float round = 0.9f)
    {
        int far = Mathf.CeilToInt(round / Cell);
        for (int j = -far; j <= far; j++)
            for (int i = -far; i <= far; i++)
                if (ReachedIn(CellAt(at + new Vector2(i, j) * Cell), y)) return true;
        return false;
    }

    bool ReachedIn(int cell, float y)
    {
        for (int k = starts[cell]; k < starts[cell + 1]; k++)
            if (reached[k] && Mathf.Abs(floors[k] - y) < 0.6f) return true;
        return false;
    }

    public bool ReachedFloor(int k) => reached[k];
}
