// The grown home island's cloud cap (C159): over its summit, its base in the cloud forest's band so the top stands in cloud, there most of the time and taken only by a storm; today's island has none.
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class HomeCapTests
{
    const int Seed = 1;

    static IslandSeen Grown() => new(new IslandWorld().Home(Seed));

    [Test]
    public void ItStandsOverTheSummitWithItsBaseInTheCloudForest()
    {
        var home = Grown();
        var c = ForestCap.OfHome(home, new WeatherCells.Local { humidity = 0.6f }, new Vector2(5f, 0f));
        Assert.AreEqual(home.GrownHighestAt, c.over);
        float capBase = ForestCap.HomeBase(home);
        Assert.Greater(capBase, GrownHome.CapBase);
        Assert.Less(capBase, home.GrownHighest);
    }

    [Test]
    public void OnADryCalmDayItIsStillThereAndAStormTakesIt()
    {
        var home = Grown();
        var dry = ForestCap.OfHome(home, new WeatherCells.Local { humidity = 0.1f }, Vector2.zero);
        Assert.GreaterOrEqual(dry.amount, ForestCap.HomeLeast);
        Assert.GreaterOrEqual(dry.amount, ForestCap.Seen, "seen");
        var storm = ForestCap.OfHome(home, new WeatherCells.Local { humidity = 0.1f, storm = 1f }, Vector2.zero);
        Assert.Less(storm.amount, 0.01f);
    }

    [Test]
    public void DampAirMakesItFullerThanItsLeast()
    {
        var home = Grown();
        var damp = ForestCap.OfHome(home, new WeatherCells.Local { humidity = 0.95f }, new Vector2(8f, 0f));
        Assert.Greater(damp.amount, ForestCap.HomeLeast);
    }

    [Test]
    public void ItsHeapsCloseAtTheirPolesWithAFlatBase()
    {
        for (int i = 0; i <= 32; i++)
        {
            float a = 2f * Mathf.PI * i / 32f;
            Assert.Less((ForestCap.HeapPoint(a, Mathf.PI * 0.5f, true) - Vector3.up).magnitude, 1e-4f, "the top closes to a point");
            Assert.AreEqual(-ForestCap.FlatBase, ForestCap.HeapPoint(a, -Mathf.PI * 0.5f, true).y, 1e-4f, "the base is flat");
            Assert.AreEqual(-ForestCap.FlatBase, ForestCap.HeapPoint(a, -Mathf.PI * 0.5f + 0.2f, true).y, 1e-4f, "the base is flat near its middle");
        }
        float spread = 0f;
        for (int i = 0; i < 32; i++)
            spread = Mathf.Max(spread, (ForestCap.HeapPoint(2f * Mathf.PI * i / 32f, -Mathf.PI * 0.5f, false) - ForestCap.HeapPoint(0f, -Mathf.PI * 0.5f, false)).magnitude);
        Assert.Greater(spread, 0.1f, "the forest's heaps, as they were, spike at the pole");
    }

    static ForestCap.Soft Laid(float humidity, Vector2 wind)
    {
        var home = Grown();
        var c = ForestCap.OfHome(home, new WeatherCells.Local { humidity = humidity }, wind);
        return new ForestCap.Soft(c, c.over, ForestCap.HomeBase(home), 0f, 0f, 2f);
    }

    [Test]
    public void ItsSoftCloudLiesOverTheSummitAndStreamsDownwindInItsBox()
    {
        var laid = Laid(0.9f, new Vector2(0f, 8f));
        var summit = Grown().GrownHighestAt;
        Vector3 from = laid.Middle - laid.Size * 0.5f, to = laid.Middle + laid.Size * 0.5f;
        Assert.AreEqual(summit.x, laid.Middle.x, 0.1f);
        Assert.AreEqual(summit.y - laid.way.z, from.z, 0.5f, "it is born on the weather slope");
        Assert.AreEqual(summit.y + laid.at.w, to.z, 0.5f, "and is gone at its stream's end");
        Assert.Less(from.y, Grown().GrownHighest - laid.way.w * 0.5f, "it pours below the summit");
        Assert.Greater(to.y, Grown().GrownHighest + laid.way.w * 0.5f, "and stands over it");
    }

    [Test]
    public void DampWindMakesItsSoftCloudGreater()
    {
        Vector4 dry = Laid(0.1f, Vector2.zero).way, damp = Laid(0.95f, new Vector2(8f, 0f)).way;
        Assert.Greater(damp.z, dry.z);
        Assert.Greater(damp.w, dry.w);
    }

    [Test]
    public void TheGroundUnderItIsReadRoundTheSummit()
    {
        int n = ForestCap.GroundTexels;
        var middle = Grown().GrownHighestAt;
        Assert.Less(((ForestCap.GroundAt(middle, 0, 0) + ForestCap.GroundAt(middle, n - 1, n - 1)) * 0.5f - middle).magnitude, 0.01f);
        Assert.AreEqual(2f * ForestCap.GroundHalf / n, ForestCap.GroundAt(middle, 1, 0).x - ForestCap.GroundAt(middle, 0, 0).x, 0.01f);
    }

    [Test]
    public void ItReachesALittleUnderThePlansGroundForTheBrokenCliffsStandLower()
    {
        var home = Grown();
        var at = home.GrownHighestAt;
        Assert.AreEqual(home.Height(at) - ForestCap.CliffsUnderPlan, ForestCap.GroundUnder(home, at), 1e-3f);
        Assert.That(ForestCap.CliffsUnderPlan, Is.InRange(6f, 12f), "less leaves slivers of bare sky down the ridge, more hides the crest at noon");
    }

    [Test]
    public void TheNearerOfTwoCloudsIsKnownByTheWayToItOverTheGround()
    {
        var laid = Laid(0.9f, new Vector2(0f, 8f));
        var summit = Grown().GrownHighestAt;
        Assert.AreEqual(0f, laid.Away(new Vector3(summit.x, 500f, summit.y)), 0.01f);
        Assert.AreEqual(1500f, laid.Away(new Vector3(summit.x + 900f, 2f, summit.y - 1200f)), 0.1f);
    }

    static string Shader(string name)
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (!Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        return File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders", name));
    }

    [Test]
    public void LandBehindItsCloudIsDeepenedByALowSunAsTheSkyBehindItIs()
    {
        string tone = Shader("ToneCurve.shader"), form = Shader("PeakCapForm.hlsl");
        Assert.That(tone, Does.Contain("land *= 1.0 - CapBefore(unbent)"), "without it the peak shows through its cloud as a pale dome in the evening");
        foreach (string file in new[] { "ToneCurve.shader", "PeakCap.shader" })
        {
            Assert.That(Shader(file), Does.Contain("#include \"PeakCapForm.hlsl\""), file);
            Assert.That(Shader(file), Does.Not.Contain("float CapEnvelope("), file + " has a form of its own");
        }
        Assert.That(form, Does.Not.Contain("SampleSceneDepth"), "D20");
    }

    [Test]
    public void AsThickInTheToneCurveAsTheCloudItselfIsTowardTheLight()
    {
        string form = Shader("PeakCapForm.hlsl"), heaps = Shader("HeapShapes.hlsl");
        float Number(string text, string name) => float.Parse(Regex.Match(text, $@"\b{name} = ([\d.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        Assert.AreEqual(Number(heaps, "CottonFrom"), Number(form, "CapSolidFrom"), 1e-5f);
        Assert.AreEqual(Number(heaps, "CottonSteep") * Number(heaps, "CottonEdge"), Number(form, "CapSolidSteep"), 1e-5f);
        Assert.AreEqual(Number(heaps, "CottonToe"), Number(form, "CapSolidToe"), 1e-5f);
        Assert.AreEqual(Number(heaps, "CottonLightDense") * 2f, Number(form, "CapSolidDense"), 1e-5f);
    }

    [Test]
    public void ItsStreamerIsTornAwayBeforeItsBoxEnds()
    {
        string shape = Shader("../../Air/Shaders/PeakShape.hlsl");
        const float thickestEver = 1.15f;
        Assert.That(float.Parse(Regex.Match(shape, @"\bCapGone = ([\d.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), Is.GreaterThanOrEqualTo(thickestEver), "else the cloud ends in a straight cut in the sky");
        Assert.That(shape, Does.Contain("CapGone * smoothstep(CapGoneFrom, 1.0, tail)"));
    }
}
