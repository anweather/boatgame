// The crew's chart (H10, H12): what is found and how well, the span that fits what is known and is redrawn, each redraw an event doubling it, the knotted cord a day's sail of the slowest boat a knot, small islands drawn larger and never overlapping, names written only once learned, the wide sheet, the same chart from the same voyage on any machine and in any order of eyes, the saved chart read back as it was, and the whole chart unlocked.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChartTests
{
    const int Seed = 1;
    const string Golden = "E9B2E87C862350F2";

    [Test]
    public void TheChangeNumberGoesUpWheneverTheTextWouldBeAnother()
    {
        var chart = new Chart(Seed);
        var home = IslandPlan.Home(Seed);
        var beside = new Chart(Seed);
        beside.Look(home.centre + new Vector2(9000f, 4000f), 30f, 60000f);
        beside.Sailed(home.centre + new Vector2(9000f, 4000f), "Other");
        string text = ChartSaved.Write(chart);
        int number = chart.Version, still = 0;
        for (int k = 0; k < 900; k++)
        {
            var at = home.DockHead + new Vector2(k / 3 * 17f, 260f * Mathf.Sin(k / 3 * 0.02f)) * (k < 600 ? 1f : 4f);
            switch (k % 12)
            {
                case 0: chart.Look(at, k % 5 == 0 ? 30f : 3f, 60000f); break;
                case 3: chart.Sailed(at, k % 24 == 3 ? "Raft" : ChartTrack.Unnamed, k % 7 == 0 ? AskBoat.Canoe : AskBoat.Raft); break;
                case 4: chart.Afoot(at, "one"); break;
                case 5: chart.Landed(k > 300 ? home.DockHead : at); break;
                case 6: chart.Walked(k > 500 ? home.village : at, k > 700 ? home.peak : 2f); break;
                case 7: if (k > 200) chart.Visited(new ChartPlace { key = 1 + k / 300, x = (int)home.village.x, y = (int)home.village.y }); break;
                case 8: if (k > 100) chart.NameLearned(home.centre, k > 400 ? "Aa" : "Bb"); break;
                case 9: if (k % 60 == 9) chart.SeenFrom(at, default); break;
                case 10: chart.Fleet(k % 200 > 100 ? AskBoat.Canoe : AskBoat.Raft); break;
                case 11: if (k == 599) chart.Join(beside); else if (k == 611) chart.GiveUnnamed("Raft", AskBoat.Raft); else chart.Advance(1f); break;
            }
            string now = ChartSaved.Write(chart);
            if (chart.Version == number)
            {
                still++;
                Assert.AreEqual(text, now, "step " + k);
            }
            (text, number) = (now, chart.Version);
        }
        Assert.Greater(still, 200, "and stands still while nothing changes");
    }

    [Test]
    public void AChartDrawnWhereAnotherWasIsTheSamePictureAndAsksForNoRoom()
    {
        var room = new ChartRoom();
        var small = Voyage(null, 0);
        var wide = Voyage();
        ChartDrawing.Draw(wide, room: room);
        Assert.AreEqual(ChartDrawing.Draw(small).rgb, ChartDrawing.Draw(small, room: room).rgb);
        Assert.AreEqual(ChartDrawing.Draw(wide).rgb, ChartDrawing.Draw(wide, room: room).rgb);
        long before = System.GC.GetTotalAllocatedBytes(true);
        ChartDrawing.Draw(wide, room: room);
        long asked = System.GC.GetTotalAllocatedBytes(true) - before;
        TestContext.Out?.WriteLine($"{asked / 1024} KB asked for");
        Assert.Less(asked, 6L << 20);
    }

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
        Assert.IsFalse(home.named, "home's name is not known before it is learned");
        Assert.LessOrEqual(chart.span.Width(chart.settings), 8000f);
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
            float twoSmaller = width / (s.stepScale * s.stepScale);
            bool twoSmallerHolds = box.xMax - box.xMin + 2f * s.margin * twoSmaller <= twoSmaller && box.yMax - box.yMin + 2f * s.margin * twoSmaller <= twoSmaller / s.aspect;
            if (chart.span.step > 1) Assert.IsFalse(twoSmallerHolds, "two halvings smaller could not hold what is known: the span is set by what is known alone, at most one doubling past the least");
            Assert.IsFalse(chart.span.joined);
        }
    }

    [Test]
    public void EachRedrawIsAnEventThatDoublesTheSheet()
    {
        var heard = new List<ChartRedraw>();
        var chart = new Chart(Seed);
        chart.Redrawn += heard.Add;
        var home = IslandPlan.Home(Seed);
        chart.Sailed(home.DockHead);
        int first = chart.span.step;
        var at = home.DockHead;
        for (int k = 1; k <= 1200; k++) chart.Sailed(at + new Vector2(k * 25f, k * 6f));
        Assert.Greater(heard.Count, 1);
        Assert.AreEqual(heard.Count, chart.span.redraws);
        Assert.AreEqual(first + heard.Count, chart.span.step, "one doubling a redraw");
        foreach (var r in heard)
        {
            Assert.AreEqual(2f * r.from, r.to, 0.01f, "each redraw doubles the distance the sheet covers");
            Assert.AreEqual(chart.DaySail, r.daySail);
        }
        Assert.Less(heard.Count, 1200 / 100, "redraws are rare");
    }

    [Test]
    public void TheCordIsKnottedADaysSailOfTheSlowestBoatApartAndTiedAgainAtARedraw()
    {
        var chart = Voyage(null, 1);
        var pace = AskPace.Default;
        Assert.AreEqual(pace.raftMetresASecond * GameDay.Minutes * 60f, chart.DaySail, 0.01f, "a raft's day: the world's own 20 minutes at the economy's fair-weather pace");
        var picture = ChartDrawing.Draw(chart);
        Assert.AreEqual(chart.DaySail, picture.knotMetres, 0.01f);
        Assert.AreEqual(Mathf.FloorToInt(picture.cordMetres / picture.knotMetres + 1e-4f), picture.cordKnots);
        Assert.Greater(picture.cordPixels, picture.width * 0.9f, "the cord runs along the sheet's edge");
        Assert.LessOrEqual(picture.cordPixels, picture.width);
        chart.Fleet(AskBoat.Canoe);
        Assert.AreEqual(pace.raftMetresASecond * GameDay.Minutes * 60f, ChartDrawing.Draw(chart).knotMetres, 0.01f, "the cord is not tied again between redraws");
        int redraws = chart.span.redraws;
        var at = new Vector2(chart.tracks[0].End.x, chart.tracks[0].End.y);
        for (int k = 1; chart.span.redraws == redraws && k < 4000; k++) chart.Sailed(at + new Vector2(k * 25f, 0f));
        Assert.AreEqual(pace.canoeMetresASecond * GameDay.Minutes * 60f, ChartDrawing.Draw(chart).knotMetres, 0.01f, "the next redraw ties the cord by the canoe's day");
        var whole = Chart.Whole(Seed);
        var all = ChartDrawing.Draw(whole);
        Assert.Less(all.cordMetres, World.Around, "the cord never tells the world's whole size");
    }

    [Test]
    public void SmallIslandsAreDrawnAtLeastTheLeastSizeAndNeverOverlap()
    {
        var chart = Voyage(null, 3);
        var look = chart.settings.look;
        foreach (var c in new[] { chart, Chart.Whole(Seed) })
        {
            var picture = ChartDrawing.Draw(c);
            float mpp = picture.metresAPixel, least = look.leastIslandShare * picture.width * mpp, gap = look.islandGapShare * picture.width * mpp;
            var grown = ChartIslands.Growth(c, mpp, picture.width);
            var all = c.islands.Values.ToList();
            int roomy = 0;
            for (int a = 0; a < all.Count; a++)
            {
                float g = grown[all[a].key];
                Assert.GreaterOrEqual(g, 1f, "never drawn smaller than true");
                bool crowded = false;
                for (int b = 0; b < all.Count; b++)
                {
                    if (a == b) continue;
                    float apart = new Vector2(all[a].x - all[b].x, all[a].y - all[b].y).magnitude;
                    if (apart < all[a].half * grown[all[a].key] + all[b].half * grown[all[b].key] + gap - 0.01f && (grown[all[a].key] > 1f || grown[all[b].key] > 1f))
                        Assert.Fail($"{all[a].key} and {all[b].key} drawn overlapping");
                    float need = all[a].half * (Mathf.Max(1f, least / Mathf.Max(all[a].width, 1f)) - 1f);
                    if ((apart - all[a].half - all[b].half - gap) * 0.5f < need + 0.01f) crowded = true;
                }
                if (crowded) continue;
                roomy++;
                Assert.GreaterOrEqual(all[a].width * g, least - 0.01f, "an island with room is never under the least size");
            }
            Assert.Greater(roomy, 0);
        }
    }

    [Test]
    public void ANameIsWrittenOnlyOnceLearned()
    {
        var chart = Voyage(null, 2);
        var home = IslandPlan.Home(Seed);
        var wreck = IslandPlan.Wreck(Seed);
        Assert.IsFalse(chart.islands[Chart.KeyOf(wreck.centre)].named, "landed on and walked, but nobody said its name");
        Assert.IsTrue(chart.islands[Chart.KeyOf(home.centre)].named, "its settlement visited");
        var glimpsed = chart.islands.Values.First(i => i.Best == Charted.Glimpsed);
        Assert.IsFalse(glimpsed.named, "seen from afar: nameless");
        chart.Known(out var before);
        Assert.IsTrue(chart.NameLearned(glimpsed.Centre, "Bay of Quiet"));
        Assert.IsTrue(glimpsed.named);
        Assert.AreEqual("Bay of Quiet", chart.NameOf(glimpsed));
        chart.Known(out var after);
        Assert.AreEqual(before.xMax, after.xMax, "a name heard does not grow the span");
        var unseen = Unseen(chart);
        Assert.IsTrue(chart.NameLearned(unseen.centre, "Far Rock"));
        Assert.IsFalse(chart.islands.ContainsKey(Chart.KeyOf(unseen.centre)), "a name heard of an island not yet seen draws nothing");
        chart.Look(unseen.centre + new Vector2(0f, -400f), chart.settings.deckEye, 60000f);
        Assert.IsTrue(chart.islands[Chart.KeyOf(unseen.centre)].named, "written once the island is seen");
        Assert.IsFalse(chart.NameLearned(new Vector2(glimpsed.x, World.North - 10f), "Nowhere"), "a name for open sea names nothing");
        var other = new Chart(Seed);
        other.NameLearned(home.centre, "Zed");
        other.NameLearned(home.centre, "Ana");
        var third = new Chart(Seed);
        third.NameLearned(home.centre, "Ana");
        third.NameLearned(home.centre, "Zed");
        Assert.AreEqual(other.learned[Chart.KeyOf(home.centre)], third.learned[Chart.KeyOf(home.centre)], "in any order, the same name");
    }

    static IslandPlan Unseen(Chart chart)
    {
        var found = new List<IslandPlan>();
        var at = new Vector2(chart.tracks[0].End.x, chart.tracks[0].End.y);
        for (float r = 20000f; r < 200000f; r += 20000f)
        {
            IslandPlan.Near(Seed, at, r, found);
            var p = found.FirstOrDefault(p => p.radius > 0f && !chart.islands.ContainsKey(Chart.KeyOf(p.centre)));
            if (p != null) return p;
        }
        return null;
    }

    [Test]
    public void TheSheetIsWideFourByThree()
    {
        var picture = ChartDrawing.Draw(Voyage(null, 0));
        Assert.AreEqual(4f / 3f, ChartSettings.Default.aspect);
        Assert.AreEqual(picture.width * 3, picture.height * 4);
    }

    [Test]
    public void TheDrawnSheetIsTheSameEachTimeAndAsBeforeItsClothWasKept()
    {
        var chart = Voyage();
        var first = ChartDrawing.Draw(chart).rgb;
        var again = ChartDrawing.Draw(chart).rgb;
        Assert.AreEqual(first, again);
        ulong h = 14695981039346656037ul;
        foreach (byte b in first)
        {
            h ^= b;
            h *= 1099511628211ul;
        }
        Assert.AreEqual(DrawnGolden, h.ToString("X16"), "the drawn sheet differs from the one kept");
    }

    const string DrawnGolden = "F1D0400EEE208B5E";

    [Test]
    public void TheSameVoyageGivesTheSameChartOnAnyMachine()
    {
        string a = ChartSaved.Write(Voyage());
        string b = ChartSaved.Write(Voyage());
        Assert.AreEqual(a, b);
        TestContext.Out?.WriteLine($"{a.Length} bytes, hash {Hash(a)}");
        Assert.AreEqual(Golden, Hash(a), "the chart's saved text differs from the one this voyage gave");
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
        Assert.AreEqual(chart.tracks[0].Points, back.tracks[0].Points);
        back.Sailed(new Vector2(back.tracks[0].End.x, back.tracks[0].End.y));
        Assert.AreEqual(chart.span.step, back.span.step, "the loaded chart keeps its span");
        Assert.AreEqual(ChartSaved.Read.Newer, ChartSaved.Parse("chart 99\n", Seed, null, out _));
        Assert.AreEqual(ChartSaved.Read.WillNotRead, ChartSaved.Parse("not a chart", Seed, null, out _));
        Assert.AreEqual(ChartSaved.Read.WillNotRead, ChartSaved.Parse("chart 1\nisle x\n", Seed, null, out _));
        Assert.AreEqual(ChartSaved.Read.Empty, ChartSaved.Parse("", Seed, null, out var empty));
        Assert.AreEqual(0, empty.islands.Count);
        Assert.IsTrue(chart.learned.Count == 0 || back.learned.SequenceEqual(chart.learned));
        chart.NameLearned(IslandPlan.Home(Seed).centre, "Home of the Wave");
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(ChartSaved.Write(chart), Seed, null, out var named));
        Assert.AreEqual("Home of the Wave", named.learned[Chart.KeyOf(IslandPlan.Home(Seed).centre)]);
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse("chart 1\ncrew 100 0 0\nspan 2 100 -50 0 1\nplace 1 10 20 0\ntrack\n", Seed, null, out var one), "a version 1 chart reads");
        Assert.AreEqual(AskBoat.Raft, one.slowest);
        Assert.AreEqual(one.DaySail, one.span.daySail);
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
        float y = World.HomeCentre.y + 30000f;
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
    public void TwoPlayersOnOppositeSidesOfTheWorldDoNotJoinTheChartsEdges()
    {
        var chart = new Chart(Seed);
        var home = World.HomeCentre;
        float y = home.y + 30000f, stay = home.x;
        float farthest = World.Half + 1000f;
        for (float east = 0f; east <= farthest; east += 400f)
        {
            chart.Sailed(new Vector2(World.Wrap(stay), y), "Raft");
            chart.Sailed(new Vector2(World.Wrap(home.x + east), y + 2000f), "Ship", AskBoat.Ship);
            chart.Look(new Vector2(World.Wrap(stay), y), chart.settings.deckEye, 60000f);
        }
        Assert.IsFalse(chart.round, "half the world sailed is not round");
        Assert.IsFalse(chart.span.joined);
        var last = chart.TrackOf("Ship", false).End;
        Assert.Greater(last.x, home.x + World.Half, "the far player's track runs on east past the seam");
        chart.Known(out var box);
        Assert.Less(box.xMax - box.xMin, World.Around, "what is known is drawn once");
        chart.Sailed(new Vector2(World.Wrap(home.x + 200f), y - 2000f), "Ship", AskBoat.Ship);
        Assert.AreEqual(home.x + 200f, chart.TrackOf("Ship", false).End.x, 1f, "a player back home is drawn at home");
        Assert.IsFalse(chart.round);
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
        Assert.GreaterOrEqual(picture.cordKnots, 1);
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
