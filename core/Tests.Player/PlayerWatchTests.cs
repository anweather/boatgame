using System.Text;
using NUnit.Framework;
using UnityEngine;

// What the player's watchers keep as plain sums (R47): the frame's phases timed from their marks, a broken mast told once, the wind named by where it comes from, a trailed line's place fixed by its name, its float riding the water, a frayed sheet's strands, the helm's keys and the camera kept above the sea, a landing told to the crew's chart, and a storm's arrival written up.
public class PlayerWatchTests
{
    [Test]
    public void AFramesPhasesAreTimedFromTheirMarks()
    {
        const long second = 1000;
        var phases = new FramePhases();
        phases.FrameStarts(1000, second);
        phases.StepAt(1001);
        phases.StepAt(1002);
        phases.MarkAt(4, 1003);
        phases.FrameStarts(1010, second);
        Assert.That(phases.Ms, Is.EqualTo(10.0));
        Assert.That(phases.Steps, Is.EqualTo(2));
        Assert.That(phases.Phase(0), Is.EqualTo(1.0));
        Assert.That(phases.Phase(2), Is.EqualTo(2.0));
        Assert.That(phases.Phase(4), Is.EqualTo(7.0));
        StringAssert.StartsWith("{before:10.0_steps:2_start:1.0_physics:2.0_update:7.0", phases.Said);
    }

    [Test]
    public void AStallIsCountedTwoFramesOn()
    {
        var phases = new FramePhases { StallMs = 5.0 };
        Assert.That(phases.StallUntil(100, 1000), Is.EqualTo(105));
        Assert.That(phases.StallMs, Is.EqualTo(0.0));
        phases.FrameStarts(150, 1000);
        phases.StallCounts();
        phases.FrameStarts(200, 1000);
        Assert.That(phases.StepsAfterStall, Is.EqualTo(-1));
        phases.FrameStarts(204, 1000);
        Assert.That(phases.MsAfterStall, Is.EqualTo(4.0));
    }

    [Test]
    public void ABreakIsToldOnceAndNotOnANewBoat()
    {
        var breaks = new HurryWatch.Breaks();
        object boat = new object(), other = new object();
        Assert.That(breaks.Broke(boat, 0, 4), Is.False);
        Assert.That(breaks.Broke(boat, 1, 4), Is.True);
        Assert.That(breaks.Broke(boat, 1, 4), Is.False);
        Assert.That(breaks.Broke(boat, 1, 3), Is.True);
        Assert.That(breaks.Broke(other, 5, 0), Is.False);
    }

    [Test]
    public void TheWindIsNamedByWhereItComesFrom()
    {
        Assert.That(HurryWatch.WindFrom(new Vector2(0f, -1f)), Is.EqualTo(0f).Within(1e-4f));
        Assert.That(HurryWatch.WindFrom(new Vector2(-1f, 0f)), Is.EqualTo(90f).Within(1e-4f));
        Assert.That(HurryWatch.ToldSound(Hurry.Why.Light), Is.EqualTo("Hurry: light"));
        Assert.That(HurryWatch.Times(2.026f), Is.EqualTo(2.05f).Within(1e-6f));
        Assert.That(HurryWatch.AllSeated(2, 2, 1), Is.False);
        Assert.That(HurryWatch.AllSeated(0, 0, 0), Is.False);
    }

    [Test]
    public void ASlowBoatSteersByItsBow()
    {
        var heading = HurryWatch.Heading(new Vector3(0.1f, 3f, 0f), Vector3.forward, out float speed);
        Assert.That(speed, Is.EqualTo(0.1f).Within(1e-6f));
        Assert.That(heading, Is.EqualTo(new Vector2(0f, 1f)));
        Assert.That(HurryWatch.FlatSpeed(new Vector3(3f, 9f, 4f)), Is.EqualTo(5f));
    }

    [Test]
    public void ATrailedLinesCoilLiesOnTheBoatAndNotInTheAir()
    {
        BoatDesign raft = BoatDesign.Raft, canoe = BoatDesign.Canoe;
        var logs = new RaftParts.Raft(raft.length, raft.beam, raft.depth);
        var on = TrailedLinePlan.CoilAt(raft);
        float under = logs.Top(on.x, TrailedLinePlan.CoilRound);
        TestContext.Out?.WriteLine($"the raft's coil at {on.y:0.00} m, her logs under it at {under:0.00}");
        Assert.That(on.y - TrailedLinePlan.CoilHalf, Is.EqualTo(under).Within(0.005f), "on the raft it lies on her logs");
        Assert.That(on.z, Is.InRange(-raft.length * 0.5f, 0f), "aboard, at her stern");
        var thwart = TrailedLinePlan.CoilAt(canoe);
        float beside = Mathf.Abs(thwart.x) + TrailedLinePlan.CoilRound;
        Assert.That(beside, Is.LessThan(HullPlan.HalfWidth(canoe, thwart.z) + 0.05f), "in the canoe it lies within her sides");
        var seats = SmallBoatParts.Thwarts(canoe, new[] { -canoe.length * TrailedLinePlan.AftThwart });
        Assert.That(thwart.y - TrailedLinePlan.CoilHalf, Is.EqualTo(seats[0].at.y + seats[0].size.y * 0.5f).Within(0.005f), "on her aft thwart");
    }

    [Test]
    public void ALinesPlaceIsFixedByItsName()
    {
        Assert.That(TrailedLinePlan.PlaceOf("raft"), Is.EqualTo(TrailedLinePlan.PlaceOf("raft")));
        Assert.That(TrailedLinePlan.PlaceOf("raft"), Is.Not.EqualTo(TrailedLinePlan.PlaceOf("canoe")));
        Assert.That(TrailedLinePlan.PlaceOf("raft"), Is.GreaterThanOrEqualTo(0L));
        Assert.That(TrailedLinePlan.FloatShown(1f, false, true, 0f), Is.EqualTo(1f - TrailedLinePlan.FloatSize * 0.8f));
        Assert.That(TrailedLinePlan.FloatShown(1f, false, false, 0f), Is.EqualTo(1f + TrailedLinePlan.FloatSize * 0.3f));
        Assert.That(TrailedLinePlan.LooksAgain(10.0, 4.0), Is.True);
        Assert.That(TrailedLinePlan.LooksAgain(5.0, 4.0), Is.False);
        Assert.That(TrailedLinePlan.LooksAgain(3.0, 4.0), Is.True);
        Assert.That(TrailedLinePlan.Thrown("raft", false), Is.EqualTo("BITE raft: the line thrown out, its hook bare"));
    }

    [Test]
    public void AFrayedSheetsStrandsSpringFromWhereItRubs()
    {
        var at = new Vector3[ChafedSheetsShown.StrandPoints];
        var from = Vector3.zero;
        var to = new Vector3(0f, 0f, 10f);
        ChafedSheetsShown.Strands(from, to, Vector3.up, Vector3.right, false, 0f, at);
        var rub = new Vector3(0f, 0f, 10f * ChafedSheetsShown.RubsAt);
        for (int k = 0; k < at.Length; k += 2) Assert.That((at[k] - rub).magnitude, Is.LessThan(1e-5f));
        for (int k = 1; k < at.Length; k += 2) Assert.That((at[k] - rub).magnitude, Is.GreaterThan(0f).And.LessThan(ChafedSheetsShown.StrandLong * 2f));
        Assert.That(ChafedSheetsShown.Step(0.0, double.NaN), Is.EqualTo(0f));
        Assert.That(ChafedSheetsShown.Step(10.0, 1.0), Is.EqualTo(ChafedSheetsShown.StepsAtMost));
        Assert.That(ChafedSheetsShown.Flogged(Vector3.zero, Vector3.forward, Vector3.right, 4, 5, 0f), Is.EqualTo(Vector3.zero), "the end held at the sail's corner stays there");
        Assert.That(ChafedSheetsShown.Renewed("raft", 1), Is.EqualTo("CHAFE raft: 1 worn sheet renewed at the village"));
    }

    [Test]
    public void TheHelmsKeysSetTheSailOarsAndWind()
    {
        Assert.That(HelmKeys.Raised(0f), Is.EqualTo(0.5f));
        Assert.That(HelmKeys.Raised(0.5f), Is.EqualTo(1f));
        Assert.That(HelmKeys.Reefed(1f), Is.EqualTo(0.5f));
        Assert.That(HelmKeys.Reefed(0.5f), Is.EqualTo(0f));
        Assert.That(HelmKeys.Rowed(true, 1f), Is.EqualTo(0f));
        Assert.That(HelmKeys.Throttled(true, 2f), Is.EqualTo(1f));
        Assert.That(HelmKeys.Stronger(SeaWeather.MaxStrength), Is.EqualTo(SeaWeather.MaxStrength));
        Assert.That(HelmKeys.Weaker(0.4f), Is.EqualTo(0f));
        Assert.That(HelmKeys.NextUnstowed(0, new[] { false, true, false }), Is.EqualTo(2));
        Assert.That(HelmKeys.NextUnstowed(1, new[] { true, false, true }), Is.EqualTo(1));
        var turned = HelmKeys.Turned(new Vector2(1f, 0f), 1f, 3f);
        Assert.That(Mathf.Atan2(turned.y, turned.x) * Mathf.Rad2Deg, Is.EqualTo(-90f).Within(1e-3f));
    }

    [Test]
    public void TheAutopilotSteersTowardItsHeadingAndTheCameraStaysAboveTheSea()
    {
        var want = HelmSums.HeadingWanted(new Vector3(0f, 0f, -1f), 90f);
        Assert.That(want.x, Is.EqualTo(1f).Within(1e-5f));
        Assert.That(HelmSums.Steered(true, Vector3.forward, want, 0f), Is.EqualTo(1f));
        Assert.That(HelmSums.Steered(false, Vector3.forward, want, 0f), Is.EqualTo(0f));
        Assert.That(HelmSums.Bailers(true, 0.5f, 6), Is.EqualTo(2));
        Assert.That(HelmSums.Bailers(true, 0f, 6), Is.EqualTo(0));
        Assert.That(HelmSums.OverTheSea(0f, 1f), Is.EqualTo(1.8f));
        Assert.That(HelmSums.Scrolled(10f, 0f, 4f, 80f), Is.EqualTo(10f));
        Assert.That(HelmSums.Scrolled(4.2f, 1f, 4f, 80f), Is.EqualTo(4f));
        float yaw = 0f, pitch = 0f;
        HelmSums.Looked(new Vector2(0f, -1000f), ref yaw, ref pitch);
        Assert.That(pitch, Is.EqualTo(HelmSums.HighestLook));
        Assert.That(HelmSums.Focus(Vector3.zero, Vector3.one, 3f, 10f, 0f), Is.EqualTo(new Vector3(1f, 4f, 1f)));
    }

    [Test]
    public void TheChartIsSeenAsFarAsTheAirLetsAndDrawnUpsideDownForTheTexture()
    {
        float clear = CrewChartFeed.SeeMetres(false, 0.5f, 10f);
        Assert.That(CrewChartFeed.SeeMetres(true, 0.5f, 10f), Is.EqualTo(Mathf.Min(clear, 10f)));
        Assert.That(CrewChartFeed.Slower(null, AskBoat.Ship), Is.EqualTo(AskBoat.Ship));
        Assert.That(CrewChartFeed.KindOf(new BoatDesign { levels = true }), Is.EqualTo(AskBoat.Ship));
        Assert.That(CrewChartFeed.KindOf(new BoatDesign { awash = true }), Is.EqualTo(AskBoat.Raft));
        var kept = new byte[6];
        Assert.That(ChartSheetPlan.Flipped(new byte[] { 1, 2, 3, 4, 5, 6 }, 1, 2, kept), Is.SameAs(kept).And.EqualTo(new byte[] { 4, 5, 6, 1, 2, 3 }));
        Assert.That(ChartSheetPlan.Daylight(false, 0f), Is.EqualTo(1f));
        Assert.That(ChartSheetPlan.Daylight(true, 12f), Is.EqualTo(1f));
        Assert.That(ChartSheetPlan.Daylight(true, 0f), Is.EqualTo(0.18f));
        Assert.That(OpenSheet.InSight(new Vector3(8f, 0f, 9f), Vector3.zero, Vector3.forward), Is.True);
        Assert.That(OpenSheet.InSight(new Vector3(0f, 0f, -9f), Vector3.zero, Vector3.forward), Is.False);
        Assert.That(OpenSheet.InSight(new Vector3(0f, 0f, -1f), Vector3.zero, Vector3.forward), Is.True);
        Assert.That(OpenSheet.InSight(new Vector3(0f, 0f, 60f), Vector3.zero, Vector3.forward), Is.False);
        Assert.That(ChartSheetPlan.LookedAt(new Vector3(0f, 0f, 1f), Vector3.zero, Vector3.forward, 2f, 0.45f), Is.True);
        Assert.That(ChartSheetPlan.LookedAt(new Vector3(0f, 0f, -1f), Vector3.zero, Vector3.forward, 2f, 0.45f), Is.False);
        Assert.That(ChartSheetPlan.Eased(0.9f, 1f, 2f), Is.EqualTo(1f));
    }

    [Test]
    public void ALandingIsAStepAshoreFromABoat()
    {
        var feed = new CrewChartFeed();
        Assert.That(CrewChartFeed.Ashore(false, false, 1f, 0f), Is.True);
        Assert.That(CrewChartFeed.Ashore(false, false, 0.2f, 0f), Is.False);
        Assert.That(CrewChartFeed.Ashore(true, false, 1f, 0f), Is.False);
        Assert.That(feed.Landed(7), Is.False, "a player never seen has not landed");
        feed.Was(7, false);
        Assert.That(feed.Landed(7), Is.True);
        feed.Was(7, true);
        Assert.That(feed.Landed(7), Is.False);
        Assert.That(CrewChartFeed.LooksFrom(0.1f, 0f), Is.EqualTo(0.5f));
    }

    [Test]
    public void AStormsArrivalIsWrittenUp()
    {
        var log = new StormArrivalLog();
        Assert.That(log.Frame(10f, 100.0, true, false, false, false), Is.False);
        Assert.That(log.Frame(20f, 200.0, true, true, true, true), Is.True);
        Assert.That(log.Arrived, Is.EqualTo(200.0));
        log.Long(StormArrivalLog.LongFrame(100.0, 20f, true, "a b", "{x}"));
        var sb = new StringBuilder();
        log.Report(sb, 0.0, 600.0);
        var said = sb.ToString();
        StringAssert.Contains("cirrus: from 100 s, 1.7 min before the storm", said);
        StringAssert.Contains("frames 2, over 16.6 ms 1; the slowest 20.0 ms at 200 s", said);
        StringAssert.Contains(" 100.0:20.0gca,b{x}", said);
        Assert.That(StormArrivalLog.Goes(log.Arrived, 250.0, 60.0), Is.True);
        Assert.That(StormArrivalLog.Goes(log.Arrived, 260.0, 60.0), Is.False);
    }

    [Test]
    public void TheCrewWasLastOnTheBoatTheyStandOnElseTheOneNearestTheTracksEnd()
    {
        var afloat = new[] { ("Raft", new Vector2(0f, 0f)), ("Ship", new Vector2(900f, 0f)) };
        Assert.AreEqual("Raft", CrewChartFeed.LastOn("Raft", new Vector2(800f, 0f), afloat));
        Assert.AreEqual("Ship", CrewChartFeed.LastOn(null, new Vector2(800f, 0f), afloat));
        Assert.IsNull(CrewChartFeed.LastOn(null, Vector2.zero, System.Array.Empty<(string, Vector2)>()));
        Assert.IsTrue(CrewChartFeed.Holds(true, true), "my own sheet shows my own way");
        Assert.IsFalse(CrewChartFeed.Holds(false, true), "a mate's sheet shows theirs");
        Assert.IsTrue(CrewChartFeed.Holds(false, false), "a sheet on its lectern shows its reader's");
    }

    [Test]
    public void AnIslandWhoseSquareDoesNotReachThereHasNoLandAHurriedCrewMustSee([Values(1, 2, 3, 4)] int seed)
    {
        var world = new IslandWorld();
        var near = new System.Collections.Generic.List<IslandPlan>();
        for (int k = 0; k < 9; k++)
        {
            var around = new System.Collections.Generic.List<IslandPlan>();
            world.Near(seed, new Vector2((k % 3 - 1) * 9000f, (k / 3 - 1) * 9000f), 4000f, around);
            foreach (var p in around) if (!near.Contains(p)) near.Add(p);
        }
        Assert.Greater(near.Count, 3);
        int asked = 0;
        foreach (var plan in near)
            for (int b = 0; b < 360; b += 2)
                foreach (float past in new[] { 1.0001f, 1.02f, 1.1f, 1.3f, 1.7f, 2.5f })
                {
                    var way = new Vector2(Mathf.Sin(b * Mathf.Deg2Rad), Mathf.Cos(b * Mathf.Deg2Rad));
                    var at = plan.centre + way * (plan.half * past / Mathf.Max(Mathf.Abs(way.x), Mathf.Abs(way.y)));
                    Assert.IsFalse(plan.Covers(at));
                    Assert.LessOrEqual(plan.Height(at), Hurry.Shallow, $"{plan.kind} at {plan.centre}, {past} of its half out at {b}");
                    asked++;
                }
        TestContext.Out?.WriteLine($"{near.Count} islands, {asked} places");
    }

    [Test]
    public void WhatWasSpentBeforeTheFirstPictureIsNotLaidOnIt()
    {
        const string Waking = "PlayerWatchTests.Waking";
        var phases = new FramePhases();
        Cost.CountThisThread();
        using (Cost.Of(Waking)) System.Threading.Thread.Sleep(20);
        phases.FrameStarts(1000, 1000);
        StringAssert.Contains(Waking, phases.BeforeTheFirst);
        phases.FrameStarts(1500, 1000);
        Assert.AreEqual(500.0, phases.Ms, 1e-6);
        StringAssert.DoesNotContain(Waking, phases.Dearest);
    }
}
