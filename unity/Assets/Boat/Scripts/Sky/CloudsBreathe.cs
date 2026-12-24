using UnityEngine;

// Whether the clouds breathe (#1722, -clouds-breathe, off): the pace's setting of it, so that the host's is everybody's and a save keeps it; how much longer a shower that breathes grows, rains and is felt and how much farther it stands from the next (Showers asks); and how much of each the sky shows where it stands, which is how much of its wind there is (Settle). The wind itself is ShowerWind's.
public static class CloudsBreathe
{
    public static readonly WeatherSetting On = new("cloudsBreathe", 0f, 0f, 2f, "how hard a shower draws the wind in before its rain and blows it out with it (0: not at all, the wind as before; 1 when no number is given)", "clouds breathe {0:0.##}", 0.5f, bare: 1f);

    public static float Longer(PaceSettings pace) => pace[On] > 0f ? ShowerWind.LivesLonger : 1f;

    public static float Grows(PaceSettings pace) => Showers.Grows * (pace[On] > 0f ? ShowerWind.GrowsLonger : 1f);

    public static float Farther(PaceSettings pace) => pace[On] > 0f ? ShowerWind.StandsFarther : 1f;

    public static float After(PaceSettings pace) => pace[On] > 0f ? ShowerWind.Lingers : 0f;

    public static float Beyond(PaceSettings pace) => pace[On] > 0f ? Mathf.Max(ShowerWind.PullReach * Showers.MostRadius, ShowerWind.RunsAhead) : 0f;

    public static void Settle(int seed, double weather, WeatherCells.Systems s)
    {
        int count = s.showerCount;
        if (s.breathes <= 0f || count == 0) return;
        var by = WeatherCells.Steering(seed) * Showers.Drift;
        var drifted = new Vector2((float)(by.x * weather), (float)(by.y * weather));
        s.showerCount = 0;
        for (int k = 0; k < count; k++) s.showers[k].shown = Showers.Heaped(WeatherCells.At(seed, s.showers[k].at, drifted, s)) * s.breathes;
        s.showerCount = count;
    }
}
