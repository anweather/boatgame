// Sailing's quick run without Unity (T16), held to the Unity run's numbers within 15%: the first crossing (tools/check/tour-quick.txt: 6 min 04 s, 1.76 m/s, the mast broken about 101 m from the dock's head), the raft before the wind in the swell (swell.mjs, B112: 1.09, 1.09, 1.01, 1.01 m/s), the swell's roll abeam and pitch ahead and astern above the other (H02), and a raft coasting to a stop in a calm (B87). Long: about a minute and a half in all.
using NUnit.Framework;

[Category("Long")]
public class QuickRunTests
{
    [Test]
    public void TheFirstCrossingTakesTheScriptedRunsTimeAndTheGustBreaksTheMastNearTheDock()
    {
        var t = QuickRun.FirstTrip();
        TestContext.Out?.WriteLine(t.line);
        Assert.True(t.arrived);
        Assert.AreEqual(364f, t.time, 364f * 0.15f);
        Assert.AreEqual(1.76f, t.went / t.time, 1.76f * 0.15f);
        Assert.AreEqual(120f, t.signFrom, 1f);
        Assert.AreEqual(101.3f, t.brokeFrom, 101.3f * 0.15f);
        Assert.AreEqual(60.0, t.rowedFor, 60.0 * 0.15);
    }

    [TestCase(0, 1.09f), TestCase(1, 1.09f), TestCase(2, 1.01f), TestCase(3, 1.01f)]
    public void BeforeTheWindInTheSwellTheRaftKeepsSwellMjssWay(int which, float unity)
    {
        var w = QuickRun.Sailed(which);
        TestContext.Out?.WriteLine(QuickRun.Said(w));
        Assert.AreEqual(unity, w.down, unity * 0.15f);
    }

    [Test]
    public void TheSwellRollsTheRaftAbeamAndPitchesItAheadAndAstern()
    {
        var f = QuickRun.Feels();
        foreach (var x in f) TestContext.Out?.WriteLine(QuickRun.Said(x));
        Feel(f, "abeam", out var abeam);
        Feel(f, "ahead", out var ahead);
        Feel(f, "astern", out var astern);
        Assert.Greater(abeam.rollRms, ahead.rollRms * 1.2f);
        Assert.Greater(ahead.pitchRms, abeam.pitchRms * 1.5f);
        Assert.Greater(astern.pitchRms, abeam.pitchRms * 1.5f);
    }

    static void Feel(System.Collections.Generic.List<QuickRun.Feel> f, string name, out QuickRun.Feel one) => one = f.Find(x => x.name == name);

    [Test]
    public void InADeadCalmTheRaftCoastsToAStopWithinAboutAMinute()
    {
        var c = QuickRun.Calm();
        TestContext.Out?.WriteLine(c.line);
        Assert.AreEqual(0.61f, c.madeGood[1], 0.61f * 0.15f);
        for (int i = 1; i < c.madeGood.Count; i++) Assert.Less(c.madeGood[i], c.madeGood[i - 1]);
        Assert.Less(c.madeGood[c.madeGood.Count - 1], 0.25f);
        Assert.AreEqual(0f, c.wind[c.wind.Count - 1], 1e-6f, "a dead calm: no wind felt (B87)");
    }
}
