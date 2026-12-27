// The new home from the eighth day to the fortieth and after (#1631, 206): something new every second day, each by one who lives there, later with no timber and never by somebody who did not come; nothing stands in anything, on the Door and on made islands (long: on the new homes of five worlds), and all of it is reached on foot; the roofs age each by its own day; the camp's ring greens and the ways darken; the lamps are lit one after another by somebody who stands there, and from the sea through the arch there is one to count for every home; nobody is in anybody or in a thing over a whole day, for five crews; the counts; two machines see the same; deeds saved before any of this open.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class NewHomeLivesTests
{
    const double Day = 1200.0;
    const float Hour = 50f;

    static NewHomeLaid laid;
    static EveningDoorIsle isle;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;

    static HomeVillagePlan Plan => laid.Plan.village;

    static NewHomeLife Life => NewHomeLife.On(laid.Plan);

    static string Under(params string[] path)
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(new[] { d.FullName, "unity", "Assets" }.Concat(path).ToArray());
            if (File.Exists(at) || Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(string.Join("/", path));
    }

    static NewHomeLaid Handed()
    {
        string folder = Under("StreamingAssets", EveningDoorHanded.FolderName);
        isle = EveningDoorHanded.Read(folder, DoorRock.Read(folder));
        return NewHomeLaid.HandIn(isle, EveningDoorHanded.Ground(isle));
    }

    [OneTimeSetUp]
    public void Laid()
    {
        laid = Handed();
        rows = new PeopleRows(File.ReadAllText(Under("Boat", "People", "people.txt")), File.ReadAllText(Under("Boat", "People", "parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(Under("Boat", "People", "bodies.txt")));
    }

    const double Landed = 0.625 * Day;

    static RisingDeeds Deeds(string crew = "all, with timber")
    {
        var d = new RisingDeeds();
        if (crew == "two crossings") d.Land(Landed, 0b010000111).Land(Landed + 3.0 * Day, 0b110111000);
        else if (crew == "the elders and the fishers") d.Land(Landed, 1 << HomeVillageData.Elders | 1 << HomeVillageData.FisherFamily);
        else d.Land(Landed);
        for (int k = 0; k < 6 && crew != "no timber"; k++) d.Bring(Landed + (k + 1) * Day, crew == "a little timber" ? 1 : 4);
        return d;
    }

    static readonly string[] Crews = { "all, with timber", "no timber", "two crossings", "the elders and the fishers", "a little timber" };

    static VillageRising At(double days, RisingDeeds d) => VillageRising.At(d.FirstLanding + days * Day, d, null, laid.Plan.places);

    static double Comes(LifeNow n, RisingDeeds d) => (n.done - d.FirstLanding) / Day;

    static NewHomeAlive OnDay(int day, double world, float hour)
    {
        double landed = world - (day + 0.18) * Day;
        var asked = new RisingDeeds().Land(landed);
        for (int k = 0; k < 6; k++) asked.Bring(landed + (k + 1) * Day, 4);
        Assert.IsTrue(RisingDeeds.TryRead(asked.Text, out var read));
        return new NewHomeAlive(laid.Plan, read, world - hour * Hour, EveningDoorPlace.Centre, rows, frames, Hour);
    }

    static List<string> Outdoors(NewHomeAlive home, float hour) => home.life.people.Where(p => home.Now(p.index, hour * Hour).seen).Select(p => p.name).ToList();

    [TestCase(9, 0.0, 18.75f), TestCase(9, 0.0, 19f), TestCase(14, 0.0, 12f), TestCase(9, 60.0 * Day, 19f)]
    public void AskedForByItsDayTheVillageHasItsPeople(int day, double world, float hour) => Assert.AreEqual(HomeCast.Count, Outdoors(OnDay(day, world, hour), hour).Count);

    [Test]
    public void AnEveningAtTheOldHomeIsDeepNightAtTheNewOneAndEverybodyIsIndoors()
    {
        float there = Warmth.LocalHour(18.75f, EveningDoorPlace.Centre.x);
        TestContext.Out?.WriteLine($"18.75 h at the old home is {there:0.00} h at the new one; 19 h there is {Warmth.LocalHour(19f, -EveningDoorPlace.Centre.x):0.00} h at the old");
        Assert.IsEmpty(Outdoors(OnDay(9, 0.0, there), there));
    }

    [Test]
    public void SomethingNewEverySecondDayAndEachByOneWhoLivesThere()
    {
        var d = Deeds();
        var all = Life.Of(At(200.0, d));
        CollectionAssert.AreEqual(Enumerable.Range(0, 17).Select(k => 8.0 + 2.0 * k), all.Select(n => Math.Round(Comes(n, d), 3)));
        Assert.IsEmpty(Life.leftOut, string.Join("; ", Life.leftOut));
        foreach (var t in NewHomeLife.All)
        {
            Assert.AreEqual(HomeCast.All[t.person].hut, t.hut, $"{t.name}: whose it is");
            Assert.IsNotEmpty(t.why, t.name);
        }
        var none = Deeds("no timber");
        var later = Life.Of(At(200.0, none));
        Assert.AreEqual(17, later.Count);
        for (int k = 0; k < all.Count; k++) Assert.Greater(Comes(later[k], none), Comes(all[k], d), all[k].Thing.name);
        var few = Deeds("the elders and the fishers");
        var theirs = Life.Of(At(400.0, few));
        Assert.IsTrue(theirs.All(n => n.Thing.hut is HomeVillageData.Elders or HomeVillageData.FisherFamily), "nobody makes a thing who did not come");
        Assert.Greater(theirs.Count, 3);
        Assert.IsEmpty(Life.Of(At(6.0, d)));
        for (double day = 8.5; day < 40.0; day += 2.0) Assert.AreNotEqual(string.Join("|", Keys(day - 2.0, d)), string.Join("|", Keys(day, d)), $"day {day} is not the day before last");
    }

    static IEnumerable<string> Keys(double day, RisingDeeds d) => NewHomeStands.At(laid.Plan, At(day, d)).Select(s => s.key);

    static void NothingInAnything(string where, NewVillagePlan on)
    {
        var life = NewHomeLife.On(on);
        var v = on.village;
        var feet = NewHomeFeet.On(on);
        foreach (var p in life.places)
        {
            var spots = p.points.Count > 0 ? p.points : new List<Vector2> { p.at, p.World(p.thing.half.x, p.thing.half.y), p.World(-p.thing.half.x, p.thing.half.y), p.World(p.thing.half.x, -p.thing.half.y), p.World(-p.thing.half.x, -p.thing.half.y) };
            if (p.thing.kind == LifeKind.OldBoard) continue;
            foreach (var q in spots)
            {
                foreach (var h in v.huts) Assert.Greater(h.Outside(q), 0.5f, $"{where}: {p.thing.name} in {h.name}");
                foreach (var s in v.shore) Assert.Greater(s.Outside(q), 0f, $"{where}: {p.thing.name} in {s.name}");
                foreach (var piece in v.pieces.Where(x => x.keep > 0f && x.kind != HomePieceKind.CanoeYard && NewVillage.WorkOf(x.kind) < 0)) Assert.Greater(piece.Outside(q), 0f, $"{where}: {p.thing.name} in {piece.name}");
                if (p.thing.kind != LifeKind.WhiteStones) foreach (var stump in life.stumps) Assert.Greater((p.points.Count > 0 ? (q - stump).magnitude : p.Outside(stump)), 0.2f, $"{where}: a stump in {p.thing.name}");
                foreach (var w in v.ways) Assert.Greater(w.Distance(q), w.wide * 0.5f, $"{where}: {p.thing.name} across {w.name}");
                foreach (var o in life.places.Where(o => o != p && o.thing.kind is not (LifeKind.OldBoard or LifeKind.WhiteStones))) Assert.Greater(o.Outside(q), 0.3f, $"{where}: {p.thing.name} in {o.thing.name}");
            }
        }
        var fire = v.site.middle;
        bool Grazes(Vector2 q) => new[] { Vector2.zero, Vector2.right, Vector2.left, Vector2.up, Vector2.down }.Any(o => feet.Free(q + o * 0.03f));
        void Reached(string what, Vector2 to)
        {
            Assert.IsTrue(feet.Joined(fire + (to - fire).normalized * 4.6f, to), $"{where}: no way to {what}");
            var line = feet.Way(fire + (to - fire).normalized * 4.6f, to);
            for (int i = 1; i < line.Count - 1; i++)
                for (float t = 0f; t <= 1f; t += 0.1f)
                    if (i < line.Count - 2) Assert.IsTrue(Grazes(Vector2.Lerp(line[i], line[i + 1], t)), $"{where}: through something on the way to {what}");
            float walked = 0f;
            for (int i = 1; i < line.Count; i++) walked += (line[i] - line[i - 1]).magnitude;
            Assert.Less(walked, 3f * (to - fire).magnitude + 20f, $"{where}: a long way round to {what}");
        }
        foreach (var h in v.huts.Where(h => h.form != HomeForm.Shed)) Reached(h.name, h.DoorOut);
        foreach (var p in life.places.Where(p => p.points.Count == 0)) Reached(p.thing.name, p.World(0f, p.thing.half.y + 0.9f));
        Reached("the water", v.Piece(HomePieceKind.Landing).at);
        Assert.AreEqual(8, life.lamps.Count(l => l != null), $"{where}: a lamp for every home");
        TestContext.Out.WriteLine($"{where}: {life.places.Count} of {NewHomeLife.All.Length} things find room; left out: {string.Join("; ", life.leftOut)}");
    }

    [Test]
    public void NothingStandsInAnythingAndAllOfItIsReachedOnFoot() => NothingInAnything("the Door", laid.Plan);

    [Test]
    public void OnOtherIslandsTooWhatFindsNoRoomIsLeftOut([ValueSource(nameof(Others))] (string biome, int seed) on)
    {
        var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(on.biome), on.seed, IslandScale.Large), out _);
        shape.kept = NewHome.On(shape, null, on.seed).ground.Kept();
        NothingInAnything($"{on.biome} {on.seed}", NewVillage.Lay(NewVillage.Ground(NewHome.On(shape, IslandMaker.Settle(shape, SiteGrant.None), on.seed))));
    }

    static readonly (string, int)[] Others = { ("palms", 4116), ("thorn", 4103), ("downs", 4117), ("jungle", 4110), ("mangrove", 4112) };

    [Test, Category("Long")]
    public void OnTheNewHomesOfFiveWorlds()
    {
        var plans = new NewVillagePlan[5];
        Parallel.For(0, 5, new ParallelOptions { MaxDegreeOfParallelism = 4 }, k => plans[k] = NewVillage.Lay(NewVillage.Ground(NewHome.Of(k + 1, IslandWorld.Current.HandMade(k + 1)))));
        for (int k = 0; k < 5; k++) NothingInAnything($"world {k + 1}", plans[k]);
    }

    [Test]
    public void ARoofAgesByItsOwnDay()
    {
        Assert.Less(NewHomeLife.RoofAge(5f, 0), 0f, "straw yellow for a week");
        Assert.That(NewHomeLife.RoofAge(16f, 0), Is.InRange(0.3f, 0.5f), "then honey");
        Assert.Greater(NewHomeLife.RoofAge(40f, 0), 0.9f, "then grey brown");
        float Grey(int hut, float days)
        {
            var r = RisingHome.Make(Plan, Plan.huts[hut], RisingHome.Steps, days);
            float all = 0f, old = 0f;
            foreach (var g in r.grown.Where(g => g.look == CityLooks.HomeStrands))
                for (int i = 0; i < g.triangles.Count; i++)
                {
                    all++;
                    old += 0.5f * (int)(g.UvOf(g.triangles[i]).y * TidePaint.Rows / TidePaint.Courses);
                }
            return old / all;
        }
        var d = Deeds();
        var now = At(16.0, d);
        var homes = now.things.Where(t => t.kind == RisingKind.Home).OrderBy(t => t.done).ToList();
        float first = NewHomeLife.RoofAge((float)((now.now - homes[0].done) / Day), homes[0].which), last = NewHomeLife.RoofAge((float)((now.now - homes[^1].done) / Day), homes[^1].which);
        Assert.Greater(first, last + 0.1f, "the first home and the last are told apart");
        Assert.Greater(Grey(0, 15f), Grey(0, 0f) + 0.05f);
        Assert.Greater(Grey(0, 39f), Grey(0, 15f) + 0.05f);
        Assert.IsTrue(NewHomeLife.Moss(40f) == 0f && NewHomeLife.Moss(80f) > 0.3f, "the moss comes much later");
    }

    [Test]
    public void TheGroundRemembers()
    {
        var d = Deeds();
        var camp = laid.Plan.camp.fire + HomeVillageSite.Compass(100f) * 5f;
        Assert.Greater(laid.Worn(camp, At(2.0, d)), 0.6f, "the camp's ring is bare");
        Assert.Greater(laid.Worn(camp, At(12.0, d)), 0.2f);
        Assert.Less(laid.Worn(camp, At(30.0, d)), 0.02f, "and has greened over by the thirtieth day");
        var to = Life.trails.Find(t => t.kind == LifeKind.Lookout).line;
        var on = Vector2.Lerp(to[^2], to[^1], 0.3f);
        float[] seen = new[] { 18.0, 22.5, 27.0, 36.0 }.Select(x => laid.Worn(on, At(x, d))).ToArray();
        Assert.AreEqual(0f, seen[0], "nobody goes there yet");
        Assert.IsTrue(seen[1] > 0f && seen[2] > seen[1] && seen[3] > seen[2], "one sees the path being made: " + string.Join(", ", seen));
        var door = Plan.huts[HomeVillageData.Kept].DoorOut;
        Assert.Greater(laid.Worn(door, At(20.0, d)), 0.85f, "bare at the doors");
        Assert.Greater(laid.Worn(Plan.site.middle + Vector2.right * 3f, At(20.0, d)), 0.85f, "and round the fire");
    }

    static NewHomeAlive On(int day, string crew = "all, with timber", NewHomeLaid of = null) => new((of ?? laid).Plan, Deeds(crew), day * Day, Vector2.zero, rows, frames, Hour);

    static LiveNow Now(NewHomeAlive a, int who, float seconds) => a.life.Now(a.life.people[who], seconds);

    [Test]
    public void TheLampsAreLitOneAfterAnotherBySomebodyWhoStandsThere([Values(16, 28, 41)] int day)
    {
        var a = On(day);
        var hours = Enumerable.Range(0, 9).Where(h => h != HomeVillageData.Shed).Select(h => NewHomeEvening.LitAt(h)).OrderBy(h => h).ToArray();
        for (int k = 1; k < hours.Length; k++) Assert.Greater(hours[k] - hours[k - 1], 0.1f, "one after another");
        foreach (var h in Plan.huts.Where(h => h.form != HomeForm.Shed))
        {
            int who = NewHomePosts.Lighter(h.index);
            Assert.AreEqual(h.index, HomeCast.All[who].hut);
            var n = Now(a, who, a.SecondsAt(NewHomeEvening.LitAt(h.index)));
            Assert.IsTrue(n.seen && (new Vector2(n.at.x, n.at.z) - Life.lamps[h.index].Value).magnitude < 1.3f, $"day {day}: {HomeCast.All[who].is_} is {(new Vector2(n.at.x, n.at.z) - Life.lamps[h.index].Value).magnitude:0.0} m from the lamp of {h.name} as it is lit");
        }
        if (day < 40) return;
        var kal = Now(a, NewHomePosts.LightsTheWay, a.SecondsAt(NewHomeEvening.WayAt));
        Assert.Less((new Vector2(kal.at.x, kal.at.z) - Life.Place(LifeKind.WayLamp).at).magnitude, 1.3f, $"the lamp at the landing, Kal {(kal.walks ? "walks" : kal.stay.post.place)}");
    }

    [Test]
    public void FromTheSeaThroughTheArchThereIsALampToCountForEveryHome()
    {
        var eye = NewHomeLaid.SeenFrom;
        var from = new Vector3(eye.x, 6f, eye.y);
        foreach (var h in Plan.huts.Where(h => h.form != HomeForm.Shed))
        {
            var lamp = Life.lamps[h.index].Value;
            var to = new Vector3(lamp.x, Plan.Ground(lamp) + 1.7f, lamp.y);
            var hidden = new List<string>();
            foreach (var o in Plan.huts)
                for (float t = 0.8f; t < 0.9995f; t += 0.0005f)
                {
                    var p = Vector3.Lerp(from, to, t);
                    if (o.Outside(new Vector2(p.x, p.z)) < 0.2f && p.y > o.floor - 0.5f && p.y < o.floor + 4f) hidden.Add(o.name);
                }
            Assert.IsEmpty(hidden.Distinct(), $"the lamp of {h.name} is behind {string.Join(" and ", hidden.Distinct())}");
            for (float t = 0.02f; t < 0.985f; t += 0.002f)
            {
                var p = Vector3.Lerp(from, to, t);
                Assert.Less(isle.Height(new Vector2(p.x, p.z)), p.y, $"the land hides the lamp of {h.name} {t:0.00} of the way");
                Assert.IsFalse(isle.arch.StoneAt(new Vector2(p.x, p.z), out float bottom, out float top) && p.y > bottom && p.y < top, $"the arch hides the lamp of {h.name}");
            }
        }
    }

    [Test]
    public void NobodyIsInAThingOverAWholeDay([ValueSource(nameof(Crews))] string crew)
    {
        var bad = new List<string>();
        foreach (int day in new[] { 9, 23, 41 })
        {
            var a = On(day, crew);
            var boxes = new NewHomeMade(laid.Plan, VillageRising.At((day + 0.5) * Day, Deeds(crew), null, laid.Plan.places), null).pieces.SelectMany(p => p.solids.Select(b => (b, p.stood))).Where(x => !new[] { "step", "floor", "deck" }.Any(w => x.b.what.Contains(w))).ToList();
            foreach (var p in a.life.people)
                for (float t = 6f * Hour; t < 23f * Hour; t += 0.5f)
                {
                    var n = a.life.Now(p, t);
                    if (!n.seen || !n.walks && n.stay.post.posture is Posture.Seat or Posture.Lying) continue;
                    foreach (var (b, s) in boxes)
                        if ((b.middle - n.at).sqrMagnitude < 60f && b.Holds(n.at + Vector3.up * 0.55f, -0.04f)) bad.Add($"day {day}: {p.name} in {b.what}{(n.walks ? ", walking" : ", at " + n.stay.post.place)}");
                }
        }
        Assert.IsEmpty(bad, $"{crew}: {bad.Count}\n" + string.Join("\n", bad.GroupBy(x => x).Select(g => $"{g.Count() * 0.5f:0.0} s {g.Key}").Take(30)));
    }

    [Test]
    public void NobodyIsInAnybodyOverAWholeDay([ValueSource(nameof(Crews))] string crew)
    {
        var bad = new List<string>();
        foreach (int day in new[] { 9, 23, 41 })
        {
            var a = On(day, crew);
            for (float t = 5f * Hour; t < 23f * Hour; t += 0.5f)
            {
                var now = a.life.people.Select(p => (p, n: a.life.Now(p, t))).Where(x => x.n.seen).ToList();
                for (int i = 0; i < now.Count; i++)
                    for (int j = 0; j < i; j++)
                        if ((now[i].n.at - now[j].n.at).magnitude is var d && d < 0.34f && !Held(now[i].p.index, now[j].p.index)) bad.Add($"day {day}: {now[i].p.name} ({Of(now[i].n)}) and {now[j].p.name} ({Of(now[j].n)}) near {t / Hour:0.0}");
            }
        }
        static bool Held(int a, int b) => (a, b) is (HomeCast.Potath, HomeCast.Viri) or (HomeCast.Viri, HomeCast.Potath);
        static string Of(LiveNow n) => n.walks ? "walks" : n.stay.post.place;
        Assert.IsEmpty(bad, $"{crew}: {bad.Count * 0.5f:0.0} s\n" + string.Join("\n", bad.GroupBy(x => x).Select(g => $"{g.Count() * 0.5f:0.0} s {g.Key}").Take(40)));
    }

    [Test]
    public void WhatIsNewCostsLessThanHalfAsMuchAgain()
    {
        const int thingsBefore = 42, wholeBefore = 482288, plainBefore = 68203, solidsBefore = 196, lampsBefore = 14;
        NewHomeMade before = null;
        foreach (double day in new[] { 0.3, 7.0, 8.0, 16.0, 28.0, 40.0, 70.0, 120.0 })
        {
            var m = new NewHomeMade(laid.Plan, At(day, Deeds()), before);
            int solids = m.pieces.Sum(p => p.solids.Count), lamps = m.pieces.Sum(p => p.lamps.Count);
            TestContext.Out.WriteLine($"| {day} | {m.pieces.Count} | {m.NearTriangles:n0} | {m.PlainTriangles:n0} | {solids} | {lamps} | {m.made} made again |");
            Assert.Less(m.pieces.Count, thingsBefore * 1.5f);
            Assert.Less(m.NearTriangles, wholeBefore * 1.5f);
            Assert.Less(m.PlainTriangles, plainBefore * 1.5f);
            Assert.Less(solids, solidsBefore * 1.5f);
            Assert.LessOrEqual(lamps, lampsBefore * 1.5f);
            before = m;
        }
    }

    [Test]
    public void TwoMachinesSeeTheSameDay()
    {
        var other = Handed();
        laid = laid ?? other;
        var d = Deeds();
        Assert.IsTrue(RisingDeeds.TryRead(d.Text, out var read));
        foreach (double day in new[] { 9.3, 22.0, 40.4 })
            CollectionAssert.AreEqual(NewHomeStands.At(laid.Plan, At(day, d)).Select(s => (s.key, s.corner, s.turn)), NewHomeStands.At(other.Plan, VillageRising.At(read.FirstLanding + day * Day, read, null, other.Plan.places)).Select(s => (s.key, s.corner, s.turn)), $"day {day}");
        NewHomeAlive a = On(30), b = On(30, of: other);
        for (float t = 0f; t < 24f * Hour; t += 7f)
            for (int i = 0; i < HomeCast.Count; i++)
            {
                LiveNow x = Now(a, i, t), y = Now(b, i, t);
                Assert.IsTrue(x.seen == y.seen && (!x.seen || x.at == y.at && x.turn == y.turn && x.act == y.act), $"{HomeCast.All[i].is_} at {t / Hour:0.0}");
            }
    }

    [Test]
    public void ASaveFromBeforeOpens()
    {
        const string kept = "rising1;0;-1;750:-1;1950:4,3150:4,4350:4,5550:4,6750:4,7950:4";
        Assert.IsTrue(RisingDeeds.TryRead(kept, out var d));
        Assert.AreEqual(kept, d.Text);
        var stands = NewHomeStands.At(laid.Plan, At(40.0, d));
        Assert.AreEqual(17, stands.Count(s => s.slot != null && s.slot.StartsWith("life ")));
        CollectionAssert.AllItemsAreUnique(stands.Select(NewHomeMade.SlotOf));
    }

    [Test]
    public void ThroughTheArchOneLooksStraightAtTheFire()
    {
        var fire = Plan.site.middle;
        var stands = new NewHomeMade(laid.Plan, At(41.0, Deeds()), null).pieces.SelectMany(p => p.solids).ToList();
        Vector3 to = new(fire.x, Plan.Ground(fire) + 0.7f, fire.y), from = new(NewHomeLaid.SeenFrom.x, 6f, NewHomeLaid.SeenFrom.y);
        for (float t = 0.8f; t < 0.9975f; t += 0.0002f)
        {
            var p = Vector3.Lerp(from, to, t);
            foreach (var b in stands) Assert.IsFalse(b.Holds(p, 0f), $"{b.what} stands before the fire");
        }
        var off = Plan.huts.Where(h => h.form != HomeForm.Shed).Select(h => Life.lamps[h.index].Value).Select(l => l.y - fire.y).OrderBy(y => y).ToList();
        for (int k = 1; k < off.Count; k++) Assert.Greater(off[k] - off[k - 1], 0.9f, "two lamps in one: " + string.Join(", ", off.Select(o => o.ToString("0.0"))));
    }

    static readonly string[] theirDays = { CrewWatched.Ashore, CrewWatched.Roof, CrewWatched.Roofs, CrewWatched.Quiet };

    [Test]
    public void TheyHaveThirtyLinesOfTheirNewHomeEachBySomebodyAndSoonSaid()
    {
        var folk = On(41).Folk;
        Assert.AreEqual(HomeCast.Count, folk.people.Count);
        for (int i = 0; i < HomeCast.Count; i++) Assert.AreEqual(HomeCast.All[i].mother >= 0, folk.people[i].age == AgeBand.Child, folk.people[i].name);
        var lines = folk.people.SelectMany(p => OwnWords.Of(p).Where(l => l.done.Any(theirDays.Contains)).Select(l => (p, l))).ToList();
        Assert.AreEqual(30, lines.Count);
        Assert.AreEqual(HomeCast.Count, lines.Select(x => x.p.index).Distinct().Count(), "everybody has one");
        foreach (var (p, l) in lines) Assert.That(l.words.Split(' ').Length, Is.InRange(4, 7), $"{p.name}: {l.words}");
        Assert.GreaterOrEqual(lines.Count(x => x.p.age == AgeBand.Child && x.l.words.Contains("always")), 4, "children who already say always");
        foreach (var (p, l) in lines) TestContext.Out.WriteLine($"{string.Join(" ", l.done)}: {OwnWords.Words(p, l)} ({p.name})");
    }

    [Test]
    public void WhatTheySayFollowsTheirDays()
    {
        CrewSeen Seen(int day, float hour)
        {
            var a = On(day);
            var s = new CrewSeen { anyHome = true, hasABoat = true, hasASail = true };
            a.Tells(a.SecondsAt(hour), ref s);
            return s;
        }
        var first = Seen(0, 18f);
        Assert.IsTrue(first.ashore && !first.firstRoof && !first.nothingLeft);
        Assert.IsTrue(Seen(4, 18f) is { firstRoof: true, lastRoof: false });
        Assert.IsTrue(Seen(9, 18f) is { lastRoof: true, nothingLeft: false });
        Assert.IsTrue(Seen(41, 18f).nothingLeft);
        var folk = On(1).Folk;
        var book = new SpokenBook();
        CrewWatched.Step(book, first, 0);
        var nel = OwnWords.Pick(folk.people[HomeCast.Nel], new SpokenWhen { part = SpokenPart.Dawn, sign = TalkSign.Fair, evening = 1 }, book);
        CollectionAssert.Contains(nel.done, CrewWatched.Ashore, "the first morning she speaks of the ground");
    }

    [Test]
    public void ARaisedHandAtTheNewHomeIsAnswered()
    {
        var a = On(30);
        var round = new TalkRound(a.Folk) { book = new SpokenBook() };
        double world = 30 * Day + a.SecondsAt(10f);
        CrewWatched.Step(round.book, new CrewSeen { anyHome = true, ashore = true, firstRoof = true, lastRoof = true }, round.WhenAt(world).evening);
        var stands = a.life.people.Select(p => a.life.Now(p, a.SecondsAt(10f))).Select(n => new TalkStand { at = new Vector2(n.at.x, n.at.z), mood = n.seen ? TalkShown.MoodOf(n, false, false) : TalkMood.Asleep, part = -1 }).ToArray();
        var by = stands[HomeCast.Neth].at + Vector2.up * 1.6f;
        var said = new List<TalkSent>();
        for (int k = 0; k < 60; k++) said.AddRange(round.Step(world + 0.5 * k, stands, new[] { new Hearer { id = 0, at = by, facing = (stands[HomeCast.Neth].at - by).normalized, waving = k > 1 } }));
        Assert.IsTrue(said.Any(s => s.kind == TalkSent.Opens), "somebody turns to them");
        Assert.IsTrue(said.Any(s => s.kind == (int)TalkKind.Own), "and says something of their own");
        foreach (var s in said.Where(s => s.IsLine)) Assert.IsNotNull(s.Said(a.Folk, by, TalkSettings.InPlay));
    }
}
