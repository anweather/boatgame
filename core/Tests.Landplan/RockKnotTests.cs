// The harder rock pushed up through the valley isle's older one (#1770, RockKnot, ValleyRockSwitch): each way of the rock had by its word; away from the knot the mountains the older rock to the bit; the join between whole columns; at the falls no column in the water's way, some leaning, some lying in the pool, ferns on broken heads alone; and the outcrops by the river out of the water.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RockKnotTests
{
    static BrokenCliffs mixed, plain;
    static CliffsAsked askedMixed, askedPlain, askedFlows;
    static RiverLand river;

    static (CliffsAsked asked, BrokenCliffs cliffs, RiverLand river) Made(ValleyRock rock, bool worked)
    {
        var was = ValleyRockSwitch.Now;
        ValleyRockSwitch.Now = rock;
        try
        {
            var world = new IslandWorld();
            ValleyIsleDress.HandIn(world, IsleFileGroundTests.Folder(), true, true);
            var plan = world.Valley(1);
            var ground = (RiverGround)plan.made;
            int n = plan.GridPoints(out float step);
            var heights = new float[n * n];
            GridRows.Each(n, j =>
            {
                for (int i = 0; i < n; i++) heights[j * n + i] = ground.HeightAt(new Vector2(i * step - plan.half, j * step - plan.half));
            });
            var asked = WornValleyCliffs.For(plan, new List<Vector2>(), new List<Vector2>(), heights, n, step);
            return (asked, worked ? new BrokenCliffs(heights, n, step, plan.half, asked.seed, WallSets.Of(Path.Combine(IsleFileGroundTests.Folder(), "../Cliffs"), asked.rock), asked.kept, default, asked.page, asked.wet, null, asked.leaves, asked.closes, asked.choked, asked.knot) : null, ground.land);
        }
        finally
        {
            ValleyRockSwitch.Now = was;
        }
    }

    [OneTimeSetUp]
    public void BothMade()
    {
        (askedMixed, mixed, river) = Made(ValleyRock.Mixed, true);
        (askedPlain, plain, _) = Made(ValleyRock.Plain, true);
        (askedFlows, _, _) = Made(ValleyRock.Flows, false);
    }

    [Test]
    public void EachWayIsHadByItsWord()
    {
        Assert.That(ValleyRockSwitch.In(null), Is.EqualTo(ValleyRock.Mixed));
        Assert.That(ValleyRockSwitch.In(new[] { "Boat.exe", "-worn-valley" }), Is.EqualTo(ValleyRock.Mixed));
        Assert.That(ValleyRockSwitch.In(new[] { "Boat.exe", "-valley-rock-flows" }), Is.EqualTo(ValleyRock.Flows));
        Assert.That(ValleyRockSwitch.In(new[] { "Boat.exe", "-valley-rock-plain" }), Is.EqualTo(ValleyRock.Plain));
        Assert.That((askedMixed.page, askedMixed.knot != null, askedMixed.workedFile != null), Is.EqualTo(((LayerPage)null, true, true)));
        Assert.That((askedPlain.page, askedPlain.knot, askedPlain.workedFile), Is.EqualTo(((LayerPage)null, (RockKnot)null, (string)null)));
        Assert.That((askedFlows.page, askedFlows.knot, askedFlows.workedFile), Is.EqualTo((LayerPage.UnlikeFlows, (RockKnot)null, (string)null)));
    }

    [Test]
    public void AwayFromTheKnotTheMountainsAreTheOlderRock()
    {
        var (a, b) = (new BrokenCliffs.Seen(), new BrokenCliffs.Seen());
        int rock = 0;
        for (float x = -300f; x < 420f; x += 7f)
            for (float z = -200f; z < 400f; z += 7f)
            {
                if (Mathf.Abs(x - 127f) < 90f && Mathf.Abs(z - 262f) < 70f || !mixed.InHole(x, z)) continue;
                for (float down = 0.5f; down < 9f; down += 2f)
                {
                    var p = new Vector3(x, mixed.Drawn(x, z) - down, z);
                    var side = mixed.At(p, a, out var here);
                    Assert.That(side, Is.EqualTo(plain.At(p, b, out _)), $"at {p}");
                    Assert.That(here.layered, Is.False);
                    if (side == RockSide.Wall) rock++;
                }
            }
        Assert.That(rock, Is.GreaterThan(1000));
    }

    [Test]
    public void AColumnIsInTheKnotWhollyOrNotAtAll()
    {
        var knot = askedMixed.knot;
        var of = new Dictionary<(int, int), bool>();
        int inside = 0, all = 0;
        for (float x = 40f; x < 215f; x += 0.4f)
            for (float z = 200f; z < 320f; z += 0.4f)
            {
                bool here = knot.At(x, z);
                var column = knot.stone.JointAt(knot.stone.At(x, RockKnot.Inside, z), x, z);
                if (!of.TryGetValue((column.i, column.j), out bool said)) of[(column.i, column.j)] = here;
                else Assert.That(here, Is.EqualTo(said), $"a column cut at {x}, {z}");
                all++;
                if (here) inside++;
            }
        Assert.That(inside / (float)all, Is.InRange(0.15f, 0.6f));
    }

    [Test]
    public void TheCragStandsInColumns()
    {
        var seen = new BrokenCliffs.Seen();
        int columns = 0, walls = 0;
        for (float x = 100f; x < 155f; x += 1f)
            for (float up = 48f; up < 70f; up += 3f)
                for (float z = 235f; z < 262f; z += 1f)
                {
                    if (mixed.At(new Vector3(x, up, z), seen, out var here) != RockSide.Wall) continue;
                    walls++;
                    if (here.layered && here.joint.Any) columns++;
                    break;
                }
        Assert.That(walls, Is.GreaterThan(100));
        Assert.That(columns, Is.GreaterThan(0.95f * walls));
    }

    [Test]
    public void NoColumnStandsInAFallsWay()
    {
        int falls = 0, leaning = 0, standing = 0;
        foreach (var wall in river.walls.Where(w => !w.crag))
        {
            var laid = RiverColumnsLaid.Of(RiverWallLine.Of(wall));
            foreach (var (i, j) in laid.Standing())
            {
                var c = laid.At(i, j);
                standing++;
                if (c.leans != Vector2.zero) leaning++;
                if (wall.gateHalf <= 0f) continue;
                var off = c.at - wall.sprayFrom + wall.gateWay;
                float before = Vector2.Dot(off, wall.gateWay), aside = Mathf.Abs(off.x * wall.gateWay.y - off.y * wall.gateWay.x);
                if (aside < wall.gateHalf && before > 0.6f && before < 3f) Assert.Fail($"a column in the fall at {c.at}");
            }
            if (wall.gateHalf > 0f) falls++;
        }
        TestContext.Out.WriteLine($"{falls} falls, {standing} columns, {leaning} lean");
        Assert.That(falls, Is.GreaterThan(1));
        Assert.That(leaning / (float)standing, Is.InRange(0.1f, 0.6f));
    }

    [Test]
    public void ColumnsLieBeforeTheGreatFallAlone()
    {
        var with = river.walls.Where(w => RiverColumnsLaid.Fallen(RiverWallLine.Of(w)).Any()).ToList();
        Assert.That(with.Count, Is.EqualTo(1));
        var fall = river.EveryFall.OrderByDescending(f => f.High).First();
        foreach (var lies in RiverColumnsLaid.Fallen(RiverWallLine.Of(with[0])))
        {
            Assert.That((new Vector2(lies.to.x, lies.to.z) - fall.at).magnitude, Is.LessThan(8f));
            Assert.That(river.At(new Vector2(lies.to.x, lies.to.z)).Deep, Is.GreaterThan(-0.4f), $"on dry land at {lies.to}");
        }
    }

    [Test]
    public void FernsStandOnBrokenHeadsBesideTallerColumns()
    {
        int ferns = 0;
        foreach (var wall in river.walls.Where(w => !w.crag))
            foreach (var (at, faces) in RiverColumnsLaid.Of(RiverWallLine.Of(wall)).Ferns(wall))
            {
                ferns++;
                Assert.That(faces.magnitude, Is.EqualTo(1f).Within(0.01f));
                Assert.That(at.y, Is.GreaterThan(wall.under(new Vector2(at.x, at.z)) - 0.05f), $"a fern underground at {at}");
            }
        Assert.That(ferns, Is.GreaterThan(40));
    }

    [Test]
    public void TheOutcropsKeepOutOfTheWaterAndNoTreeGrowsThroughThem()
    {
        var near = river.walls.Where(w => !w.crag && w.gateHalf <= 0f && w.line.Any(p => p.x > 60f && p.x < 150f && p.y > 170f && p.y < 215f)).ToList();
        Assert.That(near.Count, Is.GreaterThan(3));
        foreach (var wall in near)
            foreach (var p in wall.line) Assert.That(river.WaterNear(p), Is.False, $"an outcrop in the water at {p}");
    }
}
