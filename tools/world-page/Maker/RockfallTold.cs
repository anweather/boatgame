// The rock that has come down from an island's cliffs, asked of the game's own broken cliffs (BrokenCliffs): how much of it lies fresh (nothing grown on it yet) and how much old, and where the most of the fresh lies. The trees' own places are not known here, so a heap that a tree keeps off is counted.
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class RockfallTold
{
    const float Every = 4f, Lies = 0.4f, Clump = 40f;

    static readonly Dictionary<string, WallPiece[]> walls = new();

    public static void Walls(string rock, byte[] file)
    {
        walls[rock] = WallSets.Read(new MemoryStream(file));
        foreach (var p in walls[rock]) p.cut = WallSets.CutOf(rock);
        if (rock != RockKind.Basalt.name) return;
        walls[WallSets.Columns] = WallSets.Read(new MemoryStream(file));
        foreach (var p in walls[WallSets.Columns]) p.cut = WallSets.CutOf(WallSets.Columns);
    }

    public static string Of(WorldHeld world, int key)
    {
        var p = world.byKey[key];
        var o = new Said().Open().Of("key", key);
        var (shape, sites) = IslandsKept.Settled(world.seed, p.key, p.recipe, world.sites.GrantOf(p), world.sites.OrderOf(p));
        if (sites.city != null) return o.Of("fresh", 0).Of("old", 0).Close().ToString();
        var plan = MadeIslands.Outline(p);
        int n = plan.GridPoints(out float step);
        var ground = new MadeGround(shape, plan.half, step);
        var heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = shape.Height(new Vector2(k % n * step - plan.half, k / n * step - plan.half));
        var none = new List<Vector2>();
        var kept = CliffsKept.Of(ground, ground, sites, none, none, null, n, step);
        var cliffs = new BrokenCliffs(heights, n, step, plan.half, p.recipe.seed, walls[world.Rock(p)], kept);
        if (!cliffs.Any) return o.Of("fresh", 0).Of("old", 0).Close().ToString();
        float fresh = 0f, old = 0f, most = 0f;
        var clumps = new Dictionary<Vector2Int, float>();
        for (float z = -plan.half + Every; z < plan.half; z += Every)
            for (float x = -plan.half + Every; x < plan.half; x += Every)
            {
                float over = cliffs.Heap(x, z) - cliffs.Drawn(x, z);
                if (over < Lies || cliffs.Drawn(x, z) < -1f) continue;
                if (cliffs.Grown(x, z))
                {
                    old += Every * Every;
                    continue;
                }
                fresh += Every * Every;
                var clump = new Vector2Int(Mathf.FloorToInt(x / Clump), Mathf.FloorToInt(z / Clump));
                clumps.TryGetValue(clump, out float has);
                clumps[clump] = has + over * Every * Every;
            }
        var at = Vector2.zero;
        foreach (var (clump, has) in clumps)
            if (has > most)
            {
                most = has;
                at = (new Vector2(clump.x, clump.y) + Vector2.one * 0.5f) * Clump;
            }
        o.Of("fresh", fresh).Of("old", old);
        if (fresh > 0f) o.Of("x", p.centre.x + at.x).Of("z", p.centre.y + at.y).Of("heap", most);
        return o.Close().ToString();
    }
}
