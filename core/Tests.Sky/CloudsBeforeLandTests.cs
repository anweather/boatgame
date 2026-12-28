using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// The clouds before land (CloudsBeforeLand, CloudLid, MountainCloud): nothing is on while no mountain stands higher than the clouds' floor, or none is near; the lid holds the fair heaps under a town 2,250 m up and lets the far ones stand; a mountain's belt, banner and rain go by the weather; and the shaders hold the same numbers.
public class CloudsBeforeLandTests
{
    const float CloudBase = 1500f, CloudTop = 9500f, World = 2000000f, Town = 2250f;

    static float Cone(Vector2 p) => 2600f * (1f - p.magnitude / 2500f);

    static readonly MountainCloud Mountain = MountainCloud.Of(new Vector2(1000f, -4000f), 2800f, Cone);

    static string Shader(string file)
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        return File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders", file));
    }

    static string WithNoMountain(string text)
    {
        var kept = new System.Text.StringBuilder();
        int inside = 0;
        bool own = false;
        foreach (string line in text.Split('\n'))
        {
            string said = line.Trim();
            if (inside == 0 && (said == "#ifdef SKY_MOUNTAIN" || said == "#ifdef CLOUDS_BEFORE_LAND")) (inside, own) = (1, true);
            else if (inside > 0 && said.StartsWith("#if")) inside++;
            else if (inside == 1 && said == "#else") own = false;
            else if (inside > 0 && said == "#endif") inside--;
            else if (inside == 0 || !own) kept.Append(line).Append('\n');
        }
        return kept.ToString();
    }

    static bool Drawn(MountainCloud mountain, Vector3 eye, Vector3 forward) => CloudsBeforeLand.Before(mountain, CloudBase, eye, forward, 1.03f, 0.58f, World);

    [Test]
    public void WithNoMountainNothingIsOn()
    {
        Assert.That(CloudsBeforeLand.LooksRound(null, CloudBase, Vector2.zero), Is.False);
        Assert.That(Drawn(null, Vector3.zero, Vector3.forward), Is.False);
    }

    [Test]
    public void ABuildLeavesTheirShadersOutUntilAMountainIsRaised()
    {
        Assert.That(CloudsBeforeLand.Built("Hidden/Boat/Cloud Pass", false, false), Is.True);
        Assert.That(CloudsBeforeLand.Built("Hidden/Boat/Cloud Pass", true, false), Is.False);
        Assert.That(CloudsBeforeLand.Built("Hidden/Boat/Cloud Pass", true, true), Is.True);
        Assert.That(CloudsBeforeLand.Built(CloudsBeforeLand.Shader, false, false), Is.False);
        Assert.That(CloudsBeforeLand.Built(CloudsBeforeLand.Shader, false, true), Is.True);
        Assert.That(CloudsBeforeLand.RaisedInThisBuild, Is.False);
        Assert.That(Shader("CloudsBefore.shader"), Does.Contain($"Shader \"{CloudsBeforeLand.Shader}\""));
    }

    [Test]
    public void AnIslandUnderTheCloudsFloorNeverTurnsThemOn()
    {
        var hill = MountainCloud.Of(Vector2.zero, 1000f, p => 300f - p.magnitude * 0.3f);
        Assert.That(CloudsBeforeLand.LooksRound(hill, CloudBase, Vector2.zero), Is.False);
        Assert.That(Drawn(hill, Vector3.zero, Vector3.forward), Is.False);
    }

    [Test]
    public void TheyAreRoundTheMountainAsFarAsItsLidShowsAndNoFurther()
    {
        float reach = CloudLid.Gone + CloudsBeforeLand.CloudsSeenTo;
        Assert.That(CloudsBeforeLand.LooksRound(Mountain, CloudBase, Mountain.at + Vector2.right * (reach - 100f)), Is.True);
        Assert.That(CloudsBeforeLand.LooksRound(Mountain, CloudBase, Mountain.at + Vector2.right * (reach + 100f)), Is.False);
    }

    [Test]
    public void TheyAreMarchedBeforeLandOnlyWithTheMountainInThePictureAndOverTheCurve()
    {
        var eye = new Vector3(Mountain.at.x, 2f, Mountain.at.y - 30000f);
        Assert.That(Drawn(Mountain, eye, Vector3.forward), Is.True);
        Assert.That(Drawn(Mountain, eye, Vector3.back), Is.False);
        Assert.That(Drawn(Mountain, eye, new Vector3(1f, 0f, 1f).normalized), Is.True, "at the picture's edge");
        Assert.That(Drawn(Mountain, eye, Vector3.right), Is.False);
        Assert.That(Drawn(Mountain, eye + Vector3.back * 80000f, Vector3.forward), Is.False, "under the curve");
        Assert.That(Drawn(Mountain, eye + Vector3.back * 80000f + Vector3.up * 400f, Vector3.forward), Is.True, "over it, from a height");
        Assert.That(Drawn(Mountain, new Vector3(Mountain.at.x + 900f, 1700f, Mountain.at.y), Vector3.right), Is.True, "on it, looking away: one's own hand is in the cloud");
    }

    [Test]
    public void TheLidHoldsEveryFairHeapUnderTheTownWithinTwentyTwoKilometres()
    {
        for (float top = 0.02f; top <= 0.95f; top += 0.01f) Assert.That(CloudBase + CloudLid.Held(top, CloudLid.Share(22000f)) * (CloudTop - CloudBase), Is.LessThan(Town - 200f), $"a heap {top} high");
    }

    [Test]
    public void ALowHeapHardlyFeelsTheLidAndAHigherOneNeverEndsUnderALower()
    {
        Assert.That(CloudLid.Held(0.01f, 1f), Is.EqualTo(0.01f).Within(0.001f));
        float before = 0f;
        for (float top = 0.01f; top <= 0.5f; top += 0.01f)
        {
            float held = CloudLid.Held(top, 1f);
            Assert.That(held, Is.GreaterThan(before));
            before = held;
        }
    }

    [Test]
    public void TheLidIsGoneAtFiftyFiveKilometresWithNoStepOnTheWay()
    {
        Assert.That(CloudLid.Share(0f), Is.EqualTo(1f));
        Assert.That(CloudLid.Share(55000f), Is.EqualTo(0f));
        Assert.That(CloudLid.Held(0.4f, CloudLid.Share(60000f)), Is.EqualTo(0.4f));
        for (float away = 0f; away < 60000f; away += 100f) Assert.That(CloudLid.Share(away) - CloudLid.Share(away + 100f), Is.InRange(0f, 0.005f));
    }

    [Test]
    public void TheCeilingsComeDownWithTheLidButNotOverAStormOrFarOff()
    {
        const int cells = 32;
        const float cell = 4000f, least = 0.45f, storm = 9600f;
        float fair = CloudBase + least * (CloudTop - CloudBase) + 100f;
        var ceilings = Enumerable.Repeat(fair, cells * cells).ToArray();
        ceilings[16 * cells + 17] = storm;
        CloudLid.Ceilings(ceilings, least, Vector2.zero, cell, cells, new Vector2(64000f, 64000f), 1f, CloudBase, CloudTop);
        Assert.That(ceilings[16 * cells + 16], Is.LessThan(Town + 100f));
        Assert.That(ceilings[16 * cells + 17], Is.EqualTo(storm));
        Assert.That(ceilings[0], Is.EqualTo(fair).Within(0.5f));
        for (int j = 0; j < cells; j++)
            for (int i = 0; i < cells; i++)
            {
                float nearest = Mathf.Max(0f, (new Vector2((i + 0.5f) * cell, (j + 0.5f) * cell) - new Vector2(64000f, 64000f)).magnitude + cell * 0.71f);
                Assert.That(ceilings[j * cells + i], Is.GreaterThanOrEqualTo(CloudBase + CloudLid.Held(least, CloudLid.Share(nearest)) * (CloudTop - CloudBase)), "no heap stands over its ceiling");
            }
    }

    [Test]
    public void TheRoundShapeIsTheGroundsOwn()
    {
        Assert.That(Mountain.summit, Is.EqualTo(2600f).Within(1f));
        for (float height = 900f; height <= 2300f; height += 100f) Assert.That(Mountain.RoundAt(height), Is.EqualTo(2500f * (1f - height / 2600f)).Within(60f), $"at {height} m");
        var ground = Mountain.Ground();
        const int n = MountainCloud.GroundTexels;
        Assert.That(ground[n / 2 * n + n / 2], Is.EqualTo(2600f).Within(40f));
        Assert.That(ground[0], Is.LessThan(0f));
    }

    [Test]
    public void TheBeltAndTheBannerAndTheRainGoByTheWeather()
    {
        var east = Vector2.right;
        var dry = MountainCloud.Wears(0.1f, 0f, 0f, east * 7f);
        var fair = MountainCloud.Wears(0.5f, 0f, 0f, east * 7f);
        var damp = MountainCloud.Wears(0.9f, 0f, 0f, east * 7f);
        var still = MountainCloud.Wears(0.5f, 0f, 0f, Vector2.zero);
        var storm = MountainCloud.Wears(0.5f, 0.9f, 1f, east * 20f);
        var dryGale = MountainCloud.Wears(0.25f, 0f, 0f, east * 14f);
        var dampGale = MountainCloud.Wears(0.5f, 0f, 0f, east * 14f);
        Assert.That(dry.belt, Is.Zero);
        Assert.That(fair.belt, Is.EqualTo(1f).Within(0.01f));
        Assert.That(still.belt, Is.InRange(0.3f, 0.9f));
        Assert.That(still.banner, Is.Zero);
        Assert.That(fair.banner, Is.Zero, "a plume from the top on an ordinary day is taken for smoke");
        Assert.That(fair.cap, Is.Zero);
        Assert.That(dryGale.banner, Is.EqualTo(1f).Within(0.01f));
        Assert.That(dryGale.cap, Is.Zero);
        Assert.That(dampGale.cap, Is.EqualTo(1f).Within(0.01f));
        Assert.That(dampGale.banner, Is.Zero);
        Assert.That(dampGale.belt, Is.LessThan(0.3f), "a cap and a whole belt at once hide the mountain");
        Assert.That(damp.reach, Is.GreaterThan(fair.reach));
        Assert.That(storm.cap, Is.Zero);
        Assert.That(fair.rain, Is.Zero);
        Assert.That(damp.rain, Is.EqualTo(1f).Within(0.01f));
        Assert.That(storm.banner, Is.Zero);
        Assert.That(storm.rain, Is.EqualTo(1f).Within(0.01f));
        Assert.That(damp.wind, Is.EqualTo(east));
    }

    [Test]
    public void OneSeesTenMetresInTheThickOfIt()
    {
        Assert.That(Mathf.Exp(-MountainCloud.NearThick * MountainCloud.CloudThickness * MountainCloud.SightInside), Is.EqualTo(0.02f).Within(0.001f));
        var shown = CloudsBeforeLand.For(Mountain, MountainCloud.Wears(0.5f, 0f, 0f, Vector2.right * 7f), CloudBase, Vector2.zero, Vector2.zero, true);
        Assert.That(shown.belt.w, Is.EqualTo(MountainCloud.NearThick));
        Assert.That(Shader("../Sky.cs"), Does.Contain("SetF(DensityId, CloudStuff)").And.Contain($"CloudStuff = {MountainCloud.CloudThickness}f"));
    }

    [Test]
    public void TheCoarseFarStridesBeginBehindTheMountain()
    {
        Assert.That(CloudsBeforeLand.FarBand(10000f), Is.EqualTo(60000f));
        Assert.That(CloudsBeforeLand.FarBand(80000f), Is.EqualTo(86000f));
        Assert.That(Shader("SkyCommon.hlsl"), Does.Contain($"FarBandFrom = {CloudsBeforeLand.FarBandFrom:0.0};"));
    }

    [Test]
    public void EveryLineOfItIsBehindItsKeywordInTheShadersEverySkyIsDrawnBy()
    {
        foreach (string file in new[] { "SkyCommon.hlsl", "ClearAir.hlsl", "PlainHeaps.hlsl", "HeapsDensity.hlsl", "CloudTraced.hlsl", "CloudPass.shader" })
        {
            string text = Regex.Replace(Shader(file), @"//.*|#pragma.*", "");
            string without = WithNoMountain(text);
            Assert.That(without, Is.Not.EqualTo(text), file);
            Assert.That(without, Does.Not.Match(@"\bMountain|_Mountain|Lidded|LandStop|CloudBegins"), file);
        }
        string sky = Shader("Sky.shader");
        Assert.That(sky, Does.Not.Contain(CloudsBeforeLand.Keyword));
    }

    [Test]
    public void ThePassNamesTheKeywordOnlyWhereTheMountainShows()
    {
        var lines = Shader("CloudPass.shader").Split("Name \"").Where(p => p.Contains($"#pragma multi_compile_fragment _ {CloudsBeforeLand.Keyword}")).Select(p => p.Split('"')[0]);
        Assert.That(lines, Is.EqualTo(new[] { "Trace", "Shadow", "Over" }));
    }
}
