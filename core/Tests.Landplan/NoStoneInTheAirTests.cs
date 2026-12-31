using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// No stone in the air (#1660), asked of what is drawn: the Evening Door's file, home on twenty seeds and four made islands on each, in the old blocks and in the layers of their own rock, a stretch 128 m wide round each one's tallest face. No stone of the wall of a cubic metre or more without a hold (RockHold asked of the skin read back as cubes), every fallen one on three places with its middle between them and none a hand deep in another, the ground under every way, camp and tree where it was, and next to nothing in the far shapes that has fallen near by (under one place in 200). One seed plain, all twenty long; and two small made-up headlands on which stones hung in the air before their reasons were mended, in seconds, for a gate.
[Parallelizable(ParallelScope.All)]
public sealed class NoStoneInTheAirTests
{
    const int Crumb = 8;

    static string Assets(string folder)
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", folder);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(folder);
    }

    [Test]
    public void TheEveningDoorStandsAndItsStonesLie()
    {
        var rock = DoorRock.Read(Assets(EveningDoorHanded.FolderName));
        var fell = DoorStanding.Fallen(rock, 0);
        var said = DoorStanding.Lying(rock, EveningDoorHanded.Read(Assets(EveningDoorHanded.FolderName), rock));
        TestContext.Out.WriteLine($"{fell.Count} pieces of {fell.Sum(f => f.cubes)} m3 without a hold, the largest {fell.Select(f => f.cubes).DefaultIfEmpty(0).Max()} m3; {said}");
        Assert.That(fell.Where(f => f.cubes >= DoorStanding.Crumb), Is.Empty);
        Assert.That(said.stones, Is.GreaterThan(16000), "broken, not combed");
        Assert.That(said.faults, Is.Empty);
    }

    [TestCase("sandstone", 2)]
    [TestCase("granite", 2)]
    public void NothingHangsOnASmallHeadland(string rock, int seed)
    {
        var s = new IsleStanding(CliffHeadland.Made(rock, seed: seed), Vector3.zero, 72f);
        TestContext.Out.WriteLine(s.Said);
        Assert.That(s.fell.Concat(s.seen).Where(f => f.cubes >= Crumb).Select(f => $"{f.cubes * 0.125f:0.0} m3 at {f.at}"), Is.Empty);
    }

    [Test]
    public void NothingIsSeatedOnAFinOfRock()
    {
        var of = CliffHeadland.Made("sandstone", seed: 2);
        var rock = new IslandCliffs(of);
        int fins = 0;
        for (int k = 0; k < 280 * 280; k++)
        {
            float x = (k % 280 - 140) * 0.5f, z = (k / 280 - 140) * 0.5f;
            if (!of.InHole(x, z) || !of.Slender(x, z)) continue;
            fins++;
            var at = new Vector3(x, of.Drawn(x, z), z);
            Assert.That(of.Changed(x, z) && !rock.Seated(ref at), $"seated on a fin at {at}");
        }
        TestContext.Out.WriteLine($"{fins} places on fins");
        Assert.That(fins, Is.GreaterThan(0));
    }

    [Test]
    public void LaidStoneEndsWhereALaidPlaceMeetsAnUnlaidOne()
    {
        const float no = BrokenCliffs.NoHeap;
        Assert.That(BrokenCliffs.LaidBetween(5f, 6f, 7f, 8f, 0.25f, 0.5f), Is.EqualTo(6.25f).Within(1e-4f));
        Assert.That(BrokenCliffs.LaidBetween(no, 6f, 7f, 8f, 0.5f, 0.5f), Is.EqualTo(no), "no blade along the line across");
        Assert.That(BrokenCliffs.LaidBetween(5f, no, 7f, 8f, 0f, 0.5f), Is.EqualTo(no), "none along an edge");
        Assert.That(BrokenCliffs.LaidBetween(5f, no, no, no, 0f, 0f), Is.EqualTo(no), "and no needle on a corner");
    }

    static readonly string[] rocks = { "basalt", "sandstone", "granite", "chalk", WallSets.Columns };

    static IEnumerable<string> Isles(int from, int to)
    {
        for (int seed = from; seed <= to; seed++)
        {
            yield return $"{seed}:home";
            for (int k = 0; k < 4; k++) yield return $"{seed}:{k}";
        }
    }

    static IEnumerable<string> First() => Isles(1, 1);

    static IEnumerable<string> TheOthers() => Isles(2, 20);

    static readonly object choosing = new();

    static BrokenCliffsIsle Isle(string which)
    {
        int seed = int.Parse(which.Split(':')[0]);
        if (which.EndsWith("home")) return new BrokenCliffsIsle(which);
        string wanted = rocks[(seed + int.Parse(which.Split(':')[1])) % rocks.Length];
        PlacedIsland placed;
        lock (choosing) placed = IslandLayout.All(seed, new IslandWorld().HandMade(seed)).Where(p => CliffsKept.RockOf(p.recipe.biome.id) == wanted).OrderByDescending(p => p.recipe.peak).First();
        return new BrokenCliffsIsle($"{seed}:{placed.key}");
    }

    [TestCaseSource(nameof(First))]
    public void AnIslandStandsAndItsStonesLie(string which) => Asked(which, false);

    [TestCaseSource(nameof(First))]
    public void AnIslandInItsLayersStandsAndItsStonesLie(string which) => Asked(which, true);

    [Category("Long"), TestCaseSource(nameof(TheOthers))]
    public void EverySeedsIslandStandsAndItsStonesLie(string which) => Asked(which, false);

    [Category("Long"), TestCaseSource(nameof(TheOthers))]
    public void EverySeedsIslandInItsLayersStandsAndItsStonesLie(string which) => Asked(which, true);

    [TestCase("5:535756800")]
    public void TheFallsRockOnAnotherCliffStandsAndItsStonesLie(string which) => Asked(which, true, LayerPage.FallenSandstone);

    static void Asked(string which, bool inLayers, LayerPage fallen = null)
    {
        var isle = fallen != null ? new BrokenCliffsIsle(which) : Isle(which);
        var page = fallen != null ? fallen : !inLayers ? null : isle.shape == null ? null : CliffsKept.PageOf(isle.biome.id);
        if (inLayers && page == null) Assert.Ignore($"{isle.name} has no layers of its own");
        var of = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(Assets(WallSets.FolderName), isle.Rock), isle.kept, default, page, inLayers && isle.biome.wetness > CliffsKept.WetFrom);
        if (!of.Any) Assert.Ignore($"{isle.name} has no cliff");
        var foot = CliffFaces.Tallest(isle, of).foot;
        var s = new IsleStanding(of, foot, 64f);
        var big = s.fell.Concat(s.seen).Where(f => f.cubes >= Crumb).ToList();
        int moved = 0, asked = 0, trees = 0, gone = 0, hung = 0;
        var seen = new BrokenCliffs.Seen();
        foreach (var k in isle.kept)
        {
            if (!of.InHole(k.x, k.z) || k.fades < 1f && of.Fell(k.x, k.z)) continue;
            asked++;
            if (k.fades < 1f)
            {
                var now = CliffTrees.Now(of, new Vector3(k.x, of.Drawn(k.x, k.z), k.z), seen, out var at, out _);
                trees++;
                if (now == TreeNow.Gone) gone++;
                else if (of.InHole(at.x, at.z) && of.Hold(0.5f).Gone(Mathf.RoundToInt(at.x * 2f), Mathf.RoundToInt(at.y * 2f) - 1, Mathf.RoundToInt(at.z * 2f), seen)) hung++;
            }
            else if (Mathf.Abs(of.Top(k.x, k.z, seen) - of.Drawn(k.x, k.z)) > 0.3f) moved++;
        }
        var (far, all) = FarOnly(of, foot);
        TestContext.Out.WriteLine($"{isle.name} {isle.Rock}: {s.Said}; {moved} of {asked - trees} kept places moved; of {trees} trees on broken ground {gone} are gone and {hung} hang; {far} of {all} places of the 4 and 2 m rock have fallen near by");
        Assert.Multiple(() =>
        {
            Assert.That(big.Select(f => $"{f.cubes * 0.125f:0.0} m3 at {f.at}"), Is.Empty);
            Assert.That(s.lie.faults.Select(f => $"{f.what} {f.round:0.0} m at {f.at}"), Is.Empty);
            Assert.That(moved, Is.Zero);
            Assert.That(hung, Is.LessThanOrEqualTo(trees / 200));
            Assert.That(far, Is.LessThan(1 + all / 200));
        });
    }

    static (int far, int all) FarOnly(BrokenCliffs of, Vector3 middle)
    {
        int far = 0, all = 0;
        var near = of.Hold(0.5f);
        foreach (float cell in new[] { 4f, 2f })
        {
            var hold = of.Hold(cell);
            int by = Mathf.RoundToInt(cell / 0.5f), reach = Mathf.RoundToInt(64f / cell), x0 = Mathf.RoundToInt(middle.x / cell), z0 = Mathf.RoundToInt(middle.z / cell), one = Mathf.RoundToInt(cell * BrokenCliffs.Unit);
            Seen(cell, out var broad, out var fine);
            for (int z = z0 - reach; z <= z0 + reach; z++)
                for (int x = x0 - reach; x <= x0 + reach; x++)
                    for (int y = 0; y < 100f / cell; y++)
                    {
                        if (!hold.Stands(x, y, z, broad)) continue;
                        all++;
                        if (near.Gone(x * by, y * by, z * by, fine)) far++;
                    }
        }
        return (far, all);

        static void Seen(float cell, out BrokenCliffs.Seen broad, out BrokenCliffs.Seen fine) => (broad, fine) = (new BrokenCliffs.Seen(cell >= 2f), new BrokenCliffs.Seen());
    }
}
