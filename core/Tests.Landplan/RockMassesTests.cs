// The islands' rock without columns (618, -no-columns; RockMasses, SplitRock) held to plain rules: off unless asked, no crack stands upright, masses very unlike in size, the shader counting by the same numbers, nothing hanging, kept ground where it was, the same to the bit in any order, near and far in one place, and no more triangles than the layered rock it gives way to.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

[Parallelizable(ParallelScope.All)]
public sealed class RockMassesTests
{
    static IEnumerable<string> Pages() => LayerPage.InMasses.Select(p => p.name);

    static StoneLayers Of(string page) => new(LayerPage.Of(page), 77, 60f, true);

    static IEnumerable<Vector3> Places()
    {
        for (int k = 0; k < 6000; k++) yield return new Vector3(Seeded.Unit(3, k, 1, 618) * 700f - 350f, Seeded.Unit(3, k, 2, 618) * 90f, Seeded.Unit(3, k, 3, 618) * 700f - 350f);
    }

    [Test]
    public void OffUnlessAsked()
    {
        Assert.That(NoColumnsSwitch.OnIn(null), Is.False);
        Assert.That(NoColumnsSwitch.OnIn(new[] { "game", CliffLayersSwitch.Asked }), Is.False);
        Assert.That(NoColumnsSwitch.OnIn(new[] { "game", NoColumnsSwitch.Asked }), Is.True);
        foreach (var b in Biomes.All) Assert.That(NoColumnsSwitch.PageFor(CliffsKept.PageOf(b.id), 5, new[] { "game", CliffLayersSwitch.Asked }), Is.EqualTo(CliffsKept.PageOf(b.id)), b.id);
    }

    [Test]
    public void OnlyOneIslandOfPipesInTwelveKeepsThemAndOnlyWhenAsked()
    {
        LayerPage For(int seed, params string[] args) => NoColumnsSwitch.PageFor(LayerPage.OrganPipes, seed, args);
        Assert.That(Enumerable.Range(1, 2400).Count(s => For(s, "-no-columns", "somewhere") == LayerPage.LeaningPipes), Is.InRange(140, 260));
        Assert.That(Enumerable.Range(1, 2400).Count(s => For(s, "-no-columns") != LayerPage.DoleriteMasses), Is.Zero);
        Assert.That(NoColumnsSwitch.PageFor(LayerPage.BasaltFlows, 12, new[] { "-no-columns", "somewhere" }), Is.EqualTo(LayerPage.BrokenLava));
    }

    [Test]
    public void EveryRockInColumnsOrUprightJointsGivesWayToMassesOfTheSameRock()
    {
        foreach (var page in Biomes.All.Select(b => CliffsKept.PageOf(b.id)).Where(p => p != null).Distinct())
        {
            Assert.That(page.WithoutColumns.masses, page == LayerPage.ChalkWithFlints ? Is.Null : Is.Not.Null, page.name);
            Assert.That(page.WithoutColumns.rock, Is.EqualTo(page.rock));
        }
    }

    [TestCaseSource(nameof(Pages))]
    public void HardlyACrackStandsUpright(string page)
    {
        var masses = Of(page).masses;
        int upright = 0, steep = 0;
        foreach (var p in Places())
            for (int side = 0; side < 2; side++)
            {
                var way = side == 0 ? new Vector3(1f, 0f, 0f) : new Vector3(0f, 0f, 1f);
                var was = masses.At(p.x, p.y, p.z, new MassesKept());
                for (float along = 0.25f; along < 8f; along += 0.25f)
                {
                    var q = p + way * along;
                    var now = masses.At(q.x, q.y, q.z, new MassesKept());
                    if (now.Same(was))
                    {
                        was = now;
                        continue;
                    }
                    var n = masses.Crack(was, now, way);
                    float aside = side == 0 ? n.x : n.z, leans = Mathf.Atan2(Mathf.Abs(n.y), Mathf.Abs(aside)) * Mathf.Rad2Deg;
                    if (leans < 40f) steep++;
                    if (leans < 5f) upright++;
                    break;
                }
            }
        TestContext.Out.WriteLine($"{page}: {100f * upright / steep:0.0}% of {steep} steep cracks within 5 degrees of plumb");
        Assert.That(steep, Is.GreaterThan(500));
        Assert.That(upright, Is.LessThan(0.13f * steep));
    }

    [TestCaseSource(nameof(Pages))]
    public void MassesAreVeryUnlikeInSize(string page)
    {
        var masses = Of(page).masses;
        var many = new Dictionary<(uint, uint), int>();
        for (float x = 0f; x < 260f; x += 1.3f)
            for (float y = 0f; y < 70f; y += 1.3f)
            {
                var m = masses.At(x, y, 40f, new MassesKept());
                var key = (m.great.own, m.split ? m.lesser.own : 0u);
                many[key] = many.TryGetValue(key, out int n) ? n + 1 : 1;
            }
        var sizes = many.Values.Where(v => v > 2).OrderBy(v => v).ToArray();
        TestContext.Out.WriteLine($"{page}: {sizes.Length} masses on a wall of 260 by 70 m, a tenth under {sizes[sizes.Length / 10] * 1.69f:0} m2, a tenth over {sizes[sizes.Length * 9 / 10] * 1.69f:0}");
        Assert.That(sizes[sizes.Length * 9 / 10], Is.GreaterThan(4 * sizes[sizes.Length / 10]));
    }

    [TestCaseSource(nameof(Pages))]
    public void NoFrontStandsFartherBackThanThereIsRock(string page)
    {
        var masses = Of(page).masses;
        var kept = new MassesKept();
        foreach (var p in Places())
        {
            var at = masses.At(p.x, p.y, p.z, new MassesKept());
            Assert.That(masses.StandsBack(at), Is.InRange(0f, StoneLayers.Farthest));
            Assert.That(masses.Over(at), Is.InRange(0f, 1.6f * Mathf.Max(masses.Great.y, 20f)));
            Assert.That(masses.At(p.x, p.y, p.z, kept).Same(at), Is.True);
            Assert.That(masses.StandsBack(masses.At(p.x, p.y, p.z, kept)), Is.EqualTo(masses.StandsBack(at)));
        }
    }

    [TestCaseSource(nameof(Pages))]
    public void UpAColumnTheMassKeptIsTheMassAskedAnew(string page)
    {
        var masses = Of(page).masses;
        for (int k = 0; k < 300; k++)
            foreach (bool broad in new[] { false, true })
            {
                float x = Seeded.Unit(4, k, 1, 636) * 700f - 350f, z = Seeded.Unit(4, k, 2, 636) * 700f - 350f, by = Seeded.Unit(4, k, 3, 636) < 0.5f ? 0.5f : -0.37f;
                var kept = new MassesKept(broad);
                for (float y = by > 0f ? -4f : 80f; y > -5f && y < 81f; y += by)
                {
                    var once = masses.At(x, y, z, kept);
                    var anew = masses.At(x, y, z, new MassesKept(broad));
                    if (!once.Same(anew) || masses.StandsBack(once) != masses.StandsBack(anew) || masses.Over(once) != masses.Over(anew) || once.great.at != anew.great.at || once.great.edge != anew.great.edge) Assert.Fail($"({x}, {y}, {z})");
                }
            }
    }

    static string Read(string file) => File.ReadAllText(Path.Combine(RepoRoot(), "unity/Assets/Boat/Scripts", file));

    static string RepoRoot()
    {
        string at = TestContext.CurrentContext.TestDirectory;
        while (!Directory.Exists(Path.Combine(at, "unity/Assets"))) at = Path.GetDirectoryName(at);
        return at;
    }

    [TestCase("Strays")]
    [TestCase("StraysUp")]
    [TestCase("GreatSalt")]
    [TestCase("LesserSalt")]
    [TestCase("RowSalt")]
    [TestCase("SplitSalt")]
    public void TheShaderCountsByTheSameNumbers(string name)
    {
        static float Named(string text, string what) => float.Parse(Regex.Match(text, @"\b" + what + @" = (-?\d+\.?\d*)").Groups[1].Value.TrimEnd('.'), CultureInfo.InvariantCulture);
        Assert.That(Named(Read("Land/Shaders/RockMasses.hlsl"), "Mass" + name), Is.EqualTo(Named(Read("LandPlan/RockMasses.cs"), name)));
    }

    const string Cone = "8:536674308", Birds = "5:537067520", Pines = "9:536674320", Pipes = "4:537722960", Geode = "1:539426880";

    static readonly Dictionary<string, Lazy<(BrokenCliffsIsle isle, BrokenCliffs of)>> made = new();

    static (BrokenCliffsIsle isle, BrokenCliffs of) Isle(string which)
    {
        Lazy<(BrokenCliffsIsle, BrokenCliffs)> one;
        lock (made)
            if (!made.TryGetValue(which, out one))
                made[which] = one = new(() =>
                {
                    var isle = new BrokenCliffsIsle(which);
                    return (isle, Laid(isle, true));
                });
        return one.Value;
    }

    static BrokenCliffs Laid(BrokenCliffsIsle isle, bool masses)
    {
        var page = CliffsKept.PageOf(isle.biome.id);
        return new(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(CliffHeadland.Folder, isle.Rock), isle.kept, WorldSites.WeatherFrom(isle.seed), masses ? page.WithoutColumns : page, isle.biome.wetness > CliffsKept.WetFrom);
    }

    [TestCase(Cone)]
    [TestCase(Birds)]
    [TestCase(Pines)]
    [TestCase(Pipes)]
    [TestCase(Geode)]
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

    [TestCase(Birds)]
    [TestCase(Pines)]
    [TestCase(Geode)]
    public void TheGroundBesideAWayStaysWhereOneWalks(string which)
    {
        const float Beside = 0.8f, Sinks = 0.35f;
        var (isle, of) = Isle(which);
        var ways = isle.kept.Where(r => r.fades >= 1f && of.InHole(r.x, r.z)).ToList();
        int asked = 0, sunk = 0;
        var where = new List<string>();
        System.Threading.Tasks.Parallel.ForEach(ways, r =>
        {
            for (int d = 0; d < 4; d++)
            {
                float x = r.x + (d - 1) % 2 * Beside, z = r.z + (d - 2) % 2 * Beside;
                System.Threading.Interlocked.Increment(ref asked);
                if (of.TopAt(x, z) > of.Drawn(x, z) - Sinks) continue;
                System.Threading.Interlocked.Increment(ref sunk);
                lock (where) if (where.Count < 5) where.Add($"({x}, {z}) {of.TopAt(x, z) - of.Drawn(x, z):0.0}");
            }
        });
        TestContext.Out?.WriteLine($"{which}: {asked} places beside ways, {sunk} sunk: {string.Join(" ", where)}");
        Assert.That(asked, Is.GreaterThan(500));
        Assert.That(sunk, Is.LessThan(0.002f * asked));
    }

    [TestCase(Birds)]
    [TestCase(Pines)]
    public void StoneLaidWhereRockHadFallenStays(string which)
    {
        var of = Laid(Isle(which).isle, true);
        of.LookAgain();
        var told = of.Worked();
        var laid = new WedgedStones(told.wedged, told.wedges);
        var heaps = new ChokedPockets(told.pockets, told.stone);
        var hold = of.Hold(1f);
        var seen = new BrokenCliffs.Seen();
        int asked = 0, gone = 0;
        void Ask(int x, int y, int z)
        {
            asked++;
            if ((CliffHold.Column(hold.Rock(x >> 5, y >> 5, z >> 5, seen), (z & 31) * CliffHold.Side + (x & 31)) >> (y & 31) & 1u) == 0u) gone++;
        }
        for (int k = 0; 2 * k < told.wedged.Length; k++)
            for (int y = Mathf.CeilToInt(told.wedges[2 * k]); y < told.wedges[2 * k + 1]; y++)
                if (y < of.Drawn(told.wedged[2 * k], told.wedged[2 * k + 1]) && laid.Holds(told.wedged[2 * k], y, told.wedged[2 * k + 1])) Ask(told.wedged[2 * k], y, told.wedged[2 * k + 1]);
        for (int k = 0; k < told.stone.Length; k++)
        {
            int x = told.pockets[2 * k], z = told.pockets[2 * k + 1];
            if (heaps.At(x, z) > ChokedPockets.None && told.stone[k] < of.Ground(x, z)) Ask(x, Mathf.FloorToInt(told.stone[k] - 0.6f), z);
        }
        TestContext.Out.WriteLine($"{which}: {asked} cubes of laid stone, {gone} gone");
        Assert.That(asked, Is.GreaterThan(100));
        Assert.That(gone, Is.Zero);
    }

    [Test]
    public void TheSandstoneHasCavesAtTheSeaAndTheOthersNone()
    {
        foreach (var page in LayerPage.InMasses)
        {
            var masses = Of(page.name).masses;
            float open = 0f, deepest = 0f;
            foreach (var p in Places())
            {
                float here = masses.CaveOpen(p.x, p.z);
                open += here > 0.3f ? 1f / 6000f : 0f;
                deepest = Mathf.Max(deepest, masses.Cave(here, 0f));
                Assert.That(masses.Cave(here, 20f), Is.Zero);
            }
            Assert.That(open, page.rock == "sandstone" ? Is.InRange(0.1f, 0.5f) : Is.Zero, page.name);
            Assert.That(deepest, page.rock == "sandstone" ? Is.GreaterThan(5f) : Is.Zero, page.name);
        }
    }

    [TestCase(Cone)]
    [TestCase(Birds)]
    [TestCase(Pines)]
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
        Assert.That(Digests(Laid(isle, true), true), Is.EqualTo(Digests(of, false)));
    }

    [TestCase(Cone, true)]
    [TestCase(Birds, true)]
    [TestCase(Pines, true)]
    [TestCase(Pines, false)]
    [TestCase(Geode, true)]
    public void WhetherAPlaceIsRockIsTheSameAskedInShort(string which, bool masses)
    {
        var (isle, of) = Isle(which);
        if (!masses) of = Laid(isle, false);
        var foot = CliffFaces.Tallest(isle, of).foot;
        int rock = 0, air = 0;
        foreach (bool broad in new[] { false, true })
        {
            BrokenCliffs.Seen seen = new(broad), whole = new(broad);
            for (int k = 0; k < 900; k++)
            {
                int x = Mathf.RoundToInt(foot.x) + k % 30 * 2 - 30, z = Mathf.RoundToInt(foot.z) + k / 30 * 2 - 30;
                float ground = of.Ground(x, z), heap = of.Heap(x, z);
                var spares = of.Spare(x, z);
                for (int y = -8; y < Mathf.Max(ground, heap); y++)
                {
                    bool says = of.Rocky(x * BrokenCliffs.Unit, y * BrokenCliffs.Unit, z * BrokenCliffs.Unit, ground, heap, seen);
                    if (says) rock++;
                    else air++;
                    if (says != (of.At(x * BrokenCliffs.Unit, y * BrokenCliffs.Unit, z * BrokenCliffs.Unit, ground, heap, spares, whole, out _) != RockSide.Air)) Assert.Fail($"({x}, {y}, {z})");
                }
            }
        }
        Assert.That(rock, Is.GreaterThan(1000));
        Assert.That(air, Is.GreaterThan(100));
    }

    [TestCase(Birds)]
    [TestCase(Pines)]
    public void WhatFellIsAsAFreshLookFindsItOnceStonesAreLaid(string which)
    {
        const System.Reflection.BindingFlags Own = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        const int Side = CliffHold.Side, Middle = Side / 2, Round = 3;
        var of = Laid(Isle(which).isle, true);
        var chunks = BrokenSkin.Chunks(of, 1f);
        var seen = new BrokenCliffs.Seen();
        var near = of.Hold(1f);
        var on = chunks.Where(c => near.Fell(c.x, c.y, c.z, seen).Any(bits => bits != 0u)).Select(c => (c.x, c.z)).Distinct().Take(3).ToHashSet();
        Assert.That(on, Is.Not.Empty, "nothing fell on this island");
        var by = chunks.Where(c => on.Any(t => Mathf.Abs(t.x - c.x) <= Round && Mathf.Abs(t.z - c.z) <= Round)).ToList();
        foreach (var (x, y, z) in by) near.Fell(x, y, z, seen);
        var stones = new WedgedStones(null);
        foreach (var (x, z) in on)
            for (int k = 0; k < 49; k++)
            {
                int i = x * Side + Middle + k % 7, j = z * Side + Middle + k / 7;
                stones.Wedge(i, j, of.Drawn(i, j) - 9f, of.Drawn(i, j) - 2f);
            }
        typeof(BrokenCliffs).GetField("wedged", Own).SetValue(of, stones);
        typeof(BrokenCliffs).GetMethod("Changed", Own).Invoke(of, new object[] { on });
        CliffHold kept = of.Hold(1f), fresh = new(of, 1f, of.Hold(2f));
        Assert.That(kept, Is.Not.SameAs(near));
        foreach (var (x, y, z) in by)
        {
            Assert.That(kept.Rock(x, y, z, seen), Is.EqualTo(fresh.Rock(x, y, z, seen)), $"rock in {(x, y, z)}");
            Assert.That(kept.Fell(x, y, z, seen), Is.EqualTo(fresh.Fell(x, y, z, seen)), $"fallen in {(x, y, z)}");
        }
    }

    [TestCase(Cone, 1, false)]
    [TestCase(Cone, 2, true)]
    [TestCase(Birds, 1, false)]
    [TestCase(Pines, 1, false)]
    [TestCase(Pipes, 1, false)]
    [TestCase(Pipes, 2, false)]
    [TestCase(Pipes, 4, true)]
    [TestCase(Geode, 1, false)]
    public void AStretchOfAColumnIsRockWhereItsPlacesAre(string which, int halves, bool broad) => StretchesAgree(Isle(which).of, which, halves, broad);

    internal static void StretchesAgree(BrokenCliffs of, string which, int halves, bool broad)
    {
        const int Side = CliffHold.Side;
        int one = halves * BrokenCliffs.Unit / 2, wrong = 0, mixed = 0;
        var fails = new List<string>();
        System.Threading.Tasks.Parallel.ForEach(BrokenSkin.Chunks(of, 1f).Select(c => (c.x, c.z)).Distinct().ToList(), chunk =>
        {
            BrokenCliffs.Seen seen = new(broad), alone = new(broad);
            for (int c = 0; c < 40; c++)
            {
                int gx = Mathf.FloorToInt((chunk.x + (c * 37 % 40) / 40f) * BrokenSkin.Size(1f) * BrokenCliffs.Unit / one), gz = Mathf.FloorToInt((chunk.z + (c * 23 % 40) / 40f) * BrokenSkin.Size(1f) * BrokenCliffs.Unit / one);
                float x = gx * one / (float)BrokenCliffs.Unit, z = gz * one / (float)BrokenCliffs.Unit, ground = of.Ground(x, z), heap = of.Heap(x, z), top = Mathf.Max(ground, heap);
                for (int ty = Mathf.FloorToInt(-20f * BrokenCliffs.Unit / one / Side); ty * Side * one < top * BrokenCliffs.Unit; ty++)
                {
                    uint said = of.RockyUp(gx * one, ty * Side * one, gz * one, one, ground, heap, seen), own = 0u;
                    for (int k = 0; k < Side; k++)
                        if (of.At(gx * one, (ty * Side + k) * one, gz * one, ground, heap, of.Spare(x, z), alone, out _) != RockSide.Air) own |= 1u << k;
                    if (own != 0u && own != uint.MaxValue) System.Threading.Interlocked.Increment(ref mixed);
                    if (said == own) continue;
                    System.Threading.Interlocked.Increment(ref wrong);
                    lock (fails) if (fails.Count < 5) fails.Add($"({x}, {ty * Side * one / (float)BrokenCliffs.Unit}, {z}): {said:x8}, not {own:x8}, ground {ground}, heap {heap}");
                }
            }
        });
        TestContext.Out?.WriteLine($"{which}: {mixed} stretches of rock and air");
        Assert.That(wrong, Is.Zero, string.Join("\n", fails));
        Assert.That(mixed, Is.GreaterThan(300));
    }

    [TestCase(Cone)]
    [TestCase(Birds)]
    [TestCase(Pines)]
    [TestCase(Pipes)]
    [TestCase(Geode)]
    public void TheFarRockLiesWhereTheNearOneDoes(string which)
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
        TestContext.Out.WriteLine($"{isle.name}: {apart[apart.Count / 2]:0.00} m apart in the middle, {apart[apart.Count * 19 / 20]:0.0} m at the worst twentieth; {missed} of {2 * apart.Count} met none");
        Assert.That(missed, Is.LessThan(apart.Count / 4));
        Assert.That(apart[apart.Count / 2], Is.LessThan(1.1f));
    }

    [TestCase(Cone)]
    [TestCase(Birds)]
    [TestCase(Pines)]
    [TestCase(Pipes)]
    [TestCase(Geode)]
    public void NoMoreTrianglesThanTheLayersHad(string which)
    {
        var (isle, of) = Isle(which);
        var before = Laid(isle, false);
        var foot = CliffFaces.Tallest(isle, before).foot;
        long Tris(BrokenCliffs cliffs, int level, float within)
        {
            float cell = CliffKey.CellOf(level), size = BrokenSkin.Size(cell);
            var open = new CliffOpen(cliffs);
            return BrokenSkin.Chunks(cliffs, cell).Where(c => Mathf.Abs((c.x + 0.5f) * size - foot.x) < within && Mathf.Abs((c.z + 0.5f) * size - foot.z) < within).Sum(c => (long)CliffPiece.Made(cliffs, open, new CliffKey(level, c.x, c.y, c.z)).Triangles);
        }
        Assert.Multiple(() =>
        {
            foreach (var (level, within) in new[] { (CliffKey.Finest, 30f), (CliffKey.Near, 70f), (CliffKey.Feet, 140f), (CliffKey.Coarsest, 5000f) })
            {
                long was = Tris(before, level, within), now = Tris(of, level, within);
                TestContext.Out.WriteLine($"{isle.name}, {CliffKey.CellOf(level)} m: {was} triangles in layers, {now} in masses, {100.0 * now / Math.Max(1, was) - 100.0:+0;-0}%");
                if (was > 2000) Assert.That(now, Is.LessThanOrEqualTo(was * 1.02), $"{CliffKey.CellOf(level)} m");
            }
        });
    }

    [Test]
    public void AWayInACliffCityHoldsItsRockSevenMetresDownAndAnyOtherSixteen()
    {
        var way = new KeptHere();
        way.Take(new KeptHere.One { x = 0.5f, smooth = 0.3f, y = 50f, fades = 4f, depth = 20f });
        Assert.That(way.HoldsShallow(48f, 50f, true, out _), Is.GreaterThan(0.3f));
        Assert.That(way.HoldsShallow(40f, 50f, false, out _), Is.GreaterThan(0.3f));
        Assert.That(way.HoldsShallow(40f, 50f, true, out float steadies), Is.Zero, "ribs of the old ground stay standing before the plain wall as a fence of splinters");
        Assert.That(steadies, Is.Zero);
    }
}
