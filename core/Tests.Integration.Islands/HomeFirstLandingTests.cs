// Who stands at the dock as the first raft comes in (-first-hour, HomeFirstLanding): on the first day two of home stand free at the dock's head from before five until after six, walk to the fire then and are on nobody else's way of life after; without the switch, and on any other day, the day is as it was. And which shore home tells of first then (KnownIsles.villageFirst): the village over the water until it is walked, then the shore it told of before.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeFirstLandingTests
{
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static bool madeWas;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    [OneTimeSetUp]
    public void Made()
    {
        madeWas = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        rows = new PeopleRows(People("people.txt"), People("parts.txt"));
        frames = PersonFrame.Read(People("bodies.txt"));
        SlowSun.Use(new SlowSun(SlowSun.Asked));
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        SlowSun.Use(SlowSun.None);
        HomeVillageLaid.Made = madeWas;
    }

    static HomeVillageAlive Village(bool on, int day, int seed)
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        return HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, day, firstLanding: on);
    }

    static List<LiveNow> AtTheHead(HomeVillageAlive v, float hour) => v.life.people.Select(p => v.life.Now(p, v.SecondsAt(hour))).Where(n => n.seen && (new Vector2(n.at.x, n.at.z) - v.plan.site.DockHead).magnitude < 9f).ToList();

    static string Told(HomeVillageAlive v) => string.Join("\n", v.life.people.Select(p => p.name + " " + string.Join(";", p.stays.Select(s => $"{s.from:0.00}-{s.to:0.00} {s.post?.place}"))));

    [Test]
    public void TwoStandFreeAtTheHeadAsTheRaftComesIn([Values(1, 2, 3)] int seed)
    {
        Assert.IsEmpty(AtTheHead(Village(false, 0, seed), 17.5f), "nobody is there today");
        var v = Village(true, 0, seed);
        for (float hour = 17.2f; hour < 18.3f; hour += 0.1f)
        {
            var there = AtTheHead(v, hour);
            Assert.GreaterOrEqual(there.Count, 2, $"{hour}");
            Assert.GreaterOrEqual(there.Count(n => !n.walks && TalkShown.MoodOf(n, false, false) == TalkMood.Free), 2, $"{hour}: a hand free to be raised");
        }
        foreach (int who in new[] { HomeCast.Rar, HomeCast.Niloth })
        {
            var stays = v.life.people[who].stays;
            for (int k = 1; k < stays.Count; k++) Assert.GreaterOrEqual(stays[k].from, stays[k - 1].to - 0.01f, $"{v.life.people[who].name}, {k}");
            Assert.IsTrue(stays.Exists(s => !s.Walks && s.post.place == "fire" && s.to > v.SecondsAt(18.5f)), "at the fire after");
        }
    }

    [Test]
    public void AnyOtherDayIsAsItWas([Values(1, 5)] int day) => Assert.AreEqual(Told(Village(false, day, 1)), Told(Village(true, day, 1)));

    [Test]
    public void HomeTellsFirstOfTheVillageOverTheWater([Values(1, 2, 3)] int seed)
    {
        var was = IslandWorld.Current;
        var world = new IslandWorld();
        try
        {
            IslandWorld.Use(world);
            NearIsleHanded.HandInLaid(world);
            var isles = new KnownIsles(seed, PaceSettings.Default);
            var home = isles.isles[0];
            long village = Chart.KeyOf(IslandPlan.NearIsle(seed).centre);
            var walked = new HashSet<long> { home.key, isles.isles[1].key };
            long Told() => isles.Next(home, walked, AskBoat.Raft, 25f, 18f, TalkSettings.Default).to;
            long before = Told();
            Assert.AreNotEqual(village, before);
            isles.villageFirst = true;
            Assert.AreEqual(village, Told());
            walked.Add(village);
            Assert.AreEqual(before, Told());
        }
        finally
        {
            IslandWorld.Use(was);
        }
    }
}
