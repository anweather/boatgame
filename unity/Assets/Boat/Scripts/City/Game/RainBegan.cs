using System;
using UnityEngine;

// When the rain that falls on a place began, and when it was over (#595), asked of the weather itself and not of whoever happened to see it: from any second of a shower, or of the minutes after it, the same two seconds of the world's clock come out, so that a friend who joins in the middle of it knows it began when the others say. Looked for backward in even steps (Coarse) to where it is dry, then forward by Step to the first drops (RainSpell's own measures); rain that has gone on longer than Back began, for everybody, at a whole Long of the clock. Plain, so a worker asks.
public static class RainBegan
{
    public const double Step = 1.0, Coarse = 6.0, Back = 2400.0, Long = 600.0, After = 150.0;

    public static Func<double, float> At(int seed, Vector2 inWorld, PaceSettings pace, float hourShift)
    {
        var systems = new WeatherCells.Systems();
        var way = WeatherCells.Steering(seed) * 8f;
        return world =>
        {
            double weather = pace.Weather(world);
            WeatherCells.Now(seed, weather, pace, inWorld, systems, WeatherAhead.Near, hourShift);
            var here = WeatherCells.At(seed, inWorld, new Vector2((float)(way.x * weather), (float)(way.y * weather)), systems);
            return Mathf.Max(here.Rain, here.rainSheet);
        };
    }

    public static RainOver Of(Func<double, float> rain, double world)
    {
        double wet = Math.Floor(world / Coarse) * Coarse;
        if (rain(world) >= RainSpell.Ends) wet = rain(wet) >= RainSpell.Ends ? wet : world;
        else
        {
            double first = wet;
            while (wet > first - After && rain(wet) < RainSpell.Begins) wet -= Coarse;
            if (wet <= first - After) return RainOver.None;
        }
        double dry = Math.Floor(wet / Coarse) * Coarse, earliest = dry - Back;
        while (dry > earliest && rain(dry) >= RainSpell.Ends) dry -= Coarse;
        double from = dry;
        if (dry <= earliest) from = Math.Floor(earliest / Long) * Long;
        else
            while (from < world && rain(from) < RainSpell.Begins) from += Step;
        if (from >= world && rain(world) < RainSpell.Begins) return RainOver.None;
        double until = Math.Max(from, wet);
        if (rain(world) >= RainSpell.Ends && wet > world - Coarse * 2.0) return new RainOver(from, double.PositiveInfinity);
        while (until < world && rain(until) >= RainSpell.Ends) until += Step;
        return new RainOver(from, until < world ? until : double.PositiveInfinity);
    }
}
