// The home village's animals (#99; VillageBeasts, BeastDay, YardGround) on the home island among its people: each where the seed, the day and the clock put it, never leaping, never in a wall, the fire or the sea, nor in anybody; the dog's day with the two young fishers, his getting up for a sail and for whoever he knows; what each tells a crew; the hens that win; what a hand does; two machines and one who joins late; and what they cost to draw.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class VillageBeastsTests
{
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static HomeVillagePlan plan;
    static VillageBeasts fair;

    static string Text(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    static VillageBeasts Made(int day = 3, params (int hour, TalkSign sign)[] signs)
    {
        var sky = DaySky.Fair();
        foreach (var (hour, sign) in signs) sky.signs[hour] = sign;
        return new VillageBeasts(HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, day, sky));
    }

    [OneTimeSetUp]
    public void Village()
    {
        rows = new PeopleRows(Text("people.txt"), Text("parts.txt"));
        frames = PersonFrame.Read(Text("bodies.txt"));
        HomeIslandGround.Fill();
        plan = HomeVillageMade.Plan;
        fair = Made();
    }

    static float Hour => fair.alive.secondsAnHour;

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static AshorePose Pose(VillageBeasts v, Beast b, float t) => v.Pose(v.all.IndexOf(b), t);

    static void Run(VillageBeasts v, float from, float to, List<BeastCrew> crew, System.Action<float> each = null, float late = 0f)
    {
        for (float t = from; t < to; t += 0.25f)
        {
            v.Step(5000.0 + t + 0.01, t, crew, null);
            each?.Invoke(t);
        }
    }

    static BeastCrew Crew(Vector3 feet, bool known = false, int who = 0) => new() { who = who, feet = feet, hand = feet + Vector3.up * 1.2f, known = known };

    [Test]
    public void EachIsSomebodysAndHasADay()
    {
        var o = TestContext.Out;
        foreach (var b in fair.all) o.WriteLine($"{b.name}: {b.whose}; {b.day.stays.Count} stays");
        Assert.AreEqual(1 + 7 + 1 + 1 + 1 + 2, fair.all.Count);
        foreach (var b in new[] { fair.dog, fair.pig, fair.cat })
        {
            o.WriteLine($"-- {b.name}");
            string last = null;
            foreach (var s in b.day.stays.Where(s => s.why != null))
            {
                if (s.why != last) o.WriteLine($"  {s.from / Hour:00.00} {plan.site.Local(Flat(s.path[0])):0.0} {s.why}");
                last = s.why;
            }
            Assert.Greater(b.day.stays.Count, 6, b.name);
        }
        foreach (var (from, to, child, _) in fair.chases) o.WriteLine($"chase {from / Hour:0.00} to {to / Hour:0.00} by {fair.alive.life.people[child].name}");
        o.WriteLine($"flowers {plan.site.Local(fair.flowers)}, stakes {string.Join(" ", fair.goats.Select(g => plan.site.Local(Flat(g.stake)).ToString()))}, crows {string.Join(" ", fair.crows.Select(c => (c / Hour).ToString("0.0")))}, bowls {string.Join(" ", fair.bowls.Select(c => (c / Hour).ToString("0.0")))}");
        o.WriteLine($"begs {string.Join(", ", fair.begs.Select(b => fair.alive.life.people[b.who].name))}; the head at {fair.headGiven / Hour:0.00}");
        foreach (var (from, to, at) in fair.CatsRoofs) o.WriteLine($"cat {from / Hour:0.0} to {to / Hour:0.0} on {at.hut.name}, warm {at.warm:0.00}, up {at.up}");
        Assert.Greater(fair.chases.Count, 1);
        Assert.IsFalse(float.IsNaN(fair.headGiven));
    }

    [Test]
    public void NoneLeapsInAWholeDay()
    {
        var bad = new List<string>();
        for (int k = 0; k < fair.all.Count; k++)
        {
            var b = fair.all[k];
            float most = b.kind switch { AshoreKind.Hen or AshoreKind.Cock => 3.6f, AshoreKind.Cat => 9f, AshoreKind.Dog => 2.2f, _ => 2.2f };
            Vector3? was = null;
            for (float t = 0f; t < 24f * Hour; t += 0.1f)
            {
                var at = fair.Pose(k, t).at;
                if (was is { } w && (at - w).magnitude > most * 0.1f + 0.02f) bad.Add($"{b.name} {k} at {t / Hour:0.000}: {(at - w).magnitude:0.00} m, {b.day.At(t).stay.why}");
                was = at;
            }
        }
        Assert.IsEmpty(bad, string.Join("\n", bad.Take(20)));
    }

    [Test]
    public void NoneIsInAWallAFireOrTheSea()
    {
        var bad = new List<string>();
        foreach (var b in fair.all)
            for (float t = 0f; t < 24f * Hour; t += 0.5f)
            {
                var n = b.day.At(t);
                if (b == fair.cat && n.at.y > fair.small.height(Flat(n.at)) + 0.3f) continue;
                var p = Flat(n.at);
                var ground = b.low ? fair.small : fair.big;
                if (!ground.Free(p) && (ground.Nearest(p) - p).magnitude > 0.3f) bad.Add($"{b.name} at {t / Hour:0.00}, {plan.site.Local(p)}: {n.stay.why}");
                if (Mathf.Abs(n.at.y - ground.height(p)) > 0.3f && !n.stay.leaps) bad.Add($"{b.name} at {t / Hour:0.00} is {n.at.y - ground.height(p):0.00} off the ground");
                if ((p - plan.site.middle).magnitude < 1.3f) bad.Add($"{b.name} in the fire at {t / Hour:0.00}");
                foreach (var h in plan.huts)
                    if (h.raise != HomeRaise.Stilts && h.form != HomeForm.Shed && h.Outside(p) < 0.1f) bad.Add($"{b.name} in {h.name} at {t / Hour:0.00}");
            }
        Assert.IsEmpty(bad, string.Join("\n", bad.Take(20)));
    }

    [Test]
    public void NoneIsInAnybody()
    {
        var bad = new List<string>();
        var v = Made();
        var others = new List<Vector3>();
        for (float t = 5f * Hour; t < 21f * Hour; t += 0.25f)
        {
            others.Clear();
            foreach (var p in v.alive.life.people)
            {
                var n = v.alive.life.Now(p, t);
                v.Seen(p.index, ref n, t);
                if (n.seen) others.Add(n.at);
            }
            v.Step(5000.0 + t + 0.01, t, null, others);
            for (int k = 0; k < v.all.Count; k++)
            {
                var at = v.Pose(k, t).at;
                foreach (var o in others)
                    if ((Flat(o) - Flat(at)).magnitude < 0.27f && Mathf.Abs(o.y - at.y) < 1f) bad.Add($"{v.all[k].name} at {t / Hour:0.00} {plan.site.Local(Flat(at))}, {(Flat(o) - Flat(at)).magnitude:0.00} m: {v.all[k].day.At(t).stay.why}");
            }
        }
        TestContext.Out.WriteLine($"{bad.Count} quarter seconds in a day too near");
        Assert.Less(bad.Count, 25, string.Join("\n", bad.Take(30)));
    }

    [Test]
    public void TheDogGoesDownWithTheFishersAndLiesWhereEverybodyMustStepOverHim()
    {
        var dog = fair.dog;
        var rar = fair.alive.life.people[HomeCast.Rar];
        var goes = rar.stays.First(s => s.Walks);
        for (float t = goes.from + 6f; t < goes.to - 6f; t += 1f)
        {
            float d = (dog.day.At(t).at - fair.alive.life.Now(rar, t).at).magnitude;
            Assert.That(d, Is.InRange(0.6f, 7f), $"behind Rar at {t / Hour:0.00}");
        }
        var p = Pose(fair, dog, 10f * Hour);
        var l = plan.site.Local(Flat(p.at));
        Assert.Less(Mathf.Abs(l.x), 0.6f);
        Assert.That(l.y, Is.InRange(37f, 51f));
        Assert.Greater(p.fore + p.hind, 1.9f, "lying");
        Assert.Greater(p.bow, 0.9f, "asleep");
    }

    [Test]
    public void HeIsAtTheDocksEndWhileASailComesAndBackAfter()
    {
        var v = Made();
        float from = 9f * Hour;
        Run(v, from, from + 10f, null);
        Assert.IsFalse(v.DogAtTheEnd);
        v.sail = true;
        float there = float.NaN;
        Vector3? was = null;
        Run(v, from + 10f, from + 60f, null, t =>
        {
            var p = Pose(v, v.dog, t);
            if (was is { } w) Assert.Less((p.at - w).magnitude, 0.5f);
            was = p.at;
            if (v.DogAtTheEnd && float.IsNaN(there)) there = t - from - 10f;
        });
        TestContext.Out.WriteLine($"at the end {there:0.0} s after the sail is known");
        Assert.Less(there, 25f);
        var end = Pose(v, v.dog, from + 60f);
        Assert.Greater(plan.site.Local(Flat(end.at)).y, 53.5f);
        Assert.Greater(Vector3.Dot(end.Ahead, new Vector3(plan.site.toSea.x, 0f, plan.site.toSea.y)), 0.9f, "he looks out to sea");
        v.sail = false;
        Run(v, from + 60f, from + 100f, null);
        Assert.Less((Flat(Pose(v, v.dog, from + 100f).at) - Flat(v.dogLies)).magnitude, 0.05f);
        Assert.Greater(Pose(v, v.dog, from + 100f).hind, 0.9f);
    }

    [Test]
    public void HeGetsUpForSomebodyHeKnowsAndNotBefore()
    {
        foreach (bool known in new[] { false, true })
        {
            var v = Made();
            var crew = new List<BeastCrew> { Crew(v.dogLies + new Vector3(plan.site.toSea.x, 0f, plan.site.toSea.y) * -1.8f, known) };
            Run(v, 9f * Hour, 9f * Hour + 9f, crew);
            var p = Pose(v, v.dog, 9f * Hour + 9f);
            Assert.AreEqual(known, p.hind < 0.1f && p.fore < 0.1f, $"known {known}");
            if (known) Assert.Greater(p.own, 0.8f, "his tail");
        }
        var knows = new DogKnows();
        int came = 0;
        for (int visit = 0; visit < 5; visit++)
        {
            Assert.AreEqual(visit > DogKnows.Visits, knows.Known, $"after {visit} visits come");
            for (float d = 200f; d > 2f; d -= 1f)
                if (knows.Step(d)) came++;
            for (float d = 2f; d < 200f; d += 1f) Assert.IsFalse(knows.Step(d));
        }
        Assert.AreEqual(5, came);
    }

    [Test]
    public void HensUnderTheHousesMeanRainWithinTheHour()
    {
        var v = Made(3, (12, TalkSign.Rain), (13, TalkSign.Rain));
        bool Under(VillageBeasts w, Beast h, float t) => w.all.Count > 0 && plan.huts.Any(x => x.raise == HomeRaise.Stilts && x.Outside(Flat(h.day.At(t).at)) < 0f);
        foreach (var h in v.hens)
        {
            Assert.IsTrue(Under(v, h, 11.75f * Hour), "before the rain");
            Assert.IsTrue(Under(v, h, 13f * Hour), "in the rain");
        }
        int seen = 0, under = 0;
        foreach (var h in fair.hens)
            for (float t = 7.5f * Hour; t < 18f * Hour; t += 1f)
            {
                if (fair.chases.Any(c => c.hen == h && t > c.from && t < c.to + 25f)) continue;
                seen++;
                if (Under(fair, h, t)) under++;
            }
        TestContext.Out.WriteLine($"on a fair day under a house {under} of {seen} s");
        Assert.Less(under, seen * 0.01f);
    }

    [Test]
    public void TheGoatsLieDownBeforeWindAndNeverElseByDay()
    {
        var v = Made(3, (14, TalkSign.WindRising));
        foreach (var g in v.goats) Assert.Greater(Pose(v, g, 13.8f * Hour).rest, 0.9f, g.name);
        foreach (var g in fair.goats)
            for (float t = 6.5f * Hour; t < 18.5f * Hour; t += 2f) Assert.Less(Pose(fair, g, t).rest, 0.1f, $"{g.name} at {t / Hour:0.0}");
        var leans = fair.goats[1];
        for (float t = 7f * Hour; t < 18f * Hour; t += 3f) Assert.Greater((leans.day.At(t).at - leans.stake).magnitude, VillageBeasts.RopeOf - 2.2f, "at the end of her rope");
        foreach (var g in fair.goats)
            for (float t = 0f; t < 24f * Hour; t += 1f) Assert.Less((g.day.At(t).at - g.stake).magnitude, VillageBeasts.RopeOf, g.name);
    }

    [Test]
    public void TheCockIsNeverRightAboutTheDawn()
    {
        Assert.Greater(fair.crows.Count, 4);
        foreach (float c in fair.crows)
        {
            Assert.That(c / Hour, Is.Not.InRange(5f, 7f));
            Assert.Greater(Pose(fair, fair.cock, c + 1f).own, 0.9f, $"crows at {c / Hour:0.0}");
        }
    }

    [Test]
    public void ThePigHearsTheBowl()
    {
        Assert.GreaterOrEqual(fair.bowls.Count, 3);
        foreach (float t in fair.bowls)
        {
            Assert.Greater(Pose(fair, fair.pig, t - 1f).hind, 0.9f);
            Assert.Less(Pose(fair, fair.pig, t + 2.6f).hind, 0.1f);
        }
    }

    [Test]
    public void TheHensWin()
    {
        foreach (var (from, to, child, hen) in fair.chases)
        {
            float least = float.MaxValue;
            for (float t = from; t < to; t += 0.1f)
            {
                var n = fair.alive.life.Now(fair.alive.life.people[child], t);
                Assert.IsTrue(n.seen);
                least = Mathf.Min(least, (Flat(n.at) - Flat(hen.day.At(t).at)).magnitude);
            }
            TestContext.Out.WriteLine($"nearest {least:0.00} m");
            Assert.Greater(least, 0.5f);
            Assert.Less(least, 3f, "it is a chase");
        }
    }

    [Test]
    public void AHandLiftsAHenAndFreesAGoatAndLaysDownAFish()
    {
        var v = Made();
        float t0 = 9.5f * Hour;
        var hen = v.hens[1];
        int k = v.all.IndexOf(hen);
        var by = Pose(v, hen, t0).at + new Vector3(0.5f, 0f, 0.3f);
        var crew = new List<BeastCrew> { Crew(by) };
        Run(v, t0, t0 + 1f, crew);
        var eye = by + Vector3.up * 1.6f;
        Assert.IsTrue(v.Within(eye, Pose(v, hen, t0 + 1f).at + Vector3.up * 0.2f - eye, 0.8f, t0 + 1f, out var touched));
        Assert.IsTrue(v.Told(touched.which, 0, true, Flat(by), t0 + 1f));
        Run(v, t0 + 1f, t0 + 4f, crew);
        hen = v.all[touched.which];
        k = touched.which;
        Assert.Less((Pose(v, hen, t0 + 4f).at - crew[0].hand).magnitude, 0.3f, "in the hand");
        Assert.IsTrue(v.Told(k, 0, false, Flat(by), t0 + 4f));
        Smooth(v, k, t0 + 4.3f, t0 + 40f, 4f);
        Assert.IsFalse(hen.Away(t0 + 80f));

        var goat = v.goats[1];
        k = v.all.IndexOf(goat);
        float t1 = 11f * Hour;
        crew[0] = Crew(goat.day.At(t1).at + new Vector3(1f, 0f, 0f));
        Run(v, t1, t1 + 1f, crew);
        Assert.IsTrue(v.Told(k, 0, true, default, t1 + 1f));
        Assert.IsTrue(v.Loose(goat, t1 + 1f));
        Run(v, t1 + 1f, t1 + 2f, crew);
        Assert.IsTrue(v.Told(k, 0, false, Flat(crew[0].feet), t1 + 2f));
        Assert.IsTrue(goat.Away(15f * Hour), "off her rope till dusk");
        int looks = 0;
        foreach (var p in v.alive.life.people)
        {
            var n = v.alive.life.Now(p, 13f * Hour);
            var was = n.looks;
            v.Seen(p.index, ref n, 13f * Hour);
            if (n.seen && n.looks != was) looks++;
        }
        TestContext.Out.WriteLine($"{looks} look at the loose goat at 13:00; she eats at {plan.site.Local(Flat(goat.errand.At(13f * Hour).at))}");
        Assert.Greater(looks, 0, "somebody notices");
        Smooth(v, k, t1 + 2.3f, 20.5f * Hour, 2.2f);
        Assert.IsFalse(goat.Away(20.5f * Hour), "home by night");

        var w = Made();
        float t2 = 9f * Hour;
        var fish = Flat(w.dogLies) - plan.site.toSea * 3f;
        Assert.AreSame(w.dog, w.Fish(fish, t2));
        float least = float.MaxValue;
        for (float t = t2; t < t2 + 40f; t += 0.25f) least = Mathf.Min(least, (Flat(Pose(w, w.dog, t).at) - fish).magnitude);
        Assert.Less(least, 0.8f);
        Smooth(w, w.all.IndexOf(w.dog), t2, t2 + 90f, 2.2f);
        Assert.Greater(Pose(w, w.dog, t2 + 90f).hind, 0.9f, "and lies down again");
    }

    static void Smooth(VillageBeasts v, int k, float from, float to, float most)
    {
        Vector3? was = null;
        for (float t = from; t < to; t += 0.1f)
        {
            var at = v.Pose(k, t).at;
            if (was is { } w) Assert.Less((at - w).magnitude, most * 0.1f + 0.04f, $"{v.all[k].name} at {t / Hour:0.000}, {(v.all[k].Away(t) ? "on an errand" : "on her day")}");
            was = at;
        }
    }

    [Test]
    public void TwoMachinesHoldTheSameAndOneWhoJoinsLateFindsHimAsleep()
    {
        VillageBeasts a = Made(), b = Made(), late = Made();
        float from = 9f * Hour;
        var off = new List<float>();
        for (float t = from; t < from + 60f; t += 0.05f)
        {
            float x = (t - from) * 1.3f;
            Vector3 One(float s) => plan.site.At(-17f + 4f * Mathf.Sin(s * 0.2f), 6f + 4f * Mathf.Cos(s * 0.17f)) is var p ? new Vector3(p.x, a.big.height(p), p.y) : default;
            a.Step(5000.0 + t, t, new List<BeastCrew> { Crew(One(x)) }, null);
            b.Step(5000.0 + t, t, new List<BeastCrew> { Crew(One(x - 0.25f) + new Vector3(0.15f, 0f, 0f)) }, null);
            if (t < from + 2f) continue;
            for (int k = 0; k < a.all.Count; k++) off.Add((a.Pose(k, t).at - b.Pose(k, t).at).magnitude);
        }
        off.Sort();
        TestContext.Out.WriteLine($"a crew 0.2 s late and 0.15 m off: 99 in 100 within {off[off.Count * 99 / 100]:0.00} m, the worst {off[^1]:0.00}");
        Assert.Less(off[off.Count * 99 / 100], 0.9f);
        Assert.Less(off[^1], 2.4f);
        late.Step(5000.0 + from + 60f, from + 60f, null, null);
        Assert.Less((Pose(late, late.dog, from + 60f).at - Pose(a, a.dog, from + 60f).at).magnitude, 0.01f);
        Assert.Greater(Pose(late, late.dog, from + 60f).bow, 0.9f);
    }

    [Test]
    public void AllOfThemAreUnderSixThousandTriangles()
    {
        int most = 0, all = 0;
        foreach (float hour in new[] { 6f, 9f, 12f, 16f, 19f })
            foreach (var (u, v) in new[] { (0f, 38f), (-15f, 8f), (4f, 20f), (0f, 3f), (17f, 21f), (10f, -14f) })
            {
                var body = new AshoreBody();
                var at = plan.site.At(u, v);
                var eye = new Vector3(at.x, fair.big.height(at) + 1.65f, at.y);
                fair.Draw(body, eye, eye, Vector3.forward, -1f, hour * Hour);
                all = Mathf.Max(all, body.Tris);
                for (int turn = 0; turn < 12; turn++)
                {
                    body.Clear();
                    float a = turn * Mathf.PI / 6f;
                    var seen = fair.Draw(body, eye, eye, new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)), 0.6f, hour * Hour);
                    most = Mathf.Max(most, seen.triangles);
                }
            }
        TestContext.Out.WriteLine($"in sight at most {most} triangles, {all} all round");
        Assert.Less(all, 6000);
    }

    [Test]
    public void HeKnowsOfASailLongBeforeItIsSeenAndBarksOnce()
    {
        var sails = new SailsWatched();
        object boat = new(), moored = new(), leaves = new();
        int barks = 0;
        float knew = float.NaN;
        for (float t = 0f; t < 900f; t += 1f)
        {
            float d = Mathf.Max(30f, 3200f - 4f * t);
            sails.Begin();
            sails.Sees(boat, d, true, 1f);
            sails.Sees(moored, 300f, true, 1f);
            sails.Sees(leaves, 60f + 3f * t, true, 1f);
            if (sails.Bark) barks++;
            if (sails.Coming && float.IsNaN(knew)) knew = d;
            if (d <= 30f) Assert.IsFalse(sails.Coming, "she is in");
        }
        TestContext.Out.WriteLine($"he knows of her {knew:0} m off");
        Assert.Greater(knew, 3000f);
        Assert.AreEqual(1, barks);
    }

    [Test]
    public void AnyDaysWeatherIsLivedThroughWithoutALeapOrAWall([NUnit.Framework.Range(1, 5)] int day)
    {
        var kinds = new[] { TalkSign.Fair, TalkSign.Fair, TalkSign.Rain, TalkSign.WindRising, TalkSign.Storm };
        var signs = Enumerable.Range(0, 24).Select(h => (h, day == 1 ? TalkSign.Storm : kinds[(int)(Seeded.Unit(day, h / 3, 77) * 4.99f)])).ToArray();
        var v = Made(day, signs);
        var bad = new List<string>();
        for (int k = 0; k < v.all.Count; k++)
        {
            var b = v.all[k];
            Vector3? was = null;
            for (float t = 0f; t < 24f * Hour; t += 0.1f)
            {
                var at = v.Pose(k, t).at;
                if (was is { } w && (at - w).magnitude > (b == v.cat ? 0.95f : 0.4f)) bad.Add($"{b.name} leaps {(at - w).magnitude:0.00} m at {t / Hour:0.00}: {b.day.At(t).stay.why}");
                was = at;
                var ground = b.low ? v.small : v.big;
                if (!(b == v.cat && at.y > ground.height(Flat(at)) + 0.3f) && !ground.Free(Flat(at)) && (ground.Nearest(Flat(at)) - Flat(at)).magnitude > 0.3f) bad.Add($"{b.name} where nobody can stand at {t / Hour:0.00}");
            }
        }
        TestContext.Out.WriteLine($"day {day}: {v.chases.Count} chases, {v.docks.Count} times on the dock, the head {(float.IsNaN(v.headGiven) ? "not given" : "given")}");
        Assert.IsEmpty(bad, string.Join("\n", bad.Take(12)));
    }
}
