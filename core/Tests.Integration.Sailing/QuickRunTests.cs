// Sailing's quick run without Unity (T16): the first crossing held to the Unity run's within 15% (tools/check/tour-quick.txt: 3 min 23 s and 3.14 m/s since B362, 6 min 04 s and 1.76 m/s before; the mast broken 92.8 m from the dock's head and rowed in 25 s, the core's own since B396 made the gust 6 so Unity's mast breaks again (90.5 m and 21 s at 5, where Unity's held)); the raft before the wind in the swell held to the core's own way since her mast went forward (B322; T101: 1.06, 1.16, 1.15, 1.21 m/s, and since B362 twice as fast, 1.96, 1.92, 2.07, 2.00 m/s, where Unity's B112 run gave 1.09, 1.09, 1.01, 1.01 and T20 found the two apart for a reason not yet known); the swell's roll abeam and pitch ahead and astern above the other (H02); and a raft coasting to a stop in a calm (B87), the swell's to and fro allowed in her last seconds. Long: about a minute and a half in all.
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
        Assert.AreEqual(203f, t.time, 203f * 0.15f);
        Assert.AreEqual(3.14f, t.went / t.time, 3.14f * 0.15f);
        Assert.AreEqual(120f, t.signFrom, 1f);
        Assert.AreEqual(92.8f, t.brokeFrom, 92.8f * 0.15f);
        Assert.AreEqual(25.2, t.rowedFor, 25.2 * 0.15);
    }

    public const float KeptWayWithin = 0.05f;

    [TestCase(0, 1.96f), TestCase(1, 1.92f), TestCase(2, 2.07f), TestCase(3, 2.00f)]
    public void BeforeTheWindInTheSwellTheRaftKeepsHerWaySinceHerMastWentForward(int which, float kept)
    {
        var w = QuickRun.Sailed(which);
        TestContext.Out?.WriteLine(QuickRun.Said(w));
        Assert.AreEqual(kept, w.down, kept * KeptWayWithin);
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

    public const float SwellsToAndFro = 0.05f;

    [Test]
    public void InADeadCalmTheRaftCoastsToAStopWithinAboutAMinuteThoughTheSwellRocksHerLastSeconds()
    {
        var c = QuickRun.Calm();
        TestContext.Out?.WriteLine(c.line);
        Assert.AreEqual(0.61f, c.madeGood[1], 0.61f * 0.15f);
        for (int i = 1; i < c.madeGood.Count; i++) Assert.Less(c.madeGood[i], c.madeGood[i - 1] + SwellsToAndFro);
        Assert.Less(c.madeGood[c.madeGood.Count - 1], 0.25f);
        Assert.AreEqual(0f, c.wind[c.wind.Count - 1], 1e-6f, "a dead calm: no wind felt (B87)");
    }
}
