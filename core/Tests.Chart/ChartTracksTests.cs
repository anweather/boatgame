// Each boat's own line on the crew's chart (#1665): two, three and four boats apart draw as many points each as when alone, the arrow is the chart holder's way and nobody else's, a boat lost and laid again begins a new leg, a person aboard none leaves footprints of their own, one who joins late hears every line, an older save's one track is unpicked and given to the boat the crew was last on, and an evening with four boats stays small.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChartTracksTests
{
    const int Seed = 1;
    static readonly string[] Names = { "Raft", "Village canoe", "Ship", "Own raft 1" };
    static readonly AskBoat[] Kinds = { AskBoat.Raft, AskBoat.Canoe, AskBoat.Ship, AskBoat.Raft };
    static readonly Vector2[] Ways = { new(2f, 0f), new(0f, 2.5f), new(-3f, 3f), new(1f, -2f) };
    static Vector2 OpenSea => World.HomeCentre + new Vector2(0f, 30000f);

    [SetUp]
    public void Squares() => MadeIslands.Stop();

    static Vector2 Place(int boat, int second, float apart) => OpenSea + new Vector2(boat * apart, 0f) + Ways[boat] * second;

    static Chart Sail(IEnumerable<int> boats, int seconds, float apart = 3000f)
    {
        var chart = new Chart(Seed);
        for (int t = 0; t < seconds; t++)
            foreach (int b in boats) chart.Sailed(Place(b, t, apart), Names[b], Kinds[b]);
        return chart;
    }

    static List<Vector2Int> Line(Chart chart, int boat) => chart.TrackOf(Names[boat], false).legs.Single();

    [TestCase(2, 450f)]
    [TestCase(2, 3000f)]
    [TestCase(3, 3000f)]
    [TestCase(4, 3000f)]
    public void BoatsApartDrawEachTheLineSheDrawsAlone(int boats, float apart)
    {
        var together = Sail(Enumerable.Range(0, boats), 600, apart);
        Assert.AreEqual(boats, together.tracks.Count);
        for (int b = 0; b < boats; b++) Assert.AreEqual(Line(Sail(new[] { b }, 600, apart), b), Line(together, b), Names[b]);
    }

    [Test]
    public void TwoAboardOneBoatDrawOneLine()
    {
        var chart = new Chart(Seed);
        for (int t = 0; t < 600; t++)
            for (int mate = 0; mate < 2; mate++) chart.Sailed(Place(0, t, 0f) + new Vector2(0f, mate * 12f), "Raft");
        Assert.AreEqual(Line(Sail(new[] { 0 }, 600), 0).Count, Line(chart, 0).Count);
    }

    [Test]
    public void TheArrowIsTheWayOfWhoeverHoldsTheChart()
    {
        var chart = Sail(new[] { 0, 1, 2 }, 900);
        for (int b = 0; b < 3; b++)
        {
            Assert.IsTrue(chart.TrackOf(Names[b], false).Way(out var from, out var to));
            var way = to - from;
            Assert.Greater(Vector2.Dot(new Vector2(way.x, way.y).normalized, Ways[b].normalized), 0.999f, Names[b]);
        }
        chart.span.Settle();
        var none = ChartDrawing.Draw(chart).rgb;
        Assert.AreEqual(none, ChartDrawing.Draw(chart, "player 7", true).rgb, "a holder with no way made has no arrow");
        var arrows = Enumerable.Range(0, 3).Select(b => Middle(none, ChartDrawing.Draw(chart, Names[b]))).ToList();
        for (int b = 0; b < 3; b++)
        {
            var end = chart.TrackOf(Names[b], false).End;
            Assert.Less((arrows[b] - new Vector2(end.x, end.y)).magnitude, 40f * ChartDrawing.Draw(chart).metresAPixel, Names[b] + "'s arrow is by her");
        }
    }

    static Vector2 Middle(byte[] without, ChartPicture with)
    {
        float x = 0f, y = 0f;
        int n = 0;
        for (int k = 0; k < without.Length; k += 3)
        {
            if (without[k] == with.rgb[k] && without[k + 1] == with.rgb[k + 1]) continue;
            x += k / 3 % with.width;
            y += k / 3 / with.width;
            n++;
        }
        Assert.Greater(n, 20, "an arrow is drawn");
        return new Vector2(with.centreX + (x / n - with.width * 0.5f) * with.metresAPixel, with.centreY - (y / n - with.height * 0.5f) * with.metresAPixel);
    }

    [Test]
    public void AHolderWhoSwimsHasNoArrowUntilTheyHaveMadeAWayOfTheirOwn()
    {
        var chart = Sail(new[] { 0 }, 900);
        var off = Place(0, 900, 0f);
        for (int t = 0; t < 300; t++) chart.Afoot(off + new Vector2(0f, t), "player 7");
        var swum = chart.TrackOf("player 7", true);
        Assert.IsFalse(swum.Way(out _, out _), "300 m swum");
        for (int t = 300; t < 900; t++) chart.Afoot(off + new Vector2(0f, t), "player 7");
        Assert.IsTrue(swum.Way(out var from, out var to));
        Assert.Greater(to.y - from.y, 390);
        Assert.IsTrue(chart.TrackOf("Raft", false).Way(out from, out to));
        Assert.Greater(to.x - from.x, 390, "the raft's line is still her own");
        for (int t = 0; t < 5; t++) chart.Afoot(off + new Vector2(9000f, t), "player 7");
        Assert.IsFalse(swum.Way(out _, out _), "ashore at another island: the old footprints tell no way");
    }

    [Test]
    public void ABoatLostAndLaidAgainBeginsANewLeg()
    {
        var chart = Sail(new[] { 0 }, 1200);
        int before = Line(chart, 0).Count;
        for (int t = 0; t < 1200; t++) chart.Sailed(World.HomeCentre + new Vector2(0f, 9000f + 2f * t), "Raft");
        var raft = chart.TrackOf("Raft", false);
        Assert.AreEqual(2, raft.legs.Count);
        Assert.AreEqual(before, raft.legs[0].Count, "where the first went is kept");
        Assert.AreEqual(1, chart.tracks.Count);
        foreach (var leg in raft.legs)
            for (int k = 1; k < leg.Count; k++) Assert.LessOrEqual(new Vector2(leg[k].x - leg[k - 1].x, leg[k].y - leg[k - 1].y).magnitude, chart.settings.trackLifts, "no line drawn over the gap");
    }

    [Test]
    public void ASecondBoatOfAKindIsCountedAndDrawnOtherwise()
    {
        var chart = Sail(new[] { 0, 1, 2, 3 }, 900);
        Assert.AreEqual(new[] { 1, 1, 1, 2 }, Names.Select(n => chart.NumberOfHerKind(chart.TrackOf(n, false))));
    }

    [Test]
    public void OneWhoJoinsLateHearsEveryLineAndAFriendsSavedChartKeepsThem()
    {
        var chart = Sail(new[] { 0, 1, 2, 3 }, 900);
        for (int t = 0; t < 900; t++) chart.Afoot(OpenSea + new Vector2(0f, -t), "player 7");
        for (int t = 0; t < 900; t++) chart.Sailed(OpenSea + new Vector2(20000f, t), "Raft");
        string told = ChartSaved.Write(chart);
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(told, Seed, null, out var theirs));
        Assert.AreEqual(told, ChartSaved.Write(theirs));
        Assert.AreEqual(5, theirs.tracks.Count);
        foreach (var track in chart.tracks)
        {
            var heard = theirs.TrackOf(track.of, track.afoot);
            Assert.AreEqual(track.kind, heard.kind);
            Assert.AreEqual(track.legs, heard.legs);
        }
        chart.Afoot(OpenSea, "player 9");
        Assert.AreEqual(Lines(told), Lines(ChartSaved.Write(chart)), "a step ashore that draws nothing is not told");
    }

    static string[] Lines(string text) => text.Split('\n').Where(l => l.StartsWith("boat ") || l.StartsWith("foot ")).ToArray();

    static string OldText(IEnumerable<Vector2> points) => "chart 2\ncrew 0 0 0 1\nspan 5 0 30000 0 1 3120\ntrack" + string.Concat(points.Select(p => $" {Mathf.RoundToInt(p.x)},{Mathf.RoundToInt(p.y)}")) + "\n";

    [Test]
    public void AnOlderSavesOneTrackIsTheBoatsTheCrewWasLastOn()
    {
        var alone = Line(Sail(new[] { 1 }, 1800), 1);
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(OldText(alone.Select(p => new Vector2(p.x, p.y))), Seed, null, out var chart));
        chart.Sailed(new Vector2(alone[^1].x + 5f, alone[^1].y), "Village canoe", AskBoat.Canoe);
        Assert.IsTrue(chart.GiveUnnamed("Village canoe", AskBoat.Canoe));
        Assert.AreEqual(1, chart.tracks.Count);
        Assert.AreEqual(alone, chart.TrackOf("Village canoe", false).legs[0], "her line as it was");
        Assert.IsFalse(chart.GiveUnnamed("Raft", AskBoat.Raft), "given once");
        ChartSaved.Parse("chart 2\ncrew 0 0 0 0\ntrack\n", Seed, null, out var none);
        Assert.IsEmpty(none.tracks);
    }

    [Test]
    public void AnOlderSavesScribbleBetweenTwoBoatsIsUnpicked()
    {
        var points = new List<Vector2>();
        for (int t = 0; t < 1200; t++)
            for (int b = 0; b < 2; b++) points.Add(Place(b, t, 3000f));
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(OldText(points), Seed, null, out var chart));
        var track = chart.tracks.Single();
        Assert.AreEqual(2, track.legs.Count);
        Assert.AreEqual(Line(Sail(new[] { 0 }, 1200), 0).Count + Line(Sail(new[] { 1 }, 1200), 1).Count, track.Points, 2);
        foreach (var leg in track.legs)
            for (int k = 1; k < leg.Count; k++) Assert.Less(new Vector2(leg[k].x - leg[k - 1].x, leg[k].y - leg[k - 1].y).magnitude, 500f);
    }

    [Test]
    public void FourBoatsOutTwelveHoursKeepASmallChartAndTheShapeOfTheirWays()
    {
        var chart = new Chart(Seed);
        var sailed = Names.ToDictionary(n => n, _ => new List<Vector2>());
        for (int t = 0; t < 12 * 3600; t += 20)
            for (int b = 0; b < 4; b++)
            {
                float round = t / (2600f + 400f * b);
                var at = OpenSea + new Vector2(b * 9000f + 9000f * Mathf.Sin(round), 6000f * Mathf.Sin(2f * round) + t * 0.3f);
                chart.Sailed(at, Names[b], Kinds[b]);
                sailed[Names[b]].Add(at);
            }
        int points = chart.tracks.Sum(t => t.Points);
        int bytes = ChartSaved.Write(chart).Split('\n').Where(l => l.StartsWith("boat ")).Sum(l => l.Length + 1);
        TestContext.Out.WriteLine($"{points} points, {bytes} bytes");
        Assert.LessOrEqual(points, chart.settings.trackPointsMost);
        Assert.Greater(points, chart.settings.trackPointsMost - 5, "long enough to be straightened");
        Assert.Less(bytes, 10000);
        foreach (var track in chart.tracks)
            Assert.Less(sailed[track.of].Take(sailed[track.of].Count - 40).Max(p => Off(track.legs.Single(), p)), 500f, track.of + "'s line still goes where she went");
    }

    [Test]
    public void TheChartOfTwoFriendsWhoSailedApartStillReachesTheSecondOne()
    {
        var chart = new Chart(Seed);
        var crew = new ChartCrew(new KnownInSight { knownFrom = Charted.Glimpsed });
        CrewEye Eye(int b, float gone)
        {
            float leg = Mathf.Floor(gone / 25000f), along = gone - leg * 25000f, turn = (b == 0 ? 0.4f : 3.3f) + leg * 1.1f;
            var at = IslandPlan.Home(Seed).centre;
            for (int k = 0; k <= leg; k++) at += new Vector2(Mathf.Sin((b == 0 ? 0.4f : 3.3f) + k * 1.1f), Mathf.Cos((b == 0 ? 0.4f : 3.3f) + k * 1.1f)) * (k < leg ? 25000f : along);
            return new CrewEye { who = "1234567" + b, boat = Names[b], kind = Kinds[b], at = at, eye = at, eyeHeight = 3f, clear = 20000f, hour = 12f, heading = turn };
        }
        for (float gone = 0f; gone < 200000f; gone += 100f) crew.Step(chart, new[] { Eye(0, gone), Eye(1, gone) }, 15f);
        var written = new System.Text.StringBuilder(ChartSaved.Write(chart));
        ChartCrewSaved.Into(crew, written);
        string text = written.ToString();
        var packed = TextPacked.Pack(text);
        TestContext.Out.WriteLine($"{text.Length} letters, {text.Length * 2} bytes as letters, {packed.Length} packed");
        Assert.Greater(text.Length * 2, TextPacked.CarriedAtMost, "more than one call of the network carries as letters");
        Assert.Less(packed.Length, TextPacked.CarriedAtMost / 2);
        Assert.AreEqual(text, TextPacked.Open(packed));
    }

    static float Off(List<Vector2Int> line, Vector2 p)
    {
        float least = float.MaxValue;
        for (int k = 1; k < line.Count; k++)
        {
            var a = new Vector2(line[k - 1].x, line[k - 1].y);
            var along = new Vector2(line[k].x, line[k].y) - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, along) / along.sqrMagnitude);
            least = Mathf.Min(least, (p - a - along * t).magnitude);
        }
        return least;
    }

    [Test]
    public void OnceSailedRoundTwoBoatsHalfAWorldApartStillKeepTheirOwnLines()
    {
        var chart = new Chart(Seed);
        for (float x = 0f; x <= World.Around + 2000f; x += 400f) chart.Sailed(new Vector2(World.Wrap(x), OpenSea.y), "Ship", AskBoat.Ship);
        Assert.IsTrue(chart.round);
        for (int t = 0; t < 600; t++)
        {
            chart.Sailed(new Vector2(World.Wrap(World.Half + 500f + t * 2f), OpenSea.y), "Raft");
            chart.Sailed(new Vector2(World.Wrap(500f + t * 2f), OpenSea.y + 3000f), "Village canoe", AskBoat.Canoe);
        }
        Assert.AreEqual(3, chart.TrackOf("Raft", false).Points);
        Assert.AreEqual(3, chart.TrackOf("Village canoe", false).Points);
    }

    [Test]
    public void WhatIsSeenFromASeatIsMarkedOnceAndSaved()
    {
        var chart = new Chart(1);
        var at = World.HomeCentre + new Vector2(5000f, 400f);
        Assert.IsTrue(chart.SeenFrom(at, SeenFar.Mast));
        Assert.IsFalse(chart.SeenFrom(at, SeenFar.Mast));
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(ChartSaved.Write(chart), 1, null, out var again));
        Assert.AreEqual(1, again.seen.Count);
        Assert.AreEqual(Mathf.RoundToInt(at.x), again.seen.Values.First().x);
        Assert.AreEqual(ChartSaved.Write(chart), ChartSaved.Write(again));
        Assert.IsTrue(again.Known(out var box) && box.xMax >= at.x - 1f);
    }
}
