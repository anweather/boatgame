using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using NUnit.Framework;
using UnityEngine;

// The plants inland (B96) as numbers, in the core and the Editor: the seed's and the same every run (D2), none in the water, on the beach or its plants, in the village, on its way to the dock, on the hill path, round the shrine or where a swimmer washes up, and each on its own ground: bushes and screwpines on the grass behind the beach, ferns and thickets in the lush hollows and under the palms, the dry ridges, worn spots and hilltop open. How dense each stands reaches the walking pace (Footing), which since B245 it no longer slows. InlandPlantTests.Table(1) prints the counts by island kind.
public class InlandPlantTests
{
    sealed class Built
    {
        public IslandPlan plan;
        public float[] heights;
        public int n;
        public float step, peak;
        public GroundLayers.Map layers;
        public List<BeachPlants.Piece> beach;
        public List<InlandPlants.Piece> pieces;
        public double ms;
        public float Ground(Vector2 l) => BeachPlants.GroundAt(heights, n, step, plan.half, l);
        public float Upright(Vector2 l) => BeachPlants.NormalAt(heights, n, step, plan.half, l).y;
    }

    static readonly Dictionary<int, List<Built>> built = new();

    System.Action villageBack;

    [OneTimeSetUp]
    public void WithNoVillageFilledIn()
    {
        var (works, ground, fine, drawnFine) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine);
        var (reach, stands, roofs) = (IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, IslandPlan.VillageRoofsOf);
        villageBack = () =>
        {
            (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine) = (works, ground, fine, drawnFine);
            (IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, IslandPlan.VillageRoofsOf) = (reach, stands, roofs);
        };
        (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine) = (null, null, null, null);
        (IslandPlan.VillageReachOf, IslandPlan.VillageStandsOn, IslandPlan.VillageRoofsOf) = (null, null, null);
    }

    [OneTimeTearDown]
    public void TheVillageAsItWas() => villageBack();

    static Built Make(IslandPlan p, int seed)
    {
        var b = new Built { plan = p, heights = BeachPlants.Heights(p, out int n, out float step) };
        b.n = n;
        b.step = step;
        b.peak = InlandPlants.Peak(b.heights);
        b.layers = GroundLayers.Make(b.heights, n, step, p.half, GroundLayers.WeatherFrom(seed), p.seed);
        b.beach = BeachPlants.Build(p, b.heights, n, step, null);
        var clock = Stopwatch.StartNew();
        b.pieces = InlandPlants.Build(p, b.heights, n, step, b.layers, null, b.beach, null);
        b.ms = clock.Elapsed.TotalMilliseconds;
        return b;
    }

    static List<Built> All(int seed)
    {
        lock (built)
        {
            if (built.TryGetValue(seed, out var all)) return all;
            all = new List<Built>();
            foreach (var p in SeededIslands.Plans(seed)) all.Add(Make(p, seed));
            return built[seed] = all;
        }
    }

    static string Name(IslandPlan p, int seed) => p.villageRound > 0f ? "High (home)" : p == IslandPlan.Wreck(seed) ? "Cay (starting island)" : p.kind.ToString();

    [Test]
    public void TheyAreTheSameEveryRun()
    {
        var a = All(1)[0];
        var b = Make(IslandPlan.MakeKeptHome(1), 1);
        Assert.AreEqual(a.pieces.Count, b.pieces.Count);
        for (int k = 0; k < b.pieces.Count; k++)
        {
            Assert.AreEqual(a.pieces[k].kind, b.pieces[k].kind);
            Assert.AreEqual(a.pieces[k].at, b.pieces[k].at);
            Assert.AreEqual(a.pieces[k].size, b.pieces[k].size);
            Assert.AreEqual(a.pieces[k].turn, b.pieces[k].turn);
            Assert.AreEqual(a.pieces[k].dense, b.pieces[k].dense);
            Assert.AreEqual(a.pieces[k].shape, b.pieces[k].shape);
        }
    }

    [Test]
    public void TheHomeIslandHasEveryKind()
    {
        var b = All(1)[0];
        var counts = new int[5];
        foreach (var p in b.pieces) counts[(int)p.kind]++;
        for (int k = 0; k < counts.Length; k++) Assert.Greater(counts[k], 0, ((InlandPlants.Kind)k).ToString());
        foreach (var x in All(1))
        {
            if (x.plan.kind != IslandKind.High) continue;
            int behind = 0, inland = 0;
            foreach (var p in x.pieces)
                if (InlandPlants.BehindTheBeach(p.kind)) behind++; else inland++;
            Assert.Greater(behind, 0, $"{Name(x.plan, 1)} at {x.plan.centre}: behind the beach");
            Assert.Greater(inland, 0, $"{Name(x.plan, 1)} at {x.plan.centre}: inland");
            Assert.Less(x.pieces.Count, InlandPlants.Most, $"{Name(x.plan, 1)} at {x.plan.centre}: short of the most");
        }
    }

    [Test]
    public void NoneInTheWaterOrOnTheBeach()
    {
        foreach (var b in All(1))
            foreach (var p in b.pieces)
            {
                string what = $"{Name(b.plan, 1)}: a {p.kind} at {p.at}";
                foreach (var q in InlandPlants.Footprint(p)) Assert.Greater(b.Ground(q), InlandPlants.Ground, what + " reaches into the water");
                if (!InlandPlants.OnTheCrest(b.plan, p.at.y, LandLook.HighWaterAt(p.Local))) Assert.LessOrEqual(LandLook.SandAt(p.Local, p.at.y, b.Upright(p.Local)), 1f - InlandPlants.BehindGreen + 1e-4f, what + " on the sand");
                foreach (var o in b.beach)
                {
                    if ((o.Local - p.Local).sqrMagnitude > 100f) continue;
                    var points = BeachPlants.Footprint(o);
                    if (o.kind == BeachPlants.Kind.Vine) points.Add(Vector2.Lerp(o.Local, o.Tip, 0.5f));
                    foreach (var q in points) Assert.GreaterOrEqual((q - p.Local).magnitude, p.Reach + InlandPlants.ClearOfBeach - 1e-4f, what + $" on a beach {o.kind} at {o.at}");
                }
            }
    }

    [Test]
    public void EachOnItsGround()
    {
        foreach (var b in All(1))
            foreach (var p in b.pieces)
            {
                var at = p.Local;
                float up = b.Upright(at), water = LandLook.HighWaterAt(at), green = LandLook.GreenAt(at, p.at.y, up);
                var l = b.layers.At(at);
                string what = $"{Name(b.plan, 1)}: a {p.kind} at {p.at}";
                Assert.AreEqual(b.Ground(at), p.at.y, 1e-4f, what + " on the ground");
                Assert.GreaterOrEqual(up, InlandPlants.UprightFrom, what + ": on gentle ground");
                Assert.IsFalse(InlandPlants.IsOpen(b.plan, p.at.y, b.peak, l), what + ": on open ground (a dry ridge, a worn spot or the hilltop)");
                Assert.AreEqual(InlandPlants.DenseOf(p.kind), p.dense, what + ": its density");
                if (InlandPlants.BehindTheBeach(p.kind))
                {
                    if (!InlandPlants.OnTheCrest(b.plan, p.at.y, water)) Assert.GreaterOrEqual(green, InlandPlants.BehindGreen, what + ": on the grass");
                    Assert.Less(p.at.y, water + (p.kind == InlandPlants.Kind.Screwpine ? InlandPlants.ScrewpineRise : InlandPlants.BehindRise), what + ": just behind the beach");
                }
                else
                {
                    Assert.GreaterOrEqual(green, InlandPlants.InlandGreen, what + ": on the grass");
                    Assert.GreaterOrEqual(p.at.y, water + InlandPlants.BehindRise, what + ": inland");
                    if (p.kind == InlandPlants.Kind.Thicket)
                    {
                        Assert.GreaterOrEqual(l.lush, InlandPlants.ThicketLush, what + ": in a deep hollow");
                        Assert.LessOrEqual(l.dry, InlandPlants.ThicketDryAtMost, what + ": not dry");
                    }
                    else Assert.GreaterOrEqual(l.lush, InlandPlants.FernLush, what + ": in a hollow (no palms given)");
                }
            }
    }

    [Test]
    public void TheHilltopIsOpenGrass()
    {
        foreach (var b in All(1))
        {
            if (b.plan.kind != IslandKind.High) continue;
            foreach (var p in b.pieces)
                foreach (var q in InlandPlants.Footprint(p))
                    Assert.LessOrEqual(b.Ground(q), InlandPlants.TopOpen * b.peak, $"{Name(b.plan, 1)}: a {p.kind} at {p.at} on the hilltop");
        }
    }

    [Test, Category("Smoke")]
    public void TheLushHollowsGrowMoreThanTheDryRidges()
    {
        var b = All(1)[0];
        int wet = 0, dry = 0, wetCells = 0, dryCells = 0;
        foreach (var p in b.pieces)
        {
            var l = b.layers.At(p.Local);
            if (l.lush >= 0.5f) wet++;
            if (l.dry >= 0.4f) dry++;
        }
        for (int j = 0; j < b.n; j += 2)
            for (int i = 0; i < b.n; i += 2)
            {
                var at = new Vector2(-b.plan.half + i * b.step, -b.plan.half + j * b.step);
                if (b.heights[j * b.n + i] < 3f) continue;
                var l = b.layers.At(at);
                if (l.lush >= 0.5f) wetCells++;
                if (l.dry >= 0.4f) dryCells++;
            }
        float wetPer = wet / Mathf.Max(1f, wetCells), dryPer = dry / Mathf.Max(1f, dryCells);
        TestContext.Out?.WriteLine($"home: {wet} in {wetCells} lush points, {dry} in {dryCells} dry points");
        Assert.Greater(wetPer, dryPer * 2f);
    }

    [Test]
    public void ClearOfTheVillageTheDocksWayThePathAndTheShrine()
    {
        var b = All(1)[0];
        var home = b.plan;
        Assert.NotNull(home.path);
        foreach (var p in b.pieces)
            foreach (var q in InlandPlants.Footprint(p))
            {
                var at = home.centre + q;
                Assert.Greater((at - home.village).magnitude, home.villageRound * 1.5f, $"a {p.kind} at {p.at} in the village");
                Assert.Greater((at - home.dockFrom).magnitude, 8f, $"a {p.kind} at {p.at} on the dock's foot");
                Assert.Greater(home.path.From(at), HillPath.Worn + 0.5f, $"a {p.kind} at {p.at} on the path");
                Assert.Greater((at - home.path.Top).magnitude, HillPath.Pad * 1.5f, $"a {p.kind} at {p.at} by the shrine");
            }
    }

    [Test]
    public void ClearOfWhereASwimmerWashesUp()
    {
        int checkedPlaces = 0;
        foreach (var b in All(1))
        {
            foreach (var p in b.pieces)
            {
                float low = float.MaxValue, high = float.MinValue;
                foreach (var q in InlandPlants.Footprint(p))
                {
                    low = Mathf.Min(low, b.Ground(q));
                    high = Mathf.Max(high, b.Ground(q));
                }
                Assert.IsFalse(high > BeachPlants.WashUpAt - BeachPlants.WashedUpBelow && low < BeachPlants.WashUpAt + BeachPlants.WashedUpClear, $"{Name(b.plan, 1)}: a {p.kind} at {p.at} across the line a swimmer washes up on");
            }
            var spots = BeachPlants.WashUpSpots(b.plan, b.Ground, 90);
            checkedPlaces += spots.Count;
            foreach (var s in spots)
                foreach (var p in b.pieces)
                    Assert.Greater((s - p.Local).magnitude, p.Reach + 0.4f, $"{Name(b.plan, 1)}: a {p.kind} at {p.at} where a swimmer comes to at {s}");
        }
        Assert.Greater(checkedPlaces, 100);
    }

    [Test]
    public void ClearOfTheRocksFlaxAndPalmsItIsGiven()
    {
        var b = All(1)[0];
        var rounds = new List<InlandPlants.Round>();
        for (int k = 0; k < b.pieces.Count; k += 4) rounds.Add(new InlandPlants.Round { at = b.pieces[k].Local, reach = 1.5f });
        var palms = new List<PalmPlan.Standing>();
        for (int k = 2; k < b.pieces.Count; k += 4) palms.Add(PalmPlan.Stands(1, k % PalmPlan.Shapes, b.pieces[k].Local, k * 37f % 360f, 1f));
        var kept = InlandPlants.Build(b.plan, b.heights, b.n, b.step, b.layers, palms, b.beach, rounds);
        Assert.Greater(kept.Count, 0);
        foreach (var p in kept)
        {
            foreach (var r in rounds) Assert.GreaterOrEqual((p.Local - r.at).magnitude, p.Reach + r.reach + InlandPlants.ClearOfRound - 1e-4f, $"a {p.kind} at {p.at} on a rock at {r.at}");
            foreach (var palm in palms) Assert.GreaterOrEqual((p.Local - palm.foot).magnitude, p.Reach + InlandPlants.ClearOfStem + InlandPlants.ClearOfRound - 1e-4f, $"a {p.kind} at {p.at} on a palm's foot at {palm.foot}");
        }
    }

    [Test]
    public void FernsGrowUnderThePalms()
    {
        var b = All(1)[0];
        var palms = new List<PalmPlan.Standing>();
        int index = 0;
        for (int j = 0; j < b.n && palms.Count < 120; j += 6)
            for (int i = 0; i < b.n && palms.Count < 120; i += 6, index++)
            {
                var at = new Vector2(-b.plan.half + i * b.step, -b.plan.half + j * b.step);
                float h = b.heights[j * b.n + i], water = LandLook.HighWaterAt(at);
                var l = b.layers.At(at);
                if (h < water + InlandPlants.BehindRise + 1f || l.lush >= InlandPlants.FernLush || InlandPlants.IsOpen(b.plan, h, b.peak, l)) continue;
                if (LandLook.GreenAt(at, h, b.Upright(at)) < InlandPlants.InlandGreen) continue;
                palms.Add(PalmPlan.Stands(1, index % PalmPlan.Shapes, at, index * 53f % 360f, 1f));
            }
        Assert.Greater(palms.Count, 10);
        var kept = InlandPlants.Build(b.plan, b.heights, b.n, b.step, b.layers, palms, b.beach, null);
        int under = 0, before = 0;
        foreach (var p in kept)
            if (p.kind == InlandPlants.Kind.Fern && InlandPlants.UnderACrown(palms, p.Local) > 0f && b.layers.At(p.Local).lush < InlandPlants.FernLush) under++;
        foreach (var p in b.pieces)
            if (p.kind == InlandPlants.Kind.Fern && InlandPlants.UnderACrown(palms, p.Local) > 0f) before++;
        TestContext.Out?.WriteLine($"home: {palms.Count} palms on dry inland grass, {under} ferns under them out of the hollows ({before} there without the palms)");
        Assert.Greater(under, 0);
        Assert.Greater(under, before);
    }

    [Test]
    public void HowDenseTheyStandSlowsTheWalk()
    {
        var b = All(1)[0];
        var stand = new InlandPlants.Stand(b.plan, b.pieces);
        InlandPlants.Piece thicket = default, fern = default;
        bool haveThicket = false, haveFern = false;
        foreach (var p in b.pieces)
        {
            if (!haveThicket && p.kind == InlandPlants.Kind.Thicket) { thicket = p; haveThicket = true; }
            if (!haveFern && p.kind == InlandPlants.Kind.Fern) { fern = p; haveFern = true; }
        }
        Assert.IsTrue(haveThicket && haveFern);
        Assert.AreEqual(thicket.dense, stand.DenseAt(thicket.Local), 1e-5f);
        Assert.AreEqual(fern.dense, stand.DenseAt(fern.Local), 1e-5f);
        var world = b.plan.centre + thicket.Local;
        var fernWorld = b.plan.centre + fern.Local;
        float before = Footing.Underfoot(b.plan, world), fernBefore = Footing.Underfoot(b.plan, fernWorld);
        Assert.AreEqual(0f, InlandPlants.DenseAt(world));
        InlandPlants.Keep(stand);
        try
        {
            Assert.AreEqual(thicket.dense, InlandPlants.DenseAt(world), 1e-5f);
            Assert.AreEqual(before * Mathf.Lerp(1f, Footing.Thicket, thicket.dense), Footing.Underfoot(b.plan, world), 1e-5f);
            Assert.AreEqual(fernBefore, Footing.Underfoot(b.plan, fernWorld), 1e-6f);
            Assert.AreEqual(0f, InlandPlants.DenseAt(b.plan.village));
            Assert.AreEqual(0f, InlandPlants.DenseAt(b.plan.path.Top));
        }
        finally
        {
            InlandPlants.Drop(b.plan);
        }
        Assert.AreEqual(before, Footing.Underfoot(b.plan, world), 1e-6f);
    }

    [Test]
    public void CheapEnoughForTheWorkerThread()
    {
        double worst = 0;
        foreach (var b in All(1)) worst = System.Math.Max(worst, b.ms);
        TestContext.Out?.WriteLine($"slowest island's inland plants: {worst:0} ms");
        Assert.Less(worst, 1500, "ms for one island (the ground's own heights take longer)");
    }

    [Test]
    public void PrintTheTable()
    {
        TestContext.Out?.WriteLine(Table(1));
    }

    public static string Table(int seed)
    {
        var sb = new StringBuilder();
        sb.AppendLine("| Island kind | Islands | Pieces | Bushes | Flowering | Screwpines | Ferns | Thickets | Fewest-most on one | Slowest (ms) |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|---|");
        var rows = new SortedDictionary<string, (int islands, int pieces, int[] kinds, int fewest, int most, double ms)>();
        foreach (var b in All(seed))
        {
            string name = Name(b.plan, seed);
            if (!rows.TryGetValue(name, out var row)) row = (0, 0, new int[5], int.MaxValue, 0, 0.0);
            row.islands++;
            row.pieces += b.pieces.Count;
            row.fewest = Mathf.Min(row.fewest, b.pieces.Count);
            row.most = Mathf.Max(row.most, b.pieces.Count);
            row.ms = System.Math.Max(row.ms, b.ms);
            foreach (var p in b.pieces) row.kinds[(int)p.kind]++;
            rows[name] = row;
        }
        foreach (var kv in rows)
        {
            var r = kv.Value;
            sb.AppendLine($"| {kv.Key} | {r.islands} | {r.pieces} | {r.kinds[0]} | {r.kinds[1]} | {r.kinds[2]} | {r.kinds[3]} | {r.kinds[4]} | {r.fewest}-{r.most} | {r.ms:0} |");
        }
        return sb.ToString();
    }
}
