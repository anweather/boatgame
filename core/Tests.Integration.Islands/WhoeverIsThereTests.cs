// Two machines, the host's kilometres away with no city and no shore standing on it, the friend's where the big moment happens (brief 413): the friend's says what the place is like (PlacesSeen, PlaceWords) and nothing else, the host's sees whose hand is up and writes the story, and the friend's has the same of it, moment by moment: a singer's line heard through at a far quay at the quay's own dusk, the bundle carried aboard and the next city named; the ship launched by a friend's hand, resting where the friend's own launch ends and going down the same way on both; the village landed household by household on a shore the host never saw.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class WhoeverIsThereTests
{
    const int Seed = 7, Friend = 3;
    static readonly Vector3 Far = new(41000f, 1.5f, -9000f);

    sealed class Wire
    {
        public readonly PlacesSeen friends = new(), hosts = new();
        public int sent;

        public void Tell(string key, string text, double now)
        {
            if (!friends.ToTell(key, text, now)) return;
            hosts.Hear(key, text);
            sent++;
        }
    }

    [Test]
    public void APlaceIsToldOnceAgainNowAndThenAndAtOnceWhenItIsNew()
    {
        var wire = new Wire();
        for (double t = 0.0; t < 25.0; t += 0.2) wire.Tell("quay 7 12", "a", t);
        Assert.AreEqual(3, wire.sent, "at 0, 10 and 20 s, for a host who joined the evening late");
        Assert.AreEqual(1, wire.hosts.Changes, "the same words are no news");
        wire.Tell("quay 7 13", "b", 25.0);
        Assert.AreEqual("b", wire.hosts.Of("quay 7 13"));
        for (double t = 25.0; t < 28.0; t += 0.2) wire.Tell("quay 7 13", "b" + t, t);
        Assert.LessOrEqual(wire.sent, 7, "a place that changes at every look is told once a second at most");
        CollectionAssert.AreEqual(new[] { "12", "13" }, wire.hosts.Under("quay 7 ").Select(h => h.rest));
        Assert.IsEmpty(wire.hosts.Under("quay 8 "), "another world's quays");
    }

    static SingerStand Stand() => new() { seat = Far, seatTurn = 91.25f, gangway = Far + new Vector3(9f, -0.2f, 2f), gangwayTurn = 300.5f };

    [Test]
    public void ASingerAnswersAFriendWhoIsThereAlone()
    {
        const int city = 13;
        var keepers = SongPieces.Of(new[] { (11, 24000f), (12, 41000f), (city, 52000f), (14, 60000f), (15, 71000f) });
        float Between(int a, int b) => Mathf.Abs(a - b) * 9000f;
        var host = new SongKeeping(new SongTold(new SongStory(keepers)), Between);
        SongTold friend = null;
        var wire = new Wire();
        var known = new SortedDictionary<int, SingerStand>();
        var crew = new List<AtTheQuay> { new(0, new Vector3(100f, 1f, 50f)), new(Friend, Far + new Vector3(4f, 0f, 1f)) };
        var boats = new List<Vector3>();
        float home = 14f, there = 17.3f;
        double world = 5000.0;
        var bundle = BundleIs.Nowhere;
        bool told = false;
        void Tick()
        {
            world += 0.2;
            home += 0.2f / 50f;
            there += 0.2f / 50f;
            if (told) wire.Tell(QuayTold.Under(Seed) + city, QuayTold.Text(Stand()), world);
            QuayTold.Known(wire.hosts, Seed, known);
            int at = QuayTold.Which(known, crew, boats, host.Story.Waits);
            var s = new SongSeen { world = world, hour = home, quay = SongKeeping.Nowhere, raisedTo = SongKeeping.Nowhere, farFromHome = false, ashoreAtHome = true, day = 4, evening = 4 };
            host.Step(QuayTold.Seen(s, at, at >= 0 ? known[at] : null, there, crew, bundle));
            Assert.IsTrue(SongTold.TryRead(host.told.Text(), keepers, out friend));
        }
        for (int k = 0; k < 1000; k++) Tick();
        Assert.IsEmpty(friend.moments, "as it was: a host with no city on it hears nobody sing");
        told = true;
        there = 17.3f;
        home = 14f;
        Tick();
        Assert.AreEqual(Far.x, known[city].seat.x, 0.01f);
        Assert.AreEqual(300.5f, known[city].gangwayTurn, 0.01f);
        Assert.IsEmpty(friend.moments, "not dusk there yet");
        while (friend.moments.Count == 0 && there < 18f) Tick();
        Assert.AreEqual(SingerDoes.SingsOnTheQuay, friend.moments[city].does, "it is dusk at the quay, and mid-afternoon at the host's");
        Assert.Less(home, QuaySong.From);
        for (int k = 0; k < 1200 && friend.story.Waits != city; k++) Tick();
        Assert.AreEqual(city, friend.story.Waits, "a line heard through: they sit by the gangway");
        Assert.AreEqual((SingerSays.Asks, Friend), (friend.said[city].says, friend.said[city].to), "and ask the friend");
        bundle = BundleIs.OnTheQuay;
        Tick();
        bundle = BundleIs.InAHand;
        Tick();
        Assert.AreEqual(city, friend.story.Waits);
        bundle = BundleIs.Aboard;
        Tick();
        CollectionAssert.Contains(friend.story.Heard.Aboard.Values, city);
        Assert.AreEqual(SingerSays.Next, friend.said[city].says);
        Assert.AreEqual(Friend, friend.said[city].to);
        Assert.LessOrEqual(wire.sent, 40, "the quay is told every ten seconds, no more");
    }

    [Test]
    public void OfTwoQuaysTheOneWithSomebodyThereAndFirstTheOneWhereASingerWaits()
    {
        var known = new SortedDictionary<int, SingerStand> { [12] = Stand(), [13] = new() { seat = Vector3.zero, gangway = Vector3.right * 8f } };
        var none = new List<Vector3>();
        var one = new List<AtTheQuay> { new(0, Vector3.forward * 5f) };
        var both = new List<AtTheQuay> { new(0, Vector3.forward * 5f), new(Friend, Far + Vector3.forward * 20f) };
        Assert.AreEqual(13, QuayTold.Which(known, one, none, -1));
        Assert.AreEqual(13, QuayTold.Which(known, one, none, 12), "nobody is left at the quay where they wait");
        Assert.AreEqual(12, QuayTold.Which(known, both, none, 12));
        Assert.AreEqual(13, QuayTold.Which(known, both, none, -1), "the nearer one's");
        Assert.AreEqual(12, QuayTold.Which(known, new List<AtTheQuay>(), new List<Vector3> { Far }, -1), "a boat that lies there is somebody");
        Assert.AreEqual(SongKeeping.Nowhere, QuayTold.Which(known, new List<AtTheQuay>(), none, 12));
    }

    [Test]
    public void AFriendsHandLaunchesTheShipAndBothSeeTheSameLaunch()
    {
        var wire = new Wire();
        var friends = new SlipTold(1.9f, CityYard.GradeOf(1.9f, 41f), 41f, 3.2f, Far, 118.4f);
        Assert.IsNull(SlipTold.Heard(wire.hosts, Seed));
        wire.Tell(SlipTold.Key(Seed), friends.Text(), 0.0);
        var host = SlipTold.Heard(wire.hosts, Seed);
        Assert.AreSame(host, SlipTold.Heard(wire.hosts, Seed), "one slip, that remembers since when the hand is up");
        Assert.Less((host.Bench - friends.Bench).magnitude, 0.01f);
        var story = new ShipStory();
        var there = new[] { friends.Her + Vector3.forward * 20f };
        double now = 9000.0;
        float clock = 50f;
        bool Look(bool whole, float hour, params Vector3[] raised)
        {
            now += 0.4;
            clock += 0.4f;
            return host.Launches(story, whole, hour, now, clock, raised);
        }
        for (int k = 0; k < 10; k++)
        {
            Assert.IsFalse(Look(false, 11f, there), "not whole");
            Assert.IsFalse(Look(true, 2f, there), "by night at the slip");
            Assert.IsFalse(Look(true, 11f, Vector3.zero), "a hand raised at the host's");
        }
        Assert.IsFalse(Look(true, 11f, there), "a hand that only waves");
        Assert.IsFalse(Look(true, 11f));
        Assert.IsFalse(Look(true, 11f, there));
        Assert.IsFalse(Look(true, 11f, there));
        Assert.IsTrue(Look(true, 11f, there));
        var heard = ShipStory.Parse(story.Text);
        Assert.IsTrue(heard.Launched);
        Assert.IsTrue(heard.GoesDown(now + 5.0));
        Assert.IsFalse(heard.GoesDown(now + SlipLaunch.Lasts + 1.0));
        Assert.AreEqual(now, heard.LaunchedAt, 0.01);
        Assert.Less((heard.RestsAt - friends.Rests).magnitude, 0.05f);
        for (float t = 0f; t < SlipLaunch.Lasts; t += 0.5f)
        {
            var (a, b) = (host.Pose(t), friends.Pose(t));
            Assert.Less((a.at - b.at).magnitude, 0.05f, $"{t} s after the hand");
            Assert.Less((a.turn * new Vector3(3f, 5f, 14f) - b.turn * new Vector3(3f, 5f, 14f)).magnitude, 0.05f);
        }
        Assert.Less((friends.Pose(SlipLaunch.Lasts).at - heard.RestsAt).magnitude, 0.1f);
        Assert.IsFalse(Look(true, 11f, there), "once");
        Assert.IsTrue(heard.Do(StoryDeed.Wedge));
        Assert.IsFalse(heard.Do(StoryDeed.Wedge));
        Assert.IsTrue(heard.Do(StoryDeed.LastNight) && heard.LastNight);
    }

    [Test]
    public void TheVillageGoesAshoreWhereOnlyAFriendsMachineHasTheShore()
    {
        var shore = new Vector2(Far.x, Far.z);
        float Ground(Vector2 p) => Mathf.Clamp((p.x - shore.x) * 0.07f + 0.15f, -8f, 4f);
        var ship = new Vector3(shore.x - 30f, 0f, shore.y);
        Assert.IsTrue(AshoreWay.Find(ship, 0f, Ground, out var land));
        Assert.IsFalse(AshoreWay.Find(ship, 0f, _ => -100f, out _), "as it was: no shore on the host");
        var friends = LandingTold.Of(land, Ground);
        var wire = new Wire();
        wire.Tell(LandingTold.Key(Seed), friends.Text(), 0.0);
        TestContext.Out.WriteLine($"a shore is {friends.Text().Length} letters");
        var host = LandingTold.Read(wire.hosts.Of(LandingTold.Key(Seed)));
        Assert.IsTrue(host.Within(new Vector2(ship.x, ship.z)));
        Assert.IsFalse(host.Within(Vector2.zero), "a shore left behind is no shore");
        Assert.AreEqual(land.side, host.land.side);
        for (int i = 0; i < CarryPlan.Everybody; i++) Assert.Less((host.at[i] - friends.at[i]).magnitude, 0.01f, $"{i} stands elsewhere");
        var told = new PeopleCarried();
        told.AllOf(CarriedAt.Aboard, 1000.0);
        told.BeginsAgain();
        PeopleCarried heard = null;
        double t = 9000.0;
        int asked = 0;
        for (; t < 10200.0 && told.Count(CarriedAt.Landed) < CarryPlan.People; t += 0.2)
        {
            var s = new CarrySeen { world = t, hour = 10f, day = 7, land = host.land, raisedTo = new List<int>(), toTheGangway = _ => 10f, toTheirPlace = _ => 8f, toTheSide = _ => 8f, toTheShore = i => (host.at[i] - ship).magnitude / 0.9f };
            if (asked < CarryPlan.Households.Length && t > 9000.0 + 20.0 * asked) s.raisedTo.Add(CarryPlan.Households[asked++][0]);
            told.Step(s);
            Assert.IsTrue(PeopleCarried.TryRead(told.Text(), out heard));
        }
        Assert.AreEqual(CarryPlan.People, heard.Count(CarriedAt.Landed), heard.Text());
        Assert.IsTrue(host.Is(heard.land) && friends.Is(heard.land), "the places told are the places of the shore they were landed on");
    }

    [Test]
    public void APlaceThatWillNotReadIsNoPlace()
    {
        foreach (string bad in new[] { null, "", "1 2 3", "a b c d e f g h", "1 2 3 4 5 6 7 NaN" })
        {
            Assert.IsNull(QuayTold.Read(bad));
            Assert.IsNull(SlipTold.Read(bad));
            Assert.IsNull(LandingTold.Read(bad));
        }
    }
}
