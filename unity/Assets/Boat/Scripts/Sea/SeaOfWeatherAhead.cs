using UnityEngine;

// The sea the weather ahead raises (R22): the waves at a place and a moment grown from the wind the weather ahead
// gives there over the sea's memory of the last minutes (SeaWaves.Lags), and the highest a storm raises, worked out
// as the game's sea grows them.
public static class SeaOfWeatherAhead
{
    public static float Sea(int seed, Vector2 place, double world, PaceSettings pace, SeaWaves waves, float[] energy, float[] scratch, WeatherCells.Systems s)
    {
        waves.Bank(seed);
        System.Array.Clear(energy, 0, energy.Length);
        var memory = SeaWaves.Memory;
        var weather = default(SeaWeather);
        for (int j = 0; j < SeaWaves.Lags.Length; j++)
        {
            var m = WeatherAhead.At(seed, place, world - SeaWaves.Lags[j], pace, 0f, 15f, s, false);
            var felt = new SeaWeather { windStrength = m.strength, seaBelow = m.strength - m.seaStrength, windToward = m.wind.sqrMagnitude > 0.01f ? m.wind.normalized : Vector2.right };
            if (j == 0) weather = felt;
            waves.WindSea(felt, scratch);
            for (int i = 0; i < energy.Length; i++) energy[i] += memory[SeaWaves.Band(i), j] * scratch[i];
        }
        SeaWaves.Grown(energy);
        waves.Set(energy, weather);
        return waves.SignificantHeight;
    }

    public static float HighestSea(int seed, Vector2 place, WeatherAhead.Storm storm, PaceSettings pace, double step = 15.0)
    {
        var waves = new SeaWaves();
        var energy = new float[SeaWaves.BankSize];
        var scratch = new float[SeaWaves.BankSize];
        var s = new WeatherCells.Systems();
        double end = (double.IsNaN(storm.leaves) ? storm.arrives + 600.0 : storm.leaves) + 240.0;
        float most = 0f;
        for (double t = storm.arrives - 60.0; t <= end; t += step) most = Mathf.Max(most, Sea(seed, place, t, pace, waves, energy, scratch, s));
        return most;
    }
}
