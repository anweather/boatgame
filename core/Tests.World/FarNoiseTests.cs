using NUnit.Framework;
using UnityEngine;

// The shaders' noises asked far from the world's middle, by the same 32-bit sums: the gaps a low sun gets (LowSun.hlsl) are as many over a square of cells at 10, 40 and 120 km as at home and stand in no longer rows, either way.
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
}
