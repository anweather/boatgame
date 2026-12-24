// The whole story played through on the game's own rules (TheVoyage, docs/design/studies/the-whole-voyage.md), from waking on the wreck cay to the last lamp at the new home, by a crew of two and a crew alone, at an ordinary pace and a slow one: every chapter reached and in its order, saved and loaded at each border and inside each, a friend joining late in each. It fails when a chapter cannot be reached, when something asked can never be done, when a line is spoken by somebody who is not there, when anybody is in two places or nowhere or leaps as one chapter hands them to the next, and when more than twenty minutes pass with nothing to do that anybody would choose. And what it found and had mended, each held by itself.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the island maker's islands to sea, with the made village and the islands' homes, for as long as it runs")]
public class TheWholeVoyageTests
{
    IslandWorld before;
    Action asWere;
    PeopleFiles files;

    [OneTimeSetUp]
    public void On()
    {
        var (works, ground, areas, fine, reach, stands) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn);
        var (made, homes) = (HomeVillageLaid.Made, HomesLand.On);
        asWere = () =>
        {
            (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn) = (works, ground, areas, fine, reach, stands);
            (HomeVillageLaid.Made, HomesLand.On) = (made, homes);
        };
        before = IslandWorld.Use(new IslandWorld());
        files = VoyageTool.Files();
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        MadeIslands.Stop();
        IslandWorld.Use(before);
        asWere();
    }

    static void Holds(TheVoyage v)
    {
        var b = v.book;
        foreach (var c in b.chapters) TestContext.Out.WriteLine($"world {v.seed}, {v.Crew}: hours {VoyageBook.Hour(c.began)} to {VoyageBook.Hour(c.ended)}, {c.name}: {c.doing}");
        foreach (var q in b.Dullest(3)) TestContext.Out.WriteLine($"  {q.minutes:0} minutes with nothing met: {q.doing}, in {q.chapter}");
        Assert.IsEmpty(b.wrong, $"world {v.seed}, {v.Crew}:\n" + string.Join("\n", b.wrong));
        CollectionAssert.AreEqual(TheVoyage.All, b.chapters.Select(c => c.name), "every chapter, in its order");
        foreach (var c in b.chapters)
        {
            Assert.Greater(c.Hours, 0.0, c.name);
            Assert.GreaterOrEqual(c.friends, 1, $"a friend joins in {c.name}");
            Assert.GreaterOrEqual(c.saves, c.name == TheVoyage.Home ? 1 : 2, $"{c.name} saved inside and at its border");
        }
        Assert.IsTrue(b.lines.All(l => l.where != "nowhere"));
        Assert.That(b.met.Count, Is.GreaterThan(80));
    }

    [Test]
    public void ACrewOfTwoPlaysTheStoryFromItsFirstMorningToItsLastPicture()
    {
        var v = new TheVoyage(1, 2, false, files);
        v.Play();
        Holds(v);
    }

    [TestCase(1), TestCase(2), TestCase(3), Category("Long")]
    public void SoDoACrewAloneAndASlowOne(int world)
    {
        foreach (var v in VoyageTool.Four(world, files)) Holds(v);
    }

    [Test]
    public void TheWeatherIsToldOfAnIslandUnmadeWhatItIsToldOfTheIslandMade()
    {
        var made = MadeIslands.Use(new IslandWorld());
        var placed = made.PlacedIn(2);
        var refitted = placed.Where(p => made.GrantOf(2, p) != SiteGrant.City && !ReferenceEquals(IslandMaker.Fitted(p.recipe, out _).recipe, p.recipe)).Take(3).ToList();
        Assert.IsNotEmpty(refitted, "an island whose recipe is fitted anew");
        foreach (var p in refitted.Concat(placed.Where(p => made.GrantOf(2, p) != SiteGrant.City).Take(3)))
        {
            made.Only = p.key;
            var found = new System.Collections.Generic.List<IslandPlan>();
            made.In(2, p.i, p.j, found);
            IslandPlan whole = found.Single(), unmade = IslandsUnmade.Of(p);
            Assert.IsNotNull(whole.made);
            Assert.AreEqual((whole.kind, whole.centre, whole.half, whole.radius, whole.stretch, whole.turn, whole.rough, whole.peak, whole.reefAt), (unmade.kind, unmade.centre, unmade.half, unmade.radius, unmade.stretch, unmade.turn, unmade.rough, unmade.peak, unmade.reefAt), $"island {p.key}");
        }
    }

    [Test]
    public void NobodyEverTellsOfTheEveningDoor()
    {
        var isles = new KnownIsles(1, PaceSettings.Default);
        Assert.IsFalse(isles.isles.Exists(i => World.Distance(i.centre, EveningDoorPlace.Centre) < 3000f));
        Assert.GreaterOrEqual(SaveGame.Version, 44, "the ruin is in the save");
    }

    [Test]
    public void SomebodyAtHomeSaysWhereAShipIsBuiltUntilHerKeelIsPaidFor()
    {
        var city = new ShipCity(4711, new[] { "grain", "wool" }, new[] { "cod" }, null, World.HomeCentre + new Vector2(0f, -20000f));
        var asks = new CrewAsks(1, HomeSea.Of(AskPlaces.Of(1, p => false)), null, city);
        Assert.IsNull(YardTold.Words(city, "Kes", asks), "not to a crew that has done them nothing");
        asks.jobs = YardTold.FromJobs;
        Assert.AreEqual("They build ships at Kes. Sail toward the noon sun.", YardTold.Words(city, "Kes", asks));
        asks.yard.paidAt.Add(1.0);
        Assert.IsNull(YardTold.Words(city, "Kes", asks));
    }

    [Test]
    public void TheBoardStandsOnlyWhereItsPeopleAre()
    {
        var storm = StormOverHome.Of(1, StormOverHome.Timed(RuiningStorm.Begin(PaceSettings.Default, 50000.0), RuiningStorm.Village(1)));
        Assert.AreEqual(BoardAt.OldVillage, BoardStands.Now(null, 0f, true, null));
        Assert.AreEqual(BoardAt.OldVillage, BoardStands.Now(storm, storm.LeavesFrom - 1f, true, null));
        Assert.AreEqual(BoardAt.Nowhere, BoardStands.Now(storm, storm.LeavesFrom + 1f, true, null));
        Assert.AreEqual(BoardAt.Nowhere, BoardStands.Now(storm, storm.Down + 900f, true, null));
        Assert.AreEqual(BoardAt.OldVillage, BoardStands.Now(storm, storm.Down + 900f, false, null), "a game with no new home");
        var deeds = new RisingDeeds().Land(1000.0);
        Assert.AreEqual(BoardAt.Nowhere, BoardStands.Now(storm, 9000f, true, VillageRising.At(1100.0, deeds)));
        Assert.AreEqual(BoardAt.NewHome, BoardStands.Now(storm, 9000f, true, VillageRising.At(1000.0 + 20 * 1200.0, deeds)));
    }

    [Test]
    public void HerSailIsOnHerOrOverTheSleepersAndNeverBoth()
    {
        var huts = files.laid.Plan.places;
        var deeds = new RisingDeeds().Land(24000.0);
        const double Hour = 50.0;
        bool leaves = false;
        double asked = 24000.0 + 16 * Hour;
        Assert.IsTrue(VillageRising.At(asked, deeds, null, huts).CanGoBack(1));
        Assert.IsTrue(deeds.TakeBack(asked, 1));
        Assert.IsFalse(deeds.TakeBack(asked + 1.0, 1), "once");
        Assert.IsTrue(RisingDeeds.TryRead(deeds.Text, out var read) && read.Text == deeds.Text && read.BackAt(1) == asked, "and it is in the save");
        for (double at = 24000.0; at < 24000.0 + 30 * 1200.0; at += 5.0)
        {
            var r = VillageRising.At(at, deeds, null, huts);
            int sail = r.SailOf(1);
            if (r.SailUp(sail)) Assert.IsTrue(r.YardBare(1), $"on her and over the camp at {at}");
            leaves |= r.UnderLeaves(sail);
            if (at > r.BentAt(1)) Assert.IsFalse(r.YardBare(1), "bent on, and she has it for good");
            if (at > r.OffAt(1) && r.sails[sail].huts.Any(i => r.Landed(i) && !r.Housed(i))) Assert.IsTrue(r.UnderLeaves(sail), "nobody lies under nothing");
        }
        Assert.IsTrue(leaves);
    }

    [Test]
    public void TwoOfThemCarryItOutAndNobodyLeaps()
    {
        const double Day = 1200.0;
        var deeds = new RisingDeeds().Land(20 * Day + 700.0);
        deeds.TakeBack(21 * Day + 500.0, 0);
        var home = new NewHomeAlive(files.laid.Plan, deeds, 21 * Day, EveningDoorPlace.Centre, files.rows, files.frames, 50f);
        var acts = new System.Collections.Generic.HashSet<string>();
        for (int who = 0; who < HomeCast.Count; who++)
        {
            var was = home.Now(who, 300f);
            for (float t = 300.5f; t < 1190f; t += 0.5f)
            {
                var n = home.Now(who, t);
                if (n.seen && was.seen) Assert.Less((n.at - was.at).magnitude, 1.9f, $"{HomeCast.All[who].is_} at {t}, {n.act.name}");
                if (n.seen && n.act.name == "a sail on the head, going") acts.Add(who.ToString());
                was = n;
            }
        }
        Assert.AreEqual(2, acts.Count);
    }

    [Test]
    public void EverybodyGoesUpTheHillAndDownToTheBeachOnTheirOwnFeet([Values(3, 6, 11)] int day)
    {
        const float Hour = 50f;
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(1));
        var pace = StormOverHome.Timed(RuiningStorm.Begin(PaceSettings.Default, day * 1200.0 + 700.0), RuiningStorm.Village(1));
        var storm = StormOverHome.Of(1, pace, null, new[] { (2, HomeAge.Grown), (4, HomeAge.Old) });
        double shift = pace.startHour * Hour;
        int first = (int)((RuiningStorm.OverheadAt(pace) + storm.LeavesFrom + shift) / 1200.0);
        var last = new LiveNow[HomeCast.Count];
        for (int d = first; d <= first + 2; d++)
        {
            float midnight = RuiningStorm.Since(pace, d * 1200.0 - shift);
            var alive = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), files.rows, files.frames, d);
            HomeStormLife.Lay(alive, storm.morning, HomeStormDay.Even(midnight, 1200f));
            for (int who = 0; who < HomeCast.Count; who++)
            {
                var p = alive.life.people[who];
                for (float t = Mathf.Max(0f, storm.LeavesFrom - midnight - 200f); t < 1199f && midnight + t < storm.Down + 400f; t += 0.5f)
                {
                    var n = alive.life.Now(p, t);
                    if (n.seen && last[who].seen && t > 0.4f && midnight + t > storm.LeavesFrom - 199f) Assert.Less((n.at - last[who].at).magnitude, 2.9f, $"{p.name} leaps at {t / Hour:0.0} doing {n.act.name}");
                    last[who] = n;
                }
            }
        }
    }
}
