// The whole way of the village's people (WholeWay), in five worlds, each begun at another hour so that they come ashore in the morning, by day, in the evening and in the dead of night: off the world's own beach, up the plank, over the sea, under the arch and onto the sand, handed once to the new home; nobody unseen, nobody seen twice and nobody jumping from the first hand to the first morning; the fire lit by the pot that was carried; the ship's sails fetched by hands before they are the camp's roofs, her yards bare and given back; everybody asleep under them and up in the morning. The same for a crew that saves in the middle and for a friend who joins; and households left behind are at home there when they come.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Parallelizable(ParallelScope.Children)]
public class WholeWayTests
{
    static NewHomeLaid laid;
    static EveningDoorIsle isle;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;

    static string Under(params string[] path)
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(new[] { d.FullName, "unity", "Assets" }.Concat(path).ToArray());
            if (File.Exists(at) || Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(string.Join("/", path));
    }

    [OneTimeSetUp]
    public void Laid()
    {
        string folder = Under("StreamingAssets", EveningDoorHanded.FolderName);
        isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        laid = NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle));
        _ = laid.Plan;
        rows = new PeopleRows(File.ReadAllText(Under("Boat", "People", "people.txt")), File.ReadAllText(Under("Boat", "People", "parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(Under("Boat", "People", "bodies.txt")));
    }

    static string Name(int who) => CarryPlan.Guest(who) ? $"singer {who - CarryPlan.People}" : typeof(HomeCast).GetFields().First(f => f.IsLiteral && f.Name != "Count" && (int)f.GetRawConstantValue() == who).Name;

    static WholeWay Begun(int world, float hour) => new(world, laid, rows, frames, 20 * WholeWay.Day + hour * WholeWay.Hour, EveningDoorPlace.Centre);

    sealed class Watched
    {
        readonly Vector3[] was = new Vector3[CarryPlan.Everybody];
        readonly bool[] seen = new bool[CarryPlan.Everybody];
        ShipNow ship;
        public readonly HashSet<string> bad = new(), acts = new();
        public float worst;

        public void Look(WholeWay w, double dt)
        {
            for (int i = 0; i < CarryPlan.People + w.singers; i++)
            {
                var n = w.Now(i);
                bool housed = !CarryPlan.Guest(i) && w.Rising is { } r && r.Housed(HomeCast.All[i].hut);
                if (!n.seen)
                {
                    if (!housed) bad.Add($"{Name(i)} is nowhere at {w.HourNow:0.00}, {w.told.Of(i).where}");
                    seen[i] = false;
                    continue;
                }
                acts.Add(n.act.name);
                if (seen[i])
                {
                    float jump = Mathf.Min((n.at - was[i]).magnitude, (w.ship.Local(n.at) - ship.Local(was[i])).magnitude);
                    if (jump > worst) worst = jump;
                    if (jump > (n.pace > 2f ? 3.2f : 2.4f) * dt + 0.22f) bad.Add($"{Name(i)} jumps {jump:0.00} m at {w.HourNow:0.00} doing {n.act.name}, {w.told.Of(i).where}, {w.world - (w.deeds.ashore.Count > 0 ? w.deeds.ashore[^1].at : 0):0.0} s after the handing over");
                }
                (seen[i], was[i]) = (true, n.at);
            }
            ship = w.ship;
        }
    }

    [TestCase(1, 8f)]
    [TestCase(2, 13f)]
    [TestCase(3, 18.5f)]
    [TestCase(4, 1f)]
    [TestCase(5, 21.5f)]
    public void FromTheOldBeachToTheFirstMorning(int world, float hour)
    {
        var w = Begun(world, hour);
        w.singers = world;
        var watched = new Watched();
        double landed = double.NaN, lit = double.NaN;
        bool arch = false, asleep = false;
        int bareMost = 0;
        for (double end = w.world + 4000.0; w.world < end;)
        {
            w.Step(0.2);
            watched.Look(w, 0.2);
            var here = new Vector2(w.ship.at.x, w.ship.at.z) - EveningDoorPlace.Centre;
            if (here.x > EveningDoorIsle.GateSea && here.x < EveningDoorIsle.GateBay)
            {
                arch = true;
                Assert.Greater(isle.RoomOver(here), 15f, "room over her deck");
            }
            if (w.deeds.ashore.Count == 0) continue;
            if (double.IsNaN(landed))
            {
                landed = w.world;
                TestContext.Out.WriteLine($"world {world}: handed over at {w.HourNow:0.0}");
                Assert.AreEqual(24, w.told.Count(CarriedAt.Home));
                Assert.AreEqual(0, CarryPlan.Loads(w.told.InTheShip, w.told.now).Count(), "she carries nobody");
            }
            var r = w.Rising;
            if (r.FireLit && double.IsNaN(lit))
            {
                lit = w.world;
                Assert.IsFalse(w.Now(HomeCast.Nel).walks, "she is by it with the pot as it is lit");
                Assert.Less(Off(w.Now(HomeCast.Nel).at, laid.Plan.camp.fire), 1.2f);
                Assert.IsTrue(w.Lies(HomeCast.Nel, out var pot, out var by, out _) && pot == PersonThing.FirePot && Off(by, laid.Plan.camp.fire) < 1.6f, "the pot is by the fire");
            }
            bareMost = Mathf.Max(bareMost, Bits(r.BareYards));
            int lying = Enumerable.Range(0, 24).Count(i => w.Now(i) is { seen: true } n && n.act.posture == Posture.Lying);
            asleep |= lying == 24;
            if (lying > 0)
                for (int i = 0; i < 24; i++)
                    if (w.Now(i).act.posture == Posture.Lying) Assert.IsTrue(r.SailUp(r.Under(HomeCast.All[i].hut)), $"{Name(i)} asleep under nothing");
            if (w.world > landed + 700.0 && w.HourNow is > 9f and < 9.1f) break;
        }
        TestContext.Out.WriteLine($"world {world}: first fire {lit - landed:0} s after, the most anybody moved in a step {watched.worst:0.00} m; {bareMost} yards bare; {watched.acts.Count} acts");
        Assert.IsEmpty(watched.bad, $"{watched.bad.Count}\n" + string.Join("\n", watched.bad.Take(30)));
        Assert.IsTrue(arch, "under the arch");
        Assert.AreEqual(1, w.landings, "handed over once");
        Assert.AreEqual(3, bareMost, "all her yards bare the first night");
        Assert.IsTrue(asleep || w.deeds.ashore[0].at % WholeWay.Day / WholeWay.Hour is > 0f and < 5f or > 23f, "twenty-four asleep under them the first night");
        Assert.AreEqual(24, w.Seen.Count(), "all there in the morning");
        Assert.AreEqual(world, w.told.singers);
        for (int i = 0; i < world; i++) Assert.Less(Off(w.Now(CarryPlan.People + i).at, laid.Plan.camp.fire), 5f, "the singers sit by its fire");
        foreach (string a in new[] { "carrying the fire, going", "giving an arm, going", "carrying a sail, going", "a sail on the head, going", "carrying a chest, going" }) Assert.That(watched.acts, Does.Contain(a));
    }

    static float Off(Vector3 at, Vector2 local) => (new Vector2(at.x, at.z) - EveningDoorPlace.Centre - local).magnitude;

    static int Bits(int v)
    {
        int n = 0;
        for (; v != 0; v &= v - 1) n++;
        return n;
    }

    static WholeWay AtTheBay(int world, float hour, Func<int, bool> comes = null)
    {
        var w = Begun(world, hour);
        if (comes != null) w.OnlyThese(comes);
        w.AboardAlready(2.0);
        return w;
    }

    [TestCase("hers", FireBy.Embers, 80f)]
    [TestCase("ours", FireBy.Embers, 130f)]
    [TestCase("out", FireBy.Sticks, 80f)]
    public void WithTheFireInItsPotEverybodyComesAshoreAndItIsWokenSlowly(string whose, FireBy by, float after)
    {
        var w = AtTheBay(2, 19f);
        w.told.pot = new PotAboard();
        if (whose == "out") w.told.pot.embers = default;
        if (whose == "ours")
        {
            w.told.PotTo(-1, w.world);
            w.told.pot.crew = 1;
        }
        w.crewDoes = (way, s) =>
        {
            double landed = way.deeds.FirstLanding;
            if (whose == "ours" && !(way.world > landed + 160.0)) s.crew.Add(new PotHand { id = 1, both = true, close = true, atTheHearth = way.world > landed + after });
        };
        var watched = new Watched();
        bool breathed = false, watchedIt = false;
        int upAgain = 0;
        for (double end = w.world + 900.0; w.world < end && !(w.world > w.deeds.FirstLanding + 330.0);)
        {
            w.Step(0.2);
            watched.Look(w, 0.2);
            if (w.Rising is not { FireLit: true } r || r.Fire.step == FireStep.Whole) continue;
            var nel = w.Now(HomeCast.Nel);
            breathed |= nel.act.name.StartsWith("breathing on the embers");
            if (r.Fire.step <= FireStep.Finger && nel.act.posture != Posture.Squat) upAgain++;
            watchedIt |= Enumerable.Range(0, 24).Count(i => w.Now(i).looks is { } at && Off(at, laid.Plan.camp.fire) < 0.1f) >= 5;
        }
        Assert.IsEmpty(watched.bad, string.Join("\n", watched.bad.Take(20)));
        Assert.AreEqual(by, w.deeds.fireBy);
        Assert.AreEqual(after, w.deeds.fireAt - w.deeds.FirstLanding, 1.0);
        Assert.IsTrue(breathed, "Nel breathes on it");
        Assert.AreEqual(0, upAgain, "and stays down until it burns");
        Assert.IsTrue(watchedIt, "five and more look into it");
        Assert.AreEqual(whose == "hers", watched.acts.Contains("carrying the fire, going"));
        Assert.AreEqual(FireStep.Whole, w.Rising.Fire.step);
    }

    [Test]
    public void ACrewThatSavesInTheMiddleOfItAndAFriendWhoJoinsSeeTheSame()
    {
        WholeWay host = AtTheBay(3, 14f), saved = AtTheBay(3, 14f), friend = null;
        var seen = new Watched();
        double handed = double.PositiveInfinity;
        int step = 0;
        float worst = 0f;
        for (double end = host.world + 1100.0; host.world < end; step++)
        {
            host.Step(0.2);
            saved.Step(0.2);
            if (step % 200 == 100) saved.SavedAndLoaded();
            if (double.IsInfinity(handed) && host.deeds.ashore.Count > 0) handed = host.world;
            if (friend == null && host.world > handed + 40.0) friend = host.Joined(host.world);
            friend?.Hears(host);
            seen.Look(saved, 0.2);
            for (int i = 0; i < 24; i++)
            {
                worst = Mathf.Max(worst, (host.Now(i).at - saved.Now(i).at).magnitude, friend == null ? 0f : (host.Now(i).at - friend.Now(i).at).magnitude);
                Assert.AreEqual(host.Now(i).act.name, saved.Now(i).act.name, $"{Name(i)} at {host.world}, handed {handed}, {host.told.people[i].where} {saved.told.people[i].where}");
                bool a = host.Lies(i, out var x, out var ax, out _), b = saved.Lies(i, out var y, out var ay, out _);
                Assert.AreEqual((a, x), (b, y));
                Assert.Less((ax - ay).magnitude, 0.05f);
            }
        }
        TestContext.Out.WriteLine($"the most two machines were apart {worst:0.000} m");
        Assert.Less(worst, 0.05f);
        Assert.IsEmpty(seen.bad, string.Join("\n", seen.bad.Take(20)));
        Assert.IsNotNull(friend);
        Assert.AreEqual(1, saved.landings, "a load lands nobody twice");
    }

    [Test]
    public void WhoWasLeftBehindIsTheOldBeachsUntilFetchedAndThenLivesThereToo()
    {
        int fishers = CarryPlan.HouseholdOf(HomeCast.Moralik), elders = CarryPlan.HouseholdOf(HomeCast.Neth);
        bool Stay(int h) => h == fishers || h == elders;
        var w = AtTheBay(2, 9f, h => !Stay(h));
        while (w.world < 20 * WholeWay.Day + 9.9 * WholeWay.Day / 24.0 + 900.0) w.Step(0.2);
        Assert.AreEqual(1, w.landings);
        Assert.AreEqual(17, w.told.Count(CarriedAt.Home));
        Assert.AreEqual(7, w.told.Count(CarriedAt.Ashore));
        for (int i = 0; i < 24; i++)
        {
            bool stayed = Stay(CarryPlan.HouseholdOf(i));
            Assert.AreEqual(!stayed, w.AtHome(i), Name(i));
            Assert.IsFalse(stayed && w.Home.Now(i, 600f).seen, "nobody is in two places");
            Assert.AreEqual(stayed, (w.Now(i).at - new Vector3(EveningDoorPlace.Centre.x, 0f, EveningDoorPlace.Centre.y)).magnitude > 5000f, Name(i));
        }
        var later = w.world + 2.0 * WholeWay.Day;
        for (int i = 0; i < 24; i++)
            if (Stay(CarryPlan.HouseholdOf(i))) w.told.people[i].where = CarriedAt.Aboard;
        w.world = later;
        w.OnlyThese(Stay);
        w.sails = later - WholeWay.AtSea - WholeWay.ThroughTheArch;
        w.stills = later;
        w.told.gathered = later - 1000.0;
        w.told.BeginsAgain();
        w.Step(0.2);
        var watched = new Watched();
        for (double end = later + 900.0; w.world < end;)
        {
            w.Step(0.2);
            watched.Look(w, 0.2);
        }
        Assert.IsEmpty(watched.bad, string.Join("\n", watched.bad.Take(20)));
        Assert.AreEqual(2, w.landings);
        Assert.AreEqual(24, w.told.Count(CarriedAt.Home));
        Assert.AreEqual(24, w.Rising.PeopleAshore);
    }
}
