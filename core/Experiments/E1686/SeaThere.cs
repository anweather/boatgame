// The sea the bench draws for a wind held by hand (#1686), made again here so that a floating thing rides the very waves of its picture: the same bank, wind sea and swell as tools/sea-bench/Inputs, the surf's periods as the waves give them, and the water's height at a place over a trial beach.
using System.Reflection;
using Unity.Mathematics;
using UnityEngine;

public sealed class SeaThere
{
    public readonly float high, periodA, periodB, blend;
    readonly float2 toward;
    readonly SeaWaves waves = new();

    public SeaThere(float wind)
    {
        var weather = SeaWeather.OfWind(wind);
        waves.Bank(1);
        var energy = new float[SeaWaves.BankSize];
        waves.WindSea(weather, energy);
        waves.Set(energy, weather);
        waves.Advance(0.0);
        T Of<T>(string name) => (T)typeof(SeaWaves).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(waves);
        high = waves.SignificantHeight;
        periodA = Of<float>("surfPeriodA");
        periodB = Of<float>("surfPeriodB");
        blend = Of<float>("surfBlend");
        var mean = Of<Vector2>("meanToward");
        toward = new float2(mean.x, mean.y);
    }

    public SurfSea Surf(double time) => new()
    {
        hs = high, periodA = periodA, periodB = periodB, blend = blend, phaseA = (float)(time / periodA % 1.0), phaseB = (float)(time / periodB % 1.0), toward = toward, on = true,
    };

    public float Height(RipFlow flow, Vector2 local, double time)
    {
        var world = RipBeach.World(local.x, local.y);
        var at = new float2(world.x, world.y);
        var surf = Surf(time);
        var bed = flow.bed.At(at);
        float open = global::Surf.Height0(high, 1f), here = global::Surf.Height0Here(flow.bed, at, open, toward);
        waves.Advance(time, BeachDrawn.Centre.x, BeachDrawn.Centre.y);
        float swell = waves.Sample(world, 4, global::Surf.Calm(bed, 0f, here)).height;
        return global::Surf.Lift(bed, at, here, surf, swell, 0f);
    }
}
