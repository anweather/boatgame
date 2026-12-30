// The great cities' people in the rain (#578): a cloak is cloth that lies close, falls in folds, moves with the step and the wind, lets nothing of the body through and is wettest on the shoulders; it is put on in some seconds one can watch and taken off again; whoever waits under a roof waits and whoever runs holds something over the head; and a foot is round before and behind, with no point sticking out.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeopleInRainTests
{
    static readonly string[] cities = CityWardrobe.Cities;
    static readonly Dictionary<string, CityWardrobe> read = new();
    static readonly Dictionary<string, CloakBake> cloaks = new();
    static readonly string[] worn = { "walking", "listening, standing", "talking, standing", "hands on the hips, standing", "sweeping", "carrying a basket", "in town: Hand, Pail" };

    const int FewFaces = 5;

    static CityWardrobe Of(string city)
    {
        lock (read)
        {
            if (!read.TryGetValue(city, out var w)) read[city] = w = new CityWardrobe(File.ReadAllBytes(Path.Combine(PeopleFiles.Shipped(), "..", "..", "Resources", CityWardrobe.Folder, city + ".bytes")));
            return w;
        }
    }

    static CloakBake Cloak(CityWardrobe w, CityWardrobe.Build b)
    {
        lock (cloaks)
        {
            if (cloaks.TryGetValue(b.name, out var c)) return c;
            cloaks[b.name] = c = new CloakBake(b, w.moves);
            foreach (string act in worn) c.Add(PersonActs.Of(act));
            return c;
        }
    }

    static Vector3[] Cloth(CloakBake c, PersonAct act, float t)
    {
        var r = c.At(act, t);
        return Enumerable.Range(0, CloakLaid.Points).Select(i => (Vector3)c.Point(r.from, i)).ToArray();
    }

    static bool Crosses(int[] faces, Vector3[] at, Vector3 from, Vector3 ray)
    {
        for (int f = 0; f < faces.Length; f += 3)
        {
            Vector3 a = at[faces[f]], u = at[faces[f + 1]] - a, v = at[faces[f + 2]] - a, p = Vector3.Cross(ray, v);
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
    public void NothingOfTheBodyComesThroughACloak(string city)
    {
        var w = Of(city);
        var sheet = CloakLaid.Faces(1);
        foreach (var b in w.builds)
        {
            var body = b.shapes[(int)FolkLevel.Middle];
            var shown = b.Shows((int)FolkLevel.Middle, true);
            var acting = new PersonActing(w.moves);
            var pose = new PersonPose(b.frame);
            int through = 0, seen = 0;
            foreach (string name in worn)
            {
                var act = PersonActs.Of(name);
                var c = Cloak(w, b);
                float t = 0.4f;
                var clip = c.At(act, t);
                acting.Lay(pose, act, t);
                var laid = body.Laid(pose, body.points);
                var cloth = Cloth(c, act, t);
                foreach (int f in shown)
                {
                    if (body.bones[body.corners[f * 3] * 4] is not (>= PersonBones.Spine and <= 14)) continue;
                    var p = (laid[body.corners[f * 3]] + laid[body.corners[f * 3 + 1]] + laid[body.corners[f * 3 + 2]]) / 3f;
                    var hub = pose.at[PersonBones.UpperChest];
                    if (p.y > pose.at[PersonBones.Neck].y - 0.05f || p.y < pose.at[PersonBones.Hips].y) continue;
                    seen++;
                    Vector3 from = new(hub.x, p.y, hub.z), ray = p - from;
                    if (ray.magnitude > 0.05f && Crosses(sheet, cloth, from, ray)) through++;
                }
            }
            Assert.Greater(seen, 40, b.name);
            Assert.Less(through, FewFaces * worn.Length, $"{b.name}: {through} of {seen} faces still drawn stand outside the cloak");
        }
    }

    [TestCaseSource(nameof(cities))]
    public void ACloakIsNoBarrel(string city)
    {
        var w = Of(city);
        foreach (var b in w.builds)
        {
            float k = b.frame.share;
            var cloth = Cloth(Cloak(w, b), PersonActs.Of("listening, standing"), 1f);
            Assert.Less(cloth.Max(p => p.x) - cloth.Min(p => p.x), 0.88f * k, b.name + " is as wide as a door");
            int hem = (CloakLaid.Down - 1) * CloakLaid.Columns, folds = 0;
            for (int i = 1; i + 1 < CloakLaid.Columns; i++)
            {
                Vector3 mean = (cloth[hem + i - 1] + cloth[hem + i + 1]) * 0.5f;
                if ((cloth[hem + i] - mean).magnitude > 0.008f * k) folds++;
            }
            Assert.GreaterOrEqual(folds, 7, b.name + " hangs with no fold");
            Assert.That(cloth[hem..].Average(p => p.y), Is.InRange(b.frame.joints[PersonBones.Shin(0)].y * 0.8f, b.frame.joints[PersonBones.Hips].y * 0.95f), b.name);
        }
    }

    [TestCase("salt")]
    [TestCase("fjord")]
    public void TheHemGoesWithTheStepAndWithTheWind(string city)
    {
        var w = Of(city);
        foreach (var b in w.builds.Where(b => b.age == PersonAge.Grown))
        {
            var c = Cloak(w, b);
            var walk = PersonActs.Of("walking");
            int hem = (CloakLaid.Down - 1) * CloakLaid.Columns;
            var steps = Enumerable.Range(0, 12).Select(i => Cloth(c, walk, walk.seconds * i / 12f)).ToArray();
            float most = Enumerable.Range(hem, CloakLaid.Columns).Max(p => steps.Max(s => s[p].z) - steps.Min(s => s[p].z)), top = Enumerable.Range(0, CloakLaid.Columns).Max(p => steps.Max(s => s[p].z) - steps.Min(s => s[p].z));
            Assert.Greater(most, 0.05f, b.name);
            Assert.Less(top, most, b.name);
            var one = new CloakOne { now = c.At(walk, 0.2f), share = 1f, wind = new Vector3(0.7f, 0f, 0f), clock = 3f };
            var still = one;
            still.wind = Vector3.zero;
            float Goes(int p) => (CloakDrawn.Point(c, one, p) - CloakDrawn.Point(c, still, p)).x;
            Assert.Greater(Enumerable.Range(hem, CloakLaid.Columns).Max(Goes), 0.15f, b.name);
            Assert.AreEqual(0f, Goes(3), 1e-5f);
        }
    }

    [TestCaseSource(nameof(cities))]
    public void ACloakIsWettestOnTheShoulders(string city)
    {
        var w = Of(city);
        float Light(Color32 c) => c.r + c.g + c.b;
        for (int b = 0; b < w.builds.Count; b++)
        {
            Assert.Less(Light(w.cloaks.Painted(b, 1, 0, 2)), 0.8f * Light(w.cloaks.Painted(b, 1, CloakSheet.Tones - 1, 2)), w.builds[b].name);
            Assert.Less(Light(w.cloaks.Painted(b, 1, CloakSheet.Tones - 1, CityCloaks.WetSteps - 1)), Light(w.cloaks.Painted(b, 1, CloakSheet.Tones - 1, 0)));
            Assert.AreEqual(CloakSheet.Squares * CityWardrobe.Looks * CityCloaks.WetSteps, w.cloaks.Picture(b).Length);
        }
    }

    static FolkAsked Somebody(CityStance stance, int who = 5) => new() { who = who, heading = Vector2.up, tall = 1.7f, age = PersonAge.Grown, stance = stance, pace = stance == CityStance.Walking ? 1.2f : 0f, keeps = stance != CityStance.Walking };

    static int Dry(FolkWeather rain) => Enumerable.Range(0, 200).First(i => !rain.GoesUnder(i) && rain.Cloaked(i));

    [TestCase(CityStance.Standing)]
    [TestCase(CityStance.Walking)]
    public void ACloakIsPutOnWhileOneLooksAndTakenOffAfter(CityStance stance)
    {
        var w = Of("salt");
        var folk = new CityFolk(w);
        var rain = new FolkWeather { rain = 0.7f };
        var all = new List<FolkAsked> { Somebody(stance, Dry(rain)) };
        var now = new List<FolkNow>();
        var on = new List<(double at, float donned, PersonAct act)>();
        int changes = 0;
        bool was = false;
        for (int i = 0; i < 60 * 12; i++)
        {
            double world = 700.0 + i / 60.0;
            var p = all[0];
            p.at = new Vector3(0f, 0f, p.pace * i / 60f);
            all[0] = p;
            folk.weather = i > 60 ? rain : default;
            folk.Now(all, world, new Vector3(50f, 0f, 0f), now);
            if (now[0].cloaked != was) changes++;
            was = now[0].cloaked;
            if (now[0].cloaked) on.Add((world, now[0].donned, now[0].now.act));
        }
        Assert.AreEqual(1, changes);
        double took = on.First(o => o.donned >= 1f).at - on[0].at;
        Assert.That(took, Is.InRange(2.0, 5.5), "seconds to put it on");
        Assert.AreEqual(HandJob.Dons, on[0].act.hands);
        Assert.AreNotEqual(HandJob.Dons, on[^1].act.hands);
        for (int i = 1; i < on.Count; i++) Assert.GreaterOrEqual(on[i].donned, on[i - 1].donned - 1e-4f);
        if (stance == CityStance.Walking) return;
        folk.weather = default;
        for (int i = 0; i < 60 * 6; i++) folk.Now(all, 712.0 + i / 60.0, new Vector3(50f, 0f, 0f), now);
        Assert.IsFalse(now[0].cloaked);
    }

    [Test]
    public void WhileItIsPutOnTheClothGoesOverTheHead()
    {
        var w = Of("salt");
        foreach (var b in w.builds.Where(b => b.age == PersonAge.Grown).Take(3))
        {
            var c = new CloakBake(b, w.moves);
            var act = ActsInRain.On(RainDeed.Dons);
            c.Add(act);
            float eyes = b.frame.EyeHeight;
            Assert.Less(Cloth(c, act, 0f).Max(p => p.y), eyes * 0.85f, b.name + " begins with it in the hands");
            Assert.Greater(Enumerable.Range(0, 20).Max(i => Cloth(c, act, act.seconds * i / 20f).Max(p => p.y)), eyes, b.name);
            var last = Cloth(c, act, act.seconds);
            Assert.Greater(last.Where(p => p.z < -0.05f).Count(), CloakLaid.Points / 4, b.name + " ends with it on the back");
            Assert.Less(last.Max(p => p.y), b.frame.joints[PersonBones.Head].y + 0.05f, b.name);
        }
    }

    [Test]
    public void WhoWaitsWaitsAndWhoRunsHoldsSomethingOver()
    {
        var w = Of("chalk");
        var folk = new CityFolk(w) { weather = new FolkWeather { rain = 0.7f } };
        var all = Enumerable.Range(0, 60).Select(i => new FolkAsked { who = i, at = new Vector3(i * 0.7f, 0f, 0f), heading = Vector2.up, tall = 1.7f, age = PersonAge.Grown, stance = i < 30 ? CityStance.Standing : CityStance.Walking, pace = i < 30 ? 0f : 2.7f, under = i < 30, dashes = i >= 30 }).ToList();
        var now = new List<FolkNow>();
        folk.Now(all, 900.0, new Vector3(100f, 0f, 100f), now);
        Assert.GreaterOrEqual(now.Take(30).Select(f => f.now.act).Distinct().Count(), 5);
        Assert.IsTrue(now.Take(30).All(f => !f.cloaked && f.now.act.posture == Posture.Stand));
        Assert.That(now.Skip(30).Count(f => f.now.act.hands == HandJob.Over), Is.InRange(8, 24));
        Assert.IsTrue(now.Skip(30).All(f => f.now.act.move == "Chase"));
        Assert.IsTrue(now.All(f => CityActs.All.Contains(f.now.act)));
    }

    [TestCaseSource(nameof(cities))]
    public void AFootIsRoundBeforeAndBehind(string city)
    {
        foreach (var b in Of(city).builds)
        {
            var s = b.shapes[(int)FolkLevel.Middle];
            for (int side = 0; side < 2; side++)
            {
                int foot = PersonBones.Foot(side), toes = PersonBones.Toes(side);
                Vector3 ankle = b.frame.joints[foot], way = b.frame.joints[toes] - ankle;
                way.y = 0f;
                way.Normalize();
                var at = Enumerable.Range(0, s.Triangles).SelectMany(f => Enumerable.Range(f * 3, 3)).Select(c => s.corners[c]).Distinct().Where(i => s.bones[i * 4] == foot || s.bones[i * 4] == toes).Select(i => s.points[i] - ankle).Where(p => p.y < -ankle.y * 0.45f).Select(p => (along: Vector3.Dot(p, way), side: Vector3.Dot(p, new Vector3(way.z, 0f, -way.x)))).ToArray();
                float nose = at.Max(p => p.along), length = nose - at.Min(p => p.along), wide = at.Max(p => p.side) - at.Min(p => p.side);
                var front = at.Where(p => p.along > nose - 0.12f * length).ToArray();
                Assert.Greater(front.Max(p => p.side) - front.Min(p => p.side), 0.22f * wide, $"{b.name}: a claw before");
                Assert.That(length / wide, Is.InRange(1.6f, 4f), b.name);
            }
        }
    }
}
