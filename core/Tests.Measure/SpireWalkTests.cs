// The way up an island of spires walked (brief 427) by the walker the other islands are proved with (WalkerReach, the sailor's own step): on the ground as the game draws it, with every needle's rock in the way, from the landing over the saddle to the foot of the highest needle and half way round it, or to the needle the rope hangs from. Off the way and its banks all is taken for sea, so that what is reached is reached by the way.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SpireWalkTests
{
    const float Wall = 1000f, BodyHalf = 0.35f;

    static (SpireIsle isle, SpireCliffs rock) Raised(SpireSize size, int seed)
    {
        var isle = new SpireIsle(seed, size);
        float step = SpireLand.Step(isle);
        var ground = new MadeGround(SpireLand.Shape(isle), isle.half, step);
        int n = Mathf.RoundToInt(isle.half * 2f / step) + 1;
        step = isle.half * 2f / (n - 1);
        var heights = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = ground.Shape(new Vector2(i * step - isle.half, j * step - isle.half), out _, out _, out _);
        });
        return (isle, new SpireCliffs(isle, heights, n, step, isle.half));
    }

    static float Walked(SpireIsle isle, SpireCliffs rock, Vector2 p)
    {
        if (!isle.way.Nearest(p, out float off, out _) || off > isle.way.half + 1f) return -1f;
        float ground = rock.Drawn(p.x, p.y);
        foreach (float up in new[] { 0.5f, 1.2f, 1.8f })
            if (isle.Spires(new Vector3(p.x, ground + up, p.y)) > -BodyHalf) return Wall;
        return ground;
    }

    [Test]
    public void ABodyWalksFromTheLandingToTheEndOfTheWay([Values(SpireSize.Small, SpireSize.Middle)] SpireSize size, [Values(1, 7, 406, 90210)] int seed)
    {
        var (isle, rock) = Raised(size, seed);
        Assert.IsNotNull(isle.way, "no way up");
        var way = isle.way;
        float steep = 0f;
        for (int k = 1; k < way.line.Count; k++) steep = Mathf.Max(steep, Mathf.Abs(way.line[k].y - way.line[k - 1].y) / SpireWay.Apart);
        TestContext.Out?.WriteLine($"{size} {seed}: {way.length:0} m of way, up to {way.line.Max(p => p.y):0} m, the saddle {way.Saddle.y:0} m at {way.saddleAt * SpireWay.Apart:0} m of it, steepest {steep:0.00}, rope {(isle.rope == null ? "none" : $"{isle.rope.Flat.magnitude:0} m, {isle.rope.far.y - isle.Land(new Vector2(isle.rope.far.x, isle.rope.far.z)):0} m over the ground, {(new Vector2(isle.rope.near.x, isle.rope.near.z) - new Vector2(way.Saddle.x, way.Saddle.z)).magnitude:0} m from the saddle")}");
        Assert.LessOrEqual(steep, SpireWay.Steepest + 0.01f);
        var walk = WalkerReach.Of(p => Walked(isle, rock, p), isle.half, new List<Vector2> { isle.landing }, seed);
        foreach (var (at, what) in new[] { (way.line[way.browAt], "the brow over the raft"), (way.Saddle, "the saddle"), (way.Top, "the end") })
            Assert.AreEqual(WalkerReach.Reached, walk.state[walk.CellOf(new Vector2(at.x, at.z))], what);
    }

    [Test]
    public void TheSmallOnesWayEndsHalfWayRoundTheHighestNeedle([Values(1, 7, 406, 90210)] int seed)
    {
        var isle = new SpireIsle(seed, SpireSize.Small);
        var needle = isle.Tallest.blades[0].heart;
        var round = isle.way.line.Skip(isle.way.saddleAt).Select(p => new Vector2(p.x, p.z) - needle).ToList();
        float turned = 0f;
        for (int k = 1; k < round.Count; k++) if (round[k].magnitude < 4f * isle.Tallest.round + 20f) turned += Vector2.SignedAngle(round[k - 1], round[k]);
        Assert.Greater(Mathf.Abs(turned), 130f, "not round it");
        Assert.Less(round.Min(p => p.magnitude), isle.Tallest.round * 1.5f + 14f, "not at its foot");
    }

    [Test]
    public void AMiddleOnesRopeHangsFreeWithinSightOfTheWaysEnd([Values(1, 7, 406, 90210)] int seed)
    {
        var isle = new SpireIsle(seed, SpireSize.Middle);
        Assert.IsNotNull(isle.rope, "no two needles for a rope");
        var end = new Vector2(isle.way.Top.x, isle.way.Top.z);
        Assert.Less((end - new Vector2(isle.rope.near.x, isle.rope.near.z)).magnitude, 25f);
        for (float t = 0.1f; t < 0.95f; t += 0.05f) Assert.Less(isle.Spires(isle.rope.At(t)), 0f, "the rope goes through rock");
    }
}
