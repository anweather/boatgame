using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using NUnit.Framework;

// The threads the combed cirrus is made of (experiment #1491, drawn anew in #1518, CirrusWisps): the same every time; the tile meets itself with no seam; every thread is combed by the one bend and gets lost where it ends; a tuft is no brighter than what trails from it and nowhere solid; there is blue between the strands. And a sky whose weather brings no cirrus draws none.
public class CirrusWispsTests
{
    const int W = CirrusWisps.Wide, H = CirrusWisps.High;
    static readonly byte[] texture = CirrusWisps.Texture();
    static readonly float[] strands = Channel(0), veil = Channel(1);

    static float[] Channel(int c) => Enumerable.Range(0, W * H).Select(i => texture[i * CirrusWisps.Channels + c] / 255f).ToArray();

    static string Shader([CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sky/Shaders/CombedCirrus.hlsl"));

    static float Across(float[] a, int column, int next)
    {
        float sum = 0f;
        for (int y = 0; y < H; y++) sum += MathF.Abs(a[y * W + column] - a[y * W + next]);
        return sum / H;
    }

    static float Down(float[] a, int row, int next)
    {
        float sum = 0f;
        for (int x = 0; x < W; x++) sum += MathF.Abs(a[row * W + x] - a[next * W + x]);
        return sum / W;
    }

    [Test]
    public void TheSameThreadsEveryTime() => Assert.That(CirrusWisps.Texture(), Is.EqualTo(texture));

    [Test]
    public void TheTileMeetsItselfWithNoSeam()
    {
        foreach (var a in new[] { strands, veil })
        {
            float across = Enumerable.Range(0, 32).Average(i => Across(a, i * 60 + 7, i * 60 + 8)), down = Enumerable.Range(0, 32).Average(i => Down(a, i * 30 + 7, i * 30 + 8));
            Assert.That(Across(a, W - 1, 0), Is.LessThan(across * 2f));
            Assert.That(Down(a, H - 1, 0), Is.LessThan(down * 2f));
        }
    }

    [Test]
    public void AThreadBendsOnceAndGetsLost()
    {
        float before = float.MaxValue;
        for (float past = 0f; past < 24000f; past += 500f)
        {
            float slope = (CirrusWisps.Bent(past + 1f) - CirrusWisps.Bent(past)) / 1f;
            Assert.That(slope, Is.GreaterThanOrEqualTo(0f).And.LessThanOrEqualTo(before + 1e-3f));
            before = slope;
        }
        Assert.That(CirrusWisps.Shows(0f), Is.Zero);
        Assert.That(CirrusWisps.Shows(1f), Is.Zero);
        Assert.That(CirrusWisps.Shows(0.95f), Is.LessThan(0.02f));
        Assert.That(CirrusWisps.Shows(0.05f), Is.LessThan(CirrusWisps.Shows(0.3f)), "a tuft is no brighter than its threads");
    }

    [Test]
    public void NothingIsSolidAndThereIsBlueBetweenTheStrands()
    {
        var sorted = strands.OrderBy(v => v).ToArray();
        float clear = sorted.Count(v => v < 0.06f) / (float)sorted.Length, bright = sorted[(int)(sorted.Length * 0.995f)];
        TestContext.Out?.WriteLine($"CIRRUS strands: {clear:P0} of the tile is all but clear, the brightest two hundredth {bright:0.00}");
        Assert.That(clear, Is.GreaterThan(0.12f));
        Assert.That(bright, Is.LessThan(0.92f));
    }

    [Test]
    public void AFairDayHasNone()
    {
        Assert.That(Shader(), Does.Contain("static const float CirrusBare = 0.3, CirrusSpan = 0.55"));
        Assert.That(Shader(), Does.Contain("[branch] if (thick <= StrandsFrom"));
    }

    [Test]
    public void EverySizeInItDividesTheDriftsPeriod()
    {
        foreach (string size in new[] { "ThreadTile", "ThreadOver", "BandSize", "PatchSize", "SwaySize" })
        {
            var two = System.Text.RegularExpressions.Regex.Match(Shader(), size + @" = float2\(([\d.]+), ([\d.]+)\)").Groups;
            foreach (int k in new[] { 1, 2 }) Assert.That(CirrusGrid.Period % float.Parse(two[k].Value, System.Globalization.CultureInfo.InvariantCulture), Is.Zero, size);
        }
        Assert.That(Shader(), Does.Contain($"ThreadTile = float2({CirrusWisps.Long:0}.0, {CirrusWisps.Broad:0}.0)"));
    }
}
