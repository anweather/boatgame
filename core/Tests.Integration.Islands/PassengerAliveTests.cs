// The two who sail along as living bodies (PassengerAlive), over world 1's two villages: they are seen from the first word to the last with no jump, sit in her with their hands on nothing of hers, point along the true way, hang beside her in the water, and end a step from whoever they came for; and nobody is in two places, at home and away.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PassengerAliveTests
{
    const int World1 = 1;
    const float Tick = 0.1f;

    static HomeVillageAlive home;
    static NearVillageAlive near;
    static PassengerAlive alive;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file);
    }

    [OneTimeSetUp]
    public void Made()
    {
        rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
        home = HomeVillageAlive.Of(IslandPlan.Home(World1), rows, frames, 1);
        near = new NearVillageAlive(new NearIsleLaid().Plan, new Vector2(4200f, 900f), rows, frames, 50f, 1);
        alive = new PassengerAlive(rows, frames, World1);
    }

    static LiveVillage VillageOf(int shore) => shore == PassengerShores.Home ? home : near;

    static Vector3 AsksAt(int shore) => PassengerPlaces.AsksAt(shore, home.plan, near.Plan, near.Isle);

    sealed class Voyage
    {
        public readonly PassengerVoyage rule = new(PassengerTold.Fresh(), World1);
        public readonly PassengerSeen s = new() { raft = true, day = 1 };
        public readonly PassengerScene g = new() { sea = 0f };
        public readonly int who, from, to;
        public Quaternion turn = Quaternion.Euler(0f, 30f, 0f);
        public Vector3 at;
        float hour = 10.4f;
        public LiveNow now;

        public Voyage(int who)
        {
            this.who = who;
            (from, to) = (PassengerTold.OwnShore(who), PassengerTold.KinShore(who));
            if (who == PassengerWords.NetMender) rule.told.all[PassengerWords.Keo].voyages = 1;
            if (who == PassengerWords.Weaver) s.told.Add(new ShoreHeardOf { key = 7, land = "mangrove", at = new Vector2(-9000f, 0f), half = 300f });
            for (int k = 0; k < 2; k++)
            {
                g.villages[k] = VillageOf(k);
                g.asks[k] = AsksAt(k);
                s.asks[k] = new Vector2(g.asks[k].x, g.asks[k].z);
            }
            Lies(from);
            s.seat = PassengerSeats.Rather;
            s.crew.Add(new PassengerCrew { id = 0, at = s.asks[from] + Vector2.one * 0.9f });
        }

        public void Lies(int shore)
        {
            var sea = VillageOf(shore) is HomeVillageAlive h ? h.plan.site.toSea : near.Plan.site.toSea;
            at = g.asks[shore] + new Vector3(sea.x, 0f, sea.y) * 5f;
            at.y = 0.2f;
            (s.atShore, s.speed) = (shore, 0f);
        }

        public PassengerOne One => rule.told.all[who];

        public void Step()
        {
            hour += Tick / 50f;
            s.world += Tick;
            (s.real, s.hour) = (Tick, hour);
            s.at = new Vector2(at.x, at.z);
            for (int k = 0; k < 2; k++) g.t[k] = VillageOf(k).SecondsAt(hour);
            g.raft = new ShipNow { there = true, at = at, turn = turn };
            PassengerPlaces.Metres(s, rule.told, g);
            rule.Step(s);
            alive.sway.Step(turn, Tick);
            now = alive.Now(who, rule.told, g, s.world);
        }
    }

    [TestCase(PassengerWords.Keo)]
    [TestCase(PassengerWords.NetMender)]
    public void FromTheFirstWordToTheLastTheyAreSeenAndNeverJump(int who)
    {
        var v = new Voyage(who);
        var was = Vector3.zero;
        var been = new HashSet<PassengerIs>();
        float most = who == PassengerWords.Keo ? 4.2f : 2.4f;
        for (int k = 0; k < 9000 && v.One.at != PassengerIs.Stays; k++)
        {
            var c = v.s.crew[0];
            c.raised = v.One.at == PassengerIs.Asks && v.s.world - v.One.since > v.One.takes + 3f;
            v.s.crew[0] = c;
            if (v.One.at == PassengerIs.Aboard && v.s.world - v.One.since > 30.0) v.Lies(v.to);
            var raftWas = v.at;
            var before = v.One.at;
            v.Step();
            been.Add(v.One.at);
            if (v.One.at == PassengerIs.Home) continue;
            Assert.IsTrue(v.now.seen, $"{v.One.at} at {v.s.world:0.0}");
            bool moored = before == PassengerIs.Aboard && (v.at - raftWas).magnitude > 1f;
            if (was != Vector3.zero && !moored && (raftWas - v.at).magnitude < 0.01f && v.s.world - v.One.since > Tick * 2f)
                Assert.Less(new Vector2(v.now.at.x - was.x, v.now.at.z - was.z).magnitude / Tick, most, $"{v.One.at} at {v.s.world:0.0}");
            was = v.now.at;
        }
        CollectionAssert.IsSubsetOf(new[] { PassengerIs.Asks, PassengerIs.Boards, PassengerIs.Aboard, PassengerIs.ComesAshore, PassengerIs.Stays }, been);
        var kin = VillageOf(v.to).life.Now(VillageOf(v.to).life.people[PassengersKept.MeetsThem(who, v.to)], v.g.t[v.to]);
        if (kin.seen) Assert.Less((v.now.at - kin.at).magnitude, 1.2f);
    }

    [Test]
    public void WhoIsAwayIsNotAtHome()
    {
        var kept = new PassengersKept { on = true };
        Assert.AreEqual(kept.told.all.Length, PassengersKept.NotYet().Length, "a day is remembered for each of them");
        Assert.IsFalse(kept.Away(near, NearVillageFolk.Keo));
        kept.told.all[PassengerWords.Keo].at = PassengerIs.Aboard;
        Assert.IsTrue(kept.Away(near, NearVillageFolk.Keo));
        Assert.IsFalse(kept.Away(near, NearVillageFolk.Hano));
        Assert.IsFalse(kept.Away(home, NearVillageFolk.Keo), "home's sixth is somebody else");
        Assert.IsFalse(kept.Away(home, HomeCast.Famer));
        kept.on = false;
        Assert.IsFalse(kept.Away(near, NearVillageFolk.Keo));
        Assert.AreEqual("", kept.Saved);
        kept.loaded = "along 1\n";
        Assert.AreEqual("along 1\n", kept.Saved, "a save opened without the switch keeps who was away");
    }

    static PassengerScene AtSea(Quaternion turn) => new() { raft = new ShipNow { there = true, at = new Vector3(100f, 0.1f, 200f), turn = turn }, sea = 0f };

    static PassengerTold Doing(int who, PassengerDoes does)
    {
        var told = PassengerTold.Fresh();
        (told.all[who].at, told.all[who].since) = (PassengerIs.Aboard, 0.0);
        (told.does, told.doesSince, told.seat) = (does, 20.0, PassengerSeats.Rather);
        return told;
    }

    [Test]
    public void AboardTheyStayOnTheirPlaceHoweverSheLies()
    {
        foreach (int who in new[] { PassengerWords.Keo, PassengerWords.NetMender, PassengerWords.Weaver, PassengerWords.Wright })
            foreach (PassengerDoes does in Enum.GetValues(typeof(PassengerDoes)))
            {
                var told = Doing(who, does);
                var g = AtSea(Quaternion.Euler(9f, 130f, -14f));
                var n = alive.Now(who, told, g, 40.0);
                Assert.IsTrue(n.seen && n.act != null, $"{who} {does}");
                var on = g.raft.Local(n.at);
                Assert.AreEqual(PassengerAlive.RaftHigh, on.y, 0.01f);
                Assert.IsTrue(Mathf.Abs(on.x) < PassengerSeats.HalfWide && Mathf.Abs(on.z) < PassengerSeats.HalfLong);
                Assert.AreEqual(does is PassengerDoes.AtTheRudder or PassengerDoes.Steers, Mathf.Abs(on.z - PassengerSeats.ByTheRudder.y) < 0.01f);
            }
    }

    [Test]
    public void ToAnotherPlaceAboardTheyWalkAndDoNotJump()
    {
        var told = Doing(PassengerWords.Keo, PassengerDoes.Sits);
        (told.leftAt, told.leftSince, told.seat) = (PassengerSeats.Rather, 100.0, new Vector2(-0.78f, 1.62f));
        var g = AtSea(Quaternion.Euler(0f, 130f, 0f));
        Vector3 On(double world) => g.raft.Local(alive.Now(PassengerWords.Keo, told, g, world).at);
        var was = On(100.0);
        Assert.Less((new Vector2(was.x, was.z) - told.leftAt).magnitude, 0.01f);
        for (double t = 100.1; t < 106.0; t += 0.1)
        {
            var now = On(t);
            Assert.Less((now - was).magnitude, 0.12f, $"{t}");
            Assert.Less(Mathf.Abs(now.x), PassengerSeats.HalfWide);
            was = now;
        }
        Assert.Less((new Vector2(was.x, was.z) - told.seat).magnitude, 0.01f);
        Assert.IsTrue(alive.Now(PassengerWords.Keo, told, g, 101.5).walks);
        Assert.IsFalse(alive.Now(PassengerWords.Keo, told, g, 105.0).walks);
    }

    [Test]
    public void TheirPlacesAreWhereTheRaftHasThem()
    {
        var d = BoatDesign.Raft;
        Assert.AreEqual(RaftCrossBeams.Middle(1, d.length), PassengerSeats.BeamAt, 0.01f);
        Assert.AreEqual(d.mastForward, PassengerSeats.MastAt, 0.01f);
        Assert.AreEqual((d.beam * 0.5f, d.length * 0.5f), (PassengerSeats.HalfWide, PassengerSeats.HalfLong));
        Assert.AreEqual(RaftCrossBeams.TopOver(new Vector3(-0.42f, 0f, -1.28f), 0f, d.beam / 6f, d.beam, d.length), PassengerSeats.BeamHigh, 0.02f);
        Assert.Less(Mathf.Sqrt(d.sailArea) * 0.5f, PassengerSeats.SailReaches);
        var hand = new Vector3(PassengerSeats.ByTheRudder.x + HandsAboard.OutToTheRudder, HandsAboard.RudderHigh, PassengerSeats.ByTheRudder.y + HandsAboard.RudderBack);
        var tiller = RaftParts.SteerPivot(new RaftParts.Raft(d.length, d.beam, d.depth));
        Assert.Less(Mathf.Abs(hand.x - tiller.x), 0.05f);
        Assert.That(hand.z, Is.InRange(tiller.z, tiller.z + 0.9f * Grips.HandleSize(d.length) - 0.03f));
    }

    [Test]
    public void TheArmLiesAlongTheWayToWhatIsTold()
    {
        foreach (int who in new[] { PassengerWords.Keo, PassengerWords.NetMender, PassengerWords.Weaver })
            for (int bearing = 0; bearing < 360; bearing += 45)
            {
                var told = Doing(who, PassengerDoes.Points);
                var g = AtSea(Quaternion.Euler(0f, 130f, 0f));
                told.sightAt = new Vector2(100f + 700f * Mathf.Sin(bearing * Mathf.Deg2Rad), 200f + 700f * Mathf.Cos(bearing * Mathf.Deg2Rad));
                var n = alive.Now(who, told, g, 23.0);
                Assert.AreEqual(0f, Mathf.DeltaAngle(bearing, n.turn), 1f);
                StringAssert.StartsWith("pointing out to sea", n.act.name);
                Assert.IsNotNull(n.looks);
            }
    }

    [Test]
    public void InTheWaterTheirHeadIsOverItAndTheyComeToHerSide()
    {
        var told = Doing(PassengerWords.Keo, PassengerDoes.HoldsOn);
        told.all[PassengerWords.Keo].at = PassengerIs.InTheWater;
        var g = AtSea(Quaternion.identity);
        told.from = new Vector2(92f, 200f);
        float far = float.PositiveInfinity;
        for (double world = 0.0; world < 12.0; world += 0.5)
        {
            var n = alive.Now(PassengerWords.Keo, told, g, world);
            float tall = alive.life.people[PassengerWords.Keo].frame.height;
            var head = n.at + n.Turned * Vector3.up * (tall * VillageLife.EyeHigh);
            Assert.That(head.y, Is.InRange(0.05f, 0.35f));
            float now = new Vector2(head.x - g.raft.at.x, head.z - g.raft.at.z).magnitude;
            Assert.LessOrEqual(now, far + 0.1f);
            far = now;
        }
        Assert.Less(far, 1.8f);
    }

    [Test]
    public void ByTheirSideTheyAreInNobody()
    {
        int close = 0, seen = 0;
        foreach (var (who, shore) in new[] { (PassengerWords.Keo, PassengerShores.Home), (PassengerWords.NetMender, PassengerShores.Near) })
        {
            var told = PassengerTold.Fresh();
            (told.all[who].at, told.all[who].shore, told.all[who].since) = (PassengerIs.Stays, shore, -1000.0);
            var village = VillageOf(shore);
            var g = new PassengerScene();
            g.villages[shore] = village;
            for (float hour = 7f; hour < 20f; hour += 0.05f)
            {
                g.t[shore] = village.SecondsAt(hour);
                var n = alive.Now(who, told, g, hour);
                if (!n.seen || n.walks) continue;
                seen++;
                foreach (var p in village.life.people)
                    if (village.life.Now(p, g.t[shore]) is { seen: true, walks: false } o && (o.at - n.at).magnitude < 0.42f) close++;
            }
        }
        Assert.Greater(seen, 200);
        Assert.LessOrEqual(close, seen / 50);
    }

    static PersonPose PoseOf(PersonFrame frame, LiveNow n) => Acting.Lay(new PersonPose(frame), n.act, n.actTime, n.seat);

    static PersonActing acting;

    static PersonActing Acting
    {
        get
        {
            if (acting != null) return acting;
            var moves = new PersonMoves();
            foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
            return acting = new PersonActing(moves);
        }
    }

    static Vector3 HandOf(PersonFrame frame, LiveNow n, int side) => n.at + n.Turned * PoseOf(frame, n).at[PersonBones.Hand(side)];

    const float PersonTurnsIn = 0.5f;

    [Test]
    public void AVillagerWhoHaulsHasTheirHandsWhereTheChildsWristsAre()
    {
        var told = Doing(PassengerWords.Keo, PassengerDoes.HoldsOn);
        (told.all[PassengerWords.Keo].at, told.holdsHer, told.hauledBy, told.hauledTo) = (PassengerIs.InTheWater, true, 1, new Vector2(-0.7f, -0.7f));
        var g = AtSea(Quaternion.identity);
        for (float since = 0.5f; since < HaulOver.HeldTo; since += 0.15f)
        {
            told.hauledSince = 50.0 - since;
            var (left, right, _, _) = alive.HaulingHands(told, g, 50.0).Value;
            var middle = Quaternion.Euler(0f, 90f, 0f) * (g.raft.Local((left + right) * 0.5f) - new Vector3(-PassengerSeats.HalfWide + HandsAboard.HaulsFromTheEdge(since), PassengerAlive.RaftHigh, -0.7f));
            var has = HandsAboard.HaulsAt(since, 1f);
            TestContext.Out?.WriteLine($"{since:0.00}: the wrists {middle.y:0.00} up and {middle.z:0.00} ahead, {(left - right).magnitude * 0.5f:0.00} either side; the hands {has.y:0.00}, {has.z:0.00}, {has.x:0.00}");
            Assert.Less(new Vector2(middle.y - has.y, middle.z - has.z).magnitude, 0.12f, $"at {since:0.00}");
        }
    }

    static Vector3[] Hanging(PersonFrame of, LiveNow n) => PoseOf(of, n) is var pose ? new[] { BodyMark.Chest, BodyMark.Belly }.Select(m => n.at + n.Turned * pose.MarkAt(m, 1)).Append(n.at + n.Turned * ((pose.at[PersonBones.Shin(0)] + pose.at[PersonBones.Shin(1)]) * 0.5f)).ToArray() : null;

    [Test]
    public void HauledInTheySlideOverTheLogAndHangFreeOfItNowhere([Values(PassengerWords.Keo, PassengerWords.NetMender, PassengerWords.Weaver)] int who)
    {
        var told = Doing(who, PassengerDoes.HoldsOn);
        (told.all[who].at, told.holdsHer, told.hauledBy, told.hauledTo) = (PassengerIs.InTheWater, true, 1, new Vector2(-0.7f, -0.7f));
        var g = AtSea(Quaternion.identity);
        var frame = alive.life.people[who].frame;
        for (float since = HandsAboard.RisesFrom + HandsAboard.RisesFor; since <= HaulOver.SitsFrom; since += 0.05f)
        {
            told.hauledSince = 50.0 - since;
            var line = Hanging(frame, alive.Now(who, told, g, 50.0)).Select(g.raft.Local).ToList();
            float least = float.PositiveInfinity;
            for (int k = 1; k < line.Count; k++)
                for (int j = 0; j <= 10; j++)
                {
                    var p = Vector3.Lerp(line[k - 1], line[k], j / 10f);
                    if (Mathf.Abs(p.x + PassengerSeats.HalfWide) < 0.08f) least = Mathf.Min(least, p.y - PassengerAlive.RaftHigh);
                }
            if (line.TrueForAll(p => p.x > -PassengerSeats.HalfWide)) continue;
            Assert.That(least, Is.InRange(-0.09f, 0.16f), $"on the log at {since:0.00}: {string.Join(" ", line)}");
        }
    }

    [Test]
    public void WhoeverHaulsIsBentDownToThemWithTheEyesOverTheWaterAndUpAgain([Values(-0.9f, -0.2f, 0.3f)] float stands)
    {
        var told = Doing(PassengerWords.Keo, PassengerDoes.HoldsOn);
        (told.all[PassengerWords.Keo].at, told.holdsHer, told.hauledBy, told.hauledTo) = (PassengerIs.InTheWater, true, 1, new Vector2(stands, -0.4f));
        var g = AtSea(Quaternion.Euler(4f, 30f, -3f));
        var eyes = g.raft.World(new Vector3(stands, 1f, -0.4f));
        var last = Vector3.zero;
        for (float since = 0.02f; since < PassengerVoyage.HaulsFor; since += 0.02f)
        {
            told.hauledSince = 50.0 - since;
            var held = alive.HaulingHands(told, g, 50.0);
            var moves = held is { } h ? BentDown.Moves(eyes, new BentDown.Bend(h.left, h.right, h.inboard, h.share)) : Vector3.zero;
            Assert.Less((moves - last).magnitude, 0.13f, $"no lurch at {since:0.00}");
            last = moves;
            if (since < 0.5f || since > 1.0f) continue;
            var (left, right, _, _) = held.Value;
            Assert.Less(moves.y, -0.1f, "down to the water");
            Assert.Less((eyes + moves - Vector3.up * 0.22f - (left + right) * 0.5f).magnitude, 0.75f, $"an arm reaches at {since:0.00}");
        }
        Assert.Less(last.magnitude, 0.05f, "and up again");
        Assert.AreEqual(Vector3.zero, BentDown.Moves(eyes, null));
    }

    [Test]
    public void HauledInTheirArmsAreInTheHandsThatHaulAndTheyEndOnHerLogs()
    {
        var told = Doing(PassengerWords.Keo, PassengerDoes.HoldsOn);
        (told.all[PassengerWords.Keo].at, told.holdsHer, told.hauledBy, told.hauledTo) = (PassengerIs.InTheWater, true, 1, new Vector2(-0.7f, -0.7f));
        var g = AtSea(Quaternion.identity);
        var child = alive.life.people[PassengerWords.Keo].frame;
        var was = Vector3.zero;
        for (float since = 0f; since <= PassengerVoyage.HaulsFor; since += 0.1f)
        {
            told.hauledSince = 50.0 - since;
            var n = alive.Now(PassengerWords.Keo, told, g, 50.0);
            Assert.IsTrue(n.seen);
            if (was != Vector3.zero) Assert.Less((n.at - was).magnitude, 0.35f, $"at {since:0.0}");
            was = n.at;
            var held = alive.HaulingHands(told, g, 50.0).Value;
            if (since > PersonTurnsIn && since < HaulOver.HeldTo) Assert.Greater(held.share, 0.95f, $"held at {since:0.0}");
            if (since < 0.7f || since > HaulOver.HeldTo) continue;
            foreach (int hand in new[] { 0, 1 })
            {
                var arm = HandOf(child, n, hand);
                Assert.Less(Mathf.Min((arm - held.left).magnitude, (arm - held.right).magnitude), 0.16f, $"hand {hand} at {since:0.0}: {arm} between {held.left} and {held.right}");
            }
        }
        var up = g.raft.Local(was);
        Assert.AreEqual(PassengerAlive.RaftHigh, up.y, 0.05f);
        Assert.Less(Mathf.Abs(up.x), PassengerSeats.HalfWide);
    }

    static (LiveNow kin, LiveNow came) Met(int who, float since)
    {
        var stood = new LiveNow { seen = true, share = 1f, act = PersonActs.Of("listening, standing"), at = new Vector3(3f, 1f, 4f), turn = 70f };
        return PassengerMeets.At(who, stood, new Vector3(3.5f, 1f, 4.5f), KinOf(who).height, alive.life.people[who].frame.height, since);
    }

    static PersonFrame KinOf(int who) => VillageOf(PassengerTold.KinShore(who)).life.people[PassengersKept.MeetsThem(who, PassengerTold.KinShore(who))].frame;

    [Test]
    public void TheChildIsLiftedSwungRoundAndSetDownWithTwoHandsOnItsRibs()
    {
        float turned = 0f, highest = 0f, was = Met(PassengerWords.Keo, 0f).kin.turn;
        var child = alive.life.people[PassengerWords.Keo].frame;
        for (float since = 0f; since < PassengerMeets.SwungFor; since += 0.05f)
        {
            var (kin, came) = Met(PassengerWords.Keo, since);
            turned += Mathf.DeltaAngle(was, kin.turn);
            was = kin.turn;
            highest = Mathf.Max(highest, came.at.y - 1f);
            if (since < 0.8f || since > PassengerMeets.SwungFor - 0.7f) continue;
            var ribs = came.at + came.Turned * Vector3.up * (PassengerMeets.Ribs * child.height);
            for (int s = 0; s < 2; s++) Assert.Less((HandOf(KinOf(PassengerWords.Keo), kin, s) - ribs).magnitude, 0.24f, $"hand {s} at {since:0.00}: {Quaternion.Inverse(came.Turned) * (HandOf(KinOf(PassengerWords.Keo), kin, s) - ribs)}");
        }
        Assert.That(turned, Is.InRange(480f, 620f));
        Assert.Greater(highest, 0.3f);
        Assert.AreEqual(1f, Met(PassengerWords.Keo, PassengerMeets.SwungFor).came.at.y, 0.03f);
    }

    static (PassengerTold told, PassengerScene g) HomeAgain(string want, float hour)
    {
        var told = PassengerTold.Fresh();
        var one = told.all[PassengerWords.Weaver];
        (one.at, one.since, one.cameOn, told.want, told.brings) = (PassengerIs.IsMet, 100.0, 1, want, PassengerWants.Named(want) is { glad: true, kind: WantKind.Fetch });
        var g = new PassengerScene { sea = 0f };
        g.villages[PassengerShores.Home] = home;
        g.asks[PassengerShores.Home] = AsksAt(PassengerShores.Home);
        g.t[PassengerShores.Home] = home.SecondsAt(hour);
        return (told, g);
    }

    [TestCase(9.5f)]
    [TestCase(13f)]
    [TestCase(16.5f)]
    public void TheWeaversMotherStandsUpAndWhatWasBroughtGoesFromHandToHand(float hour)
    {
        var (told, g) = HomeAgain("mangrove-2", hour);
        float from = g.t[PassengerShores.Home];
        var mother = home.life.people[HomeCast.Riramu].frame;
        var weaver = alive.life.people[PassengerWords.Weaver].frame;
        int had = 0;
        LiveNow? before = null;
        for (float since = 0.05f; since < PassengerVoyage.MetFor; since += 0.05f)
        {
            g.t[PassengerShores.Home] = from + since;
            var both = alive.Meeting(PassengerWords.Weaver, told, g, since);
            Assert.IsNotNull(both, $"she is there at {hour}");
            var (kin, came) = both.Value;
            bool hers = kin.act.thing == PersonThing.Bundle, theirs = came.act.thing == PersonThing.Bundle;
            Assert.IsTrue(hers ^ theirs, $"one of them has it at {since:0.00}: {kin.act.name}, {came.act.name}");
            Assert.IsFalse(since > PassengerMeets.StandsUp && kin.act.Seated, "she is on her feet");
            if (before is { } was) Assert.Less((came.at - was.at).magnitude, 0.12f, $"no jump at {since:0.00}");
            before = came;
            if (hers) had++;
            if (since < PassengerMeets.HoldsOut + PassengerMeets.Changes || since > PassengerMeets.LetsGo) continue;
            foreach (int hand in new[] { 0, 1 }) Assert.Less((HandOf(mother, kin, hand) - HandOf(weaver, came, 1 - hand)).magnitude, 0.3f, $"four hands on it at {since:0.00}");
        }
        Assert.Greater(had, 60, "and she keeps it");
    }

    [Test]
    public void ComingHomeWithNothingTheyAreHeldByTheArms()
    {
        var (told, g) = HomeAgain("palms-1", 9.5f);
        var (kin, came) = alive.Meeting(PassengerWords.Weaver, told, g, 3f).Value;
        Assert.AreEqual(("holding each other by the arms, standing", "holding each other by the arms, standing"), (kin.act.name, came.act.name));
    }

    [Test]
    public void FromTheMeetingTheyWalkOnIntoTheirDayWithNoJump()
    {
        var (told, g) = HomeAgain("downs-2", 9.5f);
        var one = told.all[PassengerWords.Weaver];
        float from = g.t[PassengerShores.Home];
        var rule = new PassengerVoyage(told, World1);
        var s = new PassengerSeen { raft = true, day = 1, hour = 9.5f, atShore = PassengerShores.Home, world = 100.0 };
        Vector3? was = null;
        for (int k = 0; k < 1200 && one.at != PassengerIs.Home; k++)
        {
            (s.world, s.real) = (s.world + Tick, Tick);
            g.t[PassengerShores.Home] = from + k * Tick;
            PassengerPlaces.Metres(s, told, g);
            rule.Step(s);
            if (one.at == PassengerIs.Home) break;
            var n = alive.Now(PassengerWords.Weaver, told, g, s.world);
            Assert.IsTrue(n.seen, $"{one.at}");
            if (was is { } w) Assert.Less(new Vector2(n.at.x - w.x, n.at.z - w.z).magnitude, 0.45f, $"{one.at} at {s.world - one.since:0.0}");
            was = n.at;
        }
        Assert.AreEqual(PassengerIs.Home, one.at);
        Assert.AreEqual((false, "downs-2", 1), (told.brings, told.brought.Single().want, told.brought.Single().day));
        Assert.Less((was.Value - PassengerAlive.OwnPlace(g, PassengerWords.Weaver)).magnitude, 1.5f);
        Assert.IsTrue(PassengerTold.TryRead(told.Text(), out var again));
        Assert.AreEqual(told.Text(), again.Text());
    }

    [Test]
    public void WhatWasBroughtLiesAtTheLoomFromTheDayAfterUnlessTheCrewsWallHasIt()
    {
        var brought = PassengerWants.All.Where(w => w.glad && w.kind == WantKind.Fetch).Select((w, i) => (want: w.name, day: 1 + i)).ToList();
        foreach (var (want, _) in brought)
        {
            Assert.IsTrue(FetchedThings.Has(want), want);
            Assert.Greater(FetchedThings.Of(want).grown.Sum(g => g.triangles.Count), 60, want);
        }
        Assert.IsEmpty(FetchedThings.InTheVillage(home.plan, brought.Take(1).ToList(), 1, null), "not the same day");
        var lie = FetchedThings.InTheVillage(home.plan, brought, 99, null);
        Assert.AreEqual(FetchedThings.Most, lie.Count);
        Assert.AreEqual(brought[^1].want, lie[0].want, "the newest in front");
        foreach (var (want, at, _) in lie)
        {
            Assert.IsFalse(home.Walled(new Vector2(at.x, at.z)), want);
            foreach (var o in lie.Where(o => o.want != want)) Assert.Greater((o.at - at).magnitude, 0.3f);
        }
        Assert.AreEqual(FetchedThings.Most, FetchedThings.InTheVillage(home.plan, brought, 99, (want, _) => want == brought[^1].want).Count(l => l.want != brought[^1].want));
    }

    [Test]
    public void WhoeverPromisedComesDownWithTheirBundle()
    {
        var v = new Voyage(PassengerWords.NetMender);
        (v.One.promised, v.One.agreed) = (1, true);
        bool carried = false;
        for (int k = 0; k < 3000 && !carried; k++)
        {
            v.Step();
            carried |= v.One.at == PassengerIs.Asks && v.now.act?.name == "carrying a bundle, going";
        }
        Assert.IsTrue(carried);
    }

    [Test]
    public void TheOldOnesHoldEachOtherByTheArms()
    {
        var (kin, came) = Met(PassengerWords.NetMender, 3f);
        PersonFrame his = KinOf(PassengerWords.NetMender), theirs = alive.life.people[PassengerWords.NetMender].frame;
        Assert.AreEqual(180f, Mathf.Abs(Mathf.DeltaAngle(kin.turn, came.turn)), 0.5f);
        foreach (var (a, fa, b, fb) in new[] { (kin, his, came, theirs), (came, theirs, kin, his) })
            for (int s = 0; s < 2; s++)
            {
                var hand = HandOf(fa, a, s);
                var pose = PoseOf(fb, b);
                float near = float.PositiveInfinity;
                for (int o = 0; o < 2; o++)
                    for (int k = 0; k <= 10; k++)
                        near = Mathf.Min(near, (hand - (b.at + b.Turned * Vector3.Lerp(pose.at[PersonBones.UpperArm(o)], pose.at[PersonBones.LowerArm(o)], k / 10f))).magnitude);
                Assert.Less(near, 0.17f, $"hand {s}: {Quaternion.Inverse(b.Turned) * (hand - b.at)}, arms {pose.at[PersonBones.UpperArm(0)]} {pose.at[PersonBones.LowerArm(0)]} {pose.at[PersonBones.UpperArm(1)]} {pose.at[PersonBones.LowerArm(1)]}");
            }
        Assert.Greater(PassengerMeets.HeldFor, PassengerVoyage.SilentFor);
    }

    sealed class Shore
    {
        public readonly PassengerScene g = AtSea(Quaternion.Euler(0f, 40f, 0f));
        public readonly PassengerTold told = Doing(PassengerWords.Weaver, PassengerDoes.Sits);

        public static float Ground(Vector2 p) => (p.x - 118f) * 0.08f;

        public Shore(WantKind kind, bool railed = false)
        {
            if (railed) g.raft = new ShipNow { there = true, at = new Vector3(70f, 2.9f, 200f), turn = Quaternion.Euler(0f, 40f, 0f) };
            (g.railed, told.railed) = (railed, railed);
            (told.goal, told.goalAt, told.want) = (7, new Vector2(500f, 200f), PassengerWants.All.First(w => w.kind == kind).name);
            if (railed) told.seat = PassengerSeats.OnTheShip[1];
            g.villages[PassengerShores.Told] = new BareShore(Ground);
        }

        public void Finds(PassengerSeen s)
        {
            if (told.on != null)
            {
                g.asks[PassengerShores.Told] = new Vector3(told.on.From.x, Ground(told.on.From), told.on.From.y);
                g.looksAt = new Vector3(told.on.To.x, Ground(told.on.To), told.on.To.y);
            }
            bool toHer = told.all[PassengerWords.Weaver].at == PassengerIs.WaitsByHer;
            if (toHer ? s.toHer != null : s.way != null) return;
            var heading = g.raft.turn * Vector3.forward;
            var foot = g.railed ? PassengerWays.FootOfHerSide(g, told.seat) : g.raft.at;
            var steps = new StepsAshore(Ground, _ => 4f, g.sea, 1.6f, new Vector2(foot.x, foot.z), g.railed);
            float wide = g.railed ? 0.1f : PassengerSeats.HalfWide, long_ = g.railed ? 0.1f : PassengerSeats.HalfLong;
            Assert.IsTrue(steps.Find(new Vector2(heading.x, heading.z).normalized, wide, long_, PassengerAlive.RaftHigh, Vector2.right, toHer ? told.on.From : null));
            PassengerPlaces.Known(s, steps, toHer, p => p);
        }
    }

    [TestCase(WantKind.Fetch, false)]
    [TestCase(WantKind.See, false)]
    [TestCase(WantKind.Stand, false)]
    [TestCase(WantKind.Fetch, true)]
    public void OnABareShoreTheyGoAshoreAndComeBackWithNoJump(WantKind kind, bool ship)
    {
        var shore = new Shore(kind, ship);
        var (g, told) = (shore.g, shore.told);
        var alone = new PassengerAlive(rows, frames, World1);
        var rule = new PassengerVoyage(told, World1);
        var s = new PassengerSeen { raft = true, day = 1, hour = 10f, toldHere = 7, seat = told.seat, railed = ship, at = new Vector2(g.raft.at.x, g.raft.at.z) };
        s.told.Add(new ShoreHeardOf { key = 7, land = "mangrove", at = told.goalAt, half = 380f });
        var been = new HashSet<PassengerIs>();
        var swam = false;
        Vector3? was = null;
        const float tick = 0.05f;
        for (int k = 0; k < 9000 && !(been.Contains(PassengerIs.WaitsByHer) && told.all[2].at == PassengerIs.Aboard); k++)
        {
            s.world += tick;
            s.real = tick;
            s.crew.Clear();
            bool aboard = told.all[2].at == PassengerIs.WaitsByHer && s.world - told.all[2].since > told.all[2].takes + 10f || told.all[2].at == PassengerIs.Boards;
            s.crew.Add(new PassengerCrew { id = 0, aboard = aboard, at = s.at });
            shore.Finds(s);
            PassengerPlaces.Metres(s, told, g);
            rule.Step(s);
            shore.Finds(s);
            been.Add(told.all[2].at);
            var n = alone.Now(PassengerWords.Weaver, told, g, s.world);
            Assert.IsTrue(n.seen, $"{told.all[2].at}");
            var middle = n.at + n.Turned * Vector3.up * 0.8f;
            swam |= n.act.name.StartsWith("swimming");
            if (was is { } w && s.world - told.all[2].since > 0.2f) Assert.Less((middle - w).magnitude, 0.3f, $"{told.all[2].at} {n.act.name} at {s.world - told.all[2].since:0.0}");
            was = middle;
        }
        CollectionAssert.IsSubsetOf(new[] { PassengerIs.ComesAshore, PassengerIs.Looks, PassengerIs.WaitsByHer, PassengerIs.Boards, PassengerIs.Aboard }, been);
        Assert.IsTrue(swam, "over deep water they swim");
        Assert.Greater(Shore.Ground(new Vector2(g.looksAt.x, g.looksAt.z)), 0f);
    }

    [Test]
    public void UpTheGangwayTheyComeToTheirPlaceOnTheShipWithNoJump()
    {
        var g = AtSea(Quaternion.Euler(0f, 90f, 0f));
        (g.raft.at, g.railed, g.villages[PassengerShores.Home]) = (new Vector3(100f, 2.9f, 200f), true, home);
        g.asks[PassengerShores.Home] = new Vector3(80f, 1f, 210f);
        g.gangway = new[] { new Vector3(83f, 1f, 210f), new Vector3(92f, 2f, 208f), g.raft.World(new Vector3(-3.3f, -0.1f, ShipPlan.GangwayPort)) };
        var told = Doing(PassengerWords.NetMender, PassengerDoes.Sits);
        var one = told.all[PassengerWords.NetMender];
        (told.railed, told.seat, one.at, one.since) = (true, PassengerSeats.OnTheShip[0], PassengerIs.Boards, 0.0);
        one.takes = PassengerWays.ToTheSeat(g, PassengerShores.Home, told.seat) / PassengerPaces.Walks(PassengerWords.NetMender) + PassengerVoyage.StepsAboard;
        var was = g.asks[PassengerShores.Home];
        for (double world = 0.0; world < one.takes; world += 0.1)
        {
            var n = alive.Now(PassengerWords.NetMender, told, g, world);
            StringAssert.StartsWith("walking", n.act.name);
            Assert.Less((n.at - was).magnitude, 0.2f, $"at {world:0.0}");
            was = n.at;
        }
        Assert.Less((g.raft.Local(was) - new Vector3(told.seat.x, ShipPlan.MainDeck, told.seat.y)).magnitude, 0.2f);
    }

    [Test]
    public void AHandRaisedToWhoeverAsksIsTheirsUntilItIsLetDown()
    {
        var hands = new HandsMeant { asks = new Vector2(0f, 5f) };
        Assert.IsTrue(hands.For(1, true, Vector2.zero, 0f));
        Assert.IsFalse(hands.For(2, true, Vector2.zero, 180f), "looking the other way it is for somebody else");
        hands.asks = null;
        Assert.IsTrue(hands.For(1, true, Vector2.zero, 90f), "they have gone aboard and the hand is still up");
        hands.asks = new Vector2(0f, 5f);
        Assert.IsFalse(hands.For(2, true, Vector2.zero, 0f), "and one raised to a neighbour stays that neighbour's");
        Assert.IsFalse(hands.For(1, false, Vector2.zero, 0f));
        hands.asks = null;
        Assert.IsFalse(hands.For(1, true, Vector2.zero, 0f));
    }

    [Test]
    public void OnlyWhatTheBoardWasPromisedMakesAShoreSomebodyChoosesOn()
    {
        var near = new AskPlace(AskPlaces.Near, new Vector2(900f, 0f), new[] { AskPlaces.FlaxGood }, null, 5, true, 200f);
        var forest = new AskPlace(AskPlaces.Forest, new Vector2(2500f, 0f), new[] { AskPlaces.ResinGood }, null, 6, false, 300f);
        var valley = new AskPlace(AskPlaces.Valley, new Vector2(0f, 3000f), new[] { AskPlaces.FlaxGood }, null, 7, false, 250f);
        Ask Of(string good, AskState state) => new() { giver = AskPlaces.Home, state = state, steps = new List<AskStep> { new() { kind = DeedKind.Gave, what = good } } };
        List<ShoreHeardOf> Told(params Ask[] asks)
        {
            var told = new List<ShoreHeardOf> { new() { key = 7, land = "downs", at = valley.at, half = 250f } };
            AskedOfTheBoard.Into(asks, new[] { near, forest, valley }, Vector2.zero, told);
            return told;
        }
        Assert.AreEqual(1, Told(Of(AskPlaces.FlaxGood, AskState.Offered), Of(AskPlaces.CoconutGood, AskState.Taken)).Count);
        var flax = Told(Of(AskPlaces.FlaxGood, AskState.Taken));
        Assert.AreEqual((1, 7L, PassengerWants.Flax), (flax.Count, flax[0].key, flax[0].good), "the valley, not the near village, once");
        var both = Told(Of(AskPlaces.ResinGood, AskState.Taken), Of(AskPlaces.ResinGood, AskState.Taken), Of(AskPlaces.FlaxGood, AskState.Taken));
        Assert.AreEqual(2, both.Count);
        Assert.AreEqual(6L, both.Find(x => x.good == PassengerWants.Resin).key);
    }
}
