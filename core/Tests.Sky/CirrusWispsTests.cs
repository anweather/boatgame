using System;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;

// The shapes the combed cirrus is drawn from (experiment #1491, CirrusWisps): the same every time, none reaching its tile's edge, a mare's tail whitest at its head, crisp on the side its threads turn on, combed on the other and thinned to nothing at its end, and a front's sheet a thin veil with bright strands in it.
public class CirrusWispsTests
{
    const int W = CirrusWisps.Wide, H = CirrusWisps.High;
    static readonly float[][] shapes = Enumerable.Range(0, CirrusWisps.Count).Select(CirrusWisps.Drawn).ToArray();

    static double CpuMs() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static float Most(float[] a, int from, int to)
    {
        float most = 0f;
        for (int y = 0; y < H; y++) for (int x = from; x < to; x++) most = MathF.Max(most, a[y * W + x]);
        return most;
    }

    static float Mean(float[] a, int from, int to)
    {
        float sum = 0f;
        for (int y = 0; y < H; y++) for (int x = from; x < to; x++) sum += a[y * W + x];
        return sum / (H * (to - from));
    }

    [Test]
    public void TheSameShapesEveryTime()
    {
        foreach (int which in new[] { 0, 4, CirrusWisps.Tails }) Assert.That(CirrusWisps.Drawn(which), Is.EqualTo(shapes[which]), which.ToString());
    }

    [Test]
    public void NoShapeReachesItsTilesEdge()
    {
        for (int which = 0; which < shapes.Length; which++)
        {
            var a = shapes[which];
            float edge = 0f, near = 0f;
            for (int x = 0; x < W; x++) edge = MathF.Max(edge, MathF.Max(a[x], a[(H - 1) * W + x]));
            for (int y = 0; y < H; y++)
            {
                edge = MathF.Max(edge, MathF.Max(a[y * W], a[y * W + W - 1]));
                near = MathF.Max(near, MathF.Max(a[y * W + 24], a[y * W + W - 25]));
            }
            Assert.That(edge, Is.Zero, $"shape {which}");
            Assert.That(near, Is.LessThan(0.35f), $"shape {which} is cut by its edge's fade");
        }
    }

    [Test]
    public void AMaresTailIsWhitestAtItsHeadAndThinsToNothing()
    {
        for (int which = 0; which < CirrusWisps.Tails; which++)
        {
            var a = shapes[which];
            int head = (int)(CirrusWisps.Head * W);
            float[] along = { Mean(a, head - 40, head + 100), Mean(a, W / 2, W / 2 + 140), Mean(a, W - 200, W - 60) };
            TestContext.Out?.WriteLine($"CIRRUS tail {which}: head at most {Most(a, head - 40, head + 100):0.00}, mean {along[0]:0.000}, middle {along[1]:0.000}, end {along[2]:0.000}");
            Assert.That(Most(a, head - 40, head + 100), Is.GreaterThan(0.95f));
            Assert.That(along[0], Is.GreaterThan(along[1] * 1.5f));
            Assert.That(along[1], Is.GreaterThan(along[2] * 2f));
        }
    }

    [Test]
    public void ItsThreadsTurnOnACrispSideAndCombOutOnTheOther()
    {
        double crisp = 0, combed = 0;
        for (int which = 0; which < CirrusWisps.Tails; which++)
            for (int x = (int)(0.16f * W); x < (int)(0.30f * W); x += 8)
            {
                var up = Enumerable.Range(0, H).Select(y => shapes[which][y * W + x]).ToArray();
                float most = up.Max();
                combed += Array.FindIndex(up, v => v > 0.7f * most) - Array.FindIndex(up, v => v > 0.1f * most);
                crisp += Array.FindLastIndex(up, v => v > 0.1f * most) - Array.FindLastIndex(up, v => v > 0.7f * most);
            }
        TestContext.Out?.WriteLine($"CIRRUS from nearly clear to white: {combed / crisp:0.0} times as far on the combed side as on the crisp one");
        Assert.That(combed, Is.GreaterThan(crisp * 1.8));
    }

    [Test]
    public void ItsBodyIsThinEnoughToSeeTheSkyThroughAndOnlyItsHeadIsSolid()
    {
        for (int which = 0; which < CirrusWisps.Tails; which++)
        {
            var a = shapes[which];
            int solid = 0, seen = 0, behind = 0;
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    if (a[y * W + x] > 0.1f) seen++;
                    if (a[y * W + x] <= 0.85f) continue;
                    solid++;
                    if (x > 0.62f * W) behind++;
                }
            TestContext.Out?.WriteLine($"CIRRUS tail {which}: {100.0 * solid / seen:0.0}% of it is solid, {behind} of its solid points past the middle of the tail");
            Assert.That(solid, Is.GreaterThan(200).And.LessThan(0.3 * seen), $"tail {which}");
            Assert.That(behind, Is.Zero, $"tail {which}");
        }
    }

    [Test]
    public void AFrontsSheetIsAThinVeilWithBrightStrands()
    {
        for (int which = CirrusWisps.Tails; which < CirrusWisps.Count; which++)
        {
            var body = new System.Collections.Generic.List<float>();
            for (int y = H / 4; y < H / 2; y++) for (int x = W / 6; x < W * 2 / 3; x++) body.Add(shapes[which][y * W + x]);
            body.Sort();
            float middle = body[body.Count / 2], bright = body[(int)(body.Count * 0.98f)];
            TestContext.Out?.WriteLine($"CIRRUS sheet {which}: its veil {middle:0.00}, its strands {bright:0.00}");
            Assert.That(middle, Is.InRange(0.12f, 0.6f));
            Assert.That(bright, Is.GreaterThan(middle * 1.35f));
        }
    }

    [Test]
    public void TheTextureHoldsEveryShapeInItsTile()
    {
        double from = CpuMs();
        var texture = CirrusWisps.Texture();
        TestContext.Out?.WriteLine($"CIRRUS texture of {CirrusWisps.Count} shapes: {CpuMs() - from:0} ms of the processors' time across {Environment.ProcessorCount} cores");
        int wide = CirrusWisps.Columns * W, last = CirrusWisps.Rows * H - 1;
        Assert.That(texture.Length, Is.EqualTo(wide * (last + 1)));
        foreach (int which in new[] { 0, 3, CirrusWisps.Count - 1 })
            foreach (var (x, y) in new[] { (120, 240), (500, 260), (700, 200) })
                Assert.That(texture[(last - which / CirrusWisps.Columns * H - y) * wide + which % CirrusWisps.Columns * W + x], Is.EqualTo((byte)(shapes[which][y * W + x] * 255f + 0.5f)));
    }
}
