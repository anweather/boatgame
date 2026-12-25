using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The chalk quarter's test ground (docs/design/studies/city-from-ground/quarters/chalk/): one island of green downs 640 m across, shaped by hand, no seed. White cliffs all round it, opened on the south by a dredged harbour; a dry valley climbs from the harbour between two shoulders of turf; east of the harbour a slip is cut into the white rock, its floor climbing 1 in 10 from the water to a wall of chalk; behind the town a steep green scarp with the white horse cut in its turf. The plan's own work is in it: every street and square laid at its level, every house's floor cut or filled, the bank and its white ditch thrown up round the land side.
public sealed class ChalkQuarterGround : ITestGround
{
    public const float Span = 640f, SlipGrade = 0.1f, SlipFrom = -16f, SlipHead = 66f, SlipHalf = 9.5f, YardHalf = 37f, HorseHigh = 60f;
    public static readonly Vector2 SlipFoot = new(346f, 204f), SlipUp = new Vector2(0.86f, 0.51f).normalized, SlipLeft = new(-SlipUp.y, SlipUp.x), HorseHill = new(252f, 562f);

    static readonly Vector2[] Coast =
    {
        new(30f, 330f), new(44f, 256f), new(84f, 200f), new(140f, 172f), new(190f, 170f), new(222f, 158f), new(244f, 156f), new(252f, 168f), new(250f, 186f), new(250f, 204f), new(262f, 213.4f), new(270f, 213.6f), new(338f, 213.6f),
        new(341f, 211.4f), new(345.4f, 204.4f), new(352.6f, 192.8f), new(364f, 199.4f), new(380f, 208.6f), new(393f, 215.6f), new(407f, 212f), new(416f, 194f), new(424f, 168f), new(442f, 154f), new(464f, 154f), new(500f, 160f), new(552f, 200f), new(594f, 270f), new(608f, 360f), new(584f, 456f), new(520f, 540f), new(430f, 590f),
        new(320f, 608f), new(210f, 612f), new(120f, 570f), new(60f, 490f), new(32f, 410f),
    };

    static readonly (Vector2 at, float level)[] Valley =
    {
        (new(306f, 190f), 1.2f), (new(300f, 226f), 1.9f), (new(286f, 262f), 5.2f), (new(284f, 311f), 9.7f), (new(304f, 345f), 13.4f), (new(306f, 385f), 18.2f), (new(300f, 430f), 23.6f), (new(296f, 480f), 28f),
    };

    static float N(float x, float z, int salt) => TestGround.Noise(x, z, salt);

    public static float Inland(float x, float z)
    {
        var p = new Vector2(x, z);
        float near = float.MaxValue;
        bool inside = false;
        for (int i = 0, k = Coast.Length - 1; i < Coast.Length; k = i++)
        {
            Vector2 a = Coast[k], b = Coast[i], d = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude);
            near = Mathf.Min(near, (p - a - d * t).sqrMagnitude);
            if (a.y > z != b.y > z && x < (b.x - a.x) * (z - a.y) / (b.y - a.y) + a.x) inside = !inside;
        }
        near = Mathf.Sqrt(near);
        return inside ? near : -near;
    }

    public static (float u, float v) Slip(Vector2 p) => (Vector2.Dot(p - SlipFoot, SlipUp), Vector2.Dot(p - SlipFoot, SlipLeft));

    public static Vector2 OnSlip(float u, float v) => SlipFoot + SlipUp * u + SlipLeft * v;

    public static float SlipLevel(float u) => 0.1f + SlipGrade * u;

    static float Downs(float x, float z)
    {
        var p = new Vector2(x, z);
        float h = 19f + 2.2f * N(x / 90f, z / 90f, 8301) + 0.7f * N(x / 27f, z / 27f, 8302);
        h += 5.6f * Mathf.Exp(-Mathf.Pow(Vector2.Distance(p, new Vector2(392f, 436f)) / 74f, 4f));
        h += 5f * EasedShare.Smooth((z - 400f) / 110f);
        h += HorseHigh * Mathf.Exp(-Mathf.Pow(new Vector2((x - HorseHill.x) * 0.55f, z - HorseHill.y).magnitude / 74f, 3.2f));
        h += 9f * Mathf.Exp(-(p - new Vector2(490f, 440f)).sqrMagnitude / 4900f) + 6f * Mathf.Exp(-(p - new Vector2(110f, 330f)).sqrMagnitude / 3600f);
        return h;
    }

    static float Shaped(float x, float z)
    {
        float inland = Inland(x, z);
        var p = new Vector2(x, z);
        if (inland < 0f)
        {
            float deep = -0.7f - 0.05f * -inland - 5f * EasedShare.Smooth((-inland - 26f) / 60f);
            float dredged = EasedShare.Smooth((74f - Vector2.Distance(new Vector2(x * 0.8f, z), new Vector2(326f * 0.8f, 176f))) / 14f) * EasedShare.Smooth((-inland - 0.2f) / 1.2f);
            bool beach = x < 266f && z > 180f && z < 216f;
            if (beach) return Mathf.Min(-0.02f - 0.12f * -inland, Mathf.Lerp(-0.2f, -4f, EasedShare.Smooth((-inland - 9f) / 14f)));
            return Mathf.Min(deep, -4.2f * dredged) - 7f * EasedShare.Smooth((60f - z) / 160f);
        }
        float h = Downs(x, z) - 5f * EasedShare.Smooth((210f - z) / 60f), best = float.MaxValue, floor = 0f;
        for (int i = 1; i < Valley.Length; i++)
        {
            Vector2 a = Valley[i - 1].at, d = Valley[i].at - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude), off = Vector2.Distance(p, a + d * t);
            if (off >= best) continue;
            best = off;
            floor = Mathf.Lerp(Valley[i - 1].level, Valley[i].level, t);
        }
        float side = Mathf.Max(0f, best - 13f), valley = floor + 0.13f * side + 0.0022f * side * side + 90f * EasedShare.Smooth((z - 440f) / 70f);
        h = -Mathf.Log(Mathf.Exp(-h / 1.6f) + Mathf.Exp(-valley / 1.6f)) * 1.6f;
        h = Mathf.Max(h, 0.3f);
        float rough = 1.1f * N(x / 7f, z / 7f, 8303) + 0.5f * N(x / 2.7f, z / 2.7f, 8304);
        bool strand = x < 268f && z > 188f && z < 218f && inland < 14f;
        return Mathf.Min(h, strand ? 0.15f * inland + 0.75f * Mathf.Max(0f, inland - 7f + rough) : Mathf.Max(0.2f * inland, 6.5f * (inland - 0.6f + rough * 0.8f)));
    }

    const float Cell = 1f;

    static readonly Lazy<float[]> grid = new(() =>
    {
        int n = Mathf.RoundToInt(Span / Cell) + 1;
        var h = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) h[j * n + i] = Shaped(i * Cell, j * Cell);
        });
        return h;
    });

    public static float Bare(float x, float z)
    {
        int n = Mathf.RoundToInt(Span / Cell) + 1;
        x = Mathf.Clamp(x / Cell, 0f, n - 1.001f);
        z = Mathf.Clamp(z / Cell, 0f, n - 1.001f);
        int i = (int)x, j = (int)z;
        float u = x - i, v = z - j;
        var h = grid.Value;
        float land = Mathf.Lerp(Mathf.Lerp(h[j * n + i], h[j * n + i + 1], u), Mathf.Lerp(h[(j + 1) * n + i], h[(j + 1) * n + i + 1], u), v);
        return SlipCut(new Vector2(x * Cell, z * Cell), land);
    }

    static float SlipCut(Vector2 p, float h)
    {
        var (u, v) = Slip(p);
        if (u < SlipFrom - 20f || u > SlipHead + 14f || v < -SlipHalf - 22f || v > YardHalf + 30f) return h;
        float rough = 0.8f * N(p.x / 5f, p.y / 5f, 8311) + 0.35f * N(p.x / 1.9f, p.y / 1.9f, 8312), level = SlipLevel(u);
        bool core = Mathf.Abs(v) < SlipHalf && u > SlipFrom && u < SlipHead;
        if (core && u < 2f) return level;
        float beside = (-SlipHalf - v) * EasedShare.Smooth((u - 45f) / 7f) - 0.01f, past = Mathf.Max(u - SlipHead, Mathf.Max(beside, 0f)) + (rough + 0.4f) * EasedShare.Smooth((Mathf.Max(u - SlipHead, beside) + 1f) / 2f), up = Mathf.Max(0f, v - YardHalf);
        if (u < 1f && v > SlipHalf - 3f && v < 24f && u > -9f) h = Mathf.Min(h, 1.7f);
        if (u < 0f) return core ? level : h;
        float wall = level + 5.5f * Mathf.Max(0f, past) + 0.55f * up;
        float cut = v < -SlipHalf && u < 45f ? Mathf.Min(h, level - 0.2f + 0.3f * rough) : Mathf.Min(h, wall);
        return core || v > 0f && v < YardHalf && u < SlipHead ? Mathf.Lerp(cut, level, core ? 1f : EasedShare.Smooth((u - 1f) / 6f) * EasedShare.Smooth((YardHalf - v) / 4f)) : cut;
    }

    readonly Func<ChalkQuarterPlan> planned;
    ChalkQuarterPlan plan;

    public ChalkQuarterGround(string key, Func<ChalkQuarterPlan> planned)
    {
        Key = key;
        this.planned = planned;
    }

    ChalkQuarterPlan Plan => plan ??= planned();

    public string Key { get; }
    public float Size => Span;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;

    public static readonly TestPalette Colours = new(new Color(0.33f, 0.43f, 0.15f), new Color(0.52f, 0.53f, 0.25f), new Color(0.66f, 0.62f, 0.36f), new Color(0.84f, 0.81f, 0.71f), new Color(0.27f, 0.26f, 0.28f), new Color(0.62f, 0.6f, 0.55f), new Color(0.62f, 0.68f, 0.6f),
        new Color(0.93f, 0.92f, 0.87f), new Color(0.97f, 0.96f, 0.92f), new Color(0.8f, 0.77f, 0.68f));

    public TestPalette Palette => Colours;

    public float Height(float x, float z) => Plan.Worked(x, z, Bare(x, z));

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -0.05f) return new TestLook(0.8f, 0f, 0f, 0f, 0f, rock: 0.2f);
        var p = new Vector2(x, z);
        float broken = N(x / 4f, z / 4f, 8321), broad = N(x / 23f, z / 23f, 8322);
        float rock = Mathf.Clamp01((slope - 0.95f + 0.22f * broken) / 0.2f);
        var (u, v) = Slip(p);
        bool yard = u > -3f && u < SlipHead + 2f && v > -SlipHalf - 3f && v < YardHalf - 2f + 3f * broken;
        var (paved, trod) = Plan.Surface(p);
        float horse = ChalkHorse.Cut(p);
        float white = Mathf.Max(Mathf.Max(rock, horse), Plan.Ditch(p));
        float shingle = height < 1.5f && x < 268f && z < 217f ? 1f : 0f;
        float path = Mathf.Clamp01(Mathf.Max(paved, trod * (0.8f + 0.5f * broken)));
        if (yard) path = Mathf.Max(path, 0.82f + 0.25f * broken);
        path *= 1f - white;
        shingle *= 1f - white - path;
        float flinty = path * Mathf.Clamp01(0.22f + 0.5f * broken);
        float seam = white > 0.6f && horse == 0f && slope > 1.1f && z > 238f && x is > 380f and < 432f ? Mathf.Clamp01((0.075f - Mathf.Abs(Mathf.Repeat((height + 0.5f * N(x / 17f, z / 17f, 8323)) / 2.7f, 1f) - 0.5f)) * 24f) * (broken > -0.35f ? 0.8f : 0f) : 0f;
        white *= 1f - seam;
        return new TestLook(0f, seam, Mathf.Clamp01(shingle + flinty), path - flinty, Mathf.Clamp01(0.55f + 0.5f * broad + 0.25f * broken - 0.5f * trod), 0.25f + 0.4f * broad, white * (1f - Mathf.Max(horse, Plan.Ditch(p))), white * Mathf.Max(horse, Plan.Ditch(p)));
    }

    TestGroundScatter scatter;

    static float U(int a, int b, int salt) => 0.5f + 0.5f * TestGround.Hash(a, b, salt);

    public TestGroundScatter Scatter()
    {
        if (scatter != null) return scatter;
        var s = new TestGroundScatter();
        void Tree(Vector2 at, float high, float crown, int n, TestTreeKind kind = TestTreeKind.Broadleaf) => s.trees.Add(new TestTree(new Vector3(at.x, Height(at.x, at.y) - 0.1f, at.y), high, crown, 0.1f + 0.045f * high, 2f, 360f * U(n, 3, 8331), U(n, 5, 8332), kind, default, high * 0.3f));
        int k = 0;
        foreach (var (at, count, reach) in Copses)
            for (int i = 0; i < count; i++, k++)
            {
                float a = 6.283f * U(k, 1, 8333), r = reach * Mathf.Sqrt(U(k, 2, 8333));
                var p = at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                if (Plan.Free(p, 2.5f) && Bare(p.x, p.y) > 2f) Tree(p, 6f + 5f * U(k, 3, 8333), 6f + 3.6f * U(k, 4, 8333), k);
            }
        foreach (var (at, rows, along) in Garths)
            for (int i = 0; i < rows * along; i++, k++)
            {
                var p = at + new Vector2(6.2f * (i % along) + 0.8f * U(k, 7, 8337), 6f * (i / along) + 0.8f * U(k, 8, 8337));
                if (Plan.Free(p, 2f)) Tree(p, 3.6f + 0.8f * U(k, 9, 8337), 4.2f, k);
            }
        foreach (var (at, high) in Lone) Tree(at, high, high * 0.95f, k++);
        for (int i = 0; i < 150; i++)
        {
            var p = new Vector2(60f + 520f * U(i, 1, 8335), 170f + 420f * U(i, 2, 8335));
            float h = Bare(p.x, p.y);
            if (h < 12f || !Plan.Free(p, 3f) || Vector2.Distance(p, new Vector2(256f, 506f)) < 72f || ChalkHorse.Cut(p) > 0f) continue;
            Tree(p, 1.1f + 1.4f * U(i, 3, 8335), 1.6f + 1.6f * U(i, 4, 8335), 900 + i, TestTreeKind.Shrub);
        }
        return scatter = s;
    }

    static readonly (Vector2 at, int count, float reach)[] Copses =
    {
        (new(478f, 396f), 14, 22f), (new(500f, 250f), 16, 24f), (new(150f, 420f), 26, 34f), (new(110f, 270f), 12, 20f), (new(390f, 540f), 24, 30f), (new(470f, 500f), 20, 26f), (new(330f, 545f), 10, 16f), (new(160f, 235f), 7, 14f),
    };

    static readonly (Vector2 at, int rows, int along)[] Garths = { (new(330f, 340f), 4, 4), (new(272f, 396f), 2, 6), (new(224f, 304f), 3, 2), (new(372f, 352f), 4, 4) };

    static readonly (Vector2 at, float high)[] Lone = { (new(262f, 350f), 9.5f), (new(300.5f, 325.5f), 7.5f), (new(344f, 440f), 8.4f), (new(214f, 300f), 8f), (new(431f, 402f), 7f), (new(328f, 330f), 7.6f), (new(228f, 398f), 9f) };
}
