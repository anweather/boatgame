// The singers who came home living in the village (HomeGuests), with none, with one, with four and with five of any kinds, on three worlds: each has a house with room, a dry clear place to work beside what they brought, and a place at the fire that is nobody else's; every walk of their day keeps out of the houses; nobody jumps or runs; at dusk all of them are at the fire; on the day they come they walk up from where they landed; and rain sends them in.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomeGuestsTests
{
    const int Day = 3;

    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static readonly Dictionary<int, HomeVillageAlive> homes = new();

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    [OneTimeSetUp]
    public void Made()
    {
        rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
        foreach (int seed in new[] { 1, 2, 5 }) homes[seed] = HomeVillageAlive.Of(IslandPlan.Home(seed), rows, frames, Day);
    }

    static readonly string[][] Came =
    {
        new string[0], new[] { "cone" }, new[] { "stilt", "hulks", "cone", "giant" }, new[] { "cliff", "grid", "chalk", "caps" }, new[] { "bone", "giant", "caps", "stilt", "hulks" }, new[] { "cone", "cliff", "chalk", "grid", "bone" },
    };

    static LivePerson Body(int index, string kind)
    {
        var s = Singers.Of(kind);
        var row = PersonKin.Dressed(PersonKin.Named(rows, s.body), s.upper, s.lower, s.dye);
        return new LivePerson { index = index, name = s.name, row = row, frame = frames[row.model] };
    }

    [Test]
    public void EachHasAMatAPlaceAtTheFireAndAWorkingPlaceNobodyElseHas([Values(1, 2, 5)] int seed)
    {
        var home = homes[seed];
        var plan = home.plan;
        foreach (var kinds in Came)
        {
            var all = HomeGuests.Places(home, kinds);
            Assert.AreEqual(kinds.Length, all.Count);
            foreach (var g in all)
            {
                string who = $"world {seed}: {Singers.Of(g.kind).name} of {string.Join(" ", kinds)}";
                Vector2 Uv(Vector2 p) => plan.site.Local(p);
                if (kinds.Length >= 4) TestContext.Out?.WriteLine($"{who}: sleeps in {plan.huts[g.hut].name}, works at {Uv(g.work):0.0}, the thing at {Uv(g.thing):0.0}, sits {(g.fire - plan.site.middle).magnitude:0.0} m from the fire at {Uv(g.fire):0.0}");
                Assert.AreNotEqual(HomeForm.Shed, plan.huts[g.hut].form, who);
                Assert.LessOrEqual(all.Count(x => x.hut == g.hut), HomeGuests.MostInAHut, who);
                foreach (var p in new[] { g.fire, g.work, g.thing })
                {
                    Assert.Greater(plan.huts.Min(h => h.Outside(p)), 0.3f, who);
                    Assert.Greater(plan.Ground(p), HomeGuests.DryOver, who);
                }
                if (g.brings != SingersThing.Reed) foreach (var p in new[] { g.work, g.thing }) Assert.IsFalse(HomeGuests.InTheSailHouse(plan, p, 0f), who + " in the sail house");
                Assert.That((g.fire - plan.site.middle).magnitude, Is.InRange(2.3f, 6.5f), who);
                Assert.Greater(HomePosts.All.Where(h => h.when == HomeWhen.Fire && !h.ring).Min(h => (plan.site.At(h.u, h.v) - g.fire).magnitude), HomeGuests.SitsApart - 0.01f, who);
                foreach (var o in all.Where(o => o != g)) Assert.Greater((o.fire - g.fire).magnitude, 0.6f, who);
                Assert.That((g.thing - g.work).magnitude, Is.InRange(0.9f, 2.6f), who);
            }
        }
    }

    static string Through(HomeVillagePlan plan, LiveStay s) => string.Join(", ", s.path.SelectMany(p => plan.huts.Where(h => h.Outside(new Vector2(p.x, p.z)) < 0f).Select(h => $"{h.name} at {plan.site.Local(new Vector2(p.x, p.z)):0.0}")));

    [Test]
    public void TheirDayGoesByTheWaysAndThroughNoHouse([Values(1, 2, 5)] int seed)
    {
        var home = homes[seed];
        foreach (var kinds in Came)
            foreach (var g in HomeGuests.Places(home, kinds))
            {
                var one = Body(0, g.kind);
                HomeGuests.Stays(home, g, one, null);
                foreach (var s in one.stays.Where(s => s.Walks))
                    Assert.IsTrue(HomeGuests.WayIsClear(home.plan, s.path.Select(p => new Vector2(p.x, p.z)).ToList(), 0f), $"world {seed}: {one.name} at {home.HourAt(s.from):0.0} through {Through(home.plan, s)}");
                float was = one.stays[0].from;
                foreach (var s in one.stays)
                {
                    Assert.AreEqual(was, s.from, 0.01f, $"{one.name}: no gap in the day");
                    Assert.Greater(s.to, s.from);
                    was = s.to;
                }
                var life = new VillageLife(seed, new List<LivePerson> { one });
                Vector3? last = null;
                for (float t = one.stays[0].from; t < was; t += 0.5f)
                {
                    var n = life.Now(one, t);
                    Assert.IsTrue(n.seen);
                    if (last is { } l) Assert.Less(new Vector2(n.at.x - l.x, n.at.z - l.z).magnitude, 1.1f, $"{one.name} at {home.HourAt(t):0.00}");
                    last = n.at;
                }
                foreach (float hour in new[] { 18.6f, 19.5f }) Assert.AreEqual("fire", one.StayAt(home.SecondsAt(hour))?.post?.place, one.name);
            }
    }

    [Test]
    public void OnTheDayTheyComeTheyWalkUpFromTheShoreToWhereTheyAreWanted()
    {
        var home = homes[5];
        var landing = home.plan.site.DockHead;
        foreach (float hour in new[] { 8f, 13f, 16f, 18f, 19.2f })
        {
            var g = HomeGuests.Places(home, new[] { "hulks" })[0];
            var one = Body(0, "hulks");
            HomeGuests.Stays(home, g, one, null, home.SecondsAt(hour), landing);
            Assert.AreEqual(home.SecondsAt(hour), one.stays[0].from, 0.01f);
            Assert.Less((new Vector2(one.stays[0].path[0].x, one.stays[0].path[0].z) - landing).magnitude, 0.01f);
            Assert.Less(one.stays[0].to - one.stays[0].from, SongKeeping.SettlesAtHome, $"at the fire before they sing: {hour}");
            Assert.AreEqual("fire", one.StayAt(Mathf.Max(home.SecondsAt(18.8f), one.stays[0].to + 1f))?.post?.place, $"came at {hour}");
        }
    }

    [Test]
    public void TheOneWhoCameSingsAloneAndTheVillageLooksAtThem()
    {
        var home = homes[5];
        var g = HomeGuests.Places(home, new[] { "hulks" })[0];
        var one = Body(0, "hulks");
        HomeGuests.Stays(home, g, one, null);
        var life = new VillageLife(5, new List<LivePerson> { one });
        float from = home.SecondsAt(18.7f);
        var song = new FireSong(FireSong.With(FireSong.With(0, 2), 3), FireSong.With(0, 3));
        FireSung village = new(home), guests = new(life, FireSung.FlamesOf(home.plan), 5) { BringerOf = l => l == 3 ? 0 : -1 };
        village.Begins(song, from);
        guests.Begins(song, from);
        float Loudest(FireSung s, int who, int line) => Enumerable.Range(0, 40).Max(k => s.Voice(who, from + song.lines[line].from + 1f + k * 0.2f) ?? 0f);
        Assert.Greater(Loudest(guests, 0, 3), 0.3f);
        Assert.Greater(Loudest(guests, 0, 2), 0.3f, "and with the others in theirs");
        Assert.AreEqual(0f, Loudest(village, HomeCast.Nel, 3));
        Assert.AreEqual(0f, Loudest(guests, 0, 1));
    }

    [Test]
    public void TheBellStandsOnTheDocksPlanksAsItsRingerDoes([Values(1, 2, 5)] int seed)
    {
        var home = homes[seed];
        var g = HomeGuests.Places(home, new[] { "cone" })[0];
        Assert.GreaterOrEqual(HomeGuests.On(home.plan, g.thing).y, HomeVillageSite.DeckUp);
        Assert.AreEqual(HomeGuests.On(home.plan, g.work).y, HomeGuests.On(home.plan, g.thing).y, 0.35f);
    }

    [Test]
    public void RainSendsThemIn()
    {
        var sky = new DaySky();
        for (int h = 0; h < 24; h++) sky.signs[h] = h is >= 9 and < 12 ? TalkSign.Rain : TalkSign.Fair;
        var home = HomeVillageAlive.Of(IslandPlan.Home(5), rows, frames, Day, sky);
        foreach (var g in HomeGuests.Places(home, Came[2]))
        {
            var one = Body(0, g.kind);
            HomeGuests.Stays(home, g, one, sky);
            Assert.IsNull(one.StayAt(home.SecondsAt(10.8f)), $"{one.name} is indoors");
            Assert.IsNotNull(one.StayAt(home.SecondsAt(15f)));
        }
    }

    [Test]
    public void InFogTheFounderStandsByTheBellAndItIsRung()
    {
        var sky = new DaySky();
        for (int h = 0; h < 24; h++) sky.signs[h] = h is >= 11 and < 14 or 19 ? TalkSign.Fog : TalkSign.Fair;
        var home = homes[5];
        var g = HomeGuests.Places(home, new[] { "cone" })[0];
        var one = Body(0, "cone");
        HomeGuests.Stays(home, g, one, sky);
        foreach (float hour in new[] { 11.6f, 12.6f, 13.8f, 19.95f }) Assert.IsTrue(GuestThings.FogRings(g, one, sky, home.SecondsAt(hour), hour), $"at {hour}: {string.Join(", ", one.stays.Select(s => $"{home.HourAt(s.from):0.0} {s.post?.place ?? "walks"}"))}");
        foreach (float hour in new[] { 10f, 15f, 18.7f }) Assert.IsFalse(GuestThings.FogRings(g, one, sky, home.SecondsAt(hour), hour), $"at {hour}");
    }

    [Test]
    public void EggsAreInTheNestByTheThirdMorningAndTheHensStayAboutIt()
    {
        Assert.AreEqual(0, GuestThings.Eggs(0, 8f));
        Assert.AreEqual(0, GuestThings.Eggs(1, 8f));
        for (int day = 2; day < 12; day++) Assert.That(GuestThings.Eggs(day, 8f), Is.InRange(2, 4));
        Assert.AreEqual(0, GuestThings.Eggs(5, 15f), "gathered by the afternoon");
        for (int k = 0; k < GuestThings.Hens; k++)
        {
            Vector2? was = null;
            for (float t = 0f; t < 600f; t += 0.1f)
            {
                var (off, _, _) = GuestThings.HenAt(k, t, 9f);
                Assert.LessOrEqual(off.magnitude, GuestThings.HensRoam);
                if (was is { } w) Assert.Less((off - w).magnitude, 0.08f);
                was = off;
            }
        }
    }

    [Test]
    public void WhatEachBroughtIsAFewPartsOnTheGround()
    {
        foreach (SingersThing thing in System.Enum.GetValues(typeof(SingersThing)))
            foreach (int days in new[] { 0, 3, 20 })
            {
                var mesh = new KitMesh();
                mesh.Add(GuestThings.Of(thing, days), Vector3.zero, Quaternion.identity);
                var all = mesh.skins.SelectMany(k => k.vertices).ToList();
                TestContext.Out?.WriteLine($"{thing}, {days} days: {mesh.skins.Sum(k => k.triangles.Count) / 3} triangles, {all.Max(v => v.y):0.00} m high, {all.Max(v => Mathf.Abs(v.x)) * 2f:0.00} by {all.Max(v => Mathf.Abs(v.z)) * 2f:0.00}");
                Assert.IsNotEmpty(all);
                Assert.That(all.Max(v => v.y), Is.InRange(0.2f, 2.2f));
                Assert.Less(all.Max(v => new Vector2(v.x, v.z).magnitude), 1.9f);
                Assert.Less(mesh.skins.Sum(k => k.triangles.Count) / 3, 9000);
            }
    }
}
