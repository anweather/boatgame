// What the two-player test report (NetSession, -net-report) says of the sky and the sea, a line a second, registered here (R03): the hour after the clocks, the wind the sails feel here, then the pace, the storms, the weather's kinds and the sky's storm, calm, sun, wind speed and fog.
using System.Globalization;
using UnityEngine;

public static class SkyInTheNetReport
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register()
    {
        NetTests.Reports(110, sb => sb.Append(string.Format(CultureInfo.InvariantCulture, " hour={0:0.000}", Sky.Instance != null ? Sky.Instance.hour : -1f)));
        NetTests.Reports(300, sb =>
        {
            if (Sea.Instance == null) return;
            var w = Sea.Instance.weather;
            sb.Append(string.Format(CultureInfo.InvariantCulture, " | wind toward {0:0.00} at {1:0.000} breeze ", Mathf.Repeat(Mathf.Atan2(w.windToward.x, w.windToward.y) * Mathf.Rad2Deg, 360f), w.windStrength));
        });
        NetTests.Reports(400, Weather);
    }

    static void Weather(System.Text.StringBuilder sb)
    {
        var inv = CultureInfo.InvariantCulture;
        var pace = Pace.Settings;
        sb.Append(string.Format(inv, " | pace day={0:0.###} begins={1:0.###} weather={2:0.###} from={3:0.###} weathertime={4:0.00}", pace.dayMinutes, pace.startHour, pace.weatherPace, pace.weatherStart, Pace.WeatherNow));
        sb.Append(string.Format(inv, " storms every={0:0.###} lasting={1:0.###} signs={2:0.###} quiet={3:0.###}", pace[Storms.StormDays], pace[Storms.StormMinutes], pace[Storms.SignMinutes], pace[Storms.QuietDays]));
        sb.Append(string.Format(inv, " home={0:0.###} fade={1:0.###} homeshare={2:0.###}", pace[Storms.HomeKm], pace[Storms.HomeFadeKm], pace[Storms.HomeShare]));
        sb.Append(" kinds");
        foreach (var setting in WeatherKinds.Settings) sb.Append(' ').Append(setting.name).Append('=').Append(pace[setting].ToString("0.###", inv));
        var sky = Sky.Instance;
        var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        if (sky != null)
        {
            sb.Append(string.Format(inv, " storm={0:0.0000} stormnow={1:0.0000}", sky.Here.storm,
                WeatherAhead.At(sky.seed, new Vector2(eye.x, eye.z), GameClock.World, pace, sky.HourShift, sky.latitude, new WeatherCells.Systems()).storm));
            sb.Append(string.Format(inv, " calm={0:0.0000}", sky.CalmHere));
            sb.Append(string.Format(inv, " sun={0:0.0} windspeed={1:0.00}", Mathf.Asin(Sky.SunDirection(sky.hour, sky.latitude).y) * Mathf.Rad2Deg, Sea.Instance != null ? Sea.Instance.weather.WindSpeed : -1f));
            sb.Append(string.Format(inv, " fog={0:0.0000} see={1:0.0}", sky.FogHere, sky.SeeHere));
        }
    }
}
