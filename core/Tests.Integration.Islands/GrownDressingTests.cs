// What stands on the grown home's kept ground (C155): palms, the groves' floor, rocks, beach, shore, garden and inland plants, the reef's patches and the wash-up and strewn places laid as the game lays them on today's home and on the grown one, and inside the kept ground each table the same, thing for thing, to the millimetre; the village keeps its palms, and the palm cap follows the land.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class GrownDressingTests
{
    static readonly int[] Seeds = { 1, 13 };
    const float Margin = 12f, Near = 1e-3f;

    sealed class Dressed
    {
        public IslandPlan plan;
        public float[] heights;
        public int n;
        public float step;
        public List<PalmGroves.Palm> palms;
        public List<FallenPalms.Log> fallen;
        public List<InlandPlants.Piece> ferns, inland;
        public List<BeachPlants.Piece> beach;
        public List<FloraPiece> shore, garden;
        public IslandRocks.Made rocks;
        public List<Vector2> spots;
    }

    static readonly Dictionary<(int, bool), Dressed> made = new();

    static Dressed Dress(int seed, bool grown)
    {
        lock (made)
        {
            if (made.TryGetValue((seed, grown), out var d)) return d;
            var plan = grown ? IslandPlan.MakeGrownHome(seed) : IslandPlan.MakeHome(seed);
            d = new Dressed { plan = plan };
            d.heights = BeachPlants.Heights(plan, out d.n, out d.step);
            var layers = GroundLayers.Make(d.heights, d.n, d.step, plan.half, GroundLayers.WeatherFrom(seed), plan.seed, plan.AnchorShift);
            var options = new IslandOptions();
            d.palms = PalmGroves.Place(plan, seed);
            var standing = d.palms.Select(p => p.Foot).ToList();
            d.rocks = IslandRocks.Build(options, plan, d.heights, d.n, d.step, standing);
            d.fallen = FallenPalms.Place(plan, d.palms, d.heights, d.n, d.step);
            var stems = new List<Vector2>(standing);
            foreach (var f in d.fallen) stems.Add(f.Middle);
            d.beach = BeachPlants.Build(options, plan, d.heights, d.n, d.step, stems);
            var shade = PalmGroves.Shade(d.palms);
            d.shore = ShoreFlora.Build(plan, d.heights, d.n, d.step, layers, shade, d.beach, stems);
            d.garden = GardenFlora.Build(plan, d.heights, d.n, d.step, layers, shade, stems);
            var rounds = new List<InlandPlants.Round>();
            foreach (var f in d.shore.Concat(d.garden)) rounds.Add(new InlandPlants.Round { at = f.Local, reach = f.Reach * 1.1f });
            d.inland = InlandPlants.Build(options, plan, d.heights, d.n, d.step, layers, shade, d.beach, rounds);
            d.ferns = FallenPalms.Ferns(plan, d.palms, d.fallen, d.heights, d.n, d.step);
            var laid = new Laying(plan, d.heights, d.n, d.step);
            d.spots = BeachPlants.WashUpSpots(plan, laid.Ground).Select(s => laid.World(s)).ToList();
            made[(seed, grown)] = d;
            return d;
        }
    }

    static GrownHome Kept(int seed) => Dress(seed, true).plan.Grown;

    static bool Inside(GrownHome g, Vector2 world, float margin) => g.kept.Any(p => p.Outside(world) <= -margin);

    static void Same<T>(int seed, string what, Func<Dressed, IEnumerable<T>> table, Func<IslandPlan, T, Vector2> world, Func<T, T, bool> alike, float margin = Margin, int least = 1)
    {
        var g = Kept(seed);
        var today = Dress(seed, false);
        var grown = Dress(seed, true);
        var a = table(today).Select(t => (t, at: world(today.plan, t))).Where(x => Inside(g, x.at, margin)).ToList();
        var b = table(grown).Select(t => (t, at: world(grown.plan, t))).Where(x => Inside(g, x.at, margin)).ToList();
        foreach (var x in a)
            Assert.IsTrue(b.Any(y => (y.at - x.at).magnitude < Near && alike(x.t, y.t)), $"seed {seed}: today's {what} at {x.at} ({x.t}) is not on the grown island");
        foreach (var y in b)
            Assert.IsTrue(a.Any(x => (y.at - x.at).magnitude < Near && alike(x.t, y.t)), $"seed {seed}: the grown island's {what} at {y.at} ({y.t}) is not on today's");
        Assert.GreaterOrEqual(a.Count, least, $"seed {seed}: {what} on the kept ground");
        TestContext.Out?.WriteLine($"KEPT seed {seed}: {a.Count} {what} the same inside the kept ground (of {table(today).Count()} today, {table(grown).Count()} grown)");
    }

    static Vector2 At(IslandPlan plan, Vector3 local) => plan.centre + new Vector2(local.x, local.z);

    static bool Near3(Vector3 a, Vector3 b) => Mathf.Abs(a.x - b.x) < Near && Mathf.Abs(a.y - b.y) < Near && Mathf.Abs(a.z - b.z) < Near;

    [Test]
    public void ThePalmGrovesOnTheKeptGroundAreTodays([ValueSource(nameof(Seeds))] int seed) =>
        Same(seed, "palms", d => d.palms, (p, x) => At(p, x.at), (x, y) => x.height == y.height && x.shape == y.shape && Mathf.Abs(x.leanTurn - y.leanTurn) < 0.01f && x.coconuts == y.coconuts);

    [Test]
    public void TheGroveFloorOnTheKeptGroundIsTodays([ValueSource(nameof(Seeds))] int seed)
    {
        Same(seed, "fallen palms", d => d.fallen, (p, x) => At(p, x.middle), (x, y) => x.length == y.length && x.rotten == y.rotten && Near3(x.way, y.way), least: 0);
        Same(seed, "ferns under the palms", d => d.ferns, (p, x) => At(p, x.at), (x, y) => x.kind == y.kind && x.size == y.size && Mathf.Abs(x.at.y - y.at.y) < Near);
    }

    [Test]
    public void TheIslandsRocksOnTheKeptGroundAreTodays([ValueSource(nameof(Seeds))] int seed) =>
        Same(seed, "rocks", d => d.rocks.rocks, (p, x) => At(p, x.at), (x, y) => x.kind == y.kind && x.size == y.size && x.count == y.count && Mathf.Abs(x.at.y - y.at.y) < Near, margin: 10f);

    [Test]
    public void TheBeachPlantsOnTheKeptGroundAreTodays([ValueSource(nameof(Seeds))] int seed) =>
        Same(seed, "beach plants", d => d.beach, (p, x) => At(p, x.at), (x, y) => x.kind == y.kind && x.size == y.size && x.turn == y.turn && Mathf.Abs(x.at.y - y.at.y) < Near);

    [Test]
    public void TheShoreAndGardenPlantsOnTheKeptGroundAreTodays([ValueSource(nameof(Seeds))] int seed)
    {
        Same(seed, "shore plants", d => d.shore, (p, x) => At(p, x.at), (x, y) => x.kind == y.kind && x.size == y.size && x.turn == y.turn && Mathf.Abs(x.at.y - y.at.y) < Near);
        Same(seed, "garden plants", d => d.garden, (p, x) => At(p, x.at), (x, y) => x.kind == y.kind && x.size == y.size && x.turn == y.turn && Mathf.Abs(x.at.y - y.at.y) < Near, margin: 0f);
    }

    [Test]
    public void TheInlandPlantsOnTheKeptGroundAreTodays([ValueSource(nameof(Seeds))] int seed) =>
        Same(seed, "inland plants", d => d.inland, (p, x) => At(p, x.at), (x, y) => x.kind == y.kind && x.size == y.size && x.turn == y.turn && Mathf.Abs(x.at.y - y.at.y) < Near);

    [Test]
    public void TheReefsPatchesOnTheKeptGroundAreTodays([ValueSource(nameof(Seeds))] int seed)
    {
        const float patch = 28f;
        var g = Kept(seed);
        var today = Dress(seed, false).plan;
        var grown = Dress(seed, true).plan;
        Laying.Patches(today, patch, 20f, out int ax0, out int ax1, out int az0, out int az1);
        Laying.Patches(grown, patch, 20f, out int bx0, out int bx1, out int bz0, out int bz1);
        int same = 0;
        for (int z = az0; z <= az1; z++)
            for (int x = ax0; x <= ax1; x++)
            {
                var corner = Laying.PatchCorner(today, patch, x, z);
                bool kept = true;
                for (int k = 0; k < 4 && kept; k++) kept = Inside(g, corner + new Vector2(k % 2, k / 2) * patch, 0f);
                if (!kept) continue;
                Assert.IsTrue(x >= bx0 && x <= bx1 && z >= bz0 && z <= bz1, $"seed {seed}: the reef's patch {x}, {z} is laid on the grown island");
                Assert.AreEqual(corner, Laying.PatchCorner(grown, patch, x, z), $"seed {seed}: the reef's patch {x}, {z}");
                for (float dz = 0.3f; dz < patch; dz += 2.7f)
                    for (float dx = 0.5f; dx < patch; dx += 2.7f)
                    {
                        var at = corner + new Vector2(dx, dz);
                        Assert.AreEqual(today.Shape(at, out float ca, out _, out _, false), grown.Shape(at, out float cb, out _, out _, false), 0f, $"seed {seed}: the sea bed under patch {x}, {z} at {at}");
                        Assert.AreEqual(ca, cb, 0f);
                    }
                same++;
            }
        Assert.Greater(same, 10, $"seed {seed}: the reef's patches wholly on the kept ground");
        TestContext.Out?.WriteLine($"KEPT seed {seed}: {same} reef patches the same inside the kept ground");
    }

    [Test]
    public void TheWashUpAndStrewnPlacesOnTheVillagesShoreAreTodays([ValueSource(nameof(Seeds))] int seed)
    {
        Same(seed, "wash-up places", d => d.spots, (p, x) => x, (x, y) => true, margin: 15f);
        var g = Kept(seed);
        var today = Dress(seed, false).plan;
        var grown = Dress(seed, true).plan;
        int edges = 0, strewn = 0;
        for (int k = 0; k < 360; k++)
        {
            float a = k * Mathf.PI / 180f;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            bool ta = Strewn.Edge(today, way, Strewn.AboveSea, out var at);
            bool tb = Strewn.Edge(grown, way, Strewn.AboveSea, out var bt);
            if (!ta || !Inside(g, at, 15f)) continue;
            Assert.IsTrue(tb, $"seed {seed}: the shore at bearing {k}");
            Assert.Less((at - bt).magnitude, Near, $"seed {seed}: the shore at bearing {k}");
            edges++;
            foreach (var place in Strewn.Places(today, at, seed, 3))
            {
                var xz = new Vector2(place.at.x, place.at.z);
                if (!place.onSand || !Inside(g, xz, 2f)) continue;
                Assert.IsTrue(Strewn.DrySand(grown, xz, out float h, out float sand), $"seed {seed}: the strewn place {place.at} from bearing {k} is dry sand on the grown island");
                Assert.AreEqual(place.at.y, h, 0f, $"seed {seed}: the strewn place {place.at}");
                Assert.AreEqual(place.sand, sand, 0f, $"seed {seed}: the strewn place {place.at}");
                strewn++;
            }
        }
        Assert.Greater(edges, 0, $"seed {seed}: shores on the kept ground");
        Assert.Greater(strewn, 0, $"seed {seed}: strewn places on the kept ground");
        TestContext.Out?.WriteLine($"KEPT seed {seed}: {edges} wash-up shores and {strewn} strewn places the same");
    }

    [Test]
    public void TheVillageHasThePalmsItHasToday([ValueSource(nameof(Seeds))] int seed)
    {
        var today = Dress(seed, false);
        var grown = Dress(seed, true);
        var village = today.plan.village;
        var a = today.palms.Select(p => At(today.plan, p.at)).Where(w => (w - village).magnitude < GrownHome.VillageGround).ToList();
        var b = grown.palms.Select(p => At(grown.plan, p.at)).Where(w => (w - village).magnitude < GrownHome.VillageGround).ToList();
        Assert.AreEqual(a.Count, b.Count, $"seed {seed}: palms in the village");
        foreach (var w in a) Assert.IsTrue(b.Any(v => (v - w).magnitude < Near), $"seed {seed}: the village's palm at {w}");
        Assert.Greater(a.Count, 0);
        TestContext.Out?.WriteLine($"VILLAGE seed {seed}: {a.Count} palms within {GrownHome.VillageGround} m, today and grown");
    }

    [Test]
    public void ThePalmCapFollowsTheLand([ValueSource(nameof(Seeds))] int seed)
    {
        var today = Dress(seed, false);
        var grown = Dress(seed, true);
        Assert.AreEqual(PalmGroves.Most, PalmGroves.MostOf(today.plan));
        Assert.Greater(grown.plan.Grown.LandShare, 5f, $"seed {seed}: the grown island's land against today's");
        Assert.AreEqual(Mathf.CeilToInt(PalmGroves.Most * grown.plan.Grown.LandShare), PalmGroves.MostOf(grown.plan));
        Assert.Greater(grown.palms.Count, PalmGroves.Most, $"seed {seed}: the grown island's palms are not held to today's cap");
        TestContext.Out?.WriteLine($"PALMS seed {seed}: today {today.palms.Count} of {PalmGroves.Most}, grown {grown.palms.Count} of {PalmGroves.MostOf(grown.plan)} (land {grown.plan.Grown.LandShare:F1} times today's)");
    }

    [Test]
    public void TodaysHomeIsLaidFromItsOwnMiddle()
    {
        var plan = IslandPlan.MakeHome(1);
        Assert.AreEqual(plan.centre, plan.Anchor);
        Assert.AreEqual(plan.half, plan.AnchorHalf);
        Assert.AreEqual(0, plan.RaysBeyond);
        var grown = IslandPlan.MakeGrownHome(1);
        Assert.AreEqual(plan.centre, grown.Anchor);
        Assert.AreEqual(plan.half, grown.AnchorHalf);
    }
}
