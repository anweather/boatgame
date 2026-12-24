// Experiment #1694's landings: the wild islands the game lays (IslandPlan, seeds 1 to 3), their ground on the same grid of heights play raises, the surf's field made from it, and round each the beaches a raft can be run onto: sand at the water's edge that goes on rising gently, and water a raft floats in all the way out.
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public sealed class Isle
{
    public int seed;
    public IslandPlan plan;
    public float[] heights;
    public int n;
    public float step;
    public SurfBed bed;
    public readonly List<Beach> beaches = new();

    public float Height(Vector2 xz)
    {
        float gx = (xz.x - plan.centre.x + plan.half) / step, gz = (xz.y - plan.centre.y + plan.half) / step;
        if (gx < 0f || gz < 0f || gx >= n - 1 || gz >= n - 1) return -30f;
        int i = (int)gx, j = (int)gz, k = j * n + i;
        return IslandPlan.Between(heights[k], heights[k + 1], heights[k + n], heights[k + n + 1], gx - i, gz - j);
    }

    public Isle(int seed, IslandPlan plan)
    {
        this.seed = seed;
        this.plan = plan;
        n = plan.GridPoints(out step);
        heights = new float[n * n];
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) heights[j * n + i] = plan.Shape(plan.centre + new Vector2(-plan.half + i * step, -plan.half + j * step), out _, out _, out _);
        });
        var (cells, ways) = ShoreField.Make(heights, n, step, plan.reefAt > 0f);
        float side = n * step;
        bed = new SurfBed { cells = new Unity.Collections.NativeArray<float4>(cells), ways = new Unity.Collections.NativeArray<float4>(ways), n = n, step = step, corner = new float2(plan.centre.x - side * 0.5f, plan.centre.y - side * 0.5f), present = true };
        for (int b = 0; b < 360; b += 10)
        {
            var way = IslandPlan.Compass(b);
            if (Landable(way, out var shore, out float slope, out float shallowest)) beaches.Add(new Beach { isle = this, bearing = b, shore = shore, out_ = way, slope = slope, shallowest = shallowest });
        }
    }

    bool Landable(Vector2 way, out Vector2 shore, out float slope, out float shallowest)
    {
        shore = Vector2.zero;
        slope = 0f;
        shallowest = 30f;
        float t = plan.half - 4f;
        for (; t > 4f; t -= 0.5f)
        {
            float h = Height(plan.centre + way * t);
            if (h > 0f) break;
            if (h < -0.6f) shallowest = Mathf.Min(shallowest, -h);
            else if (Height(plan.centre + way * (t - 6f)) < -0.6f) return false;
        }
        if (t <= 4f) return false;
        shore = plan.centre + way * t;
        plan.Shape(shore - way * 1f, out float coral, out float rock, out _);
        if (coral > 0.3f || rock > 0.3f) return false;
        float up = Height(shore - way * 6f), down = Height(shore + way * 6f);
        slope = (up - down) / 12f;
        return up > 0.1f && up < 2f && down < -0.1f && down > -3f;
    }

    public static List<Isle> Of(int seed, int most)
    {
        var plans = new List<IslandPlan>();
        IslandPlan.Near(seed, World.HomeCentre, 45000f, plans);
        var ranked = plans.Where(p => p.dockLength <= 0f && p.half < 400f && p.kind != IslandKind.Islet).OrderBy(p => Seeded.Unit(seed, p.seed % 100000, 1694)).ToList();
        var o = new List<Isle>();
        foreach (var p in ranked)
        {
            if (o.Count >= most) break;
            var isle = new Isle(seed, p);
            if (isle.beaches.Count >= 2) o.Add(isle);
        }
        return o;
    }
}

public sealed class Beach
{
    public Isle isle;
    public float bearing, slope, shallowest;
    public Vector2 shore, out_;

    public float Open(Vector2 swellToward)
    {
        var at = new float2(shore.x + out_.x * 20f, shore.y + out_.y * 20f);
        return Surf.Lee(isle.bed.WayAt(at), new float2(swellToward.x, swellToward.y)) * isle.bed.ShelterAt(at);
    }

    public Vector2? Deep(float depth, float within)
    {
        Vector2? best = null;
        for (float t = 2f; t < within; t += 1f)
        {
            float h = isle.Height(shore + out_ * t);
            if (h > -1.2f) continue;
            best = shore + out_ * t;
            if (h <= -depth) return best;
        }
        return best;
    }
}
