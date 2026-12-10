using UnityEngine;

// A glacial side valley of the fjord island (C168, round 2): a U-shaped trough along a line from its cirque's head wall to its mouth, flat across its floor, its floor stepped down at the cirque's lip, a tarn held in the cirque, and where it hangs over an inlet or a sea cliff a stream's gully from its lip down to the water; plain sums in the site ground's frame.
public sealed class FjordValley
{
    public const float Flat = 0.2f, TarnDeep = 10f, TarnBelow = 0.4f, StreamHalf = 2.2f, GullyHalf = 13f, GullyDeep = 8f, CirqueWide = 0.3f, Margin = 3.2f, Bend = 28f;
    public readonly Vector2[] line;
    public readonly float length, half, headFloor, mouthFloor, cirque, rise;
    public readonly bool falls, tarn;
    public readonly Vector2 lip, fallTo;
    readonly Vector2 lo, hi;

    public FjordValley(Vector2[] line, float half, float headFloor, float mouthFloor, float cirque, float rise, bool falls, Vector2 fallTo, bool tarn)
    {
        this.tarn = tarn;
        this.line = line;
        this.half = half;
        this.headFloor = headFloor;
        this.mouthFloor = mouthFloor;
        this.cirque = cirque;
        this.rise = rise;
        this.falls = falls;
        this.fallTo = fallTo;
        lip = line[line.Length - 1];
        length = FjordIsland.Length(line);
        float reach = Margin * half * (1f + CirqueWide);
        lo = hi = line[0];
        foreach (var p in line)
        {
            lo = Vector2.Min(lo, p);
            hi = Vector2.Max(hi, p);
        }
        if (falls)
        {
            lo = Vector2.Min(lo, fallTo);
            hi = Vector2.Max(hi, fallTo);
        }
        lo -= Vector2.one * reach;
        hi += Vector2.one * reach;
    }

    public bool Near(Vector2 q) => q.x >= lo.x && q.y >= lo.y && q.x <= hi.x && q.y <= hi.y;

    public float Floor(float s)
    {
        if (s < cirque) return headFloor - (tarn ? TarnDeep : -0.06f * (cirque - s)) * Mathf.Sin(Mathf.PI * Mathf.Clamp01(s / cirque));
        float t = Mathf.Clamp01((s - cirque) / Mathf.Max(1f, length - cirque));
        return headFloor + (mouthFloor - headFloor) * (1f - Mathf.Pow(1f - t, 1.7f));
    }

    public float HalfAt(float s) => half * (1f + CirqueWide * (1f - FjordGround.Ease(Mathf.Clamp01(s / (cirque * 1.7f)))));

    public float TarnLevel => headFloor - TarnBelow;

    public float Height(Vector2 q, out float wall, out Vector2 down, out float along, out float across)
    {
        across = Nearest(line, Warped(q), out along, out var at);
        float hw = HalfAt(along);
        float u = across / hw;
        float t = Mathf.Max(0f, (u - Flat) / (1f - Flat));
        wall = Mathf.Clamp01((t - 0.12f) / 0.3f) * Mathf.Clamp01(1.8f - t);
        down = across > 1e-3f ? (at - q) / across : Vector2.zero;
        return Floor(along) + rise * t * t;
    }

    public static Vector2 Warped(Vector2 q) => q + Bend * new Vector2(TestGround.Noise(q.x / 110f, q.y / 110f, 1741), TestGround.Noise(q.x / 110f + 5.3f, q.y / 110f, 1742));

    public float Gully(Vector2 q)
    {
        if (!falls) return 0f;
        float d = Segment(lip, fallTo, q);
        return d < GullyHalf ? GullyDeep * (1f - FjordGround.Ease(d / GullyHalf)) : 0f;
    }

    public bool Water(Vector2 q, float h)
    {
        if (!Near(q)) return false;
        float across = Nearest(line, Warped(q), out float along, out _);
        if (tarn && Mathf.Abs(h - TarnLevel) < 0.02f && along < cirque && across < HalfAt(along) * 0.95f) return true;
        if (along > cirque * 1.1f && across < StreamHalf && h > 0.2f) return true;
        return falls && h > 0.2f && Segment(lip, fallTo, q) < StreamHalf;
    }

    public bool InTarn(Vector2 q, float h, out float level)
    {
        level = TarnLevel;
        if (!tarn || h >= level) return false;
        float own = Height(q, out _, out _, out float along, out float across);
        return along < cirque && across < HalfAt(along) * 0.95f && own < level && h > own - 3f;
    }

    public static float Nearest(Vector2[] line, Vector2 p, out float along, out Vector2 at)
    {
        float best = float.MaxValue, run = 0f;
        along = 0f;
        at = line[0];
        for (int i = 0; i < line.Length - 1; i++)
        {
            var a = line[i];
            var ab = line[i + 1] - a;
            float l2 = ab.sqrMagnitude;
            float t = l2 > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / l2) : 0f;
            var c = a + ab * t;
            float d = (c - p).sqrMagnitude;
            float seg = Mathf.Sqrt(l2);
            if (d < best)
            {
                best = d;
                along = run + seg * t;
                at = c;
            }
            run += seg;
        }
        return Mathf.Sqrt(best);
    }

    public static float Segment(Vector2 a, Vector2 b, Vector2 p)
    {
        var ab = b - a;
        float l2 = ab.sqrMagnitude;
        float t = l2 > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / l2) : 0f;
        return Vector2.Distance(a + ab * t, p);
    }
}
