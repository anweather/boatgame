// IslandShape's own natural ground copied for the trial (#1116): the same landforms, beaches and cliffs, with the detail on the raised ground either as the game lays it (three octaves alike on flank and flat) or as slope-faded octaves, each finer one weakened by the slope of the ground under it so far.
using System.Collections.Generic;
using UnityEngine;

public sealed class RaisedTrial
{
    public readonly IslandShape shape;
    readonly IslandRecipe recipe;
    readonly Vector2 noiseAt, ridgeWay, across;
    readonly List<Vector3> spires = new();
    readonly float cos, sin;
    public bool faded, bare;
    public float k = 4f;
    public int octaves = 5;
    public System.Func<Vector2, float, float> lift;
    static readonly Vector2[] Offsets = { Vector2.zero, new Vector2(17f, 5f), new Vector2(3f, 41f), new Vector2(71f, 29f), new Vector2(43f, 97f), new Vector2(11f, 63f) };
    static readonly float[] Frequencies = { 1f, 2.03f, 4.1f, 8.3f, 16.7f, 33.1f };

    public RaisedTrial(IslandShape shape, bool faded)
    {
        this.shape = shape;
        this.faded = faded;
        recipe = shape.recipe;
        noiseAt = new Vector2(P(100) * 5000f, P(101) * 5000f);
        float ridge = P(102) * Mathf.PI;
        ridgeWay = new Vector2(Mathf.Cos(ridge), Mathf.Sin(ridge));
        across = new Vector2(-ridgeWay.y, ridgeWay.x);
        cos = Mathf.Cos(-recipe.turn);
        sin = Mathf.Sin(-recipe.turn);
        if (recipe.form == Landform.Spires)
        {
            int n = 4 + (int)(float)(P(120) * 6f);
            for (int j = 0; j < n; j++)
            {
                float a = P(121 + j * 3) * Mathf.PI * 2f, d = Mathf.Sqrt(P(122 + j * 3)) * 0.7f;
                spires.Add(new Vector3(Mathf.Cos(a) * d, Mathf.Sin(a) * d, Mathf.Lerp(0.45f, 1f, P(123 + j * 3))));
            }
        }
    }

    float P(int j) => Seeded.Plan(recipe.seed, j);

    float Stretch => recipe.form == Landform.Twins ? 1f : recipe.stretch;

    Vector2 Local(Vector2 p)
    {
        var q = new Vector2(p.x * cos - p.y * sin, p.x * sin + p.y * cos);
        return new Vector2(q.x / Stretch, q.y);
    }

    Vector2 ToWorld(Vector2 gq)
    {
        var g = new Vector2(gq.x / Stretch, gq.y);
        return new Vector2(g.x * cos + g.y * sin, -g.x * sin + g.y * cos);
    }

    public float Noise(Vector2 p, out Vector2 slope)
    {
        p += noiseAt;
        int ix = Mathf.FloorToInt(p.x), iy = Mathf.FloorToInt(p.y);
        float fx = p.x - ix, fy = p.y - iy;
        float tx = fx * fx * (3f - 2f * fx), ty = fy * fy * (3f - 2f * fy);
        float dx = 6f * fx * (1f - fx), dy = 6f * fy * (1f - fy);
        float a = V(ix, iy), b = V(ix + 1, iy), c = V(ix, iy + 1), d = V(ix + 1, iy + 1);
        slope = new Vector2(dx * ((b - a) + (a - b - c + d) * ty), dy * ((c - a) + (a - b - c + d) * tx));
        return a + (b - a) * tx + (c - a) * ty + (a - b - c + d) * tx * ty;
    }

    float V(int a, int b) => Seeded.Grain(recipe.seed, a, b) * 2f - 1f;

    float Fbm(Vector2 p) => shape.Noise(p) * 0.6f + shape.Noise(p * 2.03f + new Vector2(17f, 5f)) * 0.3f + shape.Noise(p * 4.1f + new Vector2(3f, 41f)) * 0.1f;

    public float Base(Vector2 q, float u)
    {
        float peak = recipe.peak;
        switch (recipe.form)
        {
            case Landform.Ridge:
                float off = Mathf.Abs(Vector2.Dot(q, across)) / recipe.radius;
                return peak * Mathf.Pow(u, 0.8f) * Mathf.Exp(-off * off * 3f);
            case Landform.Caldera:
                float rim = (u - 0.45f) / 0.2f;
                float h = peak * Mathf.Exp(-rim * rim);
                if (u > 0.6f) h -= (u - 0.6f) * peak * 1.6f;
                return h;
            case Landform.Mesa:
                return peak * (0.45f * IslandShape.Edge(0.12f, 0.2f, u) + 0.55f * IslandShape.Edge(0.42f, 0.5f, u + 0.08f * shape.Noise(q / 60f)));
            case Landform.Spires:
                float s0 = peak * 0.12f * IslandShape.Edge(0f, 1f, u);
                foreach (var s in spires)
                {
                    float d = (q / recipe.radius - new Vector2(s.x, s.y)).magnitude / 0.07f;
                    s0 = Mathf.Max(s0, peak * s.z * Mathf.Exp(-d * d) * IslandShape.Edge(0f, 0.15f, u));
                }
                return s0;
            case Landform.Shelf:
                return peak * IslandShape.Edge(0f, 0.35f, u);
            case Landform.Rolling:
                float swell = 0.5f + 0.5f * Fbm(q / (recipe.radius * 0.28f) + new Vector2(41f, 7f));
                float knolls = 0.5f + 0.5f * shape.Noise(q / (recipe.radius * 0.12f) + new Vector2(3f, 88f));
                return peak * IslandShape.Edge(0f, 0.22f, u) * (0.25f + 0.55f * swell * swell + 0.2f * knolls);
            case Landform.Twins:
                return peak * IslandShape.Edge(0f, 1f, u) * (q.x < 0f ? 1f : 0.7f);
            default:
                return peak * IslandShape.Edge(0f, 1f, u);
        }
    }

    public float Raised(Vector2 p, float inland, float size)
    {
        float u = Mathf.Clamp01(inland / size), peak = recipe.peak;
        var q = Local(p);
        float h = Base(q, u);
        if (lift != null) h = lift(p, h);
        if (bare) return h;
        if (!faded) return h + peak * 0.1f * Fbm(q / 40f) * u;
        const float e = 0.5f;
        float r = p.magnitude;
        var inward = r > 1e-3f ? -p / r : Vector2.zero;
        float du = 0.01f;
        float alongU = u > du && u < 1f - du ? (Base(q, u + du) - Base(q, u - du)) / (2f * du * size) : 0f;
        var gq = new Vector2(Base(q + new Vector2(e, 0f), u) - Base(q - new Vector2(e, 0f), u), Base(q + new Vector2(0f, e), u) - Base(q - new Vector2(0f, e), u)) / (2f * e);
        var sum = inward * alongU + ToWorld(gq);
        float amp = peak * 0.1f * u, detail = 0f, weight = 0.5f;
        for (int o = 0; o < octaves; o++)
        {
            float f = Frequencies[o];
            float n = Noise(q / 40f * f + Offsets[o], out var dn);
            float fade = 1f / (1f + k * sum.sqrMagnitude);
            detail += weight * n * fade;
            sum += ToWorld(dn * (amp * weight * f / 40f));
            weight *= 0.5f;
        }
        return h + amp * detail;
    }

    public float Natural(Vector2 p)
    {
        float inland = shape.Inland(p, out float size);
        float beach = shape.BeachAt(p), cliff = shape.CliffAt(p, beach);
        if (inland > 0f)
        {
            float raised = Raised(p, inland, size);
            float beachH = IslandShape.BeachTop + IslandShape.BeachRise * inland + Mathf.Max(0f, inland - IslandShape.BeachDeep) * 0.5f;
            float h = Mathf.Lerp(raised, Mathf.Min(raised, beachH), beach * (1f - IslandShape.Edge(IslandShape.BeachDeep, IslandShape.BeachDeep * 2.5f, inland)));
            float cliffH = Mathf.Clamp(recipe.peak * 0.45f, 4f, 40f) * IslandShape.Edge(0f, 5f, inland);
            h = Mathf.Lerp(h, Mathf.Max(h, cliffH), cliff * (1f - IslandShape.Edge(Mathf.Min(IslandShape.CliffDeep, size * 0.35f) * 0.5f, Mathf.Min(IslandShape.CliffDeep, size * 0.35f), inland)));
            if (h < IslandShape.LandFloor)
            {
                bool lake = inland > 30f && h < IslandShape.LandFloor - IslandShape.LakeBelow;
                h = lake ? h : IslandShape.LandFloor;
            }
            return h;
        }
        float dd = -inland;
        float slope = Mathf.Lerp(Mathf.Lerp(0.12f, 0.045f, beach), 1.2f, cliff);
        slope *= 0.75f + 0.5f * (shape.Noise(p / 90f) * 0.5f + 0.5f);
        float floor = -Mathf.Min(recipe.deep, 0.2f + slope * Mathf.Min(dd, IslandShape.ShoreShelf) + IslandShape.OpenSlope * Mathf.Max(0f, dd - IslandShape.ShoreShelf));
        if (shape.InsideReef(inland)) floor = Mathf.Max(floor, -recipe.lagoon);
        float reef = shape.ReefAt(p, inland);
        if (reef > 0f) floor = Mathf.Lerp(floor, -recipe.reefTop, reef);
        return floor;
    }

    public IslandGround Ground(Vector2 p)
    {
        float h = Natural(p);
        float inland = shape.Inland(p, out _);
        if (h < 0f && inland <= 0f)
        {
            if (shape.ReefAt(p, inland) > 0.5f) return IslandGround.Reef;
            return h > -4f ? IslandGround.Shallows : IslandGround.Deep;
        }
        const float step = 2f;
        float gx = Natural(p + new Vector2(step, 0f)) - Natural(p - new Vector2(step, 0f));
        float gz = Natural(p + new Vector2(0f, step)) - Natural(p - new Vector2(0f, step));
        return shape.LandAt(p, h, Mathf.Sqrt(gx * gx + gz * gz) / (2f * step), shape.BeachAt(p));
    }
}
