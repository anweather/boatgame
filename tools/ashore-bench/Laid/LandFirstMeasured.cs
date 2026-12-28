// The great cities of a world measured with -land-first and without (#1794): `ashorelaid.dll land-first <world> <theme or all> [-land-first]` says the seconds a world takes to lay and each city's island to settle, what the city has, how big its kept file is and how long it takes to write and read. Read by a person beside the same run without the flag.
using System;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public static class LandFirstMeasured
{
    public static void Said(int world, string kind)
    {
        var clock = Stopwatch.StartNew();
        for (int k = 0; k < 2; k++)
        {
            clock.Restart();
            IslandWorld.Use(new IslandWorld());
            WorldSites.Make(world, IslandLayout.All(world, IslandWorld.Current.HandMade(world)));
            Console.WriteLine($"world {world}, time {k + 1}: laid in {clock.Elapsed.TotalSeconds:0.00} s");
        }
        var placed = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
        var sites = WorldSites.Make(world, placed);
        foreach (int key in sites.cityKeys)
            if (kind == "all" || sites.ThemeOf(key).id == kind) One(sites, placed.First(p => p.key == key), clock);
        Console.WriteLine($"choices: {ChoicesKept.LastRefusal ?? "nothing refused"}");
    }

    static void One(WorldSites sites, PlacedIsland p, Stopwatch clock)
    {
        for (int k = 0; k < 2; k++)
        {
            clock.Restart();
            long before = GC.GetTotalMemory(true);
            var from = clock.Elapsed;
            var shape = IslandMaker.Fitted(p.recipe, out _);
            var made = IslandMaker.Settle(shape, sites.GrantOf(p), sites.OrderOf(p));
            Console.WriteLine($"{sites.ThemeOf(p.key).id}, key {p.key}, {World.Distance(p.centre, World.HomeCentre) / 1000f:0.0} km from home, time {k + 1}: settled in {(clock.Elapsed - from).TotalSeconds:0.00} s, held in {(GC.GetTotalMemory(true) - before) / 1048576f:0.0} MB");
            if (k == 0) continue;
            Has(shape, made, p);
            Afar(shape, p.recipe);
            clock.Restart();
            var bytes = IslandsKept.Bytes("measured", shape, made);
            double wrote = clock.Elapsed.TotalSeconds;
            clock.Restart();
            bool read = IslandsKept.FromBytes("measured", bytes, out _);
            Console.WriteLine($"  kept in {bytes.Length / 1048576f:0.0} MB, written in {wrote:0.00} s, read in {clock.Elapsed.TotalSeconds:0.00} s ({read})");
        }
    }

    static void Afar(IslandShape shape, IslandRecipe recipe)
    {
        var bare = IslandMaker.Fitted(recipe, out _);
        float r = recipe.Reach, seam = 0f, sum = 0f, worst = 0f, sea = 0f;
        int n = 0, coast = 0;
        var at = Vector2.zero;
        for (float x = -r; x <= r; x += 12f)
            for (float y = -r; y <= r; y += 12f)
            {
                var p = new Vector2(x, y);
                float a = bare.Height(p), b = shape.Height(p);
                if (shape.worn != null && shape.worn.Holds(p) != shape.worn.Holds(p + new Vector2(12f, 0f)))
                    for (float s = 0f; s < 12f; s += 0.5f)
                        if (shape.worn.Holds(p + new Vector2(s, 0f)) != shape.worn.Holds(p + new Vector2(s + 0.5f, 0f))) seam = Mathf.Max(seam, Mathf.Abs(shape.Height(p + new Vector2(s, 0f)) - shape.Height(p + new Vector2(s + 0.5f, 0f))));
                if (a > 0f != b > 0f) coast++;
                if (a <= 0f && b <= 0f && Mathf.Abs(a - b) > sea) sea = Mathf.Abs(a - b);
                if (a <= 0f && b <= 0f) continue;
                n++;
                sum += Mathf.Abs(a - b);
                if (Mathf.Abs(a - b) > worst) (worst, at) = (Mathf.Abs(a - b), p);
            }
        Console.WriteLine($"  beside the hills seen from afar: {sum / Mathf.Max(1, n):0.0} m on the average, {worst:0.0} m at {at}; land in one and sea in the other on {coast * 144} m2; the sea's floor up to {sea:0.0} m; the edge of the worn land {seam:0.00} m in half a metre");
    }

    static void Has(IslandShape shape, IslandSites made, PlacedIsland p)
    {
        var c = made.city;
        Console.WriteLine($"  {(shape.worn != null ? "land first" : "today's planner")}: {c.name}, {c.Houses} homes{string.Concat(c.quarters.Where(q => !Districts.Kinds.Contains(q.name) && c.plots.Exists(p => p.quarter == q.name)).Select(q => $", the town of {q.name} {(q.at - c.market).magnitude:0} m off at {q.at.x:0}:{q.at.y:0} with {c.plots.Count(p => p.quarter == q.name)} buildings"))}{string.Concat(c.absent.Select(a => $" ({a})"))}, {c.streets.Count} streets, {c.signs.Count} signs, {c.waterfront.Count} quays, open {string.Join(", ", c.open.GroupBy(o => o.use).Select(g => $"{g.Count()} {g.Key}"))}; land {CityIslands.LandOf(shape.recipe, shape) / 1e6f:0.00} km2, reach {shape.recipe.Reach:0} m; {shape.ways.Count} ways, {shape.hinterland?.villages.Count} villages, {shape.hinterland?.plots.Count} fields; sites {string.Join(", ", made.sites.Select(s => s.type.id))}");
        Console.WriteLine($"  island at {p.centre}; quay {c.quay}, seaward {c.seaward}, market {c.market}, great house {c.great?.at}; slip {c.slip?.head} to {c.slip?.foot}, {(c.slip == null ? "none" : c.slip.Holds ? "a ship gets out" : "NO WAY OUT")}, {(c.shipyard == null ? 0f : (c.shipyard.at - c.quay).magnitude):0} m from the landing; wall {c.wall?.none ?? $"{c.wall?.Length:0} m, {shape.worn?.bank?.Cells ?? 0} m2 of bank"}");
    }
}
