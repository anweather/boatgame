using System;
using UnityEngine;

// How wet a village is at a moment of the world's clock (-village-weather), for its ground, its thatch and its drips: the rain that has fallen on it walked forward in whole steps from the weather where it stands (WetWeather), with the air as the game's own weather has it there. Whoever comes late works out what everybody sees; plain, so a worker makes it.
public sealed class VillageWet
{
    public const float TroddenHolds = 1.45f, WindFull = 8f, StartsAfter = 3600f;

    readonly int seed;
    readonly Vector2 at;
    readonly PaceSettings pace;
    readonly WeatherCells.Systems systems = new();
    long step = long.MinValue;
    WetWeather now;

    public readonly float hourShift;

    public VillageWet(int seed, Vector2 at, PaceSettings pace, float hourShift = 0f)
    {
        this.hourShift = hourShift;
        this.seed = seed;
        this.at = at;
        this.pace = pace;
    }

    WetWeather.Air Air(double world)
    {
        if (world < 0.0) return default;
        float hour = TalkSettings.Default.HourAt(world, at);
        var here = TalkTowns.Here(seed, at, world, hour, pace, systems, hourShift);
        float day = Mathf.Clamp01(Mathf.Sin((hour - 6f) / 12f * Mathf.PI));
        return new WetWeather.Air(here.rain, day * (1f - Mathf.Clamp01(here.sky.overcast)), Mathf.Clamp01(here.ownWind.magnitude / WindFull));
    }

    static float Drying(float sun, float wind) => PatchRules.Default.Drying(sun, wind);

    public WetWeather At(double world)
    {
        long to = (long)Math.Floor(world / WetWeather.Step);
        if (step == long.MinValue || to < step || to - step > StartsAfter / WetWeather.Step)
        {
            now = new WetWeather();
            step = to - (long)(StartsAfter / WetWeather.Step);
        }
        while (step < to) now = now.Stepped(++step, Air, Drying);
        return now;
    }

    public static Vector3 Ground(WetWeather w) => new(w.soak, Mathf.Min(1f, w.pool * TroddenHolds), w.rain > WetWeather.LeastRain ? 0f : Mathf.Clamp01(1f - w.film) * w.soak);
}
