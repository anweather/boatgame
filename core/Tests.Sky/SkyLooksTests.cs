using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

// The sky's compiled variants: each mix of looks drawn by a variant that holds it, whole heaps kept apart from part ones, and the shaders naming the very keywords the game sets.
public class SkyLooksTests
{
    [Test]
    public void ASteadyDuskWithNoLookIsDrawnByTheMixAndNothingAskedByNone()
    {
        Assert.That(SkyLooks.For(SkyLooks.None, false), Is.EqualTo(SkyLooks.None));
        Assert.That(SkyLooks.For(SkyLooks.None, true), Is.EqualTo(SkyLooks.Mixed));
        foreach (string look in SkyLooks.Every) Assert.That(SkyLooks.For(look, SunsDisc.Steady(false, look, 0f)), Is.EqualTo(look));
    }

    [Test]
    public void EveryLooksVariantHasTheSteadyDuskCompiledInAndTheBareOneHasNotAWordOfIt()
    {
        var d = new System.IO.DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        string At(System.IO.DirectoryInfo from) => System.IO.Path.Combine(from.FullName, "unity", "Assets", "Boat", "Scripts", "Sky", "Shaders", "SkyLooks.hlsl");
        while (!System.IO.File.Exists(At(d))) d = d.Parent;
        string text = System.IO.File.ReadAllText(At(d));
        int steady = text.IndexOf("static const float _DuskSteady = 1.0;"), bare = text.IndexOf("static const float _DuskSteady = 0.0;");
        Assert.That(steady, Is.GreaterThan(0).And.LessThan(bare));
        string asks = text.Substring(0, steady);
        asks = asks.Substring(asks.LastIndexOf("#if", System.StringComparison.Ordinal));
        foreach (string look in SkyLooks.Every) Assert.That(asks, Does.Contain($"defined({look})"));
    }

    [Test]
    public void ABuildDrawsNoneEveryLookOrAnyMixAndASingleLookIsTheEditorsOwn()
    {
        foreach (string look in SkyLooks.Every)
        {
            Assert.That(SkyLooks.For(look, true, true), Is.EqualTo(look), "the Editor has every variant");
            Assert.That(SkyLooks.For(look, true, false), Is.EqualTo(look == SkyLooks.All ? look : SkyLooks.Mixed), look);
        }
        Assert.That(SkyLooks.For(SkyLooks.None, false, false), Is.EqualTo(SkyLooks.None));
        Assert.That(SkyLooks.For(SkyLooks.None, true, false), Is.EqualTo(SkyLooks.Mixed));
        Assert.That(SkyLooks.NeedSingleLooks.Append(SkyLooks.All).Append(SkyLooks.Mixed), Is.EquivalentTo(SkyLooks.Every));
    }

    [Test]
    public void ABuildForWindowsHasNoMixButTheGamesOwnAndDrawsTheSkyOfBeforeForAnyOther()
    {
        foreach (bool steady in new[] { false, true })
        {
            Assert.That(SkyLooks.For(SkyLooks.All, steady, false, false), Is.EqualTo(SkyLooks.All), "what everybody has who types nothing");
            Assert.That(SkyLooks.For(SkyLooks.None, steady, false, false), Is.EqualTo(SkyLooks.None));
            Assert.That(SkyLooks.For(SkyLooks.Mixed, steady, false, false), Is.EqualTo(SkyLooks.None));
            foreach (string look in SkyLooks.NeedSingleLooks) Assert.That(SkyLooks.For(look, steady, false, false), Is.EqualTo(SkyLooks.None), look);
        }
    }

    [Test]
    public void NoLookNoKeyword() => Assert.That(SkyLooks.Drawn(0f, 0f, 0f, 0f, false, 0f, 0f, 0f), Is.EqualTo(SkyLooks.None));

    [Test]
    public void ALookAloneHasItsOwnVariant()
    {
        Assert.That(SkyLooks.Drawn(0.5f, 0f, 0f, 0f, false, 0f, 0f, 0f), Is.EqualTo(SkyLooks.Fluff));
        Assert.That(SkyLooks.Drawn(0f, 1f, 0f, 0f, false, 0f, 0f, 0f), Is.EqualTo(SkyLooks.LowSun));
        Assert.That(SkyLooks.Drawn(0f, 0f, 1f, 0f, false, 0f, 0f, 0f), Is.EqualTo(SkyLooks.LowSun));
        Assert.That(SkyLooks.Drawn(0f, 0f, 0f, 1f, false, 0f, 0f, 0f), Is.EqualTo(SkyLooks.CloudSeaAlone));
        Assert.That(SkyLooks.Drawn(0f, 0f, 0f, 0f, true, 0f, 0f, 0f), Is.EqualTo(SkyLooks.Combed));
        Assert.That(SkyLooks.Drawn(0f, 0f, 0f, 0f, false, 1f, 0f, 0f), Is.EqualTo(SkyLooks.Glow));
    }

    [Test]
    public void AMixIsDrawnByAVariantThatHoldsEveryLookInIt()
    {
        Assert.That(SkyLooks.Drawn(1f, 1f, 1f, 0f, false, 0f, 0f, 0f), Is.EqualTo(SkyLooks.Heaps));
        Assert.That(SkyLooks.Drawn(1f, 1f, 1f, 1f, false, 1f, 1f, 1f), Is.EqualTo(SkyLooks.All), "what the game draws by itself");
        Assert.That(SkyLooks.Drawn(1f, 1f, 1f, 1f, true, 1f, 0f, 0f), Is.EqualTo(SkyLooks.All), "the combed cirrus among them (D66)");
        Assert.That(SkyLooks.Drawn(1f, 0f, 0f, 1f, false, 0f, 0f, 0f), Is.EqualTo(SkyLooks.All));
    }

    [Test]
    public void AMoonlitNightIsDrawnByAVariantThatHoldsIt()
    {
        Assert.That(SkyLooks.Drawn(0f, 0f, 0f, 0f, false, 0f, 1f, 0f), Is.EqualTo(SkyLooks.Mixed));
        Assert.That(SkyLooks.Drawn(1f, 1f, 1f, 0f, false, 0f, 1f, 0f), Is.EqualTo(SkyLooks.All));
        Assert.That(SkyLooks.Drawn(0f, 0f, 0f, 1f, false, 0f, 1f, 0f), Is.EqualTo(SkyLooks.Mixed));
    }

    [Test]
    public void AFogsDriftsAreDrawnByAVariantThatHoldsThem()
    {
        Assert.That(SkyLooks.Drawn(0f, 0f, 0f, 0f, false, 0f, 0f, 1f), Is.EqualTo(SkyLooks.Mixed));
        Assert.That(SkyLooks.Drawn(1f, 0f, 0f, 0f, false, 0f, 0f, 1f), Is.EqualTo(SkyLooks.All));
    }

    [Test]
    public void OnlyWholeHeapsLeaveTheSeaOfCloudsOwnShapesOut()
    {
        Assert.That(SkyLooks.Drawn(0.5f, 0f, 0f, 1f, false, 0f, 0f, 0f), Is.EqualTo(SkyLooks.Mixed));
        Assert.That(SkyLooks.Drawn(0f, 1f, 1f, 1f, false, 0f, 0f, 0f), Is.EqualTo(SkyLooks.Mixed));
    }

    [Test]
    public void WhatAFormTakesForGivenIsSoWheneverItIsDrawn()
    {
        foreach (string typed in new[] { "0", "0.5", "1", "1.5", "7" })
        {
            float fluff = CloudFluff.Asked(new[] { "Boat.exe", CloudFluff.Flag, typed });
            if (SkyLooks.Drawn(fluff, 1f, 1f, 1f, true, 1f, 1f, 1f) == SkyLooks.All) Assert.That(fluff, Is.EqualTo(1f), typed);
        }
        Assert.That(StormAloft.Seen(1500f, 1500f, 3, 1f) || StormAloft.Seen(2000f, 1500f, 3, 0f), Is.False);
        Assert.That(StormAloft.Seen(1501f, 1500f, 3, 1f), Is.True);
        string looks = File.ReadAllText(Shader("SkyLooks.hlsl")), common = File.ReadAllText(Shader("SkyCommon.hlsl"));
        Assert.That(looks, Does.Match(@"#ifdef SKY_ALL\r?\nstatic const float _CloudFluff = 1\.0;"));
        Assert.That(common, Does.Match(@"#ifdef SKY_STORM_ALOFT\r?\n#define SeaOfCloudSeen\(\) true\r?\n#else\r?\nbool SeaOfCloudSeen\(\)\r?\n\{\r?\n    return _CloudSea > 0\.0 && _WorldSpaceCameraPos\.y > _CloudBase;"));
    }

    static string Shader(string file)
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        return Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders", file);
    }

    [Test]
    public void TheShadersNameTheKeywordsTheGameSets()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        string shaders = Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders");
        string known = File.ReadAllText(Path.Combine(shaders, "SkyLooks.hlsl"));
        foreach (string k in SkyLooks.Every) Assert.That(known, Does.Contain($"defined({k})"), k);
        foreach (string file in new[] { "Sky.shader", "CloudPass.shader", "PeakCap.shader" })
            foreach (Match line in Regex.Matches(File.ReadAllText(Path.Combine(shaders, file)), @"multi_compile(?:_fragment)? (.*)"))
                Assert.That(line.Groups[1].Value.Split(' ').Where(k => k != "_"), Is.SubsetOf(SkyLooks.Every.Concat(SkyParts.Every).Append(CloudsBeforeLand.Keyword).Append(LowHaze.Keyword).Append(NoStripes.Keyword).Append(CloudsAtOnce.Keyword)));
    }
}
