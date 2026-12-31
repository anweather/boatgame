// The woods an island wears from afar against those it ends with, as numbers: `ashorelaid.dll far-woods - <seed> <key>,<key> - --plants --cut-leaves --cliffs --layers [--old-land]` says for each island how many trees stand on it once it is raised, how many its first far shapes and its last one stand in, how many of these are one of the island's own, the far shapes' triangles and corners, and how long the worker takes for each.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

public static class FarWoodsSaid
{
    const float Same = 0.6f;
    const int Rounds = 5;

    static int Matched(List<PlantedCrowns.Crown> far, List<Vector2> near) => far.Count(c => near.Any(p => (p - c.at).magnitude < Same + 0.35f * c.high * 0.3f));

    public static void Said(int seed, IEnumerable<int> keys, bool where)
    {
        IslandPlantsSwitch.On = CutLeaves.On = true;
        IslandFar.Own = HomeFar.OrTheDoors;
        var source = MadeIslands.Use();
        var all = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        Console.WriteLine("island\tshape\ttrees\tthe island's own\tof the island's\ttriangles\tcorners\tcrowns ms\tboulders ms\tfar shape and both ms");
        foreach (int key in keys)
        {
            var placed = all.First(p => p.key == key);
            source.Only = key;
            var into = new List<IslandPlan>();
            source.In(seed, placed.i, placed.j, into);
            var island = new RaisedIsland(into[0], seed);
            foreach (var step in RaisingStep.ByMake) step.Make(island);
            var near = island.Of<IslandPlantsStep.Made>().planting.pieces.Where(p => PlantedCrowns.Leaf(p.kind).a > 0f).Select(p => p.Local).ToList();
            string name = $"{placed.recipe.biome.id} {key} r{placed.recipe.radius:0}";
            foreach (var (what, make) in new (string, Func<IslandPlan>)[] { ("from 25 km", () => Wooded(MadeIslands.OwnFarOf(placed, source.SettledOf(seed, placed).shape), seed, source.SettledOf(seed, placed).sites)), ("within 5 km", () => FirstSeen(source, placed, seed)), ("at the end", () => source.WholeOf(seed, placed)) })
            {
                var plans = Enumerable.Range(0, Rounds).Select(_ => make()).ToList();
                var clock = Stopwatch.StartNew();
                double Least(Action<IslandPlan> work) => plans.Min(p =>
                {
                    clock.Restart();
                    work(p);
                    return clock.Elapsed.TotalMilliseconds;
                });
                List<PlantedCrowns.Crown> crowns = null;
                double laid = Least(p =>
                {
                    CliffsHanded.LookedAtFromAfar(p, seed);
                    crowns = PlantedCrowns.Of(p);
                }), stones = Least(p => BouldersAfar.Of(p, crowns.ConvertAll(c => c.at)));
                ForestFar.Shape shape = null;
                double made = Least(p => shape = IslandFar.For(new IslandSeen(p), seed));
                Console.WriteLine($"{name}\t{what}\t{crowns.Count}\t{near.Count}\t{Matched(crowns, near)}\t{shape.tris.Length / 3}\t{shape.Packed().verts.Length}\t{laid:0.0}\t{stones:0.0}\t{made:0.0}");
                if (where) foreach (var c in crowns) Console.WriteLine($"  {c.at.x:0.0} {c.at.y:0.0} {c.foot:0.0} {near.Any(p => (p - c.at).magnitude < 3f)}");
            }
            double looked = Enumerable.Range(0, Rounds).Min(_ =>
            {
                var early = MadeIslands.CoarseOf(placed, source.SettledOf(seed, placed).shape);
                early.rockAfar = new RockAsked();
                var clock = Stopwatch.StartNew();
                CliffsHanded.LookedAtFromAfar(early, seed);
                return clock.Elapsed.TotalMilliseconds;
            });
            var making = Stopwatch.StartNew();
            var stood = new RaisedIsland(source.WholeOf(seed, placed), seed);
            foreach (var step in RaisingStep.ByMake) step.Make(stood);
            Console.WriteLine($"{name}\tits broken rock looked at from afar, once: {looked:0} ms; the island itself made: {making.Elapsed.TotalMilliseconds:0} ms");
        }
    }

    public static IslandPlan FirstSeen(MadeIslands source, PlacedIsland placed, int seed)
    {
        var (shape, sites) = source.SettledOf(seed, placed);
        var plan = Wooded(MadeIslands.CoarseOf(placed, shape), seed, sites);
        plan.rockAfar = new RockAsked();
        CliffsHanded.LookedAtFromAfar(plan, seed);
        return plan;
    }

    static IslandPlan Wooded(IslandPlan plan, int seed, IslandSites sites)
    {
        var ground = (MadeGround)plan.made;
        IslandPlantsHanded.FillFromAfar(plan, ground.shape, seed, ground, sites);
        return plan;
    }
}
