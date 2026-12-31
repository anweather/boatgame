// The great fall's rock on other cliffs (654, FallBeds) held to plain rules: off unless asked, beds of very unlike thickness with one massive in every pack, a block that stands back by whole steps and alike all over, never farther than there is rock, no cliff changed without the switch, and the shader counting by the same numbers.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

[Parallelizable(ParallelScope.All)]
public sealed class FallBedsTests
{
    const int Seed = 77;

    static readonly string scripts = Found("unity/Assets/Boat/Scripts");

    static string Found(string folder)
    {
        for (var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); at != null; at = at.Parent)
            if (Directory.Exists(Path.Combine(at.FullName, folder))) return Path.Combine(at.FullName, folder);
        throw new DirectoryNotFoundException(folder);
    }

    static string Read(string file) => File.ReadAllText(Path.Combine(scripts, file));

    static IEnumerable<LayerPage> Pages() => LayerPage.AsTheFalls;

    static IEnumerable<(float x, float z)> Places()
    {
        for (float x = -300f; x <= 300f; x += 61.7f)
            for (float z = -300f; z <= 300f; z += 57.3f) yield return (x, z);
    }

    [Test]
    public void OffUnlessAskedAndNoIslandHasItWithout()
    {
        Assert.That(FallRockSwitch.OnIn(null), Is.False);
        Assert.That(FallRockSwitch.OnIn(new[] { "game", CliffLayersSwitch.Asked }), Is.False);
        Assert.That(FallRockSwitch.OnIn(new[] { "game", FallRockSwitch.Asked }), Is.True);
        Assert.That(new IslandWorld().FallRock, Is.False);
        foreach (var biome in Biomes.All) Assert.That(CliffsKept.PageHere(biome.id), Is.SameAs(CliffsKept.PageOf(biome.id)), biome.id);
        Assert.That(LayerPage.All.Where(p => p.breaks == LayerBreak.Fallen), Is.Empty);
    }

    [Test]
    public void EveryPackHasItsMassiveBedAndThinOnes()
    {
        int crumbling = 0;
        for (int pack = -4; pack < 40; pack++)
        {
            var beds = new Dictionary<int, FallBed>();
            float from = pack * FallBeds.Pack;
            for (float on = 0.01f; on < FallBeds.Pack; on += 0.02f)
            {
                var bed = FallBeds.At(from + on, Seed);
                Assert.That(bed.up, Is.InRange(-0.001f, bed.tall + 0.001f));
                beds[bed.bed] = bed;
            }
            Assert.That(beds, Has.Count.EqualTo(FallBeds.Many));
            Assert.That(beds.Values.Sum(b => b.tall), Is.EqualTo(FallBeds.Pack).Within(0.01f));
            Assert.That(beds.Values.Count(b => b.kind == FallKind.Massive), Is.EqualTo(1));
            Assert.That(beds.Values.Max(b => b.tall), Is.GreaterThan(4f * beds.Values.Min(b => b.tall)));
            crumbling += beds.Values.Count(b => b.kind == FallKind.Crumbling);
        }
        Assert.That(crumbling, Is.InRange(15, 38));
    }

    [TestCaseSource(nameof(Pages))]
    public void ABlockStandsBackByWholeStepsAndAlikeAllOver(LayerPage page)
    {
        var layers = new StoneLayers(page, Seed, 60f);
        var steps = new Dictionary<(int, int, int), float>();
        int met = 0;
        for (float x = 0f; x < 24f; x += 0.4f)
            for (float z = 0f; z < 24f; z += 0.4f)
                for (float y = 5f; y < 25f; y += 0.8f)
                {
                    layers.FallenAt(x, y, z, out var block);
                    var here = layers.FallenAt(block.x, y, block.z, out var own);
                    float back = layers.FallenBack(here, own, block.x, block.z, false);
                    Assert.That(back, Is.InRange(0f, StoneLayers.Farthest));
                    if (!own.Same(block)) continue;
                    met++;
                    if (steps.TryGetValue((block.i, block.j, block.layer), out float middle)) Assert.That(block.middle, Is.EqualTo(middle).Within(0.002f));
                    steps[(block.i, block.j, block.layer)] = block.middle;
                }
        Assert.That(met, Is.GreaterThan(50000));
        for (float back = 0f; back < 4f; back += 0.13f) Assert.That(Mathf.Abs(FallBeds.Stepped(back) - back), Is.LessThanOrEqualTo(0.5f * FallBeds.Step + 0.001f));
    }

    [TestCaseSource(nameof(Pages))]
    public void TheWallHasWholeStretchesAndBrokenOnes(LayerPage page)
    {
        var layers = new StoneLayers(page, Seed, 60f);
        var backs = new List<float>();
        foreach (var (x, z) in Places())
            for (float y = 3f; y < 60f; y += 1.7f)
            {
                var here = layers.FallenAt(x, y, z, out var block);
                backs.Add(layers.FallenBack(here, block, x, z, false));
            }
        float middle = backs.Average();
        Assert.That(backs.Average(b => (b - middle) * (b - middle)), Is.GreaterThan(0.3f));
        Assert.That(backs.Max(), Is.LessThanOrEqualTo(StoneLayers.Farthest));
        Assert.That(backs.Count(b => b >= StoneLayers.Farthest), Is.LessThan(backs.Count / 50));
    }

    [TestCase("BedSalt")]
    [TestCase("LineSalt")]
    [TestCase("WideSalt")]
    [TestCase("StandSalt")]
    [TestCase("BaySalt")]
    [TestCase("LeanSalt")]
    [TestCase("CalmSalt")]
    [TestCase("Many")]
    [TestCase("Pack")]
    [TestCase("Wave")]
    [TestCase("WaveWide")]
    [TestCase("OwnLines")]
    [TestCase("BayWide")]
    [TestCase("BayFrom")]
    [TestCase("BayBy")]
    [TestCase("CalmWide")]
    [TestCase("CalmTall")]
    [TestCase("CalmFrom")]
    [TestCase("CalmBy")]
    [TestCase("CalmKeeps")]
    [TestCase("CrumblesShare")]
    [TestCase("Leans")]
    [TestCase("MassSalt")]
    [TestCase("MassWide")]
    [TestCase("MassLeanEast")]
    [TestCase("MassLeanNorth")]
    [TestCase("MassBack")]
    [TestCase("Wanders")]
    [TestCase("WandersTall")]
    [TestCase("Step")]
    public void TheShaderCountsByTheSameNumbers(string name)
    {
        static float Of(string file, string what) => float.Parse(Regex.Match(Read(file), $@"[\s,]{what} = (-?[\d.]+)f?[,;]").Groups[1].Value, CultureInfo.InvariantCulture);
        Assert.That(Of("Land/Shaders/RockFallen.hlsl", "Fall" + name), Is.EqualTo(Of("LandPlan/FallBeds.cs", name)));
    }

    [Test]
    public void TheShaderHasTheSameBeds()
    {
        static string[] Of(string file, string what) => Regex.Matches(Regex.Match(Read(file), what + @"[^{]*\{([^}]*)\}").Groups[1].Value, @"[\d.]+").Select(m => m.Value).ToArray();
        var plain = Of("LandPlan/FallBeds.cs", "talls =");
        Assert.That(plain, Has.Length.EqualTo(FallBeds.Many));
        Assert.That(Of("Land/Shaders/RockFallen.hlsl", @"FallTalls\[8\] ="), Is.EqualTo(plain));
    }
}
