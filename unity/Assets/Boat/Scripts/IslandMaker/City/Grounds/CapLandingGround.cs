using System;
using UnityEngine;

// The cap landing's test ground (docs/design/studies/city-from-ground/quarters/cap/): a 600 m square holding one hand-shaped island of the mushroom wood, no seed: a cove of lilac sand on its south shore with a harbour deep enough to float a boat at the quay, a low wet hollow in the west where a milky pool lies and drains by a brook to the cove, humps of cap forest climbing to the queen's knoll, puffball hills behind, and cliffs of soft tuff along the east. Its cover: red litter under the caps, spore moss in the damp, pale puffball turf on the hills, tuff where it is steep.
public sealed class CapLandingGround : ITestGround
{
    public const string BareKey = "cap-landing-bare";
    public const float Span = 600f, KnollHigh = 18.5f, PoolLevel = 3.35f, HillTurfFrom = 24f;
    public static readonly Vector2 Knoll = new(318f, 300f), Pool = new(186f, 262f);

    public static readonly Vector2[] Shore =
    {
        new(300f, 127f), new(262f, 121f), new(236f, 104f), new(204f, 92f), new(168f, 112f), new(128f, 172f), new(96f, 262f), new(100f, 352f), new(140f, 440f), new(222f, 502f),
        new(318f, 520f), new(418f, 498f), new(492f, 428f), new(528f, 332f), new(520f, 236f), new(474f, 160f), new(420f, 112f), new(384f, 96f), new(356f, 112f), new(332f, 124f),
    };

    public static readonly Vector2[] BrookPoints = { new(196f, 258f), new(214f, 246f), new(238f, 226f), new(246f, 204f), new(248f, 172f), new(262f, 150f), new(262f, 134f), new(258f, 112f) };

    static readonly (Vector2 at, float high, float reach, float flat)[] Humps =
    {
        (Knoll, 10.5f, 80f, 2.6f), (new(262f, 408f), 24f, 78f, 2f), (new(372f, 416f), 21f, 70f, 2f), (new(172f, 372f), 13f, 62f, 2f), (new(414f, 276f), 11f, 76f, 2.4f), (new(454f, 368f), 12f, 58f, 2f),
        (new(292f, 196f), 3.6f, 46f, 2.4f), (new(372f, 190f), 4.4f, 44f, 2f), (new(130f, 290f), 7f, 40f, 2f),
    };

    static readonly Vector2[] shore = Closed(Shore), brook = SettlementSums.Curve(BrookPoints, 8);

    static Vector2[] Closed(Vector2[] p)
    {
        const int each = 8;
        var line = new Vector2[p.Length * each + 1];
        for (int i = 0; i < p.Length; i++)
            for (int k = 0; k < each; k++)
            {
                Vector2 a = p[(i + p.Length - 1) % p.Length], b = p[i], c = p[(i + 1) % p.Length], d = p[(i + 2) % p.Length];
                float t = k / (float)each;
                line[i * each + k] = 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
            }
        line[line.Length - 1] = line[0];
        return line;
    }

    public static Vector2[] Brook => brook;

    public static float Inland(float x, float z)
    {
        var p = new Vector2(x, z);
        float near = float.MaxValue;
        bool inside = false;
        for (int i = 1; i < shore.Length; i++)
        {
            var a = shore[i - 1];
            var b = shore[i];
            var d = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(1e-6f, d.sqrMagnitude));
            near = Mathf.Min(near, (p - a - d * t).sqrMagnitude);
            if (a.y > z != b.y > z && x < (b.x - a.x) * (z - a.y) / (b.y - a.y) + a.x) inside = !inside;
        }
        near = Mathf.Sqrt(near);
        return inside ? near : -near;
    }

    static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    static float Cliffed(float x, float z) => Smooth((x - 392f) / 40f) * Smooth((430f - z) / 60f) + Smooth((206f - x) / 34f) * Smooth((150f - z) / 30f) * 0.75f;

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

    public static float HeightAt(float x, float z)
    {
        int n = (int)Span + 1;
        x = Mathf.Clamp(x, 0f, Span - 0.001f);
        z = Mathf.Clamp(z, 0f, Span - 0.001f);
        int i = (int)x, j = (int)z;
        float u = x - i, v = z - j;
        var h = grid.Value;
        return Mathf.Lerp(Mathf.Lerp(h[j * n + i], h[j * n + i + 1], u), Mathf.Lerp(h[(j + 1) * n + i], h[(j + 1) * n + i + 1], u), v);
    }

    static float Shaped(float x, float z)
    {
        float inland = Inland(x, z);
        if (inland < -0.01f) return -Mathf.Min(11f, 0.02f * -inland + 0.15f * Mathf.Max(0f, -inland - 1f)) + 0.15f * TestGround.Noise(x / 8f, z / 8f, 8101) * Mathf.Clamp01(-inland / 10f);
        float cliff = Cliffed(x, z);
        float beach = 0.085f * Mathf.Min(inland, 16f) + 1.35f * Smooth((inland - 10f) / 26f);
        float steep = 7.5f * Smooth((inland - 0.6f + 1.4f * TestGround.Noise(x / 6f, z / 6f, 8102)) / 4.2f) + 1.2f * Smooth((inland - 5f) / 20f);
        float h = Mathf.Lerp(beach, steep, cliff);
        float humps = 0f, share = Smooth(inland / 46f);
        foreach (var (at, high, reach, flat) in Humps) humps += high * Mathf.Exp(-Mathf.Pow(Vector2.Distance(at, new Vector2(x, z)) / reach, flat));
        h += humps * share;
        h += (0.5f * TestGround.Noise(x / 26f, z / 26f, 8103) + 0.13f * TestGround.Noise(x / 7f, z / 7f, 8104)) * Smooth((inland - 6f) / 20f);
        float pool = Vector2.Distance(Pool, new Vector2(x, z));
        h = Mathf.Lerp(h, PoolLevel - 0.7f, Smooth((25f - pool) / 13f));
        float off = SettlementSums.Nearest(brook, new Vector2(x, z), out _);
        return off < 7f && inland > 2f ? Mathf.Lerp(h, h - 0.75f, Smooth((3.2f - off) / 2.4f)) : h;
    }

    readonly Func<float, float, float> worn, green;

    public CapLandingGround(Func<float, float, float> worn = null, Func<float, float, float> green = null)
    {
        this.worn = worn;
        this.green = green;
    }

    public string Key => BareKey;
    public float Size => Span;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;

    public static readonly TestPalette Colours = new(new Color(0.34f, 0.4f, 0.2f), new Color(0.5f, 0.45f, 0.29f), new Color(0.78f, 0.72f, 0.6f), new Color(0.52f, 0.42f, 0.39f), new Color(0.39f, 0.245f, 0.19f), new Color(0.55f, 0.48f, 0.5f), new Color(0.44f, 0.4f, 0.44f),
        new Color(0.5f, 0.44f, 0.4f), new Color(0.86f, 0.86f, 0.88f), new Color(0.72f, 0.64f, 0.72f));

    public TestPalette Palette => Colours;

    public float Height(float x, float z) => HeightAt(x, z);

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -0.05f) return new TestLook(0.55f, 0f, 0f, 0f, 0f, sand: 0.45f);
        float broken = TestGround.Noise(x / 5f, z / 5f, 8111), broad = TestGround.Noise(x / 21f, z / 21f, 8112);
        float rock = Mathf.Clamp01((slope - 0.62f + 0.12f * broken) / 0.2f);
        float sand = (1f - rock) * Mathf.Clamp01((1.75f + 0.5f * broken - height) / 0.35f);
        float left = 1f - rock - sand;
        float hill = left * Smooth((height + 3f * broad - HillTurfFrom) / 5f);
        float damp = Mathf.Clamp01(0.5f + 0.95f * broad + 0.45f * broken + 1.6f * hollow - 0.012f * height);
        float litter = (left - hill) * Mathf.Clamp01(1.15f - 1.1f * damp);
        float wear = worn == null ? 0f : Mathf.Clamp01(worn(x, z) * (1f + 0.3f * TestGround.Noise(x / 0.8f, z / 0.8f, 8113))), kept = 1f - wear;
        float dust = wear * sand * 0.45f;
        float mossed = green == null ? 0f : Mathf.Clamp01(green(x, z)) * (1f - rock - sand);
        wear *= 1f - 0.55f * mossed;
        kept = 1f - wear;
        dust *= 1f - 0.55f * mossed;
        return new TestLook(0f, litter * kept * (1f - mossed), 0f, wear * (left + rock) + dust, Mathf.Lerp(Mathf.Clamp01(0.12f + 0.3f * damp) * (1f - 0.6f * wear), 1f, 0.8f * mossed), hill > 0.3f ? 1f : 0.1f, rock * kept, 0f, sand - dust);
    }

    public TestGroundScatter Scatter()
    {
        var s = new TestGroundScatter();
        for (int i = 20; i < 135; i++)
            for (int j = 18; j < 120; j++)
            {
                float x = (i + 0.5f + 0.45f * TestGround.Hash(i, j, 8121)) * 4.4f, z = (j + 0.5f + 0.45f * TestGround.Hash(i, j, 8122)) * 4.4f, h = Height(x, z);
                if (h < -0.4f) continue;
                float slope = TestGrounds.Slope(this, x, z), roll = 0.5f + 0.5f * TestGround.Hash(i, j, 8123), big = 0.5f + 0.5f * TestGround.Hash(i, j, 8124);
                if (roll > 0.05f + 0.5f * Mathf.Clamp01(slope - 0.35f) + (h < 1.2f ? 0.1f : 0f)) continue;
                s.stones.Add(BiomeGrounds.Stone(new Vector3(x, h, z), Mathf.Lerp(0.15f, 1.5f, big * big * big), 0.6f, 180f * TestGround.Hash(i, j, 8125), 0.6f + 0.4f * TestGround.Hash(i, j, 8126), i + j));
            }
        return s;
    }
}
