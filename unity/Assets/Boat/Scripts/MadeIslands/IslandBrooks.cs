// The small streams of the ordinary islands as brooks (#1819, -gravel-streams): each line the island maker let water run down is asked for the lowest line of the ground beside it (BrookFlow, BrookLines), given the width of what drains into it (Brook), and the island's ground wrapped in a BrookGround. An island made land first keeps its own streams, a worn gorge (-worn-gorges) its own water, and a line that a river already runs along (IslandRivers) is left to it. Where somebody lives, in a city, on worked ground and by a landing the brook runs under the ground; where no brook can lie the old stream's stain is turf.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class IslandBrooks
{
    public const float FromARiver = 14f, AWay = 0.35f, FromALanding = 7f, RunningWater = 5000f, OnWornLand = 9000f, ByALake = 8f, BeforeAll = 1e5f;

    public static BrookGround Of(IslandShape shape, IMadeGround ground, MadeGround maker, int n, float step, float half, PlantedIsland planted = null, Func<Vector2, bool> built = null, BrookFlow flow = null)
    {
        if (shape.Runs != null || shape.rivers.Count == 0 || ground is ILeftByWater { Left: true } and not RiverGround) return null;
        var river = (ground as RiverGround)?.land;
        var hints = HintsOf(shape, river);
        float Height(Vector2 p) => ground.Shape(p, out _, out _, out _);
        flow ??= FlowOf(maker, n, step, half);
        var dry = (ground as RiverGround)?.before ?? ground;
        var homes = (dry is LedgesGround ledges ? ledges.before : dry) as HomesLand;
        var of = new Brook.Land
        {
            ground = Height,
            sand = p => RiverNoise.Ease(0.35f, 0.65f, BrookGround.Sandy(ground, p)),
            way = p => ground.WayAt(p) is { z: > 0f } way && new Vector2(way.x, way.y).magnitude < way.z + AWay || planted != null && planted.FromAWay(p) < AWay,
            lake = p => ground.GroundAt(p) == MadeLook.Lake,
            shut = p => built != null && built(p) || ground.GroundAt(p) == MadeLook.Lake || homes != null && homes.Bare(p) || river != null && river.Grows(p, FromARiver) || planted != null && planted.landings.Exists(l => (l.at - p).magnitude < FromALanding),
        };
        var brooks = new List<Brook>();
        int seed = shape.recipe.seed * 31 + 1819;
        foreach (var line in BrookLines.Along(hints, flow, Height, p => shape.Water is { } held && held.Within(p, ByALake))) brooks.AddRange(Brook.Of(seed + brooks.Count * 101, line, of));
        LongestFirst(brooks, (shape.recipe.Years > 0 ? OnWornLand : RunningWater) - (river?.courses.Sum(c => c.Length) ?? 0f), b => shape.Water is { } held && (held.Within(b.steps[^1].at, ByALake) || held.Within(b.steps[0].at, ByALake)));
        return new BrookGround(ground, new BrookLand(seed, brooks, Height) { biome = shape.recipe.biome.id }, maker);
    }

    public static void LongestFirst(List<Brook> brooks, float most, Func<Brook, bool> atALake = null)
    {
        var kept = new HashSet<Brook>();
        foreach (var brook in brooks.OrderByDescending(b => b.Length + (atALake != null && atALake(b) ? BeforeAll : 0f)).ThenBy(b => b.seed))
        {
            if (most < brook.Length) break;
            most -= brook.Length;
            kept.Add(brook);
        }
        brooks.RemoveAll(b => !kept.Contains(b));
    }

    public static BrookFlow FlowOf(MadeGround maker, int n, float step, float half)
    {
        var heights = new float[n * n];
        GridRows.Each(n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = maker.Shape(new Vector2(i * step - half, j * step - half), out _, out _, out _);
        });
        return new BrookFlow(heights, n, step, half);
    }

    public static bool Runs(IslandShape shape) => shape.Runs == null && shape.rivers.Count > 0;

    static List<List<Vector2>> HintsOf(IslandShape shape, RiverLand river)
    {
        var hints = new List<List<Vector2>>();
        if (StreamRuns.On(shape.rivers.FindAll(r => !GorgeSwitch.Worn(r.plan.HasGorge))) is not { } runs) return hints;
        for (int s = 0; s < runs.first.Length; s++)
        {
            var line = new List<Vector2>();
            for (int k = runs.first[s]; k < (s + 1 < runs.first.Length ? runs.first[s + 1] : runs.Many); k++)
            {
                var at = new Vector2(runs.x[k], runs.z[k]);
                if (river == null || !river.Grows(at, FromARiver)) line.Add(at);
            }
            if (line.Count > BrookLines.Shortest) hints.Add(line);
        }
        return hints;
    }

    public static void Give(IslandPlan plan, IslandShape shape, BrookFlow flow = null)
    {
        if (HomesLand.Under(plan.made) is not { } maker) return;
        int n = plan.GridPoints(out float step);
        if (Of(shape, plan.made, maker, n, step, plan.half, plan.planted, plan.bare, flow) is not { } brooked) return;
        plan.made = brooked;
        if (plan.planted == null) return;
        const int Every = 8;
        foreach (var brook in brooked.land.brooks)
            for (int k = 0; k < brook.steps.Length - 1; k += Every)
            {
                BrookStep a = brook.steps[k], b = brook.steps[Mathf.Min(k + Every, brook.steps.Length - 1)];
                plan.planted.Add(a.at, b.at, Mathf.Max(a.half, b.half) + 0.5f);
            }
    }
}
