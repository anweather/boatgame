using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;

// The shapes the combed cirrus is drawn from (experiment #1491, CirrusWisps): bundles of falling threads, each drawn from several sides, the same every time. None reaches its tile's edge; seen from the side a wisp's tail hangs well below its head, and seen from under it is combed out to one side; its body is thin enough to see the sky through and only its head is solid; it thins to nothing at its end; no two are alike; and a front's sheet is a thin veil with bright strands in it.
public class CirrusWispsTests
{
    const int W = CirrusWisps.Wide, H = CirrusWisps.High, Side = 0, Under = (CirrusWisps.Sides - 1) / 2;
    static readonly byte[] texture = CirrusWisps.Texture();
    static readonly float[][] slices = Enumerable.Range(0, CirrusWisps.Slices).Select(s => Enumerable.Range(0, W * H).Select(i => texture[s * W * H + i] / 255f).ToArray()).ToArray();

    static float[] Seen(int bundle, int view) => slices[bundle * CirrusWisps.Sides + view];

    static float Sum(float[] a, float from, float to)
    {
        float sum = 0f;
        for (int y = 0; y < H; y++) for (int x = (int)(from * W); x < (int)(to * W); x++) sum += a[y * W + x];
        return sum / ((to - from) * W);
    }

    static float Middle(float[] a, float from, float to)
    {
        float sum = 0f, at = 0f;
        for (int y = 0; y < H; y++)
            for (int x = (int)(from * W); x < (int)(to * W); x++)
            {
                sum += a[y * W + x];
                at += a[y * W + x] * (y + 0.5f) / W;
            }
        return at / sum;
    }

    [Test]
    public void TheSameShapesEveryTime()
    {
        foreach (int which in new[] { 0, 4, CirrusWisps.Bundles - 1 })
        {
            var again = CirrusWisps.Bundle(which);
            for (int v = 0; v < CirrusWisps.Sides; v++)
                for (int i = 0; i < W * H; i += 7) Assert.That((byte)(again[v][i] * 255f + 0.5f), Is.EqualTo(texture[(which * CirrusWisps.Sides + v) * W * H + i]), $"bundle {which}, view {v}");
        }
    }

    [Test]
    public void NoShapeReachesItsTilesEdge()
    {
        for (int which = 0; which < slices.Length; which++)
        {
            var a = slices[which];
            float edge = 0f, near = 0f;
            for (int x = 0; x < W; x++)
            {
                edge = MathF.Max(edge, MathF.Max(a[x], a[(H - 1) * W + x]));
                near = MathF.Max(near, MathF.Max(a[20 * W + x], a[(H - 21) * W + x]));
            }
            for (int y = 0; y < H; y++)
            {
                edge = MathF.Max(edge, MathF.Max(a[y * W], a[y * W + W - 1]));
                near = MathF.Max(near, MathF.Max(a[y * W + 20], a[y * W + W - 21]));
            }
            Assert.That(edge, Is.Zero, $"slice {which}");
            Assert.That(near, Is.LessThan(0.35f), $"slice {which} is cut by its edge's fade");
        }
    }

    [Test]
    public void SeenFromTheSideItsTailHangsBelowItsHead()
    {
        for (int which = 0; which < CirrusWisps.Bundles; which++)
        {
            float head = Middle(Seen(which, Side), 0.06f, 0.16f), tail = Middle(Seen(which, Side), 0.55f, 0.75f), hangs = head - tail + CirrusWisps.Tilt * 0.54f;
            TestContext.Out?.WriteLine($"CIRRUS bundle {which}: its tail {hangs:0.000} of its length below its head, {hangs * 18000f:0} m on one 18 km long");
            Assert.That(hangs, Is.InRange(0.035f, 0.13f), $"bundle {which}");
        }
    }

    [Test]
    public void ItsTailThinsToNothing()
    {
        for (int which = 0; which < CirrusWisps.Bundles; which++)
            foreach (int view in new[] { Side, Under })
            {
                var a = Seen(which, view);
                float first = Sum(a, 0.05f, 0.35f), last = Sum(a, 0.78f, 0.95f);
                Assert.That(last, Is.LessThan(0.35f * first), $"bundle {which}, view {view}");
            }
    }

    [Test]
    public void ItsBodyIsThinEnoughToSeeTheSkyThroughAndOnlyItsHeadIsSolid()
    {
        for (int which = 0; which < CirrusWisps.Bundles; which++)
            foreach (int view in new[] { Side, Under })
            {
                var a = Seen(which, view);
                int solid = 0, seen = 0, behind = 0;
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                    {
                        if (a[y * W + x] > 0.1f) seen++;
                        if (a[y * W + x] <= 0.85f) continue;
                        solid++;
                        if (x > 0.62f * W) behind++;
                    }
                TestContext.Out?.WriteLine($"CIRRUS bundle {which}, view {view}: {100.0 * solid / seen:0.0}% of it is solid, {behind} of its solid points past the middle of the tail");
                Assert.That(solid, Is.LessThan(0.25 * seen), $"bundle {which}, view {view}");
                Assert.That(behind, Is.Zero, $"bundle {which}, view {view}");
            }
    }

    [Test]
    public void NoTwoAreAlike()
    {
        float least = 1f;
        for (int a = 0; a < CirrusWisps.Bundles; a++)
            for (int b = a + 1; b < CirrusWisps.Bundles; b++)
            {
                float same = 0f, first = 0f, second = 0f;
                var p = Seen(a, Under);
                var q = Seen(b, Under);
                for (int i = 0; i < p.Length; i++) (same, first, second) = (same + p[i] * q[i], first + p[i] * p[i], second + q[i] * q[i]);
                least = MathF.Min(least, 1f - same / MathF.Sqrt(first * second));
            }
        TestContext.Out?.WriteLine($"CIRRUS the two nearest alike differ by {least:0.00}");
        Assert.That(least, Is.GreaterThan(0.08f));
    }

    [Test]
    public void AFrontsSheetIsAThinVeilWithBrightStrands()
    {
        for (int which = 0; which < CirrusWisps.Sheets; which++)
        {
            var body = new List<float>();
            for (int y = H / 4; y < H / 2; y++) for (int x = W / 6; x < W * 2 / 3; x++) body.Add(slices[CirrusWisps.Bundles * CirrusWisps.Sides + which][y * W + x]);
            body.Sort();
            float middle = body[body.Count / 2], bright = body[(int)(body.Count * 0.98f)];
            TestContext.Out?.WriteLine($"CIRRUS sheet {which}: its veil {middle:0.00}, its strands {bright:0.00}");
            Assert.That(middle, Is.InRange(0.12f, 0.6f));
            Assert.That(bright, Is.GreaterThan(middle * 1.35f));
        }
    }

    [Test]
    public void DrawingThemAllIsQuick()
    {
        double from = Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;
        CirrusWisps.Texture();
        double spent = Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds - from;
        TestContext.Out?.WriteLine($"CIRRUS {CirrusWisps.Slices} drawings, {texture.Length / 1e6:0.0} MB: {spent:0} ms of the processors' time across {Environment.ProcessorCount} cores");
        Assert.That(texture.Length, Is.EqualTo(CirrusWisps.Slices * W * H));
        Assert.That(spent, Is.LessThan(60000));
    }
}
