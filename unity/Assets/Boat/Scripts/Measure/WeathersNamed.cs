using System.Collections.Generic;

// The weathers a measurer can ask for by a word, each held as a view's is (ViewWeather, BenchScene): for the recording's views of home in every weather (FormsRecorded) and for a scripted player's trip that must meet the same weather each time (HomeTried).
public static class WeathersNamed
{
    public static readonly Dictionary<string, ViewWeather> All = new()
    {
        ["fair"] = ViewWeather.Fair(2f, 0.4f),
        ["still"] = ViewWeather.Fair(0f, 0.4f).Glassy(),
        ["wind"] = ViewWeather.Fair(4f, 0.5f),
        ["rain"] = ViewWeather.Under(3f, new WeatherCells.Local { humidity = 0.95f, overcast = 0.85f, stratus = 0.7f, rainSheet = 0.6f }),
        ["storm"] = ViewWeather.StormOverhead,
        ["seen"] = ViewWeather.Fair(2f, 0.5f).WithStorm(18f, 335f, 0.75f),
        ["fog"] = ViewWeather.Fair(1f, 0.4f).InFog(),
    };
}
