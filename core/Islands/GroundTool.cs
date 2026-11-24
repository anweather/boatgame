// The island tool's ground check (K02): a made island's ground read the way raising reads it, exactly or from its tiles of the ground mesh's cells, and how far the two differ, so the cost and the error of the tiles are seen without Unity.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class GroundTool
{
    public static void Run(int seed, string mode, int passes)
    {
        var placed = IslandLayout.All(seed, new List<Vector3>());
        var ws = WorldSites.Make(seed, placed);
        var city = placed.First(p => ws.GrantOf(p) == SiteGrant.City);
        var shape = IslandMaker.Fitted(city.recipe, out _);
        IslandMaker.Settle(shape, SiteGrant.City);
        var plan = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        int n = plan.GridPoints(out float step);
        var ground = new MadeGround(shape, plan.half, step);
        float reach = shape.recipe.LandReach;
        int Side = n;
        float reachOf = plan.half;
        double sum = 0;
        for (int pass = 0; pass < passes; pass++)
            for (int y = 0; y < Side; y++)
                for (int x = 0; x < Side; x++)
                {
                    var p = new Vector2(-reachOf + x * step, -reachOf + y * step);
                    sum += mode == "exact" ? ground.Exactly(p, out _, out _, out _) : ground.Shape(p, out _, out _, out _);
                }
        Console.WriteLine($"{shape.recipe.Line()}, {shape.ways.Count} ways, {shape.works.Count} earthworks; {passes} x {Side * Side} reads {mode} on the mesh's grid ({step:0.0} m); {ground.TilesMade} tiles; sum {sum:0}");
        if (mode != "error") return;
        var errors = new List<float>();
        var onWays = new List<float>();
        for (int k = 0; k < 40000; k++)
        {
            var p = new Vector2((Seeded.Unit(seed, k, 1) * 2f - 1f) * reach, (Seeded.Unit(seed, k, 2) * 2f - 1f) * reach);
            float exact = ground.Exactly(p, out _, out _, out _), grid = ground.Shape(p, out _, out _, out _);
            if (exact <= 0f) continue;
            float e = Mathf.Abs(exact - grid);
            errors.Add(e);
            if (shape.ways.Any(w => w.On(p))) onWays.Add(e);
        }
        errors.Sort();
        onWays.Sort();
        Console.WriteLine($"on land, |tiles - exact|: median {errors[errors.Count / 2] * 100f:0.0} cm, 99th {errors[errors.Count * 99 / 100] * 100f:0} cm, most {errors[^1]:0.00} m; on ways ({onWays.Count}): median {onWays[onWays.Count / 2] * 100f:0.0} cm, 99th {onWays[onWays.Count * 99 / 100] * 100f:0} cm");
    }
}
