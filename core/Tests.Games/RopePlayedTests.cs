// Hold the rope played as the game plays it, with no Unity (brief 389): two machines, the one that decides and a friend's that hears of it a tenth of a second late, bodies that stand and walk on the boards by the rule's own feet. It goes well, and there is water and a thread; the rope is let go, and she is there again the next day; the friend goes out on the beam and comes in; whoever holds, or whoever is out, goes away in the middle; somebody comes half way; nobody comes. After every one of them the next day is right.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RopePlayedTests
{
    const float Dt = 1f / 30f, Late = 0.1f, Told = 0.1f, Noon = 12f;

    sealed class Body
    {
        public int who;
        public float aside, back = 1.4f, yaw = Mathf.PI, high;
        public bool left, right, sits, leans, crouches, gone;
        public int go;
        public Vector2 wants;
        public bool braces = true, letsGo, plays;
        public float gives = 0.9f;
        bool easing;
        int felt;
        float due;

        public RopeOne One => new() { who = who, aside = aside, back = back, yaw = yaw, high = high };

        public RopeHands Hands => (left ? RopeHands.Left : 0) | (right ? RopeHands.Right : 0) | (leans ? RopeHands.Leans : 0) | (sits ? RopeHands.Sits : 0) | (crouches ? RopeHands.Crouches : 0) | (go > 0 ? RopeHands.Out : go < 0 ? RopeHands.In : 0);

        public void Closes(bool on) => left = right = on;

        public void Holds(RopeKeeping k)
        {
            var r = k.round;
            wants = Vector2.zero;
            if (letsGo && r.stage is RopeStage.Slips or RopeStage.Hangs or RopeStage.Caught && (r.drop > 0f || r.stage == RopeStage.Caught))
            {
                Closes(false);
                return;
            }
            if (r.stage >= RopeStage.Thread && r.stage != RopeStage.Caught)
            {
                Closes(false);
                return;
            }
            left = true;
            if (braces && r.stage is RopeStage.Leans or RopeStage.Slips) wants = Vector2.up;
            sits = braces && (r.stage is RopeStage.Hangs or RopeStage.Climbs || r.stage == RopeStage.Slips && r.drop > 0.3f) || sits && !braces;
            right = true;
            if (r.stage != RopeStage.Goes && r.stage != RopeStage.Leans)
            {
                (easing, due, felt) = (false, 0f, r.tugs);
                return;
            }
            if ((r.tugs >= felt + 2 && r.word == 2 || r.outer >= 0 && r.stage == RopeStage.Goes && r.Slack < 0.06f) && !easing)
            {
                due += Dt;
                if (due > 0.35f) (easing, felt) = (true, r.tugs);
            }
            else if (r.word == 1) felt = r.tugs;
            if (!easing) return;
            right = false;
            if (r.Slack < gives) return;
            easing = false;
            due = 0f;
        }

        public void IsOut(RopeKeeping k)
        {
            var r = k.round;
            crouches = r.gust.Coming;
            go = r.stage == RopeStage.Returns ? -1 : 1;
            Closes(r.stage is RopeStage.Goes or RopeStage.Leans or RopeStage.Hangs or RopeStage.Climbs && !crouches);
        }
    }

    sealed class Street
    {
        public readonly RopeKeeping host = new(0), friends = new(0);
        public readonly List<Body> bodies = new();
        readonly Queue<(float at, Action does)> post = new();
        public float clock, hour = Noon, told, deepest;
        public int day, sent;
        public readonly List<RopeStage> stages = new();

        public Street(int many)
        {
            for (int i = 0; i < many; i++) bodies.Add(new Body { who = i, aside = i * 0.9f, back = 1.4f + i * 0.5f, plays = true });
        }

        public RopeRound Round => host.round;

        List<RopeOne> Seen => bodies.Where(b => !b.gone).Select(b => b.One).ToList();

        public void Step()
        {
            clock += Dt;
            for (int n = post.Count; n > 0; n--)
            {
                var (at, does) = post.Dequeue();
                if (at <= clock) does();
                else post.Enqueue((at, does));
            }
            foreach (var b in bodies.Where(b => !b.gone))
            {
                var k = b.who == 0 ? host : friends;
                if (b.plays && k.Out(b.who)) b.IsOut(k);
                else if (b.plays && k.round.Holder(b.who) != null) b.Holds(k);
                var by = k.Walks(b.One, b.wants, b.sits, Dt, out b.leans);
                if (k.DraggedDown(b.who)) b.sits = true;
                b.aside += by.x * Dt;
                b.back = Mathf.Max(0.35f, b.back + by.y * Dt);
                var hands = b.Hands;
                k.Hand(b.who, hands);
                if (b.who != 0) post.Enqueue((clock + Late, () => host.Hand(b.who, hands)));
            }
            host.Step(Dt, day, hour, Seen);
            deepest = Mathf.Max(deepest, Round.drop);
            if (stages.Count == 0 || stages[^1] != Round.stage) stages.Add(Round.stage);
            friends.Follows(Dt, 1);
            if (bodies.Count < 2 || clock < told) return;
            told = clock + Told;
            var text = host.Told();
            sent = Mathf.Max(sent, text.Length);
            post.Enqueue((clock + Late, () => Assert.IsTrue(friends.Hears(text))));
        }

        public void Until(Func<bool> then, float most = 420f)
        {
            for (float from = clock; !then(); Step()) Assert.Less(clock - from, most, $"never came to it: {Round.stage} since {Round.since:0.0}, out {Round.outBy:0.0}, slack {Round.Slack:0.00}, {string.Join(" ", stages)}");
        }

        public void Waits(float s)
        {
            for (float t = 0f; t < s; t += Dt) Step();
        }

        public void Takes(Body b)
        {
            Until(() => Round.stage == RopeStage.Offers);
            Waits(1f);
            b.Closes(true);
            Until(() => Round.Holder(b.who) != null, 2f);
        }

        public void Nights(int days = 1)
        {
            (day, hour) = (day + days, Noon);
            Step();
        }

        public void SheTiesHerselfOnAgain()
        {
            Assert.AreEqual(RopeStage.Ties, Round.stage);
            Assert.AreEqual(0f, Round.water);
            Assert.AreEqual(0f, Round.hung);
            Assert.AreEqual(0, Round.holders.Count);
            Assert.AreEqual(-1, Round.outer);
            foreach (var b in bodies)
            {
                b.Closes(false);
                b.sits = false;
                (b.aside, b.back) = (b.who * 0.9f, 1.4f + b.who * 0.5f);
            }
            Until(() => Round.stage == RopeStage.Offers, 15f);
        }
    }

    [Test]
    public void HeldThereIsWaterAndAThreadAndTheNextDaysItRunsStill()
    {
        var s = new Street(1);
        s.Takes(s.bodies[0]);
        s.Until(() => s.Round.stage == RopeStage.Done);
        Assert.IsTrue(s.Round.held);
        Assert.Less(s.deepest, RopeRound.Second - 0.5f, "who stands far back is dragged to the kerb, and holds there");
        CollectionAssert.AreEquivalent(new[] { 0 }, s.host.threads);
        float water = s.Round.water;
        s.Waits(5f);
        Assert.Greater(s.Round.water, water);
        Assert.IsNull(s.host.Reaches(s.bodies[0].One));
        s.Nights();
        Assert.AreEqual(RopeStage.Done, s.Round.stage);
        Assert.AreEqual(1f, s.Round.hung);
        s.Nights(RopeKeeping.Runs);
        s.SheTiesHerselfOnAgain();
        CollectionAssert.AreEquivalent(new[] { 0 }, s.host.threads, "the thread is kept");
    }

    [Test]
    public void WhoSitsAtTheKerbHoldsHerNearTheBeam()
    {
        var s = new Street(1);
        var me = s.bodies[0];
        (me.back, me.sits, me.braces) = (0.5f, true, false);
        s.Takes(me);
        s.Until(() => s.Round.stage == RopeStage.Done);
        Assert.Less(s.deepest, 1.6f);
        Assert.AreEqual(0.5f, me.back, 0.1f);
    }

    [Test]
    public void LetGoSheLooksAndSitsAndIsThereAgainTheNextDay()
    {
        var s = new Street(1);
        s.bodies[0].letsGo = true;
        s.Takes(s.bodies[0]);
        s.Until(() => s.Round.stage == RopeStage.Sits);
        CollectionAssert.IsSubsetOf(new[] { RopeStage.Caught, RopeStage.Alone, RopeStage.Coils, RopeStage.Stares }, s.stages);
        Assert.AreEqual(RopeRound.Second, s.deepest, 0.05f);
        Assert.IsEmpty(s.host.threads);
        var me = s.bodies[0];
        me.plays = false;
        (me.aside, me.back, me.yaw) = (-1f, 1.4f, Mathf.PI);
        me.Closes(false);
        s.Step();
        Assert.IsNotNull(s.host.Reaches(me.One));
        me.Closes(true);
        s.Step();
        Assert.AreEqual(RopeStage.Tomorrow, s.Round.stage);
        s.Waits(60f);
        Assert.AreEqual(RopeStage.Tomorrow, s.Round.stage, "tomorrow is a day away");
        s.Nights();
        s.SheTiesHerselfOnAgain();
    }

    [Test]
    public void LetGoAndNotAskedSheIsThereAgainTheNextDayToo()
    {
        var s = new Street(1);
        s.bodies[0].letsGo = true;
        s.Takes(s.bodies[0]);
        s.Until(() => s.Round.stage == RopeStage.Sits);
        s.Nights();
        s.SheTiesHerselfOnAgain();
    }

    [Test]
    public void AFriendGoesOutInHerSteadAndBothWearTheThread()
    {
        var s = new Street(2);
        s.Takes(s.bodies[0]);
        s.Until(() => s.friends.HoldsOutTheLoop, 20f);
        var f = s.bodies[1];
        f.plays = false;
        (f.aside, f.back) = (0.3f, 2.2f);
        Assert.IsNotNull(s.friends.Reaches(f.One));
        f.Closes(true);
        s.Until(() => s.friends.Out(1), 2f);
        f.plays = true;
        s.Until(() => s.Round.stage == RopeStage.Done);
        CollectionAssert.AreEquivalent(new[] { 0, 1 }, s.host.threads);
        s.Waits(0.5f);
        CollectionAssert.AreEquivalent(new[] { 0, 1 }, s.friends.threads);
        CollectionAssert.Contains(s.stages, RopeStage.Slips);
        s.Nights(RopeKeeping.Runs);
        s.SheTiesHerselfOnAgain();
    }

    [Test]
    public void TwoHoldAndTheLoadIsShared()
    {
        var s = new Street(2);
        s.Takes(s.bodies[0]);
        var f = s.bodies[1];
        (f.aside, f.back) = (0.5f, 2.6f);
        s.Until(() => s.Round.stage == RopeStage.Goes && s.Round.outBy > 0.2f);
        f.Closes(true);
        s.Until(() => s.Round.holders.Count == 2, 2f);
        s.Until(() => s.Round.stage == RopeStage.Done);
        Assert.Less(s.deepest, 1.6f);
        CollectionAssert.AreEquivalent(new[] { 0, 1 }, s.host.threads);
    }

    [TestCase(RopeStage.Goes)]
    [TestCase(RopeStage.Slips)]
    [TestCase(RopeStage.Climbs)]
    [TestCase(RopeStage.Rests)]
    public void WhoHoldsGoesAwayInTheMiddleAndSheComesInByHerself(RopeStage at)
    {
        var s = new Street(2);
        var f = s.bodies[1];
        s.bodies[0].back = 5f;
        s.bodies[0].aside = 4f;
        s.Takes(f);
        s.Until(() => s.Round.stage == at && (at != RopeStage.Goes || s.Round.outBy > 1f));
        f.gone = true;
        s.Until(() => s.Round.stage == RopeStage.Sits, 120f);
        Assert.IsEmpty(s.host.threads);
        Assert.AreEqual(0, s.Round.holders.Count);
        s.Nights();
        s.SheTiesHerselfOnAgain();
    }

    [Test]
    public void SomebodyElseClosesAHandOnTheRopeThatLiesThere()
    {
        var s = new Street(2);
        var f = s.bodies[1];
        s.bodies[0].aside = 4f;
        s.bodies[0].back = 5f;
        s.Takes(f);
        s.Until(() => s.Round.stage == RopeStage.Goes && s.Round.outBy > 1f);
        f.gone = true;
        s.Waits(6f);
        Assert.IsTrue(s.Round.lies);
        var me = s.bodies[0];
        (me.aside, me.back) = (0.2f, 1.4f);
        Assert.IsNotNull(s.host.Reaches(me.One));
        me.Closes(true);
        s.Until(() => s.Round.stage == RopeStage.Done);
        CollectionAssert.Contains(s.host.threads, 0);
    }

    [TestCase(RopeStage.Goes)]
    [TestCase(RopeStage.Leans)]
    [TestCase(RopeStage.Hangs)]
    [TestCase(RopeStage.Returns)]
    public void WhoIsOutGoesAwayAndSheTakesTheirPlaceOnTheBoards(RopeStage at)
    {
        var s = new Street(2);
        s.Takes(s.bodies[0]);
        s.Until(() => s.friends.HoldsOutTheLoop, 20f);
        var f = s.bodies[1];
        (f.aside, f.back) = (0.3f, 2.2f);
        f.plays = false;
        f.Closes(true);
        s.Until(() => s.friends.Out(1), 2f);
        f.plays = true;
        s.Until(() => s.Round.stage == at && (at != RopeStage.Goes || s.Round.outBy > 1f));
        f.gone = true;
        s.Step();
        Assert.AreEqual(-1, s.Round.outer);
        Assert.AreEqual(0f, s.Round.drop);
        Assert.AreEqual(RopeRound.Boards, s.Round.outBy, 0.05f, "nobody is put out on the beam in their place");
        s.Until(() => s.Round.stage == RopeStage.Done);
        s.Nights(RopeKeeping.Runs);
        s.SheTiesHerselfOnAgain();
    }

    [Test]
    public void WhoComesHalfWaySeesItAsItIs()
    {
        var s = new Street(1);
        s.Takes(s.bodies[0]);
        s.Until(() => s.Round.stage == RopeStage.Hangs);
        var late = new RopeKeeping(0);
        Assert.IsTrue(late.Hears(s.host.Told()));
        CollectionAssert.AreEqual(s.host.Told(), late.Told());
        Assert.AreEqual(s.host.Her, late.Her);
        Assert.IsTrue(late.Holds(0));
        Assert.IsFalse(late.Hears(new[] { 1f, 2f, float.NaN }));
        Assert.IsFalse(late.Hears(s.host.Told().Skip(1).ToArray()));
    }

    [Test]
    public void NobodyComesAndNothingIsDone()
    {
        var s = new Street(1);
        var me = s.bodies[0];
        (me.aside, me.back) = (30f, 3f);
        for (int d = 0; d < 3; d++)
        {
            for (float h = 5f; h < 22f; h += 0.5f)
            {
                s.hour = h;
                s.Waits(2f);
                Assert.AreEqual(RopeStage.Ties, s.Round.stage);
            }
            s.Nights();
        }
        s.SheTiesHerselfOnAgain();
        (me.aside, me.back) = (30f, 3f);
        s.Waits(RopeKeeping.GoesHome + 2f);
        Assert.AreEqual(RopeStage.Ties, s.Round.stage, "who walks on leaves her to begin anew with the next");
    }

    [Test]
    public void ByNightSheIsNotThereButWhatIsBegunIsEnded()
    {
        var s = new Street(1) { hour = 21f };
        s.Waits(20f);
        Assert.AreEqual(RopeStage.Ties, s.Round.stage);
        Assert.IsFalse(s.host.Works(21f));
        s.hour = 18.4f;
        s.Takes(s.bodies[0]);
        s.hour = 19f;
        s.Until(() => s.Round.stage == RopeStage.Done);
        Assert.IsTrue(s.host.Works(2f), "the water runs by night");
    }

    [Test]
    public void ADayThatBeginsInTheMiddleOfItWaitsForItsEnd()
    {
        var s = new Street(1);
        s.Takes(s.bodies[0]);
        s.Until(() => s.Round.stage == RopeStage.Hangs);
        s.Nights();
        Assert.AreEqual(RopeStage.Hangs, s.Round.stage);
        s.Until(() => s.Round.stage == RopeStage.Done);
        Assert.AreEqual(1f, s.Round.hung);
    }

    [Test]
    public void WhoWalksAwayWithItLetsGoOfIt()
    {
        var s = new Street(1);
        s.Takes(s.bodies[0]);
        s.Until(() => s.Round.stage == RopeStage.Goes);
        s.bodies[0].aside = 12f;
        s.Step();
        Assert.IsNull(s.Round.Holder(0));
        Assert.IsFalse(s.host.Tied(0));
    }

    [Test]
    public void AFriendsOwnFeetFollowTheRopeWithoutWaitingForTheHost()
    {
        var s = new Street(2);
        var f = s.bodies[1];
        (s.bodies[0].aside, s.bodies[0].back) = (4f, 5f);
        f.braces = false;
        s.Takes(f);
        float from = f.back, last = f.back, most = 0f;
        while (s.Round.stage != RopeStage.Hangs)
        {
            s.Step();
            most = Mathf.Max(most, Mathf.Abs(f.back - last) / Dt);
            last = f.back;
        }
        Assert.Less(f.back, from - 0.2f, "upright one is dragged toward the kerb");
        Assert.LessOrEqual(most, HeldRope.SlidesMost + 0.01f);
        TestContext.Out?.WriteLine($"told {s.sent} numbers at most");
        Assert.Less(s.sent, 80);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void WhoeverTheLineBreaksForIsNotOnTheHostsEndOfTheRope(bool friendOut)
    {
        const int host = 0, friend = 1, alone = 0;
        var k = new RopeKeeping(0);
        k.round.stage = RopeStage.Goes;
        k.round.outBy = 2f;
        k.round.outer = friendOut ? friend : host;
        k.round.holders.Add(new RopeHolder { id = friendOut ? host : friend, left = true, right = true });
        k.threads.Add(host);
        k.Becomes(friend, alone);
        Assert.AreEqual(friendOut, k.Out(alone), "out on the beam only if one was");
        Assert.AreEqual(!friendOut, k.Holds(alone), "the rope in one's hands only if it was");
        Assert.IsEmpty(k.threads, "the host's thread");
        k.Step(Dt, 0, Noon, new List<RopeOne> { new() { who = alone, back = 1.4f, yaw = Mathf.PI } });
        Assert.LessOrEqual(k.round.holders.Count, 1);
    }

    [Test]
    public void TheGutterHangsItsThreeDaysAndAThreadIsKnownAgainAfterTheGameWasClosed()
    {
        var k = new RopeKeeping(4) { hungOn = 4 };
        k.threads.UnionWith(new[] { 0, 1 });
        k.Knows(0, "host");
        k.Knows(1, "player 77");
        k.Knows(2, "player 12");
        string saved = k.Saved();
        var crew = new List<RopeOne>();
        var again = new RopeKeeping(9);
        again.Opens(saved, 5);
        Assert.IsTrue(again.Hung && again.round.stage == RopeStage.Done);
        again.Knows(0, "host");
        again.Knows(6, "player 77");
        again.Knows(3, "player 12");
        CollectionAssert.AreEquivalent(new[] { 0, 6 }, again.threads, "a friend comes back under another number");
        Assert.AreEqual(saved, again.Saved());
        again.Step(Dt, 6, Noon, crew);
        Assert.IsTrue(again.Hung);
        again.Step(Dt, 4 + RopeKeeping.Runs, Noon, crew);
        Assert.IsFalse(again.Hung);
        var late = new RopeKeeping(0);
        late.Opens(saved, 20);
        Assert.IsFalse(late.Hung, "days went by");
        late.Knows(1, "player 77");
        CollectionAssert.AreEquivalent(new[] { 1 }, late.threads, "the thread stays");
        late.Opens("", 20);
        late.Knows(1, "player 77");
        Assert.IsEmpty(late.threads, "an older save has none");
        Assert.IsEmpty(late.Saved());
        var goes = new RopeKeeping(20);
        goes.GoesOnFrom(again);
        goes.Knows(8, "player 77");
        CollectionAssert.Contains(goes.threads, 8);
    }
}
