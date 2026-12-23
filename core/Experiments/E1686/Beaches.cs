// The beaches counted (#1686, step 1): every beach of #1280's sixty islands, of as many islands with a reef chosen the same way, of the wreck's cay and of the forest island's cove, and how high the sea stands that comes in to each through the days of its own world: the waves the wind there has raised (CrossingSea), cut by which way the beach faces (Surf.Lee) and by the reef (ShoreField's shelter).
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public sealed class BeachCounted
{
    public string island;
    public int world;
    public float slope;
    public float[] seas;

    public float Usual => Quantile(0.5f);
    public float ShareOver(float height) => seas.Count(s => s >= height) / (float)seas.Length;

    public float Quantile(float q)
    {
        var s = seas.OrderBy(v => v).ToArray();
        return s[(int)(q * (s.Length - 1) + 0.5f)];
    }
}

public static class Beaches
{
    public const float LeastSea = 0.5f, SmallestRadius = 60f;
    public const int PerWorld = 12, Moments = 48, Cells = 241;
    static readonly System.Reflection.FieldInfo MeanToward = typeof(SeaWaves).GetField("meanToward", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
    const double Hours = 7.3, FirstDay = 1.0;

    public static List<BeachCounted> Of(int world)
    {
        PlanFacesFilled.Fill();
        IslandPlan.FocusSeed = world;
        var found = new List<BeachCounted>();
        foreach (bool reef in new[] { false, true })
            foreach (var p in Chosen(world, reef))
            {
                var shape = IslandMaker.Fitted(p.recipe, out _);
                float reach = p.recipe.Reach, step = 2f * reach / (Cells - 1);
                var bed = Bed(shape.Height, reach, step, Cells, reef);
                var ways = Enumerable.Range(0, shape.beachBearings.Length).Select(k => (shape.beachBearings[k], p.recipe.beachArc * 0.3f));
                Count(world, (reef ? "reef " : "open ") + p.recipe.form + " " + p.recipe.scale, p.centre, bed, shape.Height, reach, ways, found);
            }
        foreach (var (name, plan) in new[] { ("wreck's cay", IslandPlan.Wreck(world)), ("forest cove", IslandPlan.Forest(world)) })
        {
            const float step = 2f;
            int n = Mathf.CeilToInt(2f * plan.half / step);
            var bed = Bed(q => plan.Height(q + plan.centre), plan.half, step, n, plan.reefAt > 0f);
            float bearing = name == "forest cove" ? IslandPlan.BearingOf(plan.tall.landing - plan.centre) : IslandPlan.BearingOf(plan.villageWay);
            Count(world, name, plan.centre, bed, q => plan.Height(q + plan.centre), plan.half, new[] { (bearing, 6f) }, found);
        }
        return found;
    }

    public static (int open, int reefed) AllOf(int world)
    {
        PlanFacesFilled.Fill();
        IslandPlan.FocusSeed = world;
        var all = IslandLayout.All(world).Select(p => p.recipe).Where(r => r.radius >= SmallestRadius).ToList();
        return (all.Where(r => r.reef == ReefKind.None).Sum(r => r.beaches), all.Where(r => r.reef != ReefKind.None).Sum(r => r.beaches));
    }

    static IEnumerable<PlacedIsland> Chosen(int world, bool reef)
    {
        var kinds = new HashSet<string>();
        int taken = 0;
        foreach (var p in IslandLayout.All(world).OrderBy(x => Seeded.Unit(world, x.key, 1280 + x.k)))
        {
            var r = p.recipe;
            if (taken >= PerWorld) yield break;
            if (r.Grown || r.reef != ReefKind.None != reef || r.radius < SmallestRadius || !kinds.Add(r.form + " " + r.scale)) continue;
            taken++;
            yield return p;
        }
    }

    static SurfBed Bed(Func<Vector2, float> height, float reach, float step, int n, bool reef)
    {
        var heights = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = height(new Vector2(-reach + i * step, -reach + j * step));
        });
        var (cells, ways) = ShoreField.Make(heights, n, step, reef);
        return new SurfBed { cells = new Unity.Collections.NativeArray<float4>(cells), ways = new Unity.Collections.NativeArray<float4>(ways), n = n, step = step, corner = new float2(-reach - step * 0.5f, -reach - step * 0.5f), present = true };
    }

    static void Count(int world, string name, Vector2 centre, SurfBed bed, Func<Vector2, float> height, float reach, IEnumerable<(float bearing, float half)> beaches, List<BeachCounted> into)
    {
        var sea = new CrossingSea(world, PaceSettings.Default);
        var at = Enumerable.Range(0, Moments).Select(k =>
        {
            sea.At(new Vector3(centre.x, 0f, centre.y), (FirstDay + k * Hours / 24.0) * PaceSettings.Default.DaySeconds);
            var toward = (Vector2)MeanToward.GetValue(sea.sea.waves);
            return (hs: sea.sea.waves.SignificantHeight, toward: new float2(toward.x, toward.y));
        }).ToArray();
        foreach (var (bearing, half) in beaches)
        {
            var places = new List<(float2 way, float shelter, float slope)>();
            foreach (float off in new[] { -1f, -0.5f, 0f, 0.5f, 1f })
            {
                var way = IslandPlan.Compass(bearing + off * half);
                float r = reach - 1f;
                while (r > 5f && height(way * r) < 0f) r -= 0.5f;
                var p = way * r;
                var here = new float2(p.x, p.y);
                var shoreward = bed.WayAt(here);
                var outside = p - new Vector2(shoreward.x, shoreward.y) * 25f;
                places.Add((shoreward, bed.ShelterAt(here), -height(outside) / 25f));
            }
            into.Add(new BeachCounted
            {
                island = name, world = world, slope = places.Average(p => p.slope),
                seas = at.Select(s => places.Average(p => math.min(s.hs, Surf.HighestSea) * Surf.Lee(p.way, s.toward) * p.shelter)).ToArray(),
            });
        }
    }
}
