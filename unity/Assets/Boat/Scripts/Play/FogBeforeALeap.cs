using System.Collections.Generic;
using UnityEngine;

// The fog planned round a leap's places before anything asks it (B504, #1288): each frame, early in Update and in LateUpdate, the world's clock and the places that ask the weather (every boat, every player, the eye) are watched; when the clock moves on more than WorldLeaps or a place more than PlaceLeaps in one frame, the fog banks round every place (and round the eye as far as a bank is seen coming, Fog.BankSeenFrom), now, as far back as the sea remembers (SeaWaves.Lags) and as far ahead as the calm water looks (CalmWater, which reads the wind with no calm), are planned together on every core while the frame waits (Fog.PlanAll), so the boats, the session, the sea and the sky that ask next find them planned. The wait is said once a leap (FOG BEFORE A LEAP).
[DefaultExecutionOrder(-1000)]
public class FogBeforeALeap : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const double WorldLeaps = 10.0;
    public const float PlaceLeaps = 1000f, CalmAhead = 60f;

    readonly List<Vector2> places = new(), were = new(), eyes = new();
    readonly List<double> weathers = new();
    double was = double.NaN;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Make()
    {
        var go = new GameObject("Fog before a leap");
        DontDestroyOnLoad(go);
        go.AddComponent<FogBeforeALeap>();
    }

    void Update()
    {
        using var cost = Cost.Of("FogBeforeALeap.Update");
        Watch();
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("FogBeforeALeap.LateUpdate");
        Watch();
    }

    void Watch()
    {
        if (!theSky.Here) return;
        Gather();
        double world = GameClock.World;
        bool leapt = !double.IsNaN(was) && System.Math.Abs(world - was) > WorldLeaps || Moved();
        was = world;
        were.Clear();
        were.AddRange(places);
        if (!leapt || places.Count == 0) return;
        var pace = Pace.Settings;
        var lags = SeaWaves.Lags;
        weathers.Clear();
        weathers.Add(pace.Weather(world));
        weathers.Add(pace.Weather(System.Math.Max(0.0, world - lags[lags.Length - 1])));
        weathers.Add(pace.Weather(world + CalmWater.Earliest + CalmWater.Samples * CalmWater.Step + CalmAhead));
        float began = GameClock.RealSeconds;
        int planned = Fog.PlanAll(theSky.Seed, places, weathers, pace, 0f);
        var eye = Camera.main;
        if (eye != null)
        {
            eyes.Clear();
            eyes.Add(new Vector2(eye.transform.position.x, eye.transform.position.z));
            planned += Fog.PlanAll(theSky.Seed, eyes, weathers, pace, Fog.BankSeenFrom);
            var uncalmed = pace;
            uncalmed[Calm.CalmDays] = 0f;
            planned += Fog.PlanAll(theSky.Seed, eyes, weathers, uncalmed, 0f);
        }
        if (planned > 0)
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "FOG BEFORE A LEAP at world {0:0.0} s: {1} bank plans round {2} places found together in {3:0.000} s", world, planned, places.Count, GameClock.RealSeconds - began));
    }

    void Gather()
    {
        places.Clear();
        foreach (var b in Every<Boat>.All)
            if (b != null) places.Add(new Vector2(b.transform.position.x, b.transform.position.z));
        foreach (var s in Every<Sailor>.All)
            if (s != null) places.Add(new Vector2(s.transform.position.x, s.transform.position.z));
        var eye = Camera.main;
        if (eye != null) places.Add(new Vector2(eye.transform.position.x, eye.transform.position.z));
    }

    bool Moved()
    {
        if (were.Count != places.Count) return were.Count > 0;
        for (int k = 0; k < places.Count; k++)
            if ((places[k] - were[k]).sqrMagnitude > PlaceLeaps * PlaceLeaps) return true;
        return false;
    }
}
