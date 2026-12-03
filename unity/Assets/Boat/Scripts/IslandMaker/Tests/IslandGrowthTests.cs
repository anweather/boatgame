// What grows on a made island and what is laid on it (I09): six of the chart's islands of six biomes, each plant counted by its growth, the forest's heights against its biome's canopy, nothing on cliffs, beaches, ways, rivers, lakes or fields, the trail walked from a landing to the best view with open sea in sight, the same plan whatever order its tiles are laid in, the cost a tile and an island, and one island drawn in characters from above.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandGrowthTests
{
    public const int WorldSeed = 1;

    public static Vector2 Weather => GroundLayers.WeatherFrom(WorldSeed);

    public static readonly (string biome, int key)[] Six =
    {
        ("downs", 536674352),
        ("jungle", 537722720),
        ("palms", 537591840),
        ("pines", 537591856),
        ("thorn", 538247136),
        ("fungus", 538902464),
    };

    public sealed class Charted
    {
        public PlacedIsland placed;
        public IslandShape shape;
        public IslandSites sites;
        public SiteGrant grant;
    }

    static List<PlacedIsland> placed;
    static WorldSites worldSites;
    static readonly Dictionary<int, Charted> made = new();

    public static Charted Island(int key)
    {
        lock (made)
        {
            if (made.TryGetValue(key, out var known)) return known;
            if (placed == null)
            {
                var avoid = new List<Vector3>();
                foreach (var p in new[] { IslandPlan.Home(WorldSeed), IslandPlan.Wreck(WorldSeed), IslandPlan.Forest(WorldSeed) }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
                placed = IslandLayout.All(WorldSeed, avoid);
                worldSites = WorldSites.Make(WorldSeed, placed);
            }
            var at = placed.First(p => p.key == key);
            var shape = IslandMaker.Fitted(at.recipe, out _);
            var grant = worldSites.GrantOf(at);
            var c = new Charted { placed = at, shape = shape, grant = grant, sites = IslandMaker.Settle(shape, grant) };
            made[key] = c;
            return c;
        }
    }

    sealed class Laid
    {
        public Charted island;
        public IslandGrowth growth;
        public List<GrowthTile> tiles;
        public List<double> tileMs;
        public double groundMs, trailMs, planMs;
    }

    static readonly Dictionary<int, Laid> laid = new();

    static Laid Lay(int key)
    {
        lock (laid)
        {
            if (laid.TryGetValue(key, out var known)) return known;
            var c = Island(key);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var ground = IslandGrowth.GroundOf(c.shape);
            ground.Warm();
            double groundMs = watch.Elapsed.TotalMilliseconds;
            watch.Restart();
            var g = IslandGrowth.For(c.shape, c.sites, WorldSeed, Weather, ground);
            double trailMs = watch.Elapsed.TotalMilliseconds;
            watch.Restart();
            var tiles = new List<GrowthTile>();
            var each = new List<double>();
            var tile = System.Diagnostics.Stopwatch.StartNew();
            for (int j = 0; j < g.tiles; j++)
                for (int i = 0; i < g.tiles; i++)
                {
                    tile.Restart();
                    tiles.Add(g.Tile(i, j));
                    each.Add(tile.Elapsed.TotalMilliseconds);
                }
            var l = new Laid { island = c, growth = g, tiles = tiles, tileMs = each, groundMs = groundMs, trailMs = trailMs, planMs = watch.Elapsed.TotalMilliseconds };
            laid[key] = l;
            return l;
        }
    }

    static IEnumerable<(ForestTrees.Tree tree, Growth growth)> Trees(Laid l)
    {
        foreach (var t in l.tiles)
            for (int k = 0; k < t.trees.Count; k++) yield return (t.trees[k], l.growth.growths[t.treeGrowth[k]]);
    }

    static IEnumerable<(GrownPalm palm, Growth growth)> Palms(Laid l)
    {
        foreach (var t in l.tiles)
            for (int k = 0; k < t.palms.Count; k++) yield return (t.palms[k], l.growth.growths[t.palmGrowth[k]]);
    }

    [Test]
    public void EveryBiomesGrowthIsDrawnAsAKindTheGameDraws()
    {
        foreach (var b in Biomes.All)
            foreach (var name in b.growth) Assert.IsTrue(Growths.Known(name), $"{b.id}: {name}");
        foreach (var b in Biomes.All.Where(b => b.canopy > 0f))
            Assert.IsTrue(Growths.For(b).Exists(x => x.role == GrowthRole.Canopy), b.id);
    }

    [Test]
    public void TheSixIslandsTable()
    {
        TestContext.Out?.WriteLine("island | land ha | canopy m | forest trees (mean / tallest m) | lone trees | palms | undergrowth | ground plants | shore plants | hedge plants | grass ha | ways (km by kind) | fields | trail m | steepest drawn / exact | sea seen | ground ms | trail ms | plan ms | tiles | ms a tile mean / with plants / most");
        foreach (var (biome, key) in Six)
        {
            var l = Lay(key);
            var c = l.island;
            var g = l.growth;
            var trees = Trees(l).ToList();
            var palms = Palms(l).ToList();
            var forest = trees.Where(x => x.growth.role == GrowthRole.Canopy).ToList();
            int Count(GrowthRole role) => trees.Count(x => x.growth.role == role);
            float land = 0f;
            for (float y = -g.reach; y < g.reach; y += 8f)
                for (float x = -g.reach; x < g.reach; x += 8f)
                    if (g.Height(new Vector2(x, y)) > 0f) land += 64f;
            float grass = l.tiles.Sum(t => t.grass.Sum(b => b / 255f)) * IslandGrowth.GrassCell * IslandGrowth.GrassCell / 10000f;
            string ways = string.Join(" ", c.shape.ways.GroupBy(w => w.kind).Select(w => $"{w.Key} {w.Sum(x => x.Length) / 1000f:0.0}"));
            var tr = g.trail;
            double meanTile = l.tileMs.Average(), mostTile = l.tileMs.Max(), landTile = l.tileMs.Where((_, k) => l.tiles[k].trees.Count + l.tiles[k].palms.Count > 0).DefaultIfEmpty(0).Average();
            string mean = forest.Count > 0 ? $"{forest.Average(x => x.tree.height):0.0} / {forest.Max(x => x.tree.height):0.0}" : "-";
            TestContext.Out?.WriteLine($"{biome} {c.shape.recipe.scale} {c.grant} | {land / 10000f:0.0} | {c.shape.recipe.biome.canopy:0} | {forest.Count} ({mean}) | {Count(GrowthRole.Lone)} | {palms.Count} | {Count(GrowthRole.Under)} | {Count(GrowthRole.Ground)} | {Count(GrowthRole.Shore)} | {Count(GrowthRole.Hedge)} | {grass:0.0} | {(ways.Length > 0 ? ways : "-")} | {c.shape.fields.Count} | {tr.length:0} | {tr.steepest:0.00} / {tr.steepestExact:0.00} | {tr.seaBearings * 360 / IslandGrowth.SeaBearings} deg | {l.groundMs:0} | {l.trailMs:0} | {l.planMs:0} | {l.tiles.Count} | {meanTile:0.00} / {landTile:0.00} / {mostTile:0.0}");
            TestContext.Out?.WriteLine("   by growth: " + string.Join(", ", trees.GroupBy(x => x.growth.name).Select(x => $"{x.Key} {x.Count()}{(x.First().growth.placeholder ? " (placeholder " + x.First().growth.kind + ")" : "")}").Concat(palms.GroupBy(x => x.growth.name).Select(x => $"{x.Key} {x.Count()} (palm)"))));
            Assert.Greater(trees.Count + palms.Count, 0, biome);
        }
    }

    [Test]
    public void TheForestStandsAsTallAsItsBiomesCanopyAndLowerToTheWeather()
    {
        var means = new Dictionary<string, float>();
        foreach (var (biome, key) in Six)
        {
            var l = Lay(key);
            float canopy = l.island.shape.recipe.biome.canopy;
            if (canopy <= 0f) continue;
            var heights = Trees(l).Where(x => x.growth.role == GrowthRole.Canopy).Select(x => (x.tree.height, at: x.tree.Local)).Concat(Palms(l).Select(x => (x.palm.height, at: x.palm.Foot))).ToList();
            float mean = heights.Average(x => x.height);
            means[biome] = mean;
            Assert.That(mean, Is.InRange(canopy * 0.6f, canopy * 1.1f), biome);
            var wind = l.growth.weatherFrom;
            var weather = heights.Where(x => Vector2.Dot(x.at.normalized, wind) > 0.5f).ToList();
            var lee = heights.Where(x => Vector2.Dot(x.at.normalized, wind) < -0.5f).ToList();
            TestContext.Out?.WriteLine($"{biome}: canopy {canopy:0} m, forest {mean:0.0} m mean, weather side {weather.Average(x => x.height):0.0}, lee {lee.Average(x => x.height):0.0}");
            Assert.Less(weather.Average(x => x.height), lee.Average(x => x.height), biome);
        }
        Assert.Greater(means["jungle"], means["pines"]);
        Assert.Greater(means["pines"], means["fungus"]);
    }

    [Test]
    public void NothingGrowsOnCliffsBeachesWaysWaterOrFields()
    {
        foreach (var (biome, key) in Six)
        {
            var l = Lay(key);
            var g = l.growth;
            foreach (var (tree, growth) in Trees(l))
            {
                var at = tree.Local;
                var ground = g.GroundAt(at);
                string where = $"{biome} {growth.name} at {at}: {ground}";
                Assert.AreNotEqual(IslandGround.Cliff, ground, where);
                Assert.AreNotEqual(IslandGround.Road, ground, where);
                Assert.AreNotEqual(IslandGround.River, ground, where);
                Assert.AreNotEqual(IslandGround.Lake, ground, where);
                Assert.Greater(g.Height(at), 0f, where);
                if (growth.role == GrowthRole.Shore) Assert.AreEqual(IslandGround.Beach, ground, where);
                else Assert.AreNotEqual(IslandGround.Beach, ground, where);
                if (growth.role == GrowthRole.Hedge) Assert.AreEqual(IslandGround.Field, ground, where);
                else Assert.AreNotEqual(IslandGround.Field, ground, where);
                foreach (var w in l.island.shape.ways)
                    if (w.kind != WayKind.Bridge && w.Near(at)) Assert.Greater(w.Nearest(at, out _), w.halfWidth, where + " on a " + w.kind);
                Assert.Greater(g.trail.From(at), growth.role == GrowthRole.Canopy || growth.role == GrowthRole.Lone ? IslandGrowth.TrailClear * 0.99f : 0f, where + " on the trail");
            }
            foreach (var (palm, growth) in Palms(l))
            {
                var ground = g.GroundAt(palm.Foot);
                Assert.IsTrue(ground == IslandGround.Low || ground == IslandGround.Mid, $"{biome} palm at {palm.Foot}: {ground}");
            }
        }
    }

    [Test]
    public void TheTrailWalksFromALandingToTheBestViewWithTheSeaInSight()
    {
        foreach (var (biome, key) in Six)
        {
            var l = Lay(key);
            var g = l.growth;
            var tr = g.trail;
            string line = $"{biome}: {tr.length:0} m ({tr.points.Count} points) from {tr.landing} to {tr.view} ({g.Height(tr.view):0} m up of {l.island.shape.recipe.peak:0}), steepest {tr.steepest:0.00} drawn at {tr.steepestAt}, {tr.steepestExact:0.00} exact, lowest {tr.lowest:0.0} m, sea seen on {tr.seaBearings} of {IslandGrowth.SeaBearings} bearings";
            TestContext.Out?.WriteLine(line);
            Assert.Greater(tr.points.Count, 1, line);
            Assert.LessOrEqual(tr.steepest, HillPath.Walkable, line);
            Assert.IsTrue(IslandGrowth.Walkable(tr), line);
            Assert.GreaterOrEqual(tr.lowest, WayFinder.Lowest - 0.05f, line);
            Assert.GreaterOrEqual(tr.seaBearings, IslandGrowth.LeastSeaBearings, line);
            Assert.Greater(g.Height(tr.view), g.Height(tr.landing) + 5f, line);
            foreach (var t in g.Near(tr.view, IslandGrowth.ViewClearing))
                foreach (var tree in t.trees)
                    if (!ForestTrees.Low(tree.kind)) Assert.GreaterOrEqual((tree.Local - tr.view).magnitude, IslandGrowth.ViewClearing, line);
        }
    }

    [Test]
    public void TheSameSeedLaysTheSamePlanInAnyOrder()
    {
        var c = Island(Six[1].key);
        var a = IslandGrowth.For(c.shape, c.sites, WorldSeed, Weather);
        var b = IslandGrowth.For(c.shape, c.sites, WorldSeed, Weather);
        var forward = a.Every();
        var back = new List<GrowthTile>();
        for (int j = b.tiles - 1; j >= 0; j--)
            for (int i = b.tiles - 1; i >= 0; i--) back.Add(b.Tile(i, j));
        foreach (var t in forward)
        {
            var u = b.Tile(t.i, t.j);
            Assert.AreEqual(t.trees.Count, u.trees.Count, $"tile {t.i},{t.j}");
            for (int k = 0; k < t.trees.Count; k++)
            {
                Assert.AreEqual(t.trees[k].foot, u.trees[k].foot);
                Assert.AreEqual(t.trees[k].height, u.trees[k].height);
                Assert.AreEqual(t.treeGrowth[k], u.treeGrowth[k]);
            }
            Assert.AreEqual(t.palms.Count, u.palms.Count);
            CollectionAssert.AreEqual(t.grass, u.grass);
        }
        Assert.AreEqual(a.trail.points.Count, b.trail.points.Count);
    }

    [Test]
    public void OneIslandFromAbove()
    {
        foreach (var key in new[] { Six[0].key, Six[1].key })
        {
            var l = Lay(key);
            TestContext.Out?.WriteLine(Picture(l.growth, 110));
        }
    }

    public static string Picture(IslandGrowth g, int wide)
    {
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        for (float y = -g.reach; y < g.reach; y += 8f)
            for (float x = -g.reach; x < g.reach; x += 8f)
                if (g.Height(new Vector2(x, y)) > 0f)
                {
                    lo = Vector2.Min(lo, new Vector2(x, y));
                    hi = Vector2.Max(hi, new Vector2(x, y));
                }
        lo -= new Vector2(24f, 24f);
        hi += new Vector2(24f, 24f);
        float cell = (hi.x - lo.x) / wide, tall = cell * 2f;
        int rows = Mathf.CeilToInt((hi.y - lo.y) / tall);
        var chars = new char[rows, wide];
        var weight = new int[rows, wide];
        void Mark(Vector2 p, char c, int w)
        {
            int x = Mathf.FloorToInt((p.x - lo.x) / cell), y = Mathf.FloorToInt((hi.y - p.y) / tall);
            if (x < 0 || y < 0 || x >= wide || y >= rows || weight[y, x] >= w) return;
            chars[y, x] = c;
            weight[y, x] = w;
        }
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < wide; x++)
            {
                var p = new Vector2(lo.x + (x + 0.5f) * cell, hi.y - (y + 0.5f) * tall);
                float h = g.Height(p);
                char c = h < 0f ? '~' : ' ';
                if (h >= 0f)
                    switch (g.GroundAt(p))
                    {
                        case IslandGround.Beach: c = '.'; break;
                        case IslandGround.Cliff: c = '^'; break;
                        case IslandGround.Road: c = '='; break;
                        case IslandGround.River:
                        case IslandGround.Lake: c = 'w'; break;
                        case IslandGround.Field: c = '#'; break;
                        default: c = ','; break;
                    }
                chars[y, x] = c;
            }
        foreach (var t in g.Every())
        {
            for (int gy = 0; gy < IslandGrowth.GrassCells; gy++)
                for (int gx = 0; gx < IslandGrowth.GrassCells; gx++)
                    if (t.grass[gy * IslandGrowth.GrassCells + gx] > 128) Mark(t.min + new Vector2((gx + 0.5f) * IslandGrowth.GrassCell, (gy + 0.5f) * IslandGrowth.GrassCell), '"', 2);
            for (int k = 0; k < t.trees.Count; k++)
            {
                var role = g.growths[t.treeGrowth[k]].role;
                if (role == GrowthRole.Canopy) Mark(t.trees[k].Local, 'T', 4);
                else if (role == GrowthRole.Lone) Mark(t.trees[k].Local, 't', 4);
                else if (role == GrowthRole.Hedge) Mark(t.trees[k].Local, 'h', 3);
                else Mark(t.trees[k].Local, 'b', 1);
            }
            foreach (var palm in t.palms) Mark(palm.Foot, 'P', 4);
        }
        foreach (var w in g.shape.ways)
            for (int k = 1; k < w.points.Count; k++)
                for (float s = 0f; s <= 1f; s += 0.1f) Mark(Vector2.Lerp(new Vector2(w.points[k - 1].x, w.points[k - 1].z), new Vector2(w.points[k].x, w.points[k].z), s), w.kind == WayKind.Track ? '-' : '=', 3);
        if (g.sites != null)
            foreach (var s in g.sites.sites) Mark(s.at, '@', 6);
        if (g.trail != null)
        {
            for (int k = 1; k < g.trail.points.Count; k++)
            {
                var a = new Vector2(g.trail.points[k - 1].x, g.trail.points[k - 1].z);
                var b = new Vector2(g.trail.points[k].x, g.trail.points[k].z);
                for (float s = 0f; s <= 1f; s += 0.1f) Mark(Vector2.Lerp(a, b, s), '*', 5);
            }
            Mark(g.trail.landing, 'L', 6);
            Mark(g.trail.view, 'V', 6);
        }
        var text = new System.Text.StringBuilder();
        text.AppendLine($"{g.shape.recipe.Line()}: north up, a character {cell:0} m across and {tall:0} m down. ~ sea, . beach, ^ cliff, = way, - track, w river or lake, # field, , open ground, \" grass, b undergrowth or ground plant, h hedge, T forest tree, t lone tree, P palm, @ a site, * trail, L landing, V view");
        for (int y = 0; y < rows; y++)
        {
            var row = new char[wide];
            for (int x = 0; x < wide; x++) row[x] = chars[y, x];
            text.AppendLine(new string(row).TrimEnd());
        }
        return text.ToString();
    }
}
