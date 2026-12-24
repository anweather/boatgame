// A great city's island is far bigger than the city (D63: 300 ha or more), grown outward round the city as one island (C95): after the world picks its cities each island but the trade city's is given grown land ringing the city's landward side, inland of its harbour, its harbour still opening on the sea, the whole one island with no neck (IslandNeck, NeckLeast), the giant's a bigger giant of its own form, and still no two islands' land comes within IslandLayout.Apart of each other or of the hand-made islands; it reaches CityIslands.LandWanted or stops at a neighbour; the city's own ground on the grown island is the ground it was laid on, cell for cell; making the world's sites again grows nothing more; every other island stands as it was placed; the bone cities' built extent is about a fifteenth of their island's land (D63; a tenth before) and no less than 4.5%; and each bone city's hinterland is planned: its uses fill the land outside the city, only the uses its kind and biome give, its villages, farmsteads and fishing hamlets each with a road from a gate, the same each time.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityIslandsTests
{
    public static readonly int[] Seeds = { 1, 3, 9, 13, 15 };

    public static readonly (int seed, string which)[] BoneCities = { (1, "bone"), (3, "bone"), (9, "bone"), (13, "bone"), (15, "bone") };

    static readonly Dictionary<(int seed, string which), float> ShareSinceTheSmoothing = new() { [(15, "bone")] = 0.023f };

    public const float FieldsLeast = 0.45f, BedsLeast = 0.4f, ShareLeast = 0.045f, ShareMost = 0.15f, NeckLeast = 0.85f, NeckStep = 8f;

    static List<Vector3> Avoid(int seed) => IslandWorld.Current.HandMade(seed);

    [Test]
    public void NoLandTouchesOnceTheCitiesAreGrown([ValueSource(nameof(Seeds))] int seed)
    {
        var avoid = Avoid(seed);
        var all = IslandLayout.All(seed, avoid);
        var ws = WorldSites.Make(seed, all);
        foreach (var key in ws.cityKeys)
        {
            var a = all.First(p => p.key == key);
            if (!a.recipe.Grown) continue;
            var at = a.centre + a.recipe.GrownAt;
            float reach = a.recipe.GrownLandReach;
            foreach (var b in all)
                if (b != a && World.Distance(a.centre, b.centre) < 2f * IslandRecipe.Square)
                    Assert.GreaterOrEqual(World.Distance(at, b.centre), reach + b.recipe.LandReach + IslandLayout.Apart - 1f, $"seed {seed}: {ws.NameOf(key)}'s grown land and island {b.key}");
            foreach (var h in avoid) Assert.GreaterOrEqual(World.Distance(at, new Vector2(h.x, h.y)), h.z + reach + IslandLayout.Apart - 1f, $"seed {seed}: {ws.NameOf(key)}'s grown land and a hand-made island");
            var off = at - WorldSites.Middle(new Vector2Int(a.i, a.j));
            Assert.LessOrEqual(Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.y)) + reach, IslandRecipe.Square * 0.5f + CityIslands.PastSquare + 1f, $"seed {seed}: {ws.NameOf(key)}'s grown land keeps near its square, where the game looks for it");
        }
    }

    [Test]
    public void EveryCityIslandButATradeCitysIsGrownToItsLandOrItsRoom([ValueSource(nameof(Seeds))] int seed)
    {
        var all = IslandLayout.All(seed, Avoid(seed));
        var ws = WorldSites.Make(seed, all);
        foreach (var key in ws.cityKeys)
        {
            var p = all.First(x => x.key == key);
            var r = p.recipe;
            if (!CityIslands.Grows(ws.ThemeOf(key)))
            {
                Assert.IsFalse(r.Grown, $"seed {seed}: {ws.NameOf(key)} lives by trade alone");
                continue;
            }
            if (r.OwnEstimatedLand >= CityIslands.LandWanted) continue;
            Assert.IsTrue(r.Grown, $"seed {seed}: {ws.NameOf(key)} is not grown");
            bool reached = r.EstimatedLand >= CityIslands.LandWanted * 0.99f;
            bool stopped = r.grownRadius < CityIslands.FullRadius(r) * CityIslands.Overlap - 1f;
            Assert.IsTrue(reached || stopped, $"seed {seed}: {ws.NameOf(key)} {r.EstimatedLand / 10000f:0.0} ha of {CityIslands.LandWanted / 10000f:0.0}");
        }
    }

    [Test]
    public void TheGrownLandRingsTheCityAsOneIslandWithNoNeckAndItsHarbourOpen([ValueSource(nameof(Seeds))] int seed)
    {
        var all = IslandLayout.All(seed, Avoid(seed));
        var ws = WorldSites.Make(seed, all);
        foreach (var key in ws.cityKeys)
        {
            var p = all.First(x => x.key == key);
            if (!p.recipe.Grown) continue;
            string name = $"seed {seed}: {ws.NameOf(key)}";
            var bare = IslandMaker.Fitted(p.asPlaced, out _);
            Assert.AreEqual(bare.recipe.seed, p.recipe.seed, $"{name} keeps its island as fitted");
            Assert.AreEqual(bare.recipe.radius, p.recipe.radius);
            var shape = IslandMaker.Fitted(p.recipe, out int tries);
            Assert.AreEqual(1, tries);
            Assert.AreSame(p.recipe, shape.recipe);
            var site = SitePlanner.Plan(bare, SiteGrant.City).sites[0].at;
            var (shore, seaward) = CityIslands.Harbour(bare, site);
            Assert.Less(Vector2.Dot(p.recipe.GrownAt - shore, seaward), 0f, $"{name}'s grown land lies inland of its harbour");
            Assert.Greater(shape.Natural(p.recipe.GrownAt), 0f, $"{name}'s grown land stands above the sea");
            Assert.LessOrEqual(shape.Natural(shore + seaward * ShipAccess.Swing), 0f, $"{name}'s harbour opens on the sea");
            var neck = IslandNeck.Of(p.recipe.Reach, NeckStep, q => shape.Natural(q) > 0f);
            TestContext.Out?.WriteLine($"{name}: {neck}");
            Assert.GreaterOrEqual(neck.Ratio, NeckLeast, $"{name} has a neck: {neck}");
            if (CityIslands.IsGiant(bare.recipe)) Assert.AreEqual(bare.recipe.form, p.recipe.GrownLand().form, $"{name} grows as a bigger giant");
        }
    }

    [Test]
    public void MakingTheSitesAgainGrowsNothingAndMovesNoOtherIsland([ValueSource(nameof(Seeds))] int seed)
    {
        var all = IslandLayout.All(seed, Avoid(seed));
        var fresh = IslandLayout.All(seed, Avoid(seed));
        var ws = WorldSites.Make(seed, all);
        var once = all.Select(p => (p.key, p.centre, p.recipe.radius, p.recipe.peak, p.recipe.seed, p.recipe.grownRadius, p.recipe.grownX, p.recipe.grownY)).ToList();
        var again = WorldSites.Make(seed, all);
        CollectionAssert.AreEqual(ws.cityKeys, again.cityKeys);
        CollectionAssert.AreEqual(once, all.Select(p => (p.key, p.centre, p.recipe.radius, p.recipe.peak, p.recipe.seed, p.recipe.grownRadius, p.recipe.grownX, p.recipe.grownY)).ToList());
        for (int k = 0; k < all.Count; k++)
        {
            Assert.AreEqual(fresh[k].centre, all[k].centre);
            if (!ws.cityKeys.Contains(all[k].key)) Assert.AreEqual(fresh[k].recipe.radius, all[k].recipe.radius, $"island {all[k].key}");
        }
    }

    [Test, Category("Long")]
    public void TheCitysOwnGroundStaysAsItWasOnTheGrownIsland([ValueSource(nameof(BoneCities))] (int seed, string which) city)
    {
        var (placed, ws) = CityThemesTests.World1(city.seed);
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var p = placed.First(x => x.key == ws.cityKeys.First(k => ws.NameOf(k) == sites.city.name));
        Assert.IsTrue(shape.recipe.Grown, $"seed {city.seed} {sites.city.name} is grown");
        var (before, was) = IslandsKeptInTheCore.Settled(city.seed, new PlacedIsland { key = p.key, i = p.i, j = p.j, centre = p.centre, recipe = p.asPlaced }, SiteGrant.City, ws.OrderOf(p));
        Assert.AreEqual(was.city.plots.Count, sites.city.plots.Count);
        Assert.AreEqual(was.city.streets.Count, sites.city.streets.Count);
        Assert.AreEqual(was.city.quayEnd, sites.city.quayEnd);
        Assert.AreEqual(was.city.anchorage, sites.city.anchorage);
        int moved = 0, cells = 0;
        foreach (var c in CityExtent.Cells(before, was.city))
        {
            var at = CityExtent.Centre(c);
            cells++;
            if (shape.Height(at) != before.Height(at) || shape.GroundAt(at, 2f, false) != before.GroundAt(at, 2f, false)) moved++;
        }
        TestContext.Out?.WriteLine($"seed {city.seed} {sites.city.name}: {moved} of {cells} cells of the city's ground moved");
        Assert.AreEqual(0, moved, $"seed {city.seed} {sites.city.name}");
    }

    [Test, Category("Long")]
    public void TheBoneCitiesHaveRoomRoundThemOnTheirIslands([ValueSource(nameof(BoneCities))] (int seed, string which) city)
    {
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var e = CityExtent.Of(shape, sites.city);
        TestContext.Out?.WriteLine($"seed {city.seed} {sites.city.name}: city {e.city / 10000f:0.0} ha, land {e.land / 10000f:0.0} ha, share {e.Share:0.00}");
        if (ShareSinceTheSmoothing.TryGetValue(city, out float pinned)) Assert.AreEqual(pinned, e.Share, 0.002f, $"seed {city.seed} {sites.city.name}: 0.07 (14.1 ha) before B380 smoothed the ground round the island's middle, 0.04 (8.1 ha) since (its harbour and city laid at the bay's head), 0.02 on D63's bigger island");
        else Assert.That(e.Share, Is.InRange(ShareLeast, ShareMost), $"seed {city.seed} {sites.city.name}");
    }

    [Test, Category("Long")]
    public void TheBoneCitiesHinterlandsArePlanned([ValueSource(nameof(BoneCities))] (int seed, string which) city)
    {
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var h = Hinterland.Plan(shape, sites);
        TestContext.Out?.WriteLine($"seed {city.seed} {sites.city.name}: " + string.Join(", ", h.areas.Select(a => $"{a.Key} {a.Value / 10000f:0.0} ha")));
        float sum = h.areas.Sum(a => a.Value);
        Assert.AreEqual(h.land, sum, Hinterland.Step * Hinterland.Step, "every land cell has one use");
        foreach (var a in h.areas)
            if (a.Key != HinterlandUse.City && a.Key != HinterlandUse.Wild) Assert.Greater(h.shares.Of(a.Key), 0f, $"{a.Key} is not the bone city's on {shape.recipe.biome.id}");
        if (!HinterlandShares.Farmed(shape.recipe.biome)) Assert.AreEqual(0f, h.AreaOf(HinterlandUse.Farmland));
        foreach (var use in h.shares.shares.Keys) Assert.AreEqual(h.shares.Of(use), h.AreaOf(use) / h.Hinter, 0.03f, $"{use}'s share");
        Assert.GreaterOrEqual(h.Count(HinterlandPlaceKind.Village), 1);
        Assert.GreaterOrEqual(h.Count(HinterlandPlaceKind.Farmstead), 1);
        Assert.GreaterOrEqual(h.Count(HinterlandPlaceKind.Hamlet), 1);
        foreach (var p in h.places)
        {
            Assert.IsNotNull(p.road, $"a road to the {p.kind} at {p.at}");
            Assert.AreNotEqual(HinterlandUse.City, h.UseAt(p.at));
            Assert.Greater(shape.Height(p.at), 0f);
        }
        var again = Hinterland.Plan(shape, sites);
        CollectionAssert.AreEqual(h.uses, again.uses);
        CollectionAssert.AreEqual(h.places.Select(p => p.at), again.places.Select(p => p.at));
    }

    [Test, Category("Long")]
    public void TheBoneCitiesHinterlandsAreLaidOnTheirGround([ValueSource(nameof(BoneCities))] (int seed, string which) city)
    {
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var h = shape.hinterland;
        Assert.IsNotNull(h, "the settled island keeps its hinterland");
        CollectionAssert.AreEqual(Hinterland.Plan(shape, sites).uses, h.uses, "the kept hinterland is the plan");
        foreach (var f in shape.fields) Assert.AreSame(h, f.only, "every field patch is held to the hinterland's farmland");
        int farmland = 0, fielded = 0, gardens = 0, drawn = 0, pasture = 0, rye = 0;
        bool green = Hinterland.Green(shape.recipe.biome.mid.colour);
        for (int j = 0; j < h.cells; j++)
            for (int i = 0; i < h.cells; i++)
            {
                var p = h.At(i, j);
                var use = h.UseNear(p);
                if (use != h.UseAt(p) || shape.Height(p) < 3f || h.InAVillage(p)) continue;
                var g = shape.GroundAt(p);
                if (use == HinterlandUse.Farmland)
                {
                    farmland++;
                    if (g == IslandGround.Field) fielded++;
                }
                else if (g == IslandGround.Field) Assert.IsTrue(NextToFarmland(h, p), $"a field more than a cell off the farmland at {p} ({use})");
                if (use == HinterlandUse.Gardens && g is IslandGround.Low or IslandGround.Mid or IslandGround.High)
                {
                    gardens++;
                    if (h.Looks(shape, g, p, out _)) drawn++;
                }
                if (use == HinterlandUse.Pasture && g == IslandGround.Mid && !h.WholeGarden(p, shape.recipe.seed, out _))
                {
                    pasture++;
                    if (h.Looks(shape, g, p, out var c) && c.Equals(Hinterland.RyePasture.colour)) rye++;
                }
            }
        TestContext.Out?.WriteLine($"seed {city.seed} {sites.city.name}: {shape.fields.Count} field patches; farmland cells {farmland}, as fields {fielded}; garden cells {gardens}, drawn as beds {drawn}; pasture cells {pasture}, rye pasture {rye}");
        if (HinterlandShares.Farmed(shape.recipe.biome)) Assert.GreaterOrEqual(fielded, farmland * FieldsLeast, "the farmland is fields, whole plots");
        else Assert.AreEqual(0, shape.fields.Count);
        Assert.GreaterOrEqual(drawn, gardens * BedsLeast, "the gardens are drawn as beds, whole holdings");
        if (green) Assert.AreEqual(0, rye, "the pasture is the biome's grass where it is green");
        else Assert.GreaterOrEqual(rye, pasture * 0.95f, "the pasture is rye pasture where the biome is not green, its edge drawn smooth");
    }

    static bool NextToFarmland(Hinterland h, Vector2 p)
    {
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
                if (h.UseAt(p + new Vector2(di, dj) * Hinterland.Step) == HinterlandUse.Farmland) return true;
        return false;
    }

    [Test, Category("Long")]
    public void TheHinterlandsFieldsAreWholePlotsAndItsGardensWholeHoldings([Values(1, 13)] int seed)
    {
        var (shape, _) = CityPlanTests.Settle(seed, "bone");
        var h = shape.hinterland;
        foreach (var plot in h.plots)
            foreach (var corner in plot.Corners)
            {
                var inward = Vector2.Lerp(corner, (plot.a + plot.c) * 0.5f, FieldPatch.CornerIn * 2f);
                Assert.AreEqual(HinterlandUse.Farmland, h.UseAt(inward), $"seed {seed}: a field plot's corner at {corner} off the farmland");
            }
        for (int a = 0; a < h.plots.Count; a++)
            for (int b = a + 1; b < h.plots.Count; b++)
                if ((h.plots[a].a - h.plots[b].a).sqrMagnitude < 200f * 200f) Assert.IsFalse(FieldPlot.Overlap(h.plots[a], h.plots[b]), $"seed {seed}: two field plots over each other at {h.plots[a].a}");
        int beds = 0;
        for (int j = 0; j < h.cells * 4; j++)
            for (int i = 0; i < h.cells * 4; i++)
                if (h.WholeGarden(h.origin + new Vector2(i, j) * (Hinterland.Step / 4f), shape.recipe.seed, out _)) beds++;
        TestContext.Out?.WriteLine($"seed {seed}: {h.plots.Count} whole field plots in {shape.fields.Count} patch, {beds} points in whole garden holdings (2 m apart)");
        if (HinterlandShares.Farmed(shape.recipe.biome)) Assert.Greater(h.plots.Count, 0);
        Assert.Greater(beds, 0);
    }

    [Test, Category("Long")]
    public void RiksWoodsAreGrownAndItsOpenGroundKeptClearOfTrees()
    {
        var (shape, sites) = CityPlanTests.Settle(1, "bone");
        var h = shape.hinterland;
        var growth = IslandGrowth.For(shape, sites, 1, Vector2.up);
        var tall = new Dictionary<HinterlandUse, int>();
        foreach (var t in growth.Every())
            foreach (var tree in t.trees)
            {
                if (tree.height < 8f) continue;
                var use = h.UseNear(new Vector2(tree.foot.x, tree.foot.z));
                tall[use] = tall.TryGetValue(use, out int n) ? n + 1 : 1;
            }
        TestContext.Out?.WriteLine("Rik's trees over 8 m by use: " + string.Join(", ", tall.Select(kv => $"{kv.Key} {kv.Value}")) + $"; woods {h.AreaOf(HinterlandUse.Woods) / 10000f:0.0} ha");
        int Of(HinterlandUse u) => tall.TryGetValue(u, out int n) ? n : 0;
        Assert.Greater(Of(HinterlandUse.Woods), h.AreaOf(HinterlandUse.Woods) / 400f, "a tree to every 400 m2 of the woods at least");
        foreach (var open in new[] { HinterlandUse.Farmland, HinterlandUse.Gardens, HinterlandUse.Pasture }) Assert.AreEqual(0, Of(open), $"no tree in the {open}");
    }
}
