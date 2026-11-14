using UnityEngine;

// The open sea as one function (D3): a sum of Gerstner waves fixed by the world's seed, the wind and
// the swell, evaluated at a point and a time. The shader (Sea.shader, SeaWaves.hlsl) and the CPU
// (buoyancy) both use it: the CPU works out each wave's phase from the shared clock in double
// precision (Advance) and hands the same numbers to the shader, so the two can't drift apart.
//
// Each wave i moves a point that rests at x0 (on the flat sea) to
//   x0 + Q a d cos f,   height a sin f,   where f = k (d . x0) - phase.
// Sharp crests come from Q (how far points crowd toward the crest).
//
// Nothing here is random (D2): directions and phase offsets come from a hash of the seed.
public sealed class SeaWaves
{
    public const int MaxWaves = 8;
    const float Gravity = 9.81f;

    /// <summary>A wave: its way (unit, xz), wavenumber k (2 pi / wavelength), height a (half the crest-to-trough), sharpness Q, angular speed.</summary>
    public struct Wave
    {
        public Vector2 dir;
        public float k, a, q, omega, phase0;
    }

    public readonly Wave[] waves = new Wave[MaxWaves];
    public int count;
    // The phase of each wave now, in [0, 2 pi): worked out from the clock in double precision.
    public readonly float[] phase = new float[MaxWaves];

    /// <summary>The sea for a wind strength (0 calm .. 4 gale), a wind direction (xz, the way the wind blows toward), and a swell from far away.</summary>
    public void Build(int seed, SeaWeather weather)
    {
        count = 0;
        // The swell: long, low, from wherever the far weather is. It can arrive before the wind does (a storm's sign).
        if (weather.swellHeight > 0.01f)
            Add(Dir(weather.swellToward), weather.swellLength, weather.swellHeight * 0.5f, 0.2f, Hash(seed, 99) * 6.2831853f);

        // The wind sea: a peak wavelength and significant height for the wind's strength, spread over a few
        // shorter waves within about 40 degrees of the wind.
        var (hs, lp, chop) = WindSea(weather.windStrength);
        float[] lengths = { 1.0f, 0.72f, 0.53f, 0.39f, 0.29f, 0.21f, 0.155f };
        float[] spread = { 0f, 28f, -22f, 38f, -35f, 14f, -9f };
        float sumSq = 0f;
        var raw = new float[lengths.Length];
        for (int i = 0; i < lengths.Length; i++)
        {
            raw[i] = Mathf.Pow(lengths[i], 1.1f);
            sumSq += raw[i] * raw[i];
        }
        // Significant height Hs = 4 sqrt(sum a^2 / 2): scale the waves to it.
        float scale = hs / (4f * Mathf.Sqrt(sumSq * 0.5f));
        float windAngle = Mathf.Atan2(weather.windToward.y, weather.windToward.x) * Mathf.Rad2Deg;
        int n = Mathf.Min(lengths.Length, MaxWaves - count);
        for (int i = 0; i < n; i++)
        {
            float jitter = (Hash(seed, i) - 0.5f) * 12f;
            float angle = (windAngle + spread[i] + jitter) * Mathf.Deg2Rad;
            Add(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)), lp * lengths[i], raw[i] * scale, chop / n, Hash(seed, i + 17) * 6.2831853f);
        }
    }

    // Significant height (m), peak wavelength (m) and choppiness for each wind strength (GLOSSARY: Strength).
    // Roughly a fetch-limited sea: smaller than the open ocean's fully grown one, so a gale is frightening, not absurd.
    static (float hs, float length, float chop) WindSea(float strength)
    {
        float[] hs = { 0.08f, 0.35f, 0.9f, 1.9f, 3.6f };
        float[] length = { 6f, 13f, 26f, 48f, 80f };
        float[] chop = { 0.25f, 0.4f, 0.55f, 0.68f, 0.78f };
        float s = Mathf.Clamp(strength, 0f, 4f);
        int lo = Mathf.FloorToInt(Mathf.Min(s, 3.999f));
        float t = s - lo;
        return (Mathf.Lerp(hs[lo], hs[lo + 1], t), Mathf.Lerp(length[lo], length[lo + 1], t), Mathf.Lerp(chop[lo], chop[lo + 1], t));
    }

    void Add(Vector2 dir, float wavelength, float a, float qShare, float phase0)
    {
        if (count >= MaxWaves) return;
        float k = 2f * Mathf.PI / wavelength;
        // Sharpness as a share of the most a sum can take without looping over (sum of Q a k <= 1).
        // The shares add up to under 1 (the swell's 0.2 and the wind sea's chop), so crests sharpen but never fold.
        float q = a * k > 1e-5f ? qShare / (a * k) : 0f;
        waves[count++] = new Wave { dir = dir.normalized, k = k, a = a, q = q, omega = Mathf.Sqrt(Gravity * k), phase0 = phase0 };
    }

    /// <summary>Each wave's phase at a time (seconds on the shared clock), in double so a long session keeps its precision.</summary>
    public void Advance(double time)
    {
        for (int i = 0; i < count; i++)
        {
            double p = waves[i].omega * time + waves[i].phase0;
            p -= System.Math.Floor(p / (2.0 * System.Math.PI)) * (2.0 * System.Math.PI);
            phase[i] = (float)p;
        }
    }

    /// <summary>Where the sea moves a point resting at x0, as an offset from it (x, height, z).</summary>
    public Vector3 Displacement(Vector2 x0)
    {
        Vector3 o = Vector3.zero;
        for (int i = 0; i < count; i++)
        {
            ref var w = ref waves[i];
            float f = w.k * (w.dir.x * x0.x + w.dir.y * x0.y) - phase[i];
            float c = Mathf.Cos(f), s = Mathf.Sin(f);
            o.x += w.q * w.a * w.dir.x * c;
            o.z += w.q * w.a * w.dir.y * c;
            o.y += w.a * s;
        }
        return o;
    }

    /// <summary>The water's own velocity (its orbit) at the surface point that rests at x0.</summary>
    public Vector3 Velocity(Vector2 x0)
    {
        Vector3 v = Vector3.zero;
        for (int i = 0; i < count; i++)
        {
            ref var w = ref waves[i];
            float f = w.k * (w.dir.x * x0.x + w.dir.y * x0.y) - phase[i];
            float c = Mathf.Cos(f), s = Mathf.Sin(f);
            // d/dt of the displacement, with df/dt = -omega.
            v.x += w.q * w.a * w.dir.x * w.omega * s;
            v.z += w.q * w.a * w.dir.y * w.omega * s;
            v.y -= w.a * w.omega * c;
        }
        return v;
    }

    /// <summary>
    /// The sea's surface height at a world point (x, z), and the water's velocity there. The waves move
    /// points sideways too, so this finds the resting point x0 whose displaced position lands on (x, z)
    /// (a few fixed-point steps; converges while the waves don't loop over).
    /// </summary>
    public (float height, Vector3 velocity) Sample(Vector2 xz, int iterations = 4)
    {
        Vector2 x0 = xz;
        Vector3 d = Vector3.zero;
        for (int i = 0; i < iterations; i++)
        {
            d = Displacement(x0);
            x0 = xz - new Vector2(d.x, d.z);
        }
        d = Displacement(x0);
        return (d.y, Velocity(x0));
    }

    /// <summary>The significant height (m) of the sea as built: about the average of the highest third of the waves.</summary>
    public float SignificantHeight
    {
        get
        {
            float sum = 0f;
            for (int i = 0; i < count; i++) sum += waves[i].a * waves[i].a;
            return 4f * Mathf.Sqrt(sum * 0.5f);
        }
    }

    // A fixed number in [0, 1) from the seed and an index (no randomness, D2).
    static float Hash(int seed, int i)
    {
        unchecked
        {
            uint h = (uint)seed * 0x9E3779B1u ^ (uint)(i + 1) * 0x85EBCA77u;
            h ^= h >> 15;
            h *= 0x2C1B3C6Du;
            h ^= h >> 12;
            h *= 0x297A2D39u;
            h ^= h >> 15;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }

    static Vector2 Dir(Vector2 v) => v.sqrMagnitude > 1e-6f ? v.normalized : Vector2.right;
}

/// <summary>The weather the sea is built from: the wind here and the swell from far away.</summary>
[System.Serializable]
public struct SeaWeather
{
    [Tooltip("The wind's strength: 0 calm, 1 light, 2 fresh, 3 strong, 4 gale.")]
    [Range(0f, 4f)] public float windStrength;
    [Tooltip("The way the wind blows toward (x, z).")]
    public Vector2 windToward;
    [Tooltip("The swell's height crest to trough (m): from weather far away.")]
    public float swellHeight;
    [Tooltip("The swell's wavelength (m).")]
    public float swellLength;
    [Tooltip("The way the swell runs toward (x, z).")]
    public Vector2 swellToward;

    /// <summary>The wind's speed (m/s) at its strength.</summary>
    public float WindSpeed
    {
        get
        {
            float[] speed = { 1f, 4f, 8f, 13f, 20f };
            float s = Mathf.Clamp(windStrength, 0f, 4f);
            int lo = Mathf.FloorToInt(Mathf.Min(s, 3.999f));
            return Mathf.Lerp(speed[lo], speed[lo + 1], s - lo);
        }
    }

    /// <summary>The wind's velocity (m/s) over the sea, in world space.</summary>
    public Vector3 Wind
    {
        get
        {
            var d = windToward.sqrMagnitude > 1e-6f ? windToward.normalized : Vector2.right;
            return new Vector3(d.x, 0f, d.y) * WindSpeed;
        }
    }
}
