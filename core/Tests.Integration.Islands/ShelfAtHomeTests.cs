// The crew's wall in the home village (-our-shelf; ShelfAtHome): it stands by the way from the dock to the fire in every world, clear of houses, things and ways; on the first day nobody looks at it; the crew's first thing is fetched by one of home and hung there, once; from then on people stop on their way, take a thing down and put it back a little otherwise, a child wears the hat, the dog lies before it at noon; a friend who is told the book has the same people there; what is asked of a thing fits it, and what is told the day after does not.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class ShelfAtHomeTests
{
    static bool madeWas;

    [OneTimeSetUp]
    public void Made()
    {
        madeWas = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
    }

    [OneTimeTearDown]
    public void AsItWas() => HomeVillageLaid.Made = madeWas;

    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    static HomeVillageAlive Alive(int seed, int day, ShelfBook book, DaySky sky = null)
    {
        rows ??= new PeopleRows(People("people.txt"), People("parts.txt"));
        frames ??= PersonFrame.Read(People("bodies.txt"));
        var plan = Plan(seed);
        return HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, frames, day, sky ?? DaySky.Fair(), shelf: book);
    }

    static HomeVillagePlan Plan(int seed) => HomeVillageLaid.PlanOf(IslandPlan.Home(seed));

    [Test]
    public void ItStandsByTheWayFromTheDockToTheFire([NUnit.Framework.Range(1, 12)] int seed)
    {
        var plan = Plan(seed);
        var place = ShelfAtHome.Stands(plan);
        Assert.IsTrue(place.HasValue);
        var at = place.Value;
        var own = plan.site.Local(new Vector2(at.foot.x, at.foot.z));
        TestContext.Out?.WriteLine($"world {seed}: {own.x:0.0} beside the way, {own.y:0.0} from the fire, turned {Mathf.DeltaAngle(plan.site.Facing, at.turn):0}");
        Assert.Less(Mathf.Abs(own.x), ShelfAtHome.Farthest + 0.1f);
        Assert.Less(own.y, plan.site.Local(plan.site.dockFrom).y);
        Assert.Greater(Vector2.Dot(at.Front, plan.site.Side) * -Mathf.Sign(own.x), 0.8f, "its front to whoever passes");
        Assert.Greater(at.foot.y, HomePosts.DryShod);
        Assert.Less(Mathf.Abs(own.y - (plan.site.Local(plan.site.dockFrom).y + ShelfAtHome.FromTheFire) * 0.5f), 9f, "about the middle of the way");
        Assert.Greater(ShelfAtHome.LightByDay(plan, at), 0.12f, "the sun is on its boards for a part of the day");
    }

    [Test]
    public void ItIsBuiltOfPostsBoardsAndPegsAndIsLowerThanAHouse()
    {
        var plan = Plan(1);
        var at = ShelfAtHome.Stands(plan).Value;
        var mesh = KitMesh.Of(ShelfAtHome.Of(plan, at));
        TestContext.Out?.WriteLine($"{mesh.Triangles} triangles in {mesh.skins.Count(s => s.Triangles > 0)} looks: {string.Join(", ", mesh.skins.Where(s => s.Triangles > 0).Select(s => s.look))}");
        Assert.Less(mesh.skins.SelectMany(s => s.vertices).Max(v => v.y), 2.95f);
        Assert.Less(mesh.Triangles, 9000);
    }

    static List<(LivePerson who, LiveStay stay)> Stops(HomeVillageAlive alive) => alive.life.people.SelectMany(p => p.stays.Select(s => (p, s))).Where(x => ShelfVisits.Is(x.s, ShelfVisits.At) || ShelfVisits.Is(x.s, ShelfVisits.InHand)).ToList();

    static float Nowhere(LivePerson p) => Enumerable.Range(1, Mathf.Max(0, p.stays.Count - 1)).Sum(k => Mathf.Max(0f, p.stays[k].from - p.stays[k - 1].to));

    static ShelfBook Begun(int day = 0, float seconds = 0f)
    {
        var book = new ShelfBook();
        book.Begins(day, seconds);
        return book;
    }

    static string Lived(HomeVillageAlive alive) => string.Join("\n", alive.life.people.Select(p => p.name + ": " + string.Join(" ", p.stays.Select(s => $"{s.from:0.00}-{s.to:0.00}{(s.Walks ? "w" : s.post.place)}"))));

    [Test]
    public void ADayWithABareWallIsTheDayThereAlwaysWas()
    {
        Assert.AreEqual(Lived(Alive(1, 2, null)), Lived(Alive(1, 2, new ShelfBook())));
        Assert.IsNull(new VillageBeasts(Alive(1, 2, null)).alive.wallAt);
    }

    [Test]
    public void PeopleStopOnTheirWayAndGoOn([NUnit.Framework.Values(1, 2, 7)] int seed)
    {
        int stops = 0, hands = 0;
        for (int day = 1; day < 5; day++)
        {
            var was = Alive(seed, day, null);
            var alive = Alive(seed, day, Begun());
            var there = Stops(alive);
            stops += there.Select(s => s.who.index).Distinct().Count();
            hands += there.Count(s => ShelfVisits.Is(s.stay, ShelfVisits.InHand));
            foreach (var p in alive.life.people)
            {
                Assert.LessOrEqual(Nowhere(p), Nowhere(was.life.people[p.index]) + 0.1f, $"{p.name} is always somewhere");
                foreach (var s in p.stays) Assert.Greater(s.to, s.from, p.name);
                Assert.AreEqual(was.life.people[p.index].stays.Last().to, p.stays.Last().to, 40f, $"{p.name} is home as ever");
            }
            foreach (var (who, stay) in there)
                foreach (var (other, o) in there)
                    if (other != who && o.from < stay.to && o.to > stay.from) Assert.Greater((HomeVillageAlive.Foot(o.post) - HomeVillageAlive.Foot(stay.post)).magnitude, 0.7f, "nobody in anybody");
        }
        TestContext.Out?.WriteLine($"world {seed}: {stops} stop in four days, {hands} with a thing in the hand");
        Assert.GreaterOrEqual(stops, 8);
        Assert.GreaterOrEqual(hands, 3);
    }

    [Test]
    public void AFriendWhoIsToldTheBookHasTheSamePeopleThere()
    {
        var book = Begun(1, 300f);
        book.errands.Add(new ShelfErrand { thing = 120, who = HomeCast.Neth, day = 1, leaves = 200f, lies = Plan(1).site.At(1.5f, 30f), to = ShelfAtHome.Close(ShelfVisits.PlaceOf(Plan(1)).Value, 1), goesTurn = Quaternion.identity });
        Assert.AreEqual(Lived(Alive(1, 1, book)), Lived(Alive(1, 1, ShelfBook.Read(book.Text))));
        Assert.IsFalse(Stops(Alive(1, 1, book)).Any(s => s.stay.from < 200f), "not before anything hangs there");
    }

    [Test]
    public void TheDogLiesBeforeItAtNoonAndIsBackOnTheDock()
    {
        var beasts = new VillageBeasts(Alive(1, 2, Begun()));
        var wall = beasts.alive.wallAt.Value;
        var lies = beasts.dog.day.At(beasts.alive.SecondsAt(13f)).at;
        Assert.Less((new Vector2(lies.x, lies.z) - ShelfAtHome.DogLies(wall)).magnitude, 0.6f);
        Assert.IsTrue(beasts.DogLiesThere(beasts.alive.SecondsAt(16.6f)), "on the dock again");
        Assert.IsFalse(beasts.DogLiesThere(beasts.alive.SecondsAt(13f)));
    }

    sealed class Wall
    {
        public readonly ShelfRules rules = new();
        public HomeVillageAlive alive;
        public readonly List<ShelfRules.Thing> there = new(), lying = new();
        public readonly List<(float t, ShelfHeld held, LooseKind kind)> hands = new();
        public readonly List<(float t, ShelfRest was, ShelfRest now)> back = new();
        public float t;
        public int most;
        readonly HashSet<(int, double)> seen = new();
        public double world = 5000.0;

        public void Live(int seed, int day, float from, float to, IReadOnlyList<Vector2> crew)
        {
            alive = Alive(seed, day, ShelfBook.Read(rules.book.Text));
            int stamp = rules.book.Stamp;
            for (t = alive.SecondsAt(from); t < alive.SecondsAt(to); t += 0.25f, world += 0.25)
            {
                foreach (var deed in rules.Step(alive, alive.wallAt, world, t, there, id => lying.Exists(x => x.id == id) ? lying.Find(x => x.id == id) : null))
                {
                    var own = new ShelfRest(default, alive.wallAt.Value.Own(deed.at), Quaternion.Inverse(alive.wallAt.Value.Turn) * deed.turn);
                    int k = there.FindIndex(x => x.id == deed.id);
                    if (k >= 0)
                    {
                        back.Add((t, there[k].rest, own));
                        there[k] = new ShelfRules.Thing { id = deed.id, kind = there[k].kind, rest = new ShelfRest(there[k].kind, own.at, own.turn), from = there[k].from };
                        continue;
                    }
                    var x = lying.Find(o => o.id == deed.id);
                    lying.Remove(x);
                    x.rest = new ShelfRest(x.kind, own.at, own.turn);
                    there.Add(x);
                }
                foreach (var h in rules.book.held)
                    if (seen.Add((h.thing, h.from))) hands.Add((t, h, there.Find(x => x.id == h.thing).kind));
                most = Mathf.Max(most, rules.book.held.Count);
                if (crew != null) rules.Helps(alive, alive.wallAt.Value, t, lying, crew);
                if (rules.book.Stamp == stamp) continue;
                stamp = rules.book.Stamp;
                alive = Alive(seed, day, ShelfBook.Read(rules.book.Text));
            }
        }

        public void Puts(int id, LooseKind kind, Vector3 on, string land = "mangrove")
        {
            var eye = new Vector3(on.x * 0.7f, 1.6f, 1.9f);
            var rest = WallRests.Goes(kind, eye, (on - eye).normalized, 170f, 3.6f, there.ConvertAll(x => x.rest)).Value;
            there.Add(new ShelfRules.Thing { id = id, kind = kind, rest = rest, from = rules.book.Took(new Vector2(9000f, 200f), land, 0, "me") });
        }
    }

    [Test]
    public void TheCrewsFirstThingIsFetchedAndHungByOneOfHomeOnce([NUnit.Framework.Values(1, 3)] int seed)
    {
        var wall = new Wall();
        var lies = Plan(seed).site.At(1.4f, Plan(seed).site.Local(Plan(seed).site.dockFrom).y - 5f);
        wall.lying.Add(new ShelfRules.Thing { id = 131, kind = LooseKind.ShellString, rest = new ShelfRest(LooseKind.ShellString, new Vector3(lies.x, 1f, lies.y), Quaternion.identity), from = wall.rules.book.Took(new Vector2(8000f, 0f), "mangrove", 0, "me") });
        wall.Live(seed, 1, 9f, 14f, new[] { lies });
        Assert.AreEqual(1, wall.there.Count, "it hangs there");
        Assert.AreEqual(ShelfWay.Hangs, WallRests.WayOf(wall.there[0].kind));
        Assert.IsTrue(wall.rules.book.Any);
        var first = wall.hands[0];
        TestContext.Out?.WriteLine($"world {seed}: {wall.alive.life.people[first.held.who].name} ({first.held.who}) carries it {first.held.to - first.held.from:0} s, from {wall.alive.HourAt(first.t):0.00} o'clock");
        Assert.AreEqual(131, first.held.thing);
        wall.lying.Add(new ShelfRules.Thing { id = 140, kind = LooseKind.CarvedTern, rest = new ShelfRest(LooseKind.CarvedTern, new Vector3(lies.x, 1f, lies.y), Quaternion.identity), from = wall.rules.book.Took(new Vector2(8000f, 0f), "mangrove", 1, "me") });
        wall.Live(seed, 2, 7f, 17f, new[] { lies });
        Assert.AreEqual(1, wall.there.Count, "the second is the crew's to hang");
    }

    [Test]
    public void AThingTakenBeforeTheyComeStaysWithWhoeverHasIt()
    {
        var wall = new Wall();
        var lies = Plan(1).site.At(1.4f, 31f);
        wall.lying.Add(new ShelfRules.Thing { id = 131, kind = LooseKind.ShellString, rest = new ShelfRest(LooseKind.ShellString, new Vector3(lies.x, 1f, lies.y), Quaternion.identity), from = wall.rules.book.Took(new Vector2(8000f, 0f), "mangrove", 0, "me") });
        wall.Live(1, 1, 9f, 9.1f, new[] { lies });
        Assert.AreEqual(1, wall.rules.book.errands.Count);
        wall.lying.Clear();
        wall.Live(1, 1, 9.1f, 12f, null);
        Assert.IsEmpty(wall.there);
        Assert.IsFalse(wall.rules.book.Any);
        Assert.IsFalse(wall.rules.book.helped, "another day they may");
    }

    [Test]
    public void ThingsAreTakenDownTurnedAndPutBackALittleOtherwiseAndAChildWearsTheHat()
    {
        var wall = new Wall();
        wall.Puts(1, LooseKind.ShoreStone, new Vector3(-1f, 0.97f, 0.18f));
        wall.Puts(2, LooseKind.CarvedTern, new Vector3(0f, 1.37f, 0.18f));
        wall.Puts(3, LooseKind.NameBoard, new Vector3(1f, 0.97f, 0.18f));
        wall.Puts(4, LooseKind.Hat, new Vector3(0.4f, 1.9f, 0.1f), TakenUpAt.Sea);
        for (int day = 0; day < 6; day++) wall.Live(1, day, 5f, 19f, null);
        foreach (var (t, held, kind) in wall.hands) TestContext.Out?.WriteLine($"{wall.alive.HourAt(t):0.0}: {wall.alive.life.people[held.who].name} {(held.worn ? "wears" : "has")} {kind} for {held.to - held.from:0.0} s");
        Assert.GreaterOrEqual(wall.hands.Count, 5);
        Assert.IsTrue(wall.hands.Any(h => h.kind == LooseKind.Hat));
        foreach (var h in wall.hands)
        {
            Assert.AreEqual(h.kind == LooseKind.Hat, h.held.worn);
            Assert.AreEqual(h.held.worn, HomeCast.All[h.held.who].mother >= 0, "the hat is the children's");
        }
        Assert.GreaterOrEqual(wall.back.Count, wall.hands.Count - 1);
        Assert.IsTrue(wall.back.All(b => (b.now.at - b.was.at).magnitude < 0.45f));
        Assert.AreEqual(4, wall.there.Count, "and nothing is ever gone");
        TestContext.Out?.WriteLine($"{wall.hands.Count} hands, {wall.most} at once at the most");
    }

    [Test]
    public void WhatIsAskedFitsTheThingAndWhatIsToldTheDayAfterDoesNot()
    {
        var wall = new Wall();
        wall.Puts(1, LooseKind.Bucket, new Vector3(-1f, 0.6f, 0.18f), TakenUpAt.Home);
        Assert.AreEqual(0, wall.rules.Asks(1), "nobody asks where their own bucket is from");
        wall.Puts(2, LooseKind.Hat, new Vector3(0f, 1.9f, 0.1f), TakenUpAt.Sea);
        wall.Puts(3, LooseKind.ShoreStone, new Vector3(1f, 0.97f, 0.18f));
        wall.rules.Of(wall.there);
        Assert.AreEqual(2, wall.rules.Asks(1));
        wall.rules.Asked(2, HomeCast.Neth, 1);
        Assert.AreEqual(0, wall.rules.Asks(1), "once an evening");
        Assert.AreEqual((0, -1), wall.rules.Wrong(1), "not the same evening");
        Assert.AreEqual((2, HomeCast.Neth), wall.rules.Wrong(2));
        wall.rules.ToldWrong(2);
        Assert.AreEqual((0, -1), wall.rules.Wrong(3));
        Assert.AreEqual(3, wall.rules.Asks(2), "the next thing");
        foreach (var kind in System.Enum.GetValues(typeof(LooseKind)).Cast<LooseKind>().Where(WallRests.Takes))
            for (int n = 1; n < 9; n++)
                foreach (string land in new[] { TakenUpAt.Sea, "mangrove" })
                {
                    var row = new ShelfRow { kind = kind, from = new TakenUpAt { number = n, land = land, at = new Vector2(9000f, 300f) } };
                    string mine = ShelfWords.Asks(row, true), theirs = ShelfWords.Asks(row, false), told = ShelfWords.Wrong(row);
                    Assert.AreNotEqual("thing", ShelfWords.Noun(kind), $"{kind} has a name");
                    foreach (string said in new[] { mine, theirs, told })
                    {
                        Assert.LessOrEqual(said.Count(c => c is '.' or '?'), 2, said);
                    }
                    StringAssert.StartsWith("You ", mine);
                    StringAssert.StartsWith("Your friend ", theirs);
                    StringAssert.EndsWith("?", mine);
                    if (land != TakenUpAt.Sea) StringAssert.DoesNotContain(ShelfWords.Told(row), told, "it is told wrong");
                }
    }

    [Test]
    public void SomebodyWondersAtAKindThatIsNotThereEveryFewDaysAndNeverWhileTheWallIsBare()
    {
        var wall = new Wall();
        Assert.AreEqual(-1, wall.rules.Lacks(4, 11f));
        wall.Puts(1, LooseKind.ShoreStone, new Vector3(-1f, 0.97f, 0.18f));
        wall.rules.Of(wall.there);
        wall.rules.book.Begins(1, 0f);
        Assert.AreEqual(-1, wall.rules.Lacks(1, 11f), "not on the first day");
        var said = new List<int>();
        for (int day = 2; day < 12; day++)
        {
            int kind = wall.rules.Lacks(day, 11f);
            if (kind < 0) continue;
            wall.rules.Wondered(day);
            said.Add(kind);
        }
        Assert.AreEqual(4, said.Count, "every third day at most");
        CollectionAssert.DoesNotContain(said, ShelfWords.Stone);
        foreach (int kind in Enumerable.Range(0, ShelfWords.Kinds)) StringAssert.DoesNotContain("bring", ShelfWords.Lacks(kind).ToLowerInvariant());
    }

    [Test]
    public void FortyThingsAreDrawnTogetherInFewDraws()
    {
        var wall = new Wall();
        var kinds = System.Enum.GetValues(typeof(LooseKind)).Cast<LooseKind>().Where(k => WallRests.Takes(k) && ShelfThings.Together(k) && WallRests.WayOf(k) is ShelfWay.Lies or ShelfWay.Stands or ShelfWay.Hangs).ToArray();
        var rests = new List<(ShelfRest rest, float mark)>();
        for (int k = 0; k < 2000 && rests.Count < WallRests.Most; k++)
        {
            var on = new Vector3(Mathf.Lerp(-1.7f, 1.7f, Seeded.Unit(3, k, 1)), Mathf.Lerp(0.5f, 1.9f, Seeded.Unit(3, k, 2)), 0.18f);
            var eye = new Vector3(on.x * 0.7f, 1.6f, 1.9f);
            if (WallRests.Goes(kinds[k % kinds.Length], eye, (on - eye).normalized, 120f + 120f * Seeded.Unit(3, k, 3), 3.6f, rests.ConvertAll(r => r.rest)) is { } r) rests.Add((r, HomeFinds.MarkOf(rests.Count % HomeFinds.Stones)));
        }
        Assert.AreEqual(WallRests.Most, rests.Count);
        int alone = rests.Sum(r => ShelfThings.Of(new[] { r }).Draws), together = ShelfThings.Of(rests).Draws;
        TestContext.Out?.WriteLine($"forty things: {alone} draws each by itself, {together} together, {ShelfThings.Of(rests).found.Triangles} triangles of found things");
        Assert.Less(together, 60);
        Assert.Less(together, alone / 2);
    }

    static readonly FarFind[] fars = System.Enum.GetValues(typeof(FarFind)).Cast<FarFind>().Where(f => f != FarFind.None).ToArray();

    [TestCaseSource(nameof(fars))]
    public void AThingOfAFarShoreIsAsLargeAsItIsSaidAndCostsLittle(FarFind find)
    {
        var mesh = KitMesh.Of(FarFindPieces.Of(find));
        var at = mesh.skins.SelectMany(s => s.vertices).ToArray();
        Vector3 lo = at.Aggregate(Vector3.Min), hi = at.Aggregate(Vector3.Max), wide = hi - lo;
        var (x, y, z, _) = FarFinds.Size(find);
        TestContext.Out?.WriteLine($"{find}: {wide.x:0.000} x {wide.y:0.000} x {wide.z:0.000} (said {x} x {y} x {z}), middle {(lo + hi) * 0.5f - Vector3.up * FarFindPieces.Over}, {mesh.Triangles} triangles in {mesh.skins.Count(s => s.Triangles > 0)} looks");
        Assert.AreEqual(x, wide.x, 0.022f);
        Assert.AreEqual(y, wide.y, 0.022f);
        Assert.AreEqual(z, wide.z, 0.03f);
        Assert.Less(((lo + hi) * 0.5f - Vector3.up * FarFindPieces.Over).magnitude, 0.02f, "its middle is where the hand has it");
        Assert.Less(mesh.Triangles, 900);
    }

    [Test]
    public void EachThingOfAFarShoreLiesInOnePlaceAndIsKeptApart()
    {
        var lying = CityKinds.All.Where(k => k.lying != null).Select(k => FarFinds.Named(k.lying)).Concat(new[] { FarFinds.OfTheCastleTown, FarFinds.OfTheCastleIsle, FarFinds.OfTheIce }).ToArray();
        CollectionAssert.AreEquivalent(fars, lying, "one a place");
        Assert.AreEqual(FarFind.None, FarFinds.Named(null));
        foreach (var f in fars)
        {
            Assert.AreEqual(f, HomeFinds.FarOf(HomeFinds.KindOf(f)));
            Assert.IsTrue(HomeFinds.TakesAFar(HomeFinds.FarTaken + (int)f) && !HomeFinds.TakesAStone(HomeFinds.FarTaken + (int)f));
        }
        float Hill(Vector2 p) => 6f - 0.1f * p.magnitude;
        Assert.AreEqual(1.6f, Hill(HomeFinds.ShoreToward(Vector2.up, 90f, Hill).Value), 1.3f, "on the shore");
        Assert.IsNull(HomeFinds.ShoreToward(Vector2.up, 90f, p => p.magnitude < 50f ? 30f : -9f), "a cliff has none");
    }

    [Test]
    public void WhoeverCameAlongHangsUpWhatTheyBroughtThemselves()
    {
        var wall = new Wall();
        wall.Puts(1, LooseKind.ShoreStone, new Vector3(-1f, 0.97f, 0.18f));
        wall.Live(1, 1, 7.9f, 8f, null);
        var alive = wall.alive;
        float t = Enumerable.Range(0, 4000).Select(k => alive.SecondsAt(8f) + k).First(at => ShelfVisits.MayGo(alive.life.people[HomeCast.Nek], at) && ShelfVisits.MayGo(alive.life.people[HomeCast.Nek], at + ShelfRules.LeavesIn));
        var foot = HomeVillageAlive.Foot(alive.life.people[HomeCast.Nek].StayAt(t).post) + new Vector2(0.6f, 0f);
        var brought = new ShelfRules.Thing { id = 500, kind = LooseKind.LongFeather, rest = new ShelfRest(LooseKind.LongFeather, new Vector3(foot.x, alive.plan.Ground(foot), foot.y), Quaternion.identity), from = wall.rules.book.Took(new Vector2(30000f, 0f), "shore", 1, TakenUpAt.OneOfHome) };
        Assert.IsTrue(wall.rules.HangsAgain(alive, alive.wallAt.Value, t, new[] { brought }, wall.there, _ => HomeCast.Nek));
        Assert.AreEqual((HomeCast.Nek, ShelfJob.HangsItAgain), (wall.rules.book.errands[^1].who, wall.rules.book.errands[^1].job));
        wall.lying.Add(brought);
        wall.Live(1, 1, alive.HourAt(t), Mathf.Min(18.5f, alive.HourAt(t) + 4f), null);
        Assert.IsTrue(wall.there.Exists(x => x.id == 500), "it hangs there");
        Assert.AreEqual(HomeCast.Nek, wall.hands.First(h => h.held.thing == 500).held.who);
        wall.rules.Of(wall.there);
        for (int day = 2; day < 6; day++) Assert.AreNotEqual(brought.from.number, wall.rules.Asks(day), "nobody asks the crew where home's own thing is from");
    }

    [Test]
    public void WhoeverIsAwayOnTheRaftIsSentForNothingAndTouchesNothingOnTheWall()
    {
        static (List<(int day, int who)> hands, bool sent) Lived(bool away)
        {
            var kept = PassengersKept.Now;
            var (was, on) = (kept.told, kept.on);
            (kept.told, kept.on) = (PassengerTold.Fresh(), true);
            if (away)
                foreach (int who in new[] { PassengerWords.Weaver, PassengerWords.NetMender }) kept.told.all[who].at = PassengerIs.Aboard;
            try
            {
                var wall = new Wall();
                wall.Puts(1, LooseKind.ShoreStone, new Vector3(-1f, 0.97f, 0.18f));
                wall.Puts(2, LooseKind.CarvedTern, new Vector3(0f, 1.37f, 0.18f));
                wall.Puts(3, LooseKind.NameBoard, new Vector3(1f, 0.97f, 0.18f));
                var hands = new List<(int, int)>();
                for (int day = 0; day < 12; day++)
                {
                    int had = wall.hands.Count;
                    wall.Live(1, day, 6f, 19f, null);
                    hands.AddRange(wall.hands.Skip(had).Where(h => h.held.who is HomeCast.Nek or HomeCast.Famer).Select(h => (day, h.held.who)));
                }
                wall = new Wall();
                wall.Puts(1, LooseKind.ShoreStone, new Vector3(-1f, 0.97f, 0.18f));
                wall.Live(1, 1, 7.9f, 8f, null);
                var alive = wall.alive;
                float t = Enumerable.Range(0, 4000).Select(k => alive.SecondsAt(8f) + k).First(at => ShelfVisits.MayGo(alive.life.people[HomeCast.Nek], at) && ShelfVisits.MayGo(alive.life.people[HomeCast.Nek], at + ShelfRules.LeavesIn));
                var foot = HomeVillageAlive.Foot(alive.life.people[HomeCast.Nek].StayAt(t).post) + new Vector2(0.6f, 0f);
                var brought = new ShelfRules.Thing { id = 500, kind = LooseKind.LongFeather, rest = new ShelfRest(LooseKind.LongFeather, new Vector3(foot.x, alive.plan.Ground(foot), foot.y), Quaternion.identity), from = wall.rules.book.Took(new Vector2(30000f, 0f), "shore", 1, TakenUpAt.OneOfHome) };
                return (hands, wall.rules.HangsAgain(alive, alive.wallAt.Value, t, new[] { brought }, wall.there, _ => HomeCast.Nek));
            }
            finally
            {
                (kept.told, kept.on) = (was, on);
            }
        }
        var home = Lived(false);
        Assert.IsNotEmpty(home.hands, "at home they take a thing down now and then");
        Assert.IsTrue(home.sent);
        var gone = Lived(true);
        Assert.IsEmpty(gone.hands, "nothing on the wall moves in the hands of somebody who is at sea");
        Assert.IsFalse(gone.sent);
    }

    [Test]
    public void WhoeverPaddlesTheVillagesCanoeTouchesNothingOnTheWallTillTheyAreBack()
    {
        var kept = PassengersKept.Now;
        var on = kept.on;
        List<int> Lived(int paddler)
        {
            kept.paddles[PassengerShores.Home] = paddler >= 0 ? (paddler, new LiveNow { seen = true }) : null;
            var wall = new Wall();
            wall.Puts(1, LooseKind.ShoreStone, new Vector3(-1f, 0.97f, 0.18f));
            wall.Puts(2, LooseKind.CarvedTern, new Vector3(0f, 1.37f, 0.18f));
            wall.Puts(3, LooseKind.NameBoard, new Vector3(1f, 0.97f, 0.18f));
            for (int day = 0; day < 6; day++) wall.Live(1, day, 6f, 19f, null);
            return wall.hands.Select(h => h.held.who).ToList();
        }
        try
        {
            kept.on = true;
            var home = Lived(-1);
            Assert.IsNotEmpty(home);
            Assert.IsFalse(Lived(home[0]).Contains(home[0]), "the hand of somebody out in the canoe takes nothing down");
        }
        finally
        {
            kept.on = on;
            System.Array.Clear(kept.paddles, 0, kept.paddles.Length);
        }
    }
}
