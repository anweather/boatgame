using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The bone city's landing quarter's ground, shaped by hand, no seed: a bay open to the north under a skull of a hill. From the water south: a white bone beach and a flat working shore, a bank, the market's bench at 8 m, a slope, and the brow at 26 m with the pale skull rounding up behind it; a backbone of ground runs down from the brow to the landing (the spine and the Old One lie on it), a cleft west of it parts the works' side from the houses, the west runs low out to the tail, and the east stands to the sea in bone cliffs. The streets' beds and the levels (BoneLandingWays) are graded into it, so no street lies across a slope. Kelp wrack low, beach rye and bone lichen on the slopes, bare bone where it is steep and high. Kept on a half-metre grid; every unevenness a fixed hash of the place.
public sealed class BoneLandingGround : ITestGround
{
    public const string GroundKey = "bone-bay";
    public const float Side = 460f, Step = 0.5f, QuayFace = 284f, QuayWest = 200f, QuayEast = 262f, Dredged = -2.6f;
    const int Count = 921;

    static readonly (float x, float z)[] shore = { (0f, 352f), (60f, 336f), (110f, 308f), (160f, 290f), (210f, 281f), (262f, 280f), (310f, 285f), (350f, 304f), (385f, 338f), (425f, 372f), (460f, 390f) };
    static readonly (float d, float h)[] rise = { (0f, 0f), (10f, 1.3f), (26f, 2f), (42f, 3.1f), (62f, 6.4f), (76f, 8f), (108f, 9.6f), (140f, 18f), (160f, 25f), (186f, 26.6f), (290f, 31f) };
    static readonly (float d, float h)[] cliff = { (0f, 0f), (5f, 5f), (13f, 10f), (40f, 13f), (92f, 20f), (150f, 26f), (290f, 30f) };
    static readonly (float x, float s)[] share = { (0f, 0.22f), (70f, 0.36f), (120f, 0.62f), (160f, 0.84f), (200f, 1f), (460f, 1.04f) };

    public static readonly TestPalette Colours = new(new Color(0.27f, 0.28f, 0.15f), new Color(0.47f, 0.44f, 0.28f), new Color(0.6f, 0.55f, 0.38f),
        new Color(0.55f, 0.5f, 0.41f), new Color(0.24f, 0.2f, 0.13f), new Color(0.68f, 0.64f, 0.56f), new Color(0.3f, 0.32f, 0.27f),
        new Color(0.47f, 0.45f, 0.37f), new Color(0.88f, 0.9f, 0.93f), new Color(0.84f, 0.81f, 0.72f));

    static readonly PlaceKit Kit = new(BoneLandingKit.Kinds, BoneLandingKit.Make, BoneLandingKit.Said, BoneLandingKit.Features);

    static readonly Lazy<ISettlementGround> handed = new(() =>
    {
        var g = new BoneLandingGround();
        return new TestSettlementGround(g, g.Height, SiteMarks.None);
    });

    public static ISettlementGround Handed => handed.Value;

    public static readonly MadePlace[] Places =
    {
        new(BoneLanding.Key, BoneLanding.Settlement, () => VillageGround.Make(new BoneLandingGround(), () => TestGroundVillages.Plan(BoneLanding.Key), BoneLanding.Key, false), Kit)
        {
            dress = PersonDress.Coat,
            people = () => BoneTownSums.Homes.Sum(h => h.home.grown + h.home.children),
            folk = _ => BoneFolk.Of(p => TestGrounds.Of(BoneLanding.Key).Height(p.x, p.y)),
            ways = () => BoneLandingWays.All.Select(w => (w.name, w.line, w.half)).Concat(new[] { BoneLandingWays.MarketPlace, BoneLandingWays.WellYard, BoneLandingWays.HallYard, BoneLandingWays.HallFloor, BoneLandingWays.SkullFloor, BoneLandingWays.Tail, BoneLandingWays.Green, BoneLandingWays.NewaGreen }.Select(l => (l.name, l.Middle, l.wide * 0.5f - 1f))),
            glows = new PlaceGlow[] { new(CityLooks.GutPane, 0.13f, 0.35f, ball: 0f, body: 0.4f), new(CityLooks.OilFlame, 0.34f), new(CityLooks.Ember, 0.15f), new(CityLooks.Glow, 0f, 0f), new(CityLooks.HomeFlameHigh, 0.94f, 0.5f, burns: true) },
        },
    };

    static readonly Lazy<float[]> grid = new(Shaped), homes = new(Homes);

    static float[] Homes()
    {
        int n = Mathf.RoundToInt(Side) + 1;
        var near = new float[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float best = 20f;
                foreach (var h in BoneLanding.Houses)
                {
                    var d = new Vector2(i, j) - h.at;
                    float x = Mathf.Max(0f, Mathf.Abs(d.x * h.Front.y - d.y * h.Front.x) - h.wide * 0.5f), z = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, h.Front)) - h.deep * 0.5f);
                    best = Mathf.Min(best, Mathf.Sqrt(x * x + z * z));
                }
                near[j * n + i] = best;
            }
        });
        return near;
    }

    static float FromHomes(float x, float z)
    {
        int n = Mathf.RoundToInt(Side) + 1, i = Mathf.Clamp((int)x, 0, n - 2), j = Mathf.Clamp((int)z, 0, n - 2);
        float u = Mathf.Clamp01(x - i), v = Mathf.Clamp01(z - j);
        var g = homes.Value;
        return Mathf.Lerp(Mathf.Lerp(g[j * n + i], g[j * n + i + 1], u), Mathf.Lerp(g[(j + 1) * n + i], g[(j + 1) * n + i + 1], u), v);
    }

    public string Key => GroundKey;
    public float Size => Side;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public TestPalette Palette => Colours;
    public float Folded(float v) => Mathf.Clamp(v, 0f, Side);
    public float MeshStep => Step;

    static float Along((float x, float y)[] line, float at)
    {
        for (int i = 1; i < line.Length; i++)
            if (at <= line[i].x) return Mathf.Lerp(line[i - 1].y, line[i].y, Mathf.InverseLerp(line[i - 1].x, line[i].x, at));
        return line[line.Length - 1].y;
    }

    static float Ease(float t) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));

    public static float Inland(float x, float z) => 0.25f * (Along(shore, x - 12f) + Along(shore, x + 12f)) + 0.5f * Along(shore, x) - z;

    static float Hill(Vector2 p, float x, float z, float reach, float high) => high * Mathf.Exp(-((p.x - x) * (p.x - x) + (p.y - z) * (p.y - z)) / (reach * reach));

    static float Ridge(Vector2 p, Vector2 a, Vector2 b, float reach, float high)
    {
        float t = Mathf.Clamp01(Vector2.Dot(p - a, b - a) / (b - a).sqrMagnitude), d = Vector2.Distance(p, a + (b - a) * t);
        return high * Mathf.Exp(-d * d / (reach * reach));
    }

    static float Natural(float x, float z)
    {
        float d = Inland(x, z) + 1.6f * TestGround.Noise(x / 19f, z / 19f, 8101);
        if (d < 0f) return Mathf.Max(-13f, d * 0.085f - 0.0009f * d * d);
        var p = new Vector2(x, z);
        float land = Along(rise, d), low = Mathf.Min(land, 2f), h = low + (land - low) * Along(share, x);
        h = Mathf.Lerp(h, Along(cliff, d), Ease((x - 340f) / 34f));
        float up = Ease((d - 40f) / 30f);
        h += up * (Ridge(p, new Vector2(212f, 124f), new Vector2(222f, 180f), 15f, 1.7f) + Ridge(p, new Vector2(222f, 180f), new Vector2(240f, 226f), 13f, 1.1f));
        h -= Ease((d - 24f) / 22f) * Ridge(p, new Vector2(187f, 248f), new Vector2(190f, 214f), 6.5f, 2.6f);
        h -= up * Ridge(p, new Vector2(186f, 178f), new Vector2(180f, 146f), 8f, 3f);
        h += Hill(p, 292f, 44f, 52f, 6f) + Hill(p, 214f, 46f, 40f, 3f);
        return h + up * (0.55f * TestGround.Noise(x / 27f, z / 27f, 8103) + 0.2f * TestGround.Noise(x / 7f, z / 7f, 8105)) + 0.05f * TestGround.Noise(x / 2.4f, z / 2.4f, 8107);
    }

    static float[] Shaped()
    {
        var g = new float[Count * Count];
        Parallel.For(0, Count, j =>
        {
            for (int i = 0; i < Count; i++) g[j * Count + i] = Natural(i * Step, j * Step);
        });
        for (int pass = 0; pass < 2; pass++) g = Smoothed(g, 4);
        var laid = new float[Count * Count];
        Parallel.For(0, Count, j =>
        {
            for (int i = 0; i < Count; i++) laid[j * Count + i] = Graded(i * Step, j * Step, g[j * Count + i]);
        });
        return laid;
    }

    static float[] Smoothed(float[] g, int reach)
    {
        float[] Along(float[] from, int step, int across)
        {
            var to = new float[from.Length];
            Parallel.For(0, Count, n =>
            {
                for (int k = 0; k < Count; k++)
                {
                    float sum = 0f;
                    for (int o = -reach; o <= reach; o++) sum += from[n * across + Mathf.Clamp(k + o, 0, Count - 1) * step];
                    to[n * across + k * step] = sum / (reach * 2 + 1);
                }
            });
            return to;
        }
        return Along(Along(g, 1, Count), Count, 1);
    }

    static float Graded(float x, float z, float natural)
    {
        var p = new Vector2(x, z);
        float h = natural;
        foreach (var l in BoneLandingWays.Levels)
        {
            float d = l.Outside(p);
            if (d < 9f) h = Mathf.Lerp(l.height, h, Ease(d / Mathf.Clamp(Mathf.Abs(natural - l.height) * 1.7f, 1.4f, 9f)));
        }
        float weight = 0f, sum = 0f, most = 0f;
        foreach (var w in BoneLandingWays.All)
        {
            float d = w.Off(p, out float bed, out _) - w.half;
            if (d > 8f) continue;
            float on = 1f - Ease((d - 0.35f) / Mathf.Clamp(Mathf.Abs(h - bed) * 1.5f, 1f, 7f)), pull = on * on * on / (0.15f + Mathf.Max(0f, d + w.half * 0.5f));
            weight += pull;
            sum += pull * bed;
            most = Mathf.Max(most, on);
        }
        if (weight > 0f) h = Mathf.Lerp(h, sum / weight, most);
        if (x >= QuayWest - 3f && x <= QuayEast + 3f && z > QuayFace) h = Mathf.Min(h, Mathf.Lerp(Dredged, h, Ease((z - QuayFace - 34f) / 20f)));
        return h;
    }

    public float Height(float x, float z)
    {
        var g = grid.Value;
        float u = Mathf.Clamp(x / Step, 0f, Count - 1.001f), v = Mathf.Clamp(z / Step, 0f, Count - 1.001f);
        int i = (int)u, j = (int)v, k = j * Count + i;
        return Mathf.Lerp(Mathf.Lerp(g[k], g[k + 1], u - i), Mathf.Lerp(g[k + Count], g[k + Count + 1], u - i), v - j);
    }

    static float Cobble(float x, float z, float size)
    {
        int ci = Mathf.FloorToInt(x / size), cj = Mathf.FloorToInt(z / size);
        float first = 9f, second = 9f;
        int bi = 0, bj = 0;
        for (int i = ci - 1; i <= ci + 1; i++)
            for (int j = cj - 1; j <= cj + 1; j++)
            {
                float dx = (i + 0.5f + 0.32f * TestGround.Hash(i, j, 8201)) - x / size, dz = (j + 0.5f + 0.32f * TestGround.Hash(i, j, 8203)) - z / size, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d < first)
                {
                    second = first;
                    first = d;
                    bi = i;
                    bj = j;
                }
                else if (d < second) second = d;
            }
        return second - first < 0.16f ? 0f : 0.62f + 0.3f * TestGround.Hash(bi, bj, 8205);
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -0.4f) return new TestLook(0.75f, 0f, 0f, 0f, 0f, sand: 0.25f);
        float n = TestGround.Noise(x / 6f, z / 6f, 8301), fine = TestGround.Noise(x / 1.6f, z / 1.6f, 8303), d = Inland(x, z);
        var p = new Vector2(x, z);
        float off = BoneLandingWays.Nearest(p, out var way, out _), level = float.MaxValue;
        foreach (var l in BoneLandingWays.Levels)
            if (l.name != BoneLandingWays.Green.name) level = Mathf.Min(level, l.Outside(p));
        float beach = Mathf.Clamp01((15f + 5f * n - d) / 5f), wrack = Mathf.Clamp01(1f - Mathf.Abs(d - 9f - 3.5f * n) / 1.5f) * Mathf.Clamp01(0.55f + fine);
        bool laid = way != null && way.kind is BoneWayKind.Spine or BoneWayKind.Road or BoneWayKind.Stair, lane = way != null && way.kind is BoneWayKind.Lane or BoneWayKind.Path or BoneWayKind.Strand;
        float street = Mathf.Clamp01(1f - (off + 0.2f + 0.3f * fine) / 0.5f), home = FromHomes(x, z), trod = Mathf.Max(Mathf.Clamp01(1f - (Mathf.Min(off, level + 0.6f) + 0.4f * n) / 1.8f), Mathf.Clamp01((3.2f + 1.6f * n + 1.2f * fine - home) / 2f) * 0.95f);
        if (level < -0.8f + 0.5f * fine || laid && street > 0.5f)
        {
            float bone = Cobble(x, z, level < 0f && off > 1.5f ? 0.5f : 0.3f), wet = level < 0f && z > QuayFace - 6f ? 0.35f * Mathf.Clamp01(0.5f + fine) : 0f, pale = 0.35f + 0.3f * bone + 0.08f * n;
            return new TestLook(0f, wet, pale * (1f - wet), (1f - pale) * (1f - wet) * 0.8f, 0f, sand: (1f - pale) * (1f - wet) * 0.2f);
        }
        if (lane && street > 0.35f)
        {
            float worn = Mathf.Clamp01(0.5f + 0.5f * fine), grit = 0.16f + 0.14f * worn;
            return new TestLook(0f, 0.16f * (1f - worn), grit, 1f - grit - 0.16f * (1f - worn), 0f);
        }
        float rock = Mathf.Clamp01((slope - 0.75f + 0.2f * n) / 0.35f), scree = Mathf.Clamp01((slope - 0.42f + 0.25f * n) / 0.3f) * (1f - rock) * 0.6f;
        float bald = Mathf.Clamp01((height - 24f + 4f * n) / 9f) * Mathf.Clamp01(0.45f + 0.9f * fine) * 0.6f;
        rock = Mathf.Max(rock, bald);
        float sand = beach * (1f - wrack) * (1f - rock), mud = beach * wrack * 0.85f;
        float room = Mathf.Max(0f, 1f - sand - mud - rock);
        float shingle = Mathf.Min(room, Mathf.Max(scree, trod * 0.2f * Mathf.Clamp01(0.4f + fine))), earth = Mathf.Min(room - shingle, trod * 0.95f + 0.12f * Mathf.Clamp01(fine));
        float lush = Mathf.Clamp01(0.75f - (height - 2f) / 22f + 0.45f * n + 0.4f * hollow);
        return new TestLook(0f, mud, shingle, earth, lush, Mathf.Clamp01(0.4f - 0.5f * n), rock, 0f, sand);
    }

    public TestGroundScatter Scatter()
    {
        var s = new TestGroundScatter();
        const float cell = 1.7f;
        int n = Mathf.FloorToInt(Side / cell);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                float x = (i + 0.5f + 0.45f * TestGround.Hash(i, j, 8401)) * cell, z = (j + 0.5f + 0.45f * TestGround.Hash(i, j, 8403)) * cell, h = Height(x, z), d = Inland(x, z);
                if (h < -0.3f || z > QuayFace - 20f && x > QuayWest - 4f && x < QuayEast + 6f) continue;
                float u = 0.5f + 0.5f * TestGround.Hash(i, j, 8405), v = 0.5f + 0.5f * TestGround.Hash(i, j, 8407), off = BoneLandingWays.Nearest(new Vector2(x, z), out _, out _);
                if (off < 0.8f || FromHomes(x, z) < 7f) continue;
                float slope = TestGrounds.Slope(this, x, z);
                if (u < 0.05f + 0.35f * Mathf.Clamp01(slope - 0.35f) + (d < 14f ? 0.08f : 0f))
                {
                    float size = 0.12f + 0.55f * v * v;
                    s.stones.Add(new TestStone(new Vector3(x, h - size * 0.15f, z), size, 0.5f + 0.3f * v, 360f * u, 0.6f + 0.4f * v, (i + j) % TestGroundScatter.Shapes));
                }
                else if (u > 0.74f && d > 11f && slope < 0.7f) s.tufts.Add(new TestTuft(new Vector3(x, h, z), 0.3f + 0.4f * v, 0.35f + 0.5f * v, 360f * v, 0.3f + 0.5f * u, TestTuftKind.Tussock));
            }
        return s;
    }
}
