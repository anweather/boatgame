// The home village alive for a day (#149; HomeCast, HomePosts, HomeVillageAlive, VillageLife, LiveBody) on the home island: each of the twenty-four the same one of the forty people always, of the right age; everybody seen doing something at their own place through a fair day, nobody doing what another there does at the same moment, one speaking in each circle with the rest looking on; nobody jumping from place to place; the same on two machines; a storm sending all of them in; a player greeted once; and what the fire's crowd costs, counted.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HomeVillageAliveTests
{
    const int Day = 3;

    static HomeVillageAlive alive;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    static PersonMoves Moves()
    {
        var all = new PersonMoves();
        foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes")) all.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return all;
    }

    [OneTimeSetUp]
    public void Made()
    {
        rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
        alive = HomeVillageAlive.Of(IslandPlan.Home(1), rows, frames, Day);
    }

    static float At(float hour) => hour * alive.secondsAnHour;

    [Test]
    public void UnderTheSlowSunTheyWalkHomeAtDuskAsFastAsUnderTheEvenOne()
    {
        float Pace(HomeVillageAlive v)
        {
            var paces = v.life.people.SelectMany(p => p.stays).Where(s => s.Walks && s.Metres > 5f && s.from > v.SecondsAt(17.2f) && s.from < v.SecondsAt(20.5f)).Select(s => s.Pace).OrderBy(x => x).ToList();
            Assert.Greater(paces.Count, 10);
            Assert.That(paces[0], Is.GreaterThan(0.9f), "nobody crawls");
            Assert.That(paces[^1], Is.LessThan(2.6f), "nobody flies");
            return paces[paces.Count / 2];
        }
        float even = Pace(alive), slow;
        SlowSun.Use(new SlowSun(SlowSun.Asked));
        try
        {
            slow = Pace(HomeVillageAlive.Of(IslandPlan.Home(1), rows, frames, Day));
        }
        finally
        {
            SlowSun.Use(SlowSun.None);
        }
        TestContext.Out.WriteLine($"the middle walk at dusk: {even:0.00} m a second under the even sun, {slow:0.00} under the slow one");
        Assert.AreEqual(even, slow, 0.12f);
    }

    [Test]
    public void TheHourReadOffTheirClockIsTheSkysUnderAnySun([Values(1f, 3f)] float times)
    {
        SlowSun.Use(times > 1f ? new SlowSun(times) : SlowSun.None);
        try
        {
            foreach (float hour in new[] { 5.5f, 9f, 12f, 17.3f, 18.4f, 19.2f, 20f }) Assert.AreEqual(hour, alive.HourAt(alive.SecondsAt(hour)), 0.01f, $"at {hour}");
            if (times > 1f) Assert.Greater(Mathf.Abs(alive.SecondsAt(18.4f) / alive.secondsAnHour - 18.4f), 0.3f, "at dusk their clock is not the sky's hour");
        }
        finally
        {
            SlowSun.Use(SlowSun.None);
        }
    }

    [Test]
    public void EverybodyIsOneOfTheFortyOfTheirOwnAgeAndNobodyIsTwoOfThem()
    {
        var cast = HomeCast.Rows(rows);
        Assert.AreEqual(HomeCast.Count, cast.Count);
        Assert.AreEqual(alive.Folk.people.Count, cast.Count);
        Assert.AreEqual(cast.Count, HomeCast.All.Select(h => h.is_).Distinct().Count());
        foreach (var p in alive.Folk.people)
        {
            Assert.AreEqual(p.age.ToString(), cast[p.index].Age.ToString(), p.name);
            foreach (var kin in HomeCast.All.Where(h => h.mother == p.index || h.father == p.index)) Assert.AreEqual(HomeCast.All[p.index].hut, kin.hut, p.name);
        }
    }

    [Test]
    public void WhoSitsOnALogByTheFireSitsOnItFacingTheFire()
    {
        var fire = alive.plan.site.middle;
        var logs = alive.plan.pieces.Where(p => p.kind == HomePieceKind.Seat).ToList();
        var sat = new HashSet<string>();
        for (float hour = 10f; hour < 21f; hour += 0.1f)
        {
            var here = new List<Vector2>();
            foreach (var p in alive.life.people)
            {
                var n = alive.life.Now(p, At(hour));
                var at = new Vector2(n.at.x, n.at.z);
                if (!n.seen || n.walks || n.share < 1f || n.act.posture != Posture.Seat || (at - fire).magnitude > 4f) continue;
                Assert.Less(logs.Min(l => l.Outside(at)), 0.01f, $"{p.index} at {hour:0.0}: on a log");
                Assert.Less(Vector2.Angle(fire - at, HomeVillageSite.Compass(n.turn)), 45f, $"{p.index} at {hour:0.0}: facing the fire");
                foreach (var o in here) Assert.Greater((o - at).magnitude, 0.6f, $"{p.index} at {hour:0.0}: beside another, not in them");
                here.Add(at);
                sat.Add(p.index.ToString());
            }
        }
        Assert.GreaterOrEqual(sat.Count, 7);
    }

    [Test]
    public void NoTwoAtAPlaceDoTheSameAtTheSameMoment()
    {
        var same = new List<string>();
        for (float t = 0f; t < 24f * alive.secondsAnHour; t += 0.5f)
            foreach (var g in alive.life.people.Select(p => (p, n: alive.life.Now(p, t))).Where(x => x.n.seen && !x.n.walks).GroupBy(x => (x.n.stay.post.place, VillageLife.Does(x.n.act))))
                if (g.Count() > 1) same.Add($"{t / alive.secondsAnHour:0.00}: {string.Join(" and ", g.Select(x => x.p.name))} {g.Key}");
        Assert.IsEmpty(same, string.Join("\n", same.Take(12)));
    }

    [Test]
    public void AMotherHoldsHerChildOnlyWhileTheChildIsThere()
    {
        LivePerson viri = alive.life.people[HomeCast.Viri], potath = alive.life.people[HomeCast.Potath];
        int held = 0, empty = 0;
        for (float t = At(17f); t < At(21f); t += 0.5f)
        {
            LiveNow her = alive.life.Now(viri, t), child = alive.life.Now(potath, t);
            if (!her.seen || her.walks || her.act.hands != HandJob.Cradle) continue;
            held++;
            if (!child.seen || child.walks || child.stay.post.place != "fire") empty++;
        }
        Assert.Greater(held, 20);
        Assert.AreEqual(0, empty);
    }

    [Test]
    public void AllTwentyFourComeToTheFireAndMostAreOutByDay()
    {
        int Seen(float hour, string place = null) => alive.life.people.Count(p => alive.life.Now(p, At(hour)) is { seen: true } n && (place == null || !n.stay.Walks && n.stay.post.place == place));
        TestContext.Out.WriteLine(string.Join(", ", new[] { 6f, 9f, 12.5f, 16f, 18.5f, 19.1f, 20f, 23f }.Select(h => $"{h:0.0}: {Seen(h)} seen, {Seen(h, "fire")} at the fire")));
        Assert.GreaterOrEqual(Seen(18.6f, "fire"), 22);
        foreach (float h in new[] { 9f, 12.6f, 16f }) Assert.GreaterOrEqual(Seen(h), 18, $"{h}");
        Assert.AreEqual(0, Seen(23.5f));
    }

    [Test]
    public void NobodyJumpsAndNobodyRunsFasterThanAChildCan()
    {
        const float step = 0.1f;
        var wrong = new List<string>();
        foreach (var p in alive.life.people)
        {
            LiveNow last = default;
            for (float t = 0f; t < 24f * alive.secondsAnHour; t += step)
            {
                var n = alive.life.Now(p, t);
                if (n.seen && last.seen && (n.at - last.at).magnitude > 0.62f) wrong.Add($"{p.name} at {t / alive.secondsAnHour:0.000}: {(n.at - last.at).magnitude:0.0} m from {last.act.name} to {n.act.name}");
                last = n;
            }
        }
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(20)));
    }

    [Test]
    public void OneSpeaksInACircleAndTheOthersLookToThem()
    {
        int beats = 0, spoken = 0, looked = 0, listeners = 0;
        for (float t = At(18.4f); t < At(18.95f); t += 1f)
        {
            var round = alive.life.people.Select(p => (p, n: alive.life.Now(p, t))).Where(x => x.n.seen && !x.n.walks && x.n.stay.post.circle == "fire" && x.n.share >= 1f).ToList();
            beats++;
            var speaks = round.Where(x => x.n.speaks).ToList();
            Assert.LessOrEqual(speaks.Count, 1);
            if (speaks.Count == 0) continue;
            spoken++;
            var mouth = alive.life.Middle(speaks[0].p, speaks[0].n);
            foreach (var x in round.Where(x => !x.n.speaks && !x.n.act.atWork))
            {
                listeners++;
                if (x.n.looks is { } to && (to - mouth).magnitude < 0.1f) looked++;
            }
        }
        Assert.Greater(spoken, beats * 0.6f);
        Assert.Greater(looked, listeners * 0.95f);
    }

    [Test]
    public void TwoMachinesSeeTheSameWhereverTheyBegin()
    {
        var other = HomeVillageAlive.Of(IslandPlan.Home(1), rows, frames, Day);
        for (float t = At(20.4f); t > At(5f); t -= 7.3f)
            for (int i = 0; i < alive.life.people.Count; i++)
            {
                LiveNow a = alive.life.Now(alive.life.people[i], t), b = other.life.Now(other.life.people[i], t);
                Assert.AreEqual(a.seen, b.seen);
                if (!a.seen) continue;
                Assert.AreEqual(a.act.name, b.act.name);
                Assert.AreEqual(0f, (a.at - b.at).magnitude, 1e-4f);
                Assert.AreEqual(a.actTime, b.actTime, 1e-3f);
            }
    }

    [Test]
    public void AStormSendsEverybodyInAndRainSendsMostOfThem()
    {
        DaySky Under(TalkSign sign)
        {
            var sky = DaySky.Fair();
            for (int h = 9; h < 24; h++) sky.signs[h] = sign;
            return sky;
        }
        int Out(HomeVillageAlive v, float hour) => v.life.people.Count(p => v.life.Now(p, At(hour)).seen);
        var storm = HomeVillageAlive.Of(IslandPlan.Home(1), rows, frames, Day, Under(TalkSign.Storm));
        var rain = HomeVillageAlive.Of(IslandPlan.Home(1), rows, frames, Day, Under(TalkSign.Rain));
        TestContext.Out.WriteLine($"out at 10.5 and 18.6: fair {Out(alive, 10.5f)} and {Out(alive, 18.6f)}, rain {Out(rain, 10.5f)} and {Out(rain, 18.6f)}, storm {Out(storm, 10.5f)} and {Out(storm, 18.6f)}");
        foreach (float h in new[] { 10.5f, 12.6f, 16f, 18.6f })
        {
            Assert.AreEqual(0, Out(storm, h), $"storm at {h}");
            foreach (var p in rain.life.people)
                if (rain.life.Now(p, At(h)) is { seen: true, walks: false } n) Assert.IsTrue(n.stay.post.roofed, $"{p.name} out in the rain at {h}");
        }
    }

    [Test]
    public void APlayerWhoComesNearIsGreetedOnceAndWatched()
    {
        var acting = new PersonActing(Moves());
        int watched = 0, greeted = 0;
        foreach (int i in new[] { HomeCast.Kas, HomeCast.Ratasen, HomeCast.Famer, HomeCast.Riramu, HomeCast.Zer, HomeCast.Sano, HomeCast.Kal, HomeCast.Vikir })
        {
            var body = new LiveBody(alive.life.people[i], acting, 1);
            int greets = 0;
            bool greeting = false, watching = false;
            for (float t = At(18.5f), from = t; t < from + 24f; t += 1f / 30f)
            {
                var player = body.Now.at + new Vector3(0f, 1.6f, t - from < 5f ? 20f : 3f);
                Assert.IsTrue(body.Step(alive.life, t, 1f / 30f, player));
                if (body.Greets && !greeting) greets++;
                greeting = body.Greets;
                watching |= body.Watches;
            }
            Assert.LessOrEqual(greets, 1, alive.life.people[i].name);
            if (watching) watched++;
            greeted += greets;
        }
        Assert.AreEqual(8, watched);
        Assert.GreaterOrEqual(greeted, 4);
    }

    [Test]
    public void TheFiresCrowdIsCounted()
    {
        var acting = new PersonActing(Moves());
        var meshes = frames.Keys.ToDictionary(f => f, f => new CrowdMesh(new PersonShape(f, File.ReadAllBytes(People("Crowd", f + ".bytes")))));
        int bytes = new CrowdBake(frames["man"], acting).Bytes;
        var eye = new Vector3(alive.life.people[HomeCast.Famer].stays.Last(s => !s.Walks).post.at.x, 0f, alive.life.people[HomeCast.Famer].stays.Last(s => !s.Walks).post.at.z) + new Vector3(2f, 0f, 2f);
        var seen = alive.life.people.Select(p => (p, n: alive.life.Now(p, At(18.6f)))).Where(x => x.n.seen).ToList();
        var bill = CrowdCost.Bill(seen.Select(x => new Vector2(x.n.at.x - eye.x, x.n.at.z - eye.z).magnitude).ToList(), seen.Select(x => x.p.row.model).ToList(), meshes, 12000, 6800, bytes, 12);
        TestContext.Out.WriteLine($"by the fire: {bill.whole} whole, {bill.baked} baked, {bill.plain} plain; {bill.draws} draws and {bill.shadowDraws} for shadows, {bill.vertices} points, {bill.triangles} triangles, {bill.bones} bones, {bill.builds} builds, {bill.bytes / 1048576f:0.0} MB");
        Assert.LessOrEqual(bill.draws, 90);
        Assert.LessOrEqual(bill.vertices, 200000);
        Assert.LessOrEqual(bill.bones, CrowdCost.MostWhole * PersonBones.Count);
    }
}
