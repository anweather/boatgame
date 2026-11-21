using UnityEngine;

// The wind and the sea a crossing in the core sails in (T28), as play's Sky and Sea make them round the player: at a place and a moment, the wind as it is felt there (WeatherAhead.At, WeatherHere.Felt) and the waves the last minutes' wind there raised (SeaWaves.Remembered on WeatherHere.Past), on the world's own seed.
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
        var xz = new Vector2(place.x, place.z);
        moment = WeatherAhead.At(seed, xz, world, pace, hourShift, latitude, systems);
        weather = WeatherHere.Felt(weather, moment.wind, moment.local, moment.still, seed, moment.weather, pace);
        var now = weather;
        sea.waves.Remembered(t => WeatherHere.Past(now, t, seed, xz, drift, null, null, pastSystems, pace, default), world, energy, scratch);
        sea.waves.Set(energy, weather);
        sea.waves.Advance(world);
        return weather;
    }
}
