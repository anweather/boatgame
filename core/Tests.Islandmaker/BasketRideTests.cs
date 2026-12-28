// The basket ridden as the game rides it, with no Unity: two machines, the one that decides and a friend's that hears of it a tenth of a second late, each carrying its own player with its own basket. A hand on the brake sets it going; one hand brings it in gently, both stop it; let run it breaks the barrel and another is put up; a friend's hand adds to one's own; whoever goes away half way leaves nobody hanging; an empty basket comes to whoever waits and does not come down on anybody; the next one is there when one steps out.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BasketRideTests
{
    const float Dt = 1f / 30f, Late = 0.1f, Every = 0.1f;

    sealed class Body
    {
        public int who, basket = -1, hands;
        public Vector3 feet;
        public bool gone;
    }

    sealed class Mountain
    {
        public readonly BasketRides host = new(), friends = new();
        public readonly List<Body> bodies = new();
        readonly List<BasketOne> known = new();
        readonly Queue<(float at, Action does)> post = new();
        public float clock, told, fastest, apart, jumped;

        public Mountain(int many, Vector3 at)
        {
            for (int i = 0; i < many; i++) bodies.Add(new Body { who = i, feet = at + new Vector3(0.4f * i, 0f, 0f) });
        }

        BasketRides Of(Body b) => b.who == 0 ? host : friends;

        public void Step()
        {
            clock += Dt;
            for (int n = post.Count; n > 0; n--)
            {
                var (at, does) = post.Dequeue();
                if (at <= clock) does();
                else post.Enqueue((at, does));
            }
            var was = bodies.Select(b => b.basket < 0 ? Vector3.zero : Of(b).all[b.basket].Basket).ToArray();
            host.Step(Dt, known);
            friends.Follows(Dt);
            for (int i = 0; i < bodies.Count; i++)
            {
                var b = bodies[i];
                if (b.basket >= 0) b.feet += Of(b).all[b.basket].Basket - was[i];
                b.basket = Of(b).In(b.feet);
                var one = new BasketOne { who = b.who, basket = b.basket, hands = b.hands, feet = b.feet };
                bool gone = b.gone;
                void Heard()
                {
                    known.RemoveAll(o => o.who == one.who);
                    if (!gone) known.Add(one);
                }
                if (b.who == 0) Heard();
                else post.Enqueue((clock + Late, Heard));
            }
            foreach (var r in host.all.Where(r => r.stage == BasketStage.Runs)) fastest = Mathf.Max(fastest, Mathf.Abs(r.lift.pace));
            for (int i = 0; i < host.all.Length; i++) apart = Mathf.Max(apart, Mathf.Abs(host.all[i].lift.climbed - friends.all[i].lift.climbed));
            if (clock < told) return;
            told = clock + Every;
            var text = host.Told();
            post.Enqueue((clock + Late, () => Assert.IsTrue(friends.Hears(text))));
        }

        public void Waits(float s)
        {
            for (float t = 0f; t < s; t += Dt) Step();
        }

        public float Until(Func<bool> then, float most = 600f)
        {
            float from = clock;
            for (; !then(); Step()) Assert.Less(clock - from, most, string.Join("; ", host.all.Select(r => $"{r.stage} {r.lift.climbed:0} at {r.lift.pace:0.0}")));
            return clock - from;
        }

        public void StepsIn(Body b, int basket)
        {
            b.feet = Of(b).all[basket].Basket + new Vector3(b.who == 0 ? -0.4f : 0.4f, 0f, 0f);
            Waits(0.3f);
        }
    }

    static void EasesIn(Mountain m, Body b, BasketRide r) => b.hands = r.Left < BasketRide.WarnsAt ? 1 : 0;

    [Test]
    public void AHandOnTheBrakeSetsItGoingAndOneHandBringsItIn([Values(0, 1, 2)] int which)
    {
        var m = new Mountain(1, PeakPitch.All[which].foot);
        var (me, r) = (m.bodies[0], m.host.all[which]);
        m.Waits(5f);
        Assert.AreEqual(BasketStage.Waits, r.stage, "it waits for a hand");
        me.hands = 1;
        m.Waits(0.5f);
        Assert.AreEqual(BasketStage.Fills, r.stage);
        me.hands = 0;
        float took = m.Until(() =>
        {
            EasesIn(m, me, r);
            return r.AtHead;
        });
        Assert.AreEqual(CloudPeakLift.End.Lands, r.ended, "one hand from the bell on is enough");
        m.Waits(3f);
        Assert.AreEqual(BasketStage.Waits, r.stage, "a hand still closed does not send it down again");
        Assert.That(m.fastest, Is.InRange(5f, 8f));
        Assert.Less(took, 210f);
        Assert.Less((me.feet - r.pitch.head).magnitude, 1.5f, "carried all the way");
        TestContext.Out?.WriteLine($"{r.pitch.name}: {r.lift.length:0} m in {took:0} s, {m.fastest:0.0} m/s at most");
    }

    [Test]
    public void DownAgainAndLandedGently([Values(0, 1, 2)] int which)
    {
        var m = new Mountain(1, PeakPitch.All[which].head);
        var (me, r) = (m.bodies[0], m.host.all[which]);
        m.Until(() => r.AtHead && r.stage == BasketStage.Waits, 160f);
        m.StepsIn(me, which);
        me.hands = 1;
        m.Waits(0.5f);
        m.Until(() =>
        {
            EasesIn(m, me, r);
            return r.AtFoot;
        });
        Assert.AreEqual(CloudPeakLift.End.Lands, r.ended);
        Assert.Less((me.feet - r.pitch.foot).magnitude, 1.5f);
    }

    [Test]
    public void BothHandsStopItInTheMiddleAndItGoesOn()
    {
        var m = new Mountain(1, PeakPitch.All[0].foot);
        var (me, r) = (m.bodies[0], m.host.all[0]);
        me.hands = 1;
        m.Waits(0.5f);
        me.hands = 0;
        m.Until(() => r.lift.climbed > 200f);
        me.hands = 2;
        float stops = m.Until(() => r.lift.pace == 0f, 10f);
        Assert.Less(stops, 5f);
        float at = r.lift.climbed;
        m.Waits(20f);
        Assert.AreEqual(at, r.lift.climbed, 0.01f, "it hangs as long as one holds it");
        me.hands = 0;
        m.Until(() => r.lift.climbed > at + 50f, 30f);
    }

    [Test]
    public void LetRunTheBarrelBreaksNobodyIsHurtAndAnotherIsPutUp()
    {
        var m = new Mountain(1, PeakPitch.All[0].foot);
        var (me, r) = (m.bodies[0], m.host.all[0]);
        me.hands = 1;
        m.Waits(0.3f);
        me.hands = 0;
        bool warned = false;
        m.Until(() =>
        {
            warned |= r.Warns;
            return r.AtHead;
        });
        Assert.IsTrue(warned, "one is told in time");
        Assert.AreEqual(CloudPeakLift.End.StovesTheBarrel, r.ended);
        Assert.AreEqual(BasketStage.Mends, r.stage);
        Assert.IsFalse(r.Shut, "the bar is open");
        m.Waits(BasketRide.MendsFor + 1f);
        Assert.AreEqual(BasketStage.Waits, r.stage);
    }

    [Test]
    public void AFriendsHandAddsToOnesOwnGoingDown()
    {
        float Paces(int mine, int theirs)
        {
            var r = new BasketRide(PeakPitch.All[2]);
            r.lift.climbed = r.lift.length;
            var crew = Enumerable.Range(0, 4).Select(i => new BasketOne { who = i, basket = 0, feet = r.Basket }).ToList();
            r.Step(Dt, 0, crew);
            crew[0] = new BasketOne { who = 0, basket = 0, hands = 1, feet = r.Basket };
            for (float t = 0f; t < 60f; t += Dt)
            {
                r.Step(Dt, 0, crew);
                if (r.stage == BasketStage.Runs) (crew[0], crew[1]) = (new BasketOne { who = 0, basket = 0, hands = mine }, new BasketOne { who = 1, basket = 0, hands = theirs });
            }
            return Mathf.Abs(r.lift.pace);
        }
        float none = Paces(0, 0), one = Paces(1, 0), both = Paces(1, 1), stopped = Paces(2, 0);
        Assert.Greater(none, 8f);
        Assert.Greater(one, 5f, "one hand is too few for four");
        Assert.Less(both, 3f, "a friend's hand is what it wants");
        Assert.AreEqual(0f, stopped, 0.01f);
    }

    [Test]
    public void WhoBrakesGoesAwayAndTheOtherComesUpAllTheSame()
    {
        var m = new Mountain(2, PeakPitch.All[0].foot);
        var (me, f, r) = (m.bodies[0], m.bodies[1], m.host.all[0]);
        f.hands = 2;
        m.Until(() => r.stage == BasketStage.Runs, 20f);
        f.hands = 0;
        m.Until(() => r.lift.climbed > 300f);
        f.hands = 2;
        m.Until(() => r.lift.pace == 0f, 10f);
        Assert.AreEqual(2, r.lift.riders);
        f.gone = true;
        m.Until(() => r.lift.climbed > 350f, 30f);
        Assert.AreEqual(1, r.lift.riders);
        m.Until(() =>
        {
            me.hands = r.Left > BasketRide.WarnsAt ? 0 : Mathf.Abs(r.lift.pace) > 3f ? 2 : 1;
            return r.AtHead;
        });
        Assert.AreNotEqual(CloudPeakLift.End.StovesTheBarrel, r.ended, "the water was let in for two, and still one can bring it in");
    }

    [Test]
    public void WhoRidesAloneGoesAwayAndTheBasketComesHome()
    {
        var m = new Mountain(2, PeakPitch.All[0].foot);
        var (me, f, r) = (m.bodies[0], m.bodies[1], m.host.all[0]);
        me.feet = r.pitch.foot + new Vector3(-6f, 0f, 4f);
        f.hands = 1;
        m.Until(() => r.lift.climbed > 300f);
        f.gone = true;
        m.Until(() => r.AtFoot && r.stage == BasketStage.Waits, 90f);
        Assert.AreEqual(CloudPeakLift.End.Lands, r.ended);
    }

    [Test]
    public void AFriendsMachineShowsTheSameBasketAndCarriesThemSmoothly()
    {
        var m = new Mountain(2, PeakPitch.All[1].foot);
        var (me, f, r) = (m.bodies[0], m.bodies[1], m.host.all[1]);
        me.hands = 1;
        m.Waits(0.4f);
        me.hands = 0;
        float last = 0f, most = 0f;
        m.Until(() =>
        {
            EasesIn(m, me, r);
            float now = m.friends.all[1].lift.climbed;
            if (r.stage == BasketStage.Runs) most = Mathf.Max(most, Mathf.Abs(now - last));
            last = now;
            return r.AtHead;
        });
        m.Waits(1f);
        Assert.Less(most / Dt, BasketRide.Brisk * 2f, "no leap on the friend's screen");
        Assert.Less(m.apart, 2.5f);
        Assert.IsTrue(m.friends.all[1].AtHead);
        Assert.AreEqual(1, m.friends.In(f.feet));
    }

    [Test]
    public void AnEmptyBasketComesToWhoWaitsAndStopsOverWhoStandsUnderIt()
    {
        var m = new Mountain(1, PeakPitch.All[0].head);
        var (me, r) = (m.bodies[0], m.host.all[0]);
        me.feet = r.pitch.head + new Vector3(0f, 0f, 10f);
        m.Until(() => r.AtHead, 100f);
        me.feet = r.pitch.foot;
        m.Waits(120f);
        Assert.AreEqual(BasketRide.Under, r.lift.climbed, 0.5f, "over one's head and no lower");
        me.feet += new Vector3(-5f, 0f, 0f);
        m.Until(() => r.AtFoot, 20f);
    }

    [Test]
    public void TheNextBasketIsThereWhenOneStepsOut()
    {
        var m = new Mountain(1, PeakPitch.All[0].head + new Vector3(0f, 0f, 10f));
        var (me, first, next) = (m.bodies[0], m.host.all[0], m.host.all[1]);
        next.lift.climbed = next.lift.length;
        me.feet = first.pitch.foot;
        me.hands = 1;
        m.Waits(0.4f);
        me.hands = 0;
        m.Until(() =>
        {
            EasesIn(m, me, first);
            return first.AtHead;
        });
        Assert.IsTrue(next.AtFoot);
        Assert.AreEqual(BasketStage.Waits, next.stage);
    }

    [Test]
    public void WhoComesHalfWaySeesItAsItIsAndNonsenseIsNotHeard()
    {
        var m = new Mountain(1, PeakPitch.All[0].foot);
        m.bodies[0].hands = 1;
        m.Until(() => m.host.all[0].lift.climbed > 100f);
        var late = new BasketRides();
        Assert.IsTrue(late.Hears(m.host.Told()));
        CollectionAssert.AreEqual(m.host.Told(), late.Told());
        Assert.IsFalse(late.Hears(m.host.Told().Skip(1).ToArray()));
        Assert.IsFalse(late.Hears(m.host.Told().Select((v, i) => i == 3 ? float.NaN : v).ToArray()));
        Assert.IsFalse(late.Hears(null));
    }

    [Test]
    public void WhoeverIsSavedInABasketStandsOnTheNearestLandingWhenItIsOpenedAgain()
    {
        var rides = new BasketRides();
        var ends = new[] { PeakStops.HarbourKey, PeakStops.LowKey, PeakStops.HighKey }.Select(PeakStops.Of).ToArray();
        for (int i = 0; i < rides.all.Length; i++)
            foreach (float share in new[] { 0f, 0.2f, 0.49f, 0.6f, 0.99f, 1f })
            {
                var r = rides.all[i];
                r.lift.climbed = r.lift.length * share;
                Assert.IsTrue(rides.NearestLanding(r.Basket + new Vector3(0.3f, 0f, -0.2f)) is { }, $"{r.pitch.name} at {share}");
                Assert.IsTrue(rides.NearestLanding(r.pitch.BasketAt(Mathf.Max(0f, r.lift.climbed - 1.5f))) is { }, "a friend who trails a little");
                var at = rides.NearestLanding(r.Basket).Value;
                int to = share > 0.5f ? i + 1 : i;
                if (to < ends.Length)
                {
                    var own = ends[to].Here(at);
                    Assert.IsTrue(ends[to].ways.Any(w => w.line.Any(p => Mathf.Abs(p.y - own.y) < 0.05f && new Vector2(p.x - own.x, p.z - own.z).magnitude < 1.5f)), $"{at} is no place one walks at {ends[to].key}");
                }
                else Assert.AreEqual(PeakHanging.Again, at);
                r.lift.climbed = 0f;
                for (int k = 0; k < rides.all.Length; k++) Assert.AreEqual(-1, rides.In(at), "one would hang where a basket was");
            }
        Assert.IsNull(rides.NearestLanding(PeakHanging.Again));
    }
}
