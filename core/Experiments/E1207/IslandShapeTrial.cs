// IslandShape's own natural ground copied for #1207, for an island with no grown land and no works: as the game makes it, or with its beaches put in the bays its outline already has (biggest first) and its cliffs on the points, or that and each beach's bay bent into a half-heart, a log spiral tight in the lee of the headland the belt wind comes past.
using System.Collections.Generic;
using UnityEngine;

public enum CoastMode
{
    Game,
    Placed,
    HalfHeart,
}

public sealed class Bay
{
    public int from, to;
    public Vector2 updrift, downdrift;
    public float bearing, halfArc, peakAt, score;
    public bool found;
    public List<Vector2> curve = new();
    public Vector2 along, landward;
    public float width;
    public const int Bins = 64;
    public readonly float[] shore = new float[Bins + 1], shift = new float[Bins + 1];

    public float Shift(float t) => At(shift, t);

    public float ShoreAt(float t) => At(shore, t);

    static float At(float[] v, float t)
    {
        if (t <= 0f || t >= 1f) return 0f;
        float x = t * Bins;
        int k = Mathf.Min((int)x, Bins - 1);
        return Mathf.Lerp(v[k], v[k + 1], x - k);
    }
}

public sealed class IslandShapeTrial
{
    public const float BeachFrom = 0.6f, BeachPast = 1f, CliffSoft = 0.08f, DeepestOfRadius = 0.12f, SmallestRadius = 60f, LeeSoft = 0.08f;
    public static readonly Vector2 PeakAt = new Vector2(0.22f, 0.38f);
    public static readonly Vector2 DeepestShare = new Vector2(0.2f, 0.32f);

    public readonly IslandShape shape;
    public readonly IslandRecipe recipe;
    public readonly CoastMode mode;
    public readonly Shore shore;
    public readonly List<Bay> bays = new();
    public readonly float[] beachBearings;
    public readonly float cliffShare;
    readonly float cliffFrom;
    readonly Vector2 noiseAt, ridgeWay, bayAt;
    readonly float bayRadius;
    readonly List<Vector3> spires = new();

    public IslandShapeTrial(IslandShape shape, CoastMode mode, Vector2 windToward, Shore read = null)
    {
        this.shape = shape;
        this.mode = mode;
        recipe = shape.recipe;
        noiseAt = new Vector2(P(100) * 5000f, P(101) * 5000f);
        float ridge = P(102) * Mathf.PI;
        ridgeWay = new Vector2(Mathf.Cos(ridge), Mathf.Sin(ridge));
        float bay = P(103) * Mathf.PI * 2f;
        bayRadius = recipe.radius * 0.62f;
        bayAt = new Vector2(Mathf.Cos(bay), Mathf.Sin(bay)) * recipe.radius * 0.66f;
        if (recipe.form == Landform.Spires)
        {
            int n = 4 + (int)(float)(P(120) * 6f);
            for (int k = 0; k < n; k++)
            {
                float a = P(121 + k * 3) * Mathf.PI * 2f, d = Mathf.Sqrt(P(122 + k * 3)) * 0.7f;
                spires.Add(new Vector3(Mathf.Cos(a) * d, Mathf.Sin(a) * d, Mathf.Lerp(0.45f, 1f, P(123 + k * 3))));
            }
        }
        int hits = 0;
        for (int b = 0; b < 360; b++)
            if (GameCliffOnBearing(b) > 0.5f) hits++;
        cliffShare = recipe.cliffs <= 0f ? 0f : hits / 360f;
        if (mode == CoastMode.Game || recipe.radius < SmallestRadius)
        {
            this.mode = CoastMode.Game;
            beachBearings = (float[])shape.beachBearings.Clone();
            return;
        }
        shore = read ?? ReadShore(shape);
        FindBays(windToward);
        beachBearings = new float[bays.Count];
        for (int k = 0; k < bays.Count; k++) beachBearings[k] = bays[k].bearing;
        var stands = new List<float>();
        for (int b = 0; b < 360; b++) stands.Add(shore.StandOnBearing(b));
        stands.Sort();
        cliffFrom = cliffShare <= 0f ? float.PositiveInfinity : stands[Mathf.Clamp(Mathf.RoundToInt((1f - cliffShare) * 360f), 0, 359)];
    }

    public static float Scale(IslandRecipe r) => Mathf.Clamp(r.radius * 0.45f, 30f, 150f);

    public static float Grid(IslandRecipe r) => Mathf.Clamp(r.radius / 60f, 1.5f, 6f);

    public static Shore ReadShore(IslandShape shape) => new Shore(p => shape.Inland(p, out _), shape.recipe.OwnLandReach * 1.1f + 20f, Grid(shape.recipe), Scale(shape.recipe));

    float P(int k) => Seeded.Plan(recipe.seed, k);

    void FindBays(Vector2 wind)
    {
        int n = shore.line.Count, k = Mathf.Max(2, Mathf.RoundToInt(shore.scale / shore.step));
        var taken = new bool[n];
        var runs = new List<Bay>();
        int start = 0;
        while (start < n && shore.stand[start] < -Shore.PointFrom) start++;
        for (int s = 0; s < n; s++)
        {
            int i = (start + s) % n;
            if (shore.stand[i] >= -Shore.PointFrom || shore.stand[shore.Wrap(i - 1)] < -Shore.PointFrom) continue;
            int len = 0;
            float score = 0f;
            while (len < n && shore.stand[shore.Wrap(i + len)] < -Shore.PointFrom)
            {
                score -= shore.stand[shore.Wrap(i + len)] * shore.step;
                len++;
            }
            runs.Add(new Bay { from = i, to = i + len - 1, score = score, found = true });
        }
        runs.Sort((a, b) => b.score.CompareTo(a.score));
        foreach (var r in runs)
        {
            if (bays.Count >= recipe.beaches) break;
            Widen(r, k);
            if (Overlaps(r, taken)) continue;
            Take(r, taken);
        }
        while (bays.Count < recipe.beaches)
        {
            int best = -1;
            float least = float.PositiveInfinity;
            for (int i = 0; i < n; i++)
            {
                bool clear = true;
                for (int d = -2 * k; d <= 2 * k && clear; d++) clear = !taken[shore.Wrap(i + d)];
                if (clear && shore.stand[i] < least)
                {
                    least = shore.stand[i];
                    best = i;
                }
            }
            if (best < 0) break;
            var made = new Bay { from = best - k, to = best + k, found = false };
            Take(made, taken);
        }
        for (int b = 0; b < bays.Count; b++) Shape(bays[b], wind, b);
    }

    void Widen(Bay r, int k)
    {
        int bestFrom = r.from, bestTo = r.to;
        float most = float.NegativeInfinity;
        for (int d = 0; d <= 2 * k; d++)
            if (shore.stand[shore.Wrap(r.from - d)] > most) { most = shore.stand[shore.Wrap(r.from - d)]; bestFrom = r.from - d; }
        most = float.NegativeInfinity;
        for (int d = 0; d <= 2 * k; d++)
            if (shore.stand[shore.Wrap(r.to + d)] > most) { most = shore.stand[shore.Wrap(r.to + d)]; bestTo = r.to + d; }
        r.from = bestFrom;
        r.to = bestTo;
    }

    bool Overlaps(Bay r, bool[] taken)
    {
        for (int i = r.from; i <= r.to; i++)
            if (taken[shore.Wrap(i)]) return true;
        return r.to - r.from >= shore.line.Count / 3;
    }

    void Take(Bay r, bool[] taken)
    {
        for (int i = r.from; i <= r.to; i++) taken[shore.Wrap(i)] = true;
        bays.Add(r);
    }

    void Shape(Bay bay, Vector2 wind, int index)
    {
        var e1 = shore.line[shore.Wrap(bay.from)];
        var e2 = shore.line[shore.Wrap(bay.to)];
        var along = (e2 - e1).normalized;
        float drift = Vector2.Dot(wind.normalized, along);
        bool firstUp = Mathf.Abs(drift) > 0.2f ? drift > 0f : P(140 + index) < 0.5f;
        bay.updrift = firstUp ? e1 : e2;
        bay.downdrift = firstUp ? e2 : e1;
        bay.peakAt = Mathf.Lerp(PeakAt.x, PeakAt.y, P(130 + index));
        var u = (bay.downdrift - bay.updrift).normalized;
        float width = (bay.downdrift - bay.updrift).magnitude, turn = firstUp ? 1f : -1f;
        var seaward = new Vector2(u.y, -u.x) * turn;
        float depth = Mathf.Min(width * Mathf.Lerp(DeepestShare.x, DeepestShare.y, P(150 + index)), recipe.radius * DeepestOfRadius);
        float bend = Mathf.Log(0.5f) / Mathf.Log(bay.peakAt);
        bay.along = u;
        bay.landward = -seaward;
        bay.width = width;
        var ts = new List<Vector2>();
        foreach (var p in Between(bay)) ts.Add(new Vector2(Vector2.Dot(p - bay.updrift, u) / width, Vector2.Dot(p - bay.updrift, bay.landward)));
        var found = new float[Bay.Bins + 1];
        var has = new bool[Bay.Bins + 1];
        foreach (var q in ts)
        {
            int k = Mathf.RoundToInt(q.x * Bay.Bins);
            if (k < 0 || k > Bay.Bins) continue;
            found[k] = has[k] ? Mathf.Max(found[k], q.y) : q.y;
            has[k] = true;
        }
        for (int k = 0; k <= Bay.Bins; k++)
        {
            float t = (float)k / Bay.Bins;
            if (!has[k])
            {
                int below = k, above = k;
                while (below > 0 && !has[below]) below--;
                while (above < Bay.Bins && !has[above]) above++;
                float vlo = has[below] ? found[below] : 0f, vhi = has[above] ? found[above] : 0f;
                found[k] = above == below ? vlo : Mathf.Lerp(vlo, vhi, (float)(k - below) / (above - below));
            }
            float want = depth * Mathf.Sin(Mathf.PI * Mathf.Pow(t, bend));
            bay.shore[k] = found[k];
            bay.shift[k] = Mathf.Max(0f, want - found[k]) * IslandShape.Edge(0f, LeeSoft, t);
            bay.curve.Add(bay.updrift + u * t * width + bay.landward * Mathf.Max(want, found[k]));
        }
        var span = new List<float>();
        float mid = IslandShape.Bearing(shore.line[shore.Wrap((bay.from + bay.to) / 2)]);
        var edges = Between(bay);
        if (mode == CoastMode.HalfHeart)
            for (int e = 0; e < edges.Count; e++) edges[e] += bay.landward * bay.Shift(Vector2.Dot(edges[e] - bay.updrift, u) / width);
        float lo = 0f, hi = 0f;
        foreach (var p in edges)
        {
            float d = Mathf.DeltaAngle(mid, IslandShape.Bearing(p));
            lo = Mathf.Min(lo, d);
            hi = Mathf.Max(hi, d);
        }
        bay.bearing = Mathf.Repeat(mid + (lo + hi) * 0.5f, 360f);
        bay.halfArc = Mathf.Max((hi - lo) * 0.5f, 6f);
    }

    List<Vector2> Between(Bay bay)
    {
        var o = new List<Vector2>();
        for (int i = bay.from; i <= bay.to; i++) o.Add(shore.line[shore.Wrap(i)]);
        return o;
    }

    public float Noise(Vector2 p)
    {
        p += noiseAt;
        int ix = Mathf.FloorToInt(p.x), iy = Mathf.FloorToInt(p.y);
        float tx = p.x - ix, ty = p.y - iy;
        tx = tx * tx * (3f - 2f * tx);
        ty = ty * ty * (3f - 2f * ty);
        float V(int a, int b) => Seeded.Grain(recipe.seed, a, b) * 2f - 1f;
        return Mathf.LerpUnclamped(Mathf.LerpUnclamped(V(ix, iy), V(ix + 1, iy), tx), Mathf.LerpUnclamped(V(ix, iy + 1), V(ix + 1, iy + 1), tx), ty);
    }

    float Fbm(Vector2 p) => Noise(p) * 0.6f + Noise(p * 2.03f + new Vector2(17f, 5f)) * 0.3f + Noise(p * 4.1f + new Vector2(3f, 41f)) * 0.1f;

    Vector2 Local(Vector2 p)
    {
        float c = Mathf.Cos(-recipe.turn), s = Mathf.Sin(-recipe.turn);
        var q = new Vector2(p.x * c - p.y * s, p.x * s + p.y * c);
        return recipe.form == Landform.Twins ? q : new Vector2(q.x / recipe.stretch, q.y);
    }

    float Ring(Vector2 q, float radius, float salt)
    {
        float r = q.magnitude;
        var d = r > 1e-3f ? q / r : Vector2.up;
        float bend = Fbm(d * 1.4f + new Vector2(salt, 0f)) + 0.35f * Noise(d * 4.5f + new Vector2(0f, salt));
        return radius * (1f + recipe.rough * bend * IslandShape.Edge(0f, radius * 0.7f, r)) - r;
    }

    float GameInland(Vector2 p, out float size)
    {
        var q = Local(p);
        float R = recipe.radius;
        size = R;
        switch (recipe.form)
        {
            case Landform.Twins:
                float off = R * recipe.stretch * 0.42f;
                float a = Ring(q - new Vector2(-off, 0f), R * 0.62f, 3f), b = Ring(q - new Vector2(off, 0f), R * 0.5f, 9f);
                size = R * 0.56f;
                return Mathf.Max(a, b);
            case Landform.Crescent:
                size = R * 0.38f;
                return Mathf.Min(Ring(q, R, 0f), (q - bayAt).magnitude - bayRadius);
            default:
                return Ring(q, R, 0f);
        }
    }

    public float Inland(Vector2 p, out float size)
    {
        float inland = GameInland(p, out size);
        if (mode != CoastMode.HalfHeart) return inland;
        foreach (var bay in bays)
        {
            var off = p - bay.updrift;
            float t = Vector2.Dot(off, bay.along) / bay.width;
            if (t <= 0f || t >= 1f) continue;
            float sh = bay.Shift(t);
            if (sh <= 0f) continue;
            float past = Vector2.Dot(off, bay.landward) - bay.ShoreAt(t);
            float fade = (1f - IslandShape.Edge(sh + 10f, 3f * sh + 30f, past)) * IslandShape.Edge(-(3f * sh + 60f), -(sh + 10f), past);
            inland -= sh * fade;
        }
        return inland;
    }

    public float BeachAt(Vector2 p) => NearTheMiddle(p) ? AroundTheMiddle(p, BeachOnBearing) : BeachOnBearing(IslandShape.Bearing(p));

    public float BeachOnBearing(float bearing)
    {
        float most = 0f;
        if (mode == CoastMode.Game)
        {
            foreach (var at in beachBearings)
            {
                float off = Mathf.Abs(Mathf.DeltaAngle(bearing, at)) / (recipe.beachArc * 0.5f);
                most = Mathf.Max(most, 1f - IslandShape.Edge(0.35f, 1f, off));
            }
            return most;
        }
        foreach (var bay in bays)
        {
            float off = Mathf.Abs(Mathf.DeltaAngle(bearing, bay.bearing)) / bay.halfArc;
            most = Mathf.Max(most, 1f - IslandShape.Edge(BeachFrom, BeachPast, off));
        }
        return most;
    }

    float MiddleReach => Mathf.Min(IslandShape.MiddleWithin, recipe.radius);

    float MiddleSpan(float r)
    {
        float within = MiddleReach;
        if (r >= within) return 0f;
        if (r * 4f <= within) return 360f;
        return Mathf.Min(360f, IslandShape.MiddleSpread * (within / r - 1f));
    }

    bool NearTheMiddle(Vector2 p) => MiddleSpan(p.magnitude) >= IslandShape.MiddleStep;

    float AroundTheMiddle(Vector2 p, System.Func<float, float> onBearing)
    {
        float bearing = IslandShape.Bearing(p), span = MiddleSpan(p.magnitude);
        int most = Mathf.FloorToInt(span / IslandShape.MiddleStep);
        float sum = 0f, weights = 0f;
        for (int k = -most; k <= most; k++)
        {
            float off = k * IslandShape.MiddleStep, w = 1f - Mathf.Abs(off) / span;
            sum += w * onBearing(bearing + off);
            weights += w;
        }
        return sum / weights;
    }

    public float CliffAt(Vector2 p, float beach)
    {
        if (recipe.cliffs <= 0f) return 0f;
        return (NearTheMiddle(p) ? AroundTheMiddle(p, CliffOnBearing) : CliffOnBearing(IslandShape.Bearing(p))) * (1f - beach);
    }

    public float CliffOnBearing(float bearing) => mode == CoastMode.Game ? GameCliffOnBearing(bearing) : IslandShape.Edge(-CliffSoft, CliffSoft, shore.StandOnBearing(bearing) - cliffFrom);

    float GameCliffOnBearing(float bearing)
    {
        var d = IslandShape.Compass(bearing);
        float v = (Fbm(d * 2.2f + new Vector2(61f, 13f)) + 1f) * 0.5f;
        return IslandShape.Edge(-0.12f, 0.12f, recipe.cliffs - v);
    }

    float Raised(Vector2 p, float inland, float size)
    {
        float u = Mathf.Clamp01(inland / size), peak = recipe.peak;
        var q = Local(p);
        float h;
        switch (recipe.form)
        {
            case Landform.Ridge:
                float across = Mathf.Abs(Vector2.Dot(q, new Vector2(-ridgeWay.y, ridgeWay.x))) / recipe.radius;
                h = peak * Mathf.Pow(u, 0.8f) * Mathf.Exp(-across * across * 3f);
                break;
            case Landform.Caldera:
                float rim = (u - 0.45f) / 0.2f;
                h = peak * Mathf.Exp(-rim * rim);
                if (u > 0.6f) h -= (u - 0.6f) * peak * 1.6f;
                break;
            case Landform.Mesa:
                h = peak * (0.45f * IslandShape.Edge(0.12f, 0.2f, u) + 0.55f * IslandShape.Edge(0.42f, 0.5f, u + 0.08f * Noise(q / 60f)));
                break;
            case Landform.Spires:
                h = peak * 0.12f * IslandShape.Edge(0f, 1f, u);
                foreach (var s in spires)
                {
                    float d = (q / recipe.radius - new Vector2(s.x, s.y)).magnitude / 0.07f;
                    h = Mathf.Max(h, peak * s.z * Mathf.Exp(-d * d) * IslandShape.Edge(0f, 0.15f, u));
                }
                break;
            case Landform.Shelf:
                h = peak * IslandShape.Edge(0f, 0.35f, u);
                break;
            case Landform.Rolling:
                float swell = 0.5f + 0.5f * Fbm(q / (recipe.radius * 0.28f) + new Vector2(41f, 7f));
                float knolls = 0.5f + 0.5f * Noise(q / (recipe.radius * 0.12f) + new Vector2(3f, 88f));
                h = peak * IslandShape.Edge(0f, 0.22f, u) * (0.25f + 0.55f * swell * swell + 0.2f * knolls);
                break;
            case Landform.Twins:
                h = peak * IslandShape.Edge(0f, 1f, u) * (q.x < 0f ? 1f : 0.7f);
                break;
            default:
                h = peak * IslandShape.Edge(0f, 1f, u);
                break;
        }
        return h + peak * 0.1f * Fbm(q / 40f) * u;
    }

    public float ReefAt(Vector2 p, float inland)
    {
        if (recipe.reef == ReefKind.None || beachBearings.Length == 0) return 0f;
        float beyond = -inland - recipe.reefOut;
        float ring = Mathf.Clamp01(1f - Mathf.Abs(beyond - recipe.reefWidth * 0.5f) / (recipe.reefWidth * 0.5f));
        if (ring <= 0f) return 0f;
        float across = Mathf.Abs(Mathf.DeltaAngle(IslandShape.Bearing(p), beachBearings[0])) * Mathf.Deg2Rad * p.magnitude;
        return ring * IslandShape.Edge(IslandShape.GapWidth * 0.5f, IslandShape.GapWidth * 0.5f + 8f, across);
    }

    bool InsideReef(float inland) => recipe.reef != ReefKind.None && -inland < recipe.reefOut;

    public float Height(Vector2 p) => Height(p, out _, out _);

    public float Height(Vector2 p, out float inland, out bool lake)
    {
        inland = Inland(p, out float size);
        lake = false;
        float beach = BeachAt(p), cliff = CliffAt(p, beach);
        if (inland > 0f)
        {
            float raised = Raised(p, inland, size);
            float beachH = IslandShape.BeachTop + IslandShape.BeachRise * inland + Mathf.Max(0f, inland - IslandShape.BeachDeep) * 0.5f;
            float h = Mathf.Lerp(raised, Mathf.Min(raised, beachH), beach * (1f - IslandShape.Edge(IslandShape.BeachDeep, IslandShape.BeachDeep * 2.5f, inland)));
            float cliffH = Mathf.Clamp(recipe.peak * 0.45f, 4f, 40f) * IslandShape.Edge(0f, 5f, inland);
            h = Mathf.Lerp(h, Mathf.Max(h, cliffH), cliff * (1f - IslandShape.Edge(Mathf.Min(IslandShape.CliffDeep, size * 0.35f) * 0.5f, Mathf.Min(IslandShape.CliffDeep, size * 0.35f), inland)));
            if (h < IslandShape.LandFloor)
            {
                lake = inland > 30f && h < IslandShape.LandFloor - IslandShape.LakeBelow;
                h = lake ? h : IslandShape.LandFloor;
            }
            return h;
        }
        float dd = -inland;
        float slope = Mathf.Lerp(Mathf.Lerp(0.12f, 0.045f, beach), 1.2f, cliff);
        slope *= 0.75f + 0.5f * (Noise(p / 90f) * 0.5f + 0.5f);
        float floor = -Mathf.Min(recipe.deep, 0.2f + slope * Mathf.Min(dd, IslandShape.ShoreShelf) + IslandShape.OpenSlope * Mathf.Max(0f, dd - IslandShape.ShoreShelf));
        if (InsideReef(inland)) floor = Mathf.Max(floor, -recipe.lagoon);
        float reef = ReefAt(p, inland);
        if (reef > 0f) floor = Mathf.Lerp(floor, -recipe.reefTop, reef);
        return floor;
    }

    public IslandGround GroundAt(Vector2 p, float step = 2f)
    {
        float h = Height(p, out float inland, out bool lake);
        if (h < 0f && inland <= 0f)
        {
            if (ReefAt(p, inland) > 0.5f) return IslandGround.Reef;
            return h > -4f ? IslandGround.Shallows : IslandGround.Deep;
        }
        if (lake) return IslandGround.Lake;
        float gx = Height(p + new Vector2(step, 0f)) - Height(p - new Vector2(step, 0f));
        float gz = Height(p + new Vector2(0f, step)) - Height(p - new Vector2(0f, step));
        return shape.LandAt(p, h, Mathf.Sqrt(gx * gx + gz * gz) / (2f * step), BeachAt(p));
    }
}
