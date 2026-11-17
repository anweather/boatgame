using System.Globalization;
using UnityEngine;

// The world's pace as numbers (B43, B50, B55, B61; Pace.cs says what each one is): the settings a world is played at, shared between players and kept in a save, and the pace the world is at now. No engine in it, so the .NET build (core/) has the same pace; reading it from a file and the command line, and changing it in play, are in Pace.cs.
[System.Serializable]
public struct PaceSettings : Unity.Netcode.INetworkSerializeByMemcpy, System.IEquatable<PaceSettings>
{
    public float dayMinutes, startHour, weatherPace;
    public double weatherStart;
    public float stormDays, stormMinutes, signMinutes, quietDays;
    public float greatShare, stormDial;
    public float seasKm, seasWideKm, seasShare, seasGreat;
    public float homeKm, homeFadeKm, homeShare;
    public float seaBreeze, landBreeze, breezeKm;
    public float seaBreezeFrom, seaBreezeMost, seaBreezeTo, landBreezeFrom, landBreezeMost, landBreezeTo;

    public static PaceSettings Default => new()
    {
        dayMinutes = 20f, startHour = 10f, weatherPace = 1f, weatherStart = 0.0,
        stormDays = 1.5f, stormMinutes = 4f, signMinutes = 6f, quietDays = 1f, greatShare = 0.2f, stormDial = 1f,
        seasKm = 25f, seasWideKm = 12f, seasShare = 0.8f, seasGreat = 0.7f,
        homeKm = 6f, homeFadeKm = 4f, homeShare = 0f,
        seaBreeze = 2f, landBreeze = 3f, breezeKm = 3f,
        seaBreezeFrom = 11f, seaBreezeMost = 15f, seaBreezeTo = 20f, landBreezeFrom = 21f, landBreezeMost = 5.5f, landBreezeTo = 11f,
    };

    public bool Given => dayMinutes > 0f && weatherPace > 0f;

    public bool StormsGiven => stormDays > 0f && stormMinutes > 0f && signMinutes > 0f;

    public bool HomeGiven => homeKm > 0f || homeFadeKm > 0f || homeShare > 0f;

    public bool BreezeGiven => seaBreeze > 0f || landBreeze > 0f || breezeKm > 0f || seaBreezeFrom > 0f || seaBreezeMost > 0f || seaBreezeTo > 0f
        || landBreezeFrom > 0f || landBreezeMost > 0f || landBreezeTo > 0f;

    public PaceSettings WithBreezeOf(PaceSettings o)
    {
        var p = this;
        p.seaBreeze = o.seaBreeze;
        p.landBreeze = o.landBreeze;
        p.breezeKm = o.breezeKm;
        p.seaBreezeFrom = o.seaBreezeFrom;
        p.seaBreezeMost = o.seaBreezeMost;
        p.seaBreezeTo = o.seaBreezeTo;
        p.landBreezeFrom = o.landBreezeFrom;
        p.landBreezeMost = o.landBreezeMost;
        p.landBreezeTo = o.landBreezeTo;
        return p;
    }

    public PaceSettings WithHomeOf(PaceSettings o)
    {
        var p = this;
        p.homeKm = o.homeKm;
        p.homeFadeKm = o.homeFadeKm;
        p.homeShare = o.homeShare;
        return p;
    }

    public PaceSettings FilledFrom(PaceSettings o)
    {
        var p = StormsGiven ? this : WithStormsOf(o);
        p = p.HomeGiven ? p : p.WithHomeOf(o);
        return p.BreezeGiven ? p : p.WithBreezeOf(o);
    }

    public PaceSettings WithStormsOf(PaceSettings o)
    {
        var p = this;
        p.stormDays = o.stormDays;
        p.stormMinutes = o.stormMinutes;
        p.signMinutes = o.signMinutes;
        p.quietDays = o.quietDays;
        p.greatShare = o.greatShare;
        p.stormDial = o.stormDial;
        p.seasKm = o.seasKm;
        p.seasWideKm = o.seasWideKm;
        p.seasShare = o.seasShare;
        p.seasGreat = o.seasGreat;
        return p.WithHomeOf(o).WithBreezeOf(o);
    }

    public double DaySeconds => dayMinutes * 60.0;

    public double StormSeconds => stormDays * DaySeconds;

    public double QuietSeconds => quietDays * DaySeconds;

    public double Weather(double world) => world * weatherPace + weatherStart;

    public double WorldAt(double weather) => (weather - weatherStart) / weatherPace;

    public double Days(double world, float hourShift) => world / DaySeconds + (startHour + hourShift) / 24.0;

    public float HourAt(double world, float hourShift) => (float)(Days(world, hourShift) % 1.0 * 24.0);

    public PaceSettings Fit() => new()
    {
        dayMinutes = Mathf.Clamp(dayMinutes, 1f, 24f * 60f),
        startHour = Mathf.Repeat(startHour, 24f),
        weatherPace = Mathf.Clamp(weatherPace, 0.05f, 60f),
        weatherStart = double.IsNaN(weatherStart) || double.IsInfinity(weatherStart) ? 0.0 : weatherStart,
        stormDays = Mathf.Clamp(stormDays, 0.05f, 100f),
        stormMinutes = Mathf.Clamp(stormMinutes, 0.5f, 60f),
        signMinutes = Mathf.Clamp(signMinutes, 1f, 60f),
        quietDays = Mathf.Clamp(quietDays, 0f, 100f),
        greatShare = Mathf.Clamp01(greatShare),
        stormDial = Mathf.Clamp(stormDial, 0f, 2f),
        seasKm = Mathf.Clamp(seasKm, 0f, 500f),
        seasWideKm = Mathf.Clamp(seasWideKm, 0f, 200f),
        seasShare = Mathf.Clamp(seasShare, 0f, 0.95f),
        seasGreat = Mathf.Clamp01(seasGreat),
        homeKm = Mathf.Clamp(homeKm, 0f, 200f),
        homeFadeKm = Mathf.Clamp(homeFadeKm, 0f, 100f),
        homeShare = Mathf.Clamp01(homeShare),
        seaBreeze = Mathf.Clamp(seaBreeze, 0f, 4f),
        landBreeze = Mathf.Clamp(landBreeze, 0f, 4f),
        breezeKm = Mathf.Clamp(breezeKm, 0f, 50f),
        seaBreezeFrom = Mathf.Repeat(seaBreezeFrom, 24f),
        seaBreezeMost = Mathf.Repeat(seaBreezeMost, 24f),
        seaBreezeTo = Mathf.Repeat(seaBreezeTo, 24f),
        landBreezeFrom = Mathf.Repeat(landBreezeFrom, 24f),
        landBreezeMost = Mathf.Repeat(landBreezeMost, 24f),
        landBreezeTo = Mathf.Repeat(landBreezeTo, 24f),
    };

    public bool Equals(PaceSettings o) => dayMinutes == o.dayMinutes && startHour == o.startHour && weatherPace == o.weatherPace && weatherStart == o.weatherStart
        && stormDays == o.stormDays && stormMinutes == o.stormMinutes && signMinutes == o.signMinutes && quietDays == o.quietDays
        && greatShare == o.greatShare && stormDial == o.stormDial
        && seasKm == o.seasKm && seasWideKm == o.seasWideKm && seasShare == o.seasShare && seasGreat == o.seasGreat
        && homeKm == o.homeKm && homeFadeKm == o.homeFadeKm && homeShare == o.homeShare
        && seaBreeze == o.seaBreeze && landBreeze == o.landBreeze && breezeKm == o.breezeKm
        && seaBreezeFrom == o.seaBreezeFrom && seaBreezeMost == o.seaBreezeMost && seaBreezeTo == o.seaBreezeTo
        && landBreezeFrom == o.landBreezeFrom && landBreezeMost == o.landBreezeMost && landBreezeTo == o.landBreezeTo;

    public override bool Equals(object o) => o is PaceSettings p && Equals(p);

    public override int GetHashCode() => System.HashCode.Combine(System.HashCode.Combine(dayMinutes, startHour, weatherPace, weatherStart), stormDays, stormMinutes, signMinutes, quietDays, greatShare, System.HashCode.Combine(stormDial, seasKm, seasWideKm, seasShare, seasGreat, homeKm, homeFadeKm, System.HashCode.Combine(homeShare, seaBreeze, landBreeze, breezeKm, seaBreezeFrom, seaBreezeMost, seaBreezeTo, System.HashCode.Combine(landBreezeFrom, landBreezeMost, landBreezeTo))));

    public override string ToString() => string.Format(CultureInfo.InvariantCulture,
        "a day of {0:0.##} min, the world begins at {1:0.##} h, the weather at {2:0.##} times from {3:0.#} s into the seed's weather, a storm every {4:0.###} days {5:0.##} min overhead with {6:0.##} min of signs, none in the first {7:0.##} days, {8:0.##} of them great, the dial at {9:0.##}, the stormy seas {10:0.#} km off {11:0.#} km wide, a storm overhead {12:0.##} of the time there, {13:0.##} of them great, the home waters {14:0.#} km fading over {15:0.#} km, {16:0.##} as stormy, the sea breeze to wind level {17:0.##} from {18:0.##} h, strongest at {19:0.##} h, to {20:0.##} h, the land breeze to {21:0.##} from {22:0.##} h, strongest at {23:0.##} h, to {24:0.##} h, {25:0.##} km out",
        dayMinutes, startHour, weatherPace, weatherStart, stormDays, stormMinutes, signMinutes, quietDays, greatShare, stormDial, seasKm, seasWideKm, seasShare, seasGreat, homeKm, homeFadeKm, homeShare,
        seaBreeze, seaBreezeFrom, seaBreezeMost, seaBreezeTo, landBreeze, landBreezeFrom, landBreezeMost, landBreezeTo, breezeKm);
}

public static partial class Pace
{
    public const float TrackSpread = 0.5f, StormShare = 0f;

    public static PaceSettings Settings { get; private set; } = PaceSettings.Default;

    public static PaceSettings Mine { get; private set; } = PaceSettings.Default;

    public static double DaySeconds => Settings.DaySeconds;

    public static float HourSeconds => (float)(Settings.DaySeconds / 24.0);

    public static double Weather(double world) => Settings.Weather(world);

    public static void Use(PaceSettings p)
    {
        if (!p.Given) return;
        Settings = p.FilledFrom(Settings).Fit();
    }
}
