using System;
using System.Collections.Generic;
using UnityEngine;

// The steps of a path where it climbs (699), as numbers: where each lies, how high, how deep, how it leans, and how the earth lies behind it. Nothing is laid over the ground: each step stands where the ground has climbed by that step's own height, the earth is trodden level behind it, and the sides are dug into the banks. No two are alike, by a fixed hash. Height says what a foot stands on, Under how far the land's own mesh must keep below it. StepsShapes makes them to be seen.
public struct PathStep
{
    public float along, foot, top, tread, half, turned, leans, bow, own;
    public int k;
    public bool slipped;
}

public struct StepsStretch
{
    public float from, to;
    public int up, first, count;
}

public sealed class StepsLaid
{
    public const float Fine = 0.1f, LeastSlope = 0.17f, LeastClimb = 0.3f, Beside = 0.5f, TreadClimbs = 0.045f, MostRise = 0.25f, RunsIn = 0.6f;
    const int Salt = 6990;

    public readonly WornPath path;
    public readonly StepStuff stuff;
    public readonly StepSizes sizes;
    public readonly float age, used, length;
    public readonly int seed;
    public readonly List<PathStep> steps = new();
    public readonly List<StepsStretch> stretches = new();
    public readonly Func<Vector2, float> ground;
    readonly List<Vector2> fine;
    readonly List<float> smooth = new();
    readonly float every, fromSlope, ledIn;

    public StepsLaid(WornPath path, Func<Vector2, float> ground, StepStuff stuff, float age, float used, float fromSlope = LeastSlope, float ledIn = 0f)
    {
        this.fromSlope = fromSlope;
        this.ledIn = ledIn;
        this.path = path;
        this.ground = ground;
        this.stuff = stuff;
        this.age = age;
        this.used = used;
        seed = path.seed + Salt;
        sizes = StepSizes.Of(stuff);
        fine = StepsWay.Evenly(path.line, Fine);
        float whole = 0f;
        for (int i = 1; i < fine.Count; i++) whole += (fine[i] - fine[i - 1]).magnitude;
        length = whole;
        every = whole / Mathf.Max(fine.Count - 1, 1);
        Smoothed();
        Stretched();
    }

    float U(int k, int n) => Seeded.Unit(seed, k, n);

    void Smoothed()
    {
        var raw = new float[fine.Count];
        for (int i = 0; i < fine.Count; i++) raw[i] = ground(fine[i]);
        for (int i = 0; i < fine.Count; i++)
        {
            int reach = Mathf.Min(4, Mathf.Min(i, fine.Count - 1 - i));
            float sum = 0f;
            for (int j = -reach; j <= reach; j++) sum += raw[i + j];
            smooth.Add(sum / (2 * reach + 1));
        }
    }

    public float Rises(float along)
    {
        float t = Mathf.Clamp(along / every, 0f, fine.Count - 1.001f);
        int i = Mathf.FloorToInt(t);
        return Mathf.Lerp(smooth[i], smooth[i + 1], t - i);
    }

    public Vector2 Point(float along)
    {
        float t = Mathf.Clamp(along / every, 0f, fine.Count - 1.001f);
        int i = Mathf.FloorToInt(t);
        return Vector2.Lerp(fine[i], fine[i + 1], t - i);
    }

    public Vector2 Ahead(float along)
    {
        var way = Point(Mathf.Min(along + 0.3f, length)) - Point(Mathf.Max(along - 0.3f, 0f));
        return way.normalized;
    }

    public float HalfAt(float along)
    {
        float t = Mathf.Clamp01(along / Mathf.Max(length, 1e-4f)) * (path.halfWide.Count - 1);
        int i = Mathf.Min(Mathf.FloorToInt(t), path.halfWide.Count - 1), j = Mathf.Min(i + 1, path.halfWide.Count - 1);
        return Mathf.Lerp(path.halfWide[i], path.halfWide[j], t - i);
    }

    float SlopeAt(int i)
    {
        int a = Mathf.Max(i - 5, 0), b = Mathf.Min(i + 5, fine.Count - 1);
        return (smooth[b] - smooth[a]) / Mathf.Max((b - a) * every, 1e-4f);
    }

    void Stretched()
    {
        int i = Mathf.CeilToInt(ledIn / every), end = fine.Count - i;
        while (i < end)
        {
            float slope = SlopeAt(i);
            if (Mathf.Abs(slope) < fromSlope)
            {
                i++;
                continue;
            }
            int up = slope > 0f ? 1 : -1, j = i, flat = 0;
            while (j + 1 < end && flat < 12)
            {
                j++;
                flat = SlopeAt(j) * up < fromSlope ? flat + 1 : 0;
            }
            j -= flat;
            if (Mathf.Abs(smooth[j] - smooth[i]) >= LeastClimb) Climbs(i * every, j * every, up);
            i = j + 1;
        }
    }

    float Uphill(StepsStretch s, float t) => Rises(s.up > 0 ? s.from + t : s.to - t);

    void Climbs(float from, float to, int up)
    {
        var s = new StepsStretch { from = from, to = to, up = up, first = steps.Count };
        float long_ = to - from, level = Uphill(s, 0f), t = 0.05f, last = 0f;
        float end = Uphill(s, long_);
        int slippedAt = -5;
        while (t < long_)
        {
            int k = steps.Count;
            float rise = Mathf.Lerp(sizes.leastRise, sizes.mostRise, 0.5f * U(k, 1) + 0.5f * U(k, 2));
            float least = steps.Count == s.first ? 0.02f : sizes.leastTread + 0.08f * U(k, 3) * U(k, 4);
            t = Mathf.Max(t, last + least);
            while (t < long_ && Uphill(s, t) - Tread(level, t - last) < rise * 0.96f) t += 0.02f;
            if (t >= long_) break;
            float foot = Tread(level, t - last), top = Mathf.Min(Mathf.Max(Uphill(s, t), foot + sizes.leastRise * 0.8f), foot + MostRise);
            if (end - top < 0.05f) top = Mathf.Max(end, foot + 0.07f);
            float along = up > 0 ? from + t : to - t;
            bool slips = k - slippedAt > 4 && U(k, 5) < 0.025f + 0.09f * age;
            if (slips) slippedAt = k;
            if (k > s.first)
            {
                var before = steps[k - 1];
                before.tread = t - last;
                steps[k - 1] = before;
            }
            steps.Add(new PathStep
            {
                k = k,
                along = along,
                foot = foot,
                top = top,
                tread = Mathf.Max(long_ - t, sizes.leastTread),
                half = HalfAt(along) * Mathf.Lerp(0.84f, 1.14f, U(k, 6)),
                turned = (U(k, 7) - 0.5f) * (slips ? 0.34f : 0.17f),
                leans = (U(k, 8) - 0.5f) * (slips ? 0.09f : 0.045f),
                bow = (U(k, 9) - 0.5f) * 0.09f,
                own = U(k, 10),
                slipped = slips,
            });
            level = top;
            last = t;
            t += 0.02f;
        }
        s.count = steps.Count - s.first;
        if (s.count > 0) stretches.Add(s);
    }

    static float Tread(float level, float gone) => level + TreadClimbs * Mathf.Min(gone, 1.2f);

    public static float Front(PathStep s, float across)
    {
        float within = Mathf.Clamp(across, -s.half, s.half);
        return s.turned * within + s.bow * (1f - 2f * Mathf.Abs(within) / Mathf.Max(s.half, 0.1f));
    }

    float Along(StepsStretch s, PathStep step) => s.up > 0 ? step.along - s.from : s.to - step.along;

    public int StepAt(StepsStretch s, float t, float across)
    {
        int found = -1;
        for (int n = 0; n < s.count; n++)
        {
            var step = steps[s.first + n];
            if (Along(s, step) + Front(step, across) > t) break;
            found = s.first + n;
        }
        return found;
    }

    public float Hollow(PathStep s, float across)
    {
        float middle = stuff == StepStuff.Hewn ? (s.k % 2 == 0 ? 0.22f : -0.22f) * s.half : (s.own - 0.5f) * 0.3f * s.half;
        float x = Mathf.Clamp((across - middle) / (0.72f * s.half), -1f, 1f);
        return (1f - x * x) * (1f - x * x) * Mathf.Lerp(0.25f, 1f, 0.35f * age + 0.65f * used);
    }

    public float Earth(StepsStretch s, float t, float across)
    {
        int k = StepAt(s, t, across);
        if (k < 0) return Uphill(s, t) - 0.02f;
        var step = steps[k];
        float gone = Mathf.Max(t - Along(s, step) - Front(step, across), 0f), level = Tread(step.top, gone), lean = step.leans * across;
        float hollow = Hollow(step, across), scoop = Mathf.Clamp01(gone / 0.1f) * Mathf.Clamp01(1.25f - gone / Mathf.Max(step.tread, 0.3f));
        float bed = sizes.deep > 0f ? 0.05f * Mathf.Clamp01((sizes.deep * 0.92f - gone) / 0.05f) : 0f, eased = k == s.first + s.count - 1 ? Mathf.Clamp01((t - Along(s, step) - 0.5f) / 0.8f) : 0f;
        return Mathf.Lerp(level + lean - sizes.proud - sizes.dips * hollow * scoop - bed, Uphill(s, t), eased);
    }

    public float Spilt(StepsStretch s, PathStep step, float t, float across)
    {
        if (sizes.deep <= 0f) return 0f;
        float gone = t - Along(s, step) - Front(step, across), side = Mathf.Abs(across) / Mathf.Max(step.half, 0.2f), kept = 0.5f + 0.5f * StepsSkin.Wavers(step.k * 3.7f + across * 2.3f, gone * 3f, step.own * 40f);
        float lies = Mathf.Clamp01((kept + 0.55f * side * side - 0.62f - 0.25f * used * (1f - side)) * 4f) * Mathf.Clamp01((gone / Mathf.Max(sizes.deep, 0.1f) - 0.3f) * 4f);
        return lies * (sizes.proud + 0.05f + 0.012f * kept) * Mathf.Clamp01((sizes.deep + 0.1f - gone) / 0.1f);
    }

    public float SpiltAt(StepsStretch s, float t, float across)
    {
        int k = StepAt(s, t, across);
        return k < 0 ? 0f : Mathf.Max(0f, Earth(s, t, across) + Spilt(s, steps[k], t, across) - Top(s, t, across));
    }

    public float Top(StepsStretch s, float t, float across)
    {
        int k = StepAt(s, t, across);
        float earth = Earth(s, t, across);
        if (k < 0) return earth;
        var step = steps[k];
        float gone = t - Along(s, step) - Front(step, across);
        return gone < sizes.deep && Mathf.Abs(across) < step.half ? Mathf.Max(earth, step.top + step.leans * across - 0.4f * sizes.dips * Hollow(step, across)) : earth;
    }

    public bool Beneath(Vector2 at, out StepsStretch stretch, out float t, out float across)
    {
        stretch = default;
        t = 0f;
        across = 0f;
        float best = 4f;
        foreach (var s in stretches)
        {
            int a = Mathf.Max(Mathf.FloorToInt((s.from - RunsIn) / every), 0), b = Mathf.Min(Mathf.CeilToInt((s.to + RunsIn) / every), fine.Count - 1);
            for (int i = a; i < b; i++)
            {
                var way = fine[i + 1] - fine[i];
                float u = Mathf.Clamp(Vector2.Dot(at - fine[i], way) / Mathf.Max(way.sqrMagnitude, 1e-8f), i == 0 ? -40f : 0f, i == fine.Count - 2 ? 41f : 1f);
                var off = at - (fine[i] + way * u);
                float far = off.magnitude;
                if (far >= best) continue;
                best = far;
                stretch = s;
                float along = (i + u) * every;
                t = s.up > 0 ? along - s.from : s.to - along;
                across = (way.x * off.y - way.y * off.x >= 0f ? far : -far) * s.up;
            }
        }
        return best < 4f;
    }

    public float SideAt(StepsStretch s, float t, int side)
    {
        float half = HalfAt(s.up > 0 ? s.from + t : s.to - t), n = t / 0.55f + 40f * side;
        int i = Mathf.FloorToInt(n);
        float f = n - i;
        f = f * f * (3f - 2f * f);
        return half * (0.9f + 0.2f * Mathf.Lerp(U(i + 500, 11), U(i + 501, 11), f));
    }

    public float Ends(StepsStretch s, float t)
    {
        float long_ = s.to - s.from;
        return Mathf.Clamp01((t + RunsIn) / RunsIn) * Mathf.Clamp01((long_ + RunsIn - t) / RunsIn);
    }

    public float Blend(StepsStretch s, float t, float across)
    {
        float edge = SideAt(s, t, across < 0f ? -1 : 1), out_ = Mathf.Clamp01((Mathf.Abs(across) - edge) / Beside);
        return (1f - out_ * out_ * (3f - 2f * out_)) * Ends(s, t);
    }

    public float Bared(Vector2 at)
    {
        if (!Beneath(at, out var s, out float t, out float across)) return 0f;
        float worn = Blend(s, t, across) + 0.3f * StepsSkin.Wavers(at.x * 2.7f, 11f, at.y * 2.7f);
        return Mathf.Clamp01((worn - 0.02f) * 4f);
    }

    public float Height(Vector2 at)
    {
        float own = ground(at);
        if (!Beneath(at, out var s, out float t, out float across)) return own;
        float share = Blend(s, t, across);
        return share <= 0f ? own : Mathf.Lerp(own, Top(s, t, across), share);
    }

    public float Under(Vector2 at)
    {
        if (!Beneath(at, out var s, out float t, out float across)) return 0f;
        float share = Blend(s, t, across);
        if (share <= 0f) return 0f;
        return Mathf.Max(0f, ground(at) - Mathf.Lerp(ground(at), Earth(s, t, across), share)) + 0.3f * Mathf.Clamp01(share * 1.6f - 0.35f);
    }
}
