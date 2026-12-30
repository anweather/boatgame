// The great cities' people alive (#566): the nearest blink and move their mouths when they speak; a tool comes down on what it works at and nothing goes into the ground; a cloak is put on in the rain and taken off after; no two of one cut stand side by side; and none of it costs somebody at 30 m more than the plain figure did.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeopleAliveTests
{
    const int PlainAtWork = 518 + 96;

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

    [TestCaseSource(nameof(cities))]
    public void ANearFaceCanBlinkAndSpeak(string city)
    {
        foreach (var b in Of(city).builds)
        {
            var near = b.shapes[(int)FolkLevel.Near];
            var mesh = new CrowdMesh(near);
            foreach (string face in FolkFace.Shapes)
            {
                Assert.Greater(mesh.Moves(near, face).Count(v => ((Vector3)v).sqrMagnitude > 1e-7f), 10, b.name + " " + face);
                Assert.IsFalse(b.shapes[(int)FolkLevel.Middle].shapes.ContainsKey(face), b.name);
            }
        }
    }

    [Test]
    public void TheyBlinkAndOnlyASpeakersMouthMoves()
    {
        FolkFace quiet = new(3), speaks = new(3), another = new(4);
        int shut = 0, open = 0, apart = 0;
        for (int i = 0; i < 1800; i++)
        {
            double world = 200.0 + i / 60.0;
            Vector3 q = quiet.Step(world, false), s = speaks.Step(world, true), a = another.Step(world, true);
            if (q.x > 0.9f) shut++;
            Assert.Less(q.y + q.z, 0.02f);
            if (s.y + s.z > 0.25f) open++;
            if (Mathf.Abs(s.y - a.y) > 0.15f) apart++;
            for (int k = 0; k < 3; k++) Assert.That(s[k], Is.InRange(0f, 1f));
        }
        Assert.That(shut, Is.InRange(10, 180), "frames of 1800 with the lids shut");
        Assert.Greater(open, 400);
        Assert.Greater(apart, 200);
    }

    static (Vector3 low, Vector3 ahead) Tool(PersonPose pose, PersonAct act)
    {
        var (at, turn) = PersonThings.At(act.thing, pose, act, false);
        var all = PersonThings.Of(act.thing).points.Select(p => (at + turn * p * pose.frame.share) / pose.frame.share).ToArray();
        return (all.OrderBy(p => p.y).First(), all.OrderByDescending(p => p.z).First());
    }

    static IEnumerable<(PersonPose pose, float t)> Through(CityWardrobe w, CityWardrobe.Build b, PersonAct act)
    {
        var acting = new PersonActing(w.moves);
        var pose = new PersonPose(b.frame);
        for (int k = 0; k < 40; k++)
        {
            acting.Lay(pose, act, acting.SecondsOf(act) * k / 40f);
            yield return (pose, k / 40f);
        }
    }

    [TestCaseSource(nameof(cities))]
    public void AHammerComesDownOnWhatItWorksAt(string city)
    {
        var w = Of(city);
        var act = PersonActs.Of("hammering");
        foreach (var b in w.builds.Where(b => b.age == PersonAge.Grown))
        {
            var lowest = Through(w, b, act).Select(p => Tool(p.pose, act).low).OrderBy(p => p.y).First();
            Assert.That(lowest.y, Is.InRange(WorkStands.Strikes - 0.05f, WorkStands.Strikes + 0.05f), b.name);
            Assert.That(lowest.z, Is.InRange(0.5f, 0.95f), b.name);
            Assert.Less(Mathf.Abs(lowest.x), 0.12f, b.name);
        }
    }

    [TestCase("chalk")]
    [TestCase("fjord")]
    public void ARakeAndABroomStayOnTheGround(string city)
    {
        var w = Of(city);
        foreach (var act in new[] { ActsInTown.On(TownHold.Raking, PersonThing.HayRake), PersonActs.Of("sweeping") })
            foreach (var b in w.builds.Where(b => b.age == PersonAge.Grown))
                foreach (var (pose, t) in Through(w, b, act))
                    Assert.That(Tool(pose, act).low.y, Is.InRange(-0.07f, 0.1f), $"{b.name} {act.name} at {t}");
    }

    [Test]
    public void WhatIsWorkedAtCostsLittleAndStandsOnTheGround()
    {
        foreach (string city in cities)
            foreach (WorkStand s in System.Enum.GetValues(typeof(WorkStand)))
            {
                if (s == WorkStand.None) continue;
                var shape = WorkStands.Shape(s, Of(city).cloaks);
                Assert.LessOrEqual(shape.Triangles, WorkStands.Most, s.ToString());
                Assert.That(shape.points.Min(p => p.y), Is.InRange(-0.031f, 0.001f), s.ToString());
                Assert.IsTrue(shape.colours.All(c => System.Array.IndexOf(PersonThings.Colours, c) >= 0));
                Assert.Greater(shape.points.Where(p => p.y is > 0.3f and < 1.6f).Select(p => new Vector2(p.x, p.z).magnitude).DefaultIfEmpty(1f).Min(), 0.2f, s + " stands in its worker");
            }
        Assert.LessOrEqual(CityWardrobe.Less + ThingsInTown.Most + WorkStands.Most, PlainAtWork);
    }

    static List<FolkAsked> Row(PersonAge age, CityStance stance, int many, float apart = 1.5f) => Enumerable.Range(0, many).Select(i => new FolkAsked { who = i, at = new Vector3(i % 4 * apart, 0f, i / 4 * apart), heading = Vector2.up, tall = 1.7f, age = age, stance = stance }).ToList();

    static List<FolkNow> Now(CityWardrobe w, List<FolkAsked> all, FolkWeather weather)
    {
        var now = new List<FolkNow>();
        new CityFolk(w) { weather = weather }.Now(all, 1000.0, new Vector3(100f, 0f, 100f), now);
        return now;
    }

    [TestCaseSource(nameof(cities))]
    public void ACloakIsWornInTheRainAndLeftAtHomeInTheSun(string city)
    {
        var w = Of(city);
        var all = Row(PersonAge.Grown, CityStance.Standing, 60, 4f);
        Assert.IsFalse(Now(w, all, default).Any(f => f.cloaked || f.hooded));
        var first = Now(w, all, new FolkWeather { rain = 0.15f });
        Assert.That(first.Count(f => f.cloaked), Is.InRange(5, 50));
        foreach (var f in Now(w, all, new FolkWeather { rain = 0.8f }))
        {
            Assert.IsTrue(f.cloaked);
            Assert.IsFalse(f.hooded && f.hat, w.builds[f.build].name);
            Assert.IsTrue(f.hooded || f.hat && (w.builds[f.build].broad || w.builds[f.build].loaded), w.builds[f.build].name + " gets a wet head");
        }
        var windy = Now(w, all, new FolkWeather { wind = 0.7f });
        Assert.That(windy.Count(f => f.cloaked), Is.InRange(10, 55));
        Assert.IsFalse(windy.Any(f => f.hooded));
        foreach (var b in w.builds)
        {
            Assert.LessOrEqual(b.cloak.Triangles, 190, b.name);
            Assert.LessOrEqual(b.shapes[(int)FolkLevel.Cloaked].Triangles, CityWardrobe.Less, b.name + " costs more in the rain");
        }
        foreach (var f in Now(w, all, new FolkWeather { rain = 0.8f })) Assert.AreEqual(w.builds[f.build].loaded && f.hat ? FolkLevel.Less : FolkLevel.Cloaked, f.Drawn(FolkLevel.Less, w.builds[f.build]), w.builds[f.build].name);
    }

    [TestCaseSource(nameof(cities))]
    public void LittleOfTheShouldersComesThroughACloak(string city)
    {
        var w = Of(city);
        foreach (var b in w.builds)
        {
            var acting = new PersonActing(w.moves);
            var pose = new PersonPose(b.frame);
            int through = 0, seen = 0;
            foreach (string name in new[] { "walking", "listening, standing", "talking, standing" })
            {
                acting.Lay(pose, PersonActs.Of(name), 0.3f);
                var body = b.shapes[(int)FolkLevel.Middle];
                var laid = body.Laid(pose, body.points);
                var cloak = b.cloak.Laid(pose, b.cloak.points);
                Vector3 hub = pose.at[PersonBones.UpperChest];
                for (int i = 0; i < laid.Length; i++)
                {
                    if (body.bones[i * 4] is not (11 or 12 or 13 or 14 or 15 or 18) || body.weights[i * 4] < 128) continue;
                    var from = new Vector3(hub.x, laid[i].y, hub.z);
                    var ray = laid[i] - from;
                    if (ray.magnitude < 0.05f || Vector3.Dot(ray.normalized, Vector3.forward) > 0.5f || laid[i].y > pose.at[PersonBones.Neck].y - 0.04f) continue;
                    seen++;
                    if (Crosses(b.cloak, cloak, from, ray)) through++;
                }
            }
            Assert.Greater(seen, 40, b.name);
            Assert.Less(through, seen * 0.12f, $"{b.name}: {through} of {seen} points of the shoulders outside the cloak");
        }
    }

    static bool Crosses(PersonShape shape, Vector3[] at, Vector3 from, Vector3 ray)
    {
        for (int f = 0; f < shape.Triangles; f++)
        {
            if (shape.parts[f] == PersonPiece.Hat) continue;
            Vector3 a = at[shape.corners[f * 3]], u = at[shape.corners[f * 3 + 1]] - a, v = at[shape.corners[f * 3 + 2]] - a, p = Vector3.Cross(ray, v);
            float det = Vector3.Dot(u, p);
            if (Mathf.Abs(det) < 1e-9f) continue;
            var s = from - a;
            float x = Vector3.Dot(s, p) / det;
            var q = Vector3.Cross(s, u);
            float y = Vector3.Dot(ray, q) / det, t = Vector3.Dot(v, q) / det;
            if (x >= 0f && y >= 0f && x + y <= 1f && t > 0f && t < 0.97f) return true;
        }
        return false;
    }

    [TestCaseSource(nameof(cities))]
    public void NoTwoOfOneCutStandSideBySide(string city)
    {
        var w = Of(city);
        var all = Enumerable.Range(0, 200).Select(i => new FolkAsked { who = i, at = new Vector3(120f * Seeded.Unit(i, 1), 0f, 120f * Seeded.Unit(i, 2)), heading = Vector2.up, tall = 1.7f, age = i % 9 == 0 ? PersonAge.Old : PersonAge.Grown, stance = CityStance.Standing }).ToList();
        var cuts = FolkCut.Handed(w, new[] { all });
        Assert.AreEqual(200, cuts.Count);
        int Alike(System.Func<FolkAsked, FolkCut> of) => all.Sum(p => all.Count(q => q.who > p.who && (q.at - p.at).magnitude < FolkCut.Apart && of(q).build == of(p).build && of(q).bare == of(p).bare));
        Assert.AreEqual(0, Alike(p => cuts[p.who]), "pairs of one cut within 6 m");
        Assert.Greater(Alike(p => FolkCut.Of(w, p)), 10);
        Assert.AreEqual(cuts[7].build, FolkCut.Handed(w, new[] { all })[7].build);
    }

    [Test]
    public void WhoeverWorksStaysAtOneThingAndWithNoRoomDoesAnother()
    {
        var w = Of("chalk");
        var all = Row(PersonAge.Grown, CityStance.AtWork, 40);
        for (int i = 0; i < all.Count; i++)
        {
            var p = all[i];
            p.trade = i % 2 == 0 ? "framer" : "grower";
            all[i] = p;
        }
        var folk = new CityFolk(w);
        List<FolkNow> first = new(), later = new();
        folk.Now(all, 1000.0, Vector3.one * 100f, first);
        folk.Now(all, 1100.0, Vector3.one * 100f, later);
        for (int i = 0; i < all.Count; i++)
        {
            Assert.AreEqual(first[i].now.act, later[i].now.act);
            if (first[i].stand != WorkStand.None) Assert.AreEqual(new Vector2(all[i].at.x, all[i].at.z), new Vector2(later[i].now.at.x, later[i].now.at.z));
        }
        Assert.Greater(first.Count(f => f.stand != WorkStand.None), 20);
        Assert.IsTrue(Now(w, all.ConvertAll(p => { p.cramped = true; return p; }), default).All(f => f.stand == WorkStand.None));
    }

    static string Assets => Path.Combine(PeopleFiles.Shipped(), "..", "..");

    static LighterFolk Lighter => new(File.ReadAllBytes(Path.Combine(Assets, "Resources", LighterFolk.File + ".bytes")));

    static IEnumerable<(string name, string far, string whole, PersonFrame frame)> InVillagesAndTheCastle()
    {
        string castle = Path.Combine(Assets, "Resources", "CastleFolk");
        foreach (var (far, whole, bodies) in new[] { (PeopleFiles.Shipped("Crowd"), PeopleFiles.Shipped("Whole"), PeopleFiles.Shipped("bodies.txt")), (Path.Combine(castle, "Far"), Path.Combine(castle, "Near"), Path.Combine(castle, "bodies.txt")) })
        {
            var frames = PersonFrame.Read(File.ReadAllText(bodies));
            foreach (string path in Directory.GetFiles(far, "*.bytes")) yield return (Path.GetFileNameWithoutExtension(path), path, Path.Combine(whole, Path.GetFileName(path)), frames[Path.GetFileNameWithoutExtension(path)]);
        }
    }

    [Test]
    public void AVillagerAndTheCastlesPeopleHaveALightFigureInTheirOwnColours()
    {
        var lighter = Lighter;
        foreach (var (name, far, _, _) in InVillagesAndTheCastle())
        {
            var two = lighter.Of(name);
            Assert.IsNotNull(two, name + ": pack again with peopleposed less");
            Assert.LessOrEqual(two.Value.less.Triangles, CityWardrobe.Less, name);
            Assert.LessOrEqual(two.Value.afar.Triangles, 48, name);
            var own = new PersonShape(name, File.ReadAllBytes(far));
            Assert.Greater(own.Triangles, 3 * two.Value.less.Triangles, name);
            foreach (var part in new[] { PersonPiece.Skin, PersonPiece.Upper }) Assert.IsTrue(two.Value.less.parts.Contains(part) || !own.parts.Contains(part), name + " lost its " + part);
        }
    }

    [Test]
    public void TheirBootsStandOnTheGround()
    {
        var lighter = Lighter;
        var moves = Of("chalk").moves;
        foreach (var (name, _, whole, frame) in InVillagesAndTheCastle())
        {
            var shape = new PersonShape(name, File.ReadAllBytes(whole));
            var acting = new PersonActing(moves);
            var pose = new PersonPose(frame);
            acting.Lay(pose, PersonActs.Of("listening, standing"), 0f);
            Assert.That(shape.Laid(pose, shape.points).Min(p => p.y) + lighter.SoleOf(name), Is.InRange(-0.008f, 0.012f), name);
        }
    }

    [Test]
    public void TheLighterFiguresShareThePictureOfColours()
    {
        var lighter = Lighter;
        var rows = new PeopleRows(File.ReadAllText(PeopleFiles.Shipped("people.txt")), "");
        var some = rows.All.Take(12).ToList();
        foreach (string model in some.Select(p => p.model).Distinct())
        {
            var shape = PeopleFiles.Shape(model);
            var two = lighter.Of(model).Value;
            var packed = new CrowdPacked(shape, rows, some, true, two.less, two.afar);
            Assert.AreEqual(shape.painted.Count + two.less.painted.Count + two.afar.painted.Count, packed.wide);
            Assert.AreEqual(packed.wide * packed.high, packed.colours.Length);
            Assert.IsTrue(packed.lighter.All(l => l.painted.All(uv => uv.x is > 0f and < 1f)));
            int v = 0, square = (int)(packed.lighter[0].painted[v].x * packed.wide);
            Assert.AreEqual(rows.Squares(some[packed.wearers[0]], two.less)[packed.lighter[0].mesh.squares[v]], packed.colours[square]);
        }
    }
}
