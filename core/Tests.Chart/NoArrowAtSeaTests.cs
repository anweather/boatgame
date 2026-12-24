// The boat off the crew's chart out of sight of land it knows (#1670): near known land everything is as it was, to the letter; out of sight the last sure place stays with its hour and heading and nothing sailed since is on the chart; known land in sight puts it all there at once; strange land does not, a landing does; the nest and the clear day see further; friends parted chart each their own and put it together; and it is all kept in the text, which an older reader reads as far as the crew was sure.
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine;

public class NoArrowAtSeaTests
{
    const int Seed = 1;
    const float Clear = 60000f, FromTheDeck = 2.5f;

    static IslandPlan Home => IslandPlan.Home(Seed);
    static readonly Vector2 South = new(0f, -1f);

    [SetUp]
    public void Squares() => MadeIslands.Stop();

    static CrewEye Eye(string who, string boat, Vector2 at, float clear = Clear, float hour = 12f, float height = FromTheDeck) =>
        new() { who = who, boat = boat, at = at, eye = at, eyeHeight = height, clear = clear, hour = hour, heading = 180f };

    static string Text(Chart chart, ChartCrew crew)
    {
        var sb = new StringBuilder(ChartSaved.Write(chart));
        ChartCrewSaved.Into(crew, sb);
        return sb.ToString();
    }

    static Vector2 Off(float metres) => Home.centre + South * metres;

    sealed class Trip
    {
        public readonly Chart chart = new(Seed);
        public readonly ChartCrew crew = new(new KnownInSight { knownFrom = Charted.Glimpsed });

        public Trip Sail(float from, float to, float clear, float hour = 12f)
        {
            for (float d = from; Mathf.Abs(d - from) <= Mathf.Abs(to - from); d += Mathf.Sign(to - from) * 5f)
                crew.Step(chart, new[] { Eye("ann", "Ship", Off(d), clear, hour) }, 1f);
            return this;
        }

        public Company Ann => crew.Of("ann");
        public Vector2Int End => chart.TrackOf("Ship", false).End;
    }

    static Trip Lost() => new Trip().Sail(1000f, 1500f, Clear).Sail(1500f, 4500f, 1000f, 15f);

    [Test]
    public void NearLandSheKnowsTheChartIsTheSameToTheLetter()
    {
        var trip = new Trip();
        var plain = new Chart(Seed);
        for (float d = 1000f; d < 4000f; d += 5f)
        {
            trip.crew.Step(trip.chart, new[] { Eye("ann", "Ship", Off(d)) }, 1f);
            plain.Look(Off(d), FromTheDeck, Clear);
            plain.Sailed(Off(d), "Ship");
        }
        Assert.IsTrue(trip.Ann.sure);
        Assert.AreEqual(ChartSaved.Write(plain), Text(trip.chart, trip.crew));
    }

    [Test]
    public void OutOfSightTheLastSurePlaceStaysAndNothingSinceIsOnTheChart()
    {
        var trip = Lost();
        Assert.IsFalse(trip.Ann.sure);
        Assert.AreEqual(1500f, World.Distance(trip.Ann.at, Home.centre), 700f, "where she last knew");
        Assert.AreEqual(180f, trip.Ann.heading);
        Assert.Less(World.Distance(new Vector2(trip.End.x, trip.End.y), trip.Ann.at), 550f, "the line ends there");
        var cells = trip.chart.sea.Count;
        string was = ChartSaved.Write(trip.chart);
        trip.Sail(4500f, 6000f, 1000f);
        Assert.AreEqual(cells, trip.chart.sea.Count);
        Assert.AreEqual(was, ChartSaved.Write(trip.chart));
        Assert.Greater(trip.Ann.held.sea.Count, 0);
    }

    [Test]
    public void KnownLandInSightPutsTheWholeWayOnTheChartAtOnce()
    {
        var trip = Lost();
        int line = trip.chart.TrackOf("Ship", false).Points, finds = trip.crew.Finds;
        trip.Sail(4500f, 4400f, Clear);
        Assert.IsTrue(trip.Ann.sure);
        Assert.AreEqual(finds + 1, trip.crew.Finds);
        Assert.AreEqual(1, trip.chart.TrackOf("Ship", false).legs.Count, "one line, the pen not lifted");
        Assert.GreaterOrEqual(trip.chart.TrackOf("Ship", false).Points, line + 5);
        Assert.IsNull(trip.Ann.held);
        Assert.AreNotEqual(0L, trip.Ann.found);
        Assert.IsTrue(trip.chart.islands.ContainsKey(trip.Ann.found));
        for (int s = 0; s <= ChartCrew.FoundShownFor; s++) trip.crew.Step(trip.chart, new[] { Eye("ann", "Ship", Off(4400f)) }, 1f);
        Assert.AreEqual(0L, trip.Ann.found, "the loop is drawn for a while");
        Assert.AreEqual(ChartSaved.Write(trip.chart), Text(trip.chart, trip.crew));
    }

    [Test]
    public void AGlimpseLostBehindAWaveIsNotLost()
    {
        var trip = new Trip().Sail(1000f, 1500f, Clear);
        for (int s = 0; s < ChartCrew.SureFor - 1; s++) trip.crew.Step(trip.chart, new[] { Eye("ann", "Ship", Off(1500f), 500f) }, 1f);
        Assert.IsTrue(trip.Ann.sure);
    }

    [Test]
    public void StrangeLandIsNoAnswerUntilSheLands()
    {
        var chart = new Chart(Seed);
        var crew = new ChartCrew(new KnownInSight { knownFrom = Charted.Glimpsed });
        var at = Off(1500f);
        for (int s = 0; s < 40; s++) crew.Step(chart, new[] { Eye("ann", "Ship", at, 10f) }, 1f);
        Assert.IsFalse(crew.Of("ann").sure);
        for (int s = 0; s < 40; s++) crew.Step(chart, new[] { Eye("ann", "Ship", at) }, 1f);
        Assert.IsFalse(crew.Of("ann").sure, "home was never charted");
        Assert.IsEmpty(chart.islands);
        var beach = Eye("ann", null, Home.DockHead);
        beach.ashore = beach.landed = true;
        crew.Step(chart, new[] { beach }, 1f);
        Assert.IsTrue(crew.Of("ann").sure);
        Assert.AreEqual(Chart.KeyOf(Home.centre), crew.Of("ann").found);
        Assert.IsNotEmpty(chart.islands);
    }

    [Test]
    public void TheNestAndTheDaySeeFurther()
    {
        var sight = new KnownInSight();
        var isle = new ChartedIsland { x = 0, y = 0, top = 40, width = 900, half = 450 };
        float Reach(float eye, float hour, float moon, float clear = Clear)
        {
            float d = 500f;
            while (sight.StandsOut(isle, new Vector2(0f, d), eye, sight.ByLight(clear, hour, moon), 2000000f)) d += 50f;
            return d;
        }
        float deck = Reach(6.7f, 12f, 0f), nest = Reach(14.9f, 12f, 0f);
        Assert.Greater(nest, deck + 500f);
        Assert.Less(Reach(6.7f, 23f, 0f, 12000f), Reach(6.7f, 23f, 1f, 12000f));
        Assert.Less(Reach(6.7f, 23f, 1f, 12000f), Reach(6.7f, 12f, 0f, 12000f));
        Assert.AreEqual(1000f, sight.ByLight(1000f, 12f, 0f));
    }

    [Test]
    public void AVillageOneHasBeenInShowsItsLightsByNight()
    {
        var chart = new Chart(Seed);
        chart.Look(Off(1000f), FromTheDeck, Clear);
        var sight = new KnownInSight { darkNight = 0.01f };
        var at = Off(2300f);
        Assert.IsNull(sight.Of(chart, at, FromTheDeck, Clear * 0.5f, 23f, 0f));
        chart.Visited(new ChartPlace { key = 1, x = Mathf.RoundToInt(Home.village.x), y = Mathf.RoundToInt(Home.village.y) });
        Assert.IsNotNull(sight.Of(chart, at, FromTheDeck, Clear * 0.5f, 23f, 0f));
        Assert.IsNull(sight.Of(chart, at, FromTheDeck, 800f, 23f, 0f), "not through fog");
    }

    [Test]
    public void OnlyLandKnownFromNearCountsWhenAskedSo()
    {
        var chart = new Chart(Seed);
        chart.Look(Off(5000f), FromTheDeck, Clear);
        long home = Chart.KeyOf(Home.centre);
        Assert.AreEqual(Charted.Glimpsed, chart.islands[home].Best);
        Assert.AreEqual(home, new KnownInSight { knownFrom = Charted.Glimpsed }.Of(chart, Off(3000f), FromTheDeck, Clear, 12f, 0f)?.key);
        Assert.AreNotEqual(home, new KnownInSight { knownFrom = Charted.Aloft }.Of(chart, Off(3000f), FromTheDeck, Clear, 12f, 0f)?.key);
    }

    [Test]
    public void FriendsPartedChartEachTheirOwnAndPutItTogether()
    {
        var chart = new Chart(Seed);
        var crew = new ChartCrew(new KnownInSight { knownFrom = Charted.Glimpsed });
        void Both(float ann, float ben)
        {
            for (int s = 0; s < 30; s++)
                crew.Step(chart, new[] { Eye("ann", "Ship", Off(1000f + ann * s)), Eye("ben", "Raft", Off(1000f) + new Vector2(ben * s, 0f)) }, 1f);
        }
        Both(1f, 1f);
        Assert.AreEqual(1, crew.companies.Count);
        for (int s = 0; s < 400; s++) crew.Step(chart, new[] { Eye("ann", "Ship", Off(1000f + 5f * s)), Eye("ben", "Raft", Off(1000f) + new Vector2(4f * s, 0f)) }, 1f);
        Assert.AreEqual(2, crew.companies.Count);
        string text = Text(chart, crew);
        Chart As(string who, out ChartMark mark)
        {
            ChartSaved.Parse(text, Seed, null, out var view);
            mark = ChartCrewSaved.Seen(text, view, who);
            return view;
        }
        var anns = As("ann", out var hers);
        var bens = As("ben", out var his);
        Assert.Greater(anns.TrackOf("Ship", false).Points, bens.TrackOf("Ship", false).Points);
        Assert.Greater(bens.TrackOf("Raft", false).Points, anns.TrackOf("Raft", false).Points);
        CollectionAssert.AreEquivalent(new[] { "Raft" }, hers.elsewhere);
        CollectionAssert.AreEquivalent(new[] { "Ship" }, his.elsewhere);
        crew.Step(chart, new[] { Eye("ann", "Ship", Off(3000f)), Eye("ben", "Ship", Off(3000f)) }, 1f);
        Assert.AreEqual(1, crew.companies.Count);
        Assert.AreEqual(anns.TrackOf("Ship", false).Points, chart.TrackOf("Ship", false).Points);
        Assert.AreEqual(bens.TrackOf("Raft", false).Points, chart.TrackOf("Raft", false).Points);
        Assert.AreEqual(ChartSaved.Write(chart), Text(chart, crew));
    }

    [Test]
    public void AFriendWhoLeavesTheGameLeavesWhatTheyFound()
    {
        var trip = Lost();
        int cells = trip.chart.sea.Count;
        trip.crew.Step(trip.chart, new[] { Eye("ben", "Raft", Off(1000f)) }, 1f);
        Assert.Greater(trip.chart.sea.Count, cells);
        Assert.IsNull(trip.crew.Of("ann"));
    }

    [Test]
    public void LostIsKeptInTheTextAndAnOlderReaderHasTheChartAsFarAsSheWasSure()
    {
        var trip = Lost();
        string text = Text(trip.chart, trip.crew);
        Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(text, Seed, null, out var old));
        Assert.AreEqual(ChartSaved.Write(trip.chart), ChartSaved.Write(old));
        var crew = new ChartCrew(new KnownInSight { knownFrom = Charted.Glimpsed });
        ChartCrewSaved.Read(text, old, crew);
        Assert.AreEqual(text, Text(old, crew));
        crew.Step(old, new[] { Eye("ann", "Ship", Off(4500f)) }, 1f);
        trip.crew.Step(trip.chart, new[] { Eye("ann", "Ship", Off(4500f)) }, 1f);
        Assert.AreEqual(ChartSaved.Write(trip.chart), ChartSaved.Write(old));
    }

    [Test]
    public void TheSheetShowsNoArrowAndNoBoatBeyondTheLastSurePlace()
    {
        var trip = Lost();
        string text = Text(trip.chart, trip.crew);
        ChartPicture Drawn(bool marked)
        {
            ChartSaved.Parse(text, Seed, null, out var view);
            var mark = marked ? ChartCrewSaved.Seen(text, view, "ann") : null;
            if (marked) Assert.IsFalse(mark.sure);
            view.span.Settle();
            return ChartDrawing.Draw(view, "Ship", false, mark);
        }
        static bool Red(byte[] rgb, int k) => rgb[k] > rgb[k + 1] * 2 && rgb[k] > 110;
        static int Reds(ChartPicture p) => Enumerable.Range(0, p.width * p.height).Count(k => Red(p.rgb, k * 3));
        var before = Drawn(false);
        var lost = Drawn(true);
        CollectionAssert.AreNotEqual(before.rgb, lost.rgb);
        Assert.Less(Reds(lost), Reds(before), "paler, and no arrow");
        trip.Sail(4500f, 6000f, 1000f);
        text = Text(trip.chart, trip.crew);
        CollectionAssert.AreEqual(lost.rgb, Drawn(true).rgb, "sailing on tells nothing");
    }

    [Test]
    public void TheHourIsWhereTheSunStood()
    {
        Assert.AreEqual(1f, ChartLostMarks.SunOnArc(6f).x, 1e-3f);
        Assert.AreEqual(1f, ChartLostMarks.SunOnArc(12f).y, 1e-3f);
        Assert.AreEqual(-1f, ChartLostMarks.SunOnArc(18f).x, 1e-3f);
        Assert.Less(ChartLostMarks.SunOnArc(23f).y, 0f);
    }
}
