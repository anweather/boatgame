using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Every great city of the world stood in by a scripted player (HomeTried's deed cities <seconds>), for the recording of the shaders' forms (FormsRecorded, tools/measure/play/forms.mjs): flown over until it is laid, then at eye height at CityLooks' places, by day at the sea, the quay, the market, the streets, the squares, the stairs, the slip, the great house and one town, and at a few of them at dusk, at night and in rain. Says each city stood in, and NOT where one was not laid.
public static class CitiesTried
{
    const string Asked = "cities";
    const float LaidWithin = 300f, Over = 70f, Off = 600f, Noon = 12f, Dusk = 18.3f, Night = 21f;

    static readonly string[] AtLessHours = { "sea-100m", "quay", "market1", "main0" };

    public static IEnumerator Deed(string[] w, System.Action<string> say) => w[0] == Asked ? All(float.Parse(w[1], CultureInfo.InvariantCulture), say) : null;

    static IEnumerator All(float seconds, System.Action<string> say)
    {
        int seed = Islands.Instance.seed, stood = 0;
        if (!(IslandPlan.Source is MadeIslands made))
        {
            say("NOT in any city: no made islands");
            yield break;
        }
        foreach (var theme in CityThemes.All)
        {
            if (!(made.CityOf(seed, theme.id) is { } placed)) continue;
            stood++;
            yield return Stood(theme.id, placed.centre, seconds, say);
        }
        BenchScene.ItsOwnWeather();
        say((stood > 0 ? "" : "NOT ") + "stood in " + stood + " cities of world " + seed);
    }

    static bool Laid(string theme) => CitiesInWorld.Instance != null && CitiesInWorld.Instance.LaidHere && CitiesInWorld.Instance.Laid.theme == theme;

    static IEnumerator Stood(string theme, Vector2 middle, float seconds, System.Action<string> say)
    {
        FormsRecorded.At("city-" + theme);
        BenchScene.Weather(WeathersNamed.All["fair"]);
        var off = (World.HomeCentre - middle).normalized * Off;
        CityStandMeasured.FlyTo(new Vector3(middle.x + off.x, Over, middle.y + off.y), new Vector3(middle.x, 0f, middle.y));
        double until = GameClock.RealSeconds + LaidWithin;
        while (!Laid(theme) && GameClock.RealSeconds < until) yield return null;
        if (!Laid(theme))
        {
            say("NOT laid: the city of " + theme);
            yield break;
        }
        while (!Islands.Instance.Ready && GameClock.RealSeconds < until) yield return null;
        var city = CitiesInWorld.Instance.Laid;
        var eyes = CityLooks.Eyes(city);
        yield return At(Noon, eyes, seconds);
        var few = eyes.FindAll(e => System.Array.IndexOf(AtLessHours, e.name) >= 0);
        yield return At(Dusk, few, seconds);
        yield return At(Night, few, seconds);
        BenchScene.Weather(WeathersNamed.All["rain"]);
        yield return At(Noon, few, seconds);
        say("stood in " + city.Plan.name + ", the city of " + theme + ": " + eyes.Count + " places");
    }

    static IEnumerator At(float hour, List<(string name, Vector3 eye, Vector3 at)> eyes, float seconds)
    {
        foreach (var (_, eye, at) in eyes)
        {
            CityStandMeasured.FlyTo(eye, at);
            var sky = SkyInScene.Handed;
            sky.ShiftHour(Mathf.Repeat(hour - sky.Hour, 24f));
            yield return GameClock.WaitReal(seconds);
        }
    }
}
