using UnityEngine;

// The weather over the map: a handful of weather cells, each tens of kilometres across, drifting with
// the wind. Each lives out a life: it builds (cumulus growing into towers), then either becomes a storm
// (a dark cumulonimbus with an anvil, a grey sheet round it, rain under it, a gale beneath) or gives up
// and dissipates; when it's gone another is born somewhere else. Between them the air is drier or
// damper by region: clear sky, fair-weather cumulus, grey sheets of stratocumulus.
//
// It's a pure function of the seed and the shared clock (D2, D3): every player sees the same storms,
// and a storm always builds for minutes before it breaks, where you can watch it (a sign, D2). The world
// wraps every MapSize metres, as the cloud map does.
public static class WeatherCells
{
    public const float MapSize = Sky.MapSize;
    public const int Slots = 10;

    /// <summary>One cell now: where it is (world x, z), how big, and how far along its life.</summary>
    public struct Cell
    {
        public Vector2 at;
        public float radius;
        /// <summary>How strong it is now (0 none, 1 a mature storm).</summary>
        public float intensity;
        /// <summary>How much of a storm it is now (0 building cumulus, 1 a thunderstorm).</summary>
        public float storm;
        /// <summary>It will become a storm (else it dissipates).</summary>
        public bool fate;
        /// <summary>How far through its life (0..1).</summary>
        public float age;
    }

    /// <summary>The weather at a place: how damp the air is (0 clear, 1 cloud everywhere), how stormy,
    /// how much grey sheet overhead, and how tall a building cell's towers stand there (0..1 of the sky).</summary>
    public struct Local
    {
        public float humidity, storm, overcast, tops;
        /// <summary>The sheets a front brings (D11), each 0..1: a high milky veil (cirrostratus; thin, it
        /// breaks into ripples, cirrocumulus), a grey middle veil (altostratus), a thick dark sheet
        /// that rains (nimbostratus), and a low featureless sheet (stratus; fog near 1).</summary>
        public float high, mid, rainSheet, stratus;
    }

    /// <summary>Every cell at a time. The drift is how the clouds have moved with the wind (m).</summary>
    public static void Cells(int seed, double time, Vector2 drift, Cell[] into)
    {
        for (int i = 0; i < Slots; i++)
        {
            // Each slot lives about 40-55 minutes, then is born again elsewhere; slots are out of step.
            float period = Mathf.Lerp(2400f, 3300f, H(seed, i, 0, 1));
            // The first slot starts a quarter through its life: building in sight of the start.
            double t = time + (i == 0 ? 0.25f : H(seed, i, 0, 2)) * period;
            long generation = (long)System.Math.Floor(t / period);
            float life = (float)(t - generation * period) / period;
            int g = (int)(generation & 0x7fffffff);

            var c = new Cell { age = life };
            c.fate = H(seed, i, g, 3) < 0.45f;
            c.radius = Mathf.Lerp(9000f, 18000f, H(seed, i, g, 4));
            var start = new Vector2(H(seed, i, g, 5) - 0.5f, H(seed, i, g, 6) - 0.5f) * MapSize;
            float a = H(seed, i, g, 7) * Mathf.PI * 2f;
            var own = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Mathf.Lerp(1f, 4f, H(seed, i, g, 8));
            c.at = start + own * (life * period) + drift;
            // The first cell is in sight of the start at the start, already building: a tower to watch.
            if (i == 0 && generation == 0)
            {
                c.at = new Vector2(8000f, 34000f) + own * (life * period) + drift;
                c.fate = true;
            }

            // Builds over the first 40% of its life; a storm's peak from 45% to 75%; fades by the end.
            float build = Mathf.SmoothStep(0f, 1f, life / 0.4f);
            float fade = 1f - Mathf.SmoothStep(0f, 1f, (life - 0.75f) / 0.25f);
            float peak = c.fate ? 1f : Mathf.Lerp(0.45f, 0.65f, H(seed, i, g, 9));
            c.intensity = build * fade * peak;
            c.storm = c.fate ? Mathf.SmoothStep(0f, 1f, (life - 0.38f) / 0.15f) * fade : 0f;
            into[i] = c;
        }
    }

    /// <summary>The weather at a place, from the cells and the background damp.</summary>
    public static Local At(int seed, Vector2 xz, Vector2 drift, Cell[] cells)
    {
        var l = new Local();
        // The background: damper and drier regions, moving with the wind, tens of kilometres across.
        var p = (xz - drift) / MapSize;
        float damp = 0.65f * Lattice(p.x, p.y, 4, seed) + 0.35f * Lattice(p.x, p.y, 8, seed + 1);
        l.humidity = Mathf.Clamp01((damp - 0.3f) * 1.6f);
        l.overcast = Mathf.Clamp01((damp - 0.68f) * 3f) * 0.6f; // the dampest regions sheet over
        l.tops = 0f;
        foreach (var c in cells)
        {
            if (c.intensity <= 0f) continue;
            var d = Wrap(xz - c.at);
            float r = d.magnitude / c.radius;
            if (r >= 1.5f) continue;
            float f = Bump(r);
            float core = Bump(r / 0.8f);
            l.humidity = Mathf.Max(l.humidity, Mathf.Clamp01(l.humidity + c.intensity * f));
            // The cell's own cloud: a mass of towers in its middle, taller as it builds, lower as it fades.
            l.tops = Mathf.Max(l.tops, c.intensity * 0.9f * Bump(r / 0.45f));
            l.storm = Mathf.Max(l.storm, c.storm * c.intensity * core);
            l.overcast = Mathf.Max(l.overcast, c.storm * c.intensity * Bump(r / 1.3f) * 0.7f);
        }
        return l;
    }

    // The shortest way across the wrapping map.
    static Vector2 Wrap(Vector2 d) => new(Mathf.Repeat(d.x + MapSize * 0.5f, MapSize) - MapSize * 0.5f, Mathf.Repeat(d.y + MapSize * 0.5f, MapSize) - MapSize * 0.5f);

    // 1 in the middle, 0 at r = 1, smooth.
    static float Bump(float r) => r >= 1f ? 0f : (1f - r * r) * (1f - r * r);

    static float H(int seed, int slot, int generation, int salt)
    {
        unchecked
        {
            uint h = (uint)seed * 0x27D4EB2Fu ^ (uint)(slot + 1) * 0x165667B1u ^ (uint)(generation + 7) * 0x9E3779B1u ^ (uint)(salt + 1) * 0x85EBCA77u;
            h ^= h >> 15;
            h *= 0x85EBCA77u;
            h ^= h >> 13;
            h *= 0xC2B2AE3Du;
            h ^= h >> 16;
            return (h & 0xFFFFFF) / 16777216f;
        }
    }

    // Smooth value noise tiling over [0,1)^2 with n cells.
    static float Lattice(float u, float v, int n, int seed)
    {
        float x = Mathf.Repeat(u, 1f) * n, y = Mathf.Repeat(v, 1f) * n;
        int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
        float fx = x - x0, fy = y - y0;
        fx = fx * fx * (3f - 2f * fx);
        fy = fy * fy * (3f - 2f * fy);
        float V(int a, int b) => H(seed, ((a % n) + n) % n, ((b % n) + n) % n, 40 + n);
        return Mathf.Lerp(Mathf.Lerp(V(x0, y0), V(x0 + 1, y0), fx), Mathf.Lerp(V(x0, y0 + 1), V(x0 + 1, y0 + 1), fx), fy);
    }
}
