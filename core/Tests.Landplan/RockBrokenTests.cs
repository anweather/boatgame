// The valley isle's rock broken as rock breaks (#1770, RiverRock, BrokenCrag, RockAslant, ValleyRockSwitch): each way of the rock had by its word; away from the crag the mountains the older rock to the bit; the fall's wall in blocks of very unlike size whose cracks run aslant, none of them in the water's way or hanging in the air, the slab the water strikes under the water's edge; the crag leaning and its two hollows gone; the outcrops by the river out of the water.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RockBrokenTests
{
    static BrokenCliffs broken, plain;
    static CliffsAsked askedBroken, askedPlain, askedFlows;
    static RiverLand river;

    static (CliffsAsked asked, BrokenCliffs cliffs, RiverLand river) Made(ValleyRock rock, bool worked)
    {
        var world = new IslandWorld();
        ValleyIsleDress.HandIn(world, IsleFileGroundTests.Folder(), true, true, rock);
        var plan = world.Valley(1);
        var ground = (RiverGround)plan.made;
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.HeightAt(new Vector2(i * step - plan.half, j * step - plan.half));
        });
        var asked = WornValleyCliffs.For(plan, new List<Vector2>(), new List<Vector2>(), heights, n, step);
        return (asked, worked ? new BrokenCliffs(heights, n, step, plan.half, asked.seed, WallSets.Of(Path.Combine(IsleFileGroundTests.Folder(), "../Cliffs"), asked.rock), asked.kept, default, asked.page, asked.wet, null, asked.leaves, closes: asked.closes, rounds: asked.choked, aslant: asked.aslant) : null, ground.land);
    }

    [OneTimeSetUp]
    public void BothMade()
    {
        (askedBroken, broken, river) = Made(ValleyRock.Broken, true);
        (askedPlain, plain, _) = Made(ValleyRock.Plain, true);
        (askedFlows, _, _) = Made(ValleyRock.Flows, false);
    }

    [Test]
    public void EachWayIsHadByItsWord()
    {
        Assert.That(ValleyRockSwitch.In(null), Is.EqualTo(ValleyRock.Broken));
        Assert.That(ValleyRockSwitch.In(new[] { "Boat.exe", "-worn-valley" }), Is.EqualTo(ValleyRock.Broken));
        Assert.That(ValleyRockSwitch.In(new[] { "Boat.exe", "-valley-rock-flows" }), Is.EqualTo(ValleyRock.Flows));
        Assert.That(ValleyRockSwitch.In(new[] { "Boat.exe", "-valley-rock-plain" }), Is.EqualTo(ValleyRock.Plain));
        Assert.That((askedBroken.page, askedBroken.aslant != null, askedBroken.workedFile != null), Is.EqualTo(((LayerPage)null, true, true)));
        Assert.That((askedPlain.page, askedPlain.aslant, askedPlain.workedFile), Is.EqualTo(((LayerPage)null, (RockAslant)null, (string)null)));
        Assert.That((askedFlows.page, askedFlows.aslant, askedFlows.workedFile), Is.EqualTo((LayerPage.UnlikeFlows, (RockAslant)null, (string)null)));
    }

    [Test]
    public void AwayFromTheCragTheMountainsAreTheOlderRock()
    {
        var (a, b) = (new BrokenCliffs.Seen(), new BrokenCliffs.Seen());
        int rock = 0;
        var other = new List<string>();
        for (float x = -300f; x < 420f; x += 7f)
            for (float z = -200f; z < 400f; z += 7f)
            {
                if (x > -5f && x < 250f && z > 170f && z < 375f || !broken.InHole(x, z)) continue;
                for (float down = 0.5f; down < 9f; down += 2f)
                {
                    var p = new Vector3(x, broken.Drawn(x, z) - down, z);
                    var side = broken.At(p, a, out _);
                    if (side != plain.At(p, b, out _)) other.Add($"{x},{z},{down}");
                    if (side == RockSide.Wall) rock++;
                }
            }
        Assert.That(other, Is.Empty);
        Assert.That(rock, Is.GreaterThan(500));
    }

    static IEnumerable<RiverRock> Walls() => river.walls.Where(w => !w.crag).Select(w => new RiverRock(RiverWallLine.Of(w)));

    static RiverWall Great() => river.walls.Single(w => w.strike.wide > 0f);

    [Test]
    public void TheGreatFallsWallIsAFewGreatBlocksAndManySmall()
    {
        var sizes = new RiverRock(RiverWallLine.Of(Great())).blocks.Select(b => b.size).OrderByDescending(s => s).ToList();
        TestContext.Out?.WriteLine($"{sizes.Count} blocks: {string.Join(" ", sizes.Select(s => s.ToString("0.0")))}");
        Assert.That(sizes.Count, Is.InRange(18, 90));
        Assert.That(sizes[0], Is.GreaterThan(3f));
        Assert.That(sizes[0] / sizes[sizes.Count * 3 / 4], Is.GreaterThan(3f));
    }

    [Test]
    public void FewCracksStandPlumbAndNoTwoWaysAreAlike()
    {
        float plumb = 0f, all = 0f;
        var ways = new HashSet<int>();
        foreach (var b in Walls().SelectMany(r => r.blocks))
            for (int k = 0; k < b.ring.Count; k++)
            {
                var edge = b.ring[(k + 1) % b.ring.Count] - b.ring[k];
                float off = Mathf.Atan2(Mathf.Abs(edge.x), Mathf.Abs(edge.y)) * Mathf.Rad2Deg;
                if (edge.magnitude < 0.8f) continue;
                all += edge.magnitude;
                if (off < 5f) plumb += edge.magnitude;
                if (off < 60f) ways.Add(Mathf.RoundToInt(Mathf.Atan2(edge.x * Mathf.Sign(edge.y), Mathf.Abs(edge.y)) * Mathf.Rad2Deg / 3f));
            }
        TestContext.Out?.WriteLine($"{100f * plumb / all:0.0}% plumb, {ways.Count} ways");
        Assert.That(plumb / all, Is.LessThan(0.08f));
        Assert.That(ways.Count, Is.GreaterThan(12));
    }

    [Test]
    public void NoBlockIsInAFallsWay()
    {
        int falls = 0;
        foreach (var rock in Walls().Where(r => r.on.wall.gateHalf > 0f))
        {
            falls++;
            var wall = rock.on.wall;
            foreach (var b in rock.blocks)
                foreach (var p in b.ring.Append(b.middle))
                {
                    if (p.y < wall.foot + 0.7f) continue;
                    var at = rock.Place(p, b.Front(p));
                    var plan = new Vector2(at.x, at.z);
                    if (Mathf.Abs(rock.Aside(plan)) > wall.gateHalf || rock.Before(plan) < -1f || rock.Before(plan) > 5f) continue;
                    Assert.That(at.y, Is.LessThan(rock.on.lip + 0.12f), $"rock over the lip at {at}, {rock.Aside(plan):0.00} aside of {wall.gateHalf:0.00}, {rock.Before(plan):0.00} before");
                    float water = wall.strike.wide > 0f ? wall.strike.Pushes(rock.Aside(plan), at.y, rock.Sheet(at.y)) : rock.Sheet(at.y);
                    Assert.That(rock.Before(plan), Is.LessThan(water), $"rock through the water at {at}");
                }
        }
        Assert.That(falls, Is.GreaterThan(1));
    }

    [Test]
    public void TheWaterKeepsItsWidthAndIsThrownOutByTheSlabAlone()
    {
        var wall = Great();
        var fall = river.EveryFall.Single(f => (f.at - wall.strike.at).sqrMagnitude < 0.01f);
        var water = new RiverWater(river, new List<RiverLies>());
        var with = water.Falling(fall);
        river.strikes.Clear();
        var without = water.Falling(fall);
        river.strikes.Add(wall.strike);
        var side = new Vector2(-fall.way.y, fall.way.x);
        int thrown = 0;
        for (int k = 0; k < with.at.Count; k++)
        {
            Vector3 off = with.at[k] - without.at[k];
            var plan = new Vector2(off.x, off.z);
            Assert.That(Mathf.Abs(off.y) + Mathf.Abs(Vector2.Dot(plan, side)), Is.LessThan(0.001f), "the water made narrower");
            Assert.That(Vector2.Dot(plan, fall.way), Is.GreaterThan(-0.001f));
            if (plan.magnitude > 0.2f) thrown++;
        }
        Assert.That(thrown, Is.InRange(10, with.at.Count / 2));
    }

    [Test]
    public void NoBlockHangsInTheAir()
    {
        foreach (var rock in Walls())
            foreach (var b in rock.blocks)
            {
                float low = b.ring.Min(p => p.y);
                if (low < rock.Foot(b.middle.x) + 0.6f) continue;
                Assert.That(rock.blocks.Any(o => o != b && o.ring.Min(p => p.y) < low && o.ring.Max(p => p.x) > b.ring.Min(p => p.x) && o.ring.Min(p => p.x) < b.ring.Max(p => p.x)), $"a block of {b.size:0.0} m on nothing at {rock.At(b.middle.x, 0f)}, {b.middle.y}");
            }
    }

    [Test]
    public void TheCragLeansAndIsHighestInOnePlace()
    {
        var tops = new List<(float x, float high)>();
        for (float x = 70f; x < 176f; x += 2f)
        {
            float most = 0f;
            for (float z = 244f; z < 275f; z += 1.5f) most = Mathf.Max(most, broken.TopAt(x, z));
            tops.Add((x, most));
        }
        TestContext.Out?.WriteLine(string.Join(" ", tops.Select(t => $"{t.x:0}:{t.high:0}")));
        float summit = tops.Max(t => t.high), at = tops.First(t => t.high == summit).x;
        Assert.That(at, Is.InRange(96f, 126f));
        Assert.That(tops.Where(t => t.x < 92f).Max(t => t.high), Is.LessThan(summit - 18f), "the shoulder is not low");
        Assert.That(tops.Where(t => t.x > at + 30f).Average(t => t.high), Is.LessThan(summit - 14f), "a second tower as high");
        float West(float up) => Enumerable.Range(0, 60).Select(k => 70f + k).First(x => Enumerable.Range(0, 20).Any(j => broken.TopAt(x, 244f + 1.5f * j) > up));
        Assert.That(West(82f), Is.LessThan(West(62f) + 6f), "it does not lean");
    }

    [Test]
    public void ThePitAndTheSquareHollowAreGone()
    {
        var pits = new List<string>();
        for (float x = 70f; x < 178f; x += 1f)
            for (float z = 208f; z < 238f; z += 1f)
                if (!river.WaterNear(new Vector2(x, z), 0f, 1f) && broken.InHole(x, z) && broken.TopAt(x, z) < broken.Drawn(x, z) - 2.5f) pits.Add($"{x},{z}");
        Assert.That(pits, Is.Empty);
    }

    [Test]
    public void FernsStandOnLedgesOutOfTheWater()
    {
        int ferns = 0;
        foreach (var rock in Walls())
            foreach (var (at, faces) in rock.Ferns())
            {
                ferns++;
                Assert.That(faces.magnitude, Is.EqualTo(1f).Within(0.01f));
                Assert.That(at.y, Is.GreaterThan(rock.on.wall.under(new Vector2(at.x, at.z)) - 0.05f), $"a fern underground at {at}");
            }
        TestContext.Out?.WriteLine($"{ferns} ferns");
        Assert.That(ferns, Is.GreaterThan(25));
    }

    [Test]
    public void TheOutcropsKeepOutOfTheWaterAndNoTreeGrowsThroughThem()
    {
        var near = river.walls.Where(w => !w.crag && w.gateHalf <= 0f && w.line.Any(p => p.x > 60f && p.x < 150f && p.y > 170f && p.y < 215f)).ToList();
        TestContext.Out?.WriteLine($"{near.Count} walls by the river between, {river.walls.Count} in all");
        Assert.That(near.Count, Is.GreaterThan(3));
        foreach (var wall in near)
            foreach (var p in wall.line) Assert.That(river.WaterNear(p), Is.False, $"an outcrop in the water at {p}");
    }
}
