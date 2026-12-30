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
