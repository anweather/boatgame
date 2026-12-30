// What home's board sends a crew out to see (SendsOut, ChartTells, #1568, #1569), on seeds 1 to 5 over thirty days from the chart as it is after the first crossing: every ask names an island that is there and can be done by what the chart tells; one ask a day at most past eight kilometres, and always one that needs no voyage; the same twice over; a find, a chart and a fetch each done from the board to the purse; a shore drawn before the token, after a load or once more counted once; the chart held up near enough and with its shore drawn, and not else; the token's island and the chart's red marks, there while the ask is in hand; and a board that sends nobody as it was.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SendsOutTests
{
    const string Ann = "ann";
    const int Home = HomeSea.Home, Days = 30;
    const float See = 200000f;

    static HomeSea SeaOf(int seed, Chart chart)
    {
        var places = AskPlaces.Of(seed, HomeBoardTests.FlaxGrows, SendsOut.FindsKm).FindAll(p => p.key != AskPlaces.Near);
        places.Add(new AskPlace(AskPlaces.Near, IslandPlan.NearIsleCentre, new[] { AskPlaces.FlaxGood }, new[] { AskPlaces.FishGood }, 0, true));
        return new HomeSea(places, SendsOut.FindsKm, chart);
    }

    static double At(int day, double minutes = 1.0) => HomeBoardTests.At(day, minutes);

    sealed class Crew
    {
        public readonly Chart chart;
        public readonly HomeSea sea;
        public readonly ChartTells tells = new();
        public CrewAsks asks;
        public int day;

        public Crew(int seed)
        {
            chart = new Chart(seed);
            Vector2 from = IslandPlan.Wreck(seed).centre, to = IslandPlan.Home(seed).DockHead;
            for (int k = 0; k <= 40; k++) chart.Look(Vector2.Lerp(from, to, k / 40f), 2.5f, See);
            sea = SeaOf(seed, chart);
            asks = Sent(new CrewAsks(seed, sea), sea);
            asks.Advance(At(0));
            Brings(asks.board.First(a => a.archetype == "gather"));
        }

        public static CrewAsks Sent(CrewAsks asks, HomeSea sea)
        {
            asks.eachToAnotherShore = true;
            asks.sending = new SendsOut(asks, sea, ChartCoast.Of);
            return asks;
        }

        public void Turns(int to) => asks.Advance(At(day = to));

        public double Now => At(day, 5);

        public void Brings(Ask a)
        {
            Assert.IsTrue(asks.Take(a, Ann, Now), a.ToString());
            string good = a.steps[^1].what;
            int at = a.PaysAt;
            if (at == AskPlaces.Near) asks.OpenNear();
            for (int k = 0; k < a.steps[^1].need; k++) Assert.IsTrue(asks.AsksOf(at).Give(good, Now, Now, Vector3.zero, 0f), a.ToString());
            Assert.Greater(asks.Collect(a, Ann, at), 0);
        }

        public void Sees(Ask a)
        {
            Assert.IsTrue(asks.Take(a, Ann, Now), a.ToString());
            Goes(a.sends, a.archetype == ChartAsk.Kind);
            tells.Feed(chart, asks, Now);
            Assert.AreEqual(1, tells.HeldUp(asks, Home, 1f, Now), a.ToString());
            Assert.AreEqual(a.reward.coins, asks.Collect(a, Ann));
        }

        public void Goes(int place, bool round)
        {
            var isle = sea.Place(place).Value;
            for (int k = 0; k < (round ? 48 : 1); k++) chart.Look(isle.at + new Vector2(Mathf.Sin(k * 0.1309f), Mathf.Cos(k * 0.1309f)) * (isle.wide + 900f), 2.5f, See);
        }

        public void GivesItsCoinsBack() => asks.Purse(Ann).MoveCoins(asks.Home.chest, asks.Purse(Ann).coins);
    }

    static List<Ask> Out(CrewAsks asks) => asks.board.Where(a => a.sends != Ask.Nowhere).ToList();

    static List<string> Played(int seed, bool does)
    {
        var crew = new Crew(seed);
        var days = new List<string>();
        for (int day = 1; day <= Days; day++)
        {
            crew.Turns(day);
            string board = $"day {day}, shore {crew.asks.shore.today}: {string.Join(" | ", crew.asks.board.Select(a => $"{a} -> {a.sends}"))}";
            days.Add(board);
            Assert.LessOrEqual(crew.asks.board.Count, TradePlaces.Pegs, board);
            Assert.IsTrue(crew.asks.board.Any(a => a.sends == Ask.Nowhere), $"seed {seed} needs a voyage: {board}");
            Assert.AreEqual(crew.asks.board.Count, crew.asks.board.Select(a => a.id).Distinct().Count(), board);
            Assert.LessOrEqual(Out(crew.asks).Count(a => crew.sea.KmBetween(Home, a.sends) > SendsOut.NearKm), 1, board);
            foreach (var a in Out(crew.asks))
            {
                Assert.IsNotNull(crew.sea.Place(a.sends), a.ToString());
                Assert.AreEqual(a.archetype != FindAsk.Kind, crew.sea.Sighted(a.sends), board);
                Assert.LessOrEqual(crew.sea.KmBetween(Home, a.sends), a.archetype == FindAsk.Kind ? SendsOut.FindsKm : SendsOut.RaftKm, board);
                Assert.Greater(a.reward.coins, 0);
                if (a.archetype == FetchAsk.Kind) CollectionAssert.Contains(crew.sea.GoodsOf(a.sends), a.steps[^1].what, board);
            }
            if (!does) continue;
            foreach (var a in Out(crew.asks))
                if (SendsOut.Is(a)) crew.Sees(a);
                else crew.Brings(a);
            crew.GivesItsCoinsBack();
        }
        return days;
    }

    [Test]
    public void EveryAskNamesAnIslandThatIsThereAndCanBeDoneAndTheSameTwice([NUnit.Framework.Range(1, HomeBoardTests.Seeds)] int seed, [Values] bool does)
    {
        var first = Played(seed, does);
        CollectionAssert.AreEqual(first, Played(seed, does));
        foreach (string day in first) TestContext.Out?.WriteLine(day);
        if (!does) return;
        Assert.IsTrue(first.Exists(d => d.Contains("[chart]")), "a shore to draw");
        Assert.Greater(first.Select(d => d.Split(':')[0].Split("shore ")[1]).Distinct().Count(), 4, "more shores than the few with something to bring");
    }

    [Test]
    public void AFindAChartAndAFetchAreEachDoneFromTheBoardToThePurse()
    {
        var done = new HashSet<string>();
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var crew = new Crew(seed);
            for (int day = 1; day <= Days; day++)
            {
                crew.Turns(day);
                foreach (var a in Out(crew.asks))
                {
                    int had = crew.asks.Purse(Ann).coins;
                    if (SendsOut.Is(a)) crew.Sees(a);
                    else crew.Brings(a);
                    Assert.AreEqual(had + a.reward.coins, crew.asks.Purse(Ann).coins);
                    done.Add(a.archetype);
                }
                crew.GivesItsCoinsBack();
            }
        }
        CollectionAssert.IsSupersetOf(done, new[] { FindAsk.Kind, ChartAsk.Kind, FetchAsk.Kind, CarryAsk.Kind });
    }

    static (Crew crew, Ask chart) WithAChartAsk()
    {
        var crew = new Crew(1);
        for (int day = 1; day <= Days; day++)
        {
            crew.Turns(day);
            if (crew.asks.board.Find(a => a.archetype == ChartAsk.Kind) is { } chart) return (crew, chart);
            foreach (var a in Out(crew.asks)) if (!SendsOut.Is(a)) crew.Brings(a);
        }
        throw new AssertionException("no shore to draw in thirty days");
    }

    [Test]
    public void TheChartIsShownNearTheBoardWithTheShoreDrawnAndNotElse()
    {
        var (crew, ask) = WithAChartAsk();
        Assert.IsTrue(crew.asks.Take(ask, Ann, crew.Now));
        Assert.AreEqual(0, crew.tells.HeldUp(crew.asks, Home, 1f, crew.Now), "nothing drawn yet");
        crew.Goes(ask.sends, true);
        Assert.Greater(crew.tells.Feed(crew.chart, crew.asks, crew.Now) + 1, 0);
        Assert.AreEqual(ask.steps[0].need, ask.steps[0].done);
        Assert.AreEqual(0, crew.tells.HeldUp(crew.asks, Home, ChartTells.ShownWithin + 0.1f, crew.Now), "too far off");
        Assert.AreEqual(0, crew.tells.HeldUp(crew.asks, AskPlaces.Near, 1f, crew.Now), "another village's board");
        Assert.AreEqual(1, crew.tells.HeldUp(crew.asks, Home, ChartTells.ShownWithin, crew.Now));
        Assert.AreEqual(AskState.Done, ask.state);
        Assert.AreEqual(0, crew.tells.HeldUp(crew.asks, Home, 1f, crew.Now), "once");
    }

    [Test]
    public void AShoreDrawnBeforeTheTokenWasTakenCounts()
    {
        var (crew, ask) = WithAChartAsk();
        crew.Goes(ask.sends, true);
        crew.tells.Feed(crew.chart, crew.asks, crew.Now);
        Assert.IsTrue(crew.asks.Take(ask, Ann, crew.Now));
        Assert.AreEqual(ask.steps[0].need, ask.steps[0].done);
        Assert.AreEqual(1, crew.tells.HeldUp(crew.asks, Home, 1f, crew.Now));
    }

    [Test]
    public void ALoadInTheMiddleGoesOnWithTheShoreAlreadyDrawn([Values] bool friend)
    {
        var (crew, ask) = WithAChartAsk();
        Assert.IsTrue(crew.asks.Take(ask, Ann, crew.Now));
        crew.Goes(ask.sends, false);
        crew.tells.Feed(crew.chart, crew.asks, crew.Now);
        int half = ask.steps[0].done;
        Assert.That(half, Is.InRange(1, 60));
        string asksText = AsksSaved.Write(crew.asks, friend), chartText = ChartSaved.Write(crew.chart);
        ChartSaved.Parse(chartText, 1, null, out var chart);
        var sea = SeaOf(1, chart);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(asksText, 1, sea, out var asks));
        Assert.AreEqual(asksText, AsksSaved.Write(asks, friend));
        Crew.Sent(asks, sea);
        var back = asks.Find(ask.id);
        Assert.AreEqual((ask.sends, half), (back.sends, back.steps[0].done));
        CollectionAssert.AreEqual(AskMarks.Of(crew.asks).Select(m => (m.island, m.atTheEdge)), AskMarks.Of(asks).Select(m => (m.island, m.atTheEdge)));
        var tells = new ChartTells();
        Assert.AreEqual(0, tells.Feed(chart, asks, crew.Now), "what the chart holds is not told again");
        Assert.AreEqual(half, back.steps[0].done);
        var isle = sea.Place(back.sends).Value;
        chart.Walked(isle.at, 10000f);
        tells.Feed(chart, asks, crew.Now);
        Assert.AreEqual(back.steps[0].need, back.steps[0].done);
        Assert.AreEqual(1, tells.HeldUp(asks, Home, 1f, crew.Now));
    }

    [Test]
    public void ATakenAskIsMarkedOnTheChartUntilItIsPaidOrGivenUp()
    {
        var (crew, ask) = WithAChartAsk();
        Assert.IsEmpty(AskMarks.Of(crew.asks));
        crew.asks.Take(ask, Ann, crew.Now);
        var mark = AskMarks.Of(crew.asks).Single();
        Assert.AreEqual((crew.sea.Place(ask.sends).Value.island, false), (mark.island, mark.atTheEdge));
        crew.asks.GiveUp(ask);
        Assert.IsEmpty(AskMarks.Of(crew.asks));
        crew.Sees(ask);
        Assert.IsEmpty(AskMarks.Of(crew.asks));
    }

    [Test]
    public void AnIslandNobodyHasSeenIsMarkedAtTheEdgeAndItsTokenIsABird()
    {
        foreach (int seed in new[] { 1, 2, 3, 4, 5 })
        {
            var crew = new Crew(seed);
            crew.Turns(1);
            if (crew.asks.board.Find(a => a.archetype == FindAsk.Kind) is not { } find) continue;
            var token = crew.asks.Token(find, crew.Now);
            Assert.AreEqual((FindAsk.Kind, 1, 0), (token.what, token.asked, token.given));
            crew.asks.Take(find, Ann, crew.Now);
            var mark = AskMarks.Of(crew.asks).Single();
            Assert.AreEqual((0L, true), (mark.island, mark.atTheEdge));
            return;
        }
        Assert.Fail("everything within reach is seen from the first crossing on every seed");
    }

    [Test]
    public void TheTokenOfAShoreShowsWhatIsDrawnOfItAndANotchAQuarter()
    {
        var (crew, ask) = WithAChartAsk();
        crew.asks.Take(ask, Ann, crew.Now);
        var before = crew.asks.Token(ask, crew.Now);
        Assert.AreEqual((ChartAsk.Kind, ask.steps[0].need / 25, 0), (before.what, before.asked, before.given));
        crew.Goes(ask.sends, true);
        crew.tells.Feed(crew.chart, crew.asks, crew.Now);
        var after = crew.asks.Token(ask, crew.Now);
        Assert.AreEqual(after.asked, after.given);
        Assert.AreEqual(ChartOutline.Strokes, crew.asks.sending.Shows(ask).outline.Count(s => s.known >= Charted.Aloft));
        Assert.IsTrue(after.parts.All(p => Mathf.Abs(p.at.x) + p.size.x * 0.5f < AskToken.Wide), "on the slat");
    }

    static IEnumerable<(Crew crew, Ask there)> ShoresAsked(System.Action<Crew> begins = null)
    {
        for (int seed = 1; seed <= HomeBoardTests.Seeds; seed++)
        {
            var crew = new Crew(seed);
            begins?.Invoke(crew);
            for (int day = 1; day <= Days; day++)
            {
                crew.Turns(day);
                if (crew.asks.board.Find(a => a.archetype == ChartAsk.Kind && a.sends == crew.asks.shore.today) is { } there) yield return (crew, there);
                foreach (var a in Out(crew.asks))
                    if (SendsOut.Is(a)) crew.Sees(a);
                    else crew.Brings(a);
                crew.GivesItsCoinsBack();
            }
        }
    }

    [Test]
    public void WhereNobodyHasDrawnTheShoreNothingIsAskedToBeBrought()
    {
        int asked = 0, later = 0;
        foreach (var (crew, there) in ShoresAsked())
        {
            asked++;
            Assert.IsFalse(crew.asks.board.Exists(a => a.archetype == FetchAsk.Kind), there.ToString());
            Assert.IsFalse(crew.sea.Charted(there.sends));
        }
        foreach (int seed in new[] { 1, 2, 3 })
            if (Played(seed, true).Exists(d => d.Contains("[fetch]"))) later++;
        Assert.Greater(asked, 10);
        Assert.AreEqual(3, later, "once the shore is known what grows there is asked for");
    }

    [Test]
    public void AnotherIslandByTheWayHomeIsAskedForAndItsWayPaidOnce()
    {
        int loops = 0;
        var worlds = new HashSet<int>();
        foreach (var (crew, there) in ShoresAsked())
        {
            if (crew.asks.board.Find(a => a.archetype == ChartAsk.Kind && a != there) is not { } passed) continue;
            loops++;
            worlds.Add(crew.chart.worldSeed);
            Assert.AreEqual(ChartAsk.Half, passed.steps[0].need);
            float farther = crew.sea.KmBetween(there.sends, passed.sends) + crew.sea.KmBetween(Home, passed.sends) - crew.sea.KmBetween(Home, there.sends);
            Assert.LessOrEqual(farther, 2f * crew.sea.KmBetween(Home, there.sends) * SendsOut.LongerBy + 0.001f);
            Assert.LessOrEqual(passed.reward.coins, crew.asks.pace.Pays(farther) + ChartAsk.Half);
        }
        TestContext.Out?.WriteLine($"{loops} loops on {worlds.Count} worlds");
        Assert.AreEqual(HomeBoardTests.Seeds, worlds.Count);
    }

    [Test]
    public void EachShoreIsAskedForWithAQuestionNotAskedBeforeAndNoneIsMadeUp()
    {
        var all = ShoreSigns.All;
        IReadOnlyList<ShoreSign> Signs(long island) => new[] { all[0], all[1], all[4], ShoreSigns.LandOf("downs") };
        var said = new Dictionary<int, List<string>>();
        foreach (var (crew, there) in ShoresAsked(c => c.asks.sending.Signs = Signs))
        {
            int seed = crew.chart.worldSeed;
            if (!said.TryGetValue(seed, out var asked)) said[seed] = asked = new List<string>();
            if (there.sign == null)
            {
                Assert.AreEqual(4, asked.Count, "a question while there is one left");
                Assert.IsNull(crew.asks.sending.Answer(there));
                continue;
            }
            foreach (var a in crew.asks.board.Where(a => a.sign != null))
            {
                CollectionAssert.DoesNotContain(asked, a.sign);
                asked.Add(a.sign);
            }
            var sign = ShoreSigns.Named(there.sign);
            StringAssert.StartsWith(WhyThere.Question(sign), there.words);
            Assert.AreEqual(WhyThere.Answer(sign), crew.asks.sending.Answer(there));
            Assert.AreEqual(sign, crew.asks.sending.Shows(there).sign);
            AsksSaved.Parse(AsksSaved.Write(crew.asks), seed, crew.sea, out var back);
            CollectionAssert.AreEqual(crew.asks.questions, back.questions);
            Assert.AreEqual((there.sign, there.words), (back.Find(there.id).sign, back.Find(there.id).words));
        }
        Assert.IsTrue(said.Values.All(a => a.Count > 0));
    }

    [Test]
    public void EverySignHasAQuestionAnAnswerAndAPicture()
    {
        foreach (var sign in ShoreSigns.All.Append(ShoreSigns.LandOf("jungle")))
        {
            Assert.IsNotEmpty(WhyThere.Question(sign));
            Assert.IsNotEmpty(WhyThere.Answer(sign));
            var ask = new Ask { id = "a", archetype = ChartAsk.Kind };
            ask.steps.Add(new AskStep { kind = DeedKind.Charted, need = ChartAsk.Whole });
            var outline = new List<CoastStroke> { new(Vector2.up, Vector2.right, Charted.Aloft) };
            var plain = new AskToken(ask, 0.0, new TokenPlace(0f, outline, null, null));
            var token = new AskToken(ask, 0.0, new TokenPlace(0f, outline, "Verevai", sign));
            Assert.Greater(token.parts.Count, plain.parts.Count);
            Assert.IsTrue(token.parts.All(p => Mathf.Abs(p.at.x) < AskToken.Wide * 0.7f && p.at.y < 0.02f), sign.sign);
        }
    }

    [Test]
    public void ABoardAndItsTokensAreQuick()
    {
        var crew = new Crew(3);
        crew.Turns(1);
        foreach (var a in crew.asks.board.ToList()) crew.asks.Take(a, Ann, crew.Now);
        crew.asks.Tokens(crew.Now);
        double Spent(System.Action work, int Measured = 3000)
        {
            const int Warm = 300;
            for (int k = 0; k < Warm; k++) work();
            double before = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;
            for (int k = 0; k < Measured; k++) work();
            return (System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds - before) / Measured;
        }
        double feed = Spent(() => crew.tells.Feed(crew.chart, crew.asks, crew.Now)), tokens = Spent(() => crew.asks.Tokens(crew.Now));
        double Drawn(System.Predicate<Ask> which) => Spent(() =>
        {
            var board = TradeThings.New("the board's tokens");
            TradeThings.Board(board, crew.asks.board.FindAll(which).ConvertAll(a => (crew.asks.Token(a, crew.Now), (string)null)));
            KitMesh.Made().Add(board, Vector3.zero, Quaternion.identity);
        }, 300);
        double all = Drawn(_ => true), brought = Drawn(a => !SendsOut.Is(a));
        TestContext.Out?.WriteLine($"a feed {feed:0.0000} ms, the board's tokens {tokens:0.0000} ms, drawn anew {all:0.00} ms, {brought:0.00} of them without the ones that send");
        Assert.Less(feed, 0.02);
        Assert.Less(tokens, 1.0);
        Assert.Less(all, 8.0);
    }
}
