using UnityEngine;

// What one's own oars sound like between the two walls (brief 421), as plain sums: a stroke comes back from the walls beside at once, and again from the wall ahead and the wall astern where the cut bends out of sight, later and stronger toward the middle, where the most wall looks at the boat; outside there is none. The same place always answers the same.
public sealed class CutHeard
{
    public const float SoundSpeed = 343f, Goes = 620f, Step = 6f, Stone = 0.96f, HangsMost = 3.4f;

    readonly CutIsle isle;

    public struct Back
    {
        public float late, gain;
        public Vector2 from;
    }

    public CutHeard(CutIsle isle) => this.isle = isle;

    public bool Between(Vector2 at)
    {
        var (u, v) = isle.In(at);
        return Mathf.Abs(v) < isle.longHalf && Mathf.Abs(u - isle.Mid(v)) < isle.HalfWide(u, v, 2f);
    }

    public Back From(Vector2 at, bool ahead)
    {
        if (!Between(at)) return default;
        var (u, v) = isle.In(at);
        float way = ahead ? 1f : -1f;
        for (float d = Step; d < Goes; d += Step)
        {
            float to = v + way * d;
            if (Mathf.Abs(to) > isle.longHalf) return default;
            float lean = isle.Mid(v + way * 5f) - isle.Mid(v), x = u + lean / 5f * d;
            if (Mathf.Abs(x - isle.Mid(to)) < isle.HalfWide(x, to, 2f)) continue;
            float walled = Mathf.Clamp01((isle.longHalf - Mathf.Abs(v)) / isle.longHalf), wide = isle.HalfWide(u, v, 2f);
            return new Back { late = 2f * d / SoundSpeed, gain = Stone * walled * wide / (wide + 0.12f * d), from = isle.At(x, to) };
        }
        return default;
    }

    public float Hangs(Vector2 at)
    {
        if (!Between(at)) return 0f;
        float share = 1f - Mathf.Abs(isle.In(at).v) / isle.longHalf;
        return HangsMost * Mathf.Sqrt(share);
    }
}
