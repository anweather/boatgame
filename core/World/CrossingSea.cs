using UnityEngine;

// The wind and the sea a crossing in the core sails in (T28), as play's Sky and Sea make them round the player: at a place and a moment, the wind as it is felt there (WeatherAhead.At, WeatherHere.Felt) and the waves the last minutes' wind there raised (SeaWaves.Remembered on WeatherHere.Past), on the world's own seed. A crossing reads them at knots WindEvery apart, the knot ahead read at the place the boat is now, and sails in the sea and wind blended between, as play's Sea blends its ticks (B155), not in steps.
public sealed class CrossingSea
{
    public readonly OpenSea sea;
    public SeaWeather weather;
    public WeatherAhead.Moment moment;
    readonly int seed;
    readonly PaceSettings pace;
    readonly float hourShift, latitude, drift;
    readonly WeatherCells.Systems systems = new(), pastSystems = new();
    readonly float[] energy = new float[SeaWaves.BankSize], scratch = new float[SeaWaves.BankSize];
    float[] before = new float[SeaWaves.BankSize], after = new float[SeaWaves.BankSize];
    SeaWeather weatherBefore;
    double beforeAt, afterAt;
    bool knotted;

    public CrossingSea(int seed, PaceSettings pace, float hourShift = 0f, float latitude = Sky.DefaultLatitude, float drift = 1f)
    {
        this.seed = seed;
        this.pace = pace;
        this.hourShift = hourShift;
        this.latitude = latitude;
        this.drift = drift;
        var waves = new SeaWaves();
        waves.Bank(seed);
        sea = new OpenSea(waves);
    }

    public SeaWeather At(Vector3 place, double world)
    {
        Remember(place, world, energy);
        sea.waves.Set(energy, weather);
        sea.waves.Advance(world);
        return weather;
    }

    public void Ahead(Vector3 place, double world)
    {
        (before, after) = (after, before);
        weatherBefore = weather;
        beforeAt = afterAt;
        Remember(place, world, after);
        afterAt = world;
        if (knotted) return;
        knotted = true;
        System.Array.Copy(after, before, after.Length);
        weatherBefore = weather;
        beforeAt = world;
    }

    public Vector3 Blend(double world)
    {
        float f = afterAt > beforeAt ? Mathf.Clamp01((float)((world - beforeAt) / (afterAt - beforeAt))) : 1f;
        for (int i = 0; i < energy.Length; i++) energy[i] = Mathf.Lerp(before[i], after[i], f);
        sea.waves.Set(energy, weather);
        return Vector3.Lerp(weatherBefore.Wind, weather.Wind, f);
    }

    void Remember(Vector3 place, double world, float[] into)
    {
        var xz = new Vector2(place.x, place.z);
        moment = WeatherAhead.At(seed, xz, world, pace, hourShift, latitude, systems);
        weather = WeatherHere.Felt(weather, moment.wind, moment.local, moment.still, seed, moment.weather, pace);
        var now = weather;
        sea.waves.Remembered(t => WeatherHere.Past(now, t, seed, xz, drift, null, null, pastSystems, pace, default, hourShift), world, into, scratch);
    }
}
