using System.Collections.Generic;
// What the ruining storm leaves of the starting village (S06), on the grown home island of seeds 1 to 5: two to four of its nine buildings keep a roof; a building in the lee never fares worse than the same one in the open, nor a younger or stronger one worse than an older or weaker; the dock, the canoes and the racks lie on dry ground no higher than the sea came, clear of what stands; every palm about it is down; all 24 people are out before anything falls or the sea rises, sit it out in the hill's lee and come down after; in the still eye they stand where the second wind is borne; one is late, in a home that loses its thatch in the first half, whom three minutes are too short for at their own pace and enough for with help; the second half takes what the first left racked, and the eye shows the village half ruined; a second run is the same, and its line of text brings the same village back.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomeVillageRuinTests
{
    static readonly int[] Seeds = { 1, 2, 3, 4, 5 };
    static readonly IslandWorld Grown = new(new IslandOptions(homeGrown: true));

    static HomeVillagePlan Plan(int seed, out IslandPlan island)
    {
        var p = island = Grown.Home(seed);
        return HomeVillage.Lay(HomeVillageSite.Of(seed, p.village, p.villageWay, p.villageLevel, p.villageRound, p.dockFrom, p.dockLength, (x, z) => p.Height(new Vector2(x, z))));
    }

    static HomeRuinStorm Storm(int seed) => new() { way = RuiningStorm.Way(seed), wind = RuiningStorm.WindSpeed };

    static HomeVillageRuin Ruin(int seed, string text = null, IReadOnlyList<(int, HomeAge)> guests = null)
    {
        var plan = Plan(seed, out var island);
        return HomeVillageRuin.Of(plan, Storm(seed), PalmGroves.Place(island, seed).Select(p => (island.centre + p.Foot, p.height)), text, guests);
    }

    [Test]
    public void TwoToFourOfNineKeepARoof([ValueSource(nameof(Seeds))] int seed)
    {
        var r = Ruin(seed);
        TestContext.Out?.WriteLine($"seed {seed}: {r.Text}, {r.Roofed} with a roof: {string.Join(", ", r.buildings.Select(b => $"{b.hut.name} {b.left.ToString().ToLowerInvariant()}"))}");
        Assert.AreEqual(9, r.buildings.Count);
        Assert.That(r.Roofed, Is.InRange(2, 4));
        Assert.Greater(r.buildings.Count(b => b.left == HomeLeft.Down), 0);
    }

    [Test]
    public void NothingFaresBetterInTheOpenThanInTheLee([ValueSource(nameof(Seeds))] int seed)
    {
        var r = Ruin(seed);
        foreach (var b in r.buildings)
        {
            var was = HomeLeft.Whole;
            for (float felt = 0.4f; felt <= 1.2f; felt += 0.02f)
            {
                var left = r.Fared(b.hut, felt).left;
                Assert.GreaterOrEqual(left, was, $"{b.hut.name} at {felt:0.00}");
                was = left;
            }
            float age = b.hut.age;
            b.hut.age = Mathf.Min(1f, age + 0.3f);
            Assert.GreaterOrEqual(r.Fared(b.hut).left, r.Fared(b.hut, b.felt).left);
            Assert.GreaterOrEqual(r.Fared(b.hut).Strain, b.Strain);
            b.hut.age = age;
        }
        foreach (var open in r.buildings)
            foreach (var lee in r.buildings)
                if (open.hut.walls == lee.hut.walls && open.hut.raise == lee.hut.raise && open.wet >= lee.wet && open.felt >= lee.felt && open.stands <= lee.stands && open.load >= lee.load)
                    Assert.GreaterOrEqual(open.left, lee.left, $"{open.hut.name} against {lee.hut.name}");
    }

    [Test]
    public void TheHillAndTheOtherHomesGiveALee()
    {
        System.Func<Vector2, float> hill = p => p.y > 10f && p.y < 60f ? 20f : 4f;
        Assert.Greater(HomeVillageRuin.HillLee(hill, Vector2.zero, 6f, new Vector2(0f, -1f)), 0.9f, "the hill upwind");
        Assert.AreEqual(0f, HomeVillageRuin.HillLee(hill, Vector2.zero, 6f, new Vector2(0f, 1f)), "the hill downwind gives none");
        var r = Ruin(1);
        var h = r.plan.huts[HomeVillageData.Kept];
        float among = r.FeltShare(h);
        r.plan.huts.RemoveAll(o => o != h);
        Assert.Greater(r.FeltShare(h), among, "alone it feels more wind than behind the others");
    }

    [Test]
    public void TheDockTheCanoesAndThePalmsLieWhereTheSeaAndTheWindLeftThem([ValueSource(nameof(Seeds))] int seed)
    {
        var r = Ruin(seed);
        Assert.AreEqual(r.plan.site.dockLength + HomeVillageSite.HeadLong, r.strewn.Count(s => s.board) * HomeVillageRuin.BoardLong, HomeVillageRuin.BoardLong, "all of the dock's deck");
        Assert.GreaterOrEqual(r.strewn.Count(s => !s.board), 7);
        foreach (var s in r.strewn)
        {
            float ground = r.plan.Ground(s.at);
            Assert.Greater(ground, 0f, s.name);
            if (r.plan.Ground(s.from) < HomeVillageRuin.SeaReach * 0.5f) Assert.LessOrEqual(ground, HomeVillageRuin.SeaReach + 0.6f, s.name);
            foreach (var b in r.buildings.Where(b => b.left != HomeLeft.Down)) Assert.Greater(b.hut.Outside(s.at), 0f, $"{s.name} in {b.hut.name}");
        }
        Assert.Greater(r.palms.Count, 0);
        foreach (var p in r.palms) Assert.Greater(r.plan.site.Ground(p.foot), 0.5f, "a palm stands on land");
        foreach (var p in r.palms)
            foreach (var b in r.buildings.Where(b => b.Roofed)) Assert.Greater(b.hut.Outside(p.foot + HomeVillageSite.Compass(p.turn) * p.height), 0f, b.hut.name);
    }

    [Test]
    public void NobodyIsInABuildingThatFallsOrInTheSeasReachAtAnyMoment([ValueSource(nameof(Seeds))] int seed)
    {
        var r = Ruin(seed);
        Assert.AreEqual(24, r.people.Count);
        CollectionAssert.AreEqual(r.plan.huts.Select(h => h.household.People), r.plan.huts.Select(h => r.people.Count(p => p.hut == h.index)));
        Sheltered(r, seed);
    }

    [Test]
    public void TheSingersWhoCameAreCountedWithTheTwentyFour([ValueSource(nameof(Seeds))] int seed)
    {
        var guests = new[] { (HomeVillageData.Kept, HomeAge.Old), (HomeVillageData.Boatwright, HomeAge.Child), (HomeVillageData.ReefFamily, HomeAge.Grown), (HomeVillageData.Elders, HomeAge.Grown) };
        var r = Ruin(seed, null, guests);
        Assert.AreEqual(28, r.people.Count);
        foreach (var (hut, age) in guests) Assert.AreEqual(r.plan.huts[hut].household.People + 1, r.people.Count(p => p.hut == hut));
        Assert.AreEqual(Ruin(seed).Text, r.Text, "the same village is left");
        Sheltered(r, seed);
    }

    static void Sheltered(HomeVillageRuin r, int seed)
    {
        Assert.Greater(r.refugeLee, 0.9f, "in the lee of the hill");
        Assert.GreaterOrEqual(r.acrossLee, HomeVillageRuin.BackHides, "and of the second wind");
        for (float since = -2400f; since < r.storm.Over + 3600f; since += 5f)
        {
            float sea = r.SeaAt(since);
            foreach (var p in r.people)
            {
                if (p.Indoors(since))
                {
                    if (p.late)
                    {
                        var home = r.buildings[p.hut];
                        Assert.That(home.At(since), Is.LessThan(HomeLeft.Down));
                        Assert.AreEqual(0f, home.wet, "no sea in it");
                        continue;
                    }
                    Assert.AreEqual(0f, sea);
                    foreach (var b in r.buildings) Assert.Greater(b.goesAt, since);
                    continue;
                }
                var at = p.At(since);
                if (p.late)
                {
                    if (sea > 0f) Assert.Greater(Mathf.Min(r.plan.Ground(at), r.plan.Ground(r.late.AtFetched(since))), sea);
                    continue;
                }
                if (sea > 0f) Assert.Greater(r.plan.Ground(at), sea, $"seed {seed}, from {r.plan.huts[p.hut].name} at {since:0} s");
                if (since < 0f || since > r.storm.Over + 120f) continue;
                var shape = r.storm.shape;
                if (since < shape.EyeFrom) Assert.Less((p.refuge - at).magnitude, 0.01f);
                else if (since > shape.EyeTo) Assert.Less((p.across - at).magnitude, 0.01f, "across before the wind is back");
                Assert.Greater(r.buildings.Min(b => b.hut.Outside(at)), 5f);
            }
        }
        for (int a = 0; a < r.people.Count; a++)
            for (int b = a + 1; b < r.people.Count; b++)
            {
                Assert.Greater((r.people[a].refuge - r.people[b].refuge).magnitude, 1f);
                Assert.Greater((r.people[a].beach - r.people[b].beach).magnitude, 1f);
            }
        TestContext.Out?.WriteLine($"seed {seed}: the first leaves {-r.people.Min(p => p.leaves) / 60f:0} min before it, all in the lee {-r.people.Max(p => p.arrives) / 60f:0} min before; {(r.refuge - r.plan.site.middle).magnitude:0} m from the fire, {r.plan.Ground(r.refuge):0} m up; all on the beach {(r.people.Max(p => p.back) - r.storm.Over) / 60f:0} min after it is past");
    }

    [Test]
    public void TheEyeShowsAVillageHalfRuinedAndTheSecondWindGoesOn([ValueSource(nameof(Seeds))] int seed)
    {
        var r = Ruin(seed);
        var shape = r.storm.shape;
        foreach (var b in r.buildings)
        {
            Assert.AreEqual(HomeLeft.Whole, b.At(-1f));
            Assert.AreEqual(b.first, b.At(shape.Middle));
            Assert.AreEqual(b.left, b.At(shape.Over));
            Assert.GreaterOrEqual(b.left, b.first);
            if (b.first != HomeLeft.Whole) Assert.That(b.goesAt, Is.InRange(0f, shape.EyeFrom), b.hut.name);
            if (b.left != b.first) Assert.That(b.worseAt, Is.InRange(shape.EyeTo, shape.SecondTo), b.hut.name);
        }
        Assert.Greater(r.buildings.Count(b => b.goesAt < shape.EyeFrom), 2, "the first half takes most");
        Assert.Greater(r.buildings.Count(b => b.worseAt < shape.Over), 0, "the second takes some");
        Assert.Greater(r.buildings.Count(b => b.first == HomeLeft.Whole), 1);
        foreach (var p in r.palms) Assert.That(p.goesAt, p.second ? Is.InRange(shape.EyeTo, shape.SecondTo) : Is.InRange(shape.rise, shape.EyeFrom));
        foreach (var x in r.strewn) Assert.Less(x.goesAt, shape.EyeFrom);
        TestContext.Out?.WriteLine($"seed {seed}: in the eye {string.Concat(r.buildings.Select(b => (int)b.first))}, after {string.Concat(r.buildings.Select(b => (int)b.left))}; palms down in the second wind {r.palms.Count(p => p.second)} of {r.palms.Count}");
    }

    [Test]
    public void OneIsLateAndTheEyeIsTooShortAtTheirPaceAndLongEnoughWithHelp([ValueSource(nameof(Seeds))] int seed)
    {
        var r = Ruin(seed);
        var late = r.late;
        Assert.IsNotNull(late);
        Assert.AreEqual(1, r.people.Count(p => p.late));
        Assert.AreEqual(HomeAge.Old, late.who.age);
        Assert.That(late.home.first, Is.EqualTo(HomeLeft.Torn).Or.EqualTo(HomeLeft.Bare), "it loses its thatch in the first half");
        Assert.Less(late.home.goesAt, late.eyeFrom);
        Assert.Greater(late.Alone, late.eyeTo);
        Assert.Greater(late.AtTheirOwnPace, late.eyeTo);
        Assert.Less(late.Helped, late.eyeTo);
        Assert.Greater(late.Helped, late.eyeTo - 60f, "not by much");
        Assert.That(late.pace, Is.InRange(HomeVillageRuin.OldSlowest, HomeVillageRuin.OldQuickest));
        Assert.Less((late.AtFetched(late.eyeTo) - late.who.across).magnitude, 0.1f);
        Assert.Greater((late.who.At(late.eyeTo) - late.who.across).magnitude, 0.5f, "caught short of it alone");
        Assert.Less((late.who.At(late.who.comesDown) - late.who.across).magnitude, 0.1f, "and in it before the end, whoever came (D24)");
        Assert.Less((late.who.beach - late.who.At(late.who.back + 1f)).magnitude, 0.01f);
        Assert.Less((late.who.beach - late.AtFetched(late.who.back + 60f)).magnitude, 0.01f);
        TestContext.Out?.WriteLine($"seed {seed}: late in {late.home.hut.name}, {late.home.first.ToString().ToLowerInvariant()} at {late.home.goesAt / 60f:0.0} min; {HomeVillageRuin.Length(late.back):0} m from the far lee at {late.pace:0.00} m/s; helped in {late.Helped - late.eyeFrom:0} s of the eye, at their own pace {late.AtTheirOwnPace - late.eyeFrom:0}, by themselves {late.Alone - late.eyeFrom:0}; the others cross {(r.across - r.refuge).magnitude:0} m");
    }

    [Test]
    public void ASecondRunAndItsTextLeaveTheSameVillage()
    {
        var a = Ruin(2);
        foreach (var b in new[] { Ruin(2), Ruin(2, a.Text) })
        {
            Assert.AreEqual(a.Text, b.Text);
            CollectionAssert.AreEqual(a.strewn.Select(s => (s.at, s.turn)), b.strewn.Select(s => (s.at, s.turn)));
            CollectionAssert.AreEqual(a.palms.Select(p => p.turn), b.palms.Select(p => p.turn));
            CollectionAssert.AreEqual(a.people.Select(p => (p.leaves, p.refuge, p.beach)), b.people.Select(p => (p.leaves, p.refuge, p.beach)));
        }
        Assert.IsTrue(RuinSaved.TryRead(new RuinSaved { day = 12.5f, signDays = 3f, village = a.Text }.Text, out var read));
        Assert.AreEqual(a.Text, read.village);
        Assert.AreEqual("v1:000000003", Ruin(2, "v1:000000003").Text, "what was saved stays, whatever the sums say later");
        Assert.AreEqual(a.Text, Ruin(2, "spoilt").Text);
    }

    [Test]
    public void TheNewHomesGroundLiesOverTheSeasReach() => Assert.Greater(NewHomeRules.LowestGround, HomeVillageRuin.SeaReach);
}
