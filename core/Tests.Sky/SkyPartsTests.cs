using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// The parts of the sky that come and go (SkyParts): a low sun's rays are in the shader before they can show and after they are gone, never under the moon, and the shaders name the very keywords the game sets.
public class SkyPartsTests
{
    static float Up(float degrees) => Mathf.Sin(degrees * Mathf.Deg2Rad);

    static string Shaders()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        return Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders");
    }

    [Test]
    public void TheRaysAreInTheShaderFromEightDegreesUnderToTwentyTwoOver()
    {
        foreach (float in_ in new[] { -7.9f, -6f, 0f, 20f, 21.9f }) Assert.That(SkyParts.RaysIn(Up(in_), false), Is.True, $"{in_}");
        foreach (float out_ in new[] { -8.1f, -30f, 22.1f, 75f }) Assert.That(SkyParts.RaysIn(Up(out_), false), Is.False, $"{out_}");
        Assert.That(SkyParts.RaysIn(Up(5f), true), Is.False);
    }

    [Test]
    public void TheRaysShowOnlyWhereTheirVariantIsInWithRoomToSpare()
    {
        var shown = Regex.Match(File.ReadAllText(Path.Combine(Shaders(), "SkyCommon.hlsl")), @"smoothstep\((-?[\d.]+), -?[\d.]+, sun\.y\) \* \(1\.0 - smoothstep\([\d.]+, ([\d.]+), sun\.y\)\)");
        Assert.That(shown.Success);
        float from = Mathf.Asin(float.Parse(shown.Groups[1].Value)) * Mathf.Rad2Deg, till = Mathf.Asin(float.Parse(shown.Groups[2].Value)) * Mathf.Rad2Deg;
        Assert.That(from, Is.GreaterThan(-SkyParts.RaysFromUnder + 1f));
        Assert.That(till, Is.LessThan(SkyParts.RaysTillOver - 1f));
    }

    [Test]
    public void TheSkyboxDrawsBothItsVariantsInTheFirstTwoFramesWhateverTheSun()
    {
        foreach (bool rays in new[] { false, true })
        {
            Assert.That(SkyParts.SkyboxRays(0, rays), Is.False);
            Assert.That(SkyParts.SkyboxRays(1, rays), Is.True);
            Assert.That(SkyParts.SkyboxRays(2, rays), Is.EqualTo(rays));
        }
        Assert.That(SkyParts.Mixes.Distinct().Count(), Is.EqualTo(4));
    }

    [Test]
    public void TheManyStarsAreInTheSkyboxOnlyWhereTheyAreAskedForAndTheCloudsAreKept()
    {
        Assert.That(SkyParts.Skybox(false, true, true), Is.Null);
        Assert.That(SkyParts.Skybox(true, false, false), Is.EqualTo(SkyParts.Kept));
        Assert.That(SkyParts.Skybox(true, true, false), Is.EqualTo(SkyParts.KeptRays));
        Assert.That(SkyParts.Skybox(true, false, true), Is.EqualTo(SkyParts.KeptStars));
        Assert.That(SkyParts.Skybox(true, true, true), Is.EqualTo(SkyParts.KeptRaysStars));
    }

    [Test]
    public void TheShadersNameTheKeywordsTheGameSets()
    {
        string known = File.ReadAllText(Path.Combine(Shaders(), "SkyParts.hlsl"));
        foreach (string k in SkyParts.Every) Assert.That(known, Does.Match($@"\b{k}\b"), k);
        string all = File.ReadAllText(Path.Combine(Shaders(), "Sky.shader")) + File.ReadAllText(Path.Combine(Shaders(), "CloudPass.shader"))
            + File.ReadAllText(Path.Combine(Shaders(), "PeakCap.shader"));
        var named = Regex.Matches(all, @"multi_compile_fragment (.*)").SelectMany(m => m.Groups[1].Value.Split(' ')).Where(k => k != "_").Distinct();
        Assert.That(named, Is.EquivalentTo(SkyLooks.Every.Concat(SkyParts.Every).Append(CloudsBeforeLand.Keyword).Append(LowHaze.Keyword).Append(NoStripes.Keyword).Append(CloudsAtOnce.Keyword)));
    }
}
