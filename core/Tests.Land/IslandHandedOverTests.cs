// What an island hands to the card in one step (#1647, HandedOver, InParts): its far ground's lists, a drawn tile and a solid tile's points for the largest grid the plans give, each under a frame's share, and the big maps and indices cut into slices that miss nothing.
using System.Linq;
using NUnit.Framework;

public class IslandHandedOverTests
{
    [TestCase(0, 16)]
    [TestCase(1, 16)]
    [TestCase(65536, 16)]
    [TestCase(65537, 16)]
    [TestCase(2250000, 16)]
    [TestCase(3, 1 << 22)]
    public void SlicesMissNothingAndNoneIsLargerThanASlice(int count, int each)
    {
        int next = 0;
        foreach (var (from, n) in HandedOver.Slices(count, each))
        {
            Assert.That(from, Is.EqualTo(next));
            Assert.That(n, Is.GreaterThan(0));
            Assert.That(n == 1 || (long)n * each <= HandedOver.SliceBytes);
            next += n;
        }
        Assert.That(next, Is.EqualTo(count));
        Assert.That(HandedOver.Ms(HandedOver.SliceBytes) + InPartsMs, Is.LessThanOrEqualTo(HandedOver.MostMs), "a slice begun at the end of a turn still ends inside the share");
    }

    const double InPartsMs = 1.0;

    [Test]
    public void NoStepOfTheLargestIslandIsPastAFramesShare()
    {
        var largest = Enumerable.Range(1, 3).SelectMany(seed => new[] { IslandPlan.Home(seed), IslandPlan.Wreck(seed) }).OrderByDescending(p => p.half).First();
        foreach (int n in new[] { largest.GridPoints(out _), 1501, 2001 })
        {
            int across = GroundTiles.Across(n), side = (n - 1 + across - 1) / across + 1, far = (n - 1) / 4 + 1, drawn = DrawnGround.Quads + 1;
            long solid = side * (long)side * 12L, farList = far * (long)far * 16L, tile = drawn * drawn * 72L + DrawnGround.Quads * DrawnGround.Quads * 24L;
            TestContext.Out?.WriteLine($"{n} points across, {across * across} solid tiles: a tile's points {HandedOver.Ms(solid):0.00} ms, the far ground's longest list {HandedOver.Ms(farList):0.00}, a drawn tile {HandedOver.Ms(tile):0.00}; the sea's bed {HandedOver.Ms(n * (long)n * 16L):0.0} in {HandedOver.Slices(n * n, 16).Count()} slices");
            foreach (var (what, bytes) in new[] { ("a solid tile's points", solid), ("the far ground's longest list", farList), ("a drawn tile", tile) }) Assert.That(HandedOver.Ms(bytes), Is.LessThan(HandedOver.MostMs), $"{what} at {n} points across");
        }
    }
}
