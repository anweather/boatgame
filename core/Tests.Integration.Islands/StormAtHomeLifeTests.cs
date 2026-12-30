// An ordinary storm over home as the village and the crew live it (#1706): the village readies for it, whatever the hour, and before a great one begun after it; three sit it out in the sail house beside whoever comes, everybody else at home, and nobody is late; each line asks at a second its speaker stands at that deed; what lay low on the sand is found on dry sand of the same island, and the fish are gone.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StormAtHomeLifeTests
{
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static HomeVillagePlan plan;
    static PaceSettings pace;
    static StormsAtHome.Front front;
    static HomeStormDue due;
    static HomeVillageAlive alive;
    static int day;
    static bool wasMade;
    static IslandWorld wasWorld;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    [OneTimeSetUp]
    public void Made()
    {
        wasMade = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        wasWorld = IslandWorld.Use(new IslandWorld(IslandWorld.Current.Options));
        rows = new PeopleRows(People("people.txt"), People("parts.txt"));
        frames = PersonFrame.Read(People("bodies.txt"));
        plan = HomeVillageLaid.PlanOf(IslandPlan.Home(1));
        pace = PaceSettings.Default;
        pace[StormsAtHome.On] = 1f;
        front = StormsAtHome.Until(1, pace, 60000.0)[0];
        double comes = StormsAtHome.WorldOf(front.overheadAt, pace);
        day = (int)System.Math.Floor(pace.ClockDays(comes, 0f));
        due = HomeStormComes.Due(1, World.Of(plan.site.middle), comes - 300.0, day, pace, null, false);
        alive = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, day, null, due);
    }

    [OneTimeTearDown]
    public void Left()
    {
        HomeVillageLaid.Made = wasMade;
        IslandWorld.Use(wasWorld);
        wasWorld = null;
    }

    static LiveNow Now(int who, float since) => alive.life.Now(alive.life.people[who], due.comes + since);

    [Test]
    public void TheVillageReadiesForItAndForNoOtherHour()
    {
        Assert.IsNotNull(due);
        Assert.IsTrue(due.company);
        Assert.IsFalse(due.ruins);
        double comes = StormsAtHome.WorldOf(front.overheadAt, pace);
        Assert.AreEqual(comes, due.comes + WeatherAhead.DayBegins(day, pace), 1.0);
        Assert.AreEqual(front.Over, due.lasts, 0.5f);
        Assert.IsNull(HomeStormComes.Due(1, World.Of(plan.site.middle), comes - HomeStorm.Begins - 30.0, day, pace, null, false));
        var great = RuiningStorm.BeginAfterAny(1, pace, comes - 300.0);
        var still = HomeStormComes.Due(1, World.Of(plan.site.middle), comes - 300.0, day, great, null, false);
        Assert.IsNotNull(still);
        Assert.IsFalse(still.ruins, "the one on its way is lived through before the great one's days begin");
    }

    [Test]
    public void ThreeSitItOutInTheSailHouseAndEverybodyElseAtHome()
    {
        Assert.IsEmpty(alive.late);
        for (float s = 2f; s < due.lasts; s += 7f)
        {
            var seen = Enumerable.Range(0, HomeCast.Count).Where(i => Now(i, s).seen).ToList();
            CollectionAssert.AreEquivalent(HomeStormFolk.SailHouse.Keys, seen, $"{s:0} s into it");
            foreach (int who in seen)
            {
                var n = Now(who, s);
                var seat = HomeStormFolk.SailHouse[who];
                Assert.Less((new Vector2(n.at.x, n.at.z) - plan.site.At(seat.u, seat.v)).magnitude, 0.8f);
            }
        }
        foreach (int who in HomeStormFolk.SailHouse.Keys)
            Assert.IsTrue(Enumerable.Range(0, 60).Any(k => Now(who, due.lasts + 10f + 8f * k) is { seen: true } n && (new Vector2(n.at.x, n.at.z) - plan.site.At(HomeStormFolk.SailHouse[who].u, HomeStormFolk.SailHouse[who].v)).magnitude > 4f), "and gets up again after it");
    }

    [Test]
    public void WhoeverAsksIsThereToBeAsked()
    {
        foreach (var l in StormSays.Lines)
        {
            if (l.who == HomeCast.Niloth && l.words.Contains("wait")) continue;
            int seen = 0, all = 0;
            for (float x = 0f; x <= 1f; x += 0.05f)
            {
                float at = Mathf.Lerp(l.from, l.to, x), since = l.when == StormSays.When.Before ? -at : l.when == StormSays.When.Blowing ? Mathf.Min(at, due.lasts - 1f) : due.lasts + at;
                all++;
                if (Now(l.who, since).seen) seen++;
            }
            Assert.Greater(seen, all * 0.4f, l.words);
        }
    }

    [Test]
    public void ALineIsSaidOnceAndTheSandIsSpokenOfOnlyWithSomethingOnIt()
    {
        var said = new HashSet<int>();
        var state = new HomeStorm(-550f, due.lasts);
        int first = StormSays.Next(HomeCast.Kal, state, true, said);
        StringAssert.Contains("sand", StormSays.Lines[first].words);
        said.Add(first);
        int second = StormSays.Next(HomeCast.Kal, state, true, said);
        Assert.AreEqual(second, StormSays.Next(HomeCast.Kal, state, false, new HashSet<int>()));
        said.Add(second);
        Assert.AreEqual(-1, StormSays.Next(HomeCast.Kal, state, true, said));
        Assert.AreEqual(-1, StormSays.Next(HomeCast.Kal, HomeStorm.Calm, true, new HashSet<int>()));
    }

    [Test]
    public void TheSeaTakesOnceAStormAndAgainWhenAnEveningBeforeItIsOpenedAgain()
    {
        var front = new StormsAtHome.Front { overheadAt = 5000.0, size = 0.5f, key = 7 };
        double takes = StormTakes.At(front);
        int done = 0;
        Assert.IsFalse(StormTakes.Due(ref done, front, takes - 1.0));
        Assert.IsTrue(StormTakes.Due(ref done, front, takes + 1.0));
        Assert.IsFalse(StormTakes.Due(ref done, front, takes + 3.0), "once a storm");
        Assert.IsFalse(StormTakes.Due(ref done, front, takes - 600.0), "a save from ten minutes before is opened");
        Assert.IsTrue(StormTakes.Due(ref done, front, takes + 1.0), "and the same storm comes to that evening too");
        done = 0;
        Assert.IsFalse(StormTakes.Due(ref done, front, takes + StormTakes.LooksBack + 1.0), "a save from after it is not robbed late");
    }

    [Test]
    public void WhatLayLowIsFoundOnDrySandOfTheSameIsland()
    {
        Assert.IsTrue(StormTakes.Lies(true, false, 0.4f));
        Assert.IsFalse(StormTakes.Lies(true, false, 1.4f), "brought up it stays");
        Assert.IsFalse(StormTakes.Lies(true, true, 0.4f), "aboard it stays");
        Assert.IsFalse(StormTakes.Lies(false, false, 0.4f), "held or hung it stays");
        Assert.IsTrue(StormTakes.Eats(LooseKind.Fish));
        Assert.IsFalse(StormTakes.Eats(LooseKind.Flax));
        foreach (int seed in new[] { 1, 2, 3 })
        {
            var island = IslandPlan.Home(seed);
            var lay = island.dockFrom;
            var places = StormTakes.Places(island, lay, seed, 4, new List<Vector2>());
            Assert.AreEqual(4, places.Count);
            foreach (var p in places)
            {
                Assert.IsTrue(p.onSand, $"seed {seed}");
                Assert.Greater(p.at.y, StormTakes.Reach);
                Assert.IsFalse(StormTakes.Lies(true, false, p.at.y), "and is not taken again");
                Assert.Less((new Vector2(p.at.x, p.at.z) - lay).magnitude, 450f);
            }
        }
    }

    [Test]
    public void TheLampForABoatThatIsOutIsNeverPutDownWhileItBlows()
    {
        var waiting = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, day, null, new HomeStormDue(due.comes, due.lasts, true, false, true));
        for (float s = 0f; s < due.lasts; s += 1.7f)
        {
            var n = waiting.life.Now(waiting.life.people[HomeCast.Niloth], due.comes + s);
            Assert.IsTrue(n.seen);
            StringAssert.StartsWith("holding a lamp", n.act.name, $"{s:0} s into it");
        }
    }
}
