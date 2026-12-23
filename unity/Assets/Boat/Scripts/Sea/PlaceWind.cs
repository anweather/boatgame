using System.Collections.Generic;
using UnityEngine;

// The wind at a place (experiments #1183 and #1295; only with -wind-shadow or -calm-discs): the one thing both rules feed, so what feels the wind and the sea's drawn ruffle follow the same wind there. It holds the wind's shadow's islands nearest the view (WindShadow, found by Sea) and the calm discs nearest it (CalmDiscs, found each half second from the weather here and now, each taking as much of the wind as the weather's own calm does at its middle, asked with no fog, whose banks at a place never seen take tens of ms to plan), answers WindAt, and packs the very numbers it reads for the sea's shader, whose sums are the same (Shaders/PlaceWind.hlsl; change both). The sea's weather is the wind where the eye is, so a disc changes it by how much more or less of the open wind, the wind with no calm in it, a place keeps than the eye's own place does (mine). Plain sums; the only state is what was last found.
public sealed class PlaceWind
{
    public const int MostDiscs = 4;
    public const float DiscsWithin = 9000f, LeastTaken = 0.01f;

    public static bool On => WindShadow.On || CalmDiscs.On;

    public readonly WindShadow shadow = new WindShadow();
    public readonly Vector4[] lees = new Vector4[WindShadow.MostIslands], discs = new Vector4[MostDiscs];
    public int discCount;
    public float open, mine = 1f;
    readonly List<CalmDiscs.Disc> found = new List<CalmDiscs.Disc>();
    bool holding;

    public static Vector4 LeeShape => new Vector4(WindShadow.FullFrom, WindShadow.EasesFrom, WindShadow.BackBy, 1f - WindShadow.Lowest);

    public static Vector4 LeeEdge => new Vector4(WindShadow.EdgeShare, WindShadow.EdgeGusts, WindShadow.LeastGust, WindGusts.MostOfTheWind);

    public Vector4 CalmShape => new Vector4(open, mine, SeaWeather.Speeds[0], CalmDiscs.Edge);

    public Vector4 Facing(SeaWeather weather)
    {
        var way = SeaDrift.Toward(weather.windToward);
        for (int i = 0; i < shadow.count; i++)
        {
            var island = shadow.islands[i];
            lees[i] = new Vector4(island.centre.x, island.centre.y, island.height, WindShadow.HalfWidth(island, way));
        }
        return new Vector4(way.x, way.y, shadow.count, discCount);
    }

    public Vector3 WindAt(SeaWeather weather, float gust, Vector3 at)
    {
        var xz = new Vector2(at.x, at.z);
        var way = SeaDrift.Toward(weather.windToward);
        float kept = Kept(xz);
        var wind = kept == mine ? weather.Wind : new Vector3(way.x, 0f, way.y) * Speed(weather.FeltSpeed, kept, 0f);
        return WindShadow.Apply(wind, gust, shadow.At(way, xz));
    }

    public float Kept(Vector2 xz)
    {
        float kept = 1f;
        for (int i = 0; i < discCount; i++)
        {
            var disc = discs[i];
            kept *= 1f - CalmDiscs.Inside(disc.z, (xz - new Vector2(disc.x, disc.y)).magnitude) * disc.w;
        }
        return kept;
    }

    public float Speed(float here, float kept, float least) => Mathf.Max(here + open * (kept - mine), least);

    public void FindDiscs(WeatherHereNow now, PaceSettings pace)
    {
        if (holding) return;
        None();
        var s = now.systems;
        if (!now.drivesSea || s == null || double.IsNaN(s.weatherTime)) return;
        float shown = Shown(now.firstBreeze, now.world);
        if (shown <= 0f) return;
        double clock = Storms.Clock(s.weatherTime, pace);
        CalmDiscs.Near(now.seed, clock, pace, now.at, DiscsWithin, found);
        if (found.Count == 0) return;
        found.Sort((a, b) => (World.Distance(a.At(clock), now.at) - a.radius).CompareTo(World.Distance(b.At(clock), now.at) - b.radius));
        for (int i = 0; i < found.Count && discCount < MostDiscs; i++)
        {
            var middle = World.Near(found[i].At(clock), now.at);
            float taken = shown * Taken(now.seed, middle, s);
            if (Mathf.Abs(taken) >= LeastTaken) Put(World.InScene(middle), found[i].radius, taken);
        }
        if (discCount == 0) return;
        open = OpenWind(now, s);
        mine = Kept(World.InScene(now.at));
    }

    public void Hold(CalmDiscs.Disc? held, SeaWeather weather)
    {
        if (held == null && !holding) return;
        None();
        holding = held != null;
        if (held is not { } d) return;
        Put(World.InScene(d.born), d.radius, 1f);
        open = weather.WindSpeed;
    }

    void None()
    {
        discCount = 0;
        open = 0f;
        mine = 1f;
    }

    void Put(Vector2 middle, float radius, float taken) => discs[discCount++] = new Vector4(middle.x, middle.y, radius, taken);

    static PaceSettings Never(PaceSettings pace, WeatherSetting days)
    {
        pace[days] = 0f;
        return pace;
    }

    static Vector2 WindAtPace(int seed, Vector2 xz, WeatherCells.Systems s, PaceSettings pace, out float still)
    {
        var kept = s.pace;
        s.pace = pace;
        var own = WeatherCells.Wind(seed, xz, s, out still);
        s.pace = kept;
        return own;
    }

    static float Taken(int seed, Vector2 middle, WeatherCells.Systems s)
    {
        float own = WindAtPace(seed, middle, s, Never(Never(s.pace, Calm.CalmDays), Fog.FogDays), out _).magnitude;
        return 1f - Calm.Factor(seed, middle, s.weatherTime, s.pace, s.hourShift, s, own);
    }

    static float OpenWind(WeatherHereNow now, WeatherCells.Systems s)
    {
        var own = WindAtPace(now.seed, now.at, s, Never(s.pace, Calm.CalmDays), out float still);
        return SeaWeather.Table(SeaWeather.Speeds, WeatherHere.FeltStrength(LandAndSeaBreeze.Blow(own, now.sky.storm, now.breeze, still), now.sky, still));
    }

    public static float Shown(WeatherHere.FirstBreeze b, double world)
    {
        if (b.strength <= 0f || b.toward.sqrMagnitude < 0.01f) return 1f;
        double since = world - b.until;
        return since <= 0.0 ? 0f : Mathf.SmoothStep(0f, 1f, (float)System.Math.Min(since / WeatherHere.BreezeFades, 1.0));
    }
}
