using System;
using UnityEngine;

// The rookery landing's test ground (docs/design/studies/city-from-ground/quarters/rookery/): the shape RookeryShelf gives, dressed as the bird mountain's sea face: dark basalt and pale guano sand at the foot, bare rock on the ledges, tussock turf on top, stones along the shore; worn where the plan's ways are trodden.
public sealed class RookeryLandingGround : ITestGround
{
    public const string BareKey = "rookery-landing-bare";

    readonly Func<float, float, float> worn;

    public RookeryLandingGround(Func<float, float, float> worn = null) => this.worn = worn;

    public string Key => BareKey;
    public float Size => RookeryShelf.Span;
    public float Water => 0f;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public float Folded(float v) => v;

    public static readonly TestPalette Colours = new(new Color(0.4f, 0.43f, 0.2f), new Color(0.62f, 0.55f, 0.32f), new Color(0.7f, 0.63f, 0.42f), new Color(0.52f, 0.47f, 0.37f), new Color(0.44f, 0.4f, 0.33f), new Color(0.42f, 0.41f, 0.41f), new Color(0.24f, 0.27f, 0.27f),
        new Color(0.33f, 0.33f, 0.34f), new Color(0.88f, 0.86f, 0.79f), new Color(0.74f, 0.7f, 0.6f));

    public TestPalette Palette => Colours;

    public float Height(float x, float z) => RookeryShelf.HeightAt(x, z);

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        if (height < -0.1f) return new TestLook(1f, 0f, 0f, 0f, 0f);
        float broken = TestGround.Noise(x / 3.4f, z / 3.4f, 8641), broad = TestGround.Noise(x / 11f, z / 11f, 8642);
        float wear = worn == null ? 0f : Mathf.Clamp01(worn(x, z) * (1f + 0.35f * TestGround.Noise(x / 0.9f, z / 0.9f, 8643)));
        if (height > RookeryCliff.LipFor(x) - 22f && height > 30f && x < 366f | x > 425f && slope < 1.2f) return new TestLook(0f, 0f, 0f, 0.1f, Mathf.Clamp01(0.45f + 0.5f * broad), 0.5f, 0.1f);
        if (height > 7f) return new TestLook(0f, 0f, 0f, 0.2f, 0f, 0f, 0.3f, 0.5f);
        float sand = RookeryShelf.Beach(x) * Mathf.Clamp01((3.1f + 0.5f * broken - height) / 0.5f), wet = Mathf.Clamp01((0.75f + 0.25f * broken - height) / 0.3f);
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
                float roll = 0.5f + 0.5f * TestGround.Hash(i, j, 8653), big = 0.5f + 0.5f * TestGround.Hash(i, j, 8654), shore = Mathf.Clamp01((1.9f - h) / 1f) * (1f - 0.8f * RookeryShelf.Beach(x));
                if (roll > 0.1f + 0.6f * shore) continue;
                s.stones.Add(BiomeGrounds.Stone(new Vector3(x, h, z), Mathf.Lerp(0.2f, 0.8f + 1.5f * shore, big * big), 0.62f, 180f * TestGround.Hash(i, j, 8655), 0.15f + 0.3f * TestGround.Hash(i, j, 8656), i + j));
            }
        return s;
    }
}
