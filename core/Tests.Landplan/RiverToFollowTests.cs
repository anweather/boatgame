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

    static float AheadOf(RiverFall fall, Vector2 p, out float aside)
    {
        var off = p - fall.at;
        aside = Mathf.Abs(off.x * fall.way.y - off.y * fall.way.x);
        return Vector2.Dot(off, fall.way);
    }

    [Test]
    public void NothingLiesAcrossTheLipOfAFall()
    {
        int beside = 0;
        foreach (var fall in Land().EveryFall)
            foreach (var s in Things().stones)
            {
                float reaches = Mathf.Max(s.size.x, s.size.z) * 0.5f, ahead = AheadOf(fall, new Vector2(s.at.x, s.at.z), out float aside);
                if ((new Vector2(s.at.x, s.at.z) - fall.at).magnitude < 9f) beside++;
                if (reaches < RiverThings.LipLeast) continue;
                Assert.That(ahead > -RiverThings.LipBefore - reaches && ahead < RiverThings.LipAfter + reaches && aside < fall.half + reaches, Is.False, $"a stone {reaches * 2f:0.0} m wide over the fall at {fall.at}");
            }
        Assert.That(beside, Is.GreaterThan(50));
    }

    [Test]
    public void NoBankStandsBareAndSmoothBesideTheGreatFall()
    {
        var fall = Land().EveryFall.OrderByDescending(f => f.High).First();
        int steep = 0, bare = 0;
        for (float x = -16f; x <= 16f; x += 0.7f)
            for (float y = -16f; y <= 16f; y += 0.7f)
            {
                var p = fall.at + new Vector2(x, y);
                float rises = Mathf.Max(Mathf.Abs(Land().At(p + Vector2.right * 0.5f).ground - Land().At(p - Vector2.right * 0.5f).ground), Mathf.Abs(Land().At(p + Vector2.up * 0.5f).ground - Land().At(p - Vector2.up * 0.5f).ground));
                if (rises < 3f) continue;
                steep++;
                if (Land().walls.Min(w => w.line.Min(q => (q - p).magnitude)) > 4f) bare++;
            }
        Assert.That(steep, Is.GreaterThan(40));
        Assert.That(bare, Is.LessThan(steep / 10), $"{bare} of {steep}");
    }

    [Test]
    public void TheOldBankBesideTheUpperFallIsFacedWithRockToItsEnd()
    {
        for (float x = 105f; x <= 109f; x += 0.5f)
        {
            var p = new Vector2(x, 189.5f);
            Assert.That(Land().At(p).ground - Land().At(p - Vector2.up * 2.5f).ground, Is.GreaterThan(3f), $"no bank at {p}");
            Assert.That(Land().walls.Exists(w => w.line.Exists(q => Mathf.Abs(q.x - x) < 0.6f && q.y < p.y && q.y > p.y - 3f && w.top(q) > Land().At(p).ground - 0.5f)), Is.True, $"the bank stands bare at {p}");
        }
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
                    Assert.That(most, Is.GreaterThan(0f), $"{course.name} at {k * RiverCourse.Every} m, side {side}");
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
    public void AFallsRockRunsOnIntoTheHillside()
    {
        var fall = Main.falls.OrderByDescending(f => f.High).First();
        var wall = Land().walls.Where(w => w.sprayTo > 0f).OrderBy(w => (w.sprayFrom - fall.at).sqrMagnitude).First();
        foreach (var end in new[] { wall.line[0], wall.line[^1] })
        {
            Assert.That((end - fall.at).magnitude, Is.GreaterThan(12f), "it runs on past the pool");
            Assert.That(wall.top(end), Is.LessThan(Land().At(end).ground + 0.3f), "and ends in the ground, not in the air");
        }
        float stood = wall.line.Count(p => wall.top(p) > wall.footAt(p) + 1.6f) / (float)wall.line.Count;
        Assert.That(stood, Is.InRange(0.5f, 0.95f), "with a way through it");
    }

    [Test]
    public void ACutBankHasItsLayersBeforeTheGround()
    {
        var banks = Things().banks;
        var columns = banks.faces.SelectMany(f => f).Where(c => c.lined > 0.9f && c.slump < 0.1f).ToList();
        TestContext.Out?.WriteLine($"{banks.faces.Count} faces, {banks.faces.Sum(f => f.Count) * RiverBanks.Every:0} m of them, {banks.roots.Count} roots, {banks.stones.Count} stones, {banks.turves.Count} turves");
        Assert.That(columns.Count, Is.GreaterThan(100));
        Assert.That(banks.roots.Count, Is.GreaterThan(200));
        int before = columns.Count(c =>
        {
            float h = c.high * 0.5f;
            var p = RiverBanks.On(c, h, -0.05f);
            return Land().At(new Vector2(p.x, p.z)).ground < c.level + h;
        });
        Assert.That(before / (float)columns.Count, Is.GreaterThan(0.97f), "the ground stays behind the face");
    }

    [Test]
    public void TheSandIsWetPastTheWatersEdge()
    {
        var water = RiverWater.Whole(Land(), Things().stones);
        int wet = 0;
        foreach (var piece in water.Where(p => !p.falls))
            for (int k = 0; k < piece.at.Count; k++)
            {
                float over = -piece.more[k].x;
                if (over < 0.05f || over > RiverWater.WetTo || piece.more[k].z < 0.8f) continue;
                Assert.That(piece.at[k].y, Is.EqualTo(Land().At(new Vector2(piece.at[k].x, piece.at[k].z)).ground + RiverWater.Over).Within(0.01f));
                wet++;
            }
        Assert.That(wet, Is.GreaterThan(300));
        Assert.That(water.Where(p => !p.falls).SelectMany(p => p.at.Select((at, k) => (deep: p.more[k].x, lee: p.way[k].z))).Count(c => c.deep > 0f && c.lee > 0.5f), Is.GreaterThan(100), "foam behind the stones");
    }

    [Test]
    public void QuickWaterIsHeardBeforeItIsSeen()
    {
        var heard = new RiverHeard(Land(), null);
        var walk = RiverWalk.Of(Land(), Things(), ValleyRiver.Mouth, ValleyRiver.End);
        bool hidden = false;
        int before = 0;
        var most = new float[RiverHeard.Kinds];
        for (int k = 0; k < walk.way.Count; k += 6)
        {
            var ear = walk.way[k] + Vector3.up * 1.65f;
            for (int kind = 0; kind < RiverHeard.Kinds; kind++) most[kind] = Mathf.Max(most[kind], heard.From(ear, kind).loud);
            var riffle = heard.From(ear, RiverHeard.Riffle);
            if (hidden && riffle.open > 0.9f) before++;
            hidden = riffle.loud > 0.03f && (riffle.open < 0.5f || hidden && riffle.open < 0.9f);
        }
        TestContext.Out?.WriteLine($"{before} riffles come into sight that were heard before; loudest riffle {most[0]:0.00}, fall {most[1]:0.00}, slack {most[2]:0.00}, spring {most[3]:0.00}");
        Assert.That(before, Is.GreaterThan(1));
        Assert.That(most.Take(RiverHeard.Roar).Min(), Is.GreaterThan(0.08f));
        Assert.That(most[RiverHeard.Roar], Is.Zero, "a great fall roars where there is none");
    }

    [Test]
    public void WhatLivesThereMindsWhoComes()
    {
        var life = RiverLifeLaid.Of(Land(), Things());
        TestContext.Out?.WriteLine($"{life.trout.Count} trout, {life.frogs.Count} frogs, {life.perches.Count} perches, {life.stands.Count} stands; {Things().tracks.Count} tracks");
        var far = new Vector3(110f, 12f, 120f);
        for (int k = 0; k < 20; k++) life.Step(0.1f, far + Vector3.right * 40f);
        var perch = life.perches[life.fisher.on];
        Assert.That(life.Fisher().wings || life.fisher.dives > 0f, Is.EqualTo(life.fisher.dives > 0f));
        life.Step(0.1f, perch + new Vector3(3f, 0f, 0f));
        Assert.That(life.fisher.aloft, Is.True);
        for (int k = 0; k < 200; k++) life.Step(0.1f, perch);
        Assert.That((life.perches[life.fisher.on] - perch).magnitude, Is.GreaterThan(RiverLife.FisherMinds), "it has flown on");
        var trout = life.trout[0];
        for (int k = 0; k < 10; k++) life.Step(0.05f, trout.home);
        Assert.That((life.Trout(0).at - trout.hides).magnitude, Is.LessThan(0.05f));
        life.Step(0.1f, life.frogs[0].sits);
        life.Step(1f, life.frogs[0].sits);
        Assert.That(life.Frog(0).gone, Is.True);
        foreach (var t in life.trout) Assert.That(Land().At(new Vector2(t.home.x, t.home.z)).level, Is.GreaterThan(t.home.y), "a trout is under water");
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

    [Test]
    public void ARiverRaisedAnewIsStillHeardWhenTheOldOneIsLetGo()
    {
        const long Key = 1756;
        var (old, now) = (new RiverHeard(Land(), null), new RiverHeard(Land(), null));
        var centre = new Vector3(5000f, 0f, -300f);
        RiverHeard.Tell(Key, old, centre);
        RiverHeard.Tell(Key, now, centre);
        RiverHeard.Forget(Key, old);
        Assert.That(RiverHeard.Any, Is.True);
        var course = Land().courses[0];
        foreach (float along in new[] { 60f, course.Length * 0.3f, course.Length * 0.5f, course.Length * 0.8f })
        {
            var s = course.At(along);
            var ear = new Vector3(s.at.x - s.way.y * (s.half + 1.5f), s.level + 1.7f, s.at.y + s.way.x * (s.half + 1.5f)) + centre;
            float most = 0f;
            for (int kind = 0; kind < RiverHeard.Kinds; kind++) most = Mathf.Max(most, RiverHeard.Hear(ear, kind).loud);
            TestContext.Out?.WriteLine($"{along:0} m down: {most:0.00}");
            Assert.That(most, Is.GreaterThan(0.08f), $"{along:0} m down the river");
        }
        RiverHeard.Forget(Key, now);
        Assert.That(RiverHeard.Any, Is.False);
    }
}
