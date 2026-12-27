using System.IO;
using NUnit.Framework;
using UnityEngine;

// The shaders' noises asked far from the world's middle, by the same 32-bit sums: the gaps a low sun gets (LowSun.hlsl) are as many over a square of cells at 10, 40 and 120 km as at home and stand in no longer rows, either way; and the sea's foam, asked from a corner near by (NearCorner.hlsl), has as fine steps there as at home.
public class FarNoiseTests
{
    const float Leaf = 0.03f, Wraps = 1024f, Thinned = 0.35f;
    const int Side = 512;

    static float Frac(float v) => (float)(v - Mathf.Floor(v));

    static float Again(float v) => (float)(v - (float)(Wraps * Mathf.Floor((float)(v / Wraps))));

    static bool Gap(float i, float j) => Frac((float)(52.9829189f * Frac((float)((float)(Again(i) * 0.06711056f) + (float)(Again(j) * 0.00583715f))))) < Thinned;

    static (int gaps, int across, int along) Square(float x, float z)
    {
        float i0 = Mathf.Floor((float)(x / Leaf)), j0 = Mathf.Floor((float)(z / Leaf));
        int gaps = 0, across = 0, along = 0;
        for (int a = 0; a < Side; a++)
            for (int b = 0, runI = 0, runJ = 0; b < Side; b++)
            {
                bool i = Gap(i0 + b, j0 + a), j = Gap(i0 + a, j0 + b);
                gaps += i ? 1 : 0;
                across = Mathf.Max(across, runI = i ? runI + 1 : 0);
                along = Mathf.Max(along, runJ = j ? runJ + 1 : 0);
            }
        return (gaps, across, along);
    }

    [Test]
    public void TheLowSunsGapsAreAsManyFarAwayAsAtHomeAndInNoLongerRows([Values(10000f, 40000f, 120000f)] float far, [Values(1f, -1f)] float side)
    {
        var home = Square(0f, 0f);
        foreach (var (x, z) in new[] { (far * side, 0f), (0f, far * side), (far * side, far) })
        {
            var there = Square(x, z);
            Assert.That(there.gaps, Is.EqualTo(home.gaps).Within(home.gaps / 100), $"{x}, {z}");
            Assert.That(Mathf.Max(there.across, there.along), Is.LessThanOrEqualTo(Mathf.Max(home.across, home.along)), $"the longest row at {x}, {z}");
        }
    }

    const float NearStep = 16384f, FoamThreads = 0.83f, PictureDots = 512f;

    static float Corner(float origin) => (float)(NearStep * Mathf.Floor((float)((float)(origin / NearStep) + 0.5f)));

    static float Coarsest(float origin, bool near)
    {
        float from = near ? (float)(origin - Corner(origin)) : origin, most = 0f, was = (float)((float)(0f + from) / FoamThreads);
        for (int i = 1; i <= 4000; i++)
        {
            float at = (float)((float)((float)(i * 0.001f) + from) / FoamThreads);
            most = Mathf.Max(most, (float)(at - was));
            was = at;
        }
        return most * PictureDots;
    }

    [Test]
    public void TheFoamsPictureIsReadAsFineFarAwayAsAtHome([Values(7000f, 40000f, 80000f, 120000f)] float far)
    {
        Assert.That(Coarsest(far, true), Is.LessThan(1.3f), "dots of the picture a millimetre of sea steps over");
        Assert.That(Mathf.Abs((float)(far - Corner(far))), Is.LessThanOrEqualTo(NearStep / 2f));
        if (far >= 40000f) Assert.That(Coarsest(far, false), Is.GreaterThan(2f), "as it was");
    }

    [Test]
    public void RoundHomeTheCornerIsTheWorldsMiddle([Values(-8000f, 0f, 455f, 8000f)] float home) => Assert.That(Corner(home), Is.EqualTo(0f));

    [Test]
    public void TheSeaAndTheCliffTakeTheirPlaceFromTheCorner()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts"))) d = d.Parent;
        string Shader(string file) => File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", file));
        StringAssert.Contains("NearStep = 16384.0", Shader("World/Shaders/NearCorner.hlsl"));
        StringAssert.Contains("float2 still = SeaNear(input.local.zw);", Shader("Sea/Shaders/Sea.shader"));
        StringAssert.DoesNotContain("FoamStreaks(world", Shader("Sea/Shaders/SeaFoam.compute"));
        StringAssert.Contains("RockAt(input.near,", Shader("Land/Shaders/CliffRock.shader"));
    }
}
