using UnityEngine;

// What a crew on the deck has of a front besides a glass (#1285's bar, in its README): the front's own cloud showing in the sky by day, at night by the stars going out, and as the hour, the moon, the fog and the other cloud really were; the wind and the rain it brings. Only what the front adds counts, so each sky is worked out with and without its low, and a change of wind that comes with a storm, a calm or a fog is theirs.
public sealed class FromDeck
{
    public const float Adds = WeatherAhead.SignAt, HighVeil = 9000f, GreyVeil = 4500f, RollFrom = 20000f, RollAtNight = 8200f, RollBand = 5000f, LeastSeen = 0.05f, Raining = 0.2f, Turned = 45f, OthersDoing = 0.1f;
    const float DarkNight = 0.5f, MoonDays = 8f, MoonHalf = 0.5f, MoonUp = 0.1f;
    static readonly float[] Up = { 20f, 30f, 45f, 60f, 90f };

    readonly WeatherCells.Systems all = new(), without = new();

    public struct Shown
    {
        public bool alone, day, dark, real, realNoStorms, rain, night, moonlit, fogged, shut;
        public Vector2 wind, windWithout;
        public float hpaWithout, line, storm, still;
    }

    struct Fogged
    {
        public float look, depth, density;

        public readonly bool Hides(float up) => Mathf.Exp(-depth / Mathf.Sin(up * Mathf.Deg2Rad)) < 0.5f;
    }

    struct Signs
    {
        public bool day, dark, dayInFog, darkInFog;

        public readonly bool Real(Shown r) => r.night && !r.moonlit ? darkInFog : dayInFog;
    }

    public static bool Changed(Vector2 now, Vector2 then) =>
        WeatherCells.Strength(now.magnitude) - WeatherCells.Strength(then.magnitude) >= 1f || now.magnitude >= SeaWeather.Speeds[1] && Vector2.Angle(now, then) >= Turned;

    public static bool Felt(Shown now, Shown then) => now.rain || !OfAnother(now, then) && Changed(now.wind, then.wind) && !Changed(now.windWithout, then.windWithout);

    static bool OfAnother(Shown now, Shown then) => now.storm > OthersDoing || then.storm > OthersDoing || Mathf.Abs(now.still - then.still) > OthersDoing;

    static bool Shut(WeatherCells.Local l) => l.overcast > 0.4f || l.stratus > 0.4f || l.humidity >= 0.8f || l.rainSheet > 0.4f;

    static float Rain(WeatherCells.Local l) => Mathf.Max(l.Rain, l.rainSheet);

    public Shown Look(Vector2 place, double world, PaceSettings pace, FrontRead.LowId id, bool cold)
    {
        int seed = FrontRead.Seed;
        double weather = pace.Weather(world);
        WeatherCells.Now(seed, weather, pace, place, all);
        int low = FrontRead.Find(all, id, place);
        FrontRead.Without(all, low, without);
        var drift = FrontRead.Drift(weather);
        var here = WeatherCells.At(seed, place, drift, all).Seen;
        var r = new Shown { hpaWithout = FrontRead.Hpa(place, without), line = float.NaN, shut = Shut(here), storm = here.storm };
        r.wind = WeatherCells.Wind(seed, place, all, out r.still);
        r.windWithout = WeatherCells.Wind(seed, place, without);
        Night(ref r, place, world, pace);
        var fog = FogHere(place, weather, pace);
        r.fogged = fog.Hides(Up[0]);
        if (low < 0) return r;
        r.rain = Rain(here) >= Raining && Rain(WeatherCells.At(seed, place, drift, without).Seen) < Raining;
        var lines = FrontRead.LinesOf(all.lows[low], place, all);
        r.line = cold ? lines.cold : lines.warm;
        var shown = cold ? Roll(place, drift, r.line, fog) : Veils(place, drift, fog);
        r.day = shown.day;
        r.dark = shown.dark;
        r.real = shown.Real(r);
        int sites = all.siteNi, sitesWithout = without.siteNi;
        all.siteNi = without.siteNi = 0;
        shown = cold ? Roll(place, drift, r.line, fog) : Veils(place, drift, fog);
        r.alone = shown.day;
        r.realNoStorms = shown.Real(r);
        all.siteNi = sites;
        without.siteNi = sitesWithout;
        return r;
    }

    static void Night(ref Shown r, Vector2 place, double world, PaceSettings pace)
    {
        float hour = pace.HourAt(world, 0f, place), latitude = Warmth.Latitude(place.y);
        var sun = Sky.SunDirection(hour, latitude);
        r.night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.04f, -0.2f, sun.y)) >= DarkNight;
        float month = (float)(pace.Days(world, 0f) / MoonDays % 1.0);
        var moon = Sky.SunDirection(hour - 12f - month * 24f, latitude + 14f * Mathf.Sin(month * 2f * Mathf.PI * 1.07f + 1f));
        r.moonlit = r.night && moon.y > MoonUp && 0.5f * (1f - Vector3.Dot(moon, sun)) >= MoonHalf;
    }

    static Fogged FogHere(Vector2 place, double weather, PaceSettings pace)
    {
        float thick = pace[Fog.FogSee], see = Mathf.Clamp(Fog.SeeFar(FrontRead.Seed, place, weather, pace), thick, Fog.Clear);
        float look = Mathf.Pow(Mathf.Clamp01(Mathf.Log(Fog.Clear / see) / Mathf.Log(Fog.Clear / thick)), WeatherHereNow.FogShapeOfLook);
        return new Fogged
        {
            look = look,
            depth = WeatherHereNow.SkyDepthInFog * look * look * look,
            density = look > 0f ? WeatherHereNow.FogTold / Fog.DrawnSee(look, WeatherHereNow.FogTold / Air.Clear, thick) : 0f,
        };
    }

    Signs Veils(Vector2 place, Vector2 drift, Fogged fog)
    {
        int seed = FrontRead.Seed;
        var toward = FrontRead.TowardWarm(all);
        var r = new Signs();
        foreach (float up in Up)
        {
            float away = up >= 90f ? 0f : 1f / Mathf.Tan(up * Mathf.Deg2Rad);
            if (Shut(WeatherCells.At(seed, place + toward * (Sky.DefaultCloudBase * away), drift, all).Seen)) continue;
            var greyAt = place + toward * (GreyVeil * away);
            var highAt = place + toward * (HighVeil * away);
            float grey = WeatherCells.At(seed, greyAt, drift, all).Seen.mid, greyWithout = WeatherCells.At(seed, greyAt, drift, without).Seen.mid;
            bool greyShows = grey - greyWithout >= Adds;
            bool highShows = grey < Adds && WeatherCells.At(seed, highAt, drift, all).Seen.high - WeatherCells.At(seed, highAt, drift, without).Seen.high >= Adds;
            bool cirrusShows = up >= 90f && grey < Adds && WeatherCells.At(seed, place, drift, all).cirrus - WeatherCells.At(seed, place, drift, without).cirrus >= Adds;
            bool day = greyShows || highShows || cirrusShows, dark = greyShows && greyWithout < Adds, clear = !fog.Hides(up);
            r.day |= day;
            r.dark |= dark;
            r.dayInFog |= day && clear;
            r.darkInFog |= dark && clear;
        }
        return r;
    }

    Signs Roll(Vector2 place, Vector2 drift, float line, Fogged fog)
    {
        int seed = FrontRead.Seed;
        var r = new Signs();
        if (line <= 0f || line > RollFrom) return r;
        var here = WeatherCells.At(seed, place, drift, all).Seen;
        var at = place + FrontRead.TowardCold(all) * line;
        if (WeatherCells.At(seed, at, drift, all).Seen.tops - WeatherCells.At(seed, at, drift, without).Seen.tops < Adds * WeatherCells.ColdBandTops) return r;
        r.day = Drawn(here, default).Seen(line) >= LeastSeen;
        r.dayInFog = Drawn(here, fog).Seen(line) >= LeastSeen;
        r.dark = line <= RollAtNight && line > RollBand && !Shut(here);
        r.darkInFog = r.dark && !fog.Hides(Up[0]);
        return r;
    }

    static Air Drawn(WeatherCells.Local here, Fogged fog) =>
        Air.Of(Air.Clear, here.Dark, here.rainSheet, here.humidity, fog.density, fog.look, fog.depth, Sky.Murk(here), Color.white);
}
