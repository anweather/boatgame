// The valley isle's river made to be followed (#1756, -river-to-follow): asked for only by its switch and else the isle is the file's to the bit; its water never climbs, its pools and riffles come some five to seven widths apart where it is slack, the outside of a bend is steeper than the inside, its stones grow smaller toward the sea, its banks hold its water, nothing grows where it runs; there is a way from the sea to the spring with no swimming and no climbing, some ten minutes long; and it is the same river every time it is made.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RiverToFollowTests
{
    static RiverGround ground;
    static RiverThings things;

    static RiverGround Ground() => ground ??= ValleyIsleDress.Rivered(ValleyIsleDress.Of(IsleFileGroundTests.Isle().Eased(true)).Ground);

    static RiverLand Land() => Ground().land;

    static RiverThings Things() => things ??= new RiverThings(Land(), new Color(0.5f, 0.5f, 0.5f));

    static RiverCourse Main => Land().courses[0];

    static bool Standing(Vector2 p) => Land().stills.Exists(s => s.Out(p) < 9f) || Land().courses.Count(c => c.steps.Any(s => (s.at - p).sqrMagnitude < 81f)) > 1;

    [Test]
    public void TheSwitchAloneAsksForIt()
    {
        Assert.That(RiverSwitch.OnIn(new[] { "Boat.exe" }), Is.False);
        Assert.That(RiverSwitch.OnIn(null), Is.False);
        Assert.That(RiverSwitch.OnIn(new[] { "Boat.exe", "-river-to-follow" }), Is.True);
        var world = new IslandWorld();
        ValleyIsleDress.HandIn(world, IsleFileGroundTests.Folder());
        Assert.That(world.ValleyGround, Is.InstanceOf<IsleFileGround>());
        ValleyIsleDress.HandIn(world, IsleFileGroundTests.Folder(), true);
        Assert.That(world.ValleyGround, Is.InstanceOf<RiverGround>());
    }

    [Test]
    public void TheIsleFarFromTheRiverIsAsItWas()
    {
        var was = ValleyIsleDress.Of(IsleFileGroundTests.Isle().Eased(true)).Ground;
        int asked = 0;
        for (float y = -1280f; y < 1280f; y += 37f)
            for (float x = -1280f; x < 1280f; x += 37f)
            {
                var p = new Vector2(x, y);
                if (p.x > -480f && p.y < 480f) continue;
                Assert.That(Ground().HeightAt(p), Is.EqualTo(was.HeightAt(p)), $"the ground at {p}");
                asked++;
            }
        Assert.That(asked, Is.GreaterThan(2000));
    }

    [Test]
    public void WaterNeverClimbs()
    {
        foreach (var course in Land().courses)
            for (int k = 1; k < course.steps.Length; k++) Assert.That(course.steps[k].level, Is.LessThanOrEqualTo(course.steps[k - 1].level + 0.021f), $"{course.name} at {k * RiverCourse.Every} m");
    }

    [Test]
    public void PoolsComeSomeFiveToSevenWidthsApart()
    {
        var pools = new List<float>();
        var widths = new List<float>();
        bool deep = false;
        for (int k = 0; k < Main.steps.Length; k++)
        {
            var s = Main.steps[k];
            if (s.steep > 0.06f) continue;
            widths.Add(2f * s.half);
            if (!deep && s.pool > 0.75f)
            {
                pools.Add(k * RiverCourse.Every);
                deep = true;
            }
            else if (s.pool < 0.35f) deep = false;
        }
        float apart = (pools[^1] - pools[0]) / (pools.Count - 1) / widths.Average();
        TestContext.Out?.WriteLine($"{pools.Count} pools, {apart:0.0} widths apart, the river {widths.Average():0.0} m wide");
        Assert.That(pools.Count, Is.GreaterThan(6));
        Assert.That(apart, Is.InRange(4.5f, 7.5f));
    }

    [Test]
    public void ABendIsSteepOutsideAndGentleInside()
    {
        int bends = 0;
        foreach (var s in Main.steps.Where((s, k) => k % 10 == 0 && Mathf.Abs(s.bend) > 0.7f && s.fall < 0.1f && !Standing(s.at)))
        {
            var left = new Vector2(-s.way.y, s.way.x) * (s.bend > 0f ? -1f : 1f);
            float outside = Land().At(s.at + left * (s.half + 1.6f)).ground - s.level, inside = Land().At(s.at - left * (s.half + 1.6f)).ground - s.level;
            Assert.That(outside, Is.GreaterThan(inside + 0.15f), $"at {s.at}");
            Assert.That(Land().At(s.at - left * (s.half + 0.8f)).gravel, Is.GreaterThan(0.6f), $"gravel lies inside the bend at {s.at}");
            bends++;
        }
        Assert.That(bends, Is.GreaterThan(8));
    }

    [Test]
    public void StonesGrowSmallerTowardTheSea()
    {
        float Middle(IEnumerable<RiverLies> of)
        {
            var sizes = of.Select(s => s.size.x).OrderBy(x => x).ToList();
            return sizes[sizes.Count / 2];
        }
        var laid = Things().stones.Where(s => !s.stepping && Land().Beside(new Vector2(s.at.x, s.at.z), 0, out var beside) && Mathf.Abs(beside.aside) < beside.step.half + 3f).ToList();
        float high = Middle(laid.Where(s => s.level > 16f)), middle = Middle(laid.Where(s => s.level is > 6f and < 13f)), low = Middle(laid.Where(s => s.level is > 2.9f and < 4.5f));
        TestContext.Out?.WriteLine($"half the stones are under {high:0.00} m in the steps, {middle:0.00} m on the riffles, {low:0.00} m in the meadow; {laid.Count} laid");
        Assert.That(high, Is.GreaterThan(middle));
        Assert.That(middle, Is.GreaterThan(low));
    }

    [Test]
    public void TheBanksHoldTheWater()
    {
        foreach (var course in Land().courses)
            for (int k = 8; k < course.steps.Length - 8; k += 3)
            {
                var s = course.steps[k];
                if (s.sand > 0.2f || Standing(s.at) || course.falls.Exists(f => Mathf.Abs(k - f.lip) < 14)) continue;
                for (int side = -1; side <= 1; side += 2)
                {
                    float most = float.MinValue;
                    for (float off = 0.4f; off < 7f; off += 0.4f)
                    {
                        var here = Land().At(s.at + new Vector2(-s.way.y, s.way.x) * (side * (s.half + off)));
                        most = Mathf.Max(most, here.ground - s.level);
                    }
                    Assert.That(most, Is.GreaterThan(0.05f), $"{course.name} at {k * RiverCourse.Every} m, side {side}");
                }
            }
    }

    [Test]
    public void NothingGrowsWhereItRuns()
    {
        var grown = RiverGrowth.Grow(Land(), Things());
        TestContext.Out?.WriteLine(string.Join(", ", grown.GroupBy(p => p.kind).Select(g => $"{g.Count()} {g.Key}")));
        Assert.That(grown.Count(p => p.stem > 0f), Is.InRange(80, 500));
        foreach (var p in grown)
        {
            var here = Land().At(p.Local);
            Assert.That(here.Deep, Is.LessThan(RiverGrowth.ReedDeep + 0.05f), $"{p.kind} at {p.Local}");
            if (here.Deep > 0.05f) Assert.That(here.quick, Is.LessThan(0.13f), $"{p.kind} at {p.Local}");
        }
    }

    [Test]
    public void OneWalksFromTheSeaToTheSpring()
    {
        var walk = RiverWalk.Of(Land(), Things(), ValleyRiver.Mouth, ValleyRiver.End);
        Assert.That(walk.Found, Is.True);
        TestContext.Out?.WriteLine($"{walk.length:0} m, {walk.seconds / 60f:0.0} minutes without a stop, {walk.waded:0} m of it in the water, at most {walk.deepest:0.00} m deep, at most {walk.steepest:0.00} steep");
        Assert.That(walk.seconds / 60f, Is.InRange(6f, 12f));
        Assert.That(walk.deepest, Is.LessThan(RiverWalk.Deepest));
    }

    [Test]
    public void TheSameRiverEveryTime()
    {
        static ulong Print(RiverLand land)
        {
            ulong sum = 14695981039346656037UL;
            void Add(float v) => sum = (sum ^ (uint)System.BitConverter.SingleToInt32Bits(v)) * 1099511628211UL;
            foreach (var course in land.courses)
                foreach (var s in course.steps)
                {
                    Add(s.at.x);
                    Add(s.at.y);
                    Add(s.level);
                    Add(s.half);
                }
            for (float y = -240f; y < 240f; y += 7f)
                for (float x = -60f; x < 240f; x += 7f) Add(land.At(new Vector2(x, y)).ground);
            return sum;
        }
        var again = ValleyIsleDress.Rivered(ValleyIsleDress.Of(IsleFileGroundTests.Isle().Eased(true)).Ground);
        Assert.That(Print(again.land), Is.EqualTo(Print(Land())));
    }

    [Test]
    public void ItsBeachesAreGentler()
    {
        IsleFileGround steep = IsleFileGroundTests.Isle().Eased(), gentle = IsleFileGroundTests.Isle().Eased(true);
        var ratios = new List<float>();
        for (int k = 0; k < 720; k++)
        {
            var way = new Vector2(RiverNoise.Wave(k / 720f + 0.25f), RiverNoise.Wave(k / 720f));
            for (float r = 500f; r < 1500f; r += 3f)
            {
                var p = way * r;
                steep.Shape(p, out _, out _, out float ashore);
                if (ashore is < 14f or > 18f || steep.GroundAt(p) != MadeLook.Beach) continue;
                ratios.Add(gentle.HeightAt(p) / Mathf.Max(steep.HeightAt(p), 0.05f));
                break;
            }
        }
        ratios.Sort();
        TestContext.Out?.WriteLine($"{ratios.Count} places on the sand, 16 m in: {ratios[ratios.Count / 2]:0.00} of the height it had");
        Assert.That(ratios[ratios.Count / 2], Is.LessThan(0.7f));
    }
}
