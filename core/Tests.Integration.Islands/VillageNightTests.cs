// The home village by night (HomeNights): from dusk to morning everybody is somewhere to be seen, a few late by the fire and at the dock's head, the rest each in a place of their own on a mat of their house, breathing, nobody in anybody, one mat of the walk-in hut left for the crew; they walk in and out by their doors on the floors and stairs that are there, never through a hearth, a wall or a sleeper, and a sleeper costs less to think of than one awake.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class VillageNightTests
{
    const int Day = 3;

    static HomeVillageAlive alive;
    static HomeFeet feet;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static bool madeWas;

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    static HomeVillageAlive Village(int day, DaySky sky = null)
    {
        var made = HomeVillageAlive.Of(IslandPlan.MakeHome(1), rows, frames, day, sky);
        made.NightLaid();
        return made;
    }

    [OneTimeSetUp]
    public void Made()
    {
        madeWas = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
        SlowSun.Use(new SlowSun(SlowSun.Asked));
        alive = Village(Day);
        feet = new HomeFeet(alive.plan, HomeVillageShapes.Of(alive.plan, null, false, false));
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        SlowSun.Use(SlowSun.None);
        HomeVillageLaid.Made = madeWas;
    }

    static List<LiveNow> At(HomeVillageAlive v, float hour) => v.life.people.Select(p => v.life.Now(p, v.SecondsAt(hour))).ToList();

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    [Test]
    public void FromDuskToMorningEverybodyIsToBeSeen([Values(0, 1, 2, 3, 4, 5)] int day)
    {
        var v = day == Day ? alive : Village(day);
        var gone = new List<string>();
        foreach (float hour in Enumerable.Range(0, 100).Select(k => 19.5f + k * 0.1f))
        {
            var now = At(v, hour % 24f);
            for (int i = 0; i < now.Count; i++)
                if (!now[i].seen && hour is > 21f and < 29f) gone.Add($"{v.life.people[i].name} at {hour % 24f:0.0}");
        }
        Assert.IsEmpty(gone);
        var late = At(v, 21.8f);
        TestContext.Out.WriteLine($"day {day}, 21.8: {late.Count(n => n.Abed)} abed, {late.Count(n => n.walks)} walking, up: {string.Join(", ", late.Select((n, i) => (n, i)).Where(x => !x.n.Abed).Select(x => v.life.people[x.i].name + " " + x.n.stay.post?.place))}");
        Assert.That(late.Count(n => !n.Abed), Is.InRange(3, 7), "a few are still up");
        Assert.AreEqual(2, late.Count(n => n.stay.post?.place == "dock late"), "two at the dock's head");
        Assert.IsTrue(At(v, 20.5f).Count(n => n.seen && n.walks) >= 3, "people are seen walking home");
        Assert.AreEqual(24, At(v, 2f).Count(n => n.Abed), "all abed at two");
        Assert.AreEqual(24, At(v, 23.99f).Count(n => n.Abed), "all abed at midnight");
    }

    [Test]
    public void WhoIsAwayAllDayIsInBedOnlyByNight()
    {
        var bed = new HomeBed { who = 3, toTheDoor = new List<Vector3> { Vector3.zero, Vector3.forward } };
        var stays = Nights.With(new List<LiveStay>(), bed, false, false, (a, b) => new List<Vector3>(), alive.secondsAnHour);
        var one = new LivePerson();
        one.stays.AddRange(stays);
        foreach (float hour in new[] { 0f, 3f, 5f, 20f, 23.9f }) Assert.IsTrue(one.StayAt(alive.SecondsAt(hour))?.post.abed, $"{hour}");
        foreach (float hour in new[] { 6f, 12f, 18f }) Assert.IsNull(one.StayAt(alive.SecondsAt(hour)), $"{hour}");
    }

    [Test]
    public void ByDayNobodyLiesInBed([Values(0, 1, 2, 3, 4, 5)] int day)
    {
        var v = day == Day ? alive : Village(day);
        var abed = new SortedSet<string>();
        for (float hour = 8f; hour < 18f; hour += 0.25f)
        {
            var now = At(v, hour);
            for (int i = 0; i < now.Count; i++)
                if (now[i].Abed) abed.Add($"{v.life.people[i].name} ({v.life.people[i].stays.Count} stays) {hour:0.00}");
        }
        Assert.IsEmpty(abed);
    }

    [Test]
    public void OnAWetEveningNobodyStaysOut()
    {
        var sky = new DaySky();
        for (int h = 19; h < 24; h++) sky.signs[h] = TalkSign.Rain;
        Assert.AreEqual(24, At(Village(Day, sky), 22f).Count(n => n.Abed));
    }

    [Test]
    public void EverybodyHasAPlaceOnAMatOfTheirOwnHouseAndOneIsLeftForTheCrew()
    {
        var beds = HomeNights.Beds(alive.plan);
        Assert.AreEqual(24, beds.Select(b => b.who).Distinct().Count());
        foreach (var b in beds)
        {
            var hut = alive.plan.huts[b.hut];
            Assert.Less(alive.plan.Beds(b.hut).Min(m => (m.at - Flat(b.at)).magnitude), HomeNights.Shares + 0.01f);
            Assert.AreEqual(hut.floor, b.at.y, 0.1f);
            foreach (var o in beds.Where(o => o != b)) Assert.Greater((o.at - b.at).magnitude, 0.44f, $"{b.who} beside {o.who}");
        }
        var kept = alive.plan.Beds(HomeVillageData.Kept);
        Assert.AreEqual(1, kept.Count(m => beds.All(b => (m.at - Flat(b.at)).magnitude > 0.45f)), "a mat of the walk-in hut is free");
    }

    [Test]
    public void EveryVillageOfTheSeedsHasMatsForAll([NUnit.Framework.Range(1, 12)] int seed)
    {
        Assert.AreEqual(24, HomeNights.Beds(HomeVillageLaid.PlanOf(IslandPlan.MakeHome(seed))).Count);
    }

    [Test]
    public void TheyGoInAndOutOnTheFloorsAndStairsThatAreThere()
    {
        var bad = new List<string>();
        foreach (var p in alive.life.people)
            foreach (var s in p.stays.Where((s, k) => s.Walks && (k > 0 && p.stays[k - 1].post is { abed: true } || k + 1 < p.stays.Count && p.stays[k + 1].post is { abed: true })))
            {
                Assert.That(s.Pace, Is.InRange(0.6f, 3.5f), p.name);
                foreach (var hut in alive.plan.huts)
                    for (float t = s.from; t < s.to; t += 0.1f)
                    {
                        var at = alive.life.Now(p, t).at;
                        bool within = hut.Outside(Flat(at)) < -0.1f, own = hut.index == HomeNights.SleepsAt(p.index);
                        if (within && !own) bad.Add($"{p.name} through {hut.name}");
                        if (!own || (Flat(at) - hut.Door).magnitude > 1.4f && !within) continue;
                        if (within && hut.HasHearth && (Flat(at) - hut.at).magnitude < 0.5f) bad.Add($"{p.name} in the hearth of {hut.name}");
                        var l = hut.Local(Flat(at));
                        if (Mathf.Abs(hut.Outside(Flat(at))) < 0.12f && Mathf.Abs(l.x) > 0.45f && (l.y > 0f || !within)) bad.Add($"{p.name} through a wall of {hut.name} at {l}");
                        feet.Stand(Flat(at), at.y + 0.25f);
                        if (Mathf.Abs(feet.body.at.y - at.y) > 0.22f) bad.Add($"{p.name} {at.y - feet.body.at.y:0.00} over {feet.on} at {hut.name} {l}, {alive.HourAt(t):0.0} h");
                    }
            }
        Assert.IsEmpty(bad.Distinct().ToList(), string.Join("\n", bad.Distinct().Take(30)));
    }

    [Test]
    public void NobodyWalksThroughASleeper()
    {
        var beds = HomeNights.Beds(alive.plan).ToDictionary(b => b.who);
        var bad = new List<string>();
        foreach (var p in alive.life.people)
            foreach (var s in p.stays.Where(s => s.Walks))
                for (float t = s.from; t < s.to; t += 0.1f)
                {
                    var at = alive.life.Now(p, t).at;
                    if ((Flat(at) - Flat(beds[p.index].at)).magnitude < 0.9f) continue;
                    foreach (var o in alive.life.people.Where(o => o != p && (o.stays.Exists(x => x.post is { abed: true } && t >= x.from && t < x.to))))
                        if (HomeIndoors.FromTheBody(beds[o.index], Flat(at)) < 0.15f) bad.Add($"{p.name} over {o.name} at {alive.HourAt(t):0.0}");
                }
        Assert.IsEmpty(bad.Distinct());
    }

    [Test]
    public void ASleeperLiesOnTheMatEyesShutAndBreathes()
    {
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        var acting = new PersonActing(moves);
        foreach (var p in alive.life.people)
        {
            float t = alive.SecondsAt(2f);
            var n = alive.life.Now(p, t);
            var pose = new PersonPose(p.frame);
            acting.Lay(pose, n.act, n.actTime, n.seat);
            float low = Enumerable.Range(0, PersonBones.Count).Min(b => pose.at[b].y), high = Enumerable.Range(0, PersonBones.Count).Max(b => pose.at[b].y);
            Assert.That(low, Is.InRange(-0.03f, 0.2f), p.name);
            Assert.Less(high, 0.6f, p.name);
            var body = new LiveBody(p, acting, 1);
            var stoodOver = new WayAside { sign = WaySign.Greet, signSince = 0.6f, signFor = 2f, looks = n.at + Vector3.up };
            for (int k = 0; k < 40; k++) body.Step(alive.life, t + k * 0.05f, 0.05f, n.at + Vector3.up, stoodOver);
            Assert.Greater(body.face[(int)FaceShape.Blink], 0.8f, p.name + "'s eyes are shut though one stands over them");
            Assert.IsFalse(body.Watches, p.name);
            Assert.AreNotEqual(pose.whole[PersonBones.Chest], new PersonPose(p.frame) is var then ? Laid(acting, then, n, 2f) : default, "breathes");
        }
    }

    static Quaternion Laid(PersonActing acting, PersonPose pose, LiveNow n, float later)
    {
        acting.Lay(pose, n.act, n.actTime + later, n.seat);
        return pose.whole[PersonBones.Chest];
    }

    [Test]
    public void ASleeperStirsAtARaisedHandAndNeverAnswers()
    {
        foreach (var n in At(alive, 2f)) Assert.AreEqual(TalkMood.Asleep, TalkShown.MoodOf(n, false, false));
        foreach (var n in At(alive, 2f)) Assert.AreEqual(WayWho.Fixed, LiveWay.Who(n, false), "and makes way for nobody");
    }

    static long Thinks(float hour)
    {
        alive.life.Again();
        long from = System.GC.GetAllocatedBytesForCurrentThread();
        for (int k = 0; k < 300; k++)
            foreach (var p in alive.life.people) alive.life.Now(p, alive.SecondsAt(hour) + k * 0.05f);
        return (System.GC.GetAllocatedBytesForCurrentThread() - from) / 300;
    }

    [Test]
    public void ASleeperCostsLessThanOneAwake()
    {
        long awake = Thinks(12.6f), abed = Thinks(2f);
        TestContext.Out.WriteLine($"where all 24 are and what they do: {awake} bytes a frame at noon, {abed} at two at night");
        Assert.Less(abed, awake / 2);
        var fire = new Vector3(alive.middle.x, 5f, alive.middle.y);
        List<CrowdLevel> Levels(Vector3 eye, float hour) => CrowdCost.Levels(At(alive, hour).Select(n => n.Abed ? CrowdCost.Abed((n.at - eye).magnitude) : (n.at - eye).magnitude).ToList());
        int byDay = Levels(fire, 12.6f).Count(l => l != CrowdLevel.None), byNight = Levels(fire, 2f).Count(l => l != CrowdLevel.None);
        var kept = HomeNights.Beds(alive.plan).First(b => b.hut == HomeVillageData.Kept).at + Vector3.up * 1.5f;
        TestContext.Out.WriteLine($"drawn from the fire: {byDay} at noon, {byNight} at two; whole bodies from beside a bed: {Levels(kept, 2f).Count(l => l == CrowdLevel.Whole)}");
        Assert.Less(byNight, byDay / 2);
        Assert.That(Levels(kept, 2f).Count(l => l == CrowdLevel.Whole), Is.InRange(3, 6));
    }

    [Test]
    public void ABlanketCoversWhoeverLiesUnderIt()
    {
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        var acting = new PersonActing(moves);
        foreach (var p in alive.life.people)
        {
            var n = alive.life.Now(p, alive.SecondsAt(2f));
            var pose = acting.Lay(new PersonPose(p.frame), n.act, n.actTime, n.seat);
            var over = PersonThings.Of(PersonThings.BlanketOver(n.act)).points.Select(q => q * p.frame.share).ToList();
            for (int b = PersonBones.Hips; b < PersonBones.Count; b++)
            {
                var at = pose.at[b];
                if (at.z < (PersonThings.BlanketFrom + 0.15f) * p.frame.share) continue;
                Assert.Greater(over.Where(q => new Vector2(q.x - at.x, q.z - at.z).magnitude < 0.13f).Max(q => q.y), at.y, $"{p.name}'s {PersonBones.Names[b]}");
            }
        }
    }

    [Test]
    public void ABlanketLiesOnTheMatAllRoundAndIsHighestAtTheHipOrTheShoulder([Values(PersonThing.Blanket, PersonThing.BlanketOnTheSide)] PersonThing which)
    {
        var cloth = PersonThings.Of(which);
        Assert.LessOrEqual(cloth.Triangles, 200);
        float foot = cloth.points.Max(q => q.z);
        Assert.Less(cloth.points.Where(q => q.z > foot - 0.05f).Max(q => q.y), 0.06f, "its end lies on the mat, no upright wall");
        for (float z = PersonThings.BlanketFrom + 0.05f; z < foot - 0.1f; z += 0.1f)
        {
            var here = cloth.points.Where(q => Mathf.Abs(q.z - z) < 0.12f).ToList();
            Assert.Less(here.OrderBy(q => q.x).First().y, 0.04f, $"the hem to the left at {z:0.0}");
            Assert.Less(here.OrderBy(q => q.x).Last().y, 0.04f, $"the hem to the right at {z:0.0}");
        }
        float High(float from, float to) => cloth.points.Where(q => q.z >= from && q.z <= to).Max(q => q.y);
        Assert.Greater(High(PersonThings.BlanketFrom, 0.3f), High(0.4f, 0.62f), "lower over the legs");
        Assert.Less(High(PersonThings.BlanketFrom, foot), which == PersonThing.Blanket ? 0.42f : 0.46f, "on the body, no tent over it");
        Assert.Less(High(0.3f, 0.62f), 0.38f, "low over the legs");
        var faces = Enumerable.Range(0, cloth.points.Count).GroupBy(i => cloth.points[i]);
        Assert.IsTrue(faces.All(g => g.All(i => Vector3.Dot(cloth.normals[i], cloth.normals[g.First()]) > 0.999f)), "lit as one cloth, not facet by facet");
        for (int t = 0; t < cloth.points.Count; t += 3)
            if (cloth.points[t].z > PersonThings.BlanketFrom + 0.3f) Assert.Greater(cloth.normals[t].y, 0.02f, "no face stands upright or hangs over");
    }
}
