// What the great storm does to the crew's wall and where its things go from there (-our-shelf; ShelfStorm, ShelfKeeps, ShelfRules): every thing lies somewhere a crew can come to and take it, the hat farthest, one on a limb no higher than a hand reaches, none in the sea, in a house or in another; two or three are taken out of the wreck by home's people in the days after and laid on their mat; the new home has a wall by the way from its landing, built in steps, where people stop as they did; and what was brought is hung on it, whoever joins late or loads a save.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class ShelfInTheStormTests
{
    static bool madeWas;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static readonly Dictionary<int, StormOverHome> storms = new();

    [OneTimeSetUp]
    public void Made()
    {
        madeWas = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        string at = Path.Combine(d.FullName, "unity", "Assets", "Boat", "People");
        rows = new PeopleRows(File.ReadAllText(Path.Combine(at, "people.txt")), File.ReadAllText(Path.Combine(at, "parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(Path.Combine(at, "bodies.txt")));
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        HomeVillageLaid.Made = madeWas;
        storms.Clear();
    }

    static StormOverHome Storm(int seed) => storms.TryGetValue(seed, out var s) ? s : storms[seed] = StormOverHome.Of(seed, StormOverHome.Timed(RuiningStorm.Begin(PaceSettings.Default, 50000.0), RuiningStorm.Village(seed)));

    static readonly LooseKind[] hung = { LooseKind.ShoreStone, LooseKind.CarvedTern, LooseKind.Hat, LooseKind.ShellString, LooseKind.CountCord, LooseKind.NameBoard, LooseKind.BrokenMast, LooseKind.RopeFid, LooseKind.ShoreStone, LooseKind.Coconut, LooseKind.Basket, LooseKind.SaltCake };

    static List<ShelfStorm.Lies> Falls(ShelfStorm storm) => storm.Falls(hung.Select((k, i) => (200 + i, k)).ToList());

    [Test]
    public void EverythingLiesWhereACrewCanTakeIt([Values(1, 2, 5)] int seed)
    {
        var s = Storm(seed);
        var wall = ShelfVisits.PlaceOf(s.plan).Value;
        var storm = new ShelfStorm(s.plan, s.morning, wall);
        var falls = Falls(storm);
        Assert.AreEqual(hung.Length, falls.Count, "none lost");
        Vector2 foot = new(wall.foot.x, wall.foot.z);
        foreach (var f in falls)
        {
            var p = new Vector2(f.at.x, f.at.z);
            var kind = hung[f.id - 200];
            TestContext.Out?.WriteLine($"world {seed}: {kind} {f.fell}, {(p - foot).magnitude:0.0} m off, {f.at.y - s.plan.Ground(p):0.00} over the ground");
            Assert.Greater(s.plan.Ground(p), 0.3f, $"{kind} is on land");
            Assert.IsFalse(s.ruin.buildings.Any(b => b.left != HomeLeft.Down && b.hut.Outside(p) < 0.1f), $"{kind} is in no house");
            Assert.Less(f.at.y - s.plan.Ground(p), f.fell == ShelfStorm.Fell.OnTheLimb ? 2.6f : 0.5f);
            Assert.Greater(f.at.y - s.plan.Ground(p), f.fell == ShelfStorm.Fell.OnTheLimb ? 1.2f : 0.01f);
            foreach (var o in falls)
                if (o.id != f.id) Assert.Greater((o.at - f.at).magnitude, 0.12f, $"{kind} in {hung[o.id - 200]}");
        }
        Assert.AreEqual(1, falls.Count(f => f.fell == ShelfStorm.Fell.OnTheLimb));
        Assert.GreaterOrEqual(falls.Count(f => f.fell == ShelfStorm.Fell.InTheWreck), 3);
        var hat = falls.Find(f => hung[f.id - 200] == LooseKind.Hat);
        Assert.AreEqual(ShelfStorm.Fell.FarOff, hat.fell);
        Assert.AreEqual(falls.Max(f => (new Vector2(f.at.x, f.at.z) - foot).magnitude), (new Vector2(hat.at.x, hat.at.z) - foot).magnitude, 1e-3f, "the hat is farthest");
        Assert.Less(KitMesh.Of(storm.Wreck()).Triangles, 9000);
        Assert.Less(ShelfStorm.BreaksAt(s.ruin), s.ruin.storm.shape.EyeFrom, "before the eye");
        Assert.Greater(ShelfStorm.BreaksAt(s.ruin), 0f);
    }

    [Test]
    public void TwoOrThreeAreTakenOutOfTheWreckAndLaidOnTheMat([Values(1, 2)] int seed)
    {
        var s = Storm(seed);
        var wall = ShelfVisits.PlaceOf(s.plan).Value;
        var falls = Falls(new ShelfStorm(s.plan, s.morning, wall));
        var mat = ShelfKeeps.AtHome(s.plan, p => s.morning.Walkable(p, 0.25f), new Vector2(wall.foot.x, wall.foot.z));
        var rules = new ShelfRules();
        rules.book.Begins(0, 0f);
        rules.book.down = true;
        var lies = falls.ConvertAll(f => new ShelfRules.Thing { id = f.id, kind = hung[f.id - 200], rest = new ShelfRest(hung[f.id - 200], f.at, f.turn), from = rules.book.Took(new Vector2(9000f, 0f), "mangrove", 0, "me") });
        var saved = new List<ShelfRules.Thing>();
        const int day = 6;
        HomeVillageAlive Lived()
        {
            var alive = HomeVillageAlive.Of(s.plan, HomeVillageAlive.Crowd(TalkTowns.Home(s.plan, null), s.plan), rows, frames, day, DaySky.Fair(), shelf: ShelfBook.Read(rules.book.Text));
            HomeStormLife.Lay(alive, s.morning, HomeStormDay.Even(50000f, alive.secondsAnHour * 24f));
            ShelfAfterTheStorm.Lay(alive, s.morning, ShelfBook.Read(rules.book.Text));
            return alive;
        }
        var alive = Lived();
        Assert.IsNull(alive.wallAt, "no wall, and nobody stops at it");
        int stamp = rules.book.Stamp, carried = 0;
        double world = 90000;
        for (float t = alive.SecondsAt(7f); t < alive.SecondsAt(17f); t += 0.25f, world += 0.25)
        {
            foreach (var deed in rules.Step(alive, null, world, t, new List<ShelfRules.Thing>(), id => lies.Concat(saved).Where(x => x.id == id).Select(x => (ShelfRules.Thing?)x).FirstOrDefault()))
            {
                Assert.AreEqual(WallRests.Saved, deed.slot);
                var x = lies.Find(o => o.id == deed.id);
                lies.Remove(x);
                x.rest = new ShelfRest(x.kind, deed.at, deed.turn);
                saved.Add(x);
                carried++;
                var h = rules.book.held[^1];
                TestContext.Out?.WriteLine($"world {seed}: {alive.life.people[h.who].name} takes {x.kind} at {alive.HourAt(t):0.00} and carries it {h.to - h.from:0} s");
                Assert.Less((new Vector2(h.at.x, h.at.z) - HomeVillageAlive.Foot(alive.life.people[h.who].StayAt(t).post)).magnitude, 0.7f, "whoever takes it stands by it");
            }
            rules.Saves(alive, t, lies, saved, mat.spots, new Vector2(wall.foot.x, wall.foot.z));
            if (rules.book.Stamp == stamp) continue;
            stamp = rules.book.Stamp;
            alive = Lived();
        }
        Assert.AreEqual(ShelfRules.SavesOf(s.plan.site.seed), saved.Count);
        Assert.AreEqual(saved.Count, rules.book.brought);
        Assert.IsFalse(saved.Any(x => x.kind == LooseKind.Hat), "the hat is the crew's to find");
        foreach (var x in saved) Assert.Less((x.rest.at - mat.at).magnitude, 0.8f, "on the mat");
        Assert.AreEqual(saved.Count, saved.Select(x => x.rest.at).Distinct().Count());
    }

    static NewHomeLaid New()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets"))) d = d.Parent;
        string folder = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName);
        var isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        return NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle));
    }

    [Test]
    public void TheNewHomeHasAWallByItsWayBuiltInStepsWherePeopleStopAndHangWhatWasBrought()
    {
        var laid = New();
        var own = ShelfKeeps.OfTheNew(laid.Plan);
        Assert.IsTrue(own.HasValue);
        var wall = ShelfKeeps.InTheWorld(own.Value, EveningDoorPlace.Centre);
        const double Day = 1200.0;
        double landed = 40 * Day;
        var deeds = new RisingDeeds().Land(landed);
        for (int k = 0; k < 6; k++) deeds.Bring(landed + (k + 1) * Day, 4);
        int was = 0;
        double whole = double.NaN;
        for (double days = 0; days < 12; days += 0.05)
        {
            int step = ShelfKeeps.StepOf(VillageRising.At(landed + days * Day, deeds, null, laid.Plan.places));
            Assert.That(step - was, Is.InRange(0, 1), $"day {days:0.0}");
            if (step == ShelfKeeps.Whole && was != step) whole = days;
            was = step;
        }
        TestContext.Out?.WriteLine($"the wall of the new home is whole {whole:0.0} days after the landing, at {own.Value.foot} turned {own.Value.turn:0}, {(new Vector2(own.Value.foot.x, own.Value.foot.z) - laid.Plan.village.site.middle).magnitude:0.0} m from the fire, sun {ShelfAtHome.LightByDay(laid.Plan.village, own.Value):0.00}");
        Assert.AreEqual(ShelfKeeps.Whole, was);
        int now = (int)whole + 2;
        double dawn = landed + now * Day;
        var rules = new ShelfRules();
        rules.book.Begins(0, 0f);
        NewHomeAlive Lived() => new(laid.Plan, deeds, dawn, EveningDoorPlace.Centre, rows, frames, 50f, today: 7, shelf: ShelfBook.Read(rules.book.Text));
        var alive = Lived();
        Assert.IsTrue(alive.wallAt.HasValue);
        var mat = ShelfKeeps.AtTheCamp(laid.Plan, EveningDoorPlace.Centre);
        var saved = new List<ShelfRules.Thing>();
        foreach (var (kind, k) in new[] { (LooseKind.ShoreStone, 0), (LooseKind.ShellString, 1), (LooseKind.RopeFid, 2) })
        {
            var (at, turn) = ShelfRules.KeptBy(mat.spots[k], kind);
            saved.Add(new ShelfRules.Thing { id = 300 + k, kind = kind, rest = new ShelfRest(kind, at, turn), from = rules.book.Took(new Vector2(9000f, 0f), "mangrove", 0, "me") });
        }
        var there = new List<ShelfRules.Thing>();
        int stamp = rules.book.Stamp;
        double world = dawn + alive.SecondsAt(6f);
        for (float t = alive.SecondsAt(6f); t < alive.SecondsAt(19f); t += 0.25f, world += 0.25)
        {
            foreach (var deed in rules.Step(alive, wall, world, t, there, id => saved.Where(x => x.id == id).Select(x => (ShelfRules.Thing?)x).FirstOrDefault()))
            {
                Assert.AreEqual(WallRests.Slot, deed.slot);
                var rest = new ShelfRest(default, wall.Own(deed.at), Quaternion.Inverse(wall.Turn) * deed.turn);
                if (saved.Exists(x => x.id == deed.id))
                {
                    var x = saved.Find(o => o.id == deed.id);
                    saved.Remove(x);
                    x.rest = new ShelfRest(x.kind, rest.at, rest.turn);
                    there.Add(x);
                    TestContext.Out?.WriteLine($"{alive.life.people[rules.book.held[^1].who].name} hangs {x.kind} at {alive.HourAt(t):0.0}");
                }
            }
            rules.HangsAgain(alive, wall, t, saved, there);
            if (rules.book.Stamp == stamp) continue;
            stamp = rules.book.Stamp;
            alive = Lived();
        }
        Assert.IsEmpty(saved, "what was brought is hung up");
        Assert.AreEqual(3, there.Count);
        Assert.GreaterOrEqual(alive.life.people.Sum(p => p.stays.Count(s => ShelfVisits.Is(s, ShelfVisits.At))), 3, "and people stop there as they did");
        foreach (var p in alive.life.people)
            for (int k = 1; k < p.stays.Count; k++) Assert.LessOrEqual(p.stays[k].from - p.stays[k - 1].to, 1.5f, $"{p.name} is always somewhere");
    }
}
