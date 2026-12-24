// The near ground's drawn tiles (C174): they cover the grid edge to edge, each at most DrawnGround.Quads quads a side, neighbours sharing their edge row; a flat one (the sea's floor) casts no shadow (B409).
using NUnit.Framework;

public class DrawnGroundTests
{
    [Test]
    public void TheTilesCoverTheGridAndShareTheirEdges()
    {
        foreach (int n in new[] { 805, 513, 130, 129 })
        {
            int across = DrawnGround.Across(n), at = 0;
            for (int k = 0; k < across; k++)
            {
                var (from, to) = DrawnGround.Span(n, k);
                Assert.AreEqual(at, from, $"n {n} tile {k} begins where the last ended");
                Assert.Greater(to, from);
                Assert.LessOrEqual(to - from, DrawnGround.Quads);
                at = to;
            }
            Assert.AreEqual(n - 1, at, $"n {n}: the last tile ends at the grid's edge");
        }
    }

    [Test]
    public void OnlyAFlatTileCastsNoShadow()
    {
        Assert.IsTrue(DrawnGround.Flat(0f));
        Assert.IsFalse(DrawnGround.Flat(0.01f));
        Assert.IsFalse(DrawnGround.Flat(27.8f));
        Assert.IsFalse(DrawnGround.Casts(0f));
        Assert.IsTrue(DrawnGround.Casts(27.8f));
    }

    [Test]
    public void ATileAsTallAsAMountainCastsNoneForItLeavesTheShadeOfAllElseTooFewSteps()
    {
        const float steps = 65536f, push = 0.03f;
        Assert.Less(DrawnGround.TallestShade / steps, push);
        Assert.IsFalse(DrawnGround.Casts(3230f));
    }
}
