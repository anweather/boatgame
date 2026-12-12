// The near ground's drawn tiles (C174): they cover the grid edge to edge, each at most DrawnGround.Quads quads a side, neighbours sharing their edge row.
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
}
