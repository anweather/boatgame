// A crew's coins between hands (#1563): the purse out by holding a hand at the hip and away as it is let go; a chest that gives and takes only with its lid up; a friend's palm only while it is open, and two hands on one palm each getting their own; a price paid from the palm; and three machines, one of them slow, closing and letting go ten thousand times on what each of them sees, with no coin lost and none made, the three seeing the same once all is heard.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PassedByHandTests
{
    static readonly string[] Crew = { "ann", "bo", "cy" };
    static readonly Vector3[] Beach = { new(3f, 1f, 4f), new(9f, 1.1f, 4f), new(3f, 1.2f, 10f) };

    static CrewAsks With(params int[] purses)
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        for (int k = 0; k < purses.Length; k++) asks.Home.chest.MoveCoins(asks.Purse(Crew[k]), purses[k], "handed out");
        return asks;
    }

    static OpenHand.Did Step(OpenHand hand, float t, bool at, bool left, bool right, bool freeLeft = true, bool able = true) => hand.Step(t, at, able, new[] { left, right }, new[] { freeLeft, true });

    [Test]
    public void AHandHeldAtTheHipBringsThePurseOutAndLetGoItIsAway()
    {
        var hand = new OpenHand();
        Assert.AreEqual(OpenHand.Did.Nothing, Step(hand, 0f, true, false, true));
        Assert.AreEqual((1, -1), (hand.Reaching, hand.Hand));
        Assert.AreEqual(OpenHand.Did.Nothing, Step(hand, 0.2f, true, false, false));
        Assert.AreEqual(-1, hand.Reaching, "a tap brings nothing out");
        Step(hand, 1f, true, true, false);
        Assert.AreEqual(OpenHand.Did.CameOut, Step(hand, 1.4f, false, true, false), "the look may have left the hip");
        Assert.AreEqual(0, hand.Hand);
        Assert.AreEqual(OpenHand.Did.Nothing, Step(hand, 9f, false, true, true), "the other hand is free");
        Assert.AreEqual(OpenHand.Did.LetGo, Step(hand, 9.1f, false, false, true));
        Assert.AreEqual(OpenHand.Did.Nothing, Step(hand, 9.2f, true, false, true), "a hand already shut does not begin at the hip");
        Assert.AreEqual(-1, hand.Reaching);
    }

    [Test]
    public void AHandThatMustHoldSomethingElsePutsItAwayAndPoursNothing()
    {
        var hand = new OpenHand();
        Step(hand, 0f, true, true, false);
        Step(hand, 0.5f, true, true, false);
        Assert.AreEqual(OpenHand.Did.PutAway, Step(hand, 0.6f, false, true, false, freeLeft: false));
        Step(hand, 1f, true, false, false);
        Step(hand, 1.1f, true, true, false);
        Step(hand, 1.6f, true, true, false);
        Assert.AreEqual(0, hand.Hand);
        Assert.AreEqual(OpenHand.Did.PutAway, Step(hand, 1.7f, false, true, false, able: false), "into the water");
        Assert.AreEqual(OpenHand.Did.Nothing, Step(hand, 1.8f, false, false, false));
    }

    static TradeDone Do(CrewAsks asks, TradeAct act, string player, int place = 0, string what = "") => TradeRound.Do(asks, new TradeDeed(act, place, what, 0, 0, 0, 0), player, HomeBoardTests.At(0));

    [Test]
    public void AChestGivesAndTakesOnlyWithItsLidUp([Values(CrewHoards.Chest, CrewHoards.Strongbox)] int box)
    {
        var asks = With(130, 5);
        Assert.IsFalse(Do(asks, TradeAct.Pour, "ann", box).done);
        Assert.IsTrue(Do(asks, TradeAct.Lid, "ann", box).done);
        Assert.IsFalse(Do(asks, TradeAct.Lid, "bo", box).done, "it is up already");
        Assert.AreEqual(130, Do(asks, TradeAct.Pour, "ann", box).coins);
        Assert.AreEqual(100, Do(asks, TradeAct.Fill, "bo", box).coins);
        Assert.AreEqual((0, 105, 30), (asks.Purse("ann").coins, asks.Purse("bo").coins, asks.hoards.Box(box).coins));
        Assert.IsTrue(asks.hoards.Lid(box, false));
        Assert.IsFalse(Do(asks, TradeAct.Fill, "ann", box).done);
        Assert.IsFalse(Do(asks, TradeAct.Lid, "ann", 0).done, "the village's chest is no box of theirs");
        Assert.IsFalse(Do(asks, TradeAct.Fill, "ann", 7).done);
    }

    [Test]
    public void AFriendsPalmGivesOnlyWhileItIsOpenAndNobodyTakesFromTheirOwn()
    {
        var asks = With(57);
        Assert.IsFalse(Do(asks, TradeAct.FromPalm, "bo", 0, "ann").done, "a shut purse");
        asks.hoards.open.Add("ann");
        Assert.IsFalse(Do(asks, TradeAct.FromPalm, "ann", 0, "ann").done);
        Assert.AreEqual(57, Do(asks, TradeAct.FromPalm, "bo", 0, "ann").coins);
        Assert.IsFalse(Do(asks, TradeAct.FromPalm, "cy", 0, "ann").done, "the second hand closes on an empty palm");
        asks.hoards.open.Add("nobody");
        Assert.IsFalse(Do(asks, TradeAct.FromPalm, "cy", 0, "nobody").done);
        Assert.IsFalse(asks.purses.ContainsKey("nobody"));
    }

    [Test]
    public void ACrewSavesForItsSailTogetherAndPaysFromOnePalm()
    {
        var asks = With(30, 18);
        asks.Advance(HomeBoardTests.At(0));
        var sail = asks.stall.ForSale().Find(o => o.good == HomeStall.Sail);
        Assert.AreEqual(48, sail.coins);
        TradeDone Pays(string who) => TradeRound.Do(asks, TradeDeed.Of(TradeAct.BuyFromPalm, HomeSea.Home, sail, 1), who, HomeBoardTests.At(0));
        Assert.IsFalse(Pays("ann").done);
        asks.hoards.open.Add("bo");
        Assert.AreEqual(18, Do(asks, TradeAct.FromPalm, "ann", 0, "bo").coins);
        Assert.AreEqual((true, HomeStall.Sail, 0), (Pays("ann").done, HomeStall.Sail, asks.Purse("ann").coins));
        Assert.IsFalse(Pays("bo").done);
    }

    [Test]
    public void EveryDeedIsReadBackAsItWasSent()
    {
        foreach (TradeAct act in System.Enum.GetValues(typeof(TradeAct)))
        {
            Assert.IsTrue(TradeDeed.Open(new TradeDeed(act, 2, "a name, with % and spaces", 5, 40, 3, 1).Pack(), out var d), act.ToString());
            Assert.AreEqual((act, 2, "a name, with % and spaces", 5, 40, 3, 1), (d.act, d.place, d.what, d.count, d.coins, d.trade, d.hand));
        }
        Assert.IsFalse(TradeDeed.Open(new TradeDeed((TradeAct)99, 0, "", 0, 0, 0, 0).Pack(), out _));
    }

    sealed class Machine
    {
        public string me;
        public int most;
        public CrewAsks sees;
        public readonly Queue<(int at, string text)> hears = new();
        public readonly Queue<(int at, string deed)> sends = new();
        public int lastHeard, lastSent;
    }

    [Test]
    public void TenThousandClosingsOfThreeMachinesOneOfThemSlowLoseAndMakeNoCoin([Values(1, 2, 3)] int seed)
    {
        var host = With(300, 211, 57);
        host.Advance(HomeBoardTests.At(0));
        var job = new Ask { id = "hand/0/5", archetype = "hand", giver = HomeSea.Home, offered = 0.0 };
        job.steps.Add(new AskStep { kind = DeedKind.Gave, what = "flax", where = HomeSea.Home, need = 1 });
        job.reward.coins = 8;
        host.hands.Lay(0, new[] { job });
        long coins = host.Coins;
        double now = HomeBoardTests.At(0);
        var machines = Crew.Select((n, i) => new Machine { me = n, most = i switch { 0 => 0, 1 => 3, _ => 40 }, sees = host }).ToArray();
        int Drawn(int step, int slot, int of) => Mathf.Min(of - 1, (int)(Seeded.Unit(seed, step, slot) * of));
        var done = new Dictionary<TradeAct, int>();
        int refused = 0;
        void Hear(int step)
        {
            foreach (var m in machines)
            {
                while (m.sends.Count > 0 && m.sends.Peek().at <= step)
                {
                    Assert.IsTrue(TradeDeed.Open(m.sends.Dequeue().deed, out var deed));
                    var did = TradeRound.Do(host, deed, m.me, now);
                    if (did.done) done[deed.act] = (done.TryGetValue(deed.act, out int n) ? n : 0) + 1;
                    else refused++;
                    Assert.AreEqual(coins, host.Coins, $"step {step}: {did.said}");
                    Assert.IsTrue(host.hoards.Kept().Concat(host.economy.lying).Concat(host.hands.purses.Values).All(h => h.coins >= 0), $"step {step}");
                }
                string text = null;
                while (m.hears.Count > 0 && m.hears.Peek().at <= step) text = m.hears.Dequeue().text;
                if (text == null) continue;
                Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, 1, host.sea, out m.sees));
                Assert.AreEqual(coins, m.sees.Coins, "nobody ever sees a coin too many or too few");
            }
        }
        void Tell(int step)
        {
            string text = AsksSaved.Write(host, true);
            foreach (var m in machines.Skip(1))
            {
                m.lastHeard = Mathf.Max(m.lastHeard, step + 1 + Drawn(step, 90 + m.most, m.most));
                m.hears.Enqueue((m.lastHeard, text));
            }
        }
        const int moves = 10000;
        for (int step = 0; step < moves; step++)
        {
            var m = machines[Drawn(step, 1, 3)];
            string friend = Crew[Drawn(step, 2, 3)];
            int box = 1 + Drawn(step, 3, 2);
            var act = Drawn(step, 4, 12) switch { 0 or 1 or 2 => TradeAct.FromPalm, 3 or 4 => TradeAct.Fill, 5 or 6 => TradeAct.Pour, 7 => TradeAct.Lid, 8 => TradeAct.Gift, 9 => TradeAct.Coins, 10 => TradeAct.Hand, _ => TradeAct.BuyFromPalm };
            TradeDeed deed;
            if (act == TradeAct.BuyFromPalm)
            {
                var offers = m.sees.stall.ForSale();
                if (offers.Count == 0) continue;
                deed = TradeDeed.Of(act, HomeSea.Home, offers[Drawn(step, 5, offers.Count)], 1);
            }
            else if (act == TradeAct.Coins)
            {
                if (m.sees.hoards.piles.Count == 0) continue;
                deed = new TradeDeed(act, 0, "", m.sees.hoards.piles[0].number, 0, 0, 1);
            }
            else deed = new TradeDeed(act, box, act == TradeAct.FromPalm ? friend : act == TradeAct.Hand ? "hand/0/5" : "", act == TradeAct.Gift ? 5 : 0, 0, 0, 1);
            m.lastSent = Mathf.Max(m.lastSent, step + Drawn(step, 6, m.most + 1));
            m.sends.Enqueue((m.lastSent, deed.Pack()));
            if (step % 7 == 0)
            {
                string opens = Crew[Drawn(step, 7, 3)];
                if (!host.hoards.open.Remove(opens)) host.hoards.open.Add(opens);
            }
            if (step % 97 == 0) host.hoards.Lid(box, false);
            if (step % 301 == 0) host.hoards.WashedUp(Crew[Drawn(step, 8, 3)], Beach);
            if (step % 5 == 0) host.hands.Purse(5).MoveCoins(host.Purse(Crew[Drawn(step, 9, 3)]), host.hands.Purse(5).coins, "back again");
            if (step % 5 == 2) host.Home.chest.MoveCoins(host.Purse(Crew[Drawn(step, 10, 3)]), Mathf.Min(48, host.Home.chest.coins / 40), "earned again");
            if (step % 500 == 0) host.hands.Give(5, "flax", now, now);
            Hear(step);
            if (step % 4 == 0) Tell(step);
        }
        Tell(moves);
        Hear(moves + 200);
        Tell(moves + 200);
        Hear(moves + 400);
        string last = AsksSaved.Write(host, true);
        foreach (var m in machines) Assert.AreEqual(last, AsksSaved.Write(m.sees, true), m.me);
        TestContext.Out?.WriteLine($"{string.Join(", ", done.Select(d => $"{d.Key} {d.Value}"))}; {refused} hands closed too late or on nothing; {coins} bronze from first to last");
        Assert.IsTrue(done[TradeAct.FromPalm] > 300 && done[TradeAct.Fill] > 100 && done[TradeAct.Pour] > 100 && done[TradeAct.Gift] > 100 && refused > 1000);
    }
}
