// The board's asks that send a crew out as play holds them (SentOut, SentSea, #1569), two machines at once as the game has them: the host's book and the crew's chart sent as text to a friend's machine. What the board hung before the sea was read stays, and the next day's sends somebody out; a token either takes has its place and its red mark on both sheets, the marks another list only when they change; the chart either holds up before the board does the ask, near enough and not else; a friend who comes late has all of it from the two texts, and a save goes on with the shore already drawn; the words said are the same on both; the sea read ahead gives the coast and the signs the islands have, and what lies far off is not asked for before; once home has moved nothing is.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SentOutTests
{
    const string Ann = "ann", Bo = "bo";
    const int Home = HomeSea.Home, Seed = 1;
    const float See = 200000f;

    static readonly ShoreSign Cloud = ShoreSigns.Of("a still cloud");

    static readonly SentSea Sea = new(Seed, HomeBoardTests.FlaxGrows, _ => new[] { Cloud, ShoreSigns.LandOf("downs") });

    static double At(int day, double minutes = 1.0) => HomeBoardTests.At(day, minutes);

    static HomeSea NearSea() => HomeSea.Of(AskPlaces.Of(Seed, HomeBoardTests.FlaxGrows));

    sealed class Machine
    {
        public Chart chart = new(Seed);
        public readonly ChartInPlay sheet = new();
        public readonly SentOut sent;
        public readonly HomeSea sea = NearSea();
        public CrewAsks asks;

        public Machine(bool knows = true)
        {
            sheet.Now = () => chart;
            sent = new SentOut(sheet);
            if (knows) sent.Knows(Sea, null);
        }

        public void Takes(CrewAsks book)
        {
            asks = book;
            asks.eachToAnotherShore = true;
            sent.Sets(asks);
        }

        public void Reads(string asksText, string chartText)
        {
            Assert.AreEqual(ChartSaved.Read.Read, ChartSaved.Parse(chartText, Seed, null, out chart));
            Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(asksText, Seed, sea, out var read));
            Takes(read);
            sent.Marks(asks);
        }

        public void Hears(Machine host) => Reads(AsksSaved.Write(host.asks, true), ChartSaved.Write(host.chart));

        public void Sails(int place, bool round)
        {
            var isle = Sea.places.Find(p => p.key == place);
            for (int k = 0; k < (round ? 48 : 1); k++) chart.Look(isle.at + new Vector2(Mathf.Sin(k * 0.1309f), Mathf.Cos(k * 0.1309f)) * (isle.wide + 900f), 2.5f, See);
        }
    }

    static Machine Host(bool knows = true)
    {
        var host = new Machine(knows);
        Vector2 from = IslandPlan.Wreck(Seed).centre, to = IslandPlan.Home(Seed).DockHead;
        for (int k = 0; k <= 40; k++) host.chart.Look(Vector2.Lerp(from, to, k / 40f), 2.5f, See);
        host.Takes(new CrewAsks(Seed, host.sea));
        host.asks.Advance(At(0));
        var first = host.asks.board.First(a => a.archetype == "gather");
        Assert.IsTrue(host.asks.Take(first, Ann, At(0, 5)));
        for (int k = 0; k < first.steps[^1].need; k++) host.asks.Give(first.steps[^1].what, At(0, 5), At(0, 5), Vector3.zero, 0f);
        host.asks.Collect(first, Ann);
        return host;
    }

    static Ask NextShore(Machine host, ref int day)
    {
        for (; day < 30; day++)
        {
            host.asks.Advance(At(day));
            if (host.asks.board.Find(a => a.archetype == ChartAsk.Kind && a.sends == host.asks.shore.today) is { } shore) return shore;
            foreach (var a in host.asks.board.Where(Parcels.Is).ToList()) host.asks.Take(a, Ann, At(day, 2));
        }
        throw new AssertionException("no shore asked for in thirty days");
    }

    [Test]
    public void WhatHangsBeforeTheSeaIsReadStaysAndTheNextDaysBoardSendsOut()
    {
        var host = Host(false);
        host.asks.Advance(At(1));
        var hung = host.asks.board.Select(a => a.ToString()).ToList();
        Assert.IsNull(host.asks.sending);
        Assert.IsFalse(host.asks.board.Exists(SendsOut.Is));
        host.sent.Knows(Sea, host.asks);
        host.asks.Advance(At(1, 9));
        CollectionAssert.AreEqual(hung, host.asks.board.Select(a => a.ToString()));
        int day = 2;
        Assert.IsNotNull(NextShore(host, ref day));
    }

    [Test]
    public void EitherFriendTakesItAndHoldsTheChartUpAndBothSheetsHaveTheSameMark([Values(Ann, Bo)] string taker)
    {
        Machine host = Host(), friend = new();
        int day = 1;
        var shore = NextShore(host, ref day);
        friend.Hears(host);
        Assert.IsNull(friend.sheet.Asked);
        var seen = friend.asks.Tokens(At(day, 2)).Select(t => (t.ask, t.what, t.PlaceDrawn));
        CollectionAssert.AreEqual(host.asks.Tokens(At(day, 2)).Select(t => (t.ask, t.what, t.PlaceDrawn)), seen);
        var deed = new TradeDeed(TradeAct.Token, Home, shore.id, 0, 0, 0, 0);
        Assert.IsTrue(TradeDeed.Open(deed.Pack(), out var arrived));
        Assert.IsTrue(TradeRound.Do(host.asks, arrived, taker, At(day, 2)).done);
        host.sent.Marks(host.asks);
        friend.Hears(host);
        Assert.AreEqual(taker, friend.asks.TakerOf(friend.asks.Find(shore.id)));
        Assert.AreEqual(host.sheet.Asked.Single().island, friend.sheet.Asked.Single().island);
        var marks = friend.sheet.Asked;
        friend.Hears(host);
        Assert.AreSame(marks, friend.sheet.Asked, "the sheet is drawn again only when the marks change");
        Assert.AreEqual(SentOut.Question(host.asks, shore.sends), SentOut.Question(friend.asks, shore.sends));

        host.Sails(shore.sends, true);
        Assert.IsEmpty(host.sent.Shows(host.asks, Home, ChartTells.ShownWithin + 0.1f, At(day, 6)));
        Assert.IsEmpty(host.sent.Shows(host.asks, AskPlaces.Near, 1f, At(day, 6)));
        Assert.AreSame(shore, host.sent.Shows(host.asks, Home, ChartTells.ShownWithin, At(day, 6)).Single());
        Assert.IsEmpty(host.sent.Shows(host.asks, Home, 1f, At(day, 6)), "once");
        friend.Hears(host);
        Assert.AreEqual(WhyThere.Of(shore.wonder).answer, SentOut.Answer(friend.asks, shore.sends));
        int had = host.asks.Purse(Bo).coins;
        Assert.IsTrue(TradeRound.Do(host.asks, deed, Bo, At(day, 7)).done, "either hand is paid");
        Assert.AreEqual(had + shore.reward.coins, host.asks.Purse(Bo).coins);
        host.sent.Marks(host.asks);
        friend.Hears(host);
        Assert.IsNull(host.sheet.Asked);
        Assert.IsNull(friend.sheet.Asked);
    }

    [Test]
    public void AFriendWhoComesLateHasTheMarkTheTokenAndTheShoreDrawnSoFar()
    {
        var host = Host();
        int day = 1;
        var shore = NextShore(host, ref day);
        host.asks.Take(shore, Ann, At(day, 2));
        host.Sails(shore.sends, false);
        host.sent.Looks(host.asks, At(day, 4));
        host.sent.Marks(host.asks);
        Assert.Greater(shore.steps[0].done, 0);

        var late = new Machine(false);
        late.Hears(host);
        Assert.IsNull(late.sheet.Asked, "its own worker has not read the sea yet");
        late.sent.Knows(Sea, late.asks);
        late.sent.Marks(late.asks);
        Assert.AreEqual(host.sheet.Asked.Single().island, late.sheet.Asked.Single().island);
        Assert.AreEqual(host.asks.Token(shore, At(day, 4)).PlaceDrawn, late.asks.Token(late.asks.Find(shore.id), At(day, 4)).PlaceDrawn);
        Assert.AreEqual(shore.steps[0].done, late.asks.Find(shore.id).steps[0].done);
    }

    [Test]
    public void ASaveGoesOnWithTheShoreAlreadyDrawnAndIsPaid()
    {
        var host = Host();
        int day = 1;
        var shore = NextShore(host, ref day);
        host.asks.Take(shore, Ann, At(day, 2));
        host.Sails(shore.sends, false);
        host.sent.Looks(host.asks, At(day, 4));
        int half = shore.steps[0].done;
        Assert.That(half, Is.InRange(1, shore.steps[0].need - 1));

        var loaded = new Machine();
        loaded.Reads(AsksSaved.Write(host.asks), ChartSaved.Write(host.chart));
        loaded.sent.Looks(loaded.asks, At(day, 5));
        var back = loaded.asks.Find(shore.id);
        Assert.AreEqual(half, back.steps[0].done);
        Assert.IsNotNull(loaded.sheet.Asked);
        loaded.Sails(back.sends, true);
        Assert.AreSame(back, loaded.sent.Shows(loaded.asks, Home, 1f, At(day, 8)).Single());
        Assert.AreEqual(shore.reward.coins, loaded.asks.Collect(back, Ann));
    }

    [Test]
    public void ASaveWithSuchAnAskOpensInAGameThatSendsNobody()
    {
        var host = Host();
        int day = 1;
        var shore = NextShore(host, ref day);
        host.asks.Take(shore, Ann, At(day, 2));
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(AsksSaved.Write(host.asks), Seed, NearSea(), out var plain));
        plain.eachToAnotherShore = true;
        for (int later = day; later < day + 4; later++)
        {
            plain.Advance(At(later));
            Assert.AreEqual(plain.Hanging().Count, plain.Tokens(At(later)).Count);
        }
        var back = new TradeDeed(TradeAct.Token, Home, shore.id, 0, 0, 0, 0);
        Assert.IsTrue(TradeRound.Do(plain, back, Ann, At(day + 3, 5)).done, "it hangs by its ribbon and a hand gives it back");
        plain.Advance(At(day + 4));
        Assert.IsFalse(plain.Hanging().Exists(SendsOut.Is));
    }

    [Test]
    public void TheSeaReadAheadHasEachIslandsCoast()
    {
        var host = Host();
        int drawn = 0;
        foreach (var island in host.chart.islands.Values)
        {
            if (Sea.CoastOf(island.key) is not { } coast) continue;
            drawn++;
            CollectionAssert.AreEqual(ChartCoast.Of(host.chart, island).Select(p => (Mathf.Round(p.x * 50f), Mathf.Round(p.y * 50f))), coast.Select(p => (Mathf.Round(p.x * 50f), Mathf.Round(p.y * 50f))));
        }
        Assert.Greater(drawn, 3);
        Assert.IsNull(Sea.CoastOf(0L));
    }

    [Test]
    public void OnceHomeHasMovedNoIslandIsAskedForAgainByALoad()
    {
        var host = Host();
        host.sea.MovesTo(new Vector2(90000f, 0f));
        host.Takes(new CrewAsks(Seed, host.sea) { jobs = 3 });
        for (int day = 0; day < 6; day++)
        {
            host.asks.Advance(At(day));
            Assert.IsFalse(host.asks.board.Exists(a => a.sends != Ask.Nowhere));
        }
    }

    [Test]
    public void OpenedAgainFromBeforeTheStormThePayAndTheWaysAreHomesAsTheyWere()
    {
        var host = Host();
        var were = host.sea.Places.Select(p => (p.key, p.at)).ToList();
        host.sea.MovesBack();
        host.sea.MovesTo(new Vector2(90000f, 0f));
        host.sea.MovesTo(new Vector2(90000f, 500f));
        Assert.AreEqual(1, host.sea.Places.Count());
        host.sea.MovesBack();
        CollectionAssert.AreEqual(were, host.sea.Places.Select(p => (p.key, p.at)));
    }
}
