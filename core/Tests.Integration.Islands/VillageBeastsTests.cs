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
                if (b == fair.cat && n.at.y > fair.small.height(Flat(n.at)) + 0.3f || n.stay.perched || n.stay.leaps) continue;
                var p = Flat(n.at);
                var ground = b.low ? fair.small : fair.big;
                if (!ground.Free(p) && (ground.Nearest(p) - p).magnitude > 0.3f) bad.Add($"{b.name} at {t / Hour:0.00}, {plan.site.Local(p)}: {n.stay.why}");
                if (n.at.y - ground.height(p) is < -0.3f or > 0.6f) bad.Add($"{b.name} at {t / Hour:0.00} is {n.at.y - ground.height(p):0.00} off the ground");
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
        foreach (var g in v.goats)
        {
            TestContext.Out.WriteLine($"{g.name} lies at {plan.site.Local(Flat(Pose(v, g, 13.8f * Hour).at))}");
            Assert.Greater(Pose(v, g, 13.8f * Hour).rest, 0.9f, g.name);
        }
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
    public void AnAnimalInTheHandOfSomebodyWhoIsGoneIsLetGo()
    {
        foreach (bool goat in new[] { true, false })
        {
            var v = Made();
            var beast = goat ? v.goats[1] : v.hens[1];
            int k = v.all.IndexOf(beast);
            float t = 11f * Hour;
            var by = Pose(v, beast, t).at + new Vector3(1f, 0f, 0f);
            var both = new List<BeastCrew> { Crew(by + new Vector3(3f, 0f, 0f)), Crew(by, who: 1) };
            Run(v, t, t + 2f, both);
            Assert.IsTrue(v.Told(k, 1, true, default, t + 2f));
            Run(v, t + 2f, t + 4f, both);
            var one = new List<BeastCrew> { both[0] };
            Run(v, t + 4f, t + 12f, one, at => Assert.Less((Pose(v, beast, at).at - by).magnitude, 12f, "never far from where they were"));
            Assert.IsTrue(v.Told(k, 0, true, default, t + 12f));
            Run(v, t + 12f, t + 13f, one);
            Assert.IsTrue(v.Told(k, 0, false, Flat(by), t + 13f), "whoever stays can take it and let it go");
        }
    }

    [Test]
    public void TheHostGoesAndTheFriendKeepsOnlyWhatIsInTheirOwnHand()
    {
        var v = Made();
        float t = 11f * Hour;
        var by = Pose(v, v.goats[1], t).at + new Vector3(1f, 0f, 0f);
        Run(v, t, t + 1f, new List<BeastCrew> { Crew(by), Crew(by, who: 1) });
        int hosts = v.all.IndexOf(v.goats[1]), friends = v.all.IndexOf(v.hens[1]);
        Assert.IsTrue(v.Told(hosts, 0, true, default, t + 1f));
        Assert.IsTrue(v.Told(friends, 1, true, default, t + 1f));
        v.Becomes(1, 0, t + 1f, 0.0);
        Assert.IsFalse(v.Told(hosts, 0, false, Flat(by), t + 1.5f), "the host's goat is nobody's now");
        Assert.IsTrue(v.Told(friends, 0, false, Flat(by), t + 1.5f), "the friend's hen is still the friend's");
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
        Assert.IsTrue(goat.Away(t1 + 40f), "off her rope");
        int looks = 0;
        foreach (var p in v.alive.life.people)
        {
            var n = v.alive.life.Now(p, t1 + 32f);
            var was = n.looks;
            v.Seen(p.index, ref n, t1 + 32f);
            if (n.seen && n.looks != was) looks++;
        }
        TestContext.Out.WriteLine($"{looks} look at the loose goat half a minute after; she eats at {plan.site.Local(Flat(goat.errand.At(t1 + 32f).at))}");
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

    [Test]
    public void HeBringsBackWhatWasThrownAndStandsThereWithIt()
    {
        var w = Made();
        float t0 = 9f * Hour;
        var lies = Flat(w.dogLies);
        Vector2 thrown = lies - plan.site.toSea * 6f, thrower = lies - plan.site.toSea * 13f;
        Assert.IsTrue(w.Fetches(thrown, thrower, t0));
        Assert.IsFalse(w.Fetches(thrown, thrower, t0 + 2f), "one thing at a time");
        float from = float.NaN, to = float.NaN;
        Vector3 first = default, last = default;
        for (float t = t0; t < t0 + 120f; t += 0.1f)
        {
            if (w.HasInHisMouth(t) is not { } mouth) continue;
            if (float.IsNaN(from)) (from, first) = (t, mouth);
            (to, last) = (t, mouth);
        }
        Assert.Less((Flat(first) - thrown).magnitude, 0.9f, "taken up where it lay");
        Assert.Less((Flat(last) - thrower).magnitude, 1.4f, "and brought to whoever threw it");
        Assert.That(to - from, Is.InRange(VillageBeasts.WaitsWith, VillageBeasts.WaitsWith + 20f));
        Smooth(w, w.all.IndexOf(w.dog), t0, to + 40f, 2.2f);
        Assert.IsFalse(Made().Fetches(lies + new Vector2(200f, 0f), thrower, t0), "what is too far he lets lie");
    }

    [TestCase(0.15f)]
    [TestCase(0.6f)]
    public void WhoeverThrewItSaysSoAndTheOneDogGoesOnBothMachines(float late)
    {
        VillageBeasts thrower = Made(), host = Made();
        float t0 = 9f * Hour;
        var lies = Flat(thrower.dogLies);
        var said = new VillageBeasts.Thrown(137, lies - plan.site.toSea * 6.123f, lies - plan.site.toSea * 13.456f);
        var heard = new VillageBeasts.Thrown(said.thing, said.at, said.East, said.North);
        Assert.Less((heard.thrower - said.thrower).magnitude, 0.01f, "carried as two whole numbers");
        Assert.IsTrue(thrower.Fetches(heard, t0));
        for (float t = t0; t < t0 + late; t += 0.05f) Pose(host, host.dog, t);
        Assert.IsTrue(host.Fetches(heard, t0), "told a moment later, of that moment");
        Assert.AreEqual((137, 137), (thrower.Fetching, host.Fetching));
        int carried = 0;
        for (float t = t0 + late; t < t0 + 120f; t += 0.1f)
        {
            Vector3? a = thrower.HasInHisMouth(t), b = host.HasInHisMouth(t);
            Assert.AreEqual(a.HasValue, b.HasValue, $"{t - t0:0.0} s on, one dog has it and the other has not");
            if (a is not { } one || b is not { } other) continue;
            Assert.Less((one - other).magnitude, 0.02f);
            carried++;
        }
        Assert.Greater(carried, 100);
    }

    [Test]
    public void HeLiesByTheHourAndWhereTheSunIs()
    {
        var ways = new Dictionary<float, int> { [6.8f] = AshoreShapes.Curled, [9f] = AshoreShapes.OnAHip, [13f] = AshoreShapes.FlatOut, [15.6f] = -AshoreShapes.OnAHip, [16.7f] = AshoreShapes.Sphinx };
        foreach (var (h, way) in ways)
        {
            var p = Pose(fair, fair.dog, h * Hour);
            Assert.AreEqual(way, p.lies, $"at {h}");
            Assert.Greater(p.bow, 0.9f, $"asleep at {h}");
        }
        for (float h = 7f; h < 16.5f; h += 0.2f) Assert.IsTrue(fair.InSun(Pose(fair, fair.dog, h * Hour).at + Vector3.up * 0.2f, h), $"in the sun at {h:0.0}");
        int scratches = fair.dog.day.stays.Count(s => s.does == BeastDoes.Scratch);
        Assert.AreEqual(4, scratches);
    }

    [Test]
    public void ABoatThatLandsIsGreeted()
    {
        var v = Made();
        float from = 9f * Hour;
        v.sail = true;
        Run(v, from, from + 30f, null);
        v.sail = false;
        v.landed = true;
        Run(v, from + 30f, from + 36f, null);
        var p = Pose(v, v.dog, from + 36f);
        Assert.Greater(p.own, 0.9f, "his tail");
        Assert.Less(p.hind, 0.1f, "on his feet");
        Assert.Greater(plan.site.Local(Flat(p.at)).y, 53f, "at the dock's end");
        Run(v, from + 36f, from + 80f, null);
        Assert.Greater(Pose(v, v.dog, from + 80f).hind, 0.9f, "and lies down again");
    }

    [Test]
    public void TwoHandsOnHimAndHeRollsOver()
    {
        var v = Made();
        float t = 9f * Hour;
        var feet = v.dogLies - new Vector3(plan.site.Side.x, 0f, plan.site.Side.y) * 0.9f;
        var crew = new List<BeastCrew> { Crew(feet), Crew(feet + new Vector3(0.6f, 0f, 0f), who: 1) };
        Run(v, t, t + 2f, crew);
        var eye = feet + Vector3.up * 1.65f;
        int dog = v.all.IndexOf(v.dog);
        Assert.IsTrue(v.Within(eye, VillageBeasts.Side(v.Pose(dog, t + 2f)) - eye, 1f, t + 2f, out var touched));
        Assert.AreEqual(dog, touched.which);
        Assert.IsTrue(v.Told(dog, 0, true, default, t + 2f));
        Run(v, t + 2f, t + 8f, crew);
        var one = v.Pose(dog, t + 8f);
        Assert.Greater(one.own, 0.05f, "his tail beats the boards");
        Assert.Less(one.bow, 0.5f, "he looks round");
        Assert.AreEqual(AshoreShapes.OnAHip, one.lies, "one hand: he stays as he lies");
        Assert.IsTrue(v.Told(dog, 1, true, default, t + 8f), "a friend's hand too");
        Run(v, t + 8f, t + 13f, crew);
        var two = v.Pose(dog, t + 13f);
        Assert.AreEqual(AshoreShapes.OnTheBack, two.lies);
        Assert.Greater(two.roll, 0.95f);
        Assert.Greater(two.paw, 0.05f, "and a hind leg runs");
        Assert.IsTrue(v.Told(dog, 0, false, default, t + 13f));
        Assert.IsTrue(v.Told(dog, 1, false, default, t + 13f));
        Run(v, t + 13f, t + 16f, crew);
        Assert.AreEqual(AshoreShapes.OnTheBack, v.Pose(dog, t + 16f).lies, "he waits for more");
        Run(v, t + 16f, t + 24f, crew);
        Assert.AreEqual(AshoreShapes.OnAHip, v.Pose(dog, t + 24f).lies);
        Assert.Greater(v.Pose(dog, t + 24f).bow, 0.9f, "asleep again");
        var other = Made();
        Run(other, t, t + 2f, crew);
        other.Told(dog, 0, true, default, t + 2f, 2);
        Run(other, t + 2f, t + 8f, crew);
        Assert.AreEqual(AshoreShapes.OnTheBack, other.Pose(dog, t + 8f).lies, "one friend's two hands are two");
    }

    [Test]
    public void EachHenHasHerOwnPlaceOnThePoleAndInTheDust()
    {
        Assert.AreEqual(2, fair.poles.Count);
        foreach (var pole in fair.poles) TestContext.Out.WriteLine($"a pole from {plan.site.Local(Flat(pole[0]))} to {plan.site.Local(Flat(pole[^1]))}, {pole[0].y - fair.small.height(Flat(pole[0])):0.00} m up");
        var again = Made(5);
        foreach (var h in fair.hens.Append(fair.cock))
        {
            var same = again.all[fair.all.IndexOf(h)];
            var night = Pose(fair, h, 23f * Hour);
            Assert.Greater(night.at.y - fair.small.height(Flat(night.at)), 0.2f, "off the ground");
            Assert.Less((night.at - Pose(again, same, 23f * Hour).at).magnitude, 0.02f, "the same place another night");
            foreach (var o in fair.hens)
                if (o != h) Assert.Greater((Pose(fair, o, 23f * Hour).at - night.at).magnitude, 0.27f);
            if (h == fair.cock) continue;
            Vector2? Hollow(Beast b) => b.day.stays.FirstOrDefault(s => s.why != null && s.why.StartsWith("in the dust")) is { } s ? Flat(s.path[0]) : null;
            if (Hollow(h) is { } a && Hollow(same) is { } b) Assert.Less((a - b).magnitude, 0.3f, "her own hollow");
        }
    }

    [Test]
    public void TheGoatIsWhereSheShouldNotBe()
    {
        var o = TestContext.Out;
        var green = fair.goats[0];
        var benched = green.day.stays.Where(s => s.perched).ToList();
        Assert.AreEqual(1, benched.Count, "once a day on the old man's bench");
        for (float t = benched[0].from; t < benched[0].to; t += 1f)
            foreach (int who in new[] { HomeCast.Neth, HomeCast.Zer })
                Assert.Greater((fair.alive.life.Now(fair.alive.life.people[who], t).at - benched[0].path[0]).magnitude, 1.5f, "while nobody sits there");
        var shade = green.day.stays.Concat(fair.goats[1].day.stays).Where(s => s.why == "in the shade at noon").ToList();
        o.WriteLine($"on the bench at {benched[0].from / Hour:0.00}, {shade.Count} times in the shade, {fair.goats[1].day.stays.Count(s => s.does == BeastDoes.Rear)} times on her hind legs, first {fair.goats[1].day.stays.First(s => s.does == BeastDoes.Rear && s.from > 9f * Hour).from / Hour:0.000}");
        foreach (var s in shade) Assert.IsFalse(fair.InSun(s.path[0] + Vector3.up * 0.5f, fair.alive.HourAt((s.from + s.to) * 0.5f)));
        Assert.Greater(fair.goats[1].day.stays.Count(s => s.does == BeastDoes.Rear), 4);
    }

    [Test]
    public void TheOldManFetchesTheLooseGoat()
    {
        var v = Made();
        var goat = v.goats[1];
        int k = v.all.IndexOf(goat);
        float t = 8f * Hour;
        var crew = new List<BeastCrew> { Crew(goat.day.At(t).at + new Vector3(1f, 0f, 0f)) };
        Run(v, t, t + 1f, crew);
        v.Told(k, 0, true, default, t + 1f);
        Run(v, t + 1f, t + 2f, crew);
        v.Told(k, 0, false, Flat(crew[0].feet), t + 2f);
        Assert.AreEqual(1, v.fetches.Count);
        var (from, to) = v.fetches[0];
        TestContext.Out.WriteLine($"let go at {t / Hour:0.00}, fetched {from / Hour:0.00} to {to / Hour:0.00}, at her stake {goat.errandTo / Hour:0.00}");
        Assert.Less(goat.errandTo, 18.4f * Hour, "before dusk");
        var neth = v.alive.life.people[HomeCast.Neth];
        Vector3? was = null;
        for (float s = from - 2f; s < to + 2f; s += 0.1f)
        {
            var n = v.alive.life.Now(neth, s);
            if (was is { } w) Assert.Less((n.at - w).magnitude, 0.3f, $"at {s / Hour:0.000}");
            was = n.at;
            if (goat.errand.At(s).stay.why == VillageBeasts.LedHome) Assert.That((Flat(n.at) - Flat(v.Pose(k, s).at)).magnitude, Is.InRange(0.45f, 5f), $"leads her at {s / Hour:0.000}");
        }
        Smooth(v, k, t + 2.3f, goat.errandTo + 5f, 2.2f);
    }

    [Test]
    public void AGoatLetLooseIsAtHerStakeAgainOnceASaveIsOpened()
    {
        var v = Made();
        var goat = v.goats[1];
        int k = v.all.IndexOf(goat);
        float t = 8f * Hour;
        var crew = new List<BeastCrew> { Crew(goat.day.At(t).at + new Vector3(1f, 0f, 0f)) };
        Run(v, t, t + 1f, crew);
        v.Told(k, 0, true, default, t + 1f);
        Run(v, t + 1f, t + 2f, crew);
        v.Told(k, 0, false, Flat(crew[0].feet), t + 2f);
        Assert.IsTrue(v.Loose(goat, t + 10f));
        v.EveningOpens(null, 0.0);
        Assert.IsFalse(v.Loose(goat, t + 10f));
        CollectionAssert.IsEmpty(v.fetches);
    }

    [TestCase(3f)]
    [TestCase(12f)]
    [TestCase(20f)]
    public void WhoJoinsInTheMiddleOfAFetchSeesTheDogWhereEverybodySeesHim(float into)
    {
        VillageBeasts host = Made(), late = Made();
        float t0 = 9f * Hour, now = t0 + into;
        var lies = Flat(host.dogLies);
        Assert.IsNull(host.FetchNow(t0));
        Assert.IsTrue(host.Fetches(new VillageBeasts.Thrown(137, lies - plan.site.toSea * 6f, lies - plan.site.toSea * 13f), t0));
        Assert.IsTrue(late.Fetches(new VillageBeasts.Thrown(9, lies - plan.site.toSea * 4f, lies - plan.site.toSea * 9f), t0 - 5f), "one in the friend's own world");
        late.Becomes(0, 1, now, 0.0);
        Assert.IsNull(late.FetchNow(now), "is over in the host's");
        var (one, from) = host.FetchNow(now).Value;
        var heard = new VillageBeasts.Thrown(one.thing, one.at, one.East, one.North);
        Assert.IsTrue(late.Fetches(heard, from + 0.01f));
        Assert.IsFalse(late.Fetches(heard, from - 0.02f), "told again, nothing changes");
        Assert.IsFalse(host.Fetches(heard, from - 0.02f), "nor for the host, who hears it too");
        Assert.AreEqual(137, late.Fetching);
        int carried = 0;
        for (float t = now; t < t0 + 120f; t += 0.1f)
        {
            Assert.Less((Pose(host, host.dog, t).at - Pose(late, late.dog, t).at).magnitude, 0.05f, $"{t - t0:0.0} s on");
            if (host.HasInHisMouth(t) is { } && late.HasInHisMouth(t) is { }) carried++;
        }
        Assert.Greater(carried, 100);
        Assert.IsNull(host.FetchNow(host.dog.errandTo + 1f), "and told no more once he is back");
    }

    [Test]
    public void TheAnimalsAtHomeLiveOnForAFriendWhoStaysWhileTheHostSails()
    {
        var v = Made();
        var host = Crew(new Vector3(v.middle.x + 2000f, 0f, v.middle.y));
        var friend = Crew(new Vector3(v.middle.x + 20f, 0f, v.middle.y), who: 1);
        Assert.IsFalse(v.SomebodyWithin(new List<BeastCrew> { host }, 260f));
        Assert.IsTrue(v.SomebodyWithin(new List<BeastCrew> { host, friend }, 260f));
    }

    [Test]
    public void AFriendWhoComesLateSeesTheLooseGoatWhereTheHostSeesHer()
    {
        VillageBeasts host = Made(), late = Made();
        int k = host.all.IndexOf(host.goats[1]);
        float t = 8f * Hour, now = t + 60f;
        var crew = new List<BeastCrew> { Crew(host.goats[1].day.At(t).at + new Vector3(1f, 0f, 0f)) };
        Run(host, t, t + 1f, crew);
        host.Told(k, 0, true, default, t + 1f);
        Run(host, t + 1f, t + 2f, crew);
        host.Told(k, 0, false, Flat(crew[0].feet), t + 2f);
        Run(host, t + 2f, now, new List<BeastCrew>());
        Run(late, now - 2f, now, new List<BeastCrew>());
        foreach (var one in host.LooseNow(now)) Assert.IsTrue(late.WasLetLoose(one, now));
        foreach (var one in host.LooseNow(now)) Assert.IsFalse(late.WasLetLoose(one, now), "told again, nothing changes");
        Run(host, now, now + 6f, new List<BeastCrew>());
        Run(late, now, now + 6f, new List<BeastCrew>());
        CollectionAssert.AreEqual(host.fetches, late.fetches, "the old man goes to fetch her on both machines");
        foreach (float at in new[] { now + 6f, host.fetches[0].from + 20f, host.goats[1].errandTo - 3f })
        {
            Assert.IsTrue(late.Loose(late.goats[1], at));
            Assert.Less((host.goats[1].errand.At(at).at - late.goats[1].errand.At(at).at).magnitude, 0.05f);
        }
        late.Becomes(0, 1, now + 6f, 0.0);
        Assert.IsFalse(late.Loose(late.goats[1], now + 6f), "one let loose in one's own world is at her stake in a friend's");
        CollectionAssert.IsEmpty(late.fetches);
        var neth = late.alive.life.people[HomeCast.Neth];
        Assert.Less((late.alive.life.Now(neth, host.fetches[0].from + 20f).at - Made().alive.life.Now(neth, host.fetches[0].from + 20f).at).magnitude, 0.01f, "and the old man has his own day again");
    }

    [Test]
    public void TheFishIsEatenAndGone()
    {
        var v = Made();
        float t = 9f * Hour;
        var fish = Flat(v.dogLies) - plan.site.toSea * 3f;
        v.Fish(fish, t);
        float gone = float.NaN;
        for (float s = t; s < t + 90f && float.IsNaN(gone); s += 0.25f)
            if (v.Eaten(s) is { } at)
            {
                gone = s;
                Assert.Less((at - fish).magnitude, 0.01f);
            }
        Assert.That(gone - t, Is.InRange(8f, 40f));
    }

    static List<(string name, float at)> Heard(VillageBeasts v, float from, float to)
    {
        var all = new List<(string, float)>();
        for (float t = from; t < to; t += 0.1f) v.Crossed(t, t + 0.1f, (name, _, _) => all.Add((name, t)));
        return all;
    }

    [Test]
    public void EveryOneOfTheirSoundsIsARecordingOrMade()
    {
        foreach (string name in BeastSounds.All) Assert.IsTrue(BeastTakes.Find(name) != null || AskedRecipes.All.Any(a => a.recipe.name == name), name);
        foreach (var t in BeastTakes.All) CollectionAssert.Contains(BeastSounds.All, t.name);
    }

    [Test]
    public void ThePigGruntsAtHisBowlAndBreathesAsleep()
    {
        float bowl = fair.bowls[0];
        var atIt = Heard(fair, bowl, bowl + 45f).Where(h => h.name == BeastSounds.Grunt).ToArray();
        Assert.That(atIt.Length, Is.InRange(3, 14));
        var asleep = Heard(fair, 1f * Hour, 1f * Hour + 240f);
        TestContext.Out.WriteLine($"{atIt.Length} grunts at a bowl, {asleep.Count(h => h.name == BeastSounds.PigAsleep)} breaths in four minutes of the night");
        Assert.IsEmpty(asleep.Where(h => h.name == BeastSounds.Grunt));
        Assert.That(asleep.Count(h => h.name == BeastSounds.PigAsleep), Is.InRange(4, 48));
    }

    [Test]
    public void TheCatSaysOneThingAndOnlyOverAFish()
    {
        var v = Made();
        Assert.IsEmpty(Heard(v, 0f, 24f * Hour).Where(h => h.name == BeastSounds.Mew));
        Beast came = null;
        float t = 0f;
        for (float hour = 8f; hour < 17f && came != v.cat; hour += 0.1f)
        {
            v = Made();
            t = hour * Hour;
            var roof = v.CatsRoofs.FirstOrDefault(r => r.from < t && t < r.to).at;
            if (roof != null) came = v.Fish(Flat(roof.foot), t);
        }
        Assert.AreSame(v.cat, came);
        Assert.AreEqual(1, Heard(v, t, t + 60f).Count(h => h.name == BeastSounds.Mew));
    }

    [Test]
    public void AWholeDayIsMostlyQuiet()
    {
        var all = Heard(fair, 0f, 24f * Hour);
        foreach (var g in all.GroupBy(h => h.name).OrderBy(g => g.Key)) TestContext.Out.WriteLine($"{g.Key}: {g.Count()} in a day of {24f * Hour:0} s");
        var crows = all.Where(h => h.name == BeastSounds.Crow).Select(h => h.at).ToArray();
        Assert.AreEqual(fair.crows.Count, crows.Length);
        for (int k = 1; k < crows.Length; k++) Assert.Greater(crows[k] - crows[k - 1], 20f, "one cock, never answered");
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
                if (b.day.At(t).stay is { perched: true } or { leaps: true }) continue;
                if (!(b == v.cat && at.y > ground.height(Flat(at)) + 0.3f) && !ground.Free(Flat(at)) && (ground.Nearest(Flat(at)) - Flat(at)).magnitude > 0.3f) bad.Add($"{b.name} where nobody can stand at {t / Hour:0.00}");
            }
        }
        TestContext.Out.WriteLine($"day {day}: {v.chases.Count} chases, {v.docks.Count} times on the dock, the head {(float.IsNaN(v.headGiven) ? "not given" : "given")}");
        Assert.IsEmpty(bad, string.Join("\n", bad.Take(12)));
    }

    [Test, Category("Long")]
    public void EveryWorldsVillageHasItsPeopleAndItsAnimals([NUnit.Framework.Range(1, 40)] int seed)
    {
        var there = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        var alive = HomeVillageAlive.Of(there, HomeVillageAlive.Crowd(TalkTowns.Home(there, null), there), rows, frames, 3, DaySky.Fair());
        Assert.IsEmpty(alive.apart.left.Concat(new VillageBeasts(alive).apart.left), "nothing of the village is left out");
    }

    static float At(float skyHour)
    {
        float t = 0f;
        while (fair.alive.HourAt(t) < skyHour) t += 1f;
        return t;
    }

    [Test]
    public void OfAnAfternoonAndAnEveningTheOldDogGetsUpForWhatIsNearSlowlyAndNotEveryTime()
    {
        int lying = 0, went = 0;
        for (float h = 14f; h < 21.75f; h += 0.125f)
        {
            float t = At(h);
            var w = Made();
            var n = w.dog.day.At(t);
            Vector2 lies = Flat(n.at), inland = (w.middle - lies).normalized, thrower = lies + inland * Mathf.Min(12f, (w.middle - lies).magnitude), thrown = lies + inland * Mathf.Min(6f, (w.middle - lies).magnitude * 0.5f);
            bool goes = w.Fetches(thrown, thrower, t);
            if (n.stay.Goes || !BeastMoves.Down(n.stay.does)) Assert.IsFalse(goes, $"{h}: he is about his own business");
            else lying++;
            if (!goes) continue;
            went++;
            Assert.IsNull(w.HasInHisMouth(t + BeastMoves.Rises(AshoreKind.Dog) + VillageBeasts.Thinks), "not at once");
            float till = w.dog.errandTo;
            Smooth(w, w.all.IndexOf(w.dog), t, till + 30f, 2.2f);
            Assert.IsFalse(w.Fetches(Flat(w.dog.day.At(till + 5f).at) + Vector2.one, thrower, till + 5f), $"{h}: he has only just lain down");
        }
        TestContext.Out.WriteLine($"thrown to him 62 times while he lay {lying} times: he went {went}");
        Assert.Greater(went, lying * 0.6f);
        Assert.Less(went, lying);
    }

    [Test]
    public void OfAnEveningHeGoesOnlyForWhatFallsNearHim()
    {
        var w = Made();
        float t = At(15.4f);
        var lies = Flat(w.dog.day.At(t).at);
        Assert.IsFalse(w.Fetches(lies - plan.site.toSea * (VillageBeasts.NearWhenOld + 2f), w.middle, t));
        Assert.IsTrue(w.Fetches(lies - plan.site.toSea * 8f, lies - plan.site.toSea * 12f, t));
    }
}
