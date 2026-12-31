// The village's people carried (PeopleCarried, AboardAlive), household by household as a crew's raised hands ask them, on the home island's own beach and at the Evening Door's: a crossing told from the first hand to the last ashore, by two machines, one of them joined half way, with the same people in the same places; saved with half of them aboard and read back; nobody in anybody on the gangway, nobody through a rail or over the side, nobody walking faster than people walk; and nobody stood in by a player in five minutes of a fresh sea.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CarryingTests
{
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    [OneTimeSetUp]
    public void Read()
    {
        rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
    }

    static string Name(int who) => typeof(HomeCast).GetFields().First(f => f.IsLiteral && f.Name != "Count" && (int)f.GetRawConstantValue() == who).Name;

    sealed class Machine
    {
        public readonly AboardAlive alive = new(rows, frames, null, 7);
        public PeopleCarried told;
        public ShipNow ship;
        public CarryGround ground = Ground();
        public readonly List<Vector3> crew = new();
        public readonly Vector3[] at = new Vector3[CarryPlan.People], local = new Vector3[CarryPlan.People];
        public readonly LiveNow[] now = new LiveNow[CarryPlan.People];

        public void Look(double world, float dt)
        {
            float hour = Hour(world);
            alive.sway.Step(ship.turn, dt);
            for (int i = 0; i < CarryPlan.People; i++) local[i] = alive.Local(i, told, ship, ground, world, hour, 0, 0, out bool on) is { seen: true } n ? on ? n.at : ship.Local(n.at) : Vector3.down * 100f;
            alive.MakeRoom(told, ship, crew, local, dt);
            for (int i = 0; i < CarryPlan.People; i++)
            {
                now[i] = alive.Now(i, told, ship, ground, world, hour);
                at[i] = now[i].at;
            }
        }
    }

    const double Begins = 12000.0;

    static float Hour(double world) => (float)((world - Begins) / 50.0 + 9.0) % 24f;

    static CarryGround Ground()
    {
        var g = new CarryGround { beach = new Vector3[24], beachTurn = new float[24], landed = new Vector3[24], landedTurn = new float[24], sea = 0f };
        for (int i = 0; i < 24; i++)
        {
            int h = CarryPlan.HouseholdOf(i), k = Array.IndexOf(CarryPlan.Households[h], i);
            g.beach[i] = new Vector3(-30f - 0.9f * k, 1.2f, -20f + 3.4f * h);
            g.beachTurn[i] = 90f;
            g.landed[i] = new Vector3(60f + 0.9f * k, 1f, 1000f - 12f + 3f * h);
            g.landedTurn[i] = 270f;
        }
        g.toTheGangway = new[] { new Vector3(-22f, 1.2f, 0f), new Vector3(-10f, 2f, 0f), new Vector3(-4.6f, 2f, 2.5f) };
        g.height = p => p.y > 500f ? Mathf.Clamp((p.x - 50f) * 0.066f, -2.6f, 3f) : p.x < -10f ? 1.2f : -8f;
        return g;
    }

    static ShipNow At(Vector3 place, float yaw, double t, float sea) => new() { there = true, at = place + Vector3.up * (-ShipPlan.Waterline + sea * 0.4f * Mathf.Sin((float)(t * 0.9))), turn = Quaternion.Euler(sea * 2.5f * Mathf.Sin((float)(t * 1.3)), yaw, sea * 8f * Mathf.Sin((float)(t * 0.8))) };

    static CarrySeen Seen(Machine m, double world) => new()
    {
        world = world, hour = Hour(world), day = (int)(world / 1200.0), toTheGangway = i => m.alive.GangwayMetres(i, m.ground), toTheirPlace = i => m.alive.DeckMetres(i, m.ground.gangwaySide, m.told.now),
        toTheSide = i => m.alive.DeckMetres(i, m.told.land.side, m.told.now), toTheShore = i => m.alive.ShoreSeconds(i, m.told, m.ship, m.ground), raisedTo = new List<int>(),
    };

    static Machine Host()
    {
        var m = new Machine { told = new PeopleCarried { begun = true } };
        m.told.BeginsAgain();
        return m;
    }

    [Test]
    public void TheTextIsReadBackAndRubbishIsRefused()
    {
        Assert.AreEqual("", new PeopleCarried().Text());
        Assert.IsTrue(PeopleCarried.TryRead("", out var none));
        Assert.IsFalse(none.begun);
        var c = new PeopleCarried { begun = true, lively = true, sailedOn = 9, fire = HomeCast.Kas, fireFrom = HomeCast.Nel, fireAt = 1234.5, now = DeckHours.Below, was = DeckHours.Day, gathered = 77.25, sight = new Vector2(42000f, 300f), sightAt = 50.5, land = new LandedBy { there = true, side = -1, shore = new Vector2(41000.5f, 20f), inland = new Vector2(1f, 0f) } };
        c.people[3] = new CarriedOne { where = CarriedAt.Boarding, at = 100.25, gate = 160.5 };
        c.people[5].where = CarriedAt.Aboard;
        Assert.IsTrue(PeopleCarried.TryRead(c.Text(), out var read));
        Assert.AreEqual(c.Text(), read.Text());
        TestContext.Out?.WriteLine($"{c.Text().Length} letters: {c.Text()}");
        foreach (string bad in new[] { "x", c.Text().Replace("aboard1", "aboard9"), c.Text().Replace("100.25", "NaN"), c.Text().Substring(8), c.Text().Replace(";1,0", ";88,0"), c.Text() + ";" }) Assert.IsFalse(PeopleCarried.TryRead(bad, out _), bad);
    }

    [Test]
    public void AHandBringsAHouseholdAndTwoHandsTwoAndTheOthersWait()
    {
        var m = Host();
        m.ship = At(Vector3.zero, 0f, 0.0, 0f);
        var s = Seen(m, Begins);
        s.raisedTo.Add(HomeCast.Vikir);
        m.told.Step(s);
        Assert.AreEqual(0, m.told.Count(CarriedAt.Boarding), "no gangway, nobody comes");
        s.gangway = -1;
        s.raisedTo.Add(HomeCast.Sugon);
        m.told.Step(s);
        Assert.AreEqual(10, m.told.Count(CarriedAt.Boarding));
        Assert.AreEqual(14, m.told.Count(CarriedAt.Ashore));
        double done = 0.0;
        var last = new Vector3[24];
        for (double t = Begins; t < Begins + 260.0; t += 0.1)
        {
            s = Seen(m, t);
            s.gangway = -1;
            m.told.Step(s);
            m.ship = At(Vector3.zero, 0f, t, 0.05f);
            m.Look(t, 0.1f);
            for (int i = 0; i < 24; i++)
            {
                Assert.IsTrue(m.now[i].seen, Name(i));
                if (t > Begins) Assert.Less((m.at[i] - last[i]).magnitude, 0.42f, $"{Name(i)} jumps {t - Begins:0.0} s in, to {m.local[i]}, {m.now[i].act.name}");
                last[i] = m.at[i];
                for (int k = 0; k < i; k++)
                    if (m.now[i].walks && m.now[k].walks && m.at[i].y > 1.95f && m.at[k].y > 1.95f && !Together(i, k)) Assert.Greater((m.at[i] - m.at[k]).magnitude, 0.42f, $"{Name(i)} in {Name(k)} {t - Begins:0.0} s in at {m.local[i]}");
            }
            if (done == 0.0 && m.told.Count(CarriedAt.Aboard) == 10) done = t - Begins;
        }
        TestContext.Out?.WriteLine($"two households aboard and sat down {done:0} s after the hands went up");
        Assert.That(done, Is.InRange(30.0, 200.0));
        Assert.AreEqual(14, m.told.Count(CarriedAt.Ashore));
        for (int i = 0; i < 24; i++)
            if (m.told.InTheShip(i)) Assert.Less((m.local[i] - CarryPlan.Day[i].at).magnitude, 0.01f, Name(i));
    }

    static bool Together(int a, int b) => PeopleCarried.Leads(a) == b || PeopleCarried.Leads(b) == a;

    static void AllAboard(Machine m, double world)
    {
        m.told.AllOf(CarriedAt.Aboard, world);
        (m.told.sailedOn, m.told.gathered) = ((int)(world / 1200.0), world - 1000.0);
        m.told.BeginsAgain();
    }

    [Test]
    public void AWholeCrossingIsTheSameOnTwoMachinesAndForOneWhoJoinsHalfWay()
    {
        Machine host = Host(), friend = new() { told = new PeopleCarried() }, late = null;
        double t = Begins;
        int asked = 0;
        float worst = 0f;
        var seen = new HashSet<string>();
        void Tick(CarrySeen s, float sea, Vector3 place, float yaw)
        {
            host.ship = friend.ship = At(place, yaw, t, sea);
            host.told.Step(s);
            Assert.IsTrue(PeopleCarried.TryRead(host.told.Text(), out friend.told));
            host.Look(t, 0.2f);
            friend.Look(t, 0.2f);
            if (late != null)
            {
                Assert.IsTrue(PeopleCarried.TryRead(host.told.Text(), out late.told));
                late.ship = host.ship;
                late.Look(t, 0.2f);
            }
            for (int i = 0; i < 24; i++)
            {
                worst = Mathf.Max(worst, (host.at[i] - friend.at[i]).magnitude, late != null && t > lateFrom + 5.0 ? (host.at[i] - late.at[i]).magnitude : 0f);
                Assert.AreEqual(host.now[i].act, friend.now[i].act);
                seen.Add(host.now[i].act.name);
            }
            t += 0.2;
        }
        while (host.told.Count(CarriedAt.Aboard) < 24)
        {
            var s = Seen(host, t);
            s.gangway = -1;
            if (asked < 8 && t > Begins + asked * 25.0) s.raisedTo.Add(CarryPlan.Households[(asked++ * 3) % 8][0]);
            Tick(s, 0.05f, Vector3.zero, 0f);
            Assert.Less(t, Begins + 700.0, string.Join(", ", Enumerable.Range(0, 24).Where(i => !host.told.InTheShip(i)).Select(i => $"{Name(i)} {host.told.people[i].where}")));
        }
        TestContext.Out?.WriteLine($"everybody aboard {t - Begins:0} s after the first hand");
        double sails = t;
        while (t < sails + 1500.0)
        {
            var s = Seen(host, t);
            float into = (float)(t - sails);
            s.lively = into is > 300f and < 700f;
            s.heavy = into is > 400f and < 560f;
            if (into > 60f && into < 62f) s.sighted = new Vector2(42000f, 300f);
            if (late == null && into > 750f) (late, lateFrom) = (new Machine(), t);
            Tick(s, s.heavy ? 1.6f : s.lively ? 1f : 0.3f, new Vector3(0f, 0f, into), 90f);
        }
        Assert.AreEqual(24, host.told.Count(CarriedAt.Aboard));
        double comes = t;
        asked = 0;
        while (host.told.Count(CarriedAt.Landed) < 24)
        {
            var s = Seen(host, t);
            s.land = new LandedBy { there = true, side = 1, shore = new Vector2(50f, 1000f), inland = new Vector2(1f, 0f) };
            if (asked < 8 && t > comes + 2.0 + asked * 22.0 && host.told.Settled(t)) s.raisedTo.Add(CarryPlan.Households[(asked++ * 3 + 2) % 8][0]);
            Tick(s, 0.05f, new Vector3(12f, 0f, 1000f), 0f);
            Assert.Less(t, comes + 900.0, string.Join(", ", Enumerable.Range(0, 24).Where(i => host.told.people[i].where != CarriedAt.Landed).Select(i => $"{Name(i)} {host.told.people[i].where}")));
        }
        TestContext.Out?.WriteLine($"everybody ashore {t - comes:0} s after the first hand there; the most two machines were apart {worst:0.000} m; seen: {string.Join("; ", seen.OrderBy(a => a))}");
        Assert.Less(worst, 0.03f);
        foreach (string a in new[] { "carrying the fire, going", "giving an arm, going", "running away", "the pot between two, right hand, going", "holding on, on the ground", "pointing out to sea, standing", "drinking from the bowl, on the ground", "handing on the fire to the left, on the ground", "asleep, lying", "asleep on the knees, knees up", "the fire held high, going", "bearing somebody, going", "on somebody's back", "down the side, going" }) Assert.That(seen, Does.Contain(a));
    }

    double lateFrom;

    [Test]
    public void ASingerWhoLivesWithThemSingsAtDuskAndTheLoreKeeperHumsWithTheRest()
    {
        var m = Host();
        AllAboard(m, Begins);
        float hour = CrossingSong.From + (CrossingSong.Round(2) + 4f) / 50f;
        float Most(int who, int singers) => Enumerable.Range(0, 60).Max(k => CrossingSong.Mouth(who, hour + k * 0.002f, 50f, 2, 0, singers) ?? 0f);
        int first = CarryPlan.People;
        Assert.Greater(Most(CarryPlan.Sings, 0), 0.3f, "with no singer aboard it is hers");
        Assert.Greater(Most(first, 2), 0.3f);
        Assert.That(Most(CarryPlan.Sings, 2), Is.InRange(0.01f, Most(first, 2) * 0.5f), "she hums");
        Assert.Greater(Most(first + 1, 2), 0.01f, "and so does the other");
        Assert.AreEqual(0f, Most(HomeCast.Kal, 2));
        m.told.singers = 2;
        Assert.IsTrue(m.alive.AtSong(first, m.told, Begins));
        Assert.IsFalse(m.alive.AtSong(first + 2, m.told, Begins), "there are two");
        Assert.IsTrue(PeopleCarried.TryRead(m.told.Text(), out var read));
        Assert.AreEqual(2, read.singers);
    }

    [Test]
    public void SavedWithHalfOfThemAboardItGoesOn()
    {
        var m = Host();
        m.ship = At(Vector3.zero, 0f, 0.0, 0f);
        double t = Begins;
        for (; t < Begins + 60.0; t += 0.2)
        {
            var s = Seen(m, t);
            s.gangway = -1;
            if (t < Begins + 0.1) s.raisedTo.AddRange(new[] { HomeCast.Nel, HomeCast.Neth, HomeCast.Sukir, HomeCast.Famer });
            m.told.Step(s);
        }
        string saved = m.told.Text();
        Assert.IsTrue(PeopleCarried.TryRead(saved, out var read));
        var again = new Machine { told = read, ship = m.ship };
        again.told.BeginsAgain();
        for (; t < Begins + 400.0; t += 0.2)
        {
            var s = Seen(again, t);
            s.gangway = -1;
            if (t > Begins + 100.0) s.raisedTo.AddRange(CarryPlan.Households.Select(h => h[0]));
            again.told.Step(s);
        }
        Assert.AreEqual(24, again.told.Count(CarriedAt.Aboard), again.told.Text());
    }

    [Test]
    public void AGangwayThatLiftsLeavesBehindWhoIsNotAcross()
    {
        var m = Host();
        m.ship = At(Vector3.zero, 0f, 0.0, 0f);
        for (double t = Begins; t < Begins + 200.0; t += 0.2)
        {
            var s = Seen(m, t);
            s.gangway = t < Begins + 38.0 ? -1 : 0;
            if (t < Begins + 0.1) s.raisedTo.Add(HomeCast.Nel);
            m.told.Step(s);
        }
        TestContext.Out?.WriteLine($"{m.told.Count(CarriedAt.Aboard)} aboard, {m.told.Count(CarriedAt.Ashore)} still ashore");
        Assert.AreEqual(0, m.told.Count(CarriedAt.Boarding));
        Assert.AreEqual(24, m.told.Count(CarriedAt.Aboard) + m.told.Count(CarriedAt.Ashore));
    }

    [Test]
    public void InFiveMinutesOfAStrongWindNobodyStandsInAPlayerThroughARailOrOverTheSide()
    {
        foreach (var (heavy, from) in new[] { (false, 9f), (false, 20.3f), (true, 9f) })
        {
            var m = Host();
            double t0 = Begins + (from - 9f) * 50.0;
            AllAboard(m, t0);
            if (from > 20f) (m.told.now, m.told.was) = (DeckHours.Day, DeckHours.Day);
            var goals = new[] { new Vector3(0f, ShipPlan.MainDeck, -7.9f), new Vector3(-1.6f, ShipPlan.MainDeck, 4.4f), ShipPlan.Helm, new Vector3(1.7f, ShipPlan.MainDeck, 4.4f), new Vector3(0.6f, ShipPlan.LowerDeck, 6.2f), new Vector3(0.5f, ShipPlan.ForeDeck, 11.3f), new Vector3(-1.4f, ShipPlan.MainDeck, -1.5f), new Vector3(0f, ShipPlan.LowerDeck, -4.4f) };
            var blind = new DeckWays();
            var walkers = new[] { (goal: 0, way: (Vector3[])null, gone: 0f, at: goals[0]), (goal: 3, way: null, gone: 0f, at: goals[3]) };
            float least = float.PositiveInfinity, passing = float.PositiveInfinity, inside = 0f, seconds = 0f;
            string where = "";
            for (double t = t0; t < t0 + 300.0; t += 0.1)
            {
                var s = Seen(m, t);
                s.lively = true;
                s.heavy = heavy && t > t0 + 60.0 && t < t0 + 170.0;
                m.told.Step(s);
                m.ship = At(Vector3.zero, 40f, t, 1.3f);
                m.crew.Clear();
                for (int k = 0; k < walkers.Length; k++)
                {
                    var w = walkers[k];
                    if (w.way == null || w.gone >= DeckWays.Length(w.way))
                    {
                        int next = (w.goal + 1 + k * 2) % goals.Length;
                        w = (next, blind.Way(w.at, goals[next]), 0f, w.at);
                        Assert.IsNotNull(w.way, $"a player from {w.at} to {goals[next]}");
                    }
                    w.gone += 0.13f;
                    w.at = DeckWays.Along(w.way, w.gone, out _);
                    walkers[k] = w;
                    m.crew.Add(w.at);
                }
                m.Look(t, 0.1f);
                for (int i = 0; i < 24; i++)
                {
                    var at = m.ship.Local(m.at[i]);
                    seconds += 0.1f;
                    foreach (var p in m.crew)
                    {
                        if (Mathf.Abs(p.y - at.y) > 1f) continue;
                        float off = new Vector2(p.x - at.x, p.z - at.z).magnitude;
                        if (off < 0.3f) inside += 0.1f;
                        if (m.now[i].walks) passing = Mathf.Min(passing, off);
                        else if (off < least) (least, where) = (off, $"{Name(i)} at {at}, {m.now[i].act.name}, {t - t0:0} s");
                    }
                    Assert.Less(Mathf.Abs(at.x), HullPlan.HalfWidthAt(ShipPlan.Lines, at.z, Mathf.Min(at.y, 0f)) - 0.1f, $"{Name(i)} at {at}");
                    Assert.That(at.z, Is.InRange(-13.8f, 12.5f), Name(i));
                    if (!ShipWalk.SurfaceAt(at, out float y) || Mathf.Abs(y - at.y) > 0.3f) Assert.Fail($"{Name(i)} on no deck at {at} ({m.now[i].act.name}, {t - t0:0} s)");
                    if (m.now[i].walks) Assert.IsFalse(ShipWalk.Blocked(at, out var wall) && Mathf.Min(wall.Distance(new Vector2(at.x, at.z)), 1f) < 0.12f, $"{Name(i)} through {wall.name} at {at}");
                }
            }
            TestContext.Out?.WriteLine($"{(heavy ? "a gale comes" : from > 20f ? "at nightfall" : "by day")}: nearest a player's middle {least:0.00} m ({where}), passed on the way {passing:0.00} m; nearer than 0.3 m {inside:0.0} s of {seconds:0} lived");
            Assert.Greater(least, 0.2f);
            Assert.Less(inside, seconds * 0.0015f);
        }
    }

    [Test]
    public void WhereTheFirstCameAshoreTheOthersDoTooAndASaveKeepsIt()
    {
        var m = Host();
        AllAboard(m, Begins);
        m.ship = At(new Vector3(12f, 0f, 1000f), 0f, Begins, 0f);
        var first = new LandedBy { there = true, side = 1, shore = new Vector2(50f, 1000f), inland = new Vector2(1f, 0f) };
        for (double t = Begins; t < Begins + 400.0; t += 0.2)
        {
            var s = Seen(m, t);
            s.land = t < Begins + 250.0 ? first : default;
            if (t < Begins + 0.1) s.raisedTo.Add(HomeCast.Sukir);
            if (t > Begins + 300.0) s.raisedTo.Add(HomeCast.Neth);
            m.told.Step(s);
        }
        Assert.AreEqual(8, m.told.Count(CarriedAt.Landed), "the fire's household and the one asked");
        Assert.AreEqual(16, m.told.Count(CarriedAt.Aboard), "she has gone off again: nobody goes over her side");
        Assert.IsTrue(PeopleCarried.TryRead(m.told.Text(), out var read));
        Assert.IsTrue(read.land.there);
        Assert.AreEqual(first.shore, read.land.shore);
    }

    [Test]
    public void SheLeansAndTheyComeAfter()
    {
        var sway = new DeckSway();
        float most = 0f, still = 0f;
        for (int k = 0; k < 600; k++) sway.Step(Quaternion.Euler(0f, 70f, 12f), 0.05f);
        still = Vector3.Angle(sway.Standing(Quaternion.Euler(0f, 70f, 12f), 0f, 0.5f) * Vector3.up, Vector3.up);
        for (int k = 0; k < 600; k++)
        {
            var ship = Quaternion.Euler(0f, 70f, 12f * Mathf.Sin(k * 0.05f * 0.8f));
            sway.Step(ship, 0.05f);
            most = Mathf.Max(most, Vector3.Angle(sway.Standing(ship, 0f, 0.5f) * Vector3.up, Vector3.up));
        }
        TestContext.Out?.WriteLine($"she lies 12 degrees over: somebody standing leans {still:0.0}; she rolls 12 either way: {most:0.0} at the most");
        Assert.Less(still, 3f);
        Assert.That(most, Is.InRange(3f, 10f));
    }

    [Test]
    public void TheyCostLittleBesideTheShip()
    {
        var m = Host();
        AllAboard(m, Begins);
        m.ship = At(Vector3.zero, 0f, Begins, 0f);
        var meshes = new Dictionary<string, CrowdMesh>();
        foreach (var p in m.alive.life.people)
            if (!meshes.ContainsKey(p.row.model)) meshes[p.row.model] = new CrowdMesh(new PersonShape(p.row.model, File.ReadAllBytes(People("Crowd", p.row.model + ".bytes"))));
        var moves = new PersonMoves();
        foreach (string f in Directory.GetFiles(People("Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        var acts = AboardCost.Acts();
        var bake = new CrowdBake(m.alive.life.people[0].frame, new PersonActing(moves), acts);
        foreach (var (where, eye, gather) in new[] { ("at the wheel by day", ShipPlan.HelmEye, DeckHours.Day), ("among them on deck", new Vector3(-1.6f, 1f, 2.5f), DeckHours.Day), ("from a raft 20 m off", new Vector3(20f, -1.5f, 0f), DeckHours.Day), ("on deck, they below", new Vector3(-1.6f, 1f, 5f), DeckHours.Below), ("below with them", new Vector3(0f, -1.2f, 1.5f), DeckHours.Below) })
        {
            (m.told.now, m.told.was) = (gather, gather);
            m.Look(Begins + 30.0, 0.1f);
            var far = new List<float>();
            foreach (var at in m.at) far.Add(AboardCost.Seen(m.ship.Local(at), eye) ? (m.ship.Local(at) - eye).magnitude : float.PositiveInfinity);
            var levels = AboardCost.Levels(far);
            int whole = levels.Count(l => l == CrowdLevel.Whole), baked = levels.Count(l => l == CrowdLevel.Baked), triangles = 0;
            var builds = new HashSet<string>();
            for (int i = 0; i < 24; i++)
                if (levels[i] == CrowdLevel.Whole) triangles += 6800;
                else if (levels[i] == CrowdLevel.Baked)
                {
                    triangles += meshes[m.alive.life.people[i].row.model].Triangles;
                    builds.Add(m.alive.life.people[i].row.model);
                }
            int things = CarryPlan.Saves.Where(v => v.Any).Select(v => v.thing).Distinct().Count(), draws = whole * CrowdCost.WholeDraws + builds.Count + (gather == DeckHours.Below && eye.y > 0f ? 0 : things);
            TestContext.Out?.WriteLine($"{where}: {whole} whole, {baked} baked, {24 - whole - baked} not drawn; {triangles} triangles, about {draws} draws, {whole * CrowdCost.WholeBones} bones");
            Assert.LessOrEqual(whole, AboardCost.MostWhole);
            Assert.Less(triangles, 100000);
            Assert.LessOrEqual(draws, 45);
            if (where == "on deck, they below") Assert.Less(whole + baked, 12, "nobody below is drawn for an eye on deck");
        }
        TestContext.Out?.WriteLine($"{meshes.Count} builds; {acts.Count} acts, {bake.Bytes / 1024} KB a build, {bake.Bytes / 1024 * meshes.Count / 1024f:0.0} MB in all");
        Assert.Less(bake.Bytes, 1600000);
    }

    [Test]
    public void WhoeverStandsOnSomethingStepsOffItAsTheyGoDownToTheBeach()
    {
        const float High = 0.7f;
        var alive = new AboardAlive(rows, frames, null, 7);
        var ground = Ground();
        ground.height = _ => 0f;
        ground.down = new Vector3[ground.beach.Length][];
        var from = new Vector3(ground.beach[HomeCast.Rar].x + 30f, High, ground.beach[HomeCast.Rar].z);
        ground.down[HomeCast.Rar] = new[] { from, new Vector3(ground.beach[HomeCast.Rar].x, 0f, ground.beach[HomeCast.Rar].z) };
        var told = new PeopleCarried();
        told.GoDown(1000.0, 0);
        Vector3 At(double world) => alive.Now(HomeCast.Rar, told, default, ground, world, 12f).at;
        Assert.Less((At(1000.0) - from).magnitude, 0.05f);
        for (double world = 1000.0; world < 1010.0; world += 0.1) Assert.Less(Mathf.Abs(At(world + 0.1).y - At(world).y), 0.12f);
        Assert.AreEqual(0f, At(1005.0).y, 0.001f);
    }
}
