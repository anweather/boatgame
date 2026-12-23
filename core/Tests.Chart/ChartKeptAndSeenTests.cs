// The crew's chart where no other test looks (H10, H12): how far an eye sees by its height, the sea charted only where the world has sea, every side of an unlocked island, a name that is nothing, what is learned on foot fitting the sheet at once, names as a seafaring people says them, and a chart saved again and again as it grows, its crew's boat with it.
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class ChartKeptAndSeenTests
{
    const int Seed = 1;

    [SetUp]
    public void Squares() => MadeIslands.Stop();

    [Test]
    public void AnIslandUnderTheHorizonFromTheDeckIsSeenFromTheMasthead()
    {
        var forest = IslandPlan.Forest(Seed);
        long key = Chart.KeyOf(forest.centre);
        var chart = new Chart(Seed);
        float Horizon(float height) => Mathf.Sqrt(2f * chart.settings.curveRadius * height);
        float between = chart.WidthOf(forest) * 0.5f + Horizon(chart.TopOf(forest)) + 0.5f * (Horizon(2.5f) + Horizon(30f));
        var eye = forest.centre + new Vector2(0f, -between);
        chart.Look(eye, 2.5f, 200000f);
        Assert.IsFalse(chart.islands.ContainsKey(key), "from the deck");
        chart.Look(eye, 30f, 200000f);
        Assert.IsTrue(chart.islands.ContainsKey(key), "from aloft");
    }

    [Test]
    public void AnEyeSeesNoFartherThanTheAirIsClear()
    {
        var forest = IslandPlan.Forest(Seed);
        var chart = new Chart(Seed);
        chart.Look(forest.centre + new Vector2(0f, -5000f), 2.5f, 1000f);
        Assert.IsFalse(chart.islands.ContainsKey(Chart.KeyOf(forest.centre)), "a kilometre's sight in fog");
    }

    [Test]
    public void TheSeaIsChartedOnlyRoundTheBoatAndNotPastTheWorldsEnd()
    {
        var chart = new Chart(Seed);
        var at = new Vector2(World.HomeCentre.x, World.South + 50f);
        chart.Sailed(at);
        float cell = chart.settings.seaCell;
        Assert.IsNotEmpty(chart.sea);
        foreach (var k in chart.sea)
        {
            var c = Chart.CellOf(k);
            Assert.GreaterOrEqual((c.y + 1) * cell, World.South);
            Assert.LessOrEqual(new Vector2((c.x + 0.5f) * cell - at.x, (c.y + 0.5f) * cell - at.y).magnitude, 600f);
        }
    }

    [Test]
    public void OpenSeaSailedOverIsARoundOfTwelveHundredMetres()
    {
        var chart = new Chart(Seed);
        chart.Sailed(World.HomeCentre + new Vector2(0f, 30000f));
        Assert.AreEqual(Mathf.PI * 36f, chart.sea.Count, 8f, "in cells of a hundred metres");
    }

    [Test]
    public void AnUnlockedChartHasEverySideOfEveryIsland()
    {
        var whole = Chart.Whole(Seed);
        Assert.IsTrue(whole.islands.Values.All(i => i.sides.All(s => s == Charted.Walked)));
        whole.Known(out var box);
        Assert.AreEqual(World.HomeCentre.x, box.CentreX, 4000f, "home in its middle");
        Assert.IsFalse(whole.NameLearned(IslandPlan.Home(Seed).centre, "Elsewhere"), "nothing more to learn");
    }

    [Test]
    public void AnEmptyNameNamesNothing()
    {
        var chart = new Chart(Seed);
        Assert.IsFalse(chart.NameLearned(IslandPlan.Home(Seed).centre, ""));
        Assert.IsFalse(chart.NameLearned(IslandPlan.Home(Seed).centre, null));
        Assert.IsEmpty(chart.learned);
    }

    static void Fits(Chart chart, string after)
    {
        Assert.IsTrue(chart.Known(out var box));
        Assert.IsTrue(ChartSpan.Holds(box, chart.span.Width(chart.settings), chart.span.centreX, chart.span.centreY, chart.settings), after);
    }

    [Test]
    public void WhatIsFoundOnFootFitsTheSheetAtOnce()
    {
        var home = IslandPlan.Home(Seed);
        var forest = IslandPlan.Forest(Seed);
        var chart = new Chart(Seed);
        chart.Walked(home.village, 0f);
        Fits(chart, "a first walk");
        chart.Walked(forest.centre, 0f);
        Fits(chart, "a walk on another island");
        chart.Visited(new ChartPlace { key = 9, x = (int)forest.centre.x + 60000, y = (int)forest.centre.y });
        Fits(chart, "a settlement visited far off");
        chart.Landed(IslandPlan.Wreck(Seed).centre);
        Fits(chart, "a landing");
    }

    [Test]
    public void ARedrawnSheetLeavesItsRoomTheWayTheCrewIsSailing()
    {
        foreach (float way in new[] { -1f, 1f })
        {
            var chart = new Chart(Seed);
            var at = World.HomeCentre + new Vector2(0f, 30000f);
            int redraws = 0;
            chart.Redrawn += _ => redraws++;
            chart.Sailed(at);
            for (int k = 1; k < 4000 && redraws < 3; k++) chart.Sailed(at + new Vector2(way * k * 100f, 0f));
            Assert.AreEqual(3, redraws);
            chart.Known(out var box);
            Assert.Greater((chart.span.centreX - box.CentreX) * way, 0f, way > 0f ? "sailing east, more room east" : "sailing west, more room west");
        }
    }

    static int Syllables(string name)
    {
        int n = 0;
        bool was = false;
        foreach (char c in name.ToLowerInvariant())
        {
            bool vowel = "aeiou".IndexOf(c) >= 0;
            if (vowel && !was) n++;
            was = vowel;
        }
        return n;
    }

    [Test]
    public void APlacesNameHasTwoOrThreeSyllablesAndNowAndThenBeginsWithAVowel()
    {
        var names = Enumerable.Range(0, 400).Select(k => ChartNames.Of(Seed, k * 7919L)).ToList();
        Assert.IsTrue(names.All(n => Syllables(n) == 2 || Syllables(n) == 3), string.Join(" ", names.Where(n => Syllables(n) != 2 && Syllables(n) != 3)));
        Assert.That(names.Count(n => Syllables(n) == 3), Is.InRange(120, 280));
        Assert.That(names.Count(n => "AEIOU".IndexOf(n[0]) >= 0), Is.InRange(40, 130));
    }

    [Test]
    public void AChartThatGrowsIsStillComparedWithTheOneSavedBefore()
    {
        var chart = new Chart(Seed);
        var at = World.HomeCentre + new Vector2(0f, 30000f);
        chart.Sailed(at);
        var text = new StringBuilder();
        char[] room = null;
        ChartSaved.Into(chart, text);
        string first = text.ToString();
        Assert.IsTrue(ChartSaved.Same(text, first, ref room));
        Assert.IsFalse(ChartSaved.Same(text, null, ref room));
        Assert.IsFalse(ChartSaved.Same(text, first.Substring(1), ref room));
        for (int k = 1; k < 400; k++) chart.Sailed(at + new Vector2(k * 400f, 0f));
        ChartSaved.Into(chart, text);
        Assert.Greater(text.Length, room.Length, "a longer text than there was room for");
        Assert.IsTrue(ChartSaved.Same(text, text.ToString(), ref room));
        Assert.IsFalse(ChartSaved.Same(text, first, ref room));
    }

    [Test]
    public void ALoadedChartKeepsItsCrewsBoatAndWhereItWasAndANewerOneIsRefused()
    {
        var chart = new Chart(Seed);
        chart.Fleet(AskBoat.Ship);
        chart.Sailed(World.HomeCentre + new Vector2(5000f, 30000f));
        ChartSaved.Parse(ChartSaved.Write(chart), Seed, null, out var back);
        Assert.AreEqual(AskBoat.Ship, back.slowest);
        Assert.AreEqual(chart.crewX, back.crewX);
        Assert.AreEqual(chart.DaySail, back.span.daySail);
        Assert.AreEqual(ChartSaved.Read.Newer, ChartSaved.Parse("chart 3\n", Seed, null, out _), "one version past ours");
    }

    [Test]
    public void ASideWalkedThatWasOnlyLandedOnIsAChangeToSave()
    {
        var forest = IslandPlan.Forest(Seed);
        var chart = new Chart(Seed);
        chart.Landed(forest.centre + Vector2.down * forest.radius);
        var text = new StringBuilder();
        char[] room = null;
        ChartSaved.Into(chart, text);
        string before = text.ToString();
        var island = chart.islands[Chart.KeyOf(forest.centre)];
        island.sides[Chart.SideOf(Vector2.down)] = Charted.Walked;
        ChartSaved.Into(chart, text);
        Assert.AreEqual(before.Length, text.Length, "one figure changed, as long as before");
        Assert.IsFalse(ChartSaved.Same(text, before, ref room));
    }

    [Test]
    public void FromTwelveMetresUpAnIslandFiveKilometresOffIsChartedAsFromAloftAndFromEightNot()
    {
        var forest = IslandPlan.Forest(Seed);
        Charted From(float height)
        {
            var chart = new Chart(Seed);
            chart.Look(forest.centre + new Vector2(0f, -5000f), height, 60000f);
            return chart.islands[Chart.KeyOf(forest.centre)].Best;
        }
        Assert.AreEqual(Charted.Aloft, From(12f));
        Assert.AreEqual(Charted.Glimpsed, From(8f));
    }

    [Test]
    public void ANameHeardFiveHundredMetresOffAShoreIsThatIslandsAndAtSevenHundredNobodys()
    {
        var forest = IslandPlan.Forest(Seed);
        var chart = new Chart(Seed);
        var shore = forest.centre + Vector2.down * (chart.WidthOf(forest) * 0.5f);
        Assert.IsFalse(chart.NameLearned(shore + Vector2.down * 700f, "Taveka"));
        Assert.IsTrue(chart.NameLearned(shore + Vector2.down * 500f, "Taveka"));
        Assert.AreEqual("Taveka", chart.learned[Chart.KeyOf(forest.centre)]);
    }

    [Test]
    public void ARedrawnSheetSlidesFromWhereItsMiddleWas()
    {
        var chart = new Chart(Seed);
        var at = World.HomeCentre + new Vector2(0f, 30000f);
        chart.Sailed(at);
        bool redrawn = false;
        chart.Redrawn += _ => redrawn = true;
        float x = 0f, y = 0f;
        for (int k = 1; k < 4000 && !redrawn; k++)
        {
            (x, y) = (chart.span.centreX, chart.span.centreY);
            chart.Sailed(at + new Vector2(k * 100f, k * 100f));
        }
        Assert.IsTrue(redrawn);
        chart.span.Drawn(chart.settings, out _, out float drawnX, out float drawnY);
        Assert.AreEqual(x, drawnX, 0.5f);
        Assert.AreEqual(y, drawnY, 0.5f);
        Assert.AreNotEqual(y, chart.span.centreY);
    }
}
