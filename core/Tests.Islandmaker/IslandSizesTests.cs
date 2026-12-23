// The islands' sizes (D63): over seeds 1 to 20 the classes hold their shares, archipelagos are a minority of the islands, every city's island but a trade city's has CityIslands.LandLeast of land or more and the cities stand where the sea as first laid put them; no big island's land leaves its square or comes within 250 m of another's or within 400 m of the straight way from home to the nearest city; and a vast island has a landing on more than one side, an anchorage, many hills, ground the sea cannot be seen from, streams that join and run down to the sea, more sites than a large one, and is the same each time; the waters within a raft's reach of home stay as they were laid, and no island within the canoe's reach is taken away but a city's neighbours in its square.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandSizesTests
{
    const int Seeds = 20;

    static readonly Dictionary<int, (List<PlacedIsland> placed, WorldSites sites)> worlds = new();

    static (List<PlacedIsland> placed, WorldSites sites) WorldOf(int seed)
    {
        lock (worlds)
        {
            if (worlds.TryGetValue(seed, out var known)) return known;
            var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
            return worlds[seed] = (placed, WorldSites.Make(seed, placed));
        }
    }

    [Test]
    public void TheClassesHoldTheirShares()
    {
        var counts = new Dictionary<IslandScale, float>();
        float all = 0f, crowded = 0f;
        for (int seed = 1; seed <= Seeds; seed++)
            foreach (var p in WorldOf(seed).placed)
            {
                all++;
                if (p.sea == Seascape.Archipelago) crowded++;
                counts[p.recipe.scale] = counts.TryGetValue(p.recipe.scale, out var n) ? n + 1f : 1f;
            }
        TestContext.Out?.WriteLine($"{all / Seeds:0} islands a world, {100f * crowded / all:0}% in archipelagos; " + string.Join(", ", counts.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value / Seeds:0.0}")));
        Assert.Less(crowded / all, 0.45f, "archipelagos are a minority of the islands");
        Assert.Less((counts[IslandScale.Islet] + counts[IslandScale.Small]) / all, 0.4f);
        Assert.That(counts[IslandScale.Broad] / Seeds, Is.InRange(16f, 24f));
        Assert.That(counts[IslandScale.Vast] / Seeds, Is.InRange(5f, 10f));
        for (int seed = 1; seed <= Seeds; seed++) Assert.GreaterOrEqual(WorldOf(seed).placed.Count(p => p.recipe.scale == IslandScale.Vast), 2, $"seed {seed}");
    }

    [Test]
    public void EveryCitysIslandHasRoomForItsDistrictsAndItsFields()
    {
        for (int seed = 1; seed <= Seeds; seed++)
        {
            var (placed, ws) = WorldOf(seed);
            Assert.AreEqual(WorldSites.Cities, ws.cityKeys.Count);
            foreach (var p in placed.Where(p => ws.cityKeys.Contains(p.key)))
            {
                Assert.IsFalse(p.resized);
                if (CityIslands.Grows(ws.ThemeOf(p))) Assert.GreaterOrEqual(p.recipe.EstimatedLand, CityIslands.LandLeast, $"seed {seed}: {ws.NameOf(p.key)}");
            }
        }
    }

    [Test]
    public void BigIslandsKeepTheirSquareTheirNeighboursAndTheWayToTheNearestCityClear()
    {
        for (int seed = 1; seed <= Seeds; seed++)
        {
            var (placed, ws) = WorldOf(seed);
            var home = World.HomeCentre;
            var port = World.Offset(home, ws.cityKeys.Select(ws.CentreOf).OrderBy(c => World.Distance(c, home)).First());
            foreach (var p in placed.Where(p => p.resized))
            {
                var off = p.centre - WorldSites.Middle(new Vector2Int(p.i, p.j));
                Assert.LessOrEqual(Mathf.Max(Mathf.Abs(off.x), Mathf.Abs(off.y)) + p.recipe.LandReach, IslandRecipe.Square * 0.5f - IslandLayout.Apart * 0.5f + 1f, $"seed {seed}: {p.key}");
                var to = World.Offset(home, p.centre);
                float t = Mathf.Clamp01(Vector2.Dot(to, port) / port.sqrMagnitude);
                Assert.GreaterOrEqual((port * t - to).magnitude, p.recipe.LandReach + IslandSizes.WayClear - 1f, $"seed {seed}: {p.key} on the way from home");
                foreach (var o in placed)
                    if (o != p && World.Distance(o.centre, p.centre) < 2f * IslandRecipe.Square && !o.recipe.Grown)
                        Assert.GreaterOrEqual(World.Distance(o.centre, p.centre), o.recipe.LandReach + p.recipe.LandReach + IslandLayout.Apart - 1f, $"seed {seed}: {p.key} and {o.key}");
            }
        }
    }

    [Test]
    public void TheWatersRoundHomeKeepTheirIslands()
    {
        for (int seed = 1; seed <= Seeds; seed++)
            foreach (var p in WorldOf(seed).placed)
            {
                float d = World.Distance(p.centre, World.HomeCentre);
                if (d < IslandSizes.HomeWaters) Assert.IsFalse(p.resized, $"seed {seed}: {p.key} is within the raft's reach of home");
                if (d < WorldSites.HomeCityWithinKm * 1000f) Assert.AreNotEqual(Seascape.BigLands, IslandLayout.SeaOf(seed, p.i, p.j), $"seed {seed}: {p.key} stands where a cluster would have been a stepping stone");
            }
    }

    [Test]
    public void AVastIslandIsManyHillsAndValleysNotASmallOneStretched([Values("downs", "pines", "bamboo")] string biome)
    {
        var recipe = IslandRecipe.Of(Biomes.Find(biome), 77, IslandScale.Vast);
        var shape = IslandMaker.Fitted(recipe, out _);
        var sites = IslandMaker.Settle(shape, SiteGrant.Great);
        var landings = IslandCheck.Landings(shape);
        Assert.Greater(landings.Count, 1);
        Assert.IsTrue(landings.Exists(a => landings.Exists(b => Mathf.Abs(Mathf.DeltaAngle(a.bearing, b.bearing)) > 90f)), "landings on more than one side");
        Assert.IsNotNull(ShipAccess.Best(shape));
        Assert.IsEmpty(SiteRules.Faults(sites));
        Assert.Greater(sites.Count(SiteTier.Minor), 10);
        Assert.Greater(sites.Count(SiteTier.Major), 3);
        Assert.Greater(shape.ways.Count, 8);

        var streams = shape.Valleys.streams;
        Assert.GreaterOrEqual(streams.Count(s => s.joins >= 0), 2, "streams that join another");
        Assert.GreaterOrEqual(shape.rivers.Count, 5);
        foreach (var river in shape.rivers)
        {
            var bed = river.plan.river;
            for (int k = 1; k < bed.Count; k++) Assert.LessOrEqual(bed[k].bed, bed[k - 1].bed + 1e-3f, "a stream runs down");
        }

        const int Cells = 160;
        float reach = shape.recipe.LandReach + 20f, step = 2f * reach / (Cells - 1);
        var h = new float[Cells * Cells];
        for (int c = 0; c < h.Length; c++) h[c] = shape.Natural(new Vector2(-reach + c % Cells * step, -reach + c / Cells * step));
        int land = h.Count(x => x > 0f), tops = 0, hidden = 0, looked = 0;
        for (int j = 4; j < Cells - 4; j++)
            for (int i = 4; i < Cells - 4; i++)
            {
                int c = j * Cells + i;
                if (h[c] <= 0f) continue;
                bool top = h[c] > 25f;
                for (int dj = -4; dj <= 4 && top; dj++)
                    for (int di = -4; di <= 4 && top; di++) top = (di == 0 && dj == 0) || h[c + dj * Cells + di] < h[c];
                if (top) tops++;
                if (i % 3 != 0 || j % 3 != 0) continue;
                looked++;
                if (!SeesTheSea(h, Cells, step, i, j)) hidden++;
            }
        TestContext.Out?.WriteLine($"{biome}: {land * step * step / 1e4f:0} ha, {tops} hilltops, the sea out of sight from {100f * hidden / looked:0}% of it, {shape.rivers.Count} streams, {streams.Count(s => s.joins >= 0)} joining another, {landings.Count} landings, {sites.sites.Count} sites");
        Assert.Greater(land * step * step, 6000000f);
        Assert.Greater(tops, 8);
        Assert.Greater(hidden / (float)looked, 0.08f, "places the sea cannot be seen from");

        var again = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find(biome), 77, IslandScale.Vast), out _);
        for (int k = 0; k < 200; k++)
        {
            var p = new Vector2(k * 17f - 1700f, 1400f - k * 13f);
            Assert.AreEqual(shape.Natural(p), again.Natural(p));
        }
    }

    static bool SeesTheSea(float[] h, int n, float step, int i, int j)
    {
        float eye = h[j * n + i] + 1.7f;
        for (int a = 0; a < 48; a++)
        {
            float dx = Mathf.Cos(a * Mathf.PI / 24f), dy = Mathf.Sin(a * Mathf.PI / 24f), steepest = float.MinValue;
            for (int t = 1; ; t++)
            {
                int x = Mathf.RoundToInt(i + dx * t), y = Mathf.RoundToInt(j + dy * t);
                if (x < 0 || y < 0 || x >= n || y >= n) break;
                float g = h[y * n + x], s = (Mathf.Max(g, 0f) - eye) / (t * step);
                if (g <= 0f && s > steepest) return true;
                steepest = Mathf.Max(steepest, s);
            }
        }
        return false;
    }
}
