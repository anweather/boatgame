using System;
using UnityEngine;

// The weather at a place at a moment of the world's clock that is past (#1748), from the weather's own rules, for what follows from the last hours: the rain on an island's run-off, the air over home's waterfall. The same for whoever asks; one worker at a time asks one of these.
public sealed class WeatherThen
{
    readonly int seed;
    readonly PaceSettings pace;
    readonly float hourShift;
    readonly WeatherCells.Systems systems = new();

    public WeatherThen(int seed, PaceSettings pace, float hourShift) => (this.seed, this.pace, this.hourShift) = (seed, pace, hourShift);

    public bool Holds(int seed, PaceSettings pace, float hourShift) => this.seed == seed && this.hourShift == hourShift && Equals(this.pace, pace);

    public WeatherCells.Local At(Vector2 place, double then) => WeatherAhead.At(seed, World.Of(place), then, pace, hourShift, 0f, systems).local;

    public Func<Vector2, double, float> RainRound(Vector2 centre) => (local, then) =>
    {
        var l = At(centre + local, then);
        return Mathf.Max(l.Rain, l.rainSheet);
    };
}
