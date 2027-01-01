using System;
using System.Collections.Generic;
using UnityEngine;

// The steps of a path as they are seen (699), made from StepsLaid: the trodden earth between them (or the hewn rock itself), and what lies in it: rough logs held by pegs, squared timbers, slabs prised from the bed, logs the sea brought, held by stones; roots across the tread. Rounded by sums, worn hollow in the middle, mossed where no foot goes. One mesh in the world's frame. Each corner is told: r its own tone, g its moss, b how bare and trodden it is, a what it is (OfEarth, OfWood, OfStone, OfRoot), and its grain, the metres along and round the thing.
public sealed class StepsShapes : StepsSkin
{
    readonly StepsLaid laid;
    readonly bool afar;

    StepsShapes(StepsLaid laid, bool afar)
    {
        this.laid = laid;
        this.afar = afar;
    }

    public static StepsShapes Of(StepsLaid laid, float leaves = 0f)
    {
        var made = new StepsShapes(laid, false);
        foreach (var s in laid.stretches)
        {
            made.Ground(s);
            made.Lying(s, leaves);
        }
        return made;
    }

    public static StepsShapes Earth(StepsLaid laid, bool afar)
    {
        var made = new StepsShapes(laid, afar);
        foreach (var s in laid.stretches) made.Ground(s);
        return made;
    }

    public static StepsShapes Things(StepsLaid laid, bool afar, float leaves)
    {
        var made = new StepsShapes(laid, afar);
        foreach (var s in laid.stretches) made.Lying(s, leaves);
        return made;
    }

    void Lying(StepsStretch s, float leaves)
    {
        for (int n = 0; n < s.count; n++) Laid(s, laid.steps[s.first + n]);
        if (afar) return;
        if (laid.stuff == StepStuff.Logs || laid.stuff == StepStuff.Squared) Roots(s);
        if (leaves > 0f) Fallen(s, leaves);
    }

    float U(int k, int n) => Seeded.Unit(laid.seed + 77, k, n);

    Vector2 Where(StepsStretch s, float t, float across, out Vector2 ahead)
    {
        float along = s.up > 0 ? s.from + t : s.to - t;
        ahead = laid.Ahead(along) * s.up;
        var side = new Vector2(-ahead.y, ahead.x);
        var on = laid.Point(along);
        if (along < 0f || along > laid.length) on += laid.Ahead(along) * (along < 0f ? along : along - laid.length);
        return on + side * across;
    }

    float AlongOf(StepsStretch s, PathStep step) => s.up > 0 ? step.along - s.from : s.to - step.along;

    static readonly float[] Across = { 0f, 0.2f, 0.4f, 0.6f, 0.8f, 1f }, AcrossAfar = { 0f, 1f }, Out = { 0.22f, StepsLaid.Beside, StepsLaid.Beside + Hem, StepsLaid.Beside + Hem + 0.1f }, OutAfar = { StepsLaid.Beside, StepsLaid.Beside + Hem + 0.1f };
    public const float Hem = 0.75f, Laps = 0.012f, Tucked = 0.05f;

    float AcrossAt(StepsStretch s, float t, int c)
    {
        var (within, beyond) = afar ? (AcrossAfar, OutAfar) : (Across, Out);
        int k = Mathf.Abs(c);
        float edge = laid.SideAt(s, t, c < 0 ? -1 : 1), x = k < within.Length ? within[k] * edge : edge + beyond[k - within.Length];
        return c < 0 ? -x : x;
    }

    (List<float> rows, List<int> behind) Rows(StepsStretch s)
    {
        float long_ = s.to - s.from;
        var (rows, behind) = (new List<float> { -StepsLaid.RunsIn - Hem - 0.1f, -StepsLaid.RunsIn - Hem }, new List<int> { -1, -1 });
        for (int n = -1; n < s.count; n++)
        {
            float a = n < 0 ? -StepsLaid.RunsIn : AlongOf(s, laid.steps[s.first + n]), b = n + 1 < s.count ? AlongOf(s, laid.steps[s.first + n + 1]) : long_ + StepsLaid.RunsIn;
            int many = afar ? 1 : Mathf.Max(3, Mathf.CeilToInt((b - a) / 0.17f));
            for (int m = 0; m <= many; m++)
            {
                rows.Add(Mathf.Lerp(a + (n < 0 ? 0f : 0.012f), b - (n + 1 < s.count ? 0.02f : 0f), m / (float)many));
                behind.Add(n);
            }
        }
        rows.AddRange(new[] { long_ + StepsLaid.RunsIn + Hem, long_ + StepsLaid.RunsIn + Hem + 0.1f });
        behind.AddRange(new[] { s.count - 1, s.count - 1 });
        return (rows, behind);
    }

    void Ground(StepsStretch s)
    {
        var (rows, behind) = Rows(s);
        int half = afar ? AcrossAfar.Length + OutAfar.Length - 1 : Across.Length + Out.Length - 1, first = verts.Count, wide = 2 * half + 1;
        for (int r = 0; r < rows.Count; r++)
            for (int c = -half; c <= half; c++) Trodden(s, rows, behind, r, AcrossAt(s, rows[r], c), Mathf.Abs(c) == half || r == 0 || r == rows.Count - 1);
        for (int r = 0; r + 1 < rows.Count; r++)
            for (int c = 0; c + 1 < wide; c++)
            {
                int a = first + r * wide + c, b = a + 1, d = a + wide, e = d + 1;
                Tri(a, d, b);
                Tri(b, d, e);
            }
        FacingUp(first);
        Settled(first);
    }

    void Trodden(StepsStretch s, List<float> rows, List<int> behind, int r, float x, bool hem)
    {
        bool rock = laid.stuff == StepStuff.Hewn, risen = behind[r] >= 0 && r > 0 && behind[r - 1] != behind[r];
        float t = rows[r], edge = laid.SideAt(s, t, x < 0f ? -1 : 1), shifted = t + Shift(s, t, behind[r], x);
        var at = Where(s, shifted, x, out _);
        float share = laid.Blend(s, t, x), own = laid.ground(at), high = Mathf.Lerp(own + Laps, laid.Earth(s, shifted + (risen ? 0.002f : 0f), x), share);
        float others = share <= 0f ? laid.Under(at) : 0f;
        if (hem || others > 0f) high = own - others - Tucked;
        if (behind[r] >= 0) high += laid.Spilt(s, laid.steps[s.first + behind[r]], shifted, x) * share;
        float bumps = Rough(new Vector3(at.x, high * 0.6f, at.y), rock ? 0.35f : 0.22f) * (rock ? 0.03f : 0.014f) * share;
        float trodden = Mathf.Clamp01(1.15f - Mathf.Abs(x) / edge) * share * Mathf.Lerp(0.55f, 1f, laid.used);
        float moss = laid.age * Mathf.Clamp01(Mathf.Abs(x) / edge * 1.7f - 0.75f) * Mathf.Clamp01(0.6f + Wavers(at.x * 2.1f, 3f, at.y * 2.1f)) * share;
        Corner(new Vector3(at.x, high + bumps, at.y), new Color(0.5f + 0.4f * Wavers(at.x * 0.9f, 7f, at.y * 0.9f), rock ? moss : moss * 0.5f, trodden, rock ? OfStone : OfEarth), new Vector2(x, t));
    }

    float Shift(StepsStretch s, float t, int n, float across)
    {
        float a = 0f, b = 0f, share = 0f;
        if (n >= 0) a = StepsLaid.Front(laid.steps[s.first + n], across);
        if (n + 1 < s.count) b = StepsLaid.Front(laid.steps[s.first + n + 1], across);
        float from = n >= 0 ? AlongOf(s, laid.steps[s.first + n]) : t - 1f, to = n + 1 < s.count ? AlongOf(s, laid.steps[s.first + n + 1]) : t + 1f;
        if (to > from) share = Mathf.Clamp01((t - from) / (to - from));
        return Mathf.Lerp(a, b, share);
    }

    void Laid(StepsStretch s, PathStep step)
    {
        if (afar)
        {
            Afar(s, step);
            return;
        }
        switch (laid.stuff)
        {
            case StepStuff.Logs: Log(s, step); break;
            case StepStuff.Squared: Timbers(s, step); break;
            case StepStuff.Slabs: Slabs(s, step); break;
            case StepStuff.Drift: Drifted(s, step); break;
        }
    }

    Vector3 Lies(StepsStretch s, PathStep step, float across, float back, float below)
    {
        var at = Where(s, AlongOf(s, step) + StepsLaid.Front(step, across) + back, across, out _);
        return new Vector3(at.x, step.top + step.leans * across - below, at.y);
    }

    void Log(StepsStretch s, PathStep step)
    {
        float rise = step.top - step.foot, thick = Mathf.Clamp(rise * 0.5f + 0.035f, 0.075f, 0.125f) * Mathf.Lerp(0.9f, 1.1f, U(step.k, 21));
        float half = step.half + Mathf.Lerp(0.04f, 0.2f, U(step.k, 22)), taper = (U(step.k, 23) - 0.5f) * 0.3f;
        var line = new List<Vector3>();
        var wide = new List<float>();
        const int Many = 9;
        for (int i = 0; i <= Many; i++)
        {
            float u = i / (float)Many * 2f - 1f, x = u * half, girth = thick * (1f + taper * u);
            line.Add(Lies(s, step, x, girth * 0.9f - 0.05f, girth + (step.slipped ? 0.02f : 0f)) + Vector3.up * (0.02f * Wavers(step.k * 3.1f, u * 1.6f, 2f)));
            wide.Add(girth);
        }
        Rounded(laid, line, wide, 12, 2f, step, OfWood, 0.4f + 0.45f * U(step.k, 24), 0.09f);
        for (int side = -1; side <= 1; side += 2)
        {
            if (step.slipped && side > 0) continue;
            float x = side * half * Mathf.Lerp(0.62f, 0.8f, U(step.k, 25 + side));
            Peg(Lies(s, step, x, -0.035f, 0f), Where(s, 0f, 0f, out _), rise, step.k * 2 + (side > 0 ? 1 : 0));
        }
    }

    void Peg(Vector3 at, Vector2 _, float rise, int k)
    {
        float over = Mathf.Lerp(-0.02f, 0.05f, U(k, 31));
        var leans = new Vector3((U(k, 32) - 0.5f) * 0.1f, 0f, (U(k, 33) - 0.5f) * 0.1f);
        var line = new List<Vector3> { at - Vector3.up * (rise + 0.12f) - leans, at + Vector3.up * over };
        var wide = new List<float> { 0.026f, 0.031f };
        Rounded(laid, line, wide, 7, 2f, new PathStep { k = k + 900, half = 1f, own = 0.5f }, OfRoot, 0.6f, 0.05f);
    }

    void Timbers(StepsStretch s, PathStep step)
    {
        float rise = step.top - step.foot, half = step.half + 0.05f, high = rise * 0.5f + 0.05f, from = -half * Mathf.Lerp(0.88f, 1.12f, U(step.k, 40)), to = half * Mathf.Lerp(0.88f, 1.12f, U(step.k, 43));
        int many = Pieces(step);
        for (int n = 0; n < many; n++)
        {
            float cut = n == many - 1 ? to : Mathf.Lerp(from, to, Mathf.Lerp(0.3f, 0.7f, U(step.k, 42 + n)) / (many - n - 1f));
            Timber(s, step, from, cut - (n == many - 1 ? 0f : Mathf.Lerp(0.004f, 0.035f, U(step.k, 48 + n))), high * Mathf.Lerp(0.88f, 1.08f, U(step.k, 45 + n)), step.k * 3 + n);
            from = cut + 0.006f;
        }
        for (int side = -1; side <= 1; side += 2)
            if (U(step.k, 44 + side) < 0.22f) Peg(Lies(s, step, side * half * 0.7f, -0.03f, 0.03f), Vector2.zero, rise, step.k * 2 + (side > 0 ? 1 : 0));
    }

    int Pieces(PathStep step)
    {
        float roll = U(step.k, 41);
        return step.half < 0.45f ? 1 : roll < 0.2f ? 1 : roll < 0.8f || step.half < 0.75f ? 2 : 3;
    }

    void Timber(StepsStretch s, PathStep step, float from, float to, float high, int k)
    {
        var line = new List<Vector3>();
        var wide = new List<float>();
        int many = Mathf.Max(4, Mathf.CeilToInt((to - from) / 0.16f));
        float middle = (from + to) * 0.5f, sinks = 0.045f * U(k, 451) * U(k, 452), tips = (U(k, 453) - 0.5f) * 0.06f, back = (U(k, 461) - 0.5f) * 0.07f, skews = (U(k, 462) - 0.5f) * 0.11f;
        for (int i = 0; i <= many; i++)
        {
            float x = Mathf.Lerp(from, to, i / (float)many), u = i / (float)many * 2f - 1f;
            line.Add(Lies(s, step, x, high * 0.95f - 0.055f + back + skews * (x - middle), high + sinks - tips * (x - middle) + 0.014f * u * u));
            wide.Add(high);
        }
        Rounded(laid, line, wide, 14, Mathf.Lerp(4.5f, 8f, U(k, 463)), new PathStep { k = k, own = U(k, 464), half = step.half }, OfWood, 0.15f + 0.7f * U(k, 471), 0.06f);
    }

    void Afar(StepsStretch s, PathStep step)
    {
        if (laid.stuff == StepStuff.Hewn) return;
        bool stone = laid.stuff == StepStuff.Slabs;
        float rise = step.top - step.foot, half = step.half + 0.05f, deep = stone ? 0.5f : 2f * Mathf.Clamp(rise * 0.5f + 0.035f, 0.07f, 0.13f);
        int many = stone || laid.stuff == StepStuff.Squared ? Mathf.Min(Pieces(step), 2) : 1;
        for (int n = 0; n < many; n++)
        {
            float from = Mathf.Lerp(-half, half, n / (float)many) + 0.01f, to = Mathf.Lerp(-half, half, (n + 1f) / many) - 0.01f;
            int first = verts.Count, k = step.k * 3 + n;
            float lower = 0.02f * U(k, 451);
            var told = new Color(0.2f + 0.6f * U(k, 471), laid.age * 0.35f, 0.6f * laid.used, stone ? OfStone : OfWood);
            foreach (var (x, back, below) in new[] { (from, -0.02f, rise + 0.05f), (to, -0.02f, rise + 0.05f), (from, 0f, 0.012f), (to, 0f, 0.012f), (from, deep, 0.012f), (to, deep, 0.012f), (from, deep, rise), (to, deep, rise) })
                Corner(Lies(s, step, x, back, below + lower), told, new Vector2(x, back + below));
            foreach (var (a, b, c, d) in new[] { (0, 1, 2, 3), (2, 3, 4, 5), (0, 2, 6, 4), (3, 1, 5, 7) })
            {
                Tri(first + a, first + c, first + b);
                Tri(first + b, first + c, first + d);
            }
            FacingUp(first);
            Settled(first);
        }
    }

    void Fallen(StepsStretch s, float leaves)
    {
        float long_ = s.to - s.from;
        int many = Mathf.RoundToInt(long_ * 24f * leaves);
        for (int k = 0; k < many; k++)
        {
            float t = U(k, 201) * long_, side = U(k, 202) * 2f - 1f, x = side * Mathf.Lerp(Mathf.Abs(side), 1f, 0.45f) * laid.HalfAt(s.up > 0 ? s.from + t : s.to - t) * 1.2f;
            int at = laid.StepAt(s, t, x);
            if (at >= 0 && U(k, 203) < 0.5f)
            {
                var step = laid.steps[at];
                t = AlongOf(s, step) + StepsLaid.Front(step, x) + Mathf.Lerp(0.55f, 0.93f, U(k, 204)) * step.tread;
            }
            if (t > long_ - 0.05f) continue;
            Leaf(s, t, x, Mathf.Lerp(0.016f, 0.036f, U(k, 205)), k);
        }
    }

    void Leaf(StepsStretch s, float t, float x, float size, int k)
    {
        float turn = U(k, 206) * Mathf.PI * 2f, lifts = Mathf.Lerp(0.004f, 0.022f, U(k, 207)), c = Mathf.Cos(turn), n = Mathf.Sin(turn), stands = laid.Top(s, t, x) + laid.SpiltAt(s, t, x);
        int first = verts.Count;
        var told = new Color(U(k, 208), 0f, 0f, OfLeaf);
        foreach (var (a, b, up) in new[] { (-1.25f, 0f, 0.3f), (-0.1f, 0.5f, 1f), (-0.15f, -0.46f, 0.8f), (1.1f, 0f, 0.2f) })
        {
            float along = t + (a * c - b * n) * size, across = x + (a * n + b * c) * size;
            var on = Where(s, along, across, out _);
            Corner(new Vector3(on.x, stands + 0.006f + lifts * up, on.y), told, new Vector2(a, b));
        }
        Tri(first, first + 1, first + 2);
        Tri(first + 1, first + 3, first + 2);
        FacingUp(first);
        Settled(first);
    }

    void Drifted(StepsStretch s, PathStep step)
    {
        float rise = step.top - step.foot, thick = Mathf.Clamp(rise * 0.5f + 0.03f, 0.07f, 0.12f), half = step.half + Mathf.Lerp(0.1f, 0.45f, U(step.k, 51));
        float bend = (U(step.k, 52) - 0.5f) * 0.16f, thin = U(step.k, 53) < 0.5f ? 1f : -1f;
        var line = new List<Vector3>();
        var wide = new List<float>();
        const int Many = 11;
        for (int i = 0; i <= Many; i++)
        {
            float u = i / (float)Many * 2f - 1f, girth = thick * Mathf.Lerp(1f, 0.55f, 0.5f + 0.5f * u * thin);
            line.Add(Lies(s, step, u * half, thick * 0.9f + bend * (u * u - 0.3f), girth + 0.05f * Mathf.Max(Mathf.Abs(u) - 0.75f, 0f)));
            wide.Add(girth);
        }
        Rounded(laid, line, wide, 11, 2f, step, OfWood, 0.55f + 0.4f * U(step.k, 54), 0.12f);
        if (U(step.k, 55) < 0.4f)
        {
            float u = thin * 0.55f;
            var root = Lies(s, step, u * half, thick * 0.9f, thick);
            Rounded(laid, new List<Vector3> { root, root + new Vector3(U(step.k, 56) - 0.5f, 0.5f, U(step.k, 57) - 0.5f).normalized * (thick + 0.12f) }, new List<float> { thick * 0.4f, thick * 0.22f }, 7, 2f, step, OfWood, 0.7f, 0.1f);
        }
        for (int side = -1; side <= 1; side += 2)
        {
            float size = Mathf.Lerp(0.1f, 0.19f, U(step.k, 58 + side));
            Boulder(Lies(s, step, side * step.half * Mathf.Lerp(0.8f, 1.02f, U(step.k, 60 + side)), -0.6f * size, rise * 0.9f), size, step.k * 2 + side);
        }
    }

    void Boulder(Vector3 at, float size, int k)
    {
        var shape = new List<Vector2>();
        for (int j = 0; j < 9; j++)
        {
            float turn = j * Mathf.PI * 2f / 9f, far = size * Mathf.Lerp(0.8f, 1.15f, U(k + 300, j));
            shape.Add(new Vector2(Mathf.Cos(turn) * far, Mathf.Sin(turn) * far * 0.8f));
        }
        Slab(laid, at + Vector3.up * size * 0.5f, new Vector2(1f, 0f), shape, size * 1.2f, 0.45f, Vector2.zero, k + 300, 0.5f, 0f);
    }

    void Slabs(StepsStretch s, PathStep step)
    {
        float half = step.half + 0.08f, rise = step.top - step.foot;
        int many = half > 0.62f && U(step.k, 61) < 0.62f ? 2 : 1;
        if (half > 1.05f) many = 2 + (U(step.k, 62) < 0.4f ? 1 : 0);
        float from = -half;
        for (int n = 0; n < many; n++)
        {
            float share = n == many - 1 ? 1f : (n + Mathf.Lerp(0.72f, 1.28f, U(step.k, 63 + n))) / many, to = Mathf.Lerp(-half, half, share);
            Prised(s, step, from, to - (n == many - 1 ? 0f : 0.025f), rise, step.k * 4 + n);
            from = to + 0.015f;
        }
        if (U(step.k, 67) < 0.3f)
        {
            float side = U(step.k, 68) < 0.5f ? -1f : 1f, size = Mathf.Lerp(0.09f, 0.2f, U(step.k, 69));
            Boulder(Lies(s, step, side * (half + size * 0.7f), 0.1f, rise * 0.6f), size, step.k + 40);
        }
    }

    void Prised(StepsStretch s, PathStep step, float from, float to, float rise, int k)
    {
        float deep = Mathf.Min(Mathf.Lerp(0.52f, 0.82f, U(k, 71)), Mathf.Max(step.tread + 0.12f, 0.4f)), wide = to - from, middle = (from + to) * 0.5f;
        const int Side = 5, End = 3;
        var shape = new List<Vector2>();
        float skew = (U(k, 72) - 0.5f) * 0.12f;
        for (int e = 0; e < 4; e++)
        {
            int many = e % 2 == 0 ? Side : End;
            for (int j = 0; j < many; j++)
            {
                float u = j / (float)many * 2f - 1f, x = e == 0 ? u : e == 1 ? 1f : e == 2 ? -u : -1f, y = e == 0 ? -1f : e == 1 ? u : e == 2 ? 1f : -u;
                float corner = Mathf.Abs(x * y), pulled = 1f - 0.1f * corner * corner * Mathf.Lerp(0.4f, 1.9f, U(k, 73 + e));
                float jag = (U(k, 80 + e * 8 + j) - 0.5f) * (e == 0 ? 0.045f : 0.085f);
                shape.Add(new Vector2(x * wide * 0.5f * pulled + (e % 2 == 1 ? jag : 0f), y * deep * 0.5f * pulled + skew * x * 0.5f + (e % 2 == 0 ? jag : 0f)));
            }
        }
        var at = Where(s, AlongOf(s, step) + StepsLaid.Front(step, middle) + deep * 0.5f - 0.03f, middle, out var ahead);
        float lower = (U(k, 76) - 0.3f) * 0.045f + (step.slipped ? 0.02f : 0f);
        var tilt = new Vector2(step.leans + (U(k, 77) - 0.5f) * 0.1f, (U(k, 78) - 0.35f) * 0.07f);
        Slab(laid, new Vector3(at.x, step.top + step.leans * middle - lower, at.y), ahead, shape, rise + 0.06f, 0.028f, tilt, k, step.half, middle);
    }

    void Roots(StepsStretch s)
    {
        float long_ = s.to - s.from;
        for (int k = 0; k * 1.7f < long_; k++)
        {
            if (U(k, 101) > 0.42f + 0.2f * laid.age) continue;
            float t = (k + U(k, 102)) * 1.7f, slant = (U(k, 103) - 0.5f) * 0.7f, reach = laid.HalfAt(s.up > 0 ? s.from + t : s.to - t) * Mathf.Lerp(0.9f, 1.35f, U(k, 104)), from = U(k, 105) < 0.5f ? -1f : 1f, thick = Mathf.Lerp(0.018f, 0.04f, U(k, 106));
            var line = new List<Vector3>();
            var wide = new List<float>();
            for (int i = 0; i <= 9; i++)
            {
                float u = i / 9f, x = from * reach * (1f - 1.5f * u), on = Mathf.Clamp(t + slant * u + 0.07f * Wavers(k * 5f, u * 4f, 1f), 0.05f, long_ - 0.05f);
                var at = Where(s, on, x, out _);
                float share = laid.Blend(s, on, x);
                line.Add(new Vector3(at.x, Mathf.Lerp(laid.ground(at), laid.Earth(s, on, x), share) + thick * (0.3f * Wavers(k, u * 5f, 3f) + 0.1f - (u > 0.85f ? 1.4f : 0f)), at.y));
                wide.Add(thick * (1f - 0.6f * u));
            }
            Rounded(laid, line, wide, 7, 2f, new PathStep { k = k + 700, half = 1f, own = 0.3f }, OfRoot, 0.35f, 0.15f);
        }
    }
}
