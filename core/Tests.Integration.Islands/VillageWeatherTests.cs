// The villages in all weathers (-village-weather; VillageDay, VillageRain, VillageFog, NoneThrough, HomeVillageParts): over a whole day at a tenth of a second nobody is in anybody, in the home village on several seeds, the near isle's and the ordinary islands' homes; within a minute of real rain everybody is under a roof but the one child who never goes in, and for a cloud ten kilometres off nobody stirs; the lid is on the fire and the mats are in while it rains and out again after; by day in fog somebody stands at the landing with a lamp; the ten minutes before the great storm end with every door barred; two machines have the same day. In an islands' world of its own, for an island keeps the village laid on it, and other classes lay theirs with the made village off.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class VillageWeatherTests
{
    const int Day = 3;

    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static readonly Dictionary<string, WayGround> grounds = new();
    static bool wasMade;
    static IslandWorld before;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    [OneTimeSetUp]
    public void Read()
    {
        wasMade = HomeVillageLaid.Made;
        before = IslandWorld.Use(new IslandWorld(new IslandOptions()));
        HomeVillageLaid.Made = true;
        rows = new PeopleRows(People("people.txt"), People("parts.txt"));
        frames = PersonFrame.Read(People("bodies.txt"));
    }

    [OneTimeTearDown]
    public void Left()
    {
        HomeVillageLaid.Made = wasMade;
        IslandWorld.Use(before);
        HomeVillageMade.Hand(() => HomeIslandGround.Made.Plan, HomeIslandGround.Made);
    }

    static LiveVillage Village(string which, HomeStormDue due = null)
    {
        if (which == "near") return new NearVillageAlive(new NearIsleLaid().Plan, new Vector2(400f, -300f), rows, frames, 50f);
        if (which.StartsWith("homes")) return new HomesAlive(HomesLandTests.Made(int.Parse(which.Substring(6))).land.places[0], new Vector2(120f, 40f), rows, frames, 50f);
        return HomeVillageAlive.Of(IslandPlan.Home(int.Parse(which.Substring(5))), rows, frames, Day, null, null, due);
    }

    static VillageDay Lived(LiveVillage v, string which, VillageSky sky)
    {
        if (!grounds.TryGetValue(which, out var ground)) grounds[which] = ground = v.WaysGround();
        return VillageDay.Lay(v, sky, ground);
    }

    static VillageSky ShowerAt(LiveVillage v, float hour, float lasts = 140f) => VillageSky.Shower((v.SecondsAt(hour), v.SecondsAt(hour) + 25f, v.SecondsAt(hour) + 25f + lasts));

    static List<string> InOneAnother(LiveVillage v)
    {
        var wrong = new List<string>();
        var people = v.life.people;
        var at = new Vector3?[people.Count];
        for (int k = 0; k * 0.1f < 24f * v.secondsAnHour; k++)
        {
            float t = k * 0.1f;
            for (int i = 0; i < at.Length; i++) at[i] = v.life.Where(people[i], t) is { seen: true } n ? n.at : null;
            for (int i = 0; i < at.Length; i++)
                for (int j = i + 1; j < at.Length; j++)
                {
                    if (at[i] is not { } p || at[j] is not { } q || Mathf.Abs(p.y - q.y) > 1.5f) continue;
                    float d = new Vector2(p.x - q.x, p.z - q.z).magnitude;
                    if (d >= 0.385f || Enumerable.Range(-15, 31).Any(n => NoneThrough.Held(people[i], people[j], t + 0.1f * n))) continue;
                    wrong.Add($"{people[i].name} and {people[j].name} {d:0.00} m apart at {t:0.0} s");
                }
        }
        return wrong;
    }

    [Test]
    public void AFriendWhoJoinsWithAnotherWeatherLaysTheDayAgainByTheHosts()
    {
        PaceSettings mine = PaceSettings.Default, hosts = PaceSettings.Default;
        hosts.weatherStart += 4000.0;
        var asked = new DayAsked(Day, 0, mine);
        Assert.That(asked.Is(Day, 0, mine), Is.True, "it is laid once");
        Assert.That(asked.Is(Day, 0, hosts), Is.False, "the day stands by the friend's own weather");
        Assert.That(asked.Is(Day, 1, mine) || asked.Is(Day + 1, 0, mine), Is.False);
        float[] Rains(PaceSettings pace) => Enumerable.Range(0, 12).SelectMany(day => VillageSky.Of(1, World.HomeCentre, day, TalkSettings.Default, pace).rain.Select(r => r.from + day * 10000f)).ToArray();
        Assert.That(Rains(mine), Is.Not.EqualTo(Rains(hosts)), "the two weathers rain at the same moments, and nothing would have been seen");
    }

    [Test]
    public void NobodyIsInAnybodyOverAWholeDayDryAndWet([Values("home 1", "home 2", "home 5", "near", "homes 0", "homes 2", "homes 5")] string which, [Values(false, true)] bool rains)
    {
        var v = Village(which);
        var day = Lived(v, which, rains ? ShowerAt(v, 15f) : new VillageSky());
        TestContext.Out.WriteLine($"{which}: {v.life.people.Count} people, {day.ways.Found} would have met, {day.ways.Left} left {string.Join("; ", day.ways.left)}");
        var wrong = InOneAnother(v);
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(12)));
    }

    [Test]
    public void AtNoneOfTheHomesIsAnybodyInAnybodyWheneverItRains([NUnit.Framework.Range(0, 11)] int home)
    {
        string which = "homes " + home;
        foreach (float hour in new[] { 0f, 7.5f, 15f, 18.4f })
        {
            var v = Village(which);
            Lived(v, which, hour > 0f ? ShowerAt(v, hour) : new VillageSky());
            var wrong = InOneAnother(v);
            Assert.IsEmpty(wrong, $"rain at {hour}: " + string.Join("\n", wrong.Take(12)));
        }
    }

    [Test]
    public void NobodyLeapsOrFliesInTheRain([Values("home 1", "home 3", "near", "homes 2")] string which)
    {
        var v = Village(which);
        Lived(v, which, ShowerAt(v, 11f));
        var wrong = new List<string>();
        foreach (var p in v.life.people)
        {
            LiveNow last = default;
            for (float t = 0f; t < 24f * v.secondsAnHour; t += 0.1f)
            {
                var n = v.life.Now(p, t);
                if (n.seen && last.seen && !n.stay.rides && !last.stay.rides && (n.at - last.at).magnitude > 0.62f) wrong.Add($"{p.name} at {t:0.0} s: {(n.at - last.at).magnitude:0.0} m from {last.act.name} to {n.act.name}");
                last = n;
            }
        }
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(12)));
    }

    [Test]
    public void WithinAMinuteOfRealRainEverybodyIsUnderARoofButTheOneWhoNeverGoesIn([Values("home 1", "home 2", "home 4", "near", "homes 0", "homes 2")] string which, [Values(7.5f, 10f, 15f, 18.4f)] float hour)
    {
        var v = Village(which);
        var sky = ShowerAt(v, hour);
        var day = Lived(v, which, sky);
        var spell = sky.rain[0];
        var odd = day.rain.neverIn.Select(n => n.who).ToList();
        Assert.LessOrEqual(odd.Count, 1);
        for (float t = spell.from + 60f; t < spell.to; t += 1f)
            foreach (var p in v.life.people)
            {
                var n = v.life.Now(p, t);
                if (!n.seen || odd.Contains(p.index) || p.stays.Exists(x => x.rides && x.to > spell.drops - 5f && x.from < spell.to + 20f)) continue;
                Assert.IsTrue(day.rain.Under(n.at) || !n.stay.Walks && n.stay.post.roofed, $"{p.name} is out in it {t - spell.from:0} s on: {n.act.name}; {string.Join(" | ", p.stays.Where(s => s.to > spell.drops - 30f && s.from < spell.to + 60f).Select(s => $"{s.from - spell.from:0}..{s.to - spell.from:0} {(s.Walks ? $"{s.going} {s.Metres:0} m" : s.post.place)}"))}");
            }
        foreach (int who in odd) Assert.IsFalse(day.rain.Under(v.life.Now(v.life.people[who], spell.from + 60f).at), "the one who never goes in is under a roof");
        int before = Enumerable.Range(0, v.life.people.Count).Count(i => v.life.Now(v.life.people[i], spell.drops - 5f).seen), after = Enumerable.Range(0, v.life.people.Count).Count(i => v.life.Now(v.life.people[i], spell.to + 50f).seen);
        if (hour is > 8f and < 17f) Assert.GreaterOrEqual(after, before * 0.4f, $"and then everybody is out again: {string.Join("\n", v.life.people.Select(p => p.name + ": " + string.Join(" | ", p.stays.Where(s => s.to > spell.drops - 30f && s.from < spell.to + 150f).Select(s => $"{s.from - spell.from:0}..{s.to - spell.from:0} {(s.Walks ? $"{s.going} {s.Metres:0} m" : s.post.place)}"))))}");
    }

    [Test]
    public void ForACloudTenKilometresOffNobodyStirs()
    {
        var at = World.Of(IslandPlan.Home(1).village);
        var s = TalkSettings.Default;
        int day = 7;
        var here = VillageSky.Of(1, at, day, s, PaceSettings.Default);
        Assert.IsNotEmpty(here.rain, "it rains on the seventh day of world 1");
        var spell = here.rain[0];
        double when = VillageSky.Begins(at, day, s) + spell.from + 30f;
        Assert.Greater(TalkTowns.Here(1, at, when, 10f).rain, VillageSky.DropsFrom);
        var off = Enumerable.Range(0, 24).Select(k => at + 10000f * new Vector2(Mathf.Sin(k * Mathf.PI / 12f), Mathf.Cos(k * Mathf.PI / 12f))).Where(p => TalkTowns.Here(1, p, when, 10f).rain < VillageSky.DropsFrom).ToList();
        Assert.IsNotEmpty(off, "somewhere ten kilometres off it is dry");
        var dry = off.Take(8).Select(p => VillageSky.Of(1, p, day, s, PaceSettings.Default)).FirstOrDefault(x => !x.rain.Exists(r => r.drops < spell.to + 60f && r.to > spell.drops - 60f));
        Assert.IsNotNull(dry, "a village ten kilometres from the shower knows nothing of it");
        dry.fog.Clear();
        var v = Village("home 1");
        var lived = Lived(v, "home 1", dry);
        int out_ = 0;
        for (float t = spell.drops; t < spell.to; t += 1f)
            foreach (var p in v.life.people)
            {
                var n = v.life.Now(p, t);
                if (!n.seen) continue;
                out_++;
                Assert.IsFalse(!n.stay.Walks && (n.stay.post.place.StartsWith("drops") || n.stay.post.place.StartsWith("under roof")), $"{p.name} is under a roof for rain ten kilometres off");
            }
        Assert.Greater(out_, 500, "they are out at what they do");
        Assert.AreEqual(0f, lived.Put(HomeStorm.Fire, spell.from + 30f), "no lid on the fire");
    }

    [Test]
    public void TheLidIsOnAndTheMatsAreInWhileItRainsAndOutAgainAfter([Values(1, 2, 3)] int seed)
    {
        var v = Village("home " + seed);
        var sky = ShowerAt(v, 15f);
        var day = Lived(v, "home " + seed, sky);
        var s = sky.rain[0];
        foreach (string id in new[] { HomeStorm.Fire, HomeStorm.Mats, HomeStorm.Washing })
        {
            Assert.AreEqual(0f, day.Put(id, s.drops), id);
            Assert.AreEqual(1f, day.Put(id, s.from + 45f), id);
            Assert.AreEqual(1f, day.Put(id, s.to), id);
            Assert.AreEqual(0f, day.Put(id, s.to + 150f), id);
        }
        Assert.IsTrue(day.rain.said.Any(x => x.words == HomeVillageAlive.LidWords && x.who == HomeCast.Ratasen));
    }

    [Test]
    public void ByDayInFogSomebodyStandsAtTheLandingWithALamp([Values("home 1", "near", "homes 2")] string which)
    {
        var v = Village(which);
        var day = Lived(v, which, new VillageSky().WithFog(v.SecondsAt(7f), v.SecondsAt(14f)));
        int held = 0, all = 0;
        for (float t = v.SecondsAt(8f); t < v.SecondsAt(13.5f); t += 1f)
        {
            all++;
            if (v.life.people.Any(p => v.life.Now(p, t) is { seen: true, walks: false } n && n.stay.post.place is "fog watch" or "fog bell")) held++;
            foreach (var p in v.life.people)
                if (v.life.Now(p, t) is { seen: true, walks: false } on && on.stay.post?.place == "fog watch") Assert.AreEqual(PersonThing.Lantern, on.act.thing, "the lamp is in the hand all through the watch");
        }
        Assert.Greater(held, all * 0.8f);
        if (which == "home 1") Assert.Greater(day.fog.strokes.Count, 8, "the bell is struck now and then");
        Assert.IsEmpty(InOneAnother(v));
    }

    [Test]
    public void TheTenMinutesBeforeTheGreatStormEndWithEveryDoorBarred([Values(1, 2, 3)] int seed)
    {
        float comes = 700f;
        var due = new HomeStormDue(comes, 600f, true);
        var v = Village("home " + seed, due);
        var plan = ((HomeVillageAlive)v).plan;
        Lived(v, "home " + seed, new VillageSky());
        foreach (var h in plan.huts.Where(h => h.household.People > 0))
        {
            Assert.IsFalse(due.At(comes - 600f).Barred(h.index), $"{h.name} is open ten minutes before");
            Assert.IsTrue(due.At(comes - 1f).Barred(h.index), $"{h.name} is not barred");
        }
        var out_ = v.life.people.Where(p => v.life.Now(p, comes - 1f).seen).Select(p => p.index).ToList();
        CollectionAssert.AreEqual(new[] { HomeCast.Niloth }, out_, "only the one with the lamp on the dock is out");
        for (float t = comes - 575f; t < comes - 100f; t += 5f) Assert.Greater(due.At(t).Raised, 0.9f, "the great sail is up while a raft a kilometre out can still come in");
        var wrong = InOneAnother(v);
        Assert.IsEmpty(wrong, string.Join("\n", wrong.Take(12)));
    }

    [Test]
    public void AHandCanBeLentAtEveryBoatWhileItIsHauledAndAtNoneOnceTheStormBlows([Values(1, 2)] int seed)
    {
        var due = new HomeStormDue(700f, 600f, true);
        var v = (HomeVillageAlive)Village("home " + seed, due);
        var boats = new HashSet<int>();
        int near = 0, all = 0;
        for (float t = 90f; t < 700f; t += 1f)
            foreach (var g in HomeStormGrips.Of(v.plan, due.At(t)))
            {
                boats.Add(g.boat);
                Assert.GreaterOrEqual(g.who, 0, "somebody is at it");
                var by = v.life.Now(v.life.people[g.who], t);
                Assert.IsTrue(by.seen, $"{by.act?.name}");
                float off = new Vector2(by.at.x - g.at.x, by.at.z - g.at.z).magnitude;
                Assert.Less(off, 7f, $"{v.life.people[g.who].name} is at the boat {g.boat} at {t:0}");
                all++;
                if (off < 2.6f) near++;
                var eye = g.at + new Vector3(0.6f, 0.7f, 0.6f);
                Assert.AreEqual(g.Key, HomeStormGrips.Taken(new[] { g }, eye, (g.at - eye).normalized, 0.6f)?.Key);
                Assert.IsNull(HomeStormGrips.Taken(new[] { g }, eye, (eye - g.at).normalized, 0.6f), "not behind one's back");
            }
        Assert.GreaterOrEqual(boats.Count, 5);
        Assert.Greater(near, all * 0.8f, "but at a sharp corner");
        for (float t = 700f; t < 1300f; t += 5f) Assert.IsEmpty(HomeStormGrips.Of(v.plan, due.At(t)));
    }

    [Test]
    public void TwoMachinesHaveTheSameDay()
    {
        LiveVillage a = Village("home 1"), b = Village("home 1");
        Lived(a, "home 1", ShowerAt(a, 15f));
        Lived(b, "home 1", ShowerAt(b, 15f));
        for (float t = 1190f; t > 250f; t -= 3.7f)
            for (int i = 0; i < a.life.people.Count; i++)
            {
                LiveNow x = a.life.Now(a.life.people[i], t), y = b.life.Now(b.life.people[i], t);
                Assert.AreEqual(x.seen, y.seen);
                if (x.seen) Assert.AreEqual((x.at, x.act.name), (y.at, y.act.name));
            }
    }

    [Test]
    public void FewOfTheVillagesPartsChangeAndAShowerChangesOnlyWhatIsTakenIn()
    {
        var plan = ((HomeVillageAlive)Village("home 1")).plan;
        HashSet<string> shower = new HomeVillageParts(plan, false).changes, storm = new HomeVillageParts(plan, true).changes;
        TestContext.Out.WriteLine($"a shower changes {string.Join(", ", shower)}; a storm {string.Join(", ", storm.Except(shower))}");
        Assert.IsTrue(shower.IsSubsetOf(storm));
        Assert.That(shower.Count, Is.InRange(2, 8));
        Assert.IsFalse(shower.Any(k => k.StartsWith("house")), "no house is made again for a shower");
        Assert.AreEqual(HomeVillageParts.Said(HomeStorm.Calm), HomeVillageParts.Said(HomeStorm.Shower(_ => 0f)));
    }

    static string Drawn(HomeVillageShapes s)
    {
        var said = new System.Text.StringBuilder();
        void Mesh(string name, KitMesh m) => said.Append(name).Append(' ').Append(string.Join(",", m.skins.OrderBy(k => k.look, System.StringComparer.Ordinal).Select(k => $"{k.look} {k.vertices.Count} {k.triangles.Count} {k.vertices.Aggregate(Vector3.zero, (a, b) => a + b)}"))).Append('\n');
        Mesh("homes", s.homes);
        Mesh("between", s.between);
        Mesh("stops", s.stops);
        Mesh("waits", s.waits);
        Mesh("waits and stops", s.waitsAndStops);
        Mesh("far", s.far);
        Mesh("far tree", s.farTree);
        foreach (var (part, mesh) in s.apart) Mesh(part.key + " " + part.sum, mesh);
        said.Append(string.Join(" ", s.parts.changes.OrderBy(k => k, System.StringComparer.Ordinal))).Append('\n').Append(string.Join(" ", s.parts.showers.OrderBy(k => k, System.StringComparer.Ordinal)));
        said.Append('\n').Append(s.stain.wide).Append(' ').Append(s.stain.high).Append(' ').Append(s.stain.from).Append(' ').Append(s.stain.heights.Aggregate(0.0, (a, b) => a * 0.999 + b)).Append('\n').Append(s.heard.list);
        return said.Append('\n').Append(s.lamps.Count).Append(' ').Append(s.rests.Count).ToString();
    }

    [Test]
    public void TheShapesBegunAsTheGameStartsAreTheOnesWorkedOutWhenTheVillageIsLaid()
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(1));
        var begun = HomeVillageShapes.Ahead(1, true, true);
        var ahead = HomeVillageShapes.Of(plan, begun, true, true);
        Assert.AreSame(begun.Result, ahead);
        Assert.Greater(ahead.apart.Count, 0);
        Assert.AreEqual(Drawn(HomeVillageShapes.Of(plan, null, true, true)), Drawn(ahead));
    }

    [Test]
    public void WhichPartsTheWeatherChangesIsReadFromItsFile()
    {
        var island = IslandPlan.Home(1);
        var plan = HomeVillageLaid.PlanOf(island);
        var (folder, shipped) = (RockKept.Folder, RockKept.Shipped);
        string at = Path.Combine(TestContext.CurrentContext.WorkDirectory, "parts-kept-" + System.Guid.NewGuid().ToString("N"));
        try
        {
            (RockKept.Folder, RockKept.Shipped) = (at, null);
            WorkKept.CodeFrom(() => "the tests");
            var made = HomeVillageParts.Kept(plan, island);
            Assert.AreEqual(1, Directory.GetFiles(at).Length);
            var read = HomeVillageParts.Kept(plan, island);
            Assert.AreNotSame(made, read);
            CollectionAssert.AreEquivalent(made.changes, read.changes);
            CollectionAssert.AreEquivalent(made.showers, read.showers);
            CollectionAssert.AreEquivalent(new HomeVillageParts(plan, true).changes, read.changes);
        }
        finally
        {
            WorkKept.CodeFrom(null);
            (RockKept.Folder, RockKept.Shipped) = (folder, shipped);
            if (Directory.Exists(at)) Directory.Delete(at, true);
        }
    }

    [Test]
    public void ShapesBegunForAnotherWorldAreNotTaken()
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(1));
        var begun = HomeVillageShapes.Ahead(2, true, true);
        Assert.AreNotSame(begun.Result, HomeVillageShapes.Of(plan, begun, true, true));
    }

    static byte[] Walked(HomeVillagePlan plan)
    {
        using var to = new MemoryStream();
        TownWayGround.OfHome(plan, 0f).Write(to);
        return to.ToArray();
    }

    [Test]
    public void AWorldsVillageIsBuiltAndWalkedByItsOwnPlanWhicheverWorldIsBegunLast()
    {
        HomeVillagePlan first = HomeVillageLaid.PlanOf(IslandPlan.Home(1)), second = HomeVillageLaid.PlanOf(IslandPlan.Home(2));
        string[] Sums(HomeVillagePlan p) => new HomeVillageParts(p, false).Made(HomeStorm.Calm).Select(x => x.key + " " + x.sum).ToArray();
        HomeVillageShapes.Of(first, null, true, true);
        var (made, walked) = (Sums(first), Walked(first));
        HomeVillageShapes.Of(second, null, true, true);
        CollectionAssert.AreNotEqual(made, Sums(second), "the two worlds' villages differ");
        CollectionAssert.AreEqual(made, Sums(first), "the first world's village, once a second is begun");
        CollectionAssert.AreEqual(walked, Walked(first), "where its people can walk");
    }
}
