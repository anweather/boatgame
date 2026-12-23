using System;
using System.Collections.Generic;
using UnityEngine;

// The rookery landing's test ground (docs/design/studies/city-from-ground/quarters/rookery/): a 600 m square of the bird mountain's sea face, no seed: the cliff (RookeryCliff) laid as a height map with every ledge and stair flight a level bench in it, the landing's shelf of basalt and pale beach in the bay at its foot, a deep harbour before it, the tussock turf on top, and the white stacks standing off the prow. Between its benches the height map lies a little behind the drawn face (RookeryFace), so the face is what is seen.
public sealed class RookeryLandingGround : ITestGround
{
    public const string BareKey = "rookery-landing-bare";
    public const float Span = 600f, Shy = 1.1f, ShyOfFace = 4.4f, Under = 0.07f;
    const int Fine = 2;

    public readonly struct Stack
    {
        public readonly Vector2 at, lean;
        public readonly float round, high;
        public readonly int number;

        public Stack(float x, float z, float round, float high, float leanX, float leanZ, int number)
        {
            at = new Vector2(x, z);
            lean = new Vector2(leanX, leanZ);
            this.round = round;
            this.high = high;
            this.number = number;
        }

        public float RoundAt(float y, float angle)
        {
            float t = Mathf.Clamp01(y / high), blade = 1f + 0.28f * Mathf.Cos(2f * angle + 0.7f + number);
            return round * blade * (1f - 0.62f * t - 0.36f * Mathf.Pow(t, 5f)) * (1f + 0.13f * SettlementSums.Noise(2.2f * Mathf.Cos(angle) + number * 7f, 2.2f * Mathf.Sin(angle) + y / 13f, 8621)) + (y < 0f ? -0.35f * y : 0f);
        }

        public Vector3 On(float y, float angle, float proud = 0f)
        {
            float t = Mathf.Clamp01(y / high), r = RoundAt(y, angle) + proud;
            return new Vector3(at.x + lean.x * t * t + r * Mathf.Cos(angle), y, at.y + lean.y * t * t + r * Mathf.Sin(angle));
        }
    }

    public static readonly Stack[] Stacks =
    {
        new(474f, 236f, 19f, 74f, -7f, 2f, 1), new(446f, 214f, 7.5f, 33f, 2.5f, 1f, 2), new(500f, 212f, 6f, 17f, 1f, 0f, 3), new(118f, 262f, 11f, 13f, 2f, 0f, 4), new(146f, 246f, 6f, 6f, 0f, 0f, 5),
    };

    public static readonly Vector2[] Shelf =
    {
        new(180f, 326f), new(188f, 311f), new(202f, 301f), new(222f, 296f), new(246f, 297f), new(268f, 299f), new(300f, 299f), new(324f, 297f), new(346f, 293f), new(362f, 286f), new(377f, 283f), new(388f, 283f),
    };

    static readonly Vector2[] shelf = SettlementSums.Curve(Shelf, 6);

    static readonly Lazy<float[]> grid = new(Made);

    static int Count => (int)Span * Fine + 1;

    static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    static bool Inside(List<Vector2> loop, float x, float z)
    {
        bool inside = false;
        for (int i = 0, j = loop.Count - 1; i < loop.Count; j = i++)
        {
            Vector2 a = loop[j], b = loop[i];
            if (a.y > z != b.y > z && x < (b.x - a.x) * (z - a.y) / (b.y - a.y) + a.x) inside = !inside;
        }
        return inside;
    }

    public static float Beach(float x) => Smooth((x - 186f) / 14f) * Smooth((262f - x) / 22f);

    static float ShelfHigh(float x, float z, float inland)
    {
        float hard = 1.75f * Smooth((inland + 0.4f + 1.1f * TestGround.Noise(x / 4.5f, z / 4.5f, 8631)) / 2.2f) + 0.034f * Mathf.Min(inland, 40f), soft = 0.115f * Mathf.Min(inland, 14f) + 0.045f * Mathf.Clamp(inland - 14f, 0f, 30f);
        return Mathf.Lerp(hard, soft, Beach(x)) + 0.07f * TestGround.Noise(x / 5f, z / 5f, 8632);
    }

    static float[] Made()
    {
        int n = Count;
        var h = new float[n * n];
        for (int i = 0; i < h.Length; i++) h[i] = float.NaN;
        var rows = new List<List<(Vector2 at, float y)>>();
        for (float s = 0f; s <= RookeryCliff.Length; s += 0.5f)
        {
            var row = new List<(Vector2, float)>();
            foreach (var (back, y) in RookeryCliff.Section(s, 0f))
            {
                var p = RookeryCliff.At(s, back, y);
                row.Add((new Vector2(p.x, p.z), y));
            }
            rows.Add(row);
        }
        void Fill((Vector2 at, float y) a, (Vector2 at, float y) b, (Vector2 at, float y) c)
        {
            float area = (b.at.x - a.at.x) * (c.at.y - a.at.y) - (b.at.y - a.at.y) * (c.at.x - a.at.x);
            if (Mathf.Abs(area) < 1e-6f) return;
            int i0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.at.x, b.at.x, c.at.x) * Fine)), i1 = Mathf.Min(n - 1, Mathf.FloorToInt(Mathf.Max(a.at.x, b.at.x, c.at.x) * Fine));
            int j0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(a.at.y, b.at.y, c.at.y) * Fine)), j1 = Mathf.Min(n - 1, Mathf.FloorToInt(Mathf.Max(a.at.y, b.at.y, c.at.y) * Fine));
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    float x = i / (float)Fine, z = j / (float)Fine;
                    float u = ((c.at.x - b.at.x) * (z - b.at.y) - (c.at.y - b.at.y) * (x - b.at.x)) / area, v = ((a.at.x - c.at.x) * (z - c.at.y) - (a.at.y - c.at.y) * (x - c.at.x)) / area, w = 1f - u - v;
                    if (u < -1e-4f || v < -1e-4f || w < -1e-4f) continue;
                    float y = a.y * u + b.y * v + c.y * w;
                    ref float at = ref h[j * n + i];
                    at = float.IsNaN(at) ? y : Mathf.Min(at, y);
                }
        }
        for (int r = 1; r < rows.Count; r++)
            for (int k = 1; k < rows[r].Count; k++)
            {
                Fill(rows[r - 1][k - 1], rows[r][k - 1], rows[r][k]);
                Fill(rows[r - 1][k - 1], rows[r][k], rows[r - 1][k]);
            }
        var land = new List<Vector2>();
        for (float s = 0f; s <= RookeryCliff.Length; s += 2f) land.Add(RookeryCliff.Foot(s) + RookeryCliff.Into(s) * 4f);
        var bay = new List<Vector2>(shelf);
        for (float s = RookeryCliff.AlongAt(388f); s >= RookeryCliff.AlongAt(180f); s -= 2f) bay.Add(RookeryCliff.Foot(s) + RookeryCliff.Into(s) * 3f);
        land.Add(new Vector2(700f, 700f));
        land.Add(new Vector2(-100f, 700f));
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float x = i / (float)Fine, z = j / (float)Fine, y = h[j * n + i];
                if (float.IsNaN(y)) y = Inside(land, x, z) ? RookeryCliff.LipFor(x) - 16f - 0.06f * Mathf.Max(0f, z - 360f) + 1.6f * TestGround.Noise(x / 22f, z / 22f, 8633) : -20f;
                if (y < 9f)
                {
                    float off = SettlementSums.Nearest(shelf, new Vector2(x, z), out _);
                    if (Inside(bay, x, z)) y = Mathf.Max(y, ShelfHigh(x, z, off));
                    else y = Mathf.Max(y, -Mathf.Min(10f, Mathf.Lerp(0.6f + 0.5f * off, 0.1f * off, Beach(x))) + 0.2f * TestGround.Noise(x / 9f, z / 9f, 8634));
                    foreach (var s in Stacks)
                    {
                        var d = new Vector2(x, z) - s.at;
                        if (d.magnitude > s.round * 1.6f + 3f) continue;
                        float a = Mathf.Atan2(d.y, d.x);
                        for (float up = s.high * 0.72f; up > -8f; up -= 0.5f)
                        {
                            var p = s.On(up, a, -2.4f);
                            if ((new Vector2(p.x, p.z) - s.at).sqrMagnitude < d.sqrMagnitude) continue;
                            y = Mathf.Max(y, up);
                            break;
                        }
                    }
                }
                h[j * n + i] = Mathf.Max(y, -10f);
            }
        });
        return Shied(h, n);
    }

    static float[] Shied(float[] h, int n)
    {
        var to = new float[h.Length];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float y = h[j * n + i], least = y;
                bool level = true;
                foreach (var (a, b) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) level &= Mathf.Abs(h[Mathf.Clamp(j + b, 0, n - 1) * n + Mathf.Clamp(i + a, 0, n - 1)] - y) < 0.45f;
                int reach = Mathf.CeilToInt((level && y < 60f ? Shy : ShyOfFace) * Fine);
                if (y > 4.5f)
                    for (int b = -reach; b <= 0; b++)
                        for (int a = -reach; a <= reach; a++)
                        {
                            if (a * a + b * b > reach * reach + 1) continue;
                            float o = h[Mathf.Clamp(j + b, 0, n - 1) * n + Mathf.Clamp(i + a, 0, n - 1)];
                            if (y - o > 1.7f * Mathf.Sqrt(a * a + b * b) / Fine + 0.5f) least = Mathf.Min(least, o);
                        }
                to[j * n + i] = least - (y > 4.5f && y < 62f ? Under : 0f);
            }
        });
        return to;
    }

    public static float HeightAt(float x, float z)
    {
        int n = Count;
        float u = Mathf.Clamp(x, 0f, Span - 0.001f) * Fine, v = Mathf.Clamp(z, 0f, Span - 0.001f) * Fine;
        int i = (int)u, j = (int)v;
        u -= i;
        v -= j;
        var h = grid.Value;
        return Mathf.Lerp(Mathf.Lerp(h[j * n + i], h[j * n + i + 1], u), Mathf.Lerp(h[(j + 1) * n + i], h[(j + 1) * n + i + 1], u), v);
    }

    readonly Func<float, float, float> worn;

    public RookeryLandingGround(Func<float, float, float> worn = null) => this.worn = worn;

    public string Key => BareKey;
    public float Size => Span;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;

    public static readonly TestPalette Colours = new(new Color(0.4f, 0.43f, 0.2f), new Color(0.62f, 0.55f, 0.32f), new Color(0.7f, 0.63f, 0.42f), new Color(0.52f, 0.47f, 0.37f), new Color(0.44f, 0.4f, 0.33f), new Color(0.42f, 0.41f, 0.41f), new Color(0.24f, 0.27f, 0.27f),
        new Color(0.33f, 0.33f, 0.34f), new Color(0.88f, 0.86f, 0.79f), new Color(0.74f, 0.7f, 0.6f));

    public TestPalette Palette => Colours;

    public float Height(float x, float z) => HeightAt(x, z);

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -0.1f) return new TestLook(1f, 0f, 0f, 0f, 0f);
        float broken = TestGround.Noise(x / 3.4f, z / 3.4f, 8641), broad = TestGround.Noise(x / 11f, z / 11f, 8642);
        float wear = worn == null ? 0f : Mathf.Clamp01(worn(x, z) * (1f + 0.35f * TestGround.Noise(x / 0.9f, z / 0.9f, 8643)));
        if (height > RookeryCliff.LipFor(x) - 22f && height > 30f && x < 366f | x > 425f && slope < 1.2f) return new TestLook(0f, 0f, 0f, 0.1f, Mathf.Clamp01(0.45f + 0.5f * broad), 0.5f, 0.1f);
        if (height > 7f) return new TestLook(0f, 0f, 0f, 0.2f, 0f, 0f, 0.3f, 0.5f);
        float sand = Beach(x) * Mathf.Clamp01((3.1f + 0.5f * broken - height) / 0.5f), wet = Mathf.Clamp01((0.75f + 0.25f * broken - height) / 0.3f);
        float left = 1f - sand, turf = left * Mathf.Clamp01((broad + 0.5f * broken - 0.5f) / 0.25f) * Mathf.Clamp01((x - 330f) / 12f) * 0.7f * (1f - wear), guano = (left - turf) * Mathf.Clamp01((broad + 0.25f * broken - 0.1f) / 0.9f) * 0.4f * (1f - wear);
        float rock = (left - turf - guano) * (1f - wear);
        return new TestLook(0.5f * wet * sand, 0f, rock * 0.55f, (left - turf - guano) * wear, Mathf.Clamp01(0.4f + 0.7f * broad), 0.4f, rock * 0.45f, guano, sand * (1f - 0.5f * wet));
    }

    public TestGroundScatter Scatter()
    {
        var s = new TestGroundScatter();
        for (int i = 0; i < 120; i++)
            for (int j = 0; j < 40; j++)
            {
                float x = 176f + (i + 0.5f + 0.45f * TestGround.Hash(i, j, 8651)) * 1.8f, z = 281f + (j + 0.5f + 0.45f * TestGround.Hash(i, j, 8652)) * 1.8f, h = Height(x, z);
                if (h < -0.9f || h > 4.4f || (worn != null && worn(x, z) > 0.02f)) continue;
                float roll = 0.5f + 0.5f * TestGround.Hash(i, j, 8653), big = 0.5f + 0.5f * TestGround.Hash(i, j, 8654), shore = Mathf.Clamp01((1.9f - h) / 1f) * (1f - 0.8f * Beach(x));
                if (roll > 0.1f + 0.6f * shore) continue;
                s.stones.Add(BiomeGrounds.Stone(new Vector3(x, h, z), Mathf.Lerp(0.2f, 0.8f + 1.5f * shore, big * big), 0.62f, 180f * TestGround.Hash(i, j, 8655), 0.15f + 0.3f * TestGround.Hash(i, j, 8656), i + j));
            }
        return s;
    }
}
