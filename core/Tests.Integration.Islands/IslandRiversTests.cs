// The ordinary islands' streams made rivers by the river rules (#1756, IslandRivers, -river-to-follow): with the switch off the island is the maker's own; with it on the pine island's stream is a river one walks from the sea to its head, its banks holding it, the ground away from it to the bit as it was, nothing of the island's own growing in its bed; a line that comes over a cliff begins at the cliff's foot, and a gorge keeps its own falls.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandRiversTests
{
    const int Pines = 538116144;

    IslandPlan was, now;
    RiverGround ground;

    static IslandPlan Made(int key, bool river)
    {
        bool planted = IslandPlantsSwitch.On;
        IslandPlantsSwitch.On = true;
        try
        {
            IslandWorld.Use(new IslandWorld());
            var source = MadeIslands.Use();
            source.Only = key;
            source.rivered = river;
            var placed = source.PlacedIn(1).First(p => p.key == key);
            var into = new List<IslandPlan>();
            source.In(1, placed.i, placed.j, into);
            return into[0];
        }
        finally
        {
            IslandPlantsSwitch.On = planted;
        }
    }

    [OneTimeSetUp]
    public void Make()
    {
        (was, now) = (Made(Pines, false), Made(Pines, true));
        ground = now.made as RiverGround;
    }

    [OneTimeTearDown]
    public void LetGo() => IslandWorld.Use(new IslandWorld());

    [Test]
    public void OffTheIslandIsTheMakersOwn()
    {
        Assert.That(MadeIslands.Use().rivered, Is.False);
        Assert.That(was.made, Is.InstanceOf<MadeGround>());
        Assert.That(ground, Is.Not.Null);
        Assert.That(HomesLand.Under(ground), Is.InstanceOf<MadeGround>());
    }

    [Test]
    public void AwayFromTheRiverItIsAsItWas()
    {
        int asked = 0;
        for (float y = -now.half; y < now.half; y += 13f)
            for (float x = -now.half; x < now.half; x += 13f)
            {
                var p = new Vector2(x, y);
                if (ground.land.courses.Exists(c => c.steps.Where((s, k) => k % 8 == 0).Any(s => (s.at - p).sqrMagnitude < 70f * 70f))) continue;
                Assert.That(now.made.Shape(p, out _, out _, out _), Is.EqualTo(was.made.Shape(p, out _, out _, out _)), $"the ground at {p}");
                Assert.That(now.made.GroundAt(p), Is.EqualTo(was.made.GroundAt(p)), $"its look at {p}");
                asked++;
            }
        Assert.That(asked, Is.GreaterThan(1000));
    }

    [Test]
    public void OneWalksItFromTheSeaToItsHead()
    {
        var course = ground.land.courses[0];
        var mouth = course.steps.Last(s => s.level > 0.1f);
        var side = new Vector2(-mouth.way.y, mouth.way.x);
        var from = new[] { 1f, -1f }.Select(s => mouth.at + side * (s * (mouth.half + 2f))).OrderByDescending(p => ground.land.At(p).ground).First();
        var head = course.steps[8];
        var to = new[] { 1f, -1f }.Select(s => head.at + new Vector2(-head.way.y, head.way.x) * (s * (head.half + 1.6f))).OrderByDescending(p => ground.land.At(p).ground).First();
        var walk = RiverWalk.Of(ground.land, new RiverThings(ground.land, new Color(0.5f, 0.5f, 0.5f)), from, to, 16f);
        TestContext.Out?.WriteLine($"{course.Length:0} m of river, {walk.seconds / 60f:0.0} minutes, {walk.waded:0} m waded");
        Assert.That(walk.Found, Is.True);
        Assert.That(walk.seconds / 60f, Is.InRange(8f, 20f));
    }

    [Test]
    public void WaterNeverClimbsAndReachesTheSea()
    {
        foreach (var course in ground.land.courses)
            for (int k = 1; k < course.steps.Length; k++) Assert.That(course.steps[k].level, Is.LessThanOrEqualTo(course.steps[k - 1].level + 0.021f));
        var end = ground.land.courses[0].steps[^1];
        Assert.That(end.level, Is.LessThan(0.05f));
        Assert.That(was.made.Shape(end.at, out _, out _, out _), Is.LessThan(0f), "its line ends in the sea");
    }

    [Test]
    public void NoRockIsBrokenUnderItsWaterOrItsHead()
    {
        int n = now.GridPoints(out float step);
        var kept = CliffsKept.Of(HomesLand.Under(ground), ground, null, new List<Vector2>(), null, null, n, step);
        bool Left(Vector2 p) => kept.Exists(r => (new Vector2(r.x, r.z) - p).magnitude < r.whole + r.fades);
        foreach (var course in ground.land.courses)
            foreach (var s in course.steps.Where((s, k) => k % 6 == 0)) Assert.That(Left(s.at), Is.True, $"its water at {s.at}");
        foreach (var still in ground.land.stills)
            for (int k = 0; k < 24; k++)
            {
                var way = new Vector2(Mathf.Cos(k * 0.2618f), Mathf.Sin(k * 0.2618f));
                Assert.That(Left(still.at + new Vector2(way.x * still.half.x, way.y * still.half.y)), Is.True, $"the rim of the {still.name}");
            }
    }

    [Test]
    public void TheGroundBehindItsWallsIsDrawnFine()
    {
        var fine = ground.Fine(Vector2.zero);
        int asked = 0;
        foreach (var wall in ground.land.walls.Where(w => w.great == null))
            for (int k = 1; k < wall.line.Count; k++)
            {
                var along = (wall.line[k] - wall.line[k - 1]).normalized;
                for (int side = -1; side <= 1; side += 2) Assert.That(fine.Exists(a => a.Outside(wall.line[k] + new Vector2(along.y, -along.x) * (side * 2.5f)) <= 0f), Is.True, $"beside {wall.line[k]}");
                asked++;
            }
        Assert.That(asked, Is.GreaterThan(20));
    }

    [Test]
    public void NothingOfTheIslandsOwnGrowsInItsBed()
    {
        int looked = 0;
        foreach (var course in ground.land.courses)
            foreach (var s in course.steps.Where((s, k) => k > 6 && k % 9 == 0))
            {
                Assert.That(now.planted.FromAWay(s.at), Is.LessThan(0f), $"kept clear at {s.at}");
                looked++;
            }
        Assert.That(looked, Is.GreaterThan(200));
    }

    [Test]
    public void FromAfarItsStreamsAreAWholeGreyLineAndNeverBlue()
    {
        Assert.That(was.made is IStreamsSeen { Streams: not null }, Is.False, "off, nothing is asked");
        Assert.That(now.made is IStreamsSeen { Streams: not null }, Is.True);
        var plain = HomesLand.Under(was.made);
        var line = plain.shape.rivers[0].plan.river;
        int blue = 0, seen = 0, whole = 0, asked = 0;
        const float Square = 16f;
        for (int k = 1; k + 1 < line.Count; k++)
        {
            if (line[k].bed < 2f) continue;
            float most = 0f;
            bool dry = true;
            for (int c = 0; c < 4; c++)
            {
                var p = new Vector2(Mathf.Floor(line[k].at.x / Square) + c % 2, Mathf.Floor(line[k].at.y / Square) + c / 2) * Square;
                if (plain.GroundAt(p) is MadeLook.Lake or MadeLook.Sea)
                {
                    dry = false;
                    continue;
                }
                Color then = MadeLooks.Far(was.made, p, 1f, Square), after = MadeLooks.Far(now.made, p, 1f, Square);
                if (then.b > then.r * 1.5f && then.b > then.g * 0.9f) seen++;
                if (after.b > after.r * 1.2f) blue++;
                HomesLand.Under(now.made).Streams.At(p, Square, out _, out float covers);
                most = Mathf.Max(most, covers);
            }
            if (!dry) continue;
            asked++;
            if (most > 0.1f) whole++;
        }
        Assert.That(seen, Is.GreaterThan(0), "it was blue");
        Assert.That(blue, Is.Zero);
        Assert.That(asked, Is.GreaterThan(50));
        Assert.That(whole, Is.EqualTo(asked), "no gap in the line");
    }

    static RiverGround Laid(int world, int key, List<(GorgePlan line, IslandRivers.Left why)> said = null)
    {
        var source = MadeIslands.Use();
        var (shape, sites) = source.SettledOf(world, source.PlacedIn(world).First(p => p.key == key));
        return IslandRivers.Of(shape, sites, new MadeGround(shape, Mathf.Ceil(shape.recipe.Reach / 8f) * 8f, 6f), said);
    }

    [TestCase(1, 537198736, "a moor's stream through a ridge")]
    [TestCase(2, 537722784, "a jungle's stream under a wall of rock")]
    [TestCase(2, 538116048, "a cone's stream along a slope")]
    [TestCase(2, 536674160, "two jungle streams that stood over their banks")]
    public void NoBankIsHeapedNorLeaksNorIsARidgeCutThrough(int world, int key, string what)
    {
        var land = Laid(world, key)?.land;
        if (land == null) Assert.Pass("left as it was");
        foreach (var course in land.courses)
        {
            Assert.That(RiverJudge.Sound(land, course), Is.Zero, what);
            for (int k = 0; k < course.steps.Length; k += 10)
                for (int n = -4; n <= 4; n++)
                {
                    var s = course.steps[k];
                    var p = s.at + new Vector2(-s.way.y, s.way.x) * (n * 4f);
                    Assert.That(land.At(p).ground - land.before(p), Is.InRange(-16f, 3.6f), $"{what}, {k * RiverCourse.Every:0} m down it");
                }
        }
    }

    [TestCase(534577152, RiverClad.Caps, IslandPlant.SmallCaps, RiverBody.Newt)]
    [TestCase(539164688, RiverClad.Iron, IslandPlant.IronBeard, RiverBody.Beetle)]
    [TestCase(535494768, RiverClad.Crystal, IslandPlant.LilacGrass, RiverBody.Shrimp)]
    public void AStrangeIslandHasItsOwnLifeAtTheWater(int key, RiverClad clad, IslandPlant plant, RiverBody body)
    {
        var land = Laid(1, key).land;
        Assert.That(land.clad, Is.EqualTo(clad));
        var things = new RiverThings(land, Color.black);
        var grown = RiverGrowth.Grow(land, things);
        float metres = land.courses.Sum(c => c.Length);
        TestContext.Out?.WriteLine($"{metres:0} m: {grown.Count} plants, {things.life.trout.Count} beasts");
        Assert.That(grown.Count(p => p.kind == plant), Is.GreaterThan(metres / 12f));
        Assert.That(grown.TrueForAll(p => land.At(p.Local).Deep < 0f), Is.True, "none under water");
        Assert.That(things.life.trout.Count, Is.GreaterThan(metres / 40f));
        Assert.That(things.life.trout.TrueForAll(t => t.body == body), Is.True);
        var one = things.life.trout[0];
        for (int k = 0; k < 30; k++) things.life.Step(0.1f, one.home + new Vector3(0.6f, 0f, 0f));
        Assert.That((things.life.Trout(0).at - one.hides).magnitude, Is.LessThan(0.3f), "it hides from a walker");
        for (int k = 0; k < 400; k++) things.life.Step(0.1f, one.home + new Vector3(90f, 0f, 0f));
        Assert.That(things.life.Trout(0).gone, Is.False);
        Assert.That((things.life.Trout(0).at - one.home).magnitude, Is.LessThan(0.5f), "and comes back");
    }

    [TestCase(4, 539033520)]
    [TestCase(8, 536018992)]
    public void WhatIsLeftOfALineIsARiverAndNotAnInletOfTheSea(int world, int key)
    {
        var land = Laid(world, key)?.land;
        if (land == null) return;
        foreach (var course in land.courses) Assert.That(course.steps[0].level, Is.GreaterThanOrEqualTo(IslandRivers.LeastDrop));
    }

    [Test]
    public void OneSwitchBringsRiversAndBrooksAndTheyKeepApart()
    {
        Assert.That(GravelStreams.Asked(new[] { RiverSwitch.Asked }), Is.True);
        const int Palms = 537984912;
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use();
        (source.Only, source.rivered, source.brooked) = (Palms, true, true);
        var placed = source.PlacedIn(1).First(p => p.key == Palms);
        var into = new List<IslandPlan>();
        source.In(1, placed.i, placed.j, into);
        var brooks = into[0].made as BrookGround;
        var river = RiverGround.In(into[0].made);
        Assert.That(brooks, Is.Not.Null);
        Assert.That(river, Is.Not.Null);
        Assert.That(brooks.land.brooks.Sum(b => b.Length), Is.GreaterThan(500f));
        foreach (var brook in brooks.land.brooks)
            foreach (var s in brook.steps.Where((s, k) => k % 12 == 0)) Assert.That(river.land.Grows(s.at, 3f), Is.False, $"a brook in the river at {s.at}");
        var island = new RaisedIsland(into[0], 1);
        new RiverRaisingStep().Make(island);
        Assert.That(island.Of<RiverRaisingStep.Made>().land, Is.SameAs(river.land));
        Assert.That(((IStreamsSeen)into[0].made).Streams, Is.Not.Null, "both are one line from afar");
    }

    [Test]
    public void WhereNothingWouldLiveAtTheWaterThereIsNoRiver()
    {
        var said = new List<(GorgePlan line, IslandRivers.Left why)>();
        Assert.That(Laid(1, 538902528, said), Is.Null, "the glass dunes");
        Assert.That(said.Count, Is.GreaterThan(0));
        Assert.That(said.TrueForAll(s => s.why == IslandRivers.Left.Lifeless), Is.True);
    }

    [Test]
    public void ALineOverACliffBeginsAtItsFoot()
    {
        const int Mesa = 537591792;
        var source = MadeIslands.Use();
        var (shape, sites) = source.SettledOf(1, source.PlacedIn(1).First(p => p.key == Mesa));
        var said = new List<(GorgePlan line, IslandRivers.Left why)>();
        var land = IslandRivers.Of(shape, sites, new MadeGround(shape, Mathf.Ceil(shape.recipe.Reach / 8f) * 8f, 6f), said)?.land;
        TestContext.Out?.WriteLine(string.Join(", ", said.Select(s => $"{IslandRivers.Long(s.line):0} m {s.why}")));
        Assert.That(said.Exists(s => s.why == IslandRivers.Left.Cliff) || said.Exists(s => IslandRivers.Long(s.line) < shape.rivers.Max(r => IslandRivers.Long(r.plan)) - 50f), Is.True);
        if (land == null) return;
        foreach (var course in land.courses)
            for (int k = 60; k < course.steps.Length; k++) Assert.That(course.steps[k - 60].level - course.steps[k].level, Is.LessThan(21f), "no river of ours falls down a cliff");
    }
}
