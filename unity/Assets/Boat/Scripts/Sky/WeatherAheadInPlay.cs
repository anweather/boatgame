using System.Globalization;
using UnityEngine;

// The weather ahead put to use in play (B43, T08): begin the next storm (or calm, B59, or fog, B60) here so many seconds from now, by moving the weather's start. Apart from WeatherAhead.cs because it reads the game clock and changes the pace in play.
public static partial class WeatherAhead
{
    public static bool StormIn(int seed, Vector2 place, float seconds) => KindIn(global::Storms.Weather, "storm", seed, place, seconds);

    public static bool CalmIn(int seed, Vector2 place, float seconds) => KindIn(global::Calm.Weather, "calm", seed, place, seconds);

    public static bool FogIn(int seed, Vector2 place, float seconds) => KindIn(global::Fog.Weather, "fog", seed, place, seconds);

    static bool KindIn(WeatherKind kind, string what, int seed, Vector2 place, float seconds)
    {
        double world = GameClock.World;
        var pace = Pace.Settings;
        double onset = WeatherKinds.Next(kind, seed, place, world, seconds, pace, 48 * 3600.0, hourShift: SkyInScene.Handed.HourShift);
        if (double.IsNaN(onset))
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "PACE no {2} over ({0:0}, {1:0}) in the next 48 hours of the weather: the weather's start stays", place.x, place.y, what));
            return false;
        }
        var next = pace;
        next.weatherStart = pace.Weather(onset) - (world + seconds) * pace.weatherPace;
        Pace.Use(next);
        Debug.Log(string.Format(CultureInfo.InvariantCulture,
            "PACE a {7} over ({0:0}, {1:0}) in {2:0} s: at {3:0.0} s of the world's clock (now {4:0.0}), {5:0.0} s into the seed's weather; the weather's start {6:0.0} s",
            place.x, place.y, seconds, world + seconds, world, pace.Weather(onset), Pace.Settings.weatherStart, what));
        return true;
    }
}
