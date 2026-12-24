// Experiment #1694's sea at a landing: SeaSampler.Point's own sums (the waves cut down behind the reef and in the surf, the breakers' rollers, the wash up the sand) on the game's ShoreField and Surf, with the steady currents, the breaking crests at sea and, asked for, #1509's trial tide; read on a small grid round the raft and handed to her corners between, since a hull asks at 249 places and a wave is longer than her logs are apart.
using System;
using System.Numerics;
using Unity.Mathematics;
using UnityEngine;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public sealed class ShoreSea : IWaterSurface, IBreakingWater, ISteadyWater
{
    const int Most = SeaWaves.MaxDrawn, Along = 9;
    public const float GridStep = 0.6f;

    readonly Skies skies;
    readonly SurfBed bed;
    public readonly SeaWaves waves = new();
    readonly SeaCurrentWaters currents = new();
    readonly StormSwell storms = new();
    readonly float[] kx = new float[Most], kz = new float[Most], up = new float[Most], qx = new float[Most], qz = new float[Most], fx = new float[Most], fz = new float[Most], fy = new float[Most], phase = new float[Most];
    readonly float[] gridHeight = new float[Along * Along];
    readonly Vector3[] gridFlow = new Vector3[Along * Along];
    readonly Vector2 middle;
    int count;
    SurfSea surf;
    public float level, windStrength;
    public bool everyCorner, tide;
    readonly float tideRange;
    double lastSet = double.NegativeInfinity;

    public ShoreSea(Skies skies, SurfBed bed, Vector2 middle, bool tide, float tideRange)
    {
        this.skies = skies;
        this.bed = bed;
        this.middle = middle;
        this.tide = tide;
        this.tideRange = tideRange;
        waves.bend = skies.bend;
        storms.Find(skies.seed, PaceSettings.Default.Weather(skies.from), PaceSettings.Default, middle);
        waves.storms = storms;
        waves.Bank(skies.seed);
        currents.Around(skies.seed, middle);
    }

    public float SignificantHeight => surf.hs;
    public float SurfHeightAt(Vector2 xz) => Surf.Height0Here(bed, F(xz), Surf.Height0(surf.hs, 1f), surf.toward);

    static float2 F(Vector2 v) => new(v.x, v.y);

    public void Advance(double world, Vector2 place)
    {
        if (Math.Abs(world - lastSet) >= Skies.Every * 0.5)
        {
            lastSet = world;
            var w = skies.At(world, out var energy);
            storms.Follow(PaceSettings.Default.Weather(world), PaceSettings.Default, middle);
            waves.Set(energy, w);
            windStrength = w.windStrength;
        }
        waves.Advance(world, middle.x, middle.y);
        currents.Around(skies.seed, place);
        level = tide ? TideTrial.Level(world, place.x, tideRange) : 0f;
        count = waves.count;
        var toward = Vector2.zero;
        float weighed = 0f;
        for (int i = 0; i < waves.drawn; i++)
        {
            var w = waves.waves[i];
            if (w.tag > 1.5f && w.tag < StormSwell.FirstTag - 0.5f) continue;
            weighed += w.a * w.a;
            toward += w.dir * (w.a * w.a);
        }
        if (weighed > 1e-9f) toward /= weighed;
        for (int i = 0; i < count; i++)
        {
            var w = waves.waves[i];
            float a = w.a * waves.Share(i, place);
            kx[i] = w.k * w.dir.x;
            kz[i] = w.k * w.dir.y;
            up[i] = a;
            qx[i] = w.q * a * w.dir.x;
            qz[i] = w.q * a * w.dir.y;
            fx[i] = a * w.dir.x * w.omega;
            fz[i] = a * w.dir.y * w.omega;
            fy[i] = a * w.omega;
            phase[i] = waves.phase[i];
        }
        float rung = Mathf.Clamp(Mathf.Log(waves.MeanPeriod / Surf.FirstPeriod) / Mathf.Log(Surf.PeriodRatio), 0f, 10f);
        int low = Mathf.Min((int)rung, 9);
        float periodA = Surf.FirstPeriod * Mathf.Pow(Surf.PeriodRatio, low), periodB = periodA * Surf.PeriodRatio;
        surf = new SurfSea
        {
            hs = waves.SignificantHeight, level = level, periodA = periodA, periodB = periodB, blend = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((rung - low - 0.25f) / 0.5f)),
            phaseA = (float)(world / periodA - Math.Floor(world / periodA)), phaseB = (float)(world / periodB - Math.Floor(world / periodB)), on = waves.drawn > 0, toward = F(toward),
        };
        crest = Breakers.CrestVelocity(waves);
    }

    Vector3 crest;
    public Vector3 CrestVelocity => crest;
    public bool surges = true;
    public bool Breaks => !surges;
    public float Reach => Breakers.ReachAt(windStrength);
    public float Inflow => Breakers.InflowAt(windStrength);
    public float Surge => Breakers.SurgeAt(windStrength);
    public float Square => Breakers.SquareAt(windStrength);
    public float BreakingAt(Vector3 at) => windStrength < 2.5f ? 0f : Breakers.BreakingAt(waves, new Vector2(at.x, at.z) - middle, windStrength);

    public void BreakingMany(Vector3[] at, int n, float[] into)
    {
        if (windStrength < 2.5f)
        {
            Array.Clear(into, 0, n);
            return;
        }
        for (int i = 0; i < n; i++) into[i] = i % 6 < 2 || i >= n - 2 ? BreakingAt(at[i]) : into[i - 2];
    }

    public Vector3 SteadyFlow(Vector3 at) => currents.Flow(at);

    static void SinCos(Vector<float> f, out Vector<float> s, out Vector<float> c)
    {
        var turns = System.Numerics.Vector.Floor(f * (1f / (2f * MathF.PI)) + new Vector<float>(0.5f));
        var x = f - turns * (2f * MathF.PI);
        var h = x * 0.5f;
        var h2 = h * h;
        var sh = h * (Vector<float>.One + h2 * (new Vector<float>(-1f / 6f) + h2 * (new Vector<float>(1f / 120f) + h2 * (new Vector<float>(-1f / 5040f) + h2 * (1f / 362880f)))));
        var ch = Vector<float>.One + h2 * (new Vector<float>(-0.5f) + h2 * (new Vector<float>(1f / 24f) + h2 * (new Vector<float>(-1f / 720f) + h2 * (new Vector<float>(1f / 40320f) - h2 * (1f / 3628800f)))));
        s = 2f * sh * ch;
        c = Vector<float>.One - 2f * sh * sh;
    }

    static float Sum(Vector<float> v) => System.Numerics.Vector.Dot(v, Vector<float>.One);

    (float height, Vector3 flow) Point(Vector2 xz)
    {
        var side = Vector2.zero;
        return Point(xz, ref side, 4);
    }

    (float height, Vector3 flow) Point(Vector2 xz, ref Vector2 side, int steps)
    {
        var local = xz - middle;
        float2 world = F(xz);
        bool shore = bed.present && surf.on;
        float open = Surf.Height0(surf.hs, 1f), scale = 1f;
        int wide = Vector<float>.Count;
        var x0 = local - side;
        for (int step = 0; step < steps; step++)
        {
            if (shore) scale = Surf.OpenSeaHere(bed, F(x0 + middle), surf.level, open, surf.toward);
            Vector<float> px = new(x0.x), pz = new(x0.y), dx = default, dz = default;
            for (int i = 0; i < count; i += wide)
            {
                SinCos(new Vector<float>(kx, i) * px + new Vector<float>(kz, i) * pz - new Vector<float>(phase, i), out _, out var c);
                dx += new Vector<float>(qx, i) * c;
                dz += new Vector<float>(qz, i) * c;
            }
            side = new Vector2(Sum(dx), Sum(dz)) * scale;
            x0 = local - side;
        }
        if (shore) scale = Surf.OpenSeaHere(bed, F(x0 + middle), surf.level, open, surf.toward);
        Vector<float> ax = new(x0.x), az = new(x0.y), h = default, vx = default, vy = default, vz = default;
        for (int i = 0; i < count; i += wide)
        {
            SinCos(new Vector<float>(kx, i) * ax + new Vector<float>(kz, i) * az - new Vector<float>(phase, i), out var s, out var c);
            h += new Vector<float>(up, i) * s;
            vx += new Vector<float>(fx, i) * s;
            vz += new Vector<float>(fz, i) * s;
            vy -= new Vector<float>(fy, i) * c;
        }
        float height = Sum(h) * scale;
        var v = new Vector3(Sum(vx), Sum(vy), Sum(vz)) * scale;
        if (!shore) return (level + height, v);
        var here = bed.At(world);
        var shoreward = bed.WayAt(world);
        float h0 = open * Surf.Lee(shoreward, surf.toward) * bed.ShelterAt(world);
        float roller = Surf.Roller(here, world, h0, surf, 0f), sheet = Surf.Sheet(here, world, h0, surf, 0f);
        const float moment = 0.05f;
        if (sheet > height + roller) return (level + sheet, new Vector3(0f, (Surf.Sheet(here, world, h0, surf, moment) - Surf.Sheet(here, world, h0, surf, -moment)) / (2f * moment), 0f));
        v.y += (Surf.Roller(here, world, h0, surf, moment) - Surf.Roller(here, world, h0, surf, -moment)) / (2f * moment);
        if (roller != 0f)
        {
            float depth = math.max(surf.level - here.x, 0.3f), speed = math.sqrt(Surf.Gravity * depth);
            float u = math.clamp(0.5f * roller * speed / depth, -0.3f * speed, 0.3f * speed);
            v.x += shoreward.x * u;
            v.z += shoreward.y * u;
        }
        return (level + height + roller, v);
    }

    public float HeightAt(Vector3 at) => Point(new Vector2(at.x, at.z)).height;

    public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        if (everyCorner || n < 40) for (int i = 0; i < n; i++) (height[i], velocity[i]) = Point(new Vector2(places[i].x, places[i].z));
        else Between(places, n, height, velocity);
        if (surges && windStrength >= 2.5f) Surged(places, n, height, velocity);
        currents.AddFlow(places, n, velocity);
    }

    void Surged(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        var middleOf = Vector3.zero;
        for (int i = 0; i < n; i++) middleOf += places[i] / n;
        float breaking = BreakingAt(middleOf);
        if (breaking <= 0f) return;
        for (int i = 0; i < n; i++)
            if (height[i] > places[i].y) velocity[i] += crest * BreakingWater.SurgeShare(breaking, height[i] - places[i].y, Surge);
    }

    public sealed class Followed
    {
        public readonly Vector2[] side = new Vector2[Along * Along];
        public Vector2 low;
        public int across, along;
    }

    public Followed followed;

    void Between(Vector3[] places, int n, float[] height, Vector3[] velocity)
    {
        float lowX = float.MaxValue, lowZ = float.MaxValue, highX = float.MinValue, highZ = float.MinValue;
        for (int i = 0; i < n; i++)
        {
            lowX = Mathf.Min(lowX, places[i].x);
            highX = Mathf.Max(highX, places[i].x);
            lowZ = Mathf.Min(lowZ, places[i].z);
            highZ = Mathf.Max(highZ, places[i].z);
        }
        int nx = Mathf.Clamp(Mathf.CeilToInt((highX - lowX) / GridStep) + 1, 2, Along), nz = Mathf.Clamp(Mathf.CeilToInt((highZ - lowZ) / GridStep) + 1, 2, Along);
        float sx = Mathf.Max((highX - lowX) / (nx - 1), 1e-3f), sz = Mathf.Max((highZ - lowZ) / (nz - 1), 1e-3f);
        var f = followed;
        bool known = f != null && f.across == nx && f.along == nz && (f.low - new Vector2(lowX, lowZ)).sqrMagnitude < 0.04f;
        if (f != null) (f.across, f.along, f.low) = (nx, nz, new Vector2(lowX, lowZ));
        for (int j = 0; j < nz; j++)
            for (int i = 0; i < nx; i++)
            {
                int k = j * Along + i;
                var side = known ? f.side[k] : Vector2.zero;
                (gridHeight[k], gridFlow[k]) = Point(new Vector2(lowX + i * sx, lowZ + j * sz), ref side, known ? 1 : 4);
                if (f != null) f.side[k] = side;
            }
        for (int p = 0; p < n; p++)
        {
            float gx = (places[p].x - lowX) / sx, gz = (places[p].z - lowZ) / sz;
            int i = Mathf.Clamp((int)gx, 0, nx - 2), j = Mathf.Clamp((int)gz, 0, nz - 2), k = j * Along + i;
            float u = gx - i, v = gz - j, a = (1f - u) * (1f - v), b = u * (1f - v), c = (1f - u) * v, d = u * v;
            height[p] = a * gridHeight[k] + b * gridHeight[k + 1] + c * gridHeight[k + Along] + d * gridHeight[k + Along + 1];
            velocity[p] = gridFlow[k] * a + gridFlow[k + 1] * b + gridFlow[k + Along] * c + gridFlow[k + Along + 1] * d;
        }
    }
}
