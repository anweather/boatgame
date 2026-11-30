using UnityEngine;

// The open sea as one function (D3, D12): a sum of Gerstner waves, evaluated at a point and a time. The
// shader (Sea.shader, SeaWaves.hlsl) and the CPU (buoyancy) both use it: the CPU works out each wave's
// phase from the shared clock in double precision (Advance) and hands the same numbers to the shader,
// so the two can't drift apart.
//
// The waves are a fixed wave bank (D12): for a seed, the same waves for ever, each with its own way,
// length and phase. The weather never changes which waves there are, only how high each one is (its
// energy), so the sea grows, turns and dies down without a jump. Sea.cs mixes the energy from the
// wind's last minutes (short waves follow the wind in seconds, long ones in minutes); the swell is a
// few waves of its own. Above a gale the long waves of the storm's sea are gathered into set bands close
// in length round its peak, so neighbouring waves beat into sets with lulls between (B158).
//
// Each wave i moves a point that rests at x0 (on the flat sea) to
//   x0 + Q a d cos f,   height a sin f,   where f = k (d . x0) - phase.
// Sharp crests come from Q (how far points crowd toward the crest). x0 is measured from an origin near
// the view (Advance), so the phase keeps its precision far from the world's middle.
//
// Nothing here is random (D2): ways, lengths and phase offsets come from a hash of the seed.
public sealed partial class SeaWaves
{
    public const int Bands = OpenBands + SetBands, Ways = 16, BankSize = OpenWaves + SetBands * SetWays;
    public const int OpenBands = 13, SetBands = 11, SetWays = 32, OpenWaves = OpenBands * Ways;
    /// <summary>The most waves the shader draws, and the most the CPU floats boats on (the highest of them).
    /// The same: a boat must float on the water that's drawn (D3). Floating on fewer left the hull tens of
    /// centimetres off the surface.</summary>
    public const int MaxDrawn = 64, MaxWaves = 64;
    const int SwellWaves = 3 + SwellBend.MostIslands * 2 + StormSwell.MostSwells * StormSwell.Bands;
    const float Gravity = 9.81f, FirstLength = 1.6f, BandRatio = 1.55f;
    public const float SetFirstLength = 80f, SetRatio = 1.13f, SetsFrom = 0.3f, SetsTaper = 0.12f, SetsWidth = 0.08f;

    /// <summary>A wave: its way (unit, xz), wavenumber k (2 pi / wavelength), height a (half the crest-to-trough), sharpness Q, angular speed.</summary>
    public struct Wave
    {
        public Vector2 dir;
        public float k, a, q, omega, phase0, tag;
    }

    public SwellBend bend;
    public StormSwell storms;

    static bool Bent(float tag) => tag > 1.5f && tag < StormSwell.FirstTag - 0.5f;
    double atX, atZ;
    readonly float[] shareNow = new float[MaxDrawn];
    int shared;
    bool seamEast;
    float seamNow;

    /// <summary>The waves the shader draws (<see cref="drawn"/> of them): the swell's, then the bank's highest
    /// first. The CPU floats boats on the first <see cref="count"/>.</summary>
    public readonly Wave[] waves = new Wave[MaxDrawn];
    public int count, drawn;
    // Each wave's height for the CPU: its own, less for the lowest few so a wave joins or leaves without a step.
    readonly float[] floatA = new float[MaxDrawn];
    /// <summary>The phase of each wave now, in [0, 2 pi), at the origin: worked out from the clock in double precision.</summary>
    public readonly float[] phase = new float[MaxDrawn];
    public readonly float[] phaseOther = new float[MaxDrawn];

    // The bank, and each of its waves' wavelength and way (degrees).
    readonly Wave[] bank = new Wave[BankSize];
    readonly float[] bankLength = new float[BankSize], bankAngle = new float[BankSize];
    int bankSeed;
    bool hasBank;
    readonly Wave[] swell = new Wave[SwellWaves];
    int swellCount;
    readonly float[] sortKey = new float[BankSize];
    readonly int[] sortIndex = new int[BankSize];
    float significant, meanPeriod = Surf.FirstPeriod;
    Vector2 meanToward;
    double surfPhaseA, surfPhaseB, surfWashA, surfWashB;
    float surfPeriodA = Surf.FirstPeriod, surfPeriodB = Surf.FirstPeriod * Surf.PeriodRatio, surfBlend;

    /// <summary>How long ago (s) the wind is asked about, for the sea's memory of it.</summary>
    public static readonly float[] Lags = { 0f, 15f, 30f, 60f, 100f, 150f, 220f, 300f, 400f, 520f };
    static float[,] memory;

    /// <summary>How much of a band's energy comes from the wind each lag ago: short waves follow the wind
    /// in seconds, the longest take minutes to grow and to die (each row adds up to 1).</summary>
    public static float[,] Memory
    {
        get
        {
            if (memory != null) return memory;
            var m = new float[Bands, Lags.Length];
            for (int b = 0; b < Bands; b++)
            {
                float tau = Mathf.Clamp(b < OpenBands ? 3f * FirstLength * Mathf.Pow(BandRatio, b) : 3f * BandLength(b), 20f, 300f);
                for (int j = 0; j < Lags.Length; j++)
                {
                    float from = j == 0 ? 0f : 0.5f * (Lags[j - 1] + Lags[j]);
                    float upTo = j + 1 < Lags.Length ? Mathf.Exp(-0.5f * (Lags[j] + Lags[j + 1]) / tau) : 0f;
                    m[b, j] = Mathf.Exp(-from / tau) - upTo;
                }
            }
            return memory = m;
        }
    }

    /// <summary>The band a wave of the bank is in.</summary>
    public static int Band(int i) => i < OpenWaves ? i / Ways : OpenBands + (i - OpenWaves) / SetWays;

    public static int BandWays(int b) => b < OpenBands ? Ways : SetWays;

    public static int BandStart(int b) => b < OpenBands ? b * Ways : OpenWaves + (b - OpenBands) * SetWays;

    public static float BandLength(float b) => b < OpenBands - 0.5f ? FirstLength * Mathf.Pow(BandRatio, b) : SetFirstLength * Mathf.Pow(SetRatio, b - OpenBands);

    public static float SetsShare(float strength) => Mathf.Clamp01(strength - 4f);

    public static float SetsGather(float x) => Mathf.SmoothStep(0f, 1f, (x - SetsFrom) / SetsTaper);

    public static float SetsSpike(float x) => Mathf.Exp(-0.5f * Sq(Mathf.Log(x) / SetsWidth));

    static float Sq(float v) => v * v;

    public Wave BankWave(int i) => bank[i];

    /// <summary>The bank for a seed: the waves there will ever be, all flat until given energy.</summary>
    public void Bank(int seed)
    {
        if (hasBank && bankSeed == seed) return;
        for (int b = 0; b < Bands; b++)
        {
            float turn = Seeded.Unit(seed, 1000 + b);
            int ways = BandWays(b);
            for (int w = 0; w < ways; w++)
            {
                int i = BandStart(b) + w;
                // Nudged off the even grid of lengths and ways, so the sea has no regular beat.
                float length = BandLength(b + (Seeded.Unit(seed, 2000 + i) - 0.5f) * 0.7f);
                float angle = (w + turn + (Seeded.Unit(seed, 3000 + i) - 0.5f) * 0.7f) * (360f / ways);
                var (dir, k) = AroundTheWorld(length, angle);
                bankLength[i] = 2f * Mathf.PI / k;
                bankAngle[i] = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                bank[i] = new Wave { dir = dir, k = k, omega = Mathf.Sqrt(Gravity * k), phase0 = Seeded.Unit(seed, 4000 + i) * 6.2831853f };
            }
        }
        bankSeed = seed;
        hasBank = true;
    }

    public static (Vector2 dir, float k) AroundTheWorld(float length, float angle)
    {
        double k = 2.0 * System.Math.PI / length, r = angle * System.Math.PI / 180.0;
        double cycle = 2.0 * System.Math.PI / World.Around;
        double kx = System.Math.Round(k * System.Math.Cos(r) / cycle) * cycle, kz = k * System.Math.Sin(r);
        double whole = System.Math.Sqrt(kx * kx + kz * kz);
        return (new Vector2((float)(kx / whole), (float)(kz / whole)), (float)whole);
    }

    /// <summary>The wind sea a steady wind raises: each bank wave's energy (its height squared), adding up to
    /// the sea's height for the wind's strength. Most is in the waves near the peak length and within about
    /// 40 degrees of the wind; shorter waves spread wider.</summary>
    public void WindSea(SeaWeather weather, float[] energy)
    {
        var (hs, lp) = ForStrength(weather.SeaStrength);
        float windAngle = Mathf.Atan2(weather.windToward.y, weather.windToward.x) * Mathf.Rad2Deg;
        float narrow = WaysNarrowing(weather.SeaStrength), sets = SetsShare(weather.SeaStrength);
        if (narrow != 1f) BandSpreads(windAngle, lp, narrow);
        float sum = 0f;
        for (int i = 0; i < BankSize; i++)
        {
            if (sets <= 0f && i >= OpenWaves)
            {
                energy[i] = 0f;
                continue;
            }
            float x = bankLength[i] / lp;
            float shape = x <= 1f ? Mathf.Pow(x, 2.2f) : Mathf.Exp(-(x - 1f) * (x - 1f) / 0.09f);
            float off = Mathf.Abs(Mathf.DeltaAngle(windAngle, bankAngle[i]));
            float e = off < 90f ? shape * Mathf.Pow(Mathf.Cos(off * Mathf.Deg2Rad), Mathf.Lerp(2f, 6f, Mathf.Clamp01(x)) * narrow) : 0f;
            if (narrow != 1f && bandNarrow[Band(i)] > 0f) e *= bandWide[Band(i)] / bandNarrow[Band(i)];
            energy[i] = e;
        }
        if (sets > 0f) GatherSets(energy, lp, sets);
        for (int i = 0; i < BankSize; i++) sum += energy[i];
        // Significant height Hs = 4 sqrt(sum a^2 / 2): scale the energies (a^2) to it.
        float scale = sum > 1e-9f ? hs * hs / (8f * sum) : 0f;
        for (int i = 0; i < BankSize; i++) energy[i] *= scale;
    }

    public void Remembered(System.Func<double, SeaWeather> past, double time, float[] into, float[] scratch)
    {
        System.Array.Clear(into, 0, into.Length);
        var m = Memory;
        for (int j = 0; j < Lags.Length; j++)
        {
            WindSea(past(System.Math.Max(0.0, time - Lags[j])), scratch);
            for (int i = 0; i < into.Length; i++) into[i] += m[Band(i), j] * scratch[i];
        }
        Grown(into);
    }

    public const float StormNarrowing = 7f, HurricaneNarrowing = 9f, StormSharpness = 0.95f;

    public static float WaysNarrowing(float strength) =>
        Mathf.Lerp(1f, StormNarrowing, Mathf.Clamp01(strength - 4f)) + (HurricaneNarrowing - StormNarrowing) * Mathf.Clamp01(strength - 5f);

    public static float CrestSharpness(float strength) => Mathf.Lerp(1f, StormSharpness, Mathf.Clamp01(strength - 4f));

    public void GatherSets(float[] energy, float lp, float sets)
    {
        int open = OpenWaves;
        float gathered = 0f, spike = 0f;
        for (int i = 0; i < open; i++)
        {
            float take = energy[i] * sets * SetsGather(bankLength[i] / lp);
            energy[i] -= take;
            gathered += take;
        }
        for (int i = open; i < BankSize; i++)
        {
            energy[i] *= SetsSpike(bankLength[i] / lp);
            spike += energy[i];
        }
        float into = spike > 1e-12f ? gathered / spike : 0f;
        for (int i = open; i < BankSize; i++) energy[i] *= into;
    }

    readonly float[] bandWide = new float[Bands], bandNarrow = new float[Bands];

    void BandSpreads(float windAngle, float lp, float narrow)
    {
        System.Array.Clear(bandWide, 0, Bands);
        System.Array.Clear(bandNarrow, 0, Bands);
        for (int i = 0; i < BankSize; i++)
        {
            float off = Mathf.Abs(Mathf.DeltaAngle(windAngle, bankAngle[i]));
            if (off >= 90f) continue;
            float c = Mathf.Cos(off * Mathf.Deg2Rad), n = Mathf.Lerp(2f, 6f, Mathf.Clamp01(bankLength[i] / lp));
            bandWide[Band(i)] += Mathf.Pow(c, n);
            bandNarrow[Band(i)] += Mathf.Pow(c, n * narrow);
        }
    }

    /// <summary>The sea as it is for the bank's energies and a swell: the highest waves, to draw and to float on.</summary>
    public void Set(float[] energy, SeaWeather weather)
    {
        // The swell: long, low, from wherever the far weather is. It can arrive before the wind does (a
        // storm's sign). A main wave and two near it in length and way, so it comes in sets.
        swellCount = 0;
        if (weather.swellHeight > 0.01f)
        {
            float a = weather.swellHeight * 0.5f;
            float angle = weather.swellToward.sqrMagnitude > 1e-6f ? Mathf.Atan2(weather.swellToward.y, weather.swellToward.x) * Mathf.Rad2Deg : 0f;
            AddSwell(angle, weather.swellLength, a * 0.84f, Seeded.Unit(bankSeed, 99));
            AddSwell(angle + 6f, weather.swellLength * 1.12f, a * 0.42f, Seeded.Unit(bankSeed, 98));
            AddSwell(angle - 5f, weather.swellLength * 0.9f, a * 0.35f, Seeded.Unit(bankSeed, 97));
            for (int i = 0; i < swellCount; i++) swell[i].tag = SwellBend.FarSwellWave;
            if (bend != null)
                for (int i = 0; i < bend.count; i++)
                    for (int side = 1; side >= -1; side -= 2)
                    {
                        var way = SwellBend.BentToward(bend.toward, side);
                        AddSwell(Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg, weather.swellLength, a * 0.84f, SwellBend.BentPhase(bend.islands[i], side) / 6.2831853f);
                        swell[swellCount - 1].tag = SwellBend.BentWave(i, side);
                    }
        }
        if (storms != null)
            for (int i = 0; i < storms.count; i++)
                for (int band = 0; band < StormSwell.Bands; band++)
                {
                    var (toward, length, a, phase) = storms.Wave(i, band);
                    if (a < 1e-3f) continue;
                    AddSwell(Mathf.Atan2(toward.y, toward.x) * Mathf.Rad2Deg, length, a, phase / 6.2831853f);
                    swell[swellCount - 1].tag = StormSwell.Tag(i, band);
                }

        // The bank's waves, highest first.
        for (int i = 0; i < BankSize; i++)
        {
            sortKey[i] = -energy[i];
            sortIndex[i] = i;
        }
        System.Array.Sort(sortKey, sortIndex);
        int room = MaxDrawn - swellCount, floatRoom = MaxWaves - swellCount;
        // A wave at the edge of the list is drawn (or floated on) at less than its height, down to nothing
        // for the first one left out: so the list can change without a step in the sea.
        float drawCut = Mathf.Sqrt(Mathf.Max(0f, -sortKey[room])), floatCut = Mathf.Sqrt(Mathf.Max(0f, -sortKey[floatRoom]));
        drawn = 0;
        float steep = 0f, sumSq = 0f;
        for (int i = 0; i < swellCount; i++)
        {
            waves[drawn] = swell[i];
            floatA[drawn++] = swell[i].a;
            if (Bent(swell[i].tag)) continue;
            steep += swell[i].a * swell[i].k * swell[i].a * swell[i].k;
            sumSq += swell[i].a * swell[i].a;
        }
        count = swellCount;
        for (int n = 0; n < room; n++)
        {
            float a = Mathf.Sqrt(Mathf.Max(0f, -sortKey[n]));
            a *= Edge(a, drawCut);
            if (a < 1e-4f) break;
            var w = bank[sortIndex[n]];
            w.a = a;
            waves[drawn] = w;
            floatA[drawn] = floatRoom >= room ? a : n < floatRoom ? a * Edge(a, floatCut) : 0f;
            if (floatA[drawn] > 1e-4f) count = drawn + 1;
            drawn++;
            steep += a * w.k * a * w.k;
            sumSq += a * a;
        }
        significant = 4f * Mathf.Sqrt(sumSq * 0.5f);
        float weighed = 0f, periods = 0f;
        for (int i = 0; i < drawn; i++)
        {
            float e = Bent(waves[i].tag) ? 0f : waves[i].a * waves[i].a;
            weighed += e;
            periods += e * 2f * Mathf.PI / waves[i].omega;
        }
        meanPeriod = weighed > 1e-9f ? periods / weighed : Surf.FirstPeriod;
        meanToward = Vector2.zero;
        for (int i = 0; i < drawn; i++) if (!Bent(waves[i].tag)) meanToward += waves[i].dir * (waves[i].a * waves[i].a);
        if (weighed > 1e-9f) meanToward /= weighed;
        // Sharpness: the same for every wave. Points crowd toward a crest by the sum of Q a k sin f, which
        // over so many waves is seldom far from nothing: Q makes three times its usual size the chop, so
        // the highest crests are sharp and fold a little (foam), and almost none loop right over.
        float usual = Mathf.Sqrt(steep * 0.5f);
        float q = usual > 1e-6f ? Mathf.Min(CrestSharpness(weather.SeaStrength) * Chop(significant) / (3f * usual), 4f) : 0f;
        for (int i = 0; i < drawn; i++) waves[i].q = q;
    }

    // 1 for a wave well above the cut, falling to 0 at it.
    static float Edge(float a, float cut) => cut <= 0f ? 1f : Mathf.Clamp01((a - cut) / cut);

    void AddSwell(float angle, float wavelength, float a, float phase)
    {
        float k = 2f * Mathf.PI / Mathf.Max(wavelength, 1f), r = angle * Mathf.Deg2Rad;
        swell[swellCount++] = new Wave { dir = new Vector2(Mathf.Cos(r), Mathf.Sin(r)), k = k, a = a, omega = Mathf.Sqrt(Gravity * k), phase0 = phase * 6.2831853f, tag = SwellBend.OrdinaryWave };
    }

    /// <summary>The sea a steady wind and swell would raise, all at once: for tests and a sea set by hand.</summary>
    public void Build(int seed, SeaWeather weather)
    {
        Bank(seed);
        var energy = new float[BankSize];
        WindSea(weather, energy);
        Set(energy, weather);
    }

    // Significant height (m), peak wavelength (m) and choppiness for each wind strength (GLOSSARY: Strength).
    // Roughly a fetch-limited sea: smaller than the open ocean's fully grown one, so a gale is frightening, not absurd.
    // Past a gale the sea is the open ocean's in a storm: a storm's waves stand as high as a house, a
    // hurricane's as high as a mast and a quarter of a kilometre from crest to crest.
    static readonly float[] SeaHs = { 0.08f, 0.35f, 0.9f, 1.9f, 3.6f, 7.5f, 13f }, SeaLength = { 6f, 13f, 26f, 48f, 80f, 140f, 220f },
        SeaChop = { 0.25f, 0.4f, 0.55f, 0.68f, 0.78f, 0.84f, 0.88f };

    static (float hs, float length) ForStrength(float strength) => (SeaWeather.Table(SeaHs, strength), SeaWeather.Table(SeaLength, strength));

    public const float MostGrown = 10f;

    public static void Grown(float[] energy)
    {
        float sum = 0f;
        for (int i = 0; i < energy.Length; i++) sum += energy[i];
        float most = MostGrown * MostGrown / 8f;
        if (sum <= most) return;
        float k = most / sum;
        for (int i = 0; i < energy.Length; i++) energy[i] *= k;
    }

    // The choppiness of a sea of a significant height: the higher, the sharper its crests.
    static float Chop(float hs)
    {
        if (hs <= SeaHs[0]) return SeaChop[0];
        for (int i = 1; i < SeaHs.Length; i++)
            if (hs <= SeaHs[i]) return Mathf.Lerp(SeaChop[i - 1], SeaChop[i], (hs - SeaHs[i - 1]) / (SeaHs[i] - SeaHs[i - 1]));
        return SeaChop[SeaHs.Length - 1];
    }

    /// <summary>Each wave's phase at a time (seconds on the shared clock) at an origin (world x, z): in double,
    /// so a long session and a far place keep their precision. Points are then measured from the origin.</summary>
    public void Advance(double time, double originX = 0.0, double originZ = 0.0)
    {
        atX = originX;
        atZ = originZ;
        seamEast = originX >= World.West + World.Half;
        double otherX = originX + (seamEast ? -World.Around : World.Around);
        for (int i = 0; i < drawn; i++)
        {
            ref var w = ref waves[i];
            phase[i] = PhaseAt(w, time, originX, originZ);
            phaseOther[i] = StormSwell.IsStormWave(w.tag) ? phase[i] : PhaseAt(w, time, otherX, originZ);
        }
        float rung = Mathf.Clamp(Mathf.Log(meanPeriod / Surf.FirstPeriod) / Mathf.Log(Surf.PeriodRatio), 0f, 10f);
        int low = Mathf.Min((int)rung, 9);
        surfPeriodA = Surf.FirstPeriod * Mathf.Pow(Surf.PeriodRatio, low);
        surfPeriodB = surfPeriodA * Surf.PeriodRatio;
        surfBlend = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((rung - low - 0.25f) / 0.5f));
        surfPhaseA = time / surfPeriodA - System.Math.Floor(time / surfPeriodA);
        surfPhaseB = time / surfPeriodB - System.Math.Floor(time / surfPeriodB);
        surfWashA = Surf.WashCount(time, surfPeriodA);
        surfWashB = Surf.WashCount(time, surfPeriodB);
    }

    static float PhaseAt(in Wave w, double time, double originX, double originZ)
    {
        double p = w.omega * time + w.phase0 - w.k * (w.dir.x * originX + w.dir.y * originZ);
        p -= System.Math.Floor(p / (2.0 * System.Math.PI)) * (2.0 * System.Math.PI);
        return (float)p;
    }

    public float SeamShare(double worldX)
    {
        double u = worldX + (seamEast ? 0.0 : World.Around);
        double t = (u - (World.East - World.SeamBand)) / (2.0 * World.SeamBand);
        float s = t <= 0.0 ? 0f : t >= 1.0 ? 1f : (float)(t * t * (3.0 - 2.0 * t));
        return seamEast ? s : 1f - s;
    }

    public Vector2 SeamTurn(int i)
    {
        double d = (double)phase[i] - phaseOther[i];
        return new Vector2((float)System.Math.Cos(d), (float)System.Math.Sin(d));
    }

    public bool SeamEast => seamEast;

    public float MeanPeriod => meanPeriod;

    /// <summary>Where the sea moves a point resting at x0 (measured from the origin), as an offset from it (x, height, z).</summary>
    public Vector3 Displacement(Vector2 x0)
    {
        Shares(x0);
        return Displaced(x0);
    }

    public float Share(int i, Vector2 world) => i >= drawn ? 1f : Share(waves[i].tag, world);

    float Share(float tag, Vector2 world)
    {
        if (tag < 0.5f) return 1f;
        if (StormSwell.IsStormWave(tag)) return storms != null ? storms.Share(tag, world) : 1f;
        return bend != null ? bend.Share(tag, world) : 1f;
    }

    void Shares(Vector2 x0)
    {
        shared = 0;
        seamNow = SeamShare(atX + x0.x);
        if (bend == null && storms == null) return;
        var world = new Vector2((float)(atX + x0.x), (float)(atZ + x0.y));
        for (int i = 0; i < count && waves[i].tag > 0.5f; i++)
        {
            shareNow[i] = Share(waves[i].tag, world);
            shared = i + 1;
        }
    }

    float ShareNow(int i) => i < shared ? shareNow[i] : 1f;

    Vector3 Displaced(Vector2 x0) =>
        seamNow <= 0f ? DisplacedBy(phase, x0) : seamNow >= 1f ? DisplacedBy(phaseOther, x0) : Vector3.LerpUnclamped(DisplacedBy(phase, x0), DisplacedBy(phaseOther, x0), seamNow);

    Vector3 DisplacedBy(float[] phase, Vector2 x0)
    {
        Vector3 o = Vector3.zero;
        for (int i = 0; i < count; i++)
        {
            ref var w = ref waves[i];
            float f = w.k * (w.dir.x * x0.x + w.dir.y * x0.y) - phase[i];
            float c = Mathf.Cos(f), s = Mathf.Sin(f), a = floatA[i] * ShareNow(i);
            o.x += w.q * a * w.dir.x * c;
            o.z += w.q * a * w.dir.y * c;
            o.y += a * s;
        }
        return o;
    }

    /// <summary>The water's own velocity (its orbit) at the surface point that rests at x0.</summary>
    public Vector3 Velocity(Vector2 x0)
    {
        Shares(x0);
        return seamNow <= 0f ? VelocityBy(phase, x0) : seamNow >= 1f ? VelocityBy(phaseOther, x0) : Vector3.LerpUnclamped(VelocityBy(phase, x0), VelocityBy(phaseOther, x0), seamNow);
    }

    Vector3 VelocityBy(float[] phase, Vector2 x0)
    {
        Vector3 v = Vector3.zero;
        for (int i = 0; i < count; i++)
        {
            ref var w = ref waves[i];
            float f = w.k * (w.dir.x * x0.x + w.dir.y * x0.y) - phase[i];
            float c = Mathf.Cos(f), s = Mathf.Sin(f), a = floatA[i] * ShareNow(i);
            v.x += a * w.dir.x * w.omega * s;
            v.z += a * w.dir.y * w.omega * s;
            v.y -= a * w.omega * c;
        }
        return v;
    }

    /// <summary>
    /// The sea's surface height at a point (x, z from the origin), and the water's velocity there. The
    /// waves move points sideways too, so this finds the resting point x0 whose displaced position lands
    /// on (x, z) (a few fixed-point steps; converges while the waves don't loop over).
    /// </summary>
    public (float height, Vector3 velocity) Sample(Vector2 xz, int iterations = 4, float rough = 1f)
    {
        Vector2 x0 = xz;
        Vector3 d = Vector3.zero;
        Shares(xz);
        for (int i = 0; i < iterations; i++)
        {
            d = Displaced(x0) * rough;
            x0 = xz - new Vector2(d.x, d.z);
        }
        var (height, v) = seamNow <= 0f ? HeightBy(phase, x0) : seamNow >= 1f ? HeightBy(phaseOther, x0) : Faded(HeightBy(phase, x0), HeightBy(phaseOther, x0), seamNow);
        return (height * rough, v * rough);
    }

    static (float, Vector3) Faded((float h, Vector3 v) a, (float h, Vector3 v) b, float t) => (Mathf.LerpUnclamped(a.h, b.h, t), Vector3.LerpUnclamped(a.v, b.v, t));

    struct FlatWave
    {
        public float k, dirX, dirZ, sideX, sideZ, up, flowX, flowZ, flowDown;
    }

    readonly FlatWave[] flat = new FlatWave[MaxDrawn], flatHere = new FlatWave[MaxDrawn];

    void Flatten(ref FlatWave into, int i, float a)
    {
        ref var w = ref waves[i];
        float qa = w.q * a;
        into.k = w.k;
        into.dirX = w.dir.x;
        into.dirZ = w.dir.y;
        into.sideX = qa * w.dir.x;
        into.sideZ = qa * w.dir.y;
        into.up = a;
        into.flowX = a * w.dir.x * w.omega;
        into.flowZ = a * w.dir.y * w.omega;
        into.flowDown = a * w.omega;
    }

    public void SampleMany(Vector3[] places, int n, float[] height, Vector3[] velocity, float level)
    {
        for (int i = 0; i < count; i++)
        {
            Flatten(ref flat[i], i, floatA[i]);
            flatHere[i] = flat[i];
        }
        var phaseNow = new System.ReadOnlySpan<float>(phase, 0, count);
        var phaseAcross = new System.ReadOnlySpan<float>(phaseOther, 0, count);
        int stale = 0;
        for (int p = 0; p < n; p++)
        {
            var xz = new Vector2(places[p].x, places[p].z);
            Shares(xz);
            for (int i = shared; i < stale; i++) flatHere[i] = flat[i];
            for (int i = 0; i < shared; i++) Flatten(ref flatHere[i], i, floatA[i] * shareNow[i]);
            stale = shared;
            var here = new System.ReadOnlySpan<FlatWave>(shared > 0 ? flatHere : flat, 0, count);
            Vector2 x0 = xz;
            for (int step = 0; step < 4; step++)
            {
                Vector2 side = seamNow <= 0f ? SideBy(here, phaseNow, x0) : seamNow >= 1f ? SideBy(here, phaseAcross, x0) : Vector2.LerpUnclamped(SideBy(here, phaseNow, x0), SideBy(here, phaseAcross, x0), seamNow);
                x0 = xz - side;
            }
            var (h, v) = seamNow <= 0f ? HeightBy(here, phaseNow, x0) : seamNow >= 1f ? HeightBy(here, phaseAcross, x0) : Faded(HeightBy(here, phaseNow, x0), HeightBy(here, phaseAcross, x0), seamNow);
            height[p] = level + h;
            velocity[p] = v;
        }
    }

    static Vector2 SideBy(System.ReadOnlySpan<FlatWave> here, System.ReadOnlySpan<float> phase, Vector2 x0)
    {
        float x = 0f, z = 0f;
        for (int i = 0; i < here.Length && i < phase.Length; i++)
        {
            ref readonly var w = ref here[i];
            float c = SureTrig.Cos(w.k * (w.dirX * x0.x + w.dirZ * x0.y) - phase[i]);
            x += w.sideX * c;
            z += w.sideZ * c;
        }
        return new Vector2(x, z);
    }

    static (float, Vector3) HeightBy(System.ReadOnlySpan<FlatWave> here, System.ReadOnlySpan<float> phase, Vector2 x0)
    {
        float height = 0f;
        Vector3 v = Vector3.zero;
        for (int i = 0; i < here.Length && i < phase.Length; i++)
        {
            ref readonly var w = ref here[i];
            var (s, c) = SureTrig.SinCos(w.k * (w.dirX * x0.x + w.dirZ * x0.y) - phase[i]);
            height += w.up * s;
            v.x += w.flowX * s;
            v.z += w.flowZ * s;
            v.y -= w.flowDown * c;
        }
        return (height, v);
    }

    (float, Vector3) HeightBy(float[] phase, Vector2 x0)
    {
        float height = 0f;
        Vector3 v = Vector3.zero;
        for (int i = 0; i < count; i++)
        {
            ref var w = ref waves[i];
            float f = w.k * (w.dir.x * x0.x + w.dir.y * x0.y) - phase[i];
            float c = Mathf.Cos(f), s = Mathf.Sin(f), a = floatA[i] * ShareNow(i);
            height += a * s;
            v.x += a * w.dir.x * w.omega * s;
            v.z += a * w.dir.y * w.omega * s;
            v.y -= a * w.omega * c;
        }
        return (height, v);
    }

    /// <summary>How many times as high the sea would stand, in time, in a wind so much stronger (or weaker) than this one.</summary>
    public static float Higher(float strength, float by) =>
        Mathf.Clamp(SeaWeather.Table(SeaHs, Mathf.Clamp(strength + by, 0f, 6f)) / Mathf.Max(SeaWeather.Table(SeaHs, strength), 0.02f), 0.5f, 2f);

    /// <summary>The significant height (m) of the waves boats float on: a little under the sea's as drawn.</summary>
    public float FloatedHeight
    {
        get
        {
            float sum = 0f;
            for (int i = 0; i < count; i++) sum += floatA[i] * floatA[i];
            return 4f * Mathf.Sqrt(sum * 0.5f);
        }
    }

    /// <summary>The significant height (m) of the sea as drawn: about the average of the highest third of the waves.</summary>
    public float SignificantHeight => significant;

    public const float SwellTurn = 40f, SwellWander = 18f, SwellWanderHours = 10f, SwellRipple = 4f, SwellRippleHours = 2.7f;
    public const float SwellHeight = 1.2f, SwellHeightWander = 0.1f, SwellHeightHours = 6.5f, SwellLength = 100f, SwellLengthWander = 10f, SwellLengthHours = 7.3f;

    public static (Vector2 toward, float height, float length) FarSwell(int seed, double weather, float strength)
    {
        var far = FarSwell(seed, weather);
        if (strength != 1f) far.height *= strength;
        return far;
    }

    public static (Vector2 toward, float height, float length) FarSwell(int seed, double weather)
    {
        double hours = weather / 3600.0;
        var steering = WeatherCells.Steering(seed);
        float angle = Mathf.Atan2(steering.y, steering.x) * Mathf.Rad2Deg
            + Mathf.Lerp(-SwellTurn, SwellTurn, Seeded.Unit(seed, 5000))
            + SwellWander * Wander(hours, SwellWanderHours, Seeded.Unit(seed, 5001))
            + SwellRipple * Wander(hours, SwellRippleHours, Seeded.Unit(seed, 5002));
        float r = angle * Mathf.Deg2Rad;
        float height = SwellHeight + SwellHeightWander * Wander(hours, SwellHeightHours, Seeded.Unit(seed, 5003));
        float length = SwellLength + SwellLengthWander * Wander(hours, SwellLengthHours, Seeded.Unit(seed, 5004));
        return (new Vector2(Mathf.Cos(r), Mathf.Sin(r)), height, length);
    }

    static float Wander(double hours, float period, float start) =>
        (float)System.Math.Sin(2.0 * System.Math.PI * (hours / period + start));

    public static SeaWeather WithFarSwell(SeaWeather w, int seed, double weather, float strength)
    {
        var (toward, height, length) = FarSwell(seed, weather, strength);
        w.swellToward = toward;
        w.swellHeight = height;
        w.swellLength = length;
        return w;
    }

    public static float Period(float wavelength) => Mathf.Sqrt(2f * Mathf.PI * Mathf.Max(wavelength, 1f) / Gravity);
}

public static class SureTrig
{
    public const float Farthest = 100000f;
    const double TwoOverPi = 6.36619772367581382433e-01, Pio2A = 1.57079632673412561417e+00, Pio2B = 6.07710050630396597660e-11, Pio2C = 2.02226624871116645580e-21;
    const double Doubt = 2.8421709430404007e-14, Rounder = 6755399441055744.0;
    const double S1 = -1.66666666666666324348e-01, S2 = 8.33333333332248946124e-03, S3 = -1.98412698298579493134e-04, S4 = 2.75573137070700676789e-06, S5 = -2.50507602534068634195e-08, S6 = 1.58969099521155010221e-10;
    const double C1 = 4.16666666666666019037e-02, C2 = -1.38888888888741095749e-03, C3 = 2.48015872894767294178e-05, C4 = -2.75573143513906633035e-07, C5 = 2.08757232129817482790e-09, C6 = -1.13596475577881948265e-11;
    const long Sign = long.MinValue;

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static float Cos(float f)
    {
        if (!(System.Math.Abs(f) <= Farthest)) return Mathf.Cos(f);
        long q = Quarter(f, out long sin, out long cos), odd = -(q & 1);
        double c = Bits((cos & ~odd | sin & odd) ^ ((q + 1) << 62 & Sign));
        return Sure(c, out float sure) ? sure : Mathf.Cos(f);
    }

    public static float Sin(float f)
    {
        if (!(System.Math.Abs(f) <= Farthest) || f == 0f) return Mathf.Sin(f);
        long q = Quarter(f, out long sin, out long cos), odd = -(q & 1);
        double s = Bits((sin & ~odd | cos & odd) ^ (q << 62 & Sign));
        return Sure(s, out float sure) ? sure : Mathf.Sin(f);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static (float sin, float cos) SinCos(float f)
    {
        if (!(System.Math.Abs(f) <= Farthest) || f == 0f) return (Mathf.Sin(f), Mathf.Cos(f));
        long q = Quarter(f, out long sin, out long cos), odd = -(q & 1);
        double s = Bits((sin & ~odd | cos & odd) ^ (q << 62 & Sign)), c = Bits((cos & ~odd | sin & odd) ^ ((q + 1) << 62 & Sign));
        return (Sure(s, out float sureSin) ? sureSin : Mathf.Sin(f), Sure(c, out float sureCos) ? sureCos : Mathf.Cos(f));
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static bool Sure(double v, out float rounded)
    {
        double doubt = System.Math.Abs(v) * Doubt;
        rounded = (float)(v - doubt);
        return rounded == (float)(v + doubt);
    }

    static double Bits(long bits) => System.BitConverter.Int64BitsToDouble(bits);

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    static long Quarter(double x, out long sin, out long cos)
    {
        double big = x * TwoOverPi + Rounder, n = big - Rounder;
        double r = x - n * Pio2A - n * Pio2B - n * Pio2C, z = r * r, v = z * r;
        double h = 0.5 * z, w = 1.0 - h;
        sin = System.BitConverter.DoubleToInt64Bits(r + v * (S1 + z * (S2 + z * (S3 + z * (S4 + z * (S5 + z * S6))))));
        cos = System.BitConverter.DoubleToInt64Bits(w + (1.0 - w - h + z * (z * (C1 + z * (C2 + z * (C3 + z * (C4 + z * (C5 + z * C6))))))));
        return System.BitConverter.DoubleToInt64Bits(big);
    }
}
