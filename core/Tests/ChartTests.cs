// The crew's chart (H10): what is found and how well, the span that fits what is known and is redrawn smaller by whole steps, the same chart from the same voyage on any machine and in any order of eyes, the saved chart read back as it was, and the whole chart unlocked.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChartTests
{
    const int Seed = 1;
    const string Golden = "D61C1475F19B529D";

    [SetUp]
    public void Squares() => MadeIslands.Stop();

    static Chart Voyage(List<(int step, int redraws, bool holds)> steps = null, int hops = 3)
    {
        var chart = new Chart(Seed);
        var wreck = IslandPlan.Wreck(Seed);
        var home = IslandPlan.Home(Seed);
        void Note()
        {
            chart.Known(out var box);
            steps?.Add((chart.span.step, chart.span.redraws, ChartSpan.Holds(box, chart.span.Width(chart.settings), chart.span.centreX, chart.span.centreY, chart.settings)));
        }
        chart.Walked(wreck.centre, wreck.peak);
        chart.Look(wreck.centre, wreck.peak + 1.7f, 60000f);
        Note();
        var at = wreck.centre;
        void SailTo(Vector2 to)
        {
            var off = to - at;
            int n = Mathf.CeilToInt(off.magnitude / 25f);
            for (int k = 1; k <= n; k++)
            {
                var p = at + off * (k / (float)n);
                chart.Sailed(p);
                if (k % 4 == 0) chart.Look(p, chart.settings.deckEye, 60000f);
                Note();
            }
            at = to;
        }
        SailTo(home.DockHead);
        chart.Landed(home.DockHead);
        chart.Visited(new ChartPlace { key = 1, x = Mathf.RoundToInt(home.village.x), y = Mathf.RoundToInt(home.village.y) });
        chart.Walked(home.village, home.Height(home.village));
        Note();
        var found = new List<IslandPlan>();
        var been = new HashSet<long> { Chart.KeyOf(home.centre), Chart.KeyOf(wreck.centre) };
        for (int hop = 0; hop < hops; hop++)
        {
            IslandPlan.Near(Seed, at, 15000f, found);
            var next = found.Where(p => !been.Contains(Chart.KeyOf(p.centre)) && p.radius > 0f).OrderBy(p => (p.centre - at).magnitude).First();
            been.Add(Chart.KeyOf(next.centre));
            var shore = next.centre + (at - next.centre).normalized * next.radius;
            SailTo(shore);
            chart.Landed(shore);
            chart.Walked(next.centre, next.peak);
            chart.Look(next.centre, next.peak + 1.7f, 60000f);
            Note();
            at = shore;
        }
        chart.span.Settle();
        return chart;
    }

    static string Hash(string text)
    {
        ulong h = 14695981039346656037ul;
        foreach (char c in text)
        {
            h ^= c;
            h *= 1099511628211ul;
        }
        return h.ToString("X16");
    }

    [Test]
    public void TheFirstSpanIsTheWreckAndHomeFillingTheCloth()
    {
        var chart = new Chart(Seed);
        var wreck = IslandPlan.Wreck(Seed);
        chart.Walked(wreck.centre, wreck.peak);
        chart.Look(wreck.centre, wreck.peak + 1.7f, 60000f);
        var home = chart.islands[Chart.KeyOf(IslandPlan.Home(Seed).centre)];
        Assert.AreEqual(Charted.Aloft, home.Best, "home, 650 m off, is seen close");
        Assert.IsFalse(home.named, "home's name is not known before landing");
        Assert.LessOrEqual(chart.span.Width(chart.settings), 3000f);
        Assert.LessOrEqual(chart.span.step, 2);
        var s = chart.settings;
        float width = chart.span.Width(s), smaller = width / s.stepScale;
        chart.Known(out var box);
        Assert.IsTrue(chart.span.step == 0 || box.xMax - box.xMin + 2f * s.margin * smaller > smaller || box.yMax - box.yMin + 2f * s.margin * smaller > smaller / s.aspect, "the smallest step that holds the cay, home and the sea seen");
        Assert.IsTrue(ChartSpan.Holds(new ChartBox { xMin = home.x - home.half, xMax = home.x + home.half, yMin = home.y - home.half, yMax = home.y + home.half }, width, chart.span.centreX, chart.span.centreY, s), "home is wholly on the cloth");
    }

    [Test]
    public void TheSpanIsRedrawnSmallerByWholeStepsAndNeverBack()
    {
        var steps = new List<(int step, int redraws, bool holds)>();
        var chart = Voyage(steps);
        for (int k = 1; k < steps.Count; k++)
        {
            Assert.GreaterOrEqual(steps[k].step, steps[k - 1].step, "never redrawn larger");
            if (steps[k].step != steps[k - 1].step) Assert.Greater(steps[k].redraws, steps[k - 1].redraws, "a new scale is a redraw");
            Assert.IsTrue(steps[k].holds, "what is known always fits the cloth with its margin");
        }
        Assert.Greater(chart.span.step, steps[0].step, "the voyage outgrew the first span");
        Assert.Less(chart.span.redraws, steps.Count / 10, "redrawn in steps, not creeping");
    }

    [Test]
    public void TheSpanSaysNothingOfTheWorldBeyondWhatIsKnown()
    {
        foreach (int hops in new[] { 0, 3 })
        {
            var chart = Voyage(null, hops);
            var s = chart.settings;
            chart.Known(out var box);
            float width = chart.span.Width(s);
            Assert.Less(width, World.Around * 0.5f);
            Assert.Less(width / s.aspect, World.NorthSouth);
            float smaller = width / s.stepScale;
            bool smallerHolds = box.xMax - box.xMin + 2f * s.margin * smaller <= smaller && box.yMax - box.yMin + 2f * s.margin * smaller <= smaller / s.aspect;
            if (chart.span.step > 0) Assert.IsFalse(smallerHolds, "a step smaller could not hold what is known: the span is set by what is known alone");
            Assert.IsFalse(chart.span.joined);
        }
    }

    [Test]
    public void TheSameVoyageGivesTheSameChartOnAnyMachine()
    {
        string a = ChartSaved.Write(Voyage());
        string b = ChartSaved.Write(Voyage());
        Assert.AreEqual(a, b);
        TestContext.Out?.WriteLine($"{a.Length} bytes, hash {Hash(a)}");
        Assert.AreEqual(Golden, Hash(a), "the chart's saved text differs from the one this voyage gave on the PC");
    }

    [Test]
    public void EveryEyeAboardAddsToTheSameChartInAnyOrder()
    {
        var home = IslandPlan.Home(Seed);
        var eyes = new List<(Vector2 at, float height)> { (home.DockHead, 2.5f), (home.DockHead + new Vector2(3f, 1f), 15f), (home.village, 3f), (home.DockHead + new Vector2(800f, 900f), 2.5f) };
        var one = new Chart(Seed);
        var two = new Chart(Seed);
        foreach (var e in eyes) one.Look(e.at, e.height, 60000f);
        foreach (var e in Enumerable.Reverse(eyes)) two.Look(e.at, e.height, 60000f);
        one.span.redraws = two.span.redraws = 0;
        Assert.AreEqual(Islands(one), Islands(two));
        Assert.IsTrue(one.sea.SetEquals(two.sea));
    }

    static string Islands(Chart chart) => string.Join(";", chart.islands.Values.Select(i => $"{i.key}:{string.Join("", i.sides.Select(s => (int)s))}"));

    [Test]
    public void ASavedChartLoadsAsItWas()
    {
        var chart = Voyage();
        string text = ChartSaved.Write(chart);
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(text, Seed, null, out var back));
        Assert.AreEqual(text, ChartSaved.Write(back));
        chart.Known(out var a);
        back.Known(out var b);
        Assert.AreEqual(a.xMin, b.xMin);
        Assert.AreEqual(a.yMax, b.yMax);
        Assert.AreEqual(chart.track.Count, back.track.Count);
        back.Sailed(new Vector2(back.track[^1].x, back.track[^1].y));
        Assert.AreEqual(chart.span.step, back.span.step, "the loaded chart keeps its span");
        Assert.AreEqual(ChartSaved.Read.Newer, ChartSaved.Parse("chart 99\n", Seed, null, out _));
        Assert.AreEqual(ChartSaved.Read.WillNotRead, ChartSaved.Parse("not a chart", Seed, null, out _));
        Assert.AreEqual(ChartSaved.Read.WillNotRead, ChartSaved.Parse("chart 1\nisle x\n", Seed, null, out _));
    }

    [Test]
    public void GlimpsedSidesAreOnlyTheSidesFacingTheEye()
    {
        var chart = new Chart(Seed);
        var forest = IslandPlan.Forest(Seed);
        var eye = forest.centre + new Vector2(0f, -5000f);
        chart.Look(eye, chart.settings.deckEye, 60000f);
        var island = chart.islands[Chart.KeyOf(forest.centre)];
        Assert.AreEqual(Charted.Glimpsed, island.Best);
        Assert.AreEqual(Charted.Glimpsed, island.sides[Chart.SideOf(Vector2.down)]);
        Assert.AreEqual(Charted.Unseen, island.sides[Chart.SideOf(Vector2.up)], "the far side is not seen");
        chart.Known(out var box);
        Assert.Less(box.yMax, forest.centre.y - forest.half, "a glimpse does not grow the span");
    }

    [Test]
    public void SailingRoundJoinsTheClothsEdges()
    {
        var chart = new Chart(Seed);
        float y = IslandPlan.Home(Seed).centre.y + 30000f;
        int before = -1;
        for (float x = 0f; x <= World.Around + 2000f; x += 400f)
        {
            chart.Sailed(new Vector2(World.Wrap(x), y));
            if (x < World.Around - 1000f) before = chart.span.joined ? 1 : 0;
        }
        Assert.AreEqual(0, before, "not joined until the crew has sailed round");
        Assert.IsTrue(chart.round);
        Assert.IsTrue(chart.span.joined);
        Assert.AreEqual(World.Around, chart.span.Width(chart.settings));
    }

    [Test]
    public void TheWholeChartUnlockedHasEveryIslandWalkedAndNamed()
    {
        var settings = new ChartSettings { wholeChartUnlocked = true };
        var chart = new Chart(Seed, settings);
        Chart unlocked = null;
        var shown = Chart.Shown(chart, ref unlocked);
        Assert.AreNotSame(chart, shown);
        Assert.Greater(shown.islands.Count, 400);
        Assert.IsTrue(shown.islands.Values.All(i => i.Best == Charted.Walked && i.named));
        Assert.IsTrue(shown.span.joined);
        shown.Known(out var box);
        Assert.AreEqual(World.Around, box.xMax - box.xMin, 4000f, "the whole chart is the world's width once round");
        Assert.AreSame(shown, Chart.Shown(chart, ref unlocked));
        settings.wholeChartUnlocked = false;
        Assert.AreSame(chart, Chart.Shown(chart, ref unlocked));
    }

    [Test]
    public void ThePictureIsDrawnAtTheClothsSize()
    {
        var chart = Voyage(null, 1);
        var picture = ChartDrawing.Draw(chart);
        Assert.AreEqual(chart.settings.look.width, picture.width);
        Assert.AreEqual(picture.width * picture.height * 3, picture.rgb.Length);
        Assert.AreEqual(chart.span.Width(chart.settings), picture.spanWidth, 1f);
        Assert.GreaterOrEqual(picture.cordHomes, 1);
    }

    [Test]
    public void NamesAreFixedByTheSeedAndThePlace()
    {
        Assert.AreEqual(ChartNames.Of(1, 12345), ChartNames.Of(1, 12345));
        var names = Enumerable.Range(0, 200).Select(k => ChartNames.Of(1, k * 7919L)).ToList();
        Assert.Greater(names.Distinct().Count(), 150);
        Assert.IsTrue(names.All(n => n.Length >= 2 && char.IsUpper(n[0])));
    }
}
