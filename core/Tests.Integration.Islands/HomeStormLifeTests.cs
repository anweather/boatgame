// The home village's people through the great storm (S10): nobody is lost, all twenty-four can be counted in the lee of the hill at its height and in the eye, each on a place of their own and all within a small round; nobody is in a house when it goes or lower than the sea comes; nobody jumps from place to place; in the light the cook is at the fire before anybody else is at work, everybody picks something up or sits, nobody stands in what fell, and nobody smiles; the evening after they are at the fire and they sleep under a roof; before the storm the day is the usual one to the last bit; and what they say of it is short, once, and Sugon's is his own.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeStormLifeTests
{
    static HomeVillagePlan plan;
    static HomeVillageAfter after;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;

    static string People()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People");
    }

    [OneTimeSetUp]
    public void Laid()
    {
        plan = HomeIslandGround.Made.Plan;
        after = HomeVillageAfter.Morning;
        string at = People();
        rows = new PeopleRows(File.ReadAllText(Path.Combine(at, "people.txt")), File.ReadAllText(Path.Combine(at, "parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(Path.Combine(at, "bodies.txt")));
    }

    static HomeVillageAlive Alive() => HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, 3);

    static (HomeVillageAlive alive, HomeStormDay day) DayOf(float sinceAtMidnight)
    {
        var alive = Alive();
        var day = HomeStormDay.Even(sinceAtMidnight, alive.secondsAnHour * 24f);
        HomeStormLife.Lay(alive, after, day);
        return (alive, day);
    }

    static float Down => after.ruin.people.Min(p => p.comesDown);

    [Test]
    public void AllTwentyFourAreCountedInTheLee()
    {
        var (alive, day) = DayOf(-400f);
        foreach (float since in new[] { -300f, 60f, 300f, 470f })
        {
            var seen = alive.life.people.Where(p => p.index >= 0).Select(p => (p, n: alive.life.Now(p, day.ClockAt(since)), late: HomeStormLife.Of(after.ruin, p.index).late)).ToList();
            Assert.AreEqual(24, seen.Count);
            var up = seen.Where(x => !x.late).ToList();
            Assert.IsTrue(up.All(x => x.n.seen && !x.n.walks), $"at {since}");
            foreach (var a in up)
            {
                Assert.Less((new Vector2(a.n.at.x, a.n.at.z) - after.ruin.refuge).magnitude, 16f, a.p.name);
                Assert.Greater(a.n.at.y, HomeVillageRuin.SeaReach + 4f, a.p.name);
                Assert.Greater(up.Where(b => b.p != a.p).Min(b => (b.n.at - a.n.at).magnitude), 0.3f, a.p.name);
            }
        }
        var second = alive.life.people.Select(p => alive.life.Now(p, day.ClockAt(after.ruin.storm.shape.EyeTo + 100f))).ToList();
        Assert.GreaterOrEqual(second.Count(n => n.seen && (new Vector2(n.at.x, n.at.z) - after.ruin.across).magnitude < 16f), 23);
    }

    [Test]
    public void NobodyIsInAHouseWhenItGoes()
    {
        foreach (var b in after.ruin.buildings.Where(b => !float.IsInfinity(b.goesAt)))
            foreach (var p in after.ruin.people.Where(p => p.hut == b.hut.index && !p.late)) Assert.Less(p.leaves, b.goesAt, b.hut.name);
    }

    [Test]
    public void NobodyJumpsFromPlaceToPlace()
    {
        foreach (float from in new[] { -1915f, -1500f, -400f, 700f, Down - 235f })
        {
            var (alive, _) = DayOf(from);
            foreach (var p in alive.life.people)
            {
                Vector3? was = null;
                for (float t = 0f; t < alive.secondsAnHour * 24f; t += 0.5f)
                {
                    var n = alive.life.Now(p, t);
                    if (n.seen && was is { } w) Assert.Less((new Vector2(n.at.x, n.at.z) - new Vector2(w.x, w.z)).magnitude, 2.6f, $"{p.name} at {t:0} of the day from {from:0}, from {w} to {n.at}, {n.act.name}");
                    was = n.seen ? n.at : null;
                }
            }
        }
    }

    [Test]
    public void InTheMorningTheFireIsMendedFirstAndEverybodyHasSomethingToDo()
    {
        var (alive, day) = DayOf(Down - 4.7f * 50f);
        float first = float.PositiveInfinity;
        int firstWho = -1;
        foreach (var p in alive.life.people)
        {
            var works = p.stays.Find(s => !s.Walks && s.post.place.StartsWith("after the storm"));
            Assert.IsNotNull(works, p.name);
            if (works.from >= first) continue;
            first = works.from;
            firstWho = p.index;
        }
        Assert.AreEqual(HomeCast.Ratasen, firstWho);
        float at = 11f * alive.secondsAnHour;
        var folk = alive.life.people.Select(p => (p, n: alive.life.Now(p, at))).ToList();
        Assert.IsTrue(folk.All(f => f.n.seen), "all of them, seen and counted");
        foreach (var (p, n) in folk) Assert.AreNotEqual(FaceShape.Smile, n.act.look, $"{p.name} {n.act.name}");
        foreach (var (p, n) in folk)
        {
            if (n.walks || n.act.Seated) continue;
            var l = plan.site.Local(new Vector2(n.at.x, n.at.z));
            foreach (var fell in after.lain)
                if (fell.what != "the pot by the fire") Assert.Greater(HomeWay.Segment(l, fell.a, fell.b), fell.half * 0.8f, $"{p.name} stands in {fell.what}");
        }
        var bearing = alive.life.people.Count(p => p.stays.Exists(s => s.Walks && s.going is "carrying a log" or "carrying a basket" && s.from > day.ClockAt(Down)));
        Assert.GreaterOrEqual(bearing, 6, "carrying what they found");
    }

    [Test]
    public void ThatEveningTheyAreAtTheFireAndSleepUnderARoof()
    {
        var (alive, _) = DayOf(Down - 4.7f * 50f);
        int at = alive.life.people.Count(p => alive.life.Now(p, 19.3f * alive.secondsAnHour) is { seen: true, walks: false } n && (new Vector2(n.at.x, n.at.z) - plan.site.middle).magnitude < 7f);
        Assert.GreaterOrEqual(at, 18);
        foreach (var h in plan.huts.Where(h => h.household.People > 0)) Assert.IsTrue(after.ruin.buildings[HomeStormLife.SleepsIn(after, h.index)].Roofed, h.name);
        Assert.IsTrue(alive.life.people.All(p => !alive.life.Now(p, 23f * alive.secondsAnHour).seen), "nobody out in the night");
    }

    static (HomeVillageAlive alive, HomeStormDay day, HomeStormDue due) EveningOf(float sinceAtMidnight)
    {
        float hour = Alive().secondsAnHour;
        var day = HomeStormDay.Even(sinceAtMidnight, hour * 24f);
        float first = after.ruin.people.Min(p => p.leaves);
        var due = new HomeStormDue(day.ClockAt(first) - HomeStormComes.SetsOutAfter, after.ruin.storm.Over - first, false, true);
        var alive = HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, 3, null, due);
        HomeStormLife.Lay(alive, after, day);
        return (alive, day, due);
    }

    static readonly float[] Midnights = { -StormOverHome.StrikesAt * 50f - 1200f, -1980f, -1760f };

    [Test]
    public void TheHourOfGongAndShuttersGoesOverIntoTheNightOnTheHill([ValueSource(nameof(Midnights))] float midnight)
    {
        var (alive, day, due) = EveningOf(midnight);
        Assert.IsEmpty(alive.late, string.Join("; ", alive.late));
        int deeds = 0;
        foreach (var d in HomeStormDeeds.All.Where(d => !d.after && d.boat < 0 && d.order != HomeOrder.Wait))
        {
            float at = due.comes - (d.from + d.to) * 0.5f;
            if (at < 1f) continue;
            var n = alive.life.Now(alive.life.people[d.who], at);
            Assert.IsTrue(n.seen, $"{alive.life.people[d.who].name} at {d.does}, {due.comes - at:0} s before");
            deeds++;
        }
        Assert.Greater(deeds, 40, "the whole hour is done");
        float first = day.ClockAt(after.ruin.people.Min(p => p.leaves));
        foreach (var p in alive.life.people)
        {
            var s = HomeStormLife.Of(after.ruin, p.index);
            var n = alive.life.Now(p, first - 1f);
            if (s.late) continue;
            Assert.IsTrue(n.seen, p.name + " is out before their barred door");
            Assert.Less((new Vector2(n.at.x, n.at.z) - s.door).magnitude, 1.5f, p.name);
        }
        for (int hut = 0; hut < 9; hut++)
            if (plan.huts[hut].household.People > 0) Assert.IsTrue(due.At(due.comes).Barred(hut), $"hut {hut}");
        float ends = day.To - 5f;
        var next = EveningOf(day.To);
        int there = 0;
        foreach (var p in alive.life.people.Where(p => !HomeStormLife.Of(after.ruin, p.index).late))
        {
            var n = next.alive.life.Now(next.alive.life.people[p.index], next.day.ClockAt(60f));
            Assert.IsTrue(n.seen && !n.walks && (new Vector2(n.at.x, n.at.z) - after.ruin.refuge).magnitude < 16f, $"{p.name} is in the lee when it blows");
            if (HomeStormLife.Of(after.ruin, p.index).arrives > ends) continue;
            var here = alive.life.Now(p, day.ClockAt(ends));
            var then = next.alive.life.Now(next.alive.life.people[p.index], next.day.ClockAt(ends + 10f));
            Assert.IsTrue(here.seen && !here.walks && (here.at - then.at).magnitude < 0.1f, $"{p.name} sits where they sat, over midnight");
            there++;
        }
        Assert.Greater(there, 3);
    }

    [Test]
    public void NobodyJumpsInTheOneEvening([ValueSource(nameof(Midnights))] float midnight)
    {
        var (alive, _, _) = EveningOf(midnight);
        foreach (var p in alive.life.people)
        {
            Vector3? was = null;
            for (float t = 0f; t < alive.secondsAnHour * 24f; t += 0.5f)
            {
                var n = alive.life.Now(p, t);
                if (n.seen && was is { } w) Assert.Less((n.at - w).magnitude, 2.6f, $"{p.name} at {t:0} of the day from {midnight:0}, from {w} to {n.at}, {n.act.name}");
                was = n.seen ? n.at : null;
            }
        }
        Assert.IsTrue(alive.life.people.All(p => p.stays.Zip(p.stays.Skip(1), (x, y) => y.from >= x.to - 0.02f).All(x => x)), "one thing after another");
    }

    [Test]
    public void BeforeItTheDayIsTheUsualOne()
    {
        var usual = Alive();
        var (alive, _) = DayOf(-9000f);
        for (float t = 0f; t < alive.secondsAnHour * 24f; t += 13f)
            foreach (var p in alive.life.people)
            {
                LiveNow a = usual.life.Now(usual.life.people[p.index], t), b = alive.life.Now(p, t);
                Assert.AreEqual(a.seen, b.seen);
                Assert.AreEqual(a.at, b.at);
                Assert.AreSame(a.act, b.act);
            }
    }

    [Test]
    public void WhatTheySayOfItIsFewAndTheirOwn()
    {
        var people = Townsfolk.Of(TalkTowns.Home(IslandPlan.Home(1)));
        var book = new SpokenBook();
        var when = new SpokenWhen { part = SpokenPart.Work, sign = TalkSign.Fair, evening = 10 };
        book.Done(CrewWatched.Ruin, 10);
        var said = new HashSet<string>();
        foreach (var p in people)
        {
            var line = OwnWords.Pick(p, when, book);
            Assert.IsNotNull(line, p.name);
            Assert.Contains(CrewWatched.Ruin, line.done, p.name);
            OwnWords.Said(p, line, when, book);
            Assert.IsTrue(said.Add(OwnWords.Words(p, line)));
            when.evening = 11;
            Assert.IsNull(OwnWords.Pick(p, when, book), $"{p.name} has said what they have to say");
            when.evening = 10;
        }
        Assert.AreEqual("No. He floated.", OwnWords.Words(people[HomeCast.Sugon], OwnWords.Of(people[HomeCast.Sugon]).First(l => l.done.Contains(CrewWatched.Ruin))));
        var signs = new SpokenBook();
        signs.Done(CrewWatched.Swell, 10);
        Assert.AreEqual(9, people.Count(p => OwnWords.Pick(p, when, signs) is { } l && l.done.Contains(CrewWatched.Swell)));
    }
}
