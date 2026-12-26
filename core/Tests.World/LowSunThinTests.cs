using System.IO;
using NUnit.Framework;
using UnityEngine;

// The gaps a low sun gets through a hill's ground and a wood's crowns (World/Shaders/LowSun.hlsl, LowSunThin) are as even far from home as at home, where numbers so great put them side by side in rows unless the lattice begins again, and rock has them as ground and crowns have: home's peak is rock, and with its shade whole the village under it stands dark in the hour that should be its warmest.
public class LowSunThinTests
{
    const float Leaf = 0.03f, Wraps = 1024f, Thinned = 0.35f;

    static string Shader(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", file));
    }

    static float Frac(float v) => v - Mathf.Floor(v);

    static bool Gap(float i, float j, bool wrapped)
    {
        if (wrapped) (i, j) = (i - Wraps * Mathf.Floor(i / Wraps), j - Wraps * Mathf.Floor(j / Wraps));
        float inner = (float)((float)(i * 0.06711056f) + (float)(j * 0.00583715f));
        return Frac((float)(52.9829189f * Frac(inner))) < Thinned;
    }

    static int LongestRow(float far, bool wrapped)
    {
        float first = Mathf.Floor(far / Leaf);
        int most = 0;
        for (int j = 0; j < 120; j++)
            for (int i = 0, run = 0; i < 400; i++)
            {
                run = Gap(first + i, 400f + j, wrapped) ? run + 1 : 0;
                most = Mathf.Max(most, run);
            }
        return most;
    }

    [Test]
    public void TheGapsLieAsEvenFarAwayAsAtHome([Values(0f, 10000f, 38000f, 119000f)] float far)
    {
        Assert.LessOrEqual(LongestRow(far, true), 2, $"{far} m away");
    }

    [Test]
    public void WithoutTheLatticeBeginningAgainTheyStoodInRowsFarAway()
    {
        Assert.Greater(LongestRow(38000f, false), 2);
        string low = Shader("World/Shaders/LowSun.hlsl");
        StringAssert.Contains("cell -= LowSunWraps * floor(cell / LowSunWraps);", low);
        StringAssert.Contains("LowSunWraps = 1024.0", low);
    }

    [Test]
    public void RockGroundAndCrownsLetTheLowSunThrough()
    {
        foreach (string file in new[] { "Land/Shaders/BrokenCliff.shader", "Land/Shaders/CliffRock.shader", "Land/Shaders/Land.shader", "Look/Shaders/ForestTree.shader" }) StringAssert.Contains("LowSunThin(", Shader(file));
    }
}
