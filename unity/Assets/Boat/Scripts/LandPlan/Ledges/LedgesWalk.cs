// Where a body can stand in broken ledges (699): for each square of a grid the heights that carry it with room for it above, on the ground, the steps and the rock, and whether from every one of them it gets out again by steps, drops and a jump. For the pass's page and for the proof that nobody is held.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class LedgesWalk
{
    public const float Tall = 1.75f, Wide = 0.27f, StepsUp = 0.5f, Jumps = 1f, Leaps = 0.45f;
    public const int Most = 3;

    public readonly Vector2 low;
    public readonly float every;
    public readonly int wide, long_;
    public readonly float[] stands;
    readonly Func<Vector3, float> rock;
    readonly Func<Vector2, float> ground;
    readonly float highest;

    public LedgesWalk(Func<Vector3, float> rock, Func<Vector2, float> ground, Vector2 low, Vector2 high, float highest, float every)
    {
        this.low = low;
        this.every = every;
        wide = Mathf.CeilToInt((high.x - low.x) / every);
        long_ = Mathf.CeilToInt((high.y - low.y) / every);
        stands = new float[wide * long_ * Most];
        for (int i = 0; i < stands.Length; i++) stands[i] = float.NaN;
        (this.rock, this.ground, this.highest) = (rock, ground, highest);
        Parallel.For(0, long_, k =>
        {
            for (int i = 0; i < wide; i++) Column(rock, ground, i, k, highest);
        });
    }

    public void Again(Vector2 near, float reach)
    {
        int i0 = Mathf.Max(Mathf.FloorToInt((near.x - reach - low.x) / every), 0), i1 = Mathf.Min(Mathf.CeilToInt((near.x + reach - low.x) / every), wide - 1);
        int k0 = Mathf.Max(Mathf.FloorToInt((near.y - reach - low.y) / every), 0), k1 = Mathf.Min(Mathf.CeilToInt((near.y + reach - low.y) / every), long_ - 1);
        for (int k = k0; k <= k1; k++)
            for (int i = i0; i <= i1; i++) Column(rock, ground, i, k, highest);
    }

    static readonly Vector2[] Round = { new(1f, 0f), new(-1f, 0f), new(0f, 1f), new(0f, -1f), new(0.7f, 0.7f), new(-0.7f, 0.7f), new(0.7f, -0.7f), new(-0.7f, -0.7f) };

    public Vector2 At(int i, int k) => low + new Vector2(i, k) * every;

    static bool Solid(Func<Vector3, float> rock, Vector2 at, float y) => rock(new Vector3(at.x, y, at.y)) < 0f;

    void Column(Func<Vector3, float> rock, Func<Vector2, float> ground, int i, int k, float highest)
    {
        var at = At(i, k);
        float g = ground(at), open = 0f, from = g;
        int found = 0, first = (k * wide + i) * Most;
        for (int n = 0; n < Most; n++) stands[first + n] = float.NaN;
        const float Step = 0.1f;
        for (float y = g + 0.05f; y < highest + Tall && found < Most; y += Step)
        {
            if (Solid(rock, at, y))
            {
                open = 0f;
                from = y + Step;
                continue;
            }
            open += Step;
            if (open < Tall) continue;
            if (from > g + Step * 1.5f) from = Exactly(at, from - Step, from);
            if (Fits(rock, at, from)) stands[first + found++] = from;
            while (y < highest + Tall && !Solid(rock, at, y)) y += Step;
            open = 0f;
            from = y + Step;
        }
    }

    float Exactly(Vector2 at, float under, float over)
    {
        for (int n = 0; n < 5; n++)
        {
            float m = 0.5f * (under + over);
            if (Solid(rock, at, m)) under = m;
            else over = m;
        }
        return over;
    }

    bool Fits(Func<Vector3, float> rock, Vector2 at, float from)
    {
        foreach (var way in Round)
            if (Solid(rock, at + way * Wide, from + 0.75f) || Solid(rock, at + way * Wide, from + 1.5f)) return false;
        return true;
    }

    public float Under(int i, int k, float feet, float up)
    {
        float best = float.NaN;
        if (i < 0 || k < 0 || i >= wide || k >= long_) return best;
        for (int n = 0; n < Most; n++)
        {
            float s = stands[(k * wide + i) * Most + n];
            if (!float.IsNaN(s) && s <= feet + up) best = s;
        }
        return best;
    }

    public List<Vector3> Held(Func<Vector2, bool> free)
    {
        bool[] comes = Spread(free, false), leaves = Spread(free, true);
        var held = new List<Vector3>();
        for (int me = 0; me < comes.Length; me++)
            if (comes[me] && !leaves[me])
            {
                var at = At(me / Most % wide, me / Most / wide);
                held.Add(new Vector3(at.x, stands[me], at.y));
            }
        return held;
    }

    bool[] Spread(Func<Vector2, bool> free, bool backwards)
    {
        var ok = new bool[stands.Length];
        var ask = new Queue<int>();
        for (int me = 0; me < ok.Length; me += Most)
            if (!float.IsNaN(stands[me]) && free(At(me / Most % wide, me / Most / wide)))
            {
                ok[me] = true;
                ask.Enqueue(me);
            }
        while (ask.Count > 0)
        {
            int at = ask.Dequeue(), i = at / Most % wide, k = at / Most / wide;
            int far = Mathf.CeilToInt(Leaps / every);
            for (int z = Mathf.Max(k - far, 0); z <= Mathf.Min(k + far, long_ - 1); z++)
                for (int x = Mathf.Max(i - far, 0); x <= Mathf.Min(i + far, wide - 1); x++) Onward(ok, ask, at, (z * wide + x) * Most, backwards);
        }
        return ok;
    }

    void Onward(bool[] ok, Queue<int> ask, int at, int square, bool backwards)
    {
        for (int to = square; to < square + Most; to++)
        {
            if (ok[to] || float.IsNaN(stands[to])) continue;
            float climbs = backwards ? stands[at] - stands[to] : stands[to] - stands[at];
            if (climbs > Jumps || !Open(at, to)) continue;
            ok[to] = true;
            ask.Enqueue(to);
        }
    }

    bool Open(int a, int b)
    {
        int x = Mathf.Abs(a / Most % wide - b / Most % wide), z = Mathf.Abs(a / Most / wide - b / Most / wide);
        if (x < 2 && z < 2) return true;
        Vector2 from = At(a / Most % wide, a / Most / wide), to = At(b / Most % wide, b / Most / wide);
        float feet = Mathf.Max(stands[a], stands[b]);
        for (int n = 1; n < 4; n++)
            foreach (float up in Heights)
                if (Solid(rock, Vector2.Lerp(from, to, n * 0.25f), feet + up)) return false;
        return true;
    }

    static readonly float[] Heights = { 0.15f, 0.9f, 1.6f };
}
