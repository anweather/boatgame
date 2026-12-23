// The surf's water going somewhere (#1686, step 3): in over the beach where the waves break, along it to the gap, out through the gap and round again past the breakers, kept as one number a point (a stream function, m3/s) on the shore's own 2 m cells, so what goes in comes out. The speed through the gap is what a head of a twentieth of the breakers' height drives, less 30% for drag; nothing under half a metre of sea; doubled for half a minute while a set of big waves comes in.
using System;
using Unity.Mathematics;
using UnityEngine;

public sealed class RipFlow
{
    public const float LeastSea = 0.5f, HeadShare = 0.05f, Kept = 0.7f, Shoaled = 1.3f, WideFeeders = 2f, TightFeeders = 1f, HeadEnds = 1.9f, ShallowestDepth = 0.3f;
    public const float SetEvery = 240f, SetLasts = 30f, SetBy = 2f, SetGathers = 5f;

    public readonly RipBeach beach;
    public readonly SeaThere waves;
    public readonly SurfBed bed;
    public readonly float sea, surfWide, speed, through, feeders;
    readonly float[] stream;

    public RipFlow(RipBeach beach, SeaThere waves, bool runs = true, float feeders = WideFeeders)
    {
        this.beach = beach;
        this.waves = waves;
        sea = waves.high;
        this.feeders = feeders;
        surfWide = sea * Surf.BreakDepthPerHeight / RipBeach.Slope;
        speed = runs && beach.gap ? SpeedIn(sea) : 0f;
        through = speed * beach.width * (surfWide * RipBeach.Slope + RipBeach.StripDeeper);
        var (cells, ways) = ShoreField.Make(beach.Grid(), RipBeach.Cells, RipBeach.Cell, false);
        bed = new SurfBed { cells = new Unity.Collections.NativeArray<float4>(cells), ways = new Unity.Collections.NativeArray<float4>(ways), n = RipBeach.Cells, corner = new float2(-RipBeach.HalfSide, -RipBeach.HalfSide), step = RipBeach.Cell, present = true };
        stream = new float[RipBeach.Cells * RipBeach.Cells];
        for (int k = 0; k < stream.Length; k++) stream[k] = Laid(RipBeach.Local(RipBeach.Middle(k % RipBeach.Cells, k / RipBeach.Cells)));
    }

    public static float SpeedIn(float sea) => sea >= LeastSea ? Kept * Mathf.Sqrt(2f * Surf.Gravity * HeadShare * Shoaled * sea) : 0f;

    public float Off(Vector2 local) => beach.Edge(local.x) - local.y;

    float Laid(Vector2 local)
    {
        float off = Off(local) / surfWide;
        if (off <= 0f || off >= HeadEnds) return 0f;
        float outward = off < 1f ? Mathf.Pow(off, 1.5f) : 0.5f * (1f + Mathf.Cos(Mathf.PI * (off - 1f) / (HeadEnds - 1f)));
        float side = local.x - beach.at, half = beach.width * 0.5f, past = (Mathf.Abs(side) - half) / (feeders * surfWide);
        float across = past <= 0f ? side / half : past >= 1f ? 0f : Mathf.Sign(side) * 0.5f * (1f + Mathf.Cos(Mathf.PI * past));
        return 0.5f * through * outward * across;
    }

    public float Stream(Vector2 world)
    {
        float gx = Mathf.Clamp((world.x + RipBeach.HalfSide) / RipBeach.Cell - 0.5f, 0f, RipBeach.Cells - 1.001f), gy = Mathf.Clamp((world.y + RipBeach.HalfSide) / RipBeach.Cell - 0.5f, 0f, RipBeach.Cells - 1.001f);
        int i = (int)gx, j = (int)gy, k = j * RipBeach.Cells + i;
        return Mathf.Lerp(Mathf.Lerp(stream[k], stream[k + 1], gx - i), Mathf.Lerp(stream[k + RipBeach.Cells], stream[k + RipBeach.Cells + 1], gx - i), gy - j);
    }

    public Vector2 Flux(Vector2 local)
    {
        const float d = RipBeach.Cell * 0.5f;
        float alongs = Stream(World(local + Vector2.right * d)) - Stream(World(local - Vector2.right * d));
        float inlands = Stream(World(local + Vector2.up * d)) - Stream(World(local - Vector2.up * d));
        return new Vector2(inlands, -alongs) / (2f * d);
    }

    static Vector2 World(Vector2 local) => RipBeach.World(local.x, local.y);

    public float Depth(Vector2 local) => -beach.Height(local);

    public static float SetAt(double time)
    {
        float t = (float)(time % SetEvery);
        return 1f + (SetBy - 1f) * Shaping.Between(0f, SetGathers, t) * Shaping.Between(SetLasts, SetLasts - SetGathers, t);
    }

    public Vector2 Steady(Vector2 local, double time) => Flux(local) * (SetAt(time) / Mathf.Max(Depth(local), ShallowestDepth));

    public Vector2 Sway(Vector2 local, double time)
    {
        var p = World(local);
        var at = new float2(p.x, p.y);
        var surf = waves.Surf(time);
        var shoreward = bed.WayAt(at);
        float roller = Surf.Roller(bed.At(at), at, Surf.Height0Here(bed, at, Surf.Height0(sea, 1f), surf.toward), surf, 0f);
        if (roller == 0f) return Vector2.zero;
        float depth = Mathf.Max(Depth(local), ShallowestDepth), wave = Mathf.Sqrt(Surf.Gravity * depth);
        var u = new Vector2(shoreward.x, shoreward.y) * Mathf.Clamp(0.5f * roller * wave / depth, -0.3f * wave, 0.3f * wave);
        return new Vector2(Vector2.Dot(u, RipBeach.Along), Vector2.Dot(u, RipBeach.Inland));
    }
}
