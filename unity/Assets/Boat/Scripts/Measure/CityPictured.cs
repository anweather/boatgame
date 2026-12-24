using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

// A great city in the sailing world pictured from where a crew first sees it (CityVisit): by day from the sea 1 km and 300 m off its quay's end and from the quay; at night (-city-visit-night <hour>, F53) from 1, 5 and 10 km off under a fair sky held at that hour, its lit windows and its skyline said.
public sealed class CityPictured
{
    const string NightFlag = "-city-visit-night";
    const float Settles = 6f, FarSettles = 14f, FarFrom = 2500f, EyeOverTheSea = 4f;

    static readonly float[] NightFrom = { 1000f, 5000f, 10000f };

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    readonly CityScene city;
    readonly Vector3 seaward;
    readonly string folder;
    readonly float sea = SeaInScene.Handed.Level;

    public CityPictured(CityScene city, Vector3 seaward, string folder)
    {
        this.city = city;
        this.seaward = seaward;
        this.folder = folder;
    }

    public static bool AtNight(out float hour) => SwitchValue.Number(NightFlag, out hour);

    Vector3 FromTheSea(float off) => city.World(new Vector3(city.Plan.quayEnd.x, 0f, city.Plan.quayEnd.y)) + seaward * off + Vector3.up * (sea + EyeOverTheSea);

    Vector3 Middle => city.World(new Vector3(city.Plan.centre.x, 0f, city.Plan.centre.y)) + Vector3.up * (sea + 10f);

    static void Land(Sailor s)
    {
        s.TestLook(() => null);
        s.Fly(false);
    }

    public IEnumerator ByDay()
    {
        var s = Sailor.Mine;
        if (s == null) yield break;
        var market = city.Plan.market;
        var shots = new[]
        {
            ("sea-1km", FromTheSea(1000f), Middle),
            ("sea-300m", FromTheSea(300f), Middle),
            ("quay", city.QuayMiddle() + Vector3.up * s.standHeight, city.World(new Vector3(market.x, city.GroundLocal(market) + 3f, market.y))),
        };
        foreach (var (name, eye, at) in shots)
        {
            CityStandMeasured.FlyTo(eye, at);
            yield return MeasurerWait.Game(Settles);
            string file = Path.Combine(folder, name + ".png");
            ScreenCapture.CaptureScreenshot(file);
            yield return MeasurerWait.Game(1f);
            CityVisit.Say("picture " + name + ": " + file);
        }
        Land(s);
    }

    public IEnumerator Night(float hour)
    {
        var s = Sailor.Mine;
        var sky = SkyInScene.Handed.InScene;
        if (s == null || sky == null) yield break;
        var fair = ViewWeather.Fair(2f, 0.2f);
        var heldBefore = sky.held;
        sky.held = (at, into) => fair.Hold(sky.seed, at, into);
        foreach (float off in NightFrom)
        {
            CityStandMeasured.FlyTo(FromTheSea(off), Middle);
            sky.ShiftHour(Mathf.Repeat(hour - sky.hour, 24f));
            yield return MeasurerWait.Game(off > FarFrom ? FarSettles : Settles);
            sky.ShiftHour(Mathf.Repeat(hour - sky.hour, 24f));
            yield return MeasurerWait.Game(0.5f);
            string name = "night-" + (off / 1000f).ToString("0", Inv) + "km";
            string file = Path.Combine(folder, name + ".png");
            ScreenCapture.CaptureScreenshot(file);
            yield return MeasurerWait.Game(1f);
            CityVisit.Say(string.Format(Inv, "picture {0} at {1:0.00} h: {2}; windows {3}; skyline {4}", name, sky.hour, file, CityWindowsShown.Instance != null ? CityWindowsShown.Instance.LitNow + " lit of " + CityWindowsShown.Instance.Buildings : "none", CitiesInWorld.Instance != null ? CitiesInWorld.Instance.SkylineSaid : "none"));
        }
        sky.held = heldBefore;
        Land(s);
    }
}
