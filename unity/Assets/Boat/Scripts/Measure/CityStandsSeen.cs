using System.Collections;
using System.Globalization;
using System.IO;
using UnityEngine;

// What one sees of a great city while it comes to stand (#1818, #1820; tools/measure/city/stands.mjs): with -city-stands <folder> a picture at each of At seconds after its island is raised, and a line then of what of it stands; then the game ends.
public class CityStandsSeen : MonoBehaviour
{
    const string Flag = "-city-stands";
    const float RaisedWithin = 300f, StandsWithin = 200f, PictureTakes = 1f;
    static readonly float[] At = { 0f, 5f, 10f, 20f, 45f };
    string folder;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        if (!CommandLine.Has(Flag) || CityStart.In) return;
        new GameObject("City stands").AddComponent<CityStandsSeen>().folder = SwitchValue.Folder(Flag, "city-stands");
    }

    static CityScene City => CitiesInWorld.Instance != null ? CitiesInWorld.Instance.Laid : null;

    static void Say(string format, params object[] args) => Debug.Log("CITY STANDS " + string.Format(CultureInfo.InvariantCulture, format, args));

    IEnumerator Start()
    {
        Directory.CreateDirectory(folder);
        double until = GameClock.WorkerSeconds + RaisedWithin;
        while (GameClock.WorkerSeconds < until && (City == null || City.RaisedAt < 0f)) yield return null;
        if (City == null || City.RaisedAt < 0f)
        {
            Say("FAILED: no city's island was raised");
            MeasuredEnd.Quit();
            yield break;
        }
        double from = GameClock.WorkerSeconds;
        foreach (float at in At)
        {
            while (GameClock.WorkerSeconds - from < at) yield return null;
            Say("{0:0} s: {1}", at, City == null ? "gone" : City.Laid ? "all of it stands" : City.SeenWhole ? "seen whole" : "under way");
            ScreenCapture.CaptureScreenshot(Path.Combine(folder, string.Format(CultureInfo.InvariantCulture, "at-{0:00}.png", at)));
        }
        while (City != null && !City.Laid && GameClock.WorkerSeconds - from < StandsWithin) yield return null;
        yield return MeasurerWait.Game(PictureTakes);
        Say("done");
        MeasuredEnd.Quit();
    }
}
