using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

// The sky's compiled variants: each mix of looks drawn by a variant that holds it, whole heaps kept apart from part ones, and the shaders naming the very keywords the game sets.
public class SkyLooksTests
{
    [Test]
    public void EveryLookOfTheSkyWithShadersOfItsOwnIsAllOrNoneInABuildWithoutThem()
    {
        var own = new[] { CloudFluff.Flag, CloudGold.Flag, CloudRim.Flag, CloudSea.Flag, "-cirrus-combed", Afterglow.Flag, MoonSilver.Flag, FogDrifts.Flag };
        Assert.That(own, Is.SubsetOf(AllLooks.Drawn));
        Assert.That(new[] { SkyLooks.None, SkyLooks.All }.Concat(SkyLooks.NeedSingleLooks), Is.EquivalentTo(SkyLooks.Every.Append(SkyLooks.None)));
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
        Assert.That(SkyLooks.Drawn(1f, 1f, 1f, 1f, true, 1f, 0f, 0f), Is.EqualTo(SkyLooks.All));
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
    public void TheShadersNameTheKeywordsTheGameSets()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        string shaders = Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders");
        string known = File.ReadAllText(Path.Combine(shaders, "SkyLooks.hlsl"));
        foreach (string k in SkyLooks.Every) Assert.That(known, Does.Contain($"defined({k})"), k);
        foreach (string file in new[] { "Sky.shader", "CloudPass.shader", "PeakCap.shader" })
            foreach (Match line in Regex.Matches(File.ReadAllText(Path.Combine(shaders, file)), @"multi_compile(?:_fragment)? (.*)"))
                Assert.That(line.Groups[1].Value.Split(' ').Where(k => k != "_"), Is.SubsetOf(SkyLooks.Every.Concat(SkyParts.Every)));
    }
}
