using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;

// The picture of the sand one lands on (LandingSand, brief 635): the ripples fork and end and are no even stripes, nothing in it leans one way, it repeats without a seam, it is the same each time, and the shader reads it at the sizes it was drawn for.
public class LandingSandTests
{
    const int Side = LandingSand.Side;
    static byte[][] levels;

    static string Folder()
    {
        string folder = AppContext.BaseDirectory;
        while (!Directory.Exists(Path.Combine(folder, "unity/Assets"))) folder = Path.GetDirectoryName(folder);
        return folder;
    }

    static byte[][] Levels() => levels ??= LandingSand.Levels();

    static int At(int picture, int i, int j, int channel) => Levels()[0][((picture * Side + (j & (Side - 1))) * Side + (i & (Side - 1))) * LandingSand.Channels + channel];

    static int[] CrestsDown(int column)
    {
        var across = Enumerable.Range(0, Side).Select(j => Enumerable.Range(-3, 7).Sum(o => At(LandingSand.Ripples, column, j + o, 2)) / 7).ToArray();
        double mean = across.Average();
        return Enumerable.Range(0, Side).Where(j => across[j] <= mean && across[(j + 1) & (Side - 1)] > mean).ToArray();
    }

    [Test]
    public void RipplesForkAndEnd()
    {
        var crests = Enumerable.Range(0, 32).Select(c => CrestsDown(c * 32).Length).ToArray();
        Assert.That(crests.Average(), Is.InRange(24.0, 48.0));
        int changes = Enumerable.Range(0, crests.Length).Count(c => crests[c] != crests[(c + 1) % crests.Length]);
        Assert.That(changes, Is.GreaterThan(10), "crests from edge to edge, as many everywhere: " + string.Join(" ", crests));
    }

    [Test]
    public void RipplesAreNotEvenlyFarApart()
    {
        var gaps = Enumerable.Range(0, 16).SelectMany(c =>
        {
            var at = CrestsDown(c * 64);
            return at.Zip(at.Skip(1), (a, b) => (double)(b - a));
        }).ToArray();
        double mean = gaps.Average(), spread = Math.Sqrt(gaps.Average(g => (g - mean) * (g - mean))) / mean;
        Assert.That(spread, Is.InRange(0.1, 0.5));
    }

    [Test]
    public void NothingLeansOneWay()
    {
        for (int picture = 0; picture < LandingSand.Pictures; picture++)
            for (int channel = 0; channel < 2; channel++)
                Assert.That(Enumerable.Range(0, Side * Side / 7).Average(k => At(picture, k * 7 % Side, k * 7 / Side, channel)), Is.EqualTo(128).Within(0.8), $"picture {picture}, channel {channel}");
    }

    [Test]
    public void ItRepeatsWithoutASeam()
    {
        for (int picture = 0; picture < LandingSand.Pictures; picture++)
        {
            double Step(int i) => Enumerable.Range(0, Side).Average(j => Math.Abs(At(picture, i, j, 2) - At(picture, i + 1, j, 2)));
            double Up(int j) => Enumerable.Range(0, Side).Average(i => Math.Abs(At(picture, i, j, 2) - At(picture, i, j + 1, 2)));
            double inside = Enumerable.Range(0, 64).Max(k => Step(k * 15 + 7)), below = Enumerable.Range(0, 64).Max(k => Up(k * 15 + 7));
            Assert.That(Step(Side - 1), Is.LessThan(inside * 1.3 + 0.5), $"picture {picture}, side by side");
            Assert.That(Up(Side - 1), Is.LessThan(below * 1.3 + 0.5), $"picture {picture}, over one another");
        }
    }

    [Test]
    public void ItIsTheSameEachTimeAndHasEverySize()
    {
        Assert.That(LandingSand.Pixels(), Is.EqualTo(Levels()[0]));
        Assert.That(Levels().Select(l => l.Length), Is.EqualTo(Enumerable.Range(0, LandingSand.Sizes).Select(s => LandingSand.Pictures * LandingSand.Channels * (Side >> s) * (Side >> s))));
        Assert.That(Side >> (LandingSand.Sizes - 1), Is.EqualTo(1));
    }

    [Test]
    public void TheShaderReadsItAtItsOwnSizes()
    {
        string shader = File.ReadAllText(Path.Combine(Folder(), "unity/Assets/Boat/Scripts/Land/Shaders/BeachSand.hlsl"));
        float Said(string name) => float.Parse(Regex.Match(shader, $@"\b{name} = ([\d.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        foreach (var (name, picture) in new[] { ("Ripples", LandingSand.Ripples), ("Dry", LandingSand.Dry), ("Strand", LandingSand.Strand), ("Runnels", LandingSand.Runnels), ("Life", LandingSand.Life), ("Shingle", LandingSand.Shingle) })
        {
            Assert.That(Said("Laid" + name), Is.EqualTo((float)picture), name);
            Assert.That(Said(name + "Across"), Is.EqualTo(LandingSand.Across[picture]), name);
        }
        Assert.That(Said("LaidLeanMost"), Is.EqualTo(LandingSand.LeanMost));
    }

    static string Beach() => File.ReadAllText(Path.Combine(Folder(), "unity/Assets/Boat/Scripts/Land/Shaders/BeachSand.hlsl"));

    static float Number(string pattern) => float.Parse(Regex.Match(Beach(), pattern).Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);

    [Test]
    public void TheGrainGoesOverIntoThePlainColour()
    {
        double Mean(int channel) => Enumerable.Range(0, Side * Side / 7).Average(k => At(LandingSand.Shingle, k * 7 % Side, k * 7 / Side, channel)) / 255.0;
        Assert.That(Number(@"small\.z - ([\d.]+)"), Is.EqualTo(Mean(2)).Within(0.03));
        Assert.That(Number(@"small\.w - ([\d.]+)"), Is.EqualTo(Mean(3)).Within(0.03));
    }

    [Test]
    public void TheGrainsAreOfUnlikeSizeAndLieOnNoSharedGrid()
    {
        double times = Number(@"GrainRareAcross = ([\d.]+)") / Number(@"GrainAcross = ([\d.]+)");
        Assert.That(times, Is.GreaterThan(1.5));
        Assert.That(Math.Abs(times - Math.Round(times)), Is.GreaterThan(0.05));
        string land = File.ReadAllText(Path.Combine(Folder(), "unity/Assets/Boat/Scripts/Land/Shaders/Land.shader"));
        Assert.That(land, Does.Not.Contain("SandGrain("));
        Assert.That(Regex.Match(Beach(), @"half3 SandGrained\([^}]*?\n}", RegexOptions.Singleline).Value, Does.Not.Contain("floor(").And.Not.Contain("Hash("));
    }
}
