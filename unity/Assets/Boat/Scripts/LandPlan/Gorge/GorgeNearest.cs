// Which stretch of a worn gorge's line a place lies nearest, how far along it and how far to its side (#203): the line is boxed in runs of a few steps and only those that can hold the nearest are looked at, the very answer a search of the whole line gives, for a gorge asks at every metre of its ground.
using UnityEngine;

public sealed class GorgeNearest
{
    const int Run = 12;
    const float Past = 60f, Surely = 0.05f;

    readonly GorgeLine line;
    readonly (Vector2 lo, Vector2 hi)[] runs;

    static (Vector2 lo, Vector2 hi)[] Runs(GorgeStep[] steps)
    {
        var runs = new (Vector2 lo, Vector2 hi)[(steps.Length - 2) / Run + 1];
        for (int r = 0; r < runs.Length; r++)
        {
            Vector2 lo = Vector2.one * float.MaxValue, hi = Vector2.one * float.MinValue;
            void Holds(Vector2 at) => (lo, hi) = (Vector2.Min(lo, at), Vector2.Max(hi, at));
            for (int k = r * Run; k <= Mathf.Min(steps.Length - 1, (r + 1) * Run); k++) Holds(steps[k].at);
            if (r == 0) Holds(steps[0].at - (steps[1].at - steps[0].at) * Past);
            if (r == runs.Length - 1) Holds(steps[^2].at + (steps[^1].at - steps[^2].at) * Past);
            runs[r] = (lo - Vector2.one * Surely, hi + Vector2.one * Surely);
        }
        return runs;
    }

    static float Off((Vector2 lo, Vector2 hi) run, Vector2 p) => (Vector2.Max(run.lo, Vector2.Min(run.hi, p)) - p).sqrMagnitude;

    public GorgeNearest(GorgeLine line)
    {
        this.line = line;
        runs = Runs(line.steps);
    }

    public void Of(Vector2 p, out float s, out float n)
    {
        float least = float.MaxValue, surely = float.MaxValue;
        s = n = 0f;
        for (int k = 0; k < line.steps.Length; k += Run) surely = Mathf.Min(surely, (line.steps[k].at - p).sqrMagnitude);
        surely = surely * 1.001f + Surely;
        for (int r = 0; r < runs.Length; r++)
            if (Off(runs[r], p) <= Mathf.Min(surely, least)) NearestIn(r, p, ref least, ref s, ref n);
    }

    void NearestIn(int run, Vector2 p, ref float least, ref float s, ref float n)
    {
        var steps = line.steps;
        for (int k = run * Run; k < Mathf.Min(steps.Length - 1, (run + 1) * Run); k++)
        {
            var a = steps[k].at;
            var ab = steps[k + 1].at - a;
            float t = Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f);
            t = Mathf.Clamp(t, k == 0 ? -Past : 0f, k + 2 == steps.Length ? Past : 1f);
            var off = p - a - ab * t;
            float d = off.sqrMagnitude;
            if (d >= least) continue;
            least = d;
            s = k + t;
            var side = line.Across(k);
            n = Mathf.Sqrt(d) * (Vector2.Dot(off, side) >= 0f ? 1f : -1f);
        }
    }
}
