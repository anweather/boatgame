using System;
using UnityEngine;

// The ground of the smoking cone's landing quarter (docs/design/studies/city-from-ground/quarters/cone/): one mountain shaped by hand on a 900 m square, no seed: a cove of black sand between two old lava flows on its south shore, seven level terraces cut into the slope over it, the one stair's ramp straight up the fall line, the rim's low lip where the fire temple stands, and behind it the broken crater with its lake of fire, its far wall twice as high. Places are said as a radius from the crater's middle and an arc along it (At: metres east of the stair at that radius); every terrace's rock face stands at its back radius.
public sealed class ConeLandingGround : ITestGround
{
    public const string BareKey = "cone-landing-bare";
    public const float Behind = 0.45f, Span = 900f, Rise = 5.5f, Landing = 2.2f, QuayEdge = 300f, QuayHalf = 27f, LakeLevel = 41f, Rim = 60f, Platform = 64f, PlatformAt = 75f, PlatformReach = 23f, Cut = 66f, Fade = 26f;
    public const float FlightLow = 151.2f, FlightRun = 23.8f, RestLong = 6f;
    public static readonly Vector2 Middle = new(450f, 600f);
    public static readonly float[] Backs = { 267.5f, 247.5f, 213.5f, 197.5f, 182.5f, 168f, 151.5f };

    public static int Terraces => Backs.Length;

    public static float Level(int terrace) => Landing + Rise * terrace;

    public static float Front(int terrace) => terrace == 0 ? QuayEdge : Backs[terrace - 1];

    public static Vector2 Out(float r, float s)
    {
        float a = s / Mathf.Max(1f, r);
        return new Vector2(Mathf.Sin(a), -Mathf.Cos(a));
    }

    public static Vector2 At(float r, float s) => Middle + Out(r, s) * r;

    public static (float r, float s) Of(float x, float z)
    {
        float dx = x - Middle.x, dz = z - Middle.y, r = Mathf.Sqrt(dx * dx + dz * dz);
        return (r, Mathf.Atan2(dx, -dz) * r);
    }

    static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    static float Bump(float v, float at, float wide) => Mathf.Exp(-Mathf.Pow((v - at) / wide, 2f));

    public static float Shore(float a) => 314f + 46f * Bump(a, 0.52f, 0.17f) + 58f * Bump(a, -0.5f, 0.18f) + 14f * Mathf.Cos(2f * a + 0.7f) - 14f * Mathf.Cos(0.7f) + 6f * Mathf.Sin(7f * a) * Smooth((Mathf.Abs(a) - 0.3f) / 0.2f);

    static float Lip(float a) => Rim + 5f * Mathf.Sin(3f * a + 1f) * Smooth((Mathf.Abs(a) - 0.4f) / 0.5f);

    static float LipHigh(float a) => 63f + 66f * Smooth((Mathf.Abs(a) - 0.45f) / 1.9f) + 9f * Mathf.Sin(5f * a) * Smooth((Mathf.Abs(a) - 0.5f) / 0.5f);

    public static float FlightLevel(float r)
    {
        float top = Level(6), mid = (top + Platform) * 0.5f, a = FlightLow - FlightRun, b = a - RestLong, c = b - FlightRun;
        if (r >= FlightLow) return top;
        if (r >= a) return Mathf.Lerp(mid, top, (r - a) / FlightRun);
        if (r >= b) return mid;
        return r >= c ? Mathf.Lerp(Platform, mid, (r - c) / FlightRun) : Platform;
    }

    static readonly Lazy<float[]> grid = new(() =>
    {
        int n = (int)Span + 1;
        var h = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) h[j * n + i] = Shaped(i, j);
        });
        return h;
    });

    static float Shaped(float x, float z)
    {
        var (r, s) = Of(x, z);
        float a = r < 1f ? 0f : s / r, lip = Lip(a), high = LipHigh(a), near = Smooth((Mathf.Abs(a) - 0.36f) / 0.3f);
        if (r < lip)
        {
            float into = Mathf.Pow(Smooth((r - 31f + 3f * TestGround.Noise(a * 6f, 3f, 8301)) / (lip - 31f)), 0.8f);
            return Mathf.Lerp(LakeLevel - 4f, high, into) + 1.6f * TestGround.Noise(x / 7f, z / 7f, 8302) * into * (1f - into) * 4f;
        }
        float shore = Shore(a), t = (r - lip) / (shore - lip);
        if (t >= 1f) return -Mathf.Min(16f, 0.075f * (r - shore) + 0.0009f * (r - shore) * (r - shore)) + 0.2f * TestGround.Noise(x / 9f, z / 9f, 8303) * Mathf.Clamp01((r - shore) / 10f);
        float h = high * Mathf.Pow(1f - t, Mathf.Lerp(1.2f, 1.5f, near));
        float gully = Mathf.Abs(Mathf.Sin(9f * a + 1.7f * TestGround.Noise(x / 60f, z / 60f, 8304))) + 0.5f * Mathf.Abs(Mathf.Sin(23f * a + 2f * TestGround.Noise(x / 34f, z / 34f, 8305)));
        h += (gully - 0.8f) * 7f * t * (1f - t) * 4f * near * (high / 90f);
        h += (1.5f * TestGround.Noise(x / 22f, z / 22f, 8306) + 0.4f * TestGround.Noise(x / 6f, z / 6f, 8307)) * Smooth((1f - t) * 6f) * Mathf.Max(0.35f, near);
        float flow = Mathf.Max(Bump(a, 0.52f, 0.13f), Bump(a, -0.5f, 0.14f));
        h += flow * (7f + 2.4f * TestGround.Noise(x / 8f, z / 8f, 8308)) * Smooth((shore - r) / 5f) * Smooth(t * 2.6f - 0.7f);
        return h;
    }

    static float Natural(float x, float z)
    {
        int n = (int)Span + 1;
        x = Mathf.Clamp(x, 0f, Span - 0.001f);
        z = Mathf.Clamp(z, 0f, Span - 0.001f);
        int i = (int)x, j = (int)z;
        float u = x - i, v = z - j;
        var h = grid.Value;
        return Mathf.Lerp(Mathf.Lerp(h[j * n + i], h[j * n + i + 1], u), Mathf.Lerp(h[(j + 1) * n + i], h[(j + 1) * n + i + 1], u), v);
    }

    public static int TerraceAt(float r)
    {
        if (r <= Backs[^1]) return -1;
        for (int i = Backs.Length - 1; i > 0; i--)
            if (r <= Backs[i - 1]) return i;
        return 0;
    }

    public static float Kept(float s) => 1f - Smooth((Mathf.Abs(s) - Cut) / Fade);

    public const float FlightHalf = 3.4f;

    static float FlightOpen(float s) => Smooth(FlightHalf + 1f - Mathf.Abs(s));

    public static float HeightAt(float x, float z)
    {
        var (r, s) = Of(x, z);
        float h = Natural(x, z);
        if (r > 330f || r < 40f) return h;
        float off = Vector2.Distance(new Vector2(x, z), At(PlatformAt, 0f));
        if (r < Backs[^1] - Behind)
        {
            float w = Smooth((13f - Mathf.Abs(s)) / 8f);
            if (r > 90f) h = Mathf.Lerp(h, FlightLevel(r) - 0.12f, w * Mathf.Max(FlightOpen(s), Smooth((Backs[^1] - Behind + 0.05f - r) / 0.3f)));
            return r > 50f ? Mathf.Lerp(h, Platform, Smooth((PlatformReach + 7f - off) / 7f) * Smooth((r - 50f) / 3f)) : h;
        }
        float kept = Kept(s);
        if (kept <= 0f) return h;
        int k = TerraceAt(r + Behind);
        if (k == 3 && s is > -41.3f and < -32.5f && r is > 199.1f and < 203.7f) return Level(3) - 1.3f;
        float ramp = RampAt(r, s);
        if (!float.IsNaN(ramp)) return ramp;
        if (k > 0) return Mathf.Lerp(h, Level(k), kept);
        float shore = Shore(s / r);
        if (Mathf.Abs(s) < QuayHalf) return r < QuayEdge ? Landing : Mathf.Min(h, -2.6f);
        float beach = Mathf.Lerp(Landing, Mathf.Min(h, 1.3f), Smooth((r - shore + 30f) / 16f));
        return Mathf.Lerp(h, r < shore - 30f ? Landing : beach, kept);
    }

    public static readonly (float inner, float outer, float from, float to, int low)[] Ramps = { (267.7f, 272f, 24f, 61f, 0), (247.7f, 251.4f, -39f, -63f, 1) };

    public static float RampAt(float r, float s)
    {
        foreach (var (inner, outer, from, to, low) in Ramps)
        {
            float t = (s - from) / (to - from), past = Mathf.Abs(to - from) * (t - 1f);
            if (r < inner - 0.3f || r > outer - 0.2f || t < 0f || past > 4.5f) continue;
            return Level(low) + Rise * Mathf.Min(1f, t);
        }
        return float.NaN;
    }

    readonly Func<float, float, float> worn;

    public ConeLandingGround(Func<float, float, float> worn = null) => this.worn = worn;

    public string Key => BareKey;
    public float Size => Span;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;

    public static readonly TestPalette Colours = new(new Color(0.21f, 0.27f, 0.12f), new Color(0.36f, 0.31f, 0.19f), new Color(0.44f, 0.36f, 0.22f), new Color(0.34f, 0.2f, 0.155f), new Color(0.075f, 0.07f, 0.07f), new Color(0.3f, 0.275f, 0.265f), new Color(0.1f, 0.11f, 0.115f),
        new Color(0.185f, 0.155f, 0.15f), new Color(0.74f, 0.63f, 0.26f), new Color(0.135f, 0.128f, 0.13f));

    public TestPalette Palette => Colours;

    public float Height(float x, float z) => HeightAt(x, z);

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -0.05f) return new TestLook(0.5f, 0f, 0f, 0f, 0f, sand: 0.5f);
        var (r, s) = Of(x, z);
        float broken = TestGround.Noise(x / 5f, z / 5f, 8311), broad = TestGround.Noise(x / 24f, z / 24f, 8312), streak = TestGround.Noise(s / Mathf.Max(1f, r) * 26f, r / 70f, 8313);
        float rock = Mathf.Clamp01((slope - 0.78f + 0.2f * broken) / 0.25f);
        float sand = (1f - rock) * Mathf.Clamp01((1.9f + 0.4f * broken - height) / 0.4f), left = 1f - rock - sand;
        float sulphur = r < 78f && height > 44f && height < 74f && Mathf.Abs(s) > 26f ? left * Mathf.Clamp01((broad + broken - 0.55f) * 2f) : 0f;
        float bare = Mathf.Clamp01((height - 27f + 16f * streak + 7f * broad) / 14f);
        float worked = r > Backs[^1] && r < QuayEdge ? Kept(s) : Vector2.Distance(new Vector2(x, z), At(PlatformAt, 0f)) < PlatformReach ? 1f : 0f;
        float rest = left - sulphur, wear = worn == null ? 0f : Mathf.Clamp01(worn(x, z));
        float ash = Mathf.Clamp01(Mathf.Max(worked * 1.2f, wear) + 0.14f * broken) * rest;
        float rust = (rest - ash) * bare * Mathf.Clamp01(0.62f + 0.6f * streak + 0.3f * broken);
        float cinder = (rest - ash - rust) * bare * 0.75f;
        return new TestLook(0f, 0f, ash, rust, Mathf.Clamp01(0.55f + 0.8f * broad + 0.4f * broken + hollow), 0.15f, rock + cinder, sulphur, sand);
    }

    public TestGroundScatter Scatter()
    {
        var c = new TestGroundScatter();
        for (int i = 0; i < 190; i++)
            for (int j = 0; j < 120; j++)
            {
                float x = 40f + 4.4f * (i + 0.5f + 0.45f * TestGround.Hash(i, j, 8321)), z = 210f + 4.4f * (j + 0.5f + 0.45f * TestGround.Hash(i, j, 8322)), h = Height(x, z);
                if (h < -1.2f || h > 80f) continue;
                var (r, s) = Of(x, z);
                if (Kept(s) > 0.02f && r > Backs[^1] - 4f && r < 312f || r < 170f && Mathf.Abs(s) < 27f) continue;
                float roll = 0.5f + 0.5f * TestGround.Hash(i, j, 8323), big = 0.5f + 0.5f * TestGround.Hash(i, j, 8324), slope = TestGrounds.Slope(this, x, z);
                if (roll > (h < 1.5f ? 0.13f : 0.07f + 0.3f * Mathf.Clamp01(slope - 0.5f))) continue;
                c.stones.Add(BiomeGrounds.Stone(new Vector3(x, h, z), Mathf.Lerp(0.25f, 2.6f, big * big * big), 0.62f, 180f * TestGround.Hash(i, j, 8325), 0.6f + 0.4f * TestGround.Hash(i, j, 8326), i + j));
            }
        return c;
    }
}
