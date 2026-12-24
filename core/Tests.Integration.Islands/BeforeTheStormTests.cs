// The home village's hour before a storm and the hours after it (#1153; HomeStorm, HomeStormBoats, HomeStormFolk, HomeVillageWorks): a village with no storm coming is as it was; each deed done by somebody who reaches it in time; nobody out while it blows but whoever waits for a boat that is not back; what is carried in comes out again, the washing last; no two near each other at the same work at the same second; nobody jumps; the boats over the storm's sea, clear of the homes, the ways and each other; the sail over the tree up long enough for the slowest boat a kilometre out and down before the wind; the same on two machines.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BeforeTheStormTests
{
    const float Lasts = 300f;

    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static HomeVillagePlan plan;
    static HomeVillageAlive ready;
    static HomeStormDue due;
    static bool wasMade;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    static HomeVillageAlive Alive(HomeVillagePlan p, HomeStormDue d) => HomeVillageAlive.Of(p, HomeVillageAlive.Crowd(TalkTowns.Home(p, null), p), rows, frames, 3, null, d);

    [OneTimeTearDown]
    public void Left()
    {
        HomeVillageLaid.Made = wasMade;
        IslandWorld.Use(wasWorld);
        wasWorld = null;
    }

    static IslandWorld wasWorld;

    [OneTimeSetUp]
    public void Made()
    {
        wasMade = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        wasWorld = IslandWorld.Use(new IslandWorld(IslandWorld.Current.Options));
        rows = new PeopleRows(People("people.txt"), People("parts.txt"));
        frames = PersonFrame.Read(People("bodies.txt"));
        plan = HomeVillageLaid.PlanOf(IslandPlan.Home(1));
        due = new HomeStormDue(760f, Lasts, true);
        ready = Alive(plan, due);
    }

    static LiveNow Now(HomeVillageAlive v, int who, float since) => v.life.Now(v.life.people[who], due.comes + since);

    [Test]
    public void WithNoStormComingNothingInTheVillageIsChanged()
    {
        List<(KitRecipe recipe, Vector3 corner, float turn)> plain = HomeVillageWorks.Of(plan), calm = HomeVillageWorks.Of(plan, HomeStorm.Calm);
        Assert.AreEqual(plain.Sum(p => p.recipe.near.Count), calm.Sum(p => p.recipe.near.Count));
        Assert.IsEmpty(HomeVillageWorks.Moving(plan, HomeStorm.Calm));
        foreach (var far in new[] { new HomeStorm(-HomeStorm.Begins - 1f, Lasts), new HomeStorm(Lasts + HomeStorm.BackBy + 1f, Lasts) })
        {
            Assert.IsFalse(far.Any);
            foreach (string id in HomeStorm.Ids) Assert.AreEqual(0f, far.Put(id), id);
            Assert.AreEqual(plain.Sum(p => p.recipe.near.Count), HomeVillageWorks.Of(plan, far).Sum(p => p.recipe.near.Count));
        }
    }

    [Test]
    public void EverybodyReachesEveryDeedInTimeWhateverTheHour([Values(1, 2, 3, 4, 7, 10, 13, 20)] int seed, [Values(420f, 760f, 960f)] float comes)
    {
        var p = seed == 1 ? plan : HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        var v = Alive(p, new HomeStormDue(comes, Lasts, true));
        Assert.IsEmpty(v.late, string.Join("\n", v.late));
    }

    [Test]
    public void NobodyIsOutWhileItBlowsButWhoWaitsForABoat([Values(true, false)] bool boatOut)
    {
        var v = Alive(plan, new HomeStormDue(due.comes, Lasts, boatOut));
        for (float s = 0f; s < Lasts; s += 0.5f)
            foreach (var p in v.life.people)
                Assert.AreEqual(boatOut && p.index == HomeCast.Niloth, Now(v, p.index, s).seen, $"{p.name} {s:0.0} s into it");
        Assert.AreEqual(HomeCast.Riramu, v.life.people.Where(p => p.index != HomeCast.Niloth).OrderByDescending(p => Enumerable.Range(1, 120).Where(k => Now(v, p.index, -k).seen).DefaultIfEmpty(999).Min() * -1f).First().index);
    }

    [Test]
    public void TheLastDoorIsBarredOnlyWhenTheOldOneIsIn()
    {
        for (float s = -60f; s < 0f; s += 0.1f)
            if (new HomeStorm(s, Lasts).Barred(HomeVillageData.Weaver)) Assert.IsFalse(Now(ready, HomeCast.Riramu, s).seen, $"{s:0.0}");
        for (int hut = 0; hut < 9; hut++)
            if (plan.huts[hut].household.People > 0) Assert.IsTrue(new HomeStorm(0f, Lasts).Barred(hut), $"hut {hut}");
    }

    [Test]
    public void WhatIsCarriedInComesOutAgainAndTheWashingLast()
    {
        float washing = HomeStorm.Of(HomeStorm.Washing).back.to;
        foreach (string id in HomeStorm.Ids)
        {
            if (id == HomeStorm.Sail || id == HomeStorm.Sail + " down" || id == HomeStorm.Litter) continue;
            var (put, back) = HomeStorm.Of(id);
            Assert.IsNotNull(put, id);
            Assert.IsNotNull(back, id);
            Assert.AreEqual(1f, new HomeStorm(0f, Lasts).Put(id), id);
            Assert.AreEqual(1f, new HomeStorm(Lasts - 1f, Lasts).Put(id), id);
            Assert.AreEqual(0f, new HomeStorm(Lasts + HomeStorm.BackBy - 1f, Lasts).Put(id), id);
            Assert.LessOrEqual(back.to, washing, id);
        }
    }

    [Test]
    public void TheOrderIsTheOnePeopleKeep()
    {
        float Begins(HomeOrder o) => HomeStormDeeds.All.Where(d => !d.after && d.order == o).Max(d => d.from);
        var order = new[] { HomeOrder.Word, HomeOrder.Boats, HomeOrder.Flies, HomeOrder.Roofs, HomeOrder.Fire, HomeOrder.Shut };
        for (int i = 1; i < order.Length; i++) Assert.Greater(Begins(order[i - 1]), Begins(order[i]), $"{order[i]}");
        for (int hut = 0; hut < 9; hut++)
        {
            if (!HomeStorm.Knows(HomeStorm.Shut(hut))) continue;
            Assert.Greater(HomeStorm.Of(HomeStorm.Roof(hut)).put.to, HomeStorm.Of(HomeStorm.Shut(hut)).put.from, $"hut {hut}");
        }
        Assert.AreEqual(8, HomeStorm.Ids.Count(id => id.StartsWith("shut ")));
        Assert.AreEqual(10, HomeStorm.Ids.Count(id => id.StartsWith("roof ")));
    }

    [Test]
    public void NoTwoNearEachOtherDoTheSameWorkAtTheSameSecond()
    {
        const float near = 7f;
        var same = new List<string>();
        for (float s = -HomeStorm.Begins; s < Lasts + HomeStorm.BackBy; s += 0.5f)
        {
            var at = ready.life.people.Select(p => (p, n: Now(ready, p.index, s))).Where(x => x.n.seen && !x.n.walks && x.n.stay.post.place.StartsWith("storm ")).ToList();
            foreach (var g in at.GroupBy(x => VillageLife.Does(x.n.act)))
                foreach (var a in g)
                    foreach (var b in g)
                        if (a.p.index < b.p.index && (a.n.at - b.n.at).magnitude < near) same.Add($"{s:0.0}: {a.p.name} and {b.p.name} {g.Key}");
        }
        Assert.IsEmpty(same, string.Join("\n", same.Take(12)));
    }

    [Test]
    public void NobodyJumps([Values(420f, 760f)] float comes)
    {
        const float step = 0.1f;
        var v = Alive(plan, new HomeStormDue(comes, Lasts, true));
        var wrong = new List<string>();
        foreach (var p in v.life.people)
        {
            LiveNow last = default;
            for (float t = Mathf.Max(0f, comes - HomeStorm.Begins - 60f); t < Mathf.Min(24f * v.secondsAnHour, comes + Lasts + HomeStorm.BackBy + 60f); t += step)
            {
                var n = v.life.Now(p, t);
                if (n.seen && last.seen && (n.at - last.at).magnitude > 0.62f) wrong.Add($"{p.name} {t - comes:0.0}: {(n.at - last.at).magnitude:0.0} m from {last.act.name} to {n.act.name}");
                last = n;
            }
        }
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(20)));
    }

    [Test]
    public void TheBoatsLieOverTheStormsSeaClearOfTheHomesAndTheWays([Values(1, 2, 3, 5, 8, 13)] int seed)
    {
        var p = seed == 1 ? plan : HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        var boats = HomeStormBoats.Of(p);
        var shut = new HomeStorm(0f, Lasts);
        foreach (int k in new[] { HomeStorm.Outrigger, HomeStorm.Small, HomeStorm.Young, HomeStorm.Saffron, HomeStorm.Indigo, HomeStorm.Red })
        {
            HomeBoatNow before = boats.At(new HomeStorm(-HomeStorm.Begins + 1f, Lasts), k), now = boats.At(shut, k), after = boats.At(new HomeStorm(Lasts + HomeStorm.BackBy - 1f, Lasts), k);
            Assert.AreEqual(180f, now.roll, 0.01f, $"boat {k}");
            Assert.IsTrue(now.tied);
            var at = p.site.At(now.at.x, now.at.y);
            Assert.Greater(p.Ground(at), HomeVillageRuin.SeaReach, $"boat {k}");
            foreach (var h in p.huts) Assert.Greater(h.Outside(at), 0.6f, $"boat {k} by {h.name}");
            foreach (var w in p.ways) Assert.Greater(w.Distance(at), w.wide * 0.5f, $"boat {k} on {w.name}");
            Assert.AreEqual(0f, (after.at - before.at).magnitude, 0.01f, $"boat {k} is back where it lay");
            foreach (int o in new[] { HomeStorm.Outrigger, HomeStorm.Small, HomeStorm.Young, HomeStorm.Saffron, HomeStorm.Indigo, HomeStorm.Red })
                if (o != k) Assert.Greater((boats.At(shut, o).at - now.at).magnitude, 1.4f, $"boats {k} and {o}");
        }
    }

    [Test]
    public void ABoatAndWhoHaulsItGoTogether()
    {
        var boats = HomeStormBoats.Of(plan);
        foreach (var d in HomeStormDeeds.All.Where(d => d.boat >= 0))
        {
            var w = boats.Ways[d.boat];
            float from = d.after ? Lasts + boats.From(d) + HomeStorm.TurnsOver : -boats.From(d);
            for (float s = from + 0.5f; s < from + w.Metres / HomeStorm.Knots - 0.5f; s += 0.5f)
            {
                var n = Now(ready, d.who, s);
                Assert.AreEqual(d.does, n.act.name, $"{ready.life.people[d.who].name}, boat {d.boat}, {s:0.0}");
                var at = plan.site.Local(new Vector2(n.at.x, n.at.z));
                Assert.Less(Mathf.Abs((boats.At(new HomeStorm(s, Lasts), d.boat).at - at).magnitude - w.lng * 0.5f), 2.6f, $"{ready.life.people[d.who].name}, boat {d.boat}, {s:0.0}");
            }
        }
    }

    [Test]
    public void TheSailIsUpLongEnoughForARaftAKilometreOutAndDownBeforeTheWind()
    {
        const float raftMetresASecond = 510f / 300f;
        Assert.GreaterOrEqual(HomeStorm.WordAt, 1000f / raftMetresASecond);
        Assert.AreEqual(1f, new HomeStorm(-HomeStorm.SailUpBy, Lasts).Raised, 1e-3f);
        Assert.AreEqual(1f, new HomeStorm(-HomeStorm.SailDownFrom - 1f, Lasts).Raised);
        for (float s = -HomeStorm.SailDownBy; s < Lasts + HomeStorm.BackBy; s += 5f) Assert.AreEqual(0f, new HomeStorm(s, Lasts).Raised);
        for (int i = 0; i <= 20; i++)
            for (int j = 0; j <= 20; j++)
            {
                var on = HomeVillageWorks.OnSail(i * 0.1f - 1f, j * 0.05f);
                float out_ = new Vector2(on.x, on.z).magnitude;
                Assert.Greater(on.y, 8f);
                if (out_ < HomeFlameTree.Spread - 1f) Assert.Greater(on.y, HomeFlameTree.CrownAt(out_) + 1f);
            }
    }

    [Test]
    public void TheVillageReadiesForTheStormThatComesAndForNoOther()
    {
        var island = IslandPlan.Home(1);
        var pace = PaceSettings.Default;
        var ruin = HomeVillageRuin.Of(plan, new HomeRuinStorm { way = -island.villageWay, wind = RuiningStorm.WindSpeed });
        Assert.IsNull(HomeStormComes.Due(1, plan.site.middle, 3000.0, 2, pace, ruin, true));
        var great = RuiningStorm.Begin(pace, 3000.0);
        double overhead = RuiningStorm.OverheadAt(great), last = ruin.people.Where(p => !p.late).Min(p => p.leaves);
        Assert.IsNull(HomeStormComes.Due(1, plan.site.middle, overhead + last - 900.0, 5, great, ruin, true));
        var due_ = HomeStormComes.Due(1, plan.site.middle, overhead + last - 300.0, 5, great, ruin, true);
        Assert.IsNotNull(due_);
        Assert.Less(due_.comes + WeatherAhead.DayBegins(5, great), overhead + last);
        Assert.IsFalse(due_.boatOut);
        pace[Storms.HomeShare] = 1f;
        var storms = WeatherAhead.Storms(1, plan.site.middle, 0.0, 40000.0, pace);
        Assume.That(storms.Count, Is.GreaterThan(0));
        var s = storms.First(x => !double.IsNaN(x.leaves) && x.arrives > 1000.0);
        var ordinary = HomeStormComes.Due(1, plan.site.middle, s.arrives - 200.0, 0, pace, ruin, true);
        Assert.IsNotNull(ordinary);
        Assert.AreEqual(s.arrives, ordinary.comes + WeatherAhead.DayBegins(0, pace), 6.0);
    }

    [Test]
    public void TwoMachinesSeeTheSame()
    {
        var other = Alive(plan, due);
        for (float s = Lasts + 480f; s > -650f; s -= 11.3f)
            for (int i = 0; i < HomeCast.Count; i++)
            {
                LiveNow a = Now(ready, i, s), b = Now(other, i, s);
                Assert.AreEqual(a.seen, b.seen);
                if (!a.seen) continue;
                Assert.AreEqual(a.act.name, b.act.name);
                Assert.AreEqual(0f, (a.at - b.at).magnitude, 1e-4f);
            }
    }
}
