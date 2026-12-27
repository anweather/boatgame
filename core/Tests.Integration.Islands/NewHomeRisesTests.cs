// The new home as the game holds it on the Evening Door (#1631): set down on the ground as it is drawn with no earth moved, every floor over the ground and every stone reaching it; what stands at a moment the same however it is asked, from the deeds read back half built too, and a week away finds a week's work; a home raised a stick at a time and never out of its order, its timber going down as it goes up, its thatch from the ridge down and its door last; solid where it is raised, every door open; and the twenty-four who live there: asleep in the sand the first night, three on the rafters, all at one fire, through no wall.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class NewHomeRisesTests
{
    const double Day = 1200.0;
    const float Hour = 50f;

    static NewHomeLaid laid;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;

    static HomeVillagePlan Plan => laid.Plan.village;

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
        var isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        laid = NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle));
        rows = new PeopleRows(File.ReadAllText(Under("Boat", "People", "people.txt")), File.ReadAllText(Under("Boat", "People", "parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(Under("Boat", "People", "bodies.txt")));
    }

    static RisingDeeds Deeds(bool timber = true, double landed = 0.625 * Day)
    {
        var d = new RisingDeeds().Land(landed);
        for (int k = 0; k < 6 && timber; k++) d.Bring(landed + (k + 1) * Day, 4);
        return d;
    }

    static VillageRising At(double days, RisingDeeds d) => VillageRising.At(d.FirstLanding + days * Day, d, null, laid.Plan.places);

    [Test]
    public void NothingIsLaidWrongAndEveryFloorIsOverTheGroundAsDrawn()
    {
        Assert.IsEmpty(laid.Plan.faults, string.Join("; ", laid.Plan.faults));
        Assert.IsEmpty(Plan.pads);
        foreach (var h in Plan.huts.Where(h => h.form != HomeForm.Shed))
            foreach (var p in h.Footprint()) Assert.Greater(h.floor, Plan.Ground(p) + 0.02f, h.name);
        TestContext.Out.WriteLine(string.Join("\n", Plan.huts.Select(h => $"{h.name}: {h.raise}, the ground falls {h.groundHigh - h.groundLow:0.00} m under it, {h.wide:0.0} x {h.deep:0.0} m")));
        foreach (var h in Plan.huts) Assert.Less(h.groundHigh - h.groundLow, 1.6f, h.name);
    }

    [Test]
    public void NothingGrowsWhereSomethingStandsOrWill()
    {
        var growth = EveningDoorHanded.Growth(laid.isle, 1);
        int near = 0;
        foreach (var tile in growth.Near(Plan.site.middle, 130f))
            foreach (var foot in tile.trees.Select(t => new Vector2(t.foot.x, t.foot.z)).Concat(tile.palms.Select(p => p.Foot)))
            {
                near++;
                foreach (var h in Plan.huts) Assert.Greater(h.Outside(foot), 1f, h.name);
                Assert.Greater((foot - laid.Plan.camp.fire).magnitude, NewCamp.Round);
            }
        Assert.Greater(near, 10, "the glade still has its palms");
    }

    [Test]
    public void TheSameStandsHoweverItIsAskedAndHalfBuiltItGoesOn()
    {
        var d = Deeds();
        Assert.IsTrue(RisingDeeds.TryRead(d.Text, out var read));
        foreach (double day in new[] { 0.0, 0.2, 1.4, 3.0, 7.0, 14.0, 40.0 })
            CollectionAssert.AreEqual(NewHomeStands.At(laid.Plan, At(day, d)).Select(s => s.key), NewHomeStands.At(laid.Plan, At(day, read)).Select(s => s.key), $"day {day}");
        int before = At(3.0, d).PeopleHoused, after = At(10.0, d).PeopleHoused;
        Assert.Less(before, after, "a week away finds a week's work");
        Assert.AreEqual(24, after);
        foreach (var at in new[] { 0.3, 3.0, 40.0 }) CollectionAssert.AllItemsAreUnique(NewHomeStands.At(laid.Plan, At(at, d)).Select(NewHomeMade.SlotOf), $"two things in one place on day {at}");
    }

    static (int posts, int rafters, float lowestThatch, int curtain) Parts(HomeHut h, KitRecipe r)
    {
        int posts = r.near.Count(s => s.shape == SolidShape.Round && s.size.y > 1.4f && s.size.x < 0.3f && (s.turn * Vector3.up).y > 0.97f && s.at.y < 1.4f);
        int rafters = r.near.Count(s => s.look == CityLooks.Drift && Mathf.Abs(s.size.x - 0.075f) < 1e-3f && s.at.y > HomeVillageKit.WallTop(h));
        float low = float.MaxValue;
        foreach (var g in r.grown.Where(g => g.look is CityLooks.HomeStraw or CityLooks.HomeThatch or CityLooks.HomeDark))
            foreach (var v in g.vertices) low = Mathf.Min(low, v.y);
        return (posts, rafters, low, r.doors.Count);
    }

    [Test]
    public void AHomeGoesUpInOrderAndItsTimberGoesDown()
    {
        foreach (var h in Plan.huts.Where(h => h.form != HomeForm.Shed))
        {
            int posts = 0, rafters = 0, left = RisingHome.Left(h, 0), all = Parts(h, RisingHome.Make(Plan, h, 45)).posts;
            float thatch = float.MaxValue;
            Assert.AreEqual(RisingHome.TimberOf(h) * RisingHome.SticksATimber, left);
            for (int step = 1; step < RisingHome.Steps; step++)
            {
                var r = RisingHome.Make(Plan, h, step);
                float share = RisingHome.ShareOf(step);
                var now = Parts(h, r);
                if (share < 0.4f)
                {
                    Assert.GreaterOrEqual(now.posts, posts, $"{h.name} step {step}");
                    Assert.AreEqual(0, now.rafters, $"{h.name}: a rafter before the posts are up, step {step}");
                    posts = now.posts;
                }
                if (now.lowestThatch < float.MaxValue)
                {
                    Assert.Greater(share, 0.64f, $"{h.name}: thatch before the frame");
                    Assert.LessOrEqual(now.lowestThatch, thatch + 0.02f, $"{h.name}: from the ridge down");
                    thatch = now.lowestThatch;
                }
                if (share is > 0.4f and < 0.65f)
                {
                    Assert.GreaterOrEqual(now.rafters, rafters);
                    rafters = now.rafters;
                }
                Assert.AreEqual(0, now.curtain, "the door is hung last");
                Assert.LessOrEqual(RisingHome.Left(h, step), left);
                left = RisingHome.Left(h, step);
            }
            Assert.AreEqual(0, left, $"{h.name}: a stick left over");
            Assert.Greater(rafters, 9);
            Assert.AreEqual(1, Parts(h, RisingHome.Make(Plan, h, RisingHome.Steps)).curtain);
        }
    }

    [Test]
    public void EveryMomentOfFortyDaysCanBeMadeAndTheShedToo()
    {
        var shed = Plan.huts[HomeVillageData.Shed];
        for (int step = 0; step <= RisingHome.Steps; step++) Assert.IsTrue(RisingHome.Make(Plan, shed, step).near.Count > 0, $"the shed at step {step}");
        foreach (bool timber in new[] { true, false })
        {
            NewHomeMade before = null;
            for (double day = 0.0; day < 16.0; day += 0.13) Assert.DoesNotThrow(() => before = new NewHomeMade(laid.Plan, At(day, Deeds(timber)), before), $"day {day}");
        }
    }

    [Test]
    public void WhatHasNotChangedIsNotMadeAgainAndTheCounts()
    {
        var d = Deeds();
        NewHomeMade before = null;
        foreach (double day in new[] { 0.3, 3.0, 3.02, 7.0, 14.0, 40.0 })
        {
            var m = new NewHomeMade(laid.Plan, At(day, d), before);
            TestContext.Out.WriteLine($"day {day}: {m.pieces.Count} things, {m.made}  made, {m.NearTriangles} triangles whole, {m.PlainTriangles} plain, {m.pieces.Sum(p => p.solids.Count)} solids, {m.pieces.Sum(p => p.lamps.Count)} lamps");
            if (day == 3.02) Assert.LessOrEqual(m.made, 3);
            Assert.Less(m.PlainTriangles, m.NearTriangles);
            before = m;
        }
        Assert.IsEmpty(new NewHomeMade(laid.Plan, At(40.0, d), before).pieces.Except(before.pieces));
    }

    [Test]
    public void EveryDoorIsOpenAndEveryWayFree()
    {
        var boxes = new NewHomeMade(laid.Plan, At(40.0, Deeds()), null).pieces.SelectMany(p => p.solids).ToList();
        var bad = new List<string>();
        foreach (var h in Plan.huts.Where(h => h.form != HomeForm.Shed))
            for (float t = -1.2f; t < 0.6f; t += 0.1f)
            {
                var p = h.Door + h.Front * t;
                foreach (var b in boxes.Where(b => b.what.EndsWith("wall") && b.Holds(new Vector3(p.x, h.floor + 1f, p.y), 0.22f))) bad.Add($"{h.name}: {b.what} in its door");
            }
        foreach (var w in Plan.ways.Where(w => w.kind != HomeWayKind.Shore))
            foreach (var p in WaysThroughWalls.Walked(w.line))
                foreach (var b in boxes.Where(b => !b.what.Contains("step") && !b.what.Contains("floor") && !b.what.Contains("deck") && b.Holds(new Vector3(p.x, Plan.Ground(p) + 0.9f, p.y), 0.15f))) bad.Add($"{w.name}: {b.what}");
        Assert.IsEmpty(bad.Distinct(), string.Join("\n", bad.Distinct()));
    }

    static NewHomeAlive On(int day, bool timber = true) => new(laid.Plan, Deeds(timber), day * Day, Vector2.zero, rows, frames, Hour);

    [Test]
    public void BeforeAnybodyLandsNobodyIsThereAndItIsReadyForThem()
    {
        var a = new NewHomeAlive(laid.Plan, new RisingDeeds(), 0.0, Vector2.zero, rows, frames, Hour);
        Assert.IsTrue(Enumerable.Range(0, 24).All(i => !a.Now(i, 700f).seen));
        Assert.DoesNotThrow(() => a.Flames(NewHomeAlive.SongFrom));
    }

    static List<LiveNow> Now(NewHomeAlive a, float hour) => a.life.people.Select(p => a.life.Now(p, a.SecondsAt(hour))).ToList();

    [Test]
    public void TheFirstNightTwentyFourSleepInTheSandUnderTheSails()
    {
        var a = On(0);
        Assert.IsTrue(Now(a, 14f).All(n => !n.seen), "nobody is there before they land");
        var night = Now(a, 23.8f);
        Assert.AreEqual(24, night.Count(n => n.seen && n.act.posture == Posture.Lying));
        foreach (var n in night) Assert.IsTrue(laid.Plan.camp.sails.Exists(s => s.Covers(new Vector2(n.at.x, n.at.z))), "under no sail");
        Assert.AreEqual(24, Now(On(1), 3f).Count(n => n.act?.posture == Posture.Lying));
        Assert.AreEqual(0, Now(On(20), 3f).Count(n => n.seen), "everybody is in their own home");
    }

    [Test]
    public void ThreeOnTheRaftersAndEverybodyAtOneFireInTheEvening()
    {
        int most = Enumerable.Range(1, 8).Max(day => Enumerable.Range(8, 9).Max(h => Now(On(day), h + 0.4f).Count(n => n.seen && !n.walks && n.stay.post.place == "the roof")));
        Assert.AreEqual(3, most);
        foreach (int day in new[] { 0, 1, 3, 7, 14, 40 })
        {
            var a = On(day);
            var evening = Now(a, 20.3f);
            var fire = a.Flames(NewHomeAlive.SongFrom);
            Assert.GreaterOrEqual(evening.Count(n => n.seen && !n.walks && n.stay.post.place == "fire" && (n.at - fire).magnitude < 7.5f), 22, $"day {day}: " + string.Join(", ", evening.Select((n, i) => $"{i} {(n.seen ? n.walks ? "walks" : n.stay.post.place : "gone")}")));
        }
    }

    [Test]
    public void NobodyJumpsAndNobodyGoesThroughAWall()
    {
        var bad = new List<string>();
        foreach (int day in new[] { 0, 1, 2, 4, 9, 40 })
        {
            var a = On(day);
            var boxes = new NewHomeMade(laid.Plan, VillageRising.At((day + 0.5) * Day, Deeds(), null, laid.Plan.places), null).pieces.Where(p => p.stood.home).SelectMany(p => p.solids).Where(b => b.what.EndsWith("wall")).ToList();
            foreach (var p in a.life.people)
            {
                for (int i = 1; i < p.stays.Count; i++)
                    if (p.stays[i].from < p.stays[i - 1].to - 0.02f) bad.Add($"day {day} {p.name}: two places at {p.stays[i].from / Hour:0.0}");
                foreach (var s in p.stays.Where(s => s.Walks))
                    if (Enumerable.Range(0, (s.path.Length - 1) * 4).Select(k => Vector3.Lerp(s.path[k / 4], s.path[k / 4 + 1], k % 4 * 0.25f)).Any(q => boxes.Exists(b => b.Holds(q + Vector3.up * 0.9f)))) bad.Add($"day {day} {p.name}: walks through a wall from {s.from / Hour:0.0} to {s.to / Hour:0.0}");
                LiveNow? was = null;
                for (float t = 0f; t < 24f * Hour; t += 0.5f)
                {
                    var n = a.life.Now(p, t);
                    if (n.seen && was is { seen: true } w && (n.at - w.at).magnitude > 1.7f) bad.Add($"day {day} {p.name}: jumps {(n.at - w.at).magnitude:0.0} m at {t / Hour:0.00}, {w.stay.post?.place ?? "walking"} to {n.stay.post?.place ?? "walking"}");
                    if (n.seen && boxes.Exists(b => b.Holds(n.at + Vector3.up * 0.9f))) bad.Add($"day {day} {p.name}: in a wall at {t / Hour:0.0}");
                    was = n;
                }
            }
        }
        Assert.IsEmpty(bad, $"{bad.Count}\n" + string.Join("\n", bad.Take(25)));
    }

    [Test]
    public void OneLineIsSungByEverybodyAndOnceMore()
    {
        var a = On(14);
        var song = FireSong.OneLine(OldSong.Lines.Length - 1);
        Assert.IsTrue(song.lines.All(l => l.sung && !l.alone));
        Assert.AreEqual(2, song.lines.Length);
        var fire = new FireSung(a.life, a.Flames(NewHomeAlive.SongFrom), 1);
        float from = a.SecondsAt(NewHomeAlive.SongFrom), mid = from + (song.lines[1].from + song.lines[1].to) * 0.5f;
        fire.Begins(song, from);
        int sing = Enumerable.Range(0, 24).Count(i => Enumerable.Range(-8, 17).Any(k => fire.Voice(i, mid + 0.1f * k) > 0f));
        Assert.Greater(sing, 16);
    }
}
