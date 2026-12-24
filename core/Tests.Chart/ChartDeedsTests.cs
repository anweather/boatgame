using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The chart's deeds side by side (H10, H12, Chart/CLAUDE.md): landing charts the sides round the landing, standing at the top the whole island, walking below it only the sides round the walker; a side keeps the best it was ever charted, so the same deeds in any order give the same chart; from aloft within reach or from close by an island is charted aloft and grows what is known, from the deck far off only glimpsed; the track runs on past the world's seam as one sea; a redraw eases from the old span to the new over its seconds and nothing moves between deeds; the cord's day's sail is the slowest boat's fair-weather pace for one of the world's days; a settlement is kept as first visited, its name, whatever its letters, saved and read back, and one visited by no name is called by ChartNames.
public class ChartDeedsTests
{
    const int Seed = 1;

    [SetUp]
    public void Squares() => MadeIslands.Stop();

    static IslandPlan Forest() => IslandPlan.Forest(Seed);

    static Vector2 SouthShore(IslandPlan plan) => plan.centre + Vector2.down * plan.radius;

    [Test]
    public void LandingChartsTheSidesRoundTheLandingAndNotTheFarSide()
    {
        var chart = new Chart(Seed);
        var forest = Forest();
        chart.Landed(SouthShore(forest));
        var island = chart.islands[Chart.KeyOf(forest.centre)];
        Assert.AreEqual(Charted.Landed, island.sides[Chart.SideOf(Vector2.down)]);
        Assert.AreEqual(Charted.Unseen, island.sides[Chart.SideOf(Vector2.up)], "the far side is not charted by a landing");
        Assert.IsFalse(island.named, "landing names nothing");
    }

    [Test]
    public void StandingAtTheTopChartsTheWholeIslandAndWalkingBelowItOnlyTheSidesRound()
    {
        var forest = Forest();
        var low = new Chart(Seed);
        low.Walked(SouthShore(forest), 0f);
        var walked = low.islands[Chart.KeyOf(forest.centre)];
        Assert.AreEqual(Charted.Walked, walked.sides[Chart.SideOf(Vector2.down)]);
        Assert.AreEqual(Charted.Unseen, walked.sides[Chart.SideOf(Vector2.up)]);
        var top = new Chart(Seed);
        top.Walked(forest.centre, forest.peak);
        var summit = top.islands[Chart.KeyOf(forest.centre)];
        Assert.IsTrue(summit.sides.All(s => s == Charted.Walked), "the whole island from its top");
        Assert.IsFalse(summit.named, "walking names nothing");
    }

    [Test]
    public void ASideKeepsTheBestItWasEverChartedInAnyOrder()
    {
        var forest = Forest();
        var far = forest.centre + new Vector2(0f, -5000f);
        var landedFirst = new Chart(Seed);
        landedFirst.Landed(SouthShore(forest));
        landedFirst.Look(far, landedFirst.settings.deckEye, 60000f);
        var glimpsedFirst = new Chart(Seed);
        glimpsedFirst.Look(far, glimpsedFirst.settings.deckEye, 60000f);
        glimpsedFirst.Landed(SouthShore(forest));
        var a = landedFirst.islands[Chart.KeyOf(forest.centre)];
        var b = glimpsedFirst.islands[Chart.KeyOf(forest.centre)];
        Assert.AreEqual(Charted.Landed, a.sides[Chart.SideOf(Vector2.down)], "a glimpse after a landing takes nothing away");
        Assert.AreEqual(a.sides, b.sides);
    }

    [Test]
    public void FromAloftOrCloseByAnIslandIsChartedAloftAndGrowsWhatIsKnown()
    {
        var forest = Forest();
        var s = ChartSettings.Default;
        var deck = new Chart(Seed);
        deck.Look(forest.centre + new Vector2(0f, -5000f), s.deckEye, 60000f);
        Assert.AreEqual(Charted.Glimpsed, deck.islands[Chart.KeyOf(forest.centre)].Best);
        var nest = new Chart(Seed);
        nest.Look(forest.centre + new Vector2(0f, -5000f), s.aloftFrom, 60000f);
        var aloft = nest.islands[Chart.KeyOf(forest.centre)];
        Assert.AreEqual(Charted.Aloft, aloft.Best, "the crow's nest within its reach");
        nest.Known(out var box);
        Assert.GreaterOrEqual(box.yMax, aloft.y + aloft.half - 1f, "what is charted aloft is known");
        var close = new Chart(Seed);
        float width = close.WidthOf(forest);
        close.Look(forest.centre + new Vector2(0f, -(width * 0.5f + s.closeMetres * 0.5f)), s.deckEye, 60000f);
        Assert.AreEqual(Charted.Aloft, close.islands[Chart.KeyOf(forest.centre)].Best, "close by from the deck");
    }

    [Test]
    public void TheTrackRunsOnPastTheWorldsSeamAsOneSea()
    {
        var chart = new Chart(Seed);
        float y = World.HomeCentre.y + 20000f;
        for (float x = World.East - 3000f; x <= World.East + 3000f; x += 100f) chart.Sailed(new Vector2(World.Wrap(x), y));
        Assert.Greater(chart.tracks[0].Points, 10);
        for (int k = 1; k < chart.tracks[0].Points; k++)
            Assert.Less(Mathf.Abs(chart.tracks[0].legs[0][k].x - chart.tracks[0].legs[0][k - 1].x), chart.settings.trackEvery * 2f, $"point {k} follows the last");
        Assert.Greater(chart.tracks[0].End.x, World.East, "kept past the seam, not back at the west");
        chart.Known(out var box);
        Assert.Less(box.xMax - box.xMin, 10000f, "the sea sailed over is one stretch");
        Assert.IsFalse(chart.round);
    }

    [Test]
    public void ARedrawEasesFromTheOldSpanToTheNewAndNothingMovesBetweenDeeds()
    {
        var chart = new Chart(Seed);
        var redraws = new List<ChartRedraw>();
        chart.Redrawn += redraws.Add;
        var at = World.HomeCentre;
        for (int k = 0; k < 2000 && redraws.Count == 0; k++)
        {
            at += new Vector2(100f, 0f);
            chart.Sailed(at);
        }
        Assert.That(redraws.Count, Is.GreaterThan(0));
        var r = redraws[^1];
        var s = chart.settings;
        chart.span.Drawn(s, out float start, out _, out _);
        Assert.AreEqual(redraws[0].from, start, start * 1e-4f, "drawn at the old span the moment it is redrawn");
        Assert.IsTrue(chart.span.Easing(s));
        chart.Advance(s.easeSeconds * 0.5f);
        chart.span.Drawn(s, out float middle, out _, out _);
        Assert.Greater(middle, redraws[0].from);
        Assert.Less(middle, r.to);
        int step = chart.span.step;
        float cx = chart.span.centreX;
        chart.Advance(s.easeSeconds);
        chart.span.Drawn(s, out float end, out _, out _);
        Assert.AreEqual(r.to, end, r.to * 1e-4f);
        Assert.IsFalse(chart.span.Easing(s));
        chart.Advance(600f);
        Assert.AreEqual(step, chart.span.step, "never between deeds");
        Assert.AreEqual(cx, chart.span.centreX);
        Assert.AreEqual(redraws.Count, chart.span.redraws);
    }

    [Test]
    public void TheDaysSailIsTheSlowestBoatsFairWeatherPaceForOneOfTheWorldsDays()
    {
        var chart = new Chart(Seed);
        Assert.AreEqual(AskBoat.Raft, chart.slowest, "a raft until told");
        Assert.AreEqual(2040f, chart.DaySail, 1f);
        chart.Fleet(AskBoat.Canoe);
        Assert.AreEqual(3120f, chart.DaySail, 1f);
        chart.Fleet(AskBoat.Ship);
        Assert.AreEqual(5760f, chart.DaySail, 1f);
        Assert.AreEqual(GameDay.Seconds, chart.settings.pace.DaySeconds, 1e-9);
    }

    [Test]
    public void ASettlementIsKeptAsFirstVisitedWithItsNameWhateverItsLetters()
    {
        var chart = new Chart(Seed);
        var home = IslandPlan.Home(Seed);
        var village = new Vector2Int(Mathf.RoundToInt(home.village.x), Mathf.RoundToInt(home.village.y));
        const string name = "Mā'ui's Reach & Bay, 2 #";
        chart.Visited(new ChartPlace { key = 5, x = village.x, y = village.y, name = name });
        chart.Visited(new ChartPlace { key = 5, x = village.x + 300, y = village.y, name = "Other" });
        chart.Visited(new ChartPlace { key = 6, x = village.x, y = village.y + 40, city = true });
        Assert.AreEqual(name, chart.NameOf(chart.visited[5]));
        Assert.AreEqual(village.x, chart.visited[5].x, "the first visit kept");
        Assert.AreEqual(ChartNames.Of(Seed, 6), chart.NameOf(chart.visited[6]), "visited by no name: the world's own");
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(ChartSaved.Write(chart), Seed, null, out var back));
        Assert.AreEqual(name, back.NameOf(back.visited[5]));
        Assert.IsTrue(back.visited[6].city);
        Assert.AreEqual(ChartNames.Of(Seed, 6), back.NameOf(back.visited[6]));
        Assert.AreEqual(ChartSaved.Write(chart), ChartSaved.Write(back));
        var written = new System.Text.StringBuilder("left over from before");
        char[] room = null;
        ChartSaved.Into(chart, written);
        Assert.AreEqual(ChartSaved.Write(chart), written.ToString(), "written into a kept builder, the same text");
        Assert.IsTrue(ChartSaved.Same(written, ChartSaved.Write(back), ref room));
        chart.Visited(new ChartPlace { key = 7, x = village.x, y = village.y + 90 });
        ChartSaved.Into(chart, written);
        Assert.IsFalse(ChartSaved.Same(written, ChartSaved.Write(back), ref room), "a new place is a new text");
    }

    [Test]
    public void ANewShoreLandedOnIsWorthKeepingAtOnceAndAKnownOneIsNot()
    {
        var forest = IslandPlan.Forest(Seed);
        var chart = new Chart(Seed);
        int asked = KeepSoon.Asked;
        chart.Landed(SouthShore(forest));
        Assert.AreEqual(asked + 1, KeepSoon.Asked);
        chart.Landed(SouthShore(forest));
        Assert.AreEqual(asked + 1, KeepSoon.Asked);
    }
}
