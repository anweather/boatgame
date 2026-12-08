// The far sea's waves as a pattern (F23, FarWaves): mesh and pattern add up to what a pixel can resolve with no step as the mesh's spacing or the pixel's footprint changes, nothing is drawn from the deck, and it sums the swells and the steepest of the wind sea, fewer at the lower detail.
using NUnit.Framework;
using UnityEngine;

public class FarWavesTests
{
    [Test]
    public void MeshAndPatternAddUpToWhatThePixelResolves()
    {
        foreach (float wavelength in new[] { 1.6f, 7f, 40f, 160f, 600f })
            for (float spacing = 0.5f; spacing < 400f; spacing *= 1.3f)
                for (float footprint = 0.05f; footprint < 2000f; footprint *= 1.4f)
                {
                    float mesh = FarWaves.InMesh(wavelength, spacing), drawn = FarWaves.Drawn(wavelength, spacing, footprint);
                    Assert.AreEqual(Mathf.Max(mesh, FarWaves.Resolved(wavelength, footprint)), mesh + drawn, 1e-5f, $"{wavelength} m, spacing {spacing}, footprint {footprint}");
                }
    }

    [Test]
    public void ThePatternHasNoStepAsTheMeshThins()
    {
        const float wavelength = 50f, footprint = 2f;
        float last = FarWaves.InMesh(wavelength, 1f) + FarWaves.Drawn(wavelength, 1f, footprint);
        for (float spacing = 1f; spacing < 200f; spacing += 0.25f)
        {
            float now = FarWaves.InMesh(wavelength, spacing) + FarWaves.Drawn(wavelength, spacing, footprint);
            Assert.AreEqual(last, now, 1e-5f, $"spacing {spacing}");
            last = now;
        }
    }

    [Test]
    public void AWaveTooShortForThePixelIsNotDrawn()
    {
        Assert.AreEqual(0f, FarWaves.Drawn(10f, 100f, 7f));
        Assert.AreEqual(1f, FarWaves.Drawn(10f, 100f, 3f), 1e-6f);
    }

    [Test]
    public void ThePatternComesInAsTheEyeRisesOffTheDeck()
    {
        Assert.AreEqual(0f, FarWaves.EyeShare(1.7f));
        Assert.AreEqual(0f, FarWaves.EyeShare(3f));
        Assert.AreEqual(1f, FarWaves.EyeShare(60f));
        float last = 0f;
        for (float up = 0f; up < 600f; up += 0.5f)
        {
            float share = FarWaves.EyeShare(up);
            Assert.GreaterOrEqual(share, last);
            Assert.Less(share - last, 0.03f, $"{up} m");
            last = share;
        }
    }

    [Test]
    public void ThePatternSumsTheSwellsAndTheSteepestWindSea()
    {
        var a = new Vector4[20];
        var b = new Vector4[20];
        for (int i = 0; i < 20; i++)
        {
            a[i] = new Vector4(1f, 0f, 0.1f * (i + 1), 0.1f);
            b[i] = new Vector4(0f, 0f, 0f, i < 3 ? 1f : i < 5 ? 2f : 0f);
        }
        var picked = new int[FarWaves.PickMost];
        int n = FarWaves.Pick(a, b, 20, 1, picked);
        Assert.AreEqual(FarWaves.Picked, n);
        CollectionAssert.AreEqual(new[] { 0, 1, 2, 19, 18, 17, 16, 15, 14, 13, 12, 11 }, picked[..n]);
        Assert.AreEqual(FarWaves.LowDetailPicked, FarWaves.Pick(a, b, 20, 0, picked));
        CollectionAssert.AreEqual(new[] { 0, 1, 2, 19, 18, 17 }, picked[..FarWaves.LowDetailPicked]);
        Assert.AreEqual(3, FarWaves.Pick(a, b, 4, 1, picked), "only what is drawn, never a bent wave");
    }

    [Test]
    public void ThePickedWavesGoLongestFirstSoTheShaderStopsAtTheFirstTooShort()
    {
        var a = new Vector4[4];
        var b = new Vector4[4];
        float[] k = { 0.5f, 0.05f, 2f, 0.2f };
        for (int i = 0; i < 4; i++)
        {
            a[i] = new Vector4(1f, 0f, k[i], 0.1f);
            b[i] = new Vector4(0f, 0.1f * i, 0f, i == 1 ? 1f : 0f);
        }
        var intoA = new Vector4[FarWaves.PickMost];
        var intoB = new Vector4[FarWaves.PickMost];
        FarWaves.Packed(a, b, new[] { 0, 1, 2, 3 }, 4, intoA, intoB);
        CollectionAssert.AreEqual(new[] { 1f, 3f, 0f, 2f }, new[] { intoB[0].w, intoB[1].w, intoB[2].w, intoB[3].w });
        for (int j = 1; j < 4; j++) Assert.Greater(intoB[j - 1].y, intoB[j].y);
        Assert.AreEqual(2f * Mathf.PI / 0.05f, intoB[0].y, 1e-3f);
        Assert.AreEqual(1f, intoB[0].z, "the swell takes the swells' share");
        Assert.AreEqual(0.1f, intoB[0].x, 1e-6f);
        Assert.AreEqual(a[1], intoA[0]);
        Assert.AreEqual(Vector4.zero, intoA[4]);
    }

    [Test]
    public void TheCapsCoverWhatTheWindWhitens()
    {
        foreach (float cover in new[] { 0.002f, 0.02f, 0.05f, 0.2f })
        {
            float caps = FarWaves.CapShare(cover) / (FarWaves.CapsPerCover * FarWaves.CapsOnCrests);
            Assert.AreEqual(cover, caps + FarWaves.BeyondCaps(cover), 1e-6f, $"cover {cover}");
            Assert.LessOrEqual(FarWaves.CapShare(cover), FarWaves.CapShareMost);
        }
        Assert.AreEqual(0f, FarWaves.BeyondCaps(0.01f), 1e-6f);
    }
}
