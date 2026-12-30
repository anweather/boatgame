// The chair in the hollow's Light played as the game plays it, with no Unity (brief 373): two machines, the one that decides and a friend's that hears of it a tenth of a second late, bodies that walk over the hall's own ground from the quay to the last seat. One carries it to the end; two share it, the arm and the chair; two lift it with the old one in it; one lets go in the middle; somebody else takes the chair; the friend goes away, or comes when it is half done; nobody comes at all. After every one of them the old one sits at the quay in the dark the next day.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChairPlayedTests
{
    const float Dt = 1f / 30f, Late = 0.1f, Told = 0.5f, Day = 1200f;

    static readonly HollowSolid hall = new();

    static float? Ground(Vector3 at)
    {
        float y = hall.Ground(at.x, at.z, at.y + 0.8f);
        return y > at.y - 14f ? y : null;
    }

    sealed class Body
    {
        public int who;
        public Vector3 at;
        public float yaw, pace = 1.9f;
        public bool sits;
        public ChairOne One => new() { who = who, at = at, yaw = yaw, sits = sits };
    }

    sealed class Hall
    {
        public readonly ChairKeeping host = new(0), friends = new(0);
        public readonly List<Body> bodies = new();
        readonly Queue<(float at, Action does)> post = new();
        readonly List<(float at, ChairOne[] ones)> seen = new();
        public float clock, day;
        float told;
        public bool together;

        public Hall(params (float x, float z)[] stand)
        {
            host.ground = friends.ground = Ground;
            for (int i = 0; i < stand.Length; i++) bodies.Add(new Body { who = i, at = new Vector3(stand[i].x, Ground(new Vector3(stand[i].x, 3f, stand[i].z)) ?? 1.6f, stand[i].z) });
            together = stand.Length > 1;
        }

        public HollowChair Chair => host.chair;
        public float Minutes => HollowChair.Minutes(clock);

        public void Closes(Body b)
        {
            if (b.who == 0)
            {
                host.Closes(b.One);
                Tell();
                return;
            }
            var one = b.One;
            post.Enqueue((clock + Late, () => { host.Closes(one); Tell(); }));
        }

        public void Opens(Body b)
        {
            if (b.who == 0) host.Opens(0);
            else post.Enqueue((clock + Late, () => { host.Opens(b.who); Tell(); }));
            Tell();
        }

        void Tell()
        {
            if (!together) return;
            string text = host.Text();
            told = clock + Told;
            post.Enqueue((clock + Late, () => Assert.IsTrue(friends.Read(text), text)));
        }

        public void Step(float dt = Dt)
        {
            clock += dt;
            if (clock > Day * 0.5f + ChairHour.Noon)
            {
                clock -= Day;
                day++;
                post.Clear();
                told = float.MinValue;
            }
            for (int n = post.Count; n > 0; n--)
            {
                var (at, does) = post.Dequeue();
                if (at <= clock) does();
                else post.Enqueue((at, does));
            }
            var now = bodies.Select(b => b.One).ToArray();
            seen.Add((clock, now));
            if (seen.Count > 6) seen.RemoveAt(0);
            ChairOne[] By(int machine) => now.Select(o => o.who == machine ? o : seen[Math.Max(0, seen.Count - 1 - (int)(Late / Dt))].ones.Where(p => p.who == o.who).DefaultIfEmpty(o).First()).ToArray();
            host.Step(dt, (int)day, clock, By(0));
            if (!together) return;
            friends.Step(dt, (int)day, clock, By(1));
            if (clock >= told) Tell();
        }

        public void Waits(float s)
        {
            for (float t = 0f; t < s; t += Dt) Step();
        }

        public void Until(float s)
        {
            while (clock < s) Step();
        }

        public bool Goes(Body b, float x, float z, float near)
        {
            float dx = x - b.at.x, dz = z - b.at.z, far = Mathf.Sqrt(dx * dx + dz * dz);
            if (far > 0.05f) b.yaw = Mathf.Atan2(dx, dz);
            if (far <= near) return true;
            float go = Mathf.Min(far - near + 0.01f, Mathf.Min(b.pace, host.Pace(b.who, new Vector3(dx, 0f, dz))) * Dt);
            var to = new Vector3(b.at.x + dx / far * go, b.at.y, b.at.z + dz / far * go);
            if (Ground(to) is { } y && Mathf.Abs(y - b.at.y) < 0.6f) b.at = new Vector3(to.x, y, to.z);
            return false;
        }

        public void Walks(Body b, float x, float z, float near, bool waits = false)
        {
            for (int i = 0; i < 6000; i++, Step())
            {
                if (waits && Chair.carried && !Chair.holds) continue;
                if (Goes(b, x, z, near)) return;
            }
            Assert.Fail($"{b.who} is stuck at {b.at} on the way to {x}, {z}: {host.Text()}");
        }

        public void Looks(Body b, float x, float z) => b.yaw = Mathf.Atan2(x - b.at.x, z - b.at.z);

        public void GivesArm(Body b)
        {
            for (int i = 0; i < 900 && Chair.old is ChairOld.Goes or ChairOld.Lowers; i++) Step();
            Walks(b, Chair.oldX, Chair.oldZ, 1.3f);
            Step();
            if (Chair.holds) return;
            Looks(b, Chair.oldX, Chair.oldZ);
            Closes(b);
            Waits(0.4f);
            Opens(b);
            for (int i = 0; i < 120 && !Chair.holds; i++) Step();
            Assert.IsTrue(Chair.holds, host.Text());
        }

        public void TakesChair(Body b)
        {
            Walks(b, Chair.x, Chair.z, 1.2f);
            Looks(b, Chair.x, Chair.z);
            Closes(b);
            Waits(0.3f);
            Assert.AreEqual(b.who, host.bearer, host.Text());
        }

        public void SetsDown(Body b, float x, float z)
        {
            Walks(b, x, z, 0.3f, true);
            Opens(b);
            Waits(0.3f);
            Assert.AreEqual(ChairKeeping.Nobody, host.bearer);
        }

        public void ToTheQuay(params Body[] all)
        {
            foreach (var b in all) Walks(b, ChairKeeping.QuayX + 1.2f + b.who * 0.6f, ChairKeeping.QuayZ + 0.4f - b.who * 1.6f, 0.2f);
        }

        public void SameOnBoth()
        {
            Waits(1.5f);
            Assert.AreEqual((host.bearer, host.other, host.sitter, Chair.old, Chair.mood, Chair.times, Chair.given), (friends.bearer, friends.other, friends.sitter, friends.chair.old, friends.chair.mood, friends.chair.times, friends.chair.given));
            Assert.Less(Mathf.Abs(Chair.x - friends.chair.x) + Mathf.Abs(Chair.z - friends.chair.z), 0.5f);
            Assert.Less(Mathf.Abs(Chair.oldX - friends.chair.oldX) + Mathf.Abs(Chair.oldZ - friends.chair.oldZ), 0.8f);
        }

        public bool EndsAtTheQuay(bool crewGoes = true)
        {
            if (crewGoes) foreach (var b in bodies) (b.at, b.sits) = (new Vector3(-110f, 30f, -60f), false);
            bool walked = false;
            float was = day;
            while (day == was || clock < -60f)
            {
                Step(0.1f);
                walked |= host.bearer == ChairKeeping.Neighbour;
            }
            Assert.IsTrue(host.Home, host.Text());
            Assert.AreEqual((ChairOld.Sits, ChairMood.Dark, true, false, 0, 0), (Chair.old, Chair.mood, Chair.first, Chair.given, Chair.times, Chair.late));
            Assert.AreEqual((ChairKeeping.Nobody, ChairKeeping.Nobody, ChairKeeping.Nobody, false), (host.bearer, host.sleeve, host.sitter, host.Borne));
            Assert.AreEqual(1, host.day);
            var one = new ChairOne { who = 0, at = new Vector3(Chair.x + 1.2f, 1.6f, Chair.z), yaw = -Mathf.PI / 2f };
            Assert.AreEqual(ChairHand.Arm, host.Would(one), "they hold out a hand again");
            return walked;
        }

        public void GivesAwayTheLast(Body b)
        {
            for (int i = 0; i < 900 && Chair.old != ChairOld.Shows; i++) Step();
            Assert.AreEqual(ChairOld.Shows, Chair.old, host.Text());
            Walks(b, Chair.x + Mathf.Sin(Chair.yaw) * 0.6f, Chair.z + Mathf.Cos(Chair.yaw) * 0.6f, 0.2f);
            (b.at, b.yaw, b.sits) = (new Vector3(Chair.x, HollowChair.Floor, Chair.z), Chair.yaw, true);
            Waits(0.4f);
            Assert.IsTrue(Chair.given && Chair.seated);
            Assert.AreEqual(b.who, host.sitter);
        }
    }

    static readonly (float x, float z, float from)[] Places = { (-6f, 22.4f, 95f), (4.5f, 21.9f, 165f), (15f, 21.6f, 222f) };

    static void Carries(Hall h, Body arm, Body chair, int from = 0, int to = 3)
    {
        for (int i = from; i < to; i++)
        {
            var (x, z, at) = Places[i];
            h.Until(at);
            if (!h.Chair.holds) h.GivesArm(arm);
            h.TakesChair(chair);
            for (int k = 0; k < 6000 && !h.Goes(chair, x, z, 0.3f); k++)
            {
                if (arm != chair) h.Goes(arm, chair.at.x - 1.1f, chair.at.z + 1.1f, 0.2f);
                do h.Step(); while (!h.Chair.holds && arm == chair && k++ < 6000);
            }
            h.Opens(chair);
            h.Waits(9f);
            Assert.AreEqual(ChairOld.Sits, h.Chair.old, h.host.Text());
        }
    }

    static void ToTheWall(Hall h, Body arm, Body chair)
    {
        h.Until(266f);
        if (h.Chair.old == ChairOld.Sits)
        {
            h.Walks(arm, h.Chair.x, h.Chair.z, 1.3f);
            h.Looks(arm, h.Chair.x, h.Chair.z);
            h.Closes(arm);
        }
        for (int i = 0; i < 200 && h.Chair.old != ChairOld.Stands; i++) h.Step();
        h.Opens(arm);
        h.TakesChair(chair);
        for (int k = 0; k < 6000 && !h.Goes(chair, HollowChair.SeatX - 2.1f, HollowChair.SeatZ - 0.2f, 0.3f); k++)
        {
            if (arm != chair) h.Goes(arm, chair.at.x - 0.9f, chair.at.z - 1.1f, 0.2f);
            do h.Step(); while (!h.Chair.holds && arm == chair && k++ < 6000);
        }
        h.Opens(chair);
        h.Waits(0.3f);
        Assert.IsTrue(h.Chair.atWall, h.host.Text());
    }

    [Test]
    public void OneCarriesItToTheEndAndSitsInTheLastSeat()
    {
        var h = new Hall((-36f, 30f));
        var me = h.bodies[0];
        Carries(h, me, me);
        Assert.AreEqual(3, h.Chair.times);
        ToTheWall(h, me, me);
        h.GivesAwayTheLast(me);
        Assert.Less(h.Minutes, 18.5f, "in time to have it");
        h.Until(HollowChair.Before + HollowChair.Lasts + 6f);
        Assert.IsTrue(h.Chair.over && h.Chair.seated);
        (me.sits, me.at) = (false, new Vector3(h.Chair.x - 0.9f, 3f, h.Chair.z - 0.8f));
        h.Step();
        Assert.IsFalse(h.Chair.seated);
        h.EndsAtTheQuay();
    }

    [Test]
    public void OneBringsThemHomeAndNobodyElseIsNeeded()
    {
        var h = new Hall((-36f, 30f));
        var me = h.bodies[0];
        Carries(h, me, me);
        h.Until(HollowChair.Before + HollowChair.Lasts + 5f);
        if (!h.Chair.holds) h.GivesArm(me);
        h.TakesChair(me);
        foreach (var (x, z) in new[] { (5f, 21.5f), (-11f, 24f), (-19f, 26.5f) }) h.Walks(me, x, z, 0.4f, true);
        h.SetsDown(me, ChairKeeping.QuayX + 1f, ChairKeeping.QuayZ);
        h.Waits(12f);
        Assert.AreEqual((ChairOld.Sits, ChairMood.Rests, true), (h.Chair.old, h.Chair.mood, h.host.Home));
        Assert.IsFalse(h.EndsAtTheQuay(false), "the neighbour stays at home");
    }

    [Test]
    public void TwoShareItOneTheArmAndOneTheChair([Values(0, 1)] int arm)
    {
        var h = new Hall((-36f, 30f), (-37f, 31.5f));
        Carries(h, h.bodies[arm], h.bodies[1 - arm]);
        Assert.AreEqual(3, h.Chair.times);
        h.SameOnBoth();
        ToTheWall(h, h.bodies[arm], h.bodies[1 - arm]);
        h.GivesAwayTheLast(h.bodies[1]);
        h.SameOnBoth();
        h.EndsAtTheQuay();
        h.SameOnBoth();
    }

    static void Lift(Hall h)
    {
        Body a = h.bodies[0], b = h.bodies[1];
        h.Walks(a, h.Chair.x + 1.1f, h.Chair.z - 0.3f, 0.15f);
        h.Walks(b, h.Chair.x - 0.9f, h.Chair.z - 0.6f, 0.15f);
        h.Looks(a, h.Chair.x, h.Chair.z);
        h.Looks(b, h.Chair.x, h.Chair.z);
        h.Closes(a);
        h.Waits(0.5f);
        h.Closes(b);
        h.Waits(0.4f);
        Assert.IsTrue(h.host.Borne && h.friends.Borne, h.host.Text());
        Assert.AreEqual(ChairOld.Sits, h.Chair.old);
    }

    static bool Together(Hall h, float x, float z, float late, int most = 6000)
    {
        Body a = h.bodies[0], b = h.bodies[1];
        float x0 = (a.at.x + b.at.x) * 0.5f, z0 = (a.at.z + b.at.z) * 0.5f, far = Mathf.Sqrt((x - x0) * (x - x0) + (z - z0) * (z - z0)), wx = (x - x0) / far, wz = (z - z0) / far;
        for (int i = 0; i < most && h.host.Borne; i++, h.Step())
        {
            x0 = (a.at.x + b.at.x) * 0.5f;
            z0 = (a.at.z + b.at.z) * 0.5f;
            if ((x - x0) * wx + (z - z0) * wz < 0.1f) return true;
            foreach (var one in h.bodies)
            {
                if (one == b && i * Dt < late) continue;
                float pace = h.host.Pace(one.who, new Vector3(wx, 0f, wz)) * Dt;
                var to = one.at + new Vector3(wx * pace, 0f, wz * pace);
                one.at = new Vector3(to.x, Ground(to) ?? to.y, to.z);
            }
        }
        return false;
    }

    [Test]
    public void TwoLiftItWithTheOldOneInItAndSetItDownInTheLight([Values(0f, 0.3f)] float friendLate)
    {
        var h = new Hall((-36f, 30f), (-37f, 31.5f));
        Lift(h);
        Assert.IsTrue(Together(h, -11f, 24.2f, friendLate), "carried over the quay: " + h.host.Text());
        h.Waits(0.3f);
        Assert.IsTrue(Together(h, -4f, 22.2f, friendLate), "and on: " + h.host.Text());
        h.SameOnBoth();
        h.Opens(h.bodies[1]);
        h.Waits(0.3f);
        Assert.IsFalse(h.host.Borne);
        h.Until(150f);
        Assert.AreEqual((ChairOld.Sits, ChairMood.Basks, 1), (h.Chair.old, h.Chair.mood, h.Chair.times), h.host.Text());
        h.EndsAtTheQuay();
    }

    [Test]
    public void TwoWhoPullApartSetItDownBeforeAnybodyFalls()
    {
        var h = new Hall((-36f, 30f), (-37f, 31.5f));
        Lift(h);
        Body a = h.bodies[0], b = h.bodies[1];
        for (int i = 0; i < 90 && h.host.Borne; i++, h.Step())
        {
            a.at += new Vector3(ChairForTwo.Pace * Dt, 0f, 0f);
            b.at -= new Vector3(ChairForTwo.Pace * Dt, 0f, 0f);
        }
        Assert.IsFalse(h.host.Borne);
        Assert.AreEqual((ChairOld.Sits, 1), (h.Chair.old, h.host.letDown));
        h.EndsAtTheQuay();
    }

    [Test]
    public void OneLetsGoInTheMiddleAndTheOldOneSitsWhereTheChairIsThen()
    {
        var h = new Hall((-36f, 30f));
        var me = h.bodies[0];
        h.GivesArm(me);
        h.TakesChair(me);
        h.Walks(me, -19f, 26.5f, 0.3f, true);
        h.Opens(me);
        h.Waits(8f);
        Assert.AreEqual((ChairOld.Sits, false), (h.Chair.old, h.Chair.carried), h.host.Text());
        Assert.Less(Mathf.Abs(h.Chair.x + 18f) + Mathf.Abs(h.Chair.z - 26.5f), 1.6f);
        Assert.IsTrue(h.EndsAtTheQuay(), "somebody of the street brings them home");
    }

    [Test]
    public void LetGoOverTheLakeItStandsOnTheLastDryPlace()
    {
        var h = new Hall((-36f, 30f));
        var me = h.bodies[0];
        h.GivesArm(me);
        h.TakesChair(me);
        me.yaw = Mathf.PI;
        for (int i = 0; i < 400; i++, h.Step())
        {
            var to = me.at + new Vector3(0f, 0f, -Dt);
            if (Ground(to) is { } y && Mathf.Abs(y - me.at.y) < 0.4f) me.at = new Vector3(to.x, y, to.z);
        }
        h.Opens(me);
        Assert.Greater(Ground(new Vector3(h.Chair.x, 3f, h.Chair.z)) ?? -1f, ChairKeeping.Dry, $"{h.Chair.x} {h.Chair.z}");
        h.EndsAtTheQuay();
    }

    [Test]
    public void SomebodyElseTakesTheChairAndTheOldOneKeepsTheFirstArm()
    {
        var h = new Hall((-36f, 30f), (-37f, 31.5f));
        Body one = h.bodies[0], two = h.bodies[1];
        h.GivesArm(one);
        h.TakesChair(one);
        h.Walks(one, -24f, 27.6f, 0.3f, true);
        h.Walks(two, h.Chair.x + 0.9f, h.Chair.z - 0.9f, 0.3f);
        h.Opens(one);
        h.TakesChair(two);
        h.Looks(one, h.Chair.x, h.Chair.z);
        Assert.That(h.host.Closes(one.One), Is.EqualTo(ChairHand.Nothing).Or.EqualTo(ChairHand.Arm), "nobody takes it out of another's hands");
        Assert.AreEqual(1, h.host.bearer);
        h.SameOnBoth();
        for (int i = 0; i < 3000 && !h.Goes(two, -6f, 22.4f, 0.3f); i++, h.Step()) h.Goes(one, two.at.x - 1f, two.at.z + 1f, 0.2f);
        h.Opens(two);
        h.Until(150f);
        Assert.AreEqual((ChairOld.Sits, ChairMood.Basks), (h.Chair.old, h.Chair.mood), h.host.Text());
        h.EndsAtTheQuay();
    }

    [Test]
    public void NobodyComesAtAllAndTheyWaitInTheDark()
    {
        var h = new Hall((-110f, -60f));
        while (h.clock < 500f)
        {
            h.Step(0.1f);
            Assert.AreEqual((ChairOld.Sits, true, 0f), (h.Chair.old, h.host.Home, h.Chair.warm));
        }
        Assert.AreEqual(0, h.Chair.times + h.Chair.late);
        Assert.IsFalse(h.EndsAtTheQuay(), "nobody has anybody to bring home");
    }

    [Test]
    public void TheFriendGoesAwayWithTheChairInTheirHands([Values] bool borne)
    {
        var h = new Hall((-36f, 30f), (-37f, 31.5f));
        Body me = h.bodies[0], friend = h.bodies[1];
        if (borne)
        {
            Lift(h);
            Assert.IsTrue(Together(h, -20f, 26.8f, 0f), h.host.Text());
        }
        else
        {
            h.GivesArm(me);
            h.TakesChair(friend);
            for (int i = 0; i < 600 && !h.Goes(friend, -20f, 26.8f, 0.3f); i++, h.Step()) h.Goes(me, friend.at.x - 1f, friend.at.z + 0.8f, 0.2f);
        }
        h.bodies.Remove(friend);
        h.together = false;
        h.Step();
        Assert.AreEqual((ChairKeeping.Nobody, false, false), (h.host.bearer, h.Chair.carried, h.host.Borne));
        h.Waits(borne ? 1f : 8f);
        Assert.AreEqual(ChairOld.Sits, h.Chair.old, h.host.Text());
        Carries(h, me, me);
        Assert.AreEqual(3, h.Chair.times, "one goes on alone");
        h.EndsAtTheQuay();
    }

    [Test]
    public void WhoeverComesHalfWaySeesItAsItIs()
    {
        var h = new Hall((-36f, 30f));
        var me = h.bodies[0];
        Carries(h, me, me, 0, 1);
        h.GivesArm(me);
        h.TakesChair(me);
        h.Waits(1f);
        h.bodies.Add(new Body { who = 1, at = new Vector3(2f, 3f, 24f) });
        h.together = true;
        Assert.IsTrue(h.friends.Read(h.host.Text()));
        Assert.AreEqual((0, true, 1), (h.friends.bearer, h.friends.chair.carried, h.friends.chair.times));
        h.SameOnBoth();
    }

    [Test]
    public void TheNeighbourStandsAsideForTheCrew()
    {
        var h = new Hall((-36f, 30f));
        var me = h.bodies[0];
        Carries(h, me, me, 0, 2);
        me.at = new Vector3(-40f, 1.6f, 31f);
        for (int i = 0; i < 9000 && h.host.bearer != ChairKeeping.Neighbour; i++) h.Step();
        Assert.AreEqual(ChairKeeping.Neighbour, h.host.bearer, h.host.Text());
        for (int i = 0; i < 9000 && h.Chair.x > -12f; i++) h.Step();
        me.at = new Vector3(h.Chair.oldX - 0.9f, 1.6f, h.Chair.oldZ);
        h.Looks(me, h.Chair.oldX, h.Chair.oldZ);
        Assert.AreEqual(ChairHand.Arm, h.host.Closes(me.One));
        h.Waits(1f);
        Assert.AreEqual((0, ChairNeighbour.Doing.Leaves), (h.host.sleeve, h.host.neighbour.doing));
        h.EndsAtTheQuay();
    }

    [Test]
    public void LeftToThemselvesInAnyPlaceTheDayEndsRight([Values(-24f, -10f, 2f, 14f, 26f)] float x)
    {
        var h = new Hall((x, 21f));
        h.host.chair.Down(x, 22f, 1f);
        h.Waits(20f);
        h.Until(330f);
        Assert.IsTrue(h.EndsAtTheQuay(), h.host.Text());
    }

    [Test]
    public void TheHallsNoonIsDrawnOutAndIsTheWorldsOutsideIt()
    {
        const float hour = Day / 24f;
        Assert.AreEqual(ChairHour.Noon, ChairHour.Seconds(12f, hour), 1e-3f);
        Assert.AreEqual(12f, ChairHour.Hour(12f, hour), 1e-3f);
        Assert.AreEqual(6f, ChairHour.Hour(6f, hour), 1e-3f);
        Assert.AreEqual(20f, ChairHour.Hour(20f, hour), 1e-3f);
        float was = 0f;
        for (float t = 0.1f; t < 23.9f; t += 0.01f)
        {
            float now = ChairHour.Hour(t, hour);
            Assert.GreaterOrEqual(now, was - 1e-4f, $"at {t}");
            was = now;
        }
        Assert.AreEqual(HollowChair.Lasts, Enumerable.Range(0, 24000).Count(i => ChairHour.Open(ChairHour.Seconds(i * 0.001f, hour)) > 0f) * hour * 0.001f, 25f);
    }

    [Test]
    public void TheHoleIsDrawnSmallOnToTheSeatAndTheLightGoesUpTheStoneAndIsGone()
    {
        var head = new Vector3(HollowChair.SeatX, HollowChair.Floor + HollowChair.HeadHigh, HollowChair.SeatZ);
        for (float m = HollowChair.ClosesFrom; m < HollowChair.ClimbsFrom; m += 0.1f) Assert.Greater(ChairHour.Lit(head, m), 0.99f, $"on whoever sits there at {m}");
        Assert.AreEqual(1f, ChairHour.Lit(new Vector3(HollowChair.SeatX - 3f, 3f, 22f), 15f), 1e-3f);
        Assert.AreEqual(0f, ChairHour.Lit(new Vector3(HollowChair.SeatX - 3f, 3f, 21f), 18f));
        float was = 0f;
        for (float m = HollowChair.ClimbsFrom; m < HollowChair.ClimbsTo - 0.2f; m += 0.1f)
        {
            var (mouth, radius) = ChairHour.Hole(m);
            Assert.LessOrEqual(new Vector2(mouth.x - HollowSun.Mouth.x, mouth.z - HollowSun.Mouth.z).magnitude + radius, HollowSun.MouthRadius + 0.01f, $"within the hole at {m}");
            float x = HollowChair.SeatX - Mathf.Sin(HollowChair.SeatFaces) * HollowChair.WallBehind, z = HollowChair.SeatZ - Mathf.Cos(HollowChair.SeatFaces) * HollowChair.WallBehind, high = 0f, all = 0f;
            for (float up = 0f; up < 7f; up += 0.05f)
            {
                float lit = ChairHour.Lit(new Vector3(x, HollowChair.Floor + up, z), m);
                high += lit * up;
                all += lit;
            }
            Assert.Greater(all, 0f, $"still on the stone at {m}");
            Assert.GreaterOrEqual(high / all, was - 0.08f, $"it only goes up, at {m}");
            was = high / all;
        }
        Assert.Greater(was, 3.5f);
        Assert.AreEqual(0f, HollowChair.Open(HollowChair.ClimbsTo + 0.01f));
    }

    [Test]
    public void ALineItCannotReadChangesNothing()
    {
        var k = new ChairKeeping(3);
        string was = k.Text();
        foreach (string bad in new[] { "", "1 2 3", was + " 4", was.Replace(' ', ','), "NaN" + was[1..] }) Assert.IsFalse(k.Read(bad), bad);
        Assert.AreEqual(was, k.Text());
        Assert.IsTrue(k.Read(was));
        Assert.AreEqual(was, k.Text());
    }

    [Test]
    public void WhoeverTheLineBreaksForHasNotTheHostsChairInTheirHands([Values] bool mine)
    {
        const int host = 0, friend = 1, alone = 0;
        var k = new ChairKeeping(0) { ground = Ground };
        var by = new ChairOne { at = new Vector3(ChairKeeping.QuayX, 1.6f, ChairKeeping.QuayZ) };
        k.chair.Takes(by.at.x, by.at.z, 0f);
        k.chair.carried = true;
        k.bearer = mine ? friend : host;
        k.sleeve = mine ? host : friend;
        k.Becomes(friend, alone);
        Assert.AreEqual(mine, k.Has(alone));
        Assert.AreEqual(mine, k.chair.carried, "put down where it was");
        Assert.AreEqual(mine ? ChairKeeping.Nobody : alone, k.sleeve);
    }

    [Test]
    public void SavedWithTheChairInTheHandsItStandsWhereItLastStoodClearAndTheDayGoesOn()
    {
        var k = new ChairKeeping(3) { ground = Ground };
        var c = k.chair;
        var me = new ChairOne { who = 0, at = new Vector3(c.x + 0.9f, HollowPlan.Quay, c.z), yaw = -Mathf.PI * 0.5f };
        k.Closes(me);
        for (int i = 0; i < 200; i++) k.Step(Dt, 3, 0f, new[] { me });
        k.Closes(me);
        Assert.IsTrue(k.Has(0), "the chair is carried");
        string saved = k.Saved();
        Assert.IsTrue(k.Has(0), "saving takes nothing out of the hands");
        var again = new ChairKeeping(0) { ground = Ground };
        again.Opens(saved, 3);
        Assert.AreEqual(3, again.day);
        Assert.IsFalse(again.Has(0) || again.chair.carried || again.chair.holds);
        Assert.Less(Mathf.Abs(again.chair.x - k.chair.x) + Mathf.Abs(again.chair.z - k.chair.z), 1.5f);
        Assert.AreEqual(k.chair.old, again.chair.old);
        Assert.AreEqual(saved, again.Saved());
        again.Opens(null, 8);
        Assert.IsTrue(again.Home && again.day == 8);
    }
}
