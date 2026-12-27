// `islands reef-settles <seed> [<how many other islands>]`: how often a patch of reef is grown before no bed in it is guessed any more (ReefGrowing.Guess, the way it is grown in play), on beds as the game has them: the drawn ground of home, the starting cay and the nearest other islands with a reef, and their rocks. A line an island: its patches, the rounds, the beds cast, the time a worker takes, and how long the patches round one eye over the reef take at 60 frames a second, where a round's beds are cast in the frame it is found grown and the next round begins in the same one.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

[PlaceTool("reef-settles")]
public static class ReefSettlesTool
{
    const float Patch = 28f, Within = 70f, Thick = 0.85f, Frame = 1f / 60f;

    sealed class Ground
    {
        readonly IslandPlan plan;
        readonly float[] heights;
        readonly int n;
        readonly float step;
        readonly IslandRocks.Made rocks;
        readonly Dictionary<(int, int), List<int>> under = new();

        public Ground(IslandPlan plan)
        {
            this.plan = plan;
            heights = BeachPlants.Heights(plan, out n, out step);
            rocks = IslandRocks.Build(plan, heights, n, step, null);
            for (int t = 0; rocks.tris != null && t < rocks.tris.Length; t += 3)
            {
                Vector3 a = rocks.verts[rocks.tris[t]], b = rocks.verts[rocks.tris[t + 1]], c = rocks.verts[rocks.tris[t + 2]];
                for (int i = Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x))); i <= Mathf.FloorToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))); i++)
                    for (int j = Mathf.FloorToInt(Mathf.Min(a.z, Mathf.Min(b.z, c.z))); j <= Mathf.FloorToInt(Mathf.Max(a.z, Mathf.Max(b.z, c.z))); j++)
                    {
                        if (!under.TryGetValue((i, j), out var here)) under[(i, j)] = here = new List<int>();
                        here.Add(t);
                    }
            }
        }

        public float At(Vector2 xz)
        {
            var p = xz - plan.centre;
            float most = BeachPlants.GroundAt(heights, n, step, plan.half, p);
            if (Mathf.Abs(p.x) >= plan.half || Mathf.Abs(p.y) >= plan.half || most < -26f) most = ReefGrowing.NoBed;
            if (!under.TryGetValue((Mathf.FloorToInt(p.x), Mathf.FloorToInt(p.y)), out var here)) return most;
            foreach (int t in here)
            {
                Vector3 a = rocks.verts[rocks.tris[t]], b = rocks.verts[rocks.tris[t + 1]], c = rocks.verts[rocks.tris[t + 2]];
                float area = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
                if (Mathf.Abs(area) < 1e-9f) continue;
                float v = ((p.x - a.x) * (c.z - a.z) - (c.x - a.x) * (p.y - a.z)) / area, w = ((b.x - a.x) * (p.y - a.z) - (p.x - a.x) * (b.z - a.z)) / area;
                if (v >= 0f && w >= 0f && v + w <= 1f && a.y + (b.y - a.y) * v + (c.y - a.y) * w is var y && y <= 4f) most = Mathf.Max(most, y);
            }
            return most;
        }
    }

    struct Grown
    {
        public Vector2 middle;
        public int rounds, beds, points;
        public double worker, longest;
        public int frames;
    }

    static Grown Settled(IslandPlan plan, Ground ground, int x, int z, ReefShape shape)
    {
        var corner = Laying.PatchCorner(plan, Patch, x, z);
        var growing = new ReefGrowing(plan, corner, Patch, Thick, x, z);
        var one = new Grown { middle = corner + Vector2.one * (Patch * 0.5f) };
        for (bool done = false; !done && one.rounds < 1000;)
        {
            var clock = Stopwatch.StartNew();
            done = growing.Guess(shape);
            double took = clock.Elapsed.TotalMilliseconds;
            one.rounds++;
            one.worker += took;
            one.longest = Math.Max(one.longest, took);
            one.frames += Math.Max(1, (int)Math.Ceiling(took * 0.001 / Frame));
            one.beds += growing.guessed.Count;
            foreach (var xz in growing.guessed) growing.Found(xz, ground.At(xz));
        }
        one.points = shape.verts.Count;
        return one;
    }

    static bool Told(string name, IslandPlan plan)
    {
        var ground = new Ground(plan);
        var shape = new ReefShape(0);
        Laying.Patches(plan, Patch, 20f, out int x0, out int x1, out int z0, out int z1);
        var all = new List<Grown>();
        Settled(plan, ground, x0, z0, shape);
        for (int z = z0; z <= z1; z++)
            for (int x = x0; x <= x1; x++) all.Add(Settled(plan, ground, x, z, shape));
        var reef = all.Where(g => g.points > 0).ToList();
        if (reef.Count == 0) return false;
        var eye = reef.OrderByDescending(g => reef.Count(o => (o.middle - g.middle).magnitude < Within)).First().middle;
        var round = all.Where(g => (g.middle - eye).magnitude <= Within + Patch).OrderBy(g => (g.middle - eye).magnitude).ToList();
        var rounds = reef.Select(g => g.rounds).OrderBy(r => r).ToList();
        Console.WriteLine($"{name}: {reef.Count} patches with a reef of {all.Count}; rounds {rounds[rounds.Count / 2]} in the middle, {rounds[rounds.Count * 9 / 10]} at nine in ten, {rounds[^1]} at most; {reef.Average(g => g.beds):0} beds cast a patch; a worker {reef.Average(g => g.worker):0.0} ms a patch, {reef.Max(g => g.worker):0} at most, {all.Max(g => g.longest):0.0} the longest round; round one eye {round.Count} patches, {round.Sum(g => g.frames) * Frame:0.0} s till the last, {round.Take(9).Sum(g => g.frames) * Frame:0.0} s for the nearest nine");
        return true;
    }

    public static int Run(string[] args)
    {
        int seed = args.Length > 1 ? int.Parse(args[1]) : 1, others = args.Length > 2 ? int.Parse(args[2]) : 5;
        var world = new IslandWorld();
        var source = MadeIslands.Use(world);
        Told("home", IslandPlan.MakeHome(seed, false, true));
        Told("the starting cay", IslandPlan.Wreck(seed));
        foreach (var placed in IslandLayout.All(seed, world.HandMade(seed)).OrderBy(p => World.Distance(p.centre, World.HomeCentre)))
        {
            if (others == 0) break;
            source.Only = placed.key;
            var found = new List<IslandPlan>();
            source.In(seed, placed.i, placed.j, found);
            if (found.Count > 0 && Told($"{placed.recipe.biome.id} {placed.key}", found[0])) others--;
        }
        return 0;
    }
}
