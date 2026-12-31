using System;
using UnityEngine;

// How wet a place is from the rain that has fallen on it (#1110), the same on every machine: the state is walked forward in whole steps of the game's clock from the weather's own rain, sun and wind at the place (WeatherCells.Local, a sum of the seed and the clock), begun dry Memory seconds back, so whoever comes late works out what everyone sees. First drops as spots that join (spots), then the stuff drinks (soak: all of it in Soaks seconds of full rain), a film stands on it while it rains and a little after (film), the hollows fill (pool); after the rain the film runs off, the soaked dry from the smooth and high first (Shaders/KitWet.hlsl reads drying), the puddles last; and warm thatch in the sun steams (steam). Plain C#, built in the core.
public readonly struct WetWeather
{
    public const float Step = 10f, Memory = 18000f;
    public const float SpotsJoin = 16f, Soaks = 180f, FilmComes = 50f, FilmGoes = 200f, PoolFills = 240f, PoolGoes = 2400f, DriesIn = 900f, SpotsGo = 120f, LeastRain = 0.02f;

    public readonly struct Air
    {
        public readonly float rain, sun, wind;

        public Air(float rain, float sun, Vector2 wind)
        {
            this.rain = rain;
            this.sun = sun;
            this.wind = wind.magnitude;
        }
    }

    public readonly float spots, soak, film, pool, rain, steam;

    public WetWeather(float spots, float soak, float film, float pool, float rain = 0f, float steam = 0f)
    {
        this.spots = spots;
        this.soak = soak;
        this.film = film;
        this.pool = pool;
        this.rain = rain;
        this.steam = steam;
    }

    public bool Drying => rain < LeastRain && soak > 0f;

    public bool Dry => spots <= 0f && soak <= 0f && film <= 0f && pool <= 0f;

    public WetWeather Then(Air air, float drying, float seconds)
    {
        float rain = Mathf.Clamp01(air.rain), sun = Mathf.Clamp01(air.sun);
        if (rain >= LeastRain)
            return new WetWeather(
                1f - (1f - spots) * Mathf.Exp(-rain * seconds / SpotsJoin),
                Mathf.Min(1f, soak + rain * seconds / Soaks),
                Mathf.MoveTowards(film, Mathf.Sqrt(rain), seconds / FilmComes),
                Mathf.Min(1f, pool + rain * seconds / PoolFills),
                rain);
        float gone = Mathf.Max(0f, drying) * seconds;
        float left = Mathf.Max(0f, soak - gone / DriesIn);
        return new WetWeather(Mathf.Max(0f, spots - gone / SpotsGo), left, Mathf.Max(0f, film - (0.3f + drying) * seconds / FilmGoes), Mathf.Max(0f, pool - gone / PoolGoes), 0f, left * sun);
    }

    public static WetWeather At(double now, Func<double, Air> weather, Func<float, float, float> drying)
    {
        long last = (long)Math.Floor(now / Step);
        var w = new WetWeather();
        for (long k = last - (long)(Memory / Step); k <= last; k++) w = w.Stepped(k, weather, drying);
        return w;
    }

    public WetWeather Stepped(long step, Func<double, Air> weather, Func<float, float, float> drying)
    {
        var air = weather(step * (double)Step);
        return Then(air, drying(air.sun, air.wind), Step);
    }
}
