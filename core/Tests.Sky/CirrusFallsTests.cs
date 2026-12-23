using System;
using System.Linq;
using NUnit.Framework;

// The wisps drawn from the side for low in the sky (experiment #1491, CirrusFalls): the same every time, none reaching its tile's edge, no two alike, blue showing through all but a head's core, and the tail thinned to nothing at its end.
public class CirrusFallsTests
{
    const int W = CirrusFalls.Wide, H = CirrusFalls.High, C = CirrusFalls.Channels;
    static readonly float[][] shapes = Enumerable.Range(0, CirrusFalls.Count).AsParallel().AsOrdered().Select(CirrusFalls.Drawn).ToArray();

    static float Ice(int which, int x, int y) => shapes[which][(y * W + x) * C];

    static double Mean(int which, float from, float to)
    {
        double sum = 0;
        int first = (int)(from * H), last = (int)(to * H);
        for (int y = first; y < last; y++) for (int x = 0; x < W; x++) sum += Ice(which, x, y);
        return sum / ((last - first) * W);
    }

    [Test]
    public void TheSameShapesEveryTime()
    {
        foreach (int which in new[] { 0, 5, 11 }) Assert.That(CirrusFalls.Drawn(which), Is.EqualTo(shapes[which]), which.ToString());
    }

    [Test]
    public void NoShapeReachesItsTilesEdge()
    {
        for (int which = 0; which < shapes.Length; which++)
        {
            float edge = 0f;
            for (int x = 0; x < W; x++) edge = MathF.Max(edge, MathF.Max(Ice(which, x, 0), Ice(which, x, H - 1)));
            for (int y = 0; y < H; y++) edge = MathF.Max(edge, MathF.Max(Ice(which, 0, y), Ice(which, W - 1, y)));
            Assert.That(edge, Is.Zero, $"shape {which}");
        }
    }

    [Test]
    public void BlueShowsThroughAllButTheHeadsCore()
    {
        for (int which = 0; which < shapes.Length; which++)
        {
            int below = 0, seen = 0;
            for (int y = (int)(0.35f * H); y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    if (Ice(which, x, y) > 0.05f) seen++;
                    if (Ice(which, x, y) > 0.75f) below++;
                }
            TestContext.Out?.WriteLine($"CIRRUS fall {which}: {below} of {seen} points of its tail nearly solid; head {Mean(which, 0.08f, 0.2f):0.000}, middle {Mean(which, 0.4f, 0.52f):0.000}, end {Mean(which, 0.88f, 1f):0.000}");
            Assert.That(below, Is.LessThanOrEqualTo(seen * 0.02), $"shape {which}");
        }
    }

    [Test]
    public void EveryTailThinsToNothing()
    {
        for (int which = 0; which < shapes.Length; which++)
            Assert.That(Mean(which, 0.88f, 1f), Is.LessThan(0.15 * Mean(which, 0.14f, 0.4f)), $"shape {which}");
    }

    [Test]
    public void NoTwoAreAlike()
    {
        for (int a = 0; a < shapes.Length; a++)
            for (int b = a + 1; b < shapes.Length; b++)
            {
                double apart = 0, all = 0;
                for (int i = 0; i < W * H; i++)
                {
                    apart += Math.Abs(shapes[a][i * C] - shapes[b][i * C]);
                    all += shapes[a][i * C] + shapes[b][i * C];
                }
                Assert.That(apart / all, Is.GreaterThan(0.2), $"{a} and {b}");
            }
    }
}
