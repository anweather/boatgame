// The great cities' people in their own clothes (#562, -city-clothes): every city's kept file is whole and made of its people's own figures, nobody is drawn at 30 m with more triangles than the plain figure they stand for, everybody has something to do whatever their day has them at, most with something in their hands, feet go as far as the body does and stay on the ground, and a city is not one person many times over.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityClothesTests
{
    const int PlainNear = 518, PlainThings = 96, PlainFar = 48;
    const int NearMost = 4150, MiddleMost = 1300;

    static readonly string[] cities = CityWardrobe.Cities;
    static readonly Dictionary<string, CityWardrobe> read = new();

    static CityWardrobe Of(string city)
    {
        lock (read)
        {
            if (!read.TryGetValue(city, out var w)) read[city] = w = new CityWardrobe(File.ReadAllBytes(Path.Combine(PeopleFiles.Shipped(), "..", "..", "Resources", CityWardrobe.Folder, city + ".bytes")));
            return w;
        }
    }

    static List<FolkAsked> Crowd(CityWardrobe w, CityStance stance, int many)
    {
        var all = new List<FolkAsked>();
        for (int i = 0; i < many; i++)
        {
            var age = i % 7 == 3 ? PersonAge.Child : i % 7 == 5 ? PersonAge.Old : PersonAge.Grown;
            all.Add(new FolkAsked { who = i, at = new Vector3(i % 10 * 2f, 0f, i / 10 * 2f), heading = Vector2.up, pace = stance is CityStance.Walking or CityStance.Carrying ? 0.9f : 0f, tall = age == PersonAge.Child ? 1.2f : 1.7f, age = age, stance = stance, thing = stance == CityStance.Carrying ? "work" : null });
        }
        return all;
    }

    [TestCaseSource(nameof(cities))]
    public void ACitysFileHoldsItsOwnOutfits(string city)
    {
        var w = Of(city);
        Assert.AreEqual(city, w.city);
        Assert.AreEqual(Directory.GetFiles(PeopleFiles.Shipped("Cities"), city + "-*.bytes").Length, w.builds.Count);
        foreach (var b in w.builds)
        {
            var kept = new PersonShape(b.name, File.ReadAllBytes(PeopleFiles.Shipped("Cities", b.name + ".bytes")));
            Assert.LessOrEqual(b.shapes[(int)FolkLevel.Middle].Triangles, kept.Triangles, b.name);
            Assert.That(b.shapes[(int)FolkLevel.Middle].Triangles, Is.InRange(700, MiddleMost), b.name);
            Assert.That(b.shapes[(int)FolkLevel.Near].Triangles, Is.InRange(2000, NearMost), b.name);
            Assert.Greater(b.shapes[(int)FolkLevel.Middle].colours.Intersect(kept.colours).Count(), kept.colours.Distinct().Count() / 2, b.name);
            Assert.Greater(b.shapes[(int)FolkLevel.Near].Triangles, kept.Triangles, b.name);
        }
    }

    [TestCaseSource(nameof(cities))]
    public void NobodyCostsMoreTrianglesFarOffThanThePlainFigure(string city)
    {
        foreach (var b in Of(city).builds)
        {
            Assert.LessOrEqual(b.shapes[(int)FolkLevel.Less].Triangles + ThingsInTown.Most, PlainNear, b.name);
            Assert.LessOrEqual(b.shapes[(int)FolkLevel.Far].Triangles, PlainFar, b.name);
        }
        Assert.AreEqual(FolkLevel.Less, CityFolk.LevelOf(30f, 0, FolkLevel.Middle));
        foreach (var act in CityActs.All)
            for (int other = 0; other < 2; other++)
                if (ThingsBaked.Thing(act, other) is var t && t != PersonThing.None) Assert.LessOrEqual(ThingsInTown.Far(t).Triangles, ThingsInTown.Most, t.ToString());
    }

    [TestCaseSource(nameof(cities))]
    public void EverybodyHasSomethingToDo(string city)
    {
        var w = Of(city);
        foreach (CityStance stance in System.Enum.GetValues(typeof(CityStance)))
        {
            var now = new List<FolkNow>();
            new CityFolk(w).Now(Crowd(w, stance, 100), 1000.0, new Vector3(100f, 0f, 100f), now);
            Assert.AreEqual(100, now.Count);
            foreach (var f in now)
            {
                Assert.IsTrue(CityActs.All.Contains(f.now.act), f.now.act.name + " is not baked");
                Assert.AreEqual(stance is CityStance.Walking or CityStance.Carrying, f.now.act.posture == Posture.Go, f.now.act.name);
            }
            if (stance == CityStance.Carrying) Assert.Greater(now.Count(f => f.now.act.thing != PersonThing.None || CityActs.HasHat(w.builds[f.build], f.now.act) && w.builds[f.build].loaded), 95);
        }
    }

    [TestCaseSource(nameof(cities))]
    public void ACityIsNotOnePersonManyTimesOver(string city)
    {
        var w = Of(city);
        var now = new List<FolkNow>();
        new CityFolk(w).Now(Crowd(w, CityStance.Standing, 100), 1000.0, new Vector3(100f, 0f, 100f), now);
        Assert.GreaterOrEqual(now.Select(f => f.build).Distinct().Count(), 7);
        Assert.GreaterOrEqual(now.Select(f => (f.build, f.look)).Distinct().Count(), 30);
        Assert.GreaterOrEqual(now.Select(f => f.now.act.name).Distinct().Count(), 8);
        Assert.Greater(w.builds.SelectMany(b => b.looks).Select(l => l.skin.r << 16 | l.skin.g << 8 | l.skin.b).Distinct().Count(), 30);
    }

    [Test]
    public void AStrangersTradeIsWorn()
    {
        var w = Of("chalk");
        Assert.That(Enumerable.Range(0, 200).Count(who => w.builds[CityActs.Outfit(w, who, PersonAge.Grown, "shepherd").build].outfit == "shepherd"), Is.InRange(140, 185));
        for (int who = 0; who < 40; who++)
        {
            Assert.AreEqual("child", w.builds[CityActs.Outfit(w, who, PersonAge.Child, "shepherd").build].outfit);
            Assert.AreEqual("elder", w.builds[CityActs.Outfit(w, who, PersonAge.Old, "shepherd").build].outfit);
            Assert.Less(CityActs.Outfit(w, who, PersonAge.Grown, "shepherd").look, CityWardrobe.Better);
            Assert.GreaterOrEqual(CityActs.Outfit(w, who, PersonAge.Grown, "shepherd", true).look, CityWardrobe.Better);
        }
    }

    [TestCaseSource(nameof(cities))]
    public void FeetStandOnTheGround(string city)
    {
        var w = Of(city);
        foreach (var b in w.builds.Take(4))
        {
            var acting = new PersonActing(w.moves);
            var bake = new CrowdBake(b.frame, acting, CityActs.All);
            var mesh = new CrowdMesh(b.shapes[(int)FolkLevel.Less]);
            foreach (var act in CityActs.All.Where(a => a.posture is Posture.Stand or Posture.Go))
                for (int k = 0; k < 6; k++)
                {
                    var one = CrowdDrawn.Of(bake, new LiveNow { seen = true, act = act, actTime = bake.clips[act].seconds * k / 6f, share = 1f, seat = PersonActing.SeatHigh }, Vector3.up, true);
                    float lowest = 9f;
                    for (int v = 0; v < mesh.Vertices; v++)
                    {
                        CrowdDrawn.Point(mesh, bake, one, v, out var at, out _);
                        lowest = Mathf.Min(lowest, at.y);
                    }
                    Assert.That(lowest, Is.InRange(act.move == "Chase" ? -0.07f : -0.06f, 0.05f), $"{b.name}, {act.name} at {k}/6");
                }
        }
    }

    [Test]
    public void AFootSetDownStaysWhereItIs()
    {
        var w = Of("chalk");
        var asked = Crowd(w, CityStance.Walking, 1);
        var folk = new CityFolk(w);
        var bakes = w.builds.ToDictionary(b => b.name, b => new CrowdBake(b.frame, new PersonActing(w.moves), new[] { PersonActs.Of("walking") }));
        var now = new List<FolkNow>();
        var stood = new List<float>();
        Vector3? was = null;
        for (int i = 0; i < 240; i++)
        {
            double world = 500.0 + i / 60.0;
            var p = asked[0];
            p.at = new Vector3(0f, 0f, (float)((world - 500.0) * p.pace));
            asked[0] = p;
            folk.Now(asked, world, Vector3.zero, now);
            var f = now[0];
            var b = w.builds[f.build];
            var rows = bakes[b.name].At(f.now.act, f.now.actTime);
            Vector3 Foot(int side)
            {
                Vector3 At(int row) => bakes[b.name].Bone(row, PersonBones.Foot(side)) is var (turn, place, _) ? turn * b.frame.joints[PersonBones.Foot(side)] + place : default;
                return f.now.at + f.now.Turned * Vector3.Lerp(At(rows.from), At(rows.to), rows.share) * f.size;
            }
            var low = Foot(0).y < Foot(1).y ? Foot(0) : Foot(1);
            if (was is { } from && Mathf.Abs(from.x - low.x) < 0.05f) stood.Add(Mathf.Abs(low.z - from.z) * 60f);
            was = low;
        }
        stood.Sort();
        Assert.Less(stood[stood.Count / 2], 0.35f, "metres a second a standing foot slides, in the middle");
    }

    [Test]
    public void TwoWhoStandTogetherTurnToEachOther()
    {
        var w = Of("salt");
        var two = Crowd(w, CityStance.Standing, 2);
        for (int i = 0; i < 2; i++)
        {
            var p = two[i];
            p.at = new Vector3(i * 1.2f, 0f, 0f);
            two[i] = p;
        }
        var now = new List<FolkNow>();
        new CityFolk(w).Now(two, 1000.0, new Vector3(100f, 0f, 100f), now);
        Assert.Greater(Mathf.DeltaAngle(0f, now[0].now.turn), 45f);
        Assert.Less(Mathf.DeltaAngle(0f, now[1].now.turn), -45f);
        Assert.IsTrue(now.All(f => f.now.looks != null || f.now.act.atWork));
    }

    [TestCase(CityStance.AtWork)]
    [TestCase(CityStance.Buying)]
    public void ARowIsNotARow(CityStance stance)
    {
        var w = Of("giant");
        var row = Crowd(w, stance, 10);
        var now = new List<FolkNow>();
        new CityFolk(w).Now(row, 1000.0, new Vector3(100f, 0f, 100f), now);
        Assert.Greater(now.Max(f => f.now.at.z) - now.Min(f => f.now.at.z), 0.25f);
        Assert.Greater(now.Max(f => f.now.turn) - now.Min(f => f.now.turn), 25f);
        Assert.IsTrue(now.Zip(row, (f, p) => (f.now.at - p.at).magnitude).All(m => m <= CityFolk.StepsBack + 0.05f));
    }

    [Test]
    public void TwoInWideHatsGiveEachOtherRoom()
    {
        var w = Of("stilt");
        var two = Crowd(w, CityStance.Standing, 2);
        for (int i = 0; i < 2; i++)
        {
            var p = two[i];
            p.at = new Vector3(i * 0.5f, 0f, 0f);
            two[i] = p;
        }
        var now = new List<FolkNow>();
        new CityFolk(w).Now(two, 1000.0, new Vector3(100f, 0f, 100f), now);
        Assert.Greater((now[0].now.at - now[1].now.at).magnitude, 0.8f);
    }

    [Test]
    public void TheNearestFewAreWholeAndALineIsCrossedOnce()
    {
        Assert.AreEqual(FolkLevel.Near, CityFolk.LevelOf(3f, 0, null));
        Assert.AreEqual(FolkLevel.Middle, CityFolk.LevelOf(3f, CityFolk.MostNear, null));
        Assert.AreEqual(FolkLevel.Middle, CityFolk.LevelOf(CityFolk.MiddleTo + 0.3f, 0, FolkLevel.Middle));
        Assert.AreEqual(FolkLevel.Less, CityFolk.LevelOf(CityFolk.MiddleTo + 0.3f, 0, FolkLevel.Less));
        Assert.AreEqual(FolkLevel.Far, CityFolk.LevelOf(100f, 0, null));
    }

    [Test]
    public void EverybodyIsDressedAndMovedWithNothingThrownAway()
    {
        var folk = new CityFolk(new CityWardrobe(System.IO.File.ReadAllBytes(CityFolkPosed.Kept("chalk"))));
        var asked = Enumerable.Range(0, 60).Select(k => new FolkAsked { who = k, at = new Vector3(k % 8, 0f, k / 8), heading = Vector2.up, tall = 1.7f, age = PersonAge.Grown, stance = k % 3 == 0 ? CityStance.Walking : CityStance.Standing, pace = k % 3 == 0 ? 1.2f : 0f }).ToList();
        var now = new List<FolkNow>();
        for (int k = 0; k < 100; k++) folk.Now(asked, 100.0 + k / 60.0, Vector3.zero, now);
        long was = System.GC.GetAllocatedBytesForCurrentThread();
        for (int k = 100; k < 400; k++) folk.Now(asked, 100.0 + k / 60.0, Vector3.zero, now);
        Assert.AreEqual(asked.Count, now.Count);
        Assert.Less(System.GC.GetAllocatedBytesForCurrentThread() - was, 2000);
    }
}
