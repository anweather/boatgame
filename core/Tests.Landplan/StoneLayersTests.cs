// Cliffs built in the layers of their own rock (#1660, StoneLayers) held to plain rules: layers whole and in order, as thick as their page says, a column or a block the same from any place in it, a front never eaten back farther than there is rock, the shader counting by the same sums, the page off unless asked; and of real islands, one a kind: no way into the rock, none of it hanging, kept ground where it was, and the same to the bit in any order.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

[Parallelizable(ParallelScope.All)]
public sealed class StoneLayersTests
{
    static IEnumerable<string> Pages() => LayerPage.All.Select(p => p.name);

    static StoneLayers Of(string page) => new(LayerPage.Of(page), 77, 60f, true);

    static IEnumerable<(float x, float z)> Places()
    {
        for (float x = -400f; x <= 400f; x += 90.7f)
            for (float z = -400f; z <= 400f; z += 83.3f) yield return (x, z);
    }

    [TestCaseSource(nameof(Pages))]
    public void EveryLayerIsWholeAndItsPartsLieInOrder(string page)
    {
        var layers = Of(page);
        var thick = new HashSet<float>();
        foreach (var (x, z) in Places())
        {
            var was = layers.At(x, -10f, z);
            for (float y = -9.9f; y < Mathf.Max(120f, 6f * layers.thick); y += 0.1f)
            {
                var here = layers.At(x, y, z);
                Assert.That(here.layer, Is.InRange(was.layer, was.layer + (layers.page.flows == null ? 1 : 3)));
                if (here.layer == was.layer) Assert.That(here.Part, Is.GreaterThanOrEqualTo(was.Part));
                Assert.That(here.up, Is.InRange(-0.001f, here.thick + 0.001f));
                thick.Add(here.thick);
                was = here;
            }
        }
        float least = thick.Min(), most = thick.Max(), usual = layers.thick;
        TestContext.Out.WriteLine($"{page}: {least:0.0} to {most:0.0} m thick, {usual:0.0} as the page has it");
        if (layers.page.flows == null) Assert.That(least, Is.GreaterThan(0.02f * usual));
        Assert.That(most, Is.LessThan((layers.page.flows == null ? 2f : 4f) * usual));
        Assert.That(most, Is.GreaterThan(1.3f * least));
    }

    [TestCaseSource(nameof(Pages))]
    public void AJointsStoneIsTheSameFromAnyPlaceInIt(string page)
    {
        var layers = Of(page);
        var here = layers.At(0f, 20f, 0f);
        int same = 0;
        foreach (var (x, z) in Places())
        {
            var mine = layers.JointAt(here, x, z);
            float off = Mathf.Sqrt((mine.x - x) * (mine.x - x) + (mine.z - z) * (mine.z - z));
            Assert.That(off, Is.LessThan(2f * layers.page.wide));
            if (layers.JointAt(here, 0.5f * (x + mine.x), 0.5f * (z + mine.z)).Same(mine)) same++;
        }
        Assert.That(same, Is.EqualTo(Places().Count()));
    }

    [TestCaseSource(nameof(Pages))]
    public void NoFrontStandsFartherBackThanThereIsRock(string page)
    {
        var layers = Of(page);
        foreach (var (x, z) in Places())
            for (float y = 0f; y < 90f; y += 0.7f)
            {
                var here = layers.At(x, y, z);
                Assert.That(layers.StandsBack(here, here.Part == LayerPart.Stone ? layers.JointAt(here, x, z) : default, x, y, z, 0f), Is.InRange(-0.6f, BrokenCliffs.CutsTo + BrokenCliffs.Gully));
            }
    }

    [Test]
    public void ASandstoneJointRunsStraightDownThroughEveryBed()
    {
        var layers = Of("sandstone ledges");
        var beds = new HashSet<int>();
        int clefts = 0;
        foreach (var (x, z) in Places())
        {
            var foot = layers.JointAt(layers.At(x, 0f, z), x, z);
            if (foot.Cleft) clefts++;
            for (float y = 0f; y < 90f; y += 0.9f)
            {
                var here = layers.At(x, y, z);
                beds.Add(here.layer);
                Assert.That(layers.JointAt(here, x, z).Same(foot), Is.True);
            }
        }
        Assert.That(beds, Has.Count.GreaterThan(15));
        Assert.That(clefts, Is.InRange(Places().Count() / 50, Places().Count() / 2));
    }

    [Test]
    public void ASoftSandstoneBedIsSeldomAndRunsOnForHundredsOfMetres()
    {
        var layers = Of("sandstone ledges");
        var soft = new Dictionary<int, bool>();
        foreach (var (x, z) in Places())
            for (float y = 0f; y < 120f; y += 0.5f)
            {
                var here = layers.At(x, y, z);
                bool notched = here.soft > 0f;
                Assert.That(soft.TryGetValue(here.layer, out bool known) ? known : soft[here.layer] = notched, Is.EqualTo(notched));
            }
        Assert.That(soft.Values.Count(s => s), Is.InRange(1, soft.Count / 2));
    }

    [Test]
    public void OnlyAFreshFallOfChalkMilksTheSeaAndOnlyNearby()
    {
        var chalk = Isle(Downs).of.scars.all.First(s => s.foot.y < MilkyFall.FootMost);
        Assert.That(MilkyFall.Of(chalk, Vector3.zero, chalk.foot).w, Is.EqualTo(MilkyFall.Thick));
        Assert.That(MilkyFall.Of(chalk, Vector3.zero, chalk.foot + Vector3.right * 2000f).w, Is.Zero);
        foreach (var s in Isle(Birds).of.scars.all.Concat(Isle(Cone).of.scars.all)) Assert.That(MilkyFall.Of(s, Vector3.zero, s.foot).w, Is.Zero);
    }

    [TestCase(Downs, CliffKey.Near)]
    [TestCase(Birds, CliffKey.Near)]
    [TestCase(Pines, CliffKey.Near)]
    [TestCase(Pipes, CliffKey.Near)]
    [TestCase(Downs, CliffKey.Feet)]
    [TestCase(Birds, CliffKey.Feet)]
    [TestCase(Downs, CliffKey.Coarsest)]
    [TestCase(Birds, CliffKey.Coarsest)]
    public void NoTurfHangsDownTheFace(string which, int level)
    {
        var (isle, of) = Isle(which);
        var foot = CliffFaces.Tallest(isle, of).foot;
        float cell = CliffKey.CellOf(level), size = BrokenSkin.Size(cell);
        int turf = 0, hangs = 0;
        foreach (var c in BrokenSkin.Chunks(of, cell).Where(c => Mathf.Abs((c.x + 0.5f) * size - foot.x) < 90f && Mathf.Abs((c.z + 0.5f) * size - foot.z) < 90f))
        {
            var part = CliffPiece.Made(of, new CliffOpen(of), new CliffKey(level, c.x, c.y, c.z)).ground;
            for (int k = 0; k < part.curtain; k++)
            {
                var p = part.corners[part.tris[k]].at;
                turf++;
                if (p.y < of.Drawn(p.x, p.z) - 0.3f - 0.2f * cell) hangs++;
            }
        }
        TestContext.Out.WriteLine($"{isle.name} at {cell} m: {hangs} of {turf} corners of turf hang");
        Assert.That(turf, Is.GreaterThan(100));
        Assert.That(hangs, Is.Zero);
    }

    [TestCase(CliffKey.Near)]
    [TestCase(CliffKey.Coarsest)]
    public void TheGeodesBrowIsItsBareCrust(int level)
    {
        var (isle, of) = Isle(Geode);
        var foot = CliffFaces.Tallest(isle, of).foot;
        float cell = CliffKey.CellOf(level), size = BrokenSkin.Size(cell);
        int bare = 0, violet = 0;
        foreach (var c in BrokenSkin.Chunks(of, cell).Where(c => Mathf.Abs((c.x + 0.5f) * size - foot.x) < 90f && Mathf.Abs((c.z + 0.5f) * size - foot.z) < 90f))
        {
            var piece = CliffPiece.Made(of, new CliffOpen(of), new CliffKey(level, c.x, c.y, c.z));
            foreach (var part in new[] { piece.rock, piece.ground })
                for (int k = 0; k < part.curtain; k += 3)
                {
                    var p = (part.corners[part.tris[k]].at + part.corners[part.tris[k + 1]].at + part.corners[part.tris[k + 2]].at) / 3f;
                    if (!of.OnTheBrow(p.x, p.z) || p.y < of.Drawn(p.x, p.z) - 0.3f) continue;
                    if (part == piece.rock) bare++;
                    else violet++;
                }
        }
        TestContext.Out.WriteLine($"{isle.name} at {cell} m: {bare} faces of bare crust on the brow, {violet} of the island's own ground");
        Assert.That(bare, Is.GreaterThan(20));
        Assert.That(violet, Is.Zero);
    }

    [Test]
    public void WhatGrowsOnAGeodeIsAsDullAsItsCrustAndOtherRocksKeepTheIslandsTurf()
    {
        Color violet = new(0.7f, 0.52f, 0.86f), wall = new(0.56f, 0.36f, 0.74f);
        var geode = CliffLook.Of(LayerPage.GeodeCrust, wall, violet);
        Assert.That(geode.turf.z, Is.LessThan(geode.turf.x));
        Assert.That(geode.turf.x + geode.turf.y + geode.turf.z, Is.LessThan(1.3f * (geode.old.x + geode.old.y + geode.old.z)));
        foreach (var page in LayerPage.All.Where(p => !p.GrowsItsOwn)) Assert.That(CliffLook.Of(page, wall, new Color(0.4f, 0.5f, 0.2f)).turf, Is.EqualTo(new CliffLook(wall, new Color(0.4f, 0.5f, 0.2f)).turf), page.name);
    }

    static string Read(string file)
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", file);
            if (File.Exists(at)) return File.ReadAllText(at);
        }
        throw new FileNotFoundException(file);
    }

    static string Named(string text, string name) => Regex.Match(text, @"\b" + name + @" = (-?[\d.]+)") is { Success: true } m ? m.Groups[1].Value.TrimEnd('.') : throw new InvalidOperationException(name);

    [TestCase("RowApart")]
    [TestCase("Strays")]
    [TestCase("LineStrays")]
    [TestCase("SwellWide")]
    [TestCase("East")]
    [TestCase("North")]
    [TestCase("BlockLong")]
    [TestCase("SoftMost")]
    [TestCase("TopShare")]
    [TestCase("GullyApart")]
    [TestCase("EdgeSalt")]
    [TestCase("SwellSalt")]
    [TestCase("ColumnSalt")]
    [TestCase("BlockSalt")]
    [TestCase("GullySalt")]
    [TestCase("CleftSalt")]
    [TestCase("SoftSalt")]
    [TestCase("GeoShare")]
    [TestCase("CleftShare")]
    [TestCase("StepSalt")]
    [TestCase("TwiceWide")]
    [TestCase("TwiceHigh")]
    [TestCase("HollowApart")]
    [TestCase("HollowShare")]
    [TestCase("HollowLeast")]
    [TestCase("HollowMost")]
    [TestCase("HollowAbove")]
    [TestCase("HollowSalt")]
    [TestCase("HollowLopsided")]
    [TestCase("HollowLumpy")]
    public void TheShaderCountsByTheSameNumbers(string name)
    {
        float Of(string file, string what) => float.Parse(Named(Read(file), what), CultureInfo.InvariantCulture);
        Assert.That(Of("Land/Shaders/RockLayers.hlsl", "Layer" + name), Is.EqualTo(Of("LandPlan/StoneLayers.cs", name)));
    }

    [TestCase("WanderSalt")]
    [TestCase("FallenSalt")]
    [TestCase("FallenWide")]
    [TestCase("SoftShare")]
    [TestCase("ChunkLeast")]
    [TestCase("ChunkMore")]
    [TestCase("ChunkWide")]
    public void TheShaderCountsUnlikeFlowsByTheSameNumbers(string name)
    {
        float Of(string from, string what) => float.Parse(Named(Read(from), what), CultureInfo.InvariantCulture);
        Assert.That(Of("Land/Shaders/RockFlows.hlsl", "Layer" + name), Is.EqualTo(Of("LandPlan/LayerFlows.cs", name)));
    }

    [Test]
    public void UnlikeFlowsAreAGreatWallAndThinOnesThatPinchOut()
    {
        var layers = Of("unlike flows");
        var flows = layers.page.flows;
        int great = Array.IndexOf(flows.tall, flows.tall.Max()), places = 0, pinched = 0;
        var thickness = new List<float>();
        foreach (var (x, z) in Places())
        {
            places++;
            var met = new Dictionary<int, float>();
            for (float level = flows.from; level < flows.from + flows.whole; level += 0.1f) met[flows.At(level, x, z, out float low, out float high)] = high - low;
            if (met.TryGetValue(great, out float wall)) thickness.Add(wall);
            if (Enumerable.Range(1, LayerFlows.Many - 2).Any(k => !met.ContainsKey(k))) pinched++;
        }
        TestContext.Out.WriteLine($"the great flow {thickness.Min():0} to {thickness.Max():0} m thick, some thin one gone at {pinched} of {places} places");
        Assert.That(thickness, Has.Count.EqualTo(places));
        Assert.That(thickness.Min(), Is.GreaterThan(25f));
        Assert.That(pinched, Is.InRange(places / 8, 3 * places / 4));
    }

    [Test]
    public void OnlyTheValleyIslesRockLiesInUnlikeFlows()
    {
        foreach (string biome in new[] { "jungle", "cone", "moor", "bamboo", "ashgarden", "glowmoss", "palms", "downs", "pines", "organ", "geode", "thorn" }) Assert.That(CliffsKept.PageOf(biome).flows, Is.Null, biome);
    }

    [Test]
    public void TheShaderHashesAsThePlainSumsDo()
    {
        static string[] Sums(string file, string name) => Regex.Matches(Regex.Match(Read(file), @"uint " + name + @"\(int i, int j, int k\)(.*?)\n    ?\}|uint " + name + @"\(int i, int j, int k\)(.*?)\n\}", RegexOptions.Singleline).Value, @"0x[0-9A-F]+|>> \d+").Select(m => m.Value).Take(9).ToArray();
        var plain = Sums("LandPlan/StoneLayers.cs", "Hash");
        Assert.That(plain, Has.Length.EqualTo(9));
        Assert.That(Sums("Land/Shaders/RockLayers.hlsl", "LayerHash"), Is.EqualTo(plain));
    }

    [Test]
    public void OffUnlessAsked()
    {
        Assert.That(CliffLayersSwitch.OnIn(null), Is.False);
        Assert.That(CliffLayersSwitch.OnIn(new[] { "game", BrokenCliffsSwitch.Asked }), Is.False);
        Assert.That(CliffLayersSwitch.OnIn(new[] { "game", CliffLayersSwitch.Asked }), Is.True);
    }

    const string Cone = "8:536674308", Downs = "1:536674352", Birds = "5:537067520", Pines = "9:536674320", Pipes = "4:537722960", Geode = "1:539426880";

    static readonly Dictionary<string, (BrokenCliffsIsle isle, BrokenCliffs of)> made = new();

    static (BrokenCliffsIsle isle, BrokenCliffs of) Isle(string which)
    {
        lock (made)
        {
            if (made.TryGetValue(which, out var known)) return known;
            var isle = new BrokenCliffsIsle(which);
            return made[which] = (isle, Laid(isle));
        }
    }

    static BrokenCliffs Laid(BrokenCliffsIsle isle) => new(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(CliffHeadland.Folder, isle.Rock), isle.kept, WorldSites.WeatherFrom(isle.seed), CliffsKept.PageOf(isle.biome.id), isle.biome.wetness > CliffsKept.WetFrom);

    [TestCase(Cone)]
    [TestCase(Downs)]
    [TestCase(Birds)]
    [TestCase(Pines)]
    [TestCase(Pipes)]
    [TestCase(Geode)]
    [TestCase("1:539164736")]
    [TestCase("1:539426832")]
    [TestCase("5:536281168")]
    public void NothingHangsAndKeptGroundIsWhereItWas(string which)
    {
        var (isle, of) = Isle(which);
        var s = new IsleStanding(of, CliffFaces.Tallest(isle, of).foot, 64f);
        var seen = new BrokenCliffs.Seen();
        int asked = 0, moved = 0;
        foreach (var k in isle.kept)
        {
            if (!of.InHole(k.x, k.z) || k.fades < 1f) continue;
            asked++;
            if (Mathf.Abs(of.Top(k.x, k.z, seen) - of.Drawn(k.x, k.z)) > 0.3f) moved++;
        }
        TestContext.Out.WriteLine($"{isle.name}: {s.Said}; {moved} of {asked} kept places moved");
        Assert.Multiple(() =>
        {
            Assert.That(s.fell.Concat(s.seen).Where(f => f.cubes >= 8).Select(f => $"{f.cubes * 0.125f:0.0} m3 at {f.at}"), Is.Empty);
            Assert.That(s.lie.faults.Select(f => $"{f.what} {f.round:0.0} m at {f.at}"), Is.Empty);
            Assert.That(moved, Is.Zero);
        });
    }

    [TestCase(Cone)]
    [TestCase(Downs)]
    [TestCase(Birds)]
    [TestCase(Pines)]
    [TestCase(Pipes)]
    [TestCase(Geode)]
    public void TheSameToTheBitInAnyOrder(string which)
    {
        var (isle, of) = Isle(which);
        var foot = CliffFaces.Tallest(isle, of).foot;
        var chunks = BrokenSkin.Chunks(of, 1f).Where(c => Mathf.Abs((c.x + 0.5f) * 32f - foot.x) < 60f && Mathf.Abs((c.z + 0.5f) * 32f - foot.z) < 60f).ToArray();
        long[] Digests(BrokenCliffs cliffs, bool backward)
        {
            var all = new long[chunks.Length];
            for (int k = 0; k < all.Length; k++)
            {
                int c = backward ? all.Length - 1 - k : k;
                all[c] = BrokenSkin.Made(cliffs, 1f, chunks[c].x, chunks[c].y, chunks[c].z).at.Aggregate(17L, (d, p) => unchecked(((d * 31 + Mathf.RoundToInt(p.x * 256f)) * 31 + Mathf.RoundToInt(p.y * 256f)) * 31 + Mathf.RoundToInt(p.z * 256f)));
            }
            return all;
        }
        Assert.That(chunks, Is.Not.Empty);
        Assert.That(Digests(Laid(isle), true), Is.EqualTo(Digests(of, false)));
    }

    [TestCase(Cone)]
    [TestCase(Downs)]
    [TestCase(Birds)]
    [TestCase(Pines)]
    [TestCase(Pipes)]
    [TestCase(Geode)]
    public void TheFaceIsNotBrokenThroughBetweenFineAndFar(string which)
    {
        var (isle, of) = Isle(which);
        var (foot, _, outward, tall) = CliffFaces.Tallest(isle, of);
        var side = new Vector3(-outward.z, 0f, outward.x);
        int missed = 0;
        Vector3 Met(Vector3 from, BrokenCliffs.Seen seen)
        {
            for (float into = -20f; into < 90f; into += 0.25f)
            {
                var p = from - outward * into;
                if (p.y < of.Ground(p.x, p.z) && of.At(p, seen, out _) != RockSide.Air) return p;
            }
            missed++;
            return from - outward * 90f;
        }
        var apart = new List<float>();
        for (int a = -20; a <= 20; a++)
            for (int u = 1; u < 12; u++)
            {
                var from = foot + side * (a * 2.3f) + Vector3.up * (tall * u / 13f);
                apart.Add((Met(from, new BrokenCliffs.Seen()) - Met(from, new BrokenCliffs.Seen(true))).magnitude);
            }
        apart.Sort();
        TestContext.Out.WriteLine($"{isle.name}: the far rock's face lies {apart[apart.Count / 2]:0.00} m from the near one's in the middle, {apart[apart.Count * 19 / 20]:0.0} m at the worst twentieth; {missed} of {2 * apart.Count} lines met none");
        Assert.That(missed, Is.LessThan(apart.Count / 4));
        Assert.That(apart[apart.Count / 2], Is.LessThan(1.1f));
    }
}
