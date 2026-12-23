using System;
using System.Linq;
using UnityEngine;

// The hulk landing's test ground (docs/design/studies/city-from-ground/quarters/hulks/): a 600 m square of sheltered sea, hand-shaped, no seed: a crescent bay opening south, its island low, green and empty behind, two arms of sand and mangrove holding the swell off, six to seven metres of water in the middle where the flagship swings, and an inner mud bank along the east where a hull that no longer floats can settle on her bilge with her deck dry. Its cover: pale coral sand at the shore, grey mud on the bank, green scrub above.
public sealed class HulkLandingGround : ITestGround
{
    public const string BareKey = "hulk-landing-bare";
    public const float Span = 600f, Pool = -6.8f;

    public static readonly Vector2[] Shore =
    {
        new(0f, 236f), new(46f, 214f), new(84f, 226f), new(98f, 262f), new(92f, 312f), new(110f, 366f), new(158f, 410f), new(224f, 436f), new(300f, 446f), new(378f, 440f),
        new(446f, 412f), new(492f, 366f), new(508f, 314f), new(500f, 262f), new(516f, 214f), new(556f, 196f), new(600f, 214f),
    };

    static readonly (Vector2 at, float high, float reach)[] Hills =
    {
        (new(196f, 566f), 15f, 80f), (new(392f, 556f), 9f, 62f), (new(120f, 500f), 8f, 56f), (new(500f, 470f), 8f, 52f), (new(40f, 300f), 8f, 40f), (new(566f, 280f), 9f, 42f),
    };

    static readonly Vector2[] line = SettlementSums.Curve(Shore, 8), Bank = { new(352f, 190f), new(356f, 236f), new(350f, 290f), new(351f, 340f), new(370f, 386f) };

    static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    public static float Inland(float x, float z)
    {
        var p = new Vector2(x, z);
        float off = SettlementSums.Nearest(line, p, out _), shore = 0f;
        for (int i = 1; i < line.Length; i++)
            if (line[i].x >= x || i == line.Length - 1)
            {
                shore = Mathf.Lerp(line[i - 1].y, line[i].y, Mathf.InverseLerp(line[i - 1].x, line[i].x, x));
                break;
            }
        return z > shore ? off : -off;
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
        float inland = Inland(x, z), broken = TestGround.Noise(x / 9f, z / 9f, 8401);
        if (inland < 0f)
        {
            float h = Mathf.Max(Pool, -0.05f - 0.055f * -inland - 0.02f * Mathf.Max(0f, -inland - 30f));
            float bank = Smooth((26f - SettlementSums.Nearest(Bank, new Vector2(x, z), out _)) / 14f);
            return Mathf.Lerp(h, Mathf.Max(h, -1.15f), bank) + 0.14f * broken * Mathf.Clamp01(-inland / 12f);
        }
        float up = 0.075f * Mathf.Min(inland, 15f) + 1.6f * Smooth((inland - 9f) / 34f), share = Smooth(inland / 60f);
        foreach (var (at, high, reach) in Hills) up += share * high * Mathf.Exp(-(at - new Vector2(x, z)).sqrMagnitude / (reach * reach));
        return up + (0.5f * TestGround.Noise(x / 24f, z / 24f, 8402) + 0.12f * broken) * Smooth((inland - 6f) / 20f);
    }

    static readonly PlaceKit Kit = new(HulkLandingKit.Kinds, HulkLandingKit.Make, HulkLandingKit.Said, HulkLandingKit.Features);

    static readonly string[] Soft = { CityLooks.Rope, CityLooks.OldRope, CityLooks.Net, CityLooks.OldSail, CityLooks.TanSail, CityLooks.Leafage, CityLooks.Grass, CityLooks.HullWeed, CityLooks.Stockfish, CityLooks.Linen };

    static MadePlace Riding(string key)
    {
        var swell = HulkLanding.SwellOf(key);
        return new MadePlace(key, () => HulkLanding.Settlement(key), () => Drawn(key), Kit)
        {
            people = () => HulkLanding.Plan.buildings.Select(b => HulkHousehold.Of(b.household.name)).Where(w => w != null).Sum(w => w.grown + w.children),
            glows = new PlaceGlow[] { new(CityLooks.OiledLamp, 0.5f) },
            wholeUnderfoot = true,
            meets = look => Array.IndexOf(Soft, look) < 0,
            swell = swell.At,
            heights = () => key == HulkLanding.Key ? HulkLanding.Plan.ways.Select(w => (w.name, w.line.Select((p, i) => new Vector3(p.x, w.up[Mathf.Min(i, w.up.Length - 1)], p.y)).ToArray(), w.half)) : Enumerable.Empty<(string, Vector3[], float)>(),
            shut = HulkLanding.Shut,
            stands = (h, _) =>
            {
                var s = HulkLanding.Stand(h, swell);
                return (s.corner, s.turn);
            },
        };
    }

    public static readonly MadePlace[] Places = { Riding(HulkLanding.Key), Riding(HulkLanding.Crest), Riding(HulkLanding.Trough) };

    public static ITestGround Drawn(string key) => new WorkedGround(key, new HulkLandingGround(), _ => System.Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(TestGroundVillages.Plan(key), h, key));

    public string Key => BareKey;
    public float Size => Span;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;

    public TestPalette Palette => new(new Color(0.27f, 0.37f, 0.17f), new Color(0.47f, 0.46f, 0.26f), new Color(0.6f, 0.58f, 0.36f), new Color(0.44f, 0.37f, 0.28f), new Color(0.3f, 0.29f, 0.26f), new Color(0.6f, 0.58f, 0.52f), new Color(0.25f, 0.27f, 0.25f),
        new Color(0.42f, 0.41f, 0.38f), new Color(0.86f, 0.88f, 0.9f), new Color(0.76f, 0.7f, 0.56f));

    public float Height(float x, float z) => HeightAt(x, z);

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -0.05f) return new TestLook(0.8f, 0f, 0f, 0f, 0f, sand: 0.2f);
        float broken = TestGround.Noise(x / 6f, z / 6f, 8411), broad = TestGround.Noise(x / 25f, z / 25f, 8412);
        float sand = Mathf.Clamp01((1.5f + 0.5f * broken - height) / 0.4f), rock = (1f - sand) * Mathf.Clamp01((slope - 0.8f + 0.1f * broken) / 0.2f);
        return new TestLook(0f, 0f, 0f, 0f, Mathf.Clamp01(0.62f + 0.5f * broad + 0.2f * broken), 0.15f, rock, 0f, sand);
    }

    public TestGroundScatter Scatter()
    {
        var s = new TestGroundScatter();
        for (int i = 0; i < 92; i++)
            for (int j = 0; j < 92; j++)
            {
                float U(int salt) => 0.5f + 0.5f * TestGround.Hash(i, j, salt);
                float x = (i + U(8421)) * 6.5f, z = (j + U(8422)) * 6.5f, inland = Inland(x, z);
                if (x > 598f || z > 598f || inland < -5f || U(8423) > (inland < 9f ? 0.6f : 0.42f)) continue;
                bool mangrove = inland < 9f;
                float high = mangrove ? 2.4f + 2f * U(8424) : 3.4f + 3.6f * U(8424);
                s.trees.Add(new TestTree(new Vector3(x, HeightAt(x, z) - 0.1f, z), high, high * (mangrove ? 1.1f : 0.8f), 0.14f + 0.03f * high, 0f, 360f * U(8425), 0.55f * U(8426) + (mangrove ? -0.2f : 0.1f), TestTreeKind.Broadleaf, TestSpecies.Oak, 1f));
            }
        return s;
    }
}
