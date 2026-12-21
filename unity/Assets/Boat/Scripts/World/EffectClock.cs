using System;

// The effects' clock (X49, experiment #1164): the game's clock wrapped every Loop seconds in double before it becomes a float, so the fire, smoke and the other effects' shaders (World/Shaders/EffectClock.hlsl) step no coarser after a day than in the first minute; each rate they run at is a whole number of turns, frames or noise cells over the loop, so the wrap is seamless. Loop is a multiple of the small waves' 120 s (SmallWaves.Loop).
public static class EffectClock
{
    public const double Loop = 600.0;

    public static float Wrapped(double clock)
    {
        double w = clock % Loop;
        return (float)(w < 0.0 ? w + Loop : w);
    }

    public static double Whole(double rate) => Math.Round(rate * Loop) / Loop;

    public static double Turns(double radiansASecond) => Math.Round(radiansASecond * Loop / (2.0 * Math.PI)) * 2.0 * Math.PI / Loop;

    public static double Frames(double framesASecond, double loop) => Math.Round(framesASecond * Loop / loop) * loop / Loop;
}
