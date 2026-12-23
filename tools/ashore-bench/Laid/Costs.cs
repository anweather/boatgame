// What an island's plants cost to draw: the triangles of everything standing within a turn of the head at a place, near (30 m), middle (300 m) and far, each at the level its distance shows, the dearest of twelve ways looked; for the home island as raised today and any made island.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Costs
{
    public static List<Stand> Home(int seed, out IslandPlan plan, out RaisedIsland island)
    {
        IslandWorld.Current.GrowHome(true);
        plan = IslandPlan.Home(seed);
        island = new RaisedIsland(plan, seed);
        List<ForestTrees.Tree> trees = null;
        foreach (var step in RaisingStep.ByMake)
        {
            if (step.MakeOrder >= 40 && trees == null)
            {
                trees = GrownForest.Place(plan, island.heights, island.n, island.step);
                foreach (var t in trees) if (!ForestTrees.Low(t.kind)) island.standing.Add(new Vector2(t.foot.x, t.foot.z));
            }
            step.Make(island);
        }
        var stands = Stands.Today(island);
        foreach (var kind in trees.GroupBy(t => t.kind))
        {
            bool low = ForestTrees.Low(kind.Key);
            var stand = new Stand("Forest " + kind.Key, (ForestShapes.Of(kind.Key, true), low ? TreeLevels.ShrubWholeTo : TreeLevels.ForestWholeTo), (ForestShapes.Of(kind.Key, false), low ? TreeLevels.LowGrowthTo : 1e9f)) { shadow = !low, leaves = LeafGrowth.Of(kind.Key) };
            foreach (var t in kind)
            {
                ForestShapes.Stand(t, Vector2.zero, out var at, out var turn, out var size);
                stand.places.Add(Matrix4x4.TRS(at, turn, size));
            }
            stands.Add(stand);
        }
        return stands;
    }

    public static (float near, float middle, float far) At(List<Stand> stands, Vector3 eye, float fov, float aspect)
    {
        const int ways = 12;
        var sums = new float[ways, 3];
        float half = Mathf.Atan(Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) * aspect);
        foreach (var s in stands)
            foreach (var m in s.places)
            {
                var off = new Vector2(m.m03 - eye.x, m.m23 - eye.z);
                float away = new Vector3(off.x, m.m13 - eye.y, off.y).magnitude;
                int l = s.levels.FindIndex(x => away < x.to);
                if (l < 0) continue;
                float turn = Mathf.Atan2(off.x, off.y);
                int band = away < 30f ? 0 : away < 300f ? 1 : 2;
                for (int w = 0; w < ways; w++)
                {
                    float d = Mathf.Abs(Mathf.Repeat(turn - w * 2f * Mathf.PI / ways + Mathf.PI, 2f * Mathf.PI) - Mathf.PI);
                    if (d < half || away < 4f) sums[w, band] += s.levels[l].shape.Tris;
                }
            }
        int best = Enumerable.Range(0, ways).OrderByDescending(w => sums[w, 0] + sums[w, 1] + sums[w, 2]).First();
        return (sums[best, 0], sums[best, 1], sums[best, 2]);
    }

    public static void IslandSaid(int seed, int key, bool plants)
    {
        IslandPlantsSwitch.On = plants;
        MadeIslands.Stop();
        var source = MadeIslands.Use();
        source.Only = key;
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        var island = new RaisedIsland(into[0], seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var ground = (MadeGround)into[0].made;
        var growth = IslandGrowth.For(ground.shape, source.SitesOf(seed, key), seed, GroundLayers.WeatherFrom(seed), ground);
        var stands = Stands.Today(island);
        var eyes = new Eyes(into[0], growth, island, stands, new Vector3(-1f, 0f, 0f));
        var most = new float[4];
        foreach (string eye in new[] { "landing", "in100", "wood", "top", "far" })
        {
            var c = At(stands, eyes.Of(eye).eye, 60f, 16f / 9f);
            most[0] = Mathf.Max(most[0], c.near);
            most[1] = Mathf.Max(most[1], c.middle);
            most[2] = Mathf.Max(most[2], c.far);
            most[3] = Mathf.Max(most[3], c.near + c.middle + c.far);
        }
        Console.WriteLine($"{placed.recipe.biome.id}\t{(plants ? "planted" : "today")}\t{stands.Sum(s => s.places.Count)}\t{most[0] / 1000f:0}k\t{most[1] / 1000f:0}k\t{most[2] / 1000f:0}k\t{most[3] / 1000f:0}k");
    }

    public static void HomeSaid(int seed)
    {
        var stands = Home(seed, out var plan, out var island);
        Console.WriteLine($"home: {stands.Sum(s => s.places.Count)} plants; ground {island.n} x {island.n} points");
        var middle = plan.village - plan.centre;
        var places = new List<(string, Vector2)> { ("the village", middle), ("the dock side", middle + plan.villageWay * 40f), ("behind the village", middle - plan.villageWay * 60f), ("up the slope", middle - plan.villageWay * 160f), ("the forest", middle - plan.villageWay * 320f), ("the hill path's top", plan.path != null ? plan.path.Top - plan.centre : middle) };
        foreach (var (name, p) in places) Said(name, stands, island, plan, p);
        foreach (var s in stands.OrderByDescending(s => s.places.Count).Take(14)) Console.WriteLine($"  {s.name}: {s.places.Count}, triangles {string.Join(", ", s.levels.Select(l => l.shape.Tris))}");
    }

    public static void Said(string name, List<Stand> stands, RaisedIsland island, IslandPlan plan, Vector2 p)
    {
        var eye = new Vector3(p.x, BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, p) + 1.65f, p.y);
        var c = At(stands, eye, 60f, 16f / 9f);
        Console.WriteLine($"  {name}: near {c.near / 1000f:0}k, middle {c.middle / 1000f:0}k, far {c.far / 1000f:0}k, all {(c.near + c.middle + c.far) / 1000f:0}k");
    }
}
