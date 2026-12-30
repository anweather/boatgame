// A village's evening and its rain by the clock (#595): each comes from their door in time for supper, the last after the others sit, and goes in again; in a shower they run, wait and come back with no jump, a friend who looks at any one second sees what the others see since nothing is remembered; the fire is lit, dies down and is beaten down by rain and blown up again; and what a town's people do, when they come and where they run to is in its file, so that the game never works its plan out for it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TownMomentTests
{
    const float AnHour = 50f;

    static float Seconds(float hour) => hour * AnHour;

    static Vector3[] Line(Vector3 from, Vector3 to) => Enumerable.Range(0, 11).Select(i => Vector3.Lerp(from, to, i / 10f)).ToArray();

    static TownPerson One(int number, float comes = 17.5f, float goes = 21f, bool indoors = false) => new(new PlacePerson(new Vector3(10f, 2f, 0f), 90f, PlacePose.Floor, number))
    {
        does = "at supper: Sups, Floor", visit = new TownVisit(comes, goes, Line(new Vector3(0f, 1f, 0f), new Vector3(10f, 2f, 0f))), rain = new RainRun(Line(new Vector3(10f, 2f, 0f), new Vector3(10f, 2f, 12f)), 180f, false, indoors),
    };

    static TownMoment At(TownPerson p, float hour, RainOver rain) => TownMoment.Of(p, Seconds(hour), Seconds(hour), Seconds, rain);

    static RainOver Rain(float from, float until) => new(Seconds(from), Seconds(until));

    [Test]
    public void TheyComeFromTheirDoorSitAndGoIn()
    {
        var p = One(7);
        Assert.AreEqual(0f, At(p, 16.9f, RainOver.None).shown);
        Assert.AreEqual(TownStage.Comes, At(p, 17.45f, RainOver.None).stage);
        Assert.AreEqual(TownStage.There, At(p, 17.6f, RainOver.None).stage);
        Assert.AreEqual(TownStage.Goes, At(p, 21.05f, RainOver.None).stage);
        Assert.AreEqual(0f, At(p, 21.5f, RainOver.None).shown);
    }

    [Test]
    public void NobodyJumpsWhateverTheRainDoes()
    {
        foreach (bool indoors in new[] { false, true })
            foreach (var (from, until) in new[] { (18f, 19.5f), (17.2f, 18.4f), (20.6f, 21.4f), (18f, 18.05f), (20.9f, 40f), (17.45f, 17.6f) })
                for (int number = 0; number < 12; number++)
                {
                    var p = One(number, 17.5f, 21f, indoors);
                    TownMoment was = default;
                    bool waited = false;
                    for (float s = Seconds(16.5f); s < Seconds(23.5f); s += 0.25f)
                    {
                        var m = TownMoment.Of(p, s, s, Seconds, Rain(from, until));
                        waited |= m.stage == TownStage.Waits;
                        if (m.shown > 0f && was.shown > 0f) Assert.Less((m.at - was.at).magnitude, 0.25f * 3.2f + 0.05f, $"number {number} jumps at {s / AnHour:0.00} h, {was.stage} to {m.stage}, rain {from} to {until}");
                        else if (m.shown > 0f || was.shown > 0f) Assert.Less(m.shown + was.shown, 0.45f, $"number {number} pops at {s / AnHour:0.00} h, {was.stage} to {m.stage}, rain {from} to {until}");
                        was = m;
                    }
                    if (from == 18f && until == 19.5f && !indoors) Assert.IsTrue(waited);
                    if (until < 30f) Assert.AreEqual(0f, was.shown, "all are in by night");
                }
    }

    [Test]
    public void InTheRainNobodySitsAtTheirSoup()
    {
        for (int number = 0; number < 30; number++)
            for (float s = Seconds(18f) + RainRuns.LastLeaves; s < Seconds(19.5f); s += 3f)
                Assert.AreNotEqual(TownStage.There, TownMoment.Of(One(number), s, s, Seconds, Rain(18f, 19.5f)).stage);
    }

    [Test]
    public void AFriendWhoJoinsInMidShowerSeesTheSame()
    {
        var people = Enumerable.Range(0, 20).Select(n => One(n)).ToList();
        var rain = Rain(18f, 19.5f);
        for (float s = Seconds(18f); s < Seconds(19.8f); s += 7f)
            foreach (var p in people)
            {
                var seen = TownMoment.Of(p, s, s, Seconds, new RainOver(rain.from, s < rain.until ? double.PositiveInfinity : rain.until));
                var joins = TownMoment.Of(p, s, s, Seconds, rain);
                Assert.AreEqual((seen.stage, seen.at), (joins.stage, joins.at));
            }
    }

    [Test]
    public void TheFireIsLitDiesDownAndIsBeatenDownByRain()
    {
        SupperFire Fire(float hour, RainOver rain) => SupperFire.At(hour, Seconds(hour), rain);
        Assert.AreEqual(0f, Fire(16.7f, RainOver.None).flames);
        Assert.AreEqual(1f, Fire(18.5f, RainOver.None).flames);
        Assert.Less(Fire(21.3f, RainOver.None).flames, 0.3f);
        Assert.AreEqual(0f, Fire(22.5f, RainOver.None).flames);
        Assert.Greater(Fire(22.5f, RainOver.None).glow, 0.05f, "it glows under the ash");
        var rain = Rain(18.5f, 19.5f);
        var wet = Fire(18.5f + 20f / AnHour, rain);
        Assert.Greater(wet.hiss, 0.6f);
        Assert.Greater(wet.smoke, Fire(18.5f, RainOver.None).smoke * 2f);
        Assert.Less(Fire(19.4f, rain).flames, 0.2f);
        Assert.AreEqual(0f, Fire(19.45f, Rain(16f, 20f)).hiss, 1e-3f, "wood that is cold hisses no more");
        Assert.AreEqual(1f, Fire(18.2f + 60f / AnHour, Rain(17.8f, 18.2f)).flames, 1e-3f);
        float was = float.NaN;
        for (float h = 16f; h < 24f; h += 0.5f / AnHour)
        {
            var f = Fire(h, rain);
            foreach (float v in new[] { f.flames, f.glow, f.smoke, f.hiss }) Assert.That(v, Is.InRange(0f, 1f));
            if (!float.IsNaN(was)) Assert.Less(Mathf.Abs(f.flames - was), 0.08f);
            was = f.flames;
        }
    }

    [Test]
    public void WhatTheyDoIsReadFromTheFileAndThePlanIsNeverWorkedOut()
    {
        var place = new MadePlace("fjord-never", () => throw new InvalidOperationException("the plan was worked out"), () => throw new InvalidOperationException("the ground was worked out")).Peopled();
        var all = new IReadOnlyList<TownPerson>[] { new[] { One(3) }, new[] { One(4, float.NaN), One(5, 17f, 20f, true) }, Array.Empty<TownPerson>() };
        all[1][0].dry = true;
        var w = new TownPacked();
        TownFolkKept.Write(w, all);
        TownFolkKept.Write(w, new[] { new Supper(SupperKind.Fire, new Vector3(1f, 2f, 3f), 40f, 1.5f, 200) });
        byte[] bytes = w.Packed();
        var r = new TownPacked.Read(bytes, 0, bytes.Length);
        var again = TownFolkKept.Read(r);
        Assert.AreEqual(new Supper(SupperKind.Fire, new Vector3(1f, 2f, 3f), 40f, 1.5f, 200), TownFolkKept.Suppers(r).Single());
        Assert.IsTrue(again[1][0].dry && float.IsNaN(again[1][0].visit.comes) && again[1][1].rain.indoors);
        foreach (var (a, b) in all.SelectMany(h => h).Zip(again.SelectMany(h => h)))
        {
            Assert.AreEqual((a.does, a.visit.goes, a.rain.faces, a.rain.path.Length, a.visit.way.Length), (b.does, b.visit.goes, b.rain.faces, b.rain.path.Length, b.visit.way.Length));
            var asked = TownDress.Asked(b.who, TownFolkMade.Wears(place, b), false, 1);
            Assert.AreEqual("at supper: Sups, Floor", asked.act.name);
        }
    }

    [Test]
    public void ABowlComesToTheMouthAndTheLadleIsInThePot()
    {
        foreach (var act in ActsAtSupper.Rows().Select(a => PersonActs.Of(a.name))) Assert.IsTrue(CityActs.InTowns.Contains(act), act.name);
        for (int who = 0; who < 40; who++)
        {
            var eats = ActsAtSupper.On(SupperDeed.Sups, Posture.Floor);
            Assert.IsTrue(ActsAtSupper.Is(ActsAtSupper.Now(eats, who, 300.0 + who, 18f)));
            var full = ActsAtSupper.Now(eats, who, 300.0 + who, 20f);
            Assert.IsFalse(ActsAtSupper.Is(full));
            Assert.AreEqual(Posture.Floor, full.posture);
        }
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets"))) d = d.Parent;
        string told = File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Resources", SupperFood.File + ".txt"));
        foreach (string city in CityWardrobe.Cities)
            Assert.IsTrue(told.Split('\n').Any(l => l.StartsWith(city + "\t")), city + " has no supper of its own");
        foreach (string city in CityWardrobe.Cities)
            foreach (SupperLaid kind in Enum.GetValues(typeof(SupperLaid)))
                foreach (bool served in new[] { false, true })
                {
                    var s = SupperThings.Of(kind, SupperFood.Of(told, city), 5, served);
                    Assert.LessOrEqual(s.Triangles, SupperThings.Most, $"{city} {kind}");
                    Assert.IsTrue(s.colours.All(c => Array.IndexOf(PersonThings.Colours, c) >= 0));
                    Assert.IsTrue(s.points.All(p => p.y > -0.05f && p.y < 1.4f));
                }
    }

    [Test]
    public void TheRainBeganWhenItBeganWhoeverAsksAndWhenever()
    {
        static float Falls(double t) => t is >= 1003.0 and < 1100.0 ? 0.4f : t is >= 1000.0 and < 1003.0 ? 0.03f : t is >= 1100.0 and < 1104.0 ? 0.04f : 0f;
        var asked = new HashSet<(double, double)>();
        for (double t = 1003.0; t < 1103.5; t += 0.7) asked.Add(RainBegan.Of(Falls, t) is var r ? (r.from, r.until) : default);
        Assert.AreEqual(1, asked.Count, string.Join(" ", asked));
        Assert.AreEqual((1003.0, double.PositiveInfinity), asked.Single());
        for (double t = 1105.5; t < 1200.0; t += 1.3)
        {
            var r = RainBegan.Of(Falls, t);
            Assert.AreEqual((1003.0, 1104.0), (r.from, r.until), $"asked at {t}");
        }
        Assert.IsFalse(RainBegan.Of(Falls, 990.0).Any);
        Assert.IsFalse(RainBegan.Of(Falls, 1400.0).Any);
        Assert.AreEqual(1, Enumerable.Range(0, 40).Select(k => RainBegan.Of(_ => 0.5f, 6000.0 + k * 3.0).from).Distinct().Count(), "rain of an hour has one beginning too");
    }

    [Test]
    public void TwoPlayersFindTheSameShowerInTheWeatherItself()
    {
        var at = World.HomeCentre;
        var pace = PaceSettings.Default;
        var rain = RainBegan.At(1, at, pace, 0f);
        int showers = 0;
        for (double t = 3000.0; t < 14000.0 && showers < 2; t += 20.0)
        {
            if (rain(t) < 0.2f) continue;
            showers++;
            var one = RainBegan.Of(rain, t);
            var other = RainBegan.Of(RainBegan.At(1, at, pace, 0f), t + 11.0);
            Assert.AreEqual(one.from, other.from, "the one who saw it begin and the friend who came after");
            Assert.LessOrEqual(one.from, t);
            t += 1500.0;
        }
        Assert.Greater(showers, 0);
    }

    [Test]
    public void WhoeverSitsDownWithThemIsGivenOneBowl()
    {
        var fire = new Supper(SupperKind.Fire, Vector3.zero, 0f, 1.5f, 1);
        var bowls = new BowlGiven();
        Vector3 feet = new(1.6f, 0f, 0f);
        Vector3? Sits(bool sits, bool eats, float seconds, int day = 3, Vector3? at = null)
        {
            Vector3? got = null;
            for (float t = 0f; t < seconds; t += 0.1f) got = bowls.Step(0, at ?? feet, 270f, sits, BowlGiven.AtTheMeal(fire, at ?? feet), eats, day, 0.1f);
            return got;
        }
        Assert.IsTrue(BowlGiven.Eats(18.5f, false));
        Assert.IsFalse(BowlGiven.Eats(18.5f, true) || BowlGiven.Eats(16.8f, false) || BowlGiven.Eats(20.5f, false));
        Assert.IsNull(Sits(false, true, 10f), "to stand by is not to sit down with them");
        Assert.IsNull(Sits(true, true, 1f));
        var bowl = Sits(true, true, 2f);
        Assert.IsNotNull(bowl);
        Assert.Less((bowl.Value - feet).magnitude, 0.7f);
        Assert.AreEqual(bowl, Sits(false, true, 1f), "it is theirs though they get up");
        Assert.IsNull(Sits(false, true, 1f, 3, feet * 6f), "and is taken in when they go");
        Assert.IsNull(Sits(true, true, 10f), "one an evening");
        Assert.IsNotNull(Sits(true, true, 4f, 4), "and the next evening another");
    }
}
