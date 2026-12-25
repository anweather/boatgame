// The forest island's cliffs as the game draws and touches them (C185): the grid's hole covers where the rock leaves the height map, the rock meets the grid at the hole's outline a little under it, a walker finds ground with headroom under an overhang and behind the fall, a hull's ground is the rock's, and the same seed gives the same hole and chunks.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ForestRockTests
{
    static readonly Lazy<ForestRock> Made = new(() => Make(1));

    static ForestRock Make(int seed)
    {
        var plan = IslandPlan.MakeForest(seed, IslandPlan.MakeKeptHome(seed));
        var cliffs = ForestCliffs.Of(plan);
        int n = plan.GridPoints(out float step);
        var heights = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) heights[j * n + i] = plan.Shape(plan.centre + new Vector2(-plan.half + i * step, -plan.half + j * step), out _, out _, out _);
        return ForestRock.Of(cliffs, heights, n, step, plan.half);
    }

    [Test]
    public void TheHoleTakesTheFaceAndLeavesTheTop()
    {
        var rock = Made.Value;
        var sea = rock.cliffs.sea;
        int faceIn = 0, faces = 0;
        for (float s = 40f; s < sea.frame.length - 40f; s += 10f)
        {
            var xz = sea.frame.World(s, 0f);
            float fx = (xz.x + rock.half) / rock.step, fz = (xz.y + rock.half) / rock.step;
            faces++;
            if (rock.Holds((int)fx, (int)fz)) faceIn++;
        }
        Console.WriteLine($"hole {rock.holes} quads; the face's foot in it at {faceIn} of {faces} places");
        Assert.Greater(faceIn, faces * 9 / 10);
    }

    [Test]
    public void TheRockMeetsTheGridAtTheOutlineJustUnderIt()
    {
        var rock = Made.Value;
        int q = rock.n - 1, checkedAt = 0, above = 0, gap = 0;
        float sink = ForestRock.Sink(ForestRock.FineCell);
        for (int j = 1; j < q - 1; j++)
            for (int i = 1; i < q - 1; i++)
            {
                if (!rock.Holds(i, j) || rock.Holds(i - 1, j)) continue;
                var xz = rock.Point(i, j) + new Vector2(0f, rock.step * 0.5f);
                float h = rock.Drawn(xz);
                checkedAt++;
                if (rock.Field(new Vector3(xz.x, h + 0.01f, xz.y), sink) < 0f) above++;
                if (rock.Field(new Vector3(xz.x, h - sink - 0.15f, xz.y), sink) > 0f) gap++;
            }
        Console.WriteLine($"outline: {checkedAt} edges, the rock over the grid at {above}, more than 0.15 m under its sink at {gap}");
        Assert.Greater(checkedAt, 50);
        Assert.AreEqual(0, above);
        Assert.AreEqual(0, gap);
    }

    [Test]
    public void AWalkerStandsBehindTheFallUnderItsCap()
    {
        var rock = Made.Value;
        var cliffs = rock.cliffs;
        var xz = cliffs.falls.frame.World(ForestCliffs.FallsReach, -2f);
        float bench = cliffs.beds.bench;
        var from = new Vector3(xz.x, bench + 2f, xz.y);
        float ground = rock.GroundBelow(from);
        float room = Headroom(rock, new Vector3(xz.x, ground, xz.y));
        Console.WriteLine($"behind the fall: ground {ground:0.00} (bench {bench:0.00}), {room:0.0} m to the cap, the top {rock.Topmost(xz):0.0}");
        Assert.AreEqual(bench, ground, 0.6f);
        Assert.Greater(room, 2f);
        Assert.Greater(rock.Topmost(xz), ground + room);
    }

    [Test]
    public void AWalkerStandsUnderAnOverhangOnTheSeaCliff()
    {
        var rock = Made.Value;
        var sea = rock.cliffs.sea;
        int found = 0;
        float best = 0f;
        for (float s = 20f; s < sea.frame.length - 20f; s += 2f)
            for (float n = -6f; n <= 4f; n += 1f)
            {
                var xz = sea.frame.World(s, n);
                float top = rock.Topmost(xz);
                if (top < 8f) continue;
                float ground = rock.GroundBelow(new Vector3(xz.x, 6f, xz.y));
                if (float.IsNaN(ground) || ground < 0.6f || ground > 5f) continue;
                float room = Headroom(rock, new Vector3(xz.x, ground, xz.y));
                if (room < 2f || ground + room > top - 1f) continue;
                found++;
                best = Mathf.Max(best, room);
            }
        Console.WriteLine($"dry places under an overhang with 2 m of headroom: {found}, the most room {best:0.0} m");
        Assert.Greater(found, 0);
    }

    static float Headroom(ForestRock rock, Vector3 at)
    {
        float sink = ForestRock.Sink(ForestRock.FineCell);
        for (float up = 0.3f; up < 30f; up += 0.1f)
            if (rock.Field(at + Vector3.up * up, sink) < 0f) return up;
        return 30f;
    }

    [Test]
    public void TheSameSeedGivesTheSameHoleAndRock()
    {
        var a = Made.Value;
        var b = Make(1);
        Assert.IsTrue(a.hole.SequenceEqual(b.hole));
        var key = a.Chunks(2)[a.Chunks(2).Count / 2];
        var pa = a.Mesh(key);
        var pb = b.Mesh(key);
        Assert.IsTrue(pa.verts.SequenceEqual(pb.verts));
        Assert.IsTrue(pa.paint.SequenceEqual(pb.paint));
    }
}
