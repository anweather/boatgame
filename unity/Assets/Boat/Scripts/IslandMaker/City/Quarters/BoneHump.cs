using UnityEngine;

// The bone town's hump, the pointed curve two whale ribs make when they lean together and cross: its half width at a height, its height at a place across it; and a gap left in the kelp on it.
public readonly struct BoneHump
{
    public const float Lean = 0.3f;
    public readonly float half, rise;
    readonly float reach, tall;

    public BoneHump(float half, float rise)
    {
        this.half = half;
        this.rise = rise;
        reach = half * (1f + Lean);
        float c = half * Lean / reach;
        tall = rise / Mathf.Sqrt(1f - c * c);
    }

    public float Top => Mathf.Acos(half * Lean / reach);

    public Vector2 At(float t)
    {
        float a = Top * t;
        return new Vector2(reach * Mathf.Cos(a) - half * Lean, tall * Mathf.Sin(a));
    }

    public float HighAt(float x)
    {
        float c = (Mathf.Abs(x) + half * Lean) / reach;
        return c >= 1f ? 0f : tall * Mathf.Sqrt(1f - c * c);
    }

    public float HalfAt(float y)
    {
        float s = y / tall;
        return s >= 1f ? 0f : Mathf.Max(0f, reach * Mathf.Sqrt(1f - s * s) - half * Lean);
    }

    public BoneHump Grown(float by) => new(half + by, rise + by);
}

public readonly struct BoneGap
{
    public readonly float from, to, high;
    public readonly int side;

    public BoneGap(int side, float from, float to, float high)
    {
        this.side = side;
        this.from = from;
        this.to = to;
        this.high = high;
    }
}
