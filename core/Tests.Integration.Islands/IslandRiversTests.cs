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
