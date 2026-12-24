using UnityEngine;

// The weather where a sailor is, as they feel it (B172, out of Sky): the wind's strength under the weather and a storm of a size, and the strength the sea follows; the sea's weather for a wind (Felt); the first breeze in place of the weather's own wind and the first trip's gust (Breeze, B35); the weather a while ago at a place, which the waves remember (Past, D12); the readout's words for the weather (Summary) and the nearest storm; the weather set by hand spread into patches (ForcedAt, tools/sky.sh); and the first breeze's log line. Plain arithmetic: Sky calls it each frame and the core tests it.
public static class WeatherHere
{
    public const float BreezeFades = 90f;

    public struct FirstBreeze
    {
        public Vector2 toward;
        public float strength;
        public double until;
        public double gustStrikes;
        public float gustStrength, gustLeaves;
        public bool warns;
        public double smallGust;

        public readonly SquallSigns.Told Told => warns ? new SquallSigns.Told { strikes = gustStrikes, gust = smallGust, strength = gustStrength } : SquallSigns.Told.None;
    }

    public static float FeltStrength(Vector2 wind, WeatherCells.Local h, float calm = 0f) => Strength(wind, h, calm, StormWind(h.size), StormWind(h.blowSize));

    public static float SeaStrength(Vector2 wind, WeatherCells.Local h, float calm = 0f) => Strength(wind, h, calm, StormSeaWind(h.size), StormSeaWind(h.blowSize));

    static float Strength(Vector2 wind, WeatherCells.Local h, float calm, float storm, float front)
    {
        float own = WeatherCells.Strength(ShowerWind.Laid(wind, h).magnitude);
        own = Mathf.Lerp(own, Mathf.Max(own, storm), Mathf.SmoothStep(0f, 1f, h.storm / 0.75f));
        return Mathf.Clamp(Mathf.Lerp(own, Mathf.Max(own, front), h.blow), 0.5f * (1f - calm), SeaWeather.MaxStrength);
    }

    public static float Shadowed(Vector2 own, Vector2 wind, WeatherCells.Local h, LandAndSeaBreeze.Here breeze, float hushed, float calm)
    {
        float thermal = LandAndSeaBreeze.ShareIn(own, hushed, breeze, calm);
        if (thermal <= 0f) return 1f;
        var unblown = h;
        unblown.storm = unblown.blow = 0f;
        float before = SeaWeather.Table(SeaWeather.Speeds, FeltStrength(wind, unblown, calm)), felt = SeaWeather.Table(SeaWeather.Speeds, FeltStrength(wind, h, calm));
        return 1f - thermal * (1f - h.blow) * Mathf.Min(1f, before / Mathf.Max(felt, 1e-4f));
    }

    static readonly float[] StormSizes = { 0f, 1f / 3f, 0.55f, 0.75f, 0.8f, 1f }, StormWinds = { 2.6f, 3f, 3.8f, 5.05f, 5.5f, 5.9f },
        StormSeaWinds = { 2.6f, 3f, 3.8f, 5.05f, 5.05f, 5.83f };

    public static float StormWind(float size) => BySize(StormWinds, size);

    public static float StormSeaWind(float size) => BySize(StormSeaWinds, size);

    static float BySize(float[] winds, float size)
    {
        size = Mathf.Clamp01(size);
        for (int i = 1; i < StormSizes.Length; i++)
            if (size <= StormSizes[i]) return Mathf.Lerp(winds[i - 1], winds[i], (size - StormSizes[i - 1]) / (StormSizes[i] - StormSizes[i - 1]));
        return winds[winds.Length - 1];
    }

    public static float SizeBlowing(float strength)
    {
        if (strength <= StormWinds[0]) return 0f;
        for (int i = 1; i < StormWinds.Length; i++)
            if (strength <= StormWinds[i]) return Mathf.Lerp(StormSizes[i - 1], StormSizes[i], (strength - StormWinds[i - 1]) / (StormWinds[i] - StormWinds[i - 1]));
        return 1f;
    }

    public static SeaWeather Felt(SeaWeather w, Vector2 wind, WeatherCells.Local h, float calm, int seed, double weather, PaceSettings pace)
    {
        w = Swells.WithFar(w, seed, weather, pace[Storms.SwellStrength]);
        w.windStrength = FeltStrength(wind, h, calm);
        w.seaBelow = w.windStrength - SeaStrength(wind, h, calm);
        w.still = calm;
        w.gusts = Mathf.Clamp01(0.15f + 0.55f * Mathf.Max(h.storm, h.blow) + 0.25f * h.rainSheet + FrontWind.GustsUp * h.gusty + ShowerWind.FrontGusts * h.breath.front);
        wind = GustFront.Turned(ShowerWind.Laid(wind, h), h);
        if (wind.sqrMagnitude > 0.01f) w.windToward = wind.normalized;
        return w;
    }

    public static float BreezeNow(double time, FirstBreeze b, bool felt) =>
        !b.warns || !felt ? StartingWind.Strength(time, b.gustStrikes, b.strength, b.gustStrength, b.gustLeaves, felt)
        : double.IsNaN(b.gustStrikes) || time < b.gustStrikes ? b.strength * SquallSigns.Breath(time, b.Told)
        : StartingWind.Strength(time, b.gustStrikes, b.strength * SquallSigns.Breath(b.gustStrikes, b.Told), b.gustStrength, b.gustLeaves / SquallSigns.Breath(b.gustStrikes, b.Told), true);

    public static float PastTheFirstBreeze(double time, FirstBreeze b)
    {
        if (b.strength <= 0f || b.toward.sqrMagnitude < 0.01f) return 1f;
        double since = time - b.until;
        return since <= 0.0 ? 0f : Mathf.SmoothStep(0f, 1f, (float)System.Math.Min(since / BreezeFades, 1.0));
    }

    public static SeaWeather Breeze(SeaWeather w, double time, FirstBreeze b, bool felt = true)
    {
        if (b.strength <= 0f || b.toward.sqrMagnitude < 0.01f) return w;
        double since = time - b.until;
        if (since >= BreezeFades) return w;
        float k = since <= 0.0 ? 0f : Mathf.SmoothStep(0f, 1f, (float)(since / BreezeFades));
        var steady = b.toward.normalized;
        float turn = Vector2.SignedAngle(steady, w.windToward) * k * Mathf.Deg2Rad;
        w.windToward = new Vector2(steady.x * Mathf.Cos(turn) - steady.y * Mathf.Sin(turn), steady.x * Mathf.Sin(turn) + steady.y * Mathf.Cos(turn));
        w.windStrength = Mathf.Lerp(BreezeNow(time, b, felt), w.windStrength, k);
        w.gusts = Mathf.Lerp(0.15f, w.gusts, k);
        w.still *= k;
        w.seaBelow *= k;
        return w;
    }

    public static SeaWeather Past(SeaWeather now, double time, int seed, Vector2 place, float drift, WeatherCells.Local? force,
        System.Action<Vector2, WeatherCells.Systems> held, WeatherCells.Systems systems, PaceSettings pace, FirstBreeze breeze)
    {
        var drifted = WeatherCells.Steering(seed) * 8f * drift;
        double weather = pace.Weather(time);
        if (held != null) held(place, systems);
        else WeatherCells.NowAt(seed, weather, pace, place, systems);
        if (force != null) systems.weatherTime = double.NaN;
        var h = force ?? WeatherCells.At(seed, place, new Vector2((float)(drifted.x * weather), (float)(drifted.y * weather)), systems);
        var wind = WeatherCells.Wind(seed, place, systems, out float calm);
        return Breeze(Felt(now, wind, h, calm, seed, weather, pace), time, breeze, false);
    }

    public static string Summary(WeatherCells.Local h, Vector2? at, WeatherCells.Systems systems, bool forced)
    {
        string near = NearestStorm(at, systems, out float km);
        float warm = float.NaN, cold = float.NaN;
        if (!forced && at is { } place) WeatherCells.Fronts(place, systems, out warm, out cold);
        if (h.storm > 0.5f) return "<color=#ff6655><b>storm</b></color>: rain, a gale";
        if (h.storm > 0.15f) return "<color=#ffcc55>a storm close by</color>";
        if (cold > -1500f && cold < 4000f) return "<color=#ffcc55>a cold front: a squall, the wind turning</color>";
        if (cold > 0f && cold < 15000f) return "a line of towers: a cold front coming";
        if (h.shower > 0.3f) return "a shower: rain from one tall heap, soon past";
        if (h.rainSheet > 0.4f) return "steady rain, the wind rising: a warm front";
        if (h.stratus > 0.8f) return "fog";
        if (h.stratus > 0.4f) return "low grey cloud, damp: behind a warm front";
        if (h.mid > 0.4f) return "a grey veil, the sun dim: rain soon";
        if (h.high > 0.4f) return "a milky veil, a halo round the sun: a front coming";
        if (h.cirrus > 0.4f) return "cirrus thickening: a front coming";
        if (cold < 0f && cold > -25000f && h.humidity < 0.6f) return "clear air behind a cold front";
        if (h.overcast > 0.4f) return "overcast";
        string sky = h.humidity < 0.25f ? "clear" : h.humidity >= 0.8f ? "a deck of cloud" : h.tops > 0.45f ? "towers building" : "fair-weather cumulus";
        return near != null ? $"{sky}; {near} {km:0} km off" : sky;
    }

    static readonly string[] Compass = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };

    public static string NearestStorm(Vector2? from, WeatherCells.Systems systems, out float km)
    {
        km = 0f;
        if (!(from is { } at)) return null;
        float best = float.MaxValue;
        Vector2 way = Vector2.zero;
        for (int i = 0; i < systems.cellCount; i++)
        {
            var c = systems.cells[i];
            if (!c.fate || c.intensity < 0.3f) continue;
            var d = c.at - at;
            if (d.magnitude < best)
            {
                best = d.magnitude;
                way = d;
            }
        }
        for (int i = 0; i < Storms.Count(systems); i++)
        {
            var site = systems.sites[i];
            if (site.towers < 0.3f) continue;
            var d = site.at - at;
            if (d.magnitude < best)
            {
                best = d.magnitude;
                way = d;
            }
        }
        if (best > 60000f) return null;
        km = best / 1000f;
        float bearing = Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);
        return $"storm clouds {Compass[Mathf.RoundToInt(bearing / 45f) % 8]}";
    }

    public const float ForcedHearts = 9000f;

    public static float ForcedHeart(Vector2 xz, int seed)
    {
        int ci = Mathf.FloorToInt(xz.x / ForcedHearts), cj = Mathf.FloorToInt(xz.y / ForcedHearts);
        float most = 0f;
        for (int b = cj - 1; b <= cj + 1; b++)
            for (int a = ci - 1; a <= ci + 1; a++)
            {
                int cell = a * 7919 + b * 104729;
                var heart = new Vector2((a + 0.2f + 0.6f * Seeded.Cell(seed, cell, 0, 951)) * ForcedHearts, (b + 0.2f + 0.6f * Seeded.Cell(seed, cell, 0, 952)) * ForcedHearts);
                float wide = Mathf.Lerp(2600f, 4200f, Seeded.Cell(seed, cell, 0, 953));
                float r = Mathf.Clamp01((xz - heart).magnitude / wide);
                most = Mathf.Max(most, (1f - r * r) * (1f - r * r));
            }
        return most;
    }

    public static float ForcedRentX(Vector2 xz, int seed) => xz.x / 5200f + seed * 0.37f;

    public static float ForcedRentY(Vector2 xz) => xz.y / 5200f + 11.3f;

    public static WeatherCells.Local ForcedAt(WeatherCells.Local f, Vector2 xz, int seed, float rent)
    {
        float heart = ForcedHeart(xz, seed);
        f.tops *= heart;
        f.rainSheet *= Mathf.Lerp(0.25f, 1f, Mathf.Max(heart, Mathf.SmoothStep(0.35f, 0.75f, rent)));
        float thick = Mathf.Max(heart, Mathf.SmoothStep(0.3f, 0.7f, rent));
        f.overcast *= Mathf.Lerp(0.1f, 1f, thick);
        f.humidity *= Mathf.Lerp(0.55f, 1f, thick);
        f.stratus *= Mathf.Lerp(0.2f, 1f, rent);
        return f;
    }

    static float Bearing(Vector2 v) => Mathf.Repeat(Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg, 360f);

    public static string BreezeLine(string what, double now, SeaWeather own, SeaWeather felt) =>
        string.Format(System.Globalization.CultureInfo.InvariantCulture,
            "BREEZE {0} at {1:0} s of the world's clock: the wind toward {2:0.0} deg at {3:0.000}; the weather's own toward {4:0.0} deg at {5:0.000}: {6:0.0} deg and {7:0.000} apart",
            what, now, Bearing(felt.windToward), felt.windStrength, Bearing(own.windToward), own.windStrength,
            Vector2.Angle(felt.windToward, own.windToward), Mathf.Abs(felt.windStrength - own.windStrength));
}
