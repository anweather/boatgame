using System.Globalization;
using System.IO;
using UnityEngine;

// The world's pace (B43, GLOSSARY: pace): how long a day is, the hour the world begins at, how fast the weather
// runs against the game clock and how far into the seed's weather the world begins. The day reads the hour from
// the world's clock through it (Sky.Days), and the weather's time is the world's clock times the weather's pace
// plus the weather's start (Weather): the sea's memory of the wind stays on the game clock. Read at the start from
// pace.json beside the save (not in a scripted run), then from the command line (-day-minutes, -start-hour,
// -weather-pace, -weather-start, -storm-in); the host's is everyone's (Net/NetWorld), a save keeps it, and the
// debug panel changes it in play.
// The storms (B50, Storms) are four more: how many days apart they come over a place (stormDays), how long one is
// overhead (stormMinutes), how long its signs come before it (signMinutes), and how many days of the seed's weather
// pass before the first (quietDays, the quiet start), with -storm-days, -storm-minutes, -sign-minutes and
// -quiet-days; and two for their sizes (B50): greatShare, the share of storms that are great (0.2, not on a beat),
// and stormDial, which scales every storm's size (1; 0.5 makes the great ones middling, 0 leaves only rain), with
// -great-share and -storm-dial; and four for the stormy seas (B50): seasKm, how far its middle is from the home
// island's (25), seasWideKm, how wide it is (12), seasShare, how much of the time a storm is overhead in it (0.8; 0
// takes it away), and seasGreat, the share of great storms in it (0.7), with -seas-km, -seas-wide-km, -seas-share
// and -seas-great; and three for the home waters (B55): homeKm, how far from the home island's middle no storm comes
// overhead (6), homeFadeKm, how far past that the calm fades out (4), and homeShare, how stormy they are as a share
// of the world's rate (0; 1 makes them like anywhere else), with -home-km, -home-fade-km and -home-share. A save or
// a host from before them leaves the world's own. Two numbers stay fixed in the code:
// TrackSpread, how far across its slot a low's track may lie each time the slot's low is born again (B48), and
// StormShare, the share of a cold front's towers that become storms (none since B50: the storms are Storms').
[System.Serializable]
public struct PaceSettings : Unity.Netcode.INetworkSerializeByMemcpy, System.IEquatable<PaceSettings>
{
    public float dayMinutes, startHour, weatherPace;
    public double weatherStart;
    public float stormDays, stormMinutes, signMinutes, quietDays;
    public float greatShare, stormDial;
    public float seasKm, seasWideKm, seasShare, seasGreat;
    public float homeKm, homeFadeKm, homeShare;

    public static PaceSettings Default => new()
    {
        dayMinutes = 20f, startHour = 10f, weatherPace = 1f, weatherStart = 0.0,
        stormDays = 1.5f, stormMinutes = 4f, signMinutes = 6f, quietDays = 1f, greatShare = 0.2f, stormDial = 1f,
        seasKm = 25f, seasWideKm = 12f, seasShare = 0.8f, seasGreat = 0.7f,
        homeKm = 6f, homeFadeKm = 4f, homeShare = 0f,
    };

    public bool Given => dayMinutes > 0f && weatherPace > 0f;

    public bool StormsGiven => stormDays > 0f && stormMinutes > 0f && signMinutes > 0f;

    public bool HomeGiven => homeKm > 0f || homeFadeKm > 0f || homeShare > 0f;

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
        return p.HomeGiven ? p : p.WithHomeOf(o);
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
        return p.WithHomeOf(o);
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
    };

    public bool Equals(PaceSettings o) => dayMinutes == o.dayMinutes && startHour == o.startHour && weatherPace == o.weatherPace && weatherStart == o.weatherStart
        && stormDays == o.stormDays && stormMinutes == o.stormMinutes && signMinutes == o.signMinutes && quietDays == o.quietDays
        && greatShare == o.greatShare && stormDial == o.stormDial
        && seasKm == o.seasKm && seasWideKm == o.seasWideKm && seasShare == o.seasShare && seasGreat == o.seasGreat
        && homeKm == o.homeKm && homeFadeKm == o.homeFadeKm && homeShare == o.homeShare;

    public override bool Equals(object o) => o is PaceSettings p && Equals(p);

    public override int GetHashCode() => System.HashCode.Combine(System.HashCode.Combine(dayMinutes, startHour, weatherPace, weatherStart), stormDays, stormMinutes, signMinutes, quietDays, greatShare, System.HashCode.Combine(stormDial, seasKm, seasWideKm, seasShare, seasGreat, homeKm, homeFadeKm, homeShare));

    public override string ToString() => string.Format(CultureInfo.InvariantCulture,
        "a day of {0:0.##} min, the world begins at {1:0.##} h, the weather at {2:0.##} times from {3:0.#} s into the seed's weather, a storm every {4:0.###} days {5:0.##} min overhead with {6:0.##} min of signs, none in the first {7:0.##} days, {8:0.##} of them great, the dial at {9:0.##}, the stormy seas {10:0.#} km off {11:0.#} km wide, a storm overhead {12:0.##} of the time there, {13:0.##} of them great, the home waters {14:0.#} km fading over {15:0.#} km, {16:0.##} as stormy",
        dayMinutes, startHour, weatherPace, weatherStart, stormDays, stormMinutes, signMinutes, quietDays, greatShare, stormDial, seasKm, seasWideKm, seasShare, seasGreat, homeKm, homeFadeKm, homeShare);
}

public static class Pace
{
    public const float TrackSpread = 0.5f, StormShare = 0f;

    public static PaceSettings Settings { get; private set; } = PaceSettings.Default;

    public static PaceSettings Mine { get; private set; } = PaceSettings.Default;

    public static string ReadFrom { get; private set; } = "the defaults";

    public static string FilePath => Path.Combine(Application.persistentDataPath, "pace.json");

    public static double DaySeconds => Settings.DaySeconds;

    public static float HourSeconds => (float)(Settings.DaySeconds / 24.0);

    public static double Weather(double world) => Settings.Weather(world);

    public static double WeatherNow => Settings.Weather(GameClock.World);

    static float stormInAtStart = float.NaN;

    public static bool StormInAsked(out float seconds)
    {
        seconds = stormInAtStart;
        stormInAtStart = float.NaN;
        return !float.IsNaN(seconds);
    }

    public static void Use(PaceSettings p)
    {
        if (!p.Given) return;
        Settings = p.FilledFrom(Settings).Fit();
    }

    public static void Change(PaceSettings next)
    {
        if (!next.Given) return;
        next = next.FilledFrom(Settings).Fit();
        double world = GameClock.World;
        var was = Settings;
        if (next.weatherPace != was.weatherPace && next.weatherStart == was.weatherStart)
            next.weatherStart = Weather(world) - world * next.weatherPace;
        var sky = Sky.Instance;
        if (sky != null && next.dayMinutes != was.dayMinutes && next.startHour == was.startHour)
            sky.HourShift = Mathf.Repeat((float)(sky.HourShift + 24.0 * (world / was.DaySeconds - world / next.DaySeconds)), 24f);
        Settings = next;
        Debug.Log("PACE changed in play: " + Settings);
    }

    public static void Keep()
    {
        var f = new PaceFile
        {
            dayMinutes = Settings.dayMinutes, startHour = Settings.startHour, weatherPace = Settings.weatherPace, weatherStart = Settings.weatherStart,
            stormDays = Settings.stormDays, stormMinutes = Settings.stormMinutes, signMinutes = Settings.signMinutes, quietDays = Settings.quietDays,
            greatShare = Settings.greatShare, stormDial = Settings.stormDial,
            seasKm = Settings.seasKm, seasWideKm = Settings.seasWideKm, seasShare = Settings.seasShare, seasGreat = Settings.seasGreat,
            homeKm = Settings.homeKm, homeFadeKm = Settings.homeFadeKm, homeShare = Settings.homeShare,
        };
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
        File.WriteAllText(FilePath, JsonUtility.ToJson(f, true).Replace("\r\n", "\n") + "\n");
        Debug.Log("PACE kept in " + FilePath + ": " + Settings);
    }

    [System.Serializable]
    class PaceFile
    {
        public float dayMinutes = 20f, startHour = 10f, weatherPace = 1f;
        public double weatherStart;
        public float stormDays = 1.5f, stormMinutes = 4f, signMinutes = 6f, quietDays = 1f, greatShare = 0.2f, stormDial = 1f;
        public float seasKm = 25f, seasWideKm = 12f, seasShare = 0.8f, seasGreat = 0.7f;
        public float homeKm = 6f, homeFadeKm = 4f, homeShare;
    }

    public static bool InFile(out PaceSettings kept)
    {
        kept = PaceSettings.Default;
        if (!File.Exists(FilePath)) return false;
        try
        {
            var f = new PaceFile();
            JsonUtility.FromJsonOverwrite(File.ReadAllText(FilePath), f);
            kept = new PaceSettings
            {
                dayMinutes = f.dayMinutes, startHour = f.startHour, weatherPace = f.weatherPace, weatherStart = f.weatherStart,
                stormDays = f.stormDays, stormMinutes = f.stormMinutes, signMinutes = f.signMinutes, quietDays = f.quietDays,
                greatShare = f.greatShare, stormDial = f.stormDial,
                seasKm = f.seasKm, seasWideKm = f.seasWideKm, seasShare = f.seasShare, seasGreat = f.seasGreat,
                homeKm = f.homeKm, homeFadeKm = f.homeFadeKm, homeShare = f.homeShare,
            };
            return kept.Given;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("PACE " + FilePath + " will not read (" + e.Message + "): the defaults");
            kept = PaceSettings.Default;
            return false;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AtStart()
    {
        var args = System.Environment.GetCommandLineArgs();
        var p = PaceSettings.Default;
        ReadFrom = "the defaults";
        stormInAtStart = float.NaN;
        if (System.Array.IndexOf(args, "-tour") < 0 && InFile(out var kept))
        {
            p = kept;
            ReadFrom = FilePath;
        }
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (!double.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out double v)) continue;
            bool given = true;
            switch (args[i])
            {
                case "-day-minutes": p.dayMinutes = (float)v; break;
                case "-start-hour": p.startHour = (float)v; break;
                case "-weather-pace": p.weatherPace = (float)v; break;
                case "-weather-start": p.weatherStart = v; break;
                case "-storm-in": stormInAtStart = (float)v; break;
                case "-storm-days": p.stormDays = (float)v; break;
                case "-storm-minutes": p.stormMinutes = (float)v; break;
                case "-sign-minutes": p.signMinutes = (float)v; break;
                case "-quiet-days": p.quietDays = (float)v; break;
                case "-great-share": p.greatShare = (float)v; break;
                case "-storm-dial": p.stormDial = (float)v; break;
                case "-seas-km": p.seasKm = (float)v; break;
                case "-seas-wide-km": p.seasWideKm = (float)v; break;
                case "-seas-share": p.seasShare = (float)v; break;
                case "-seas-great": p.seasGreat = (float)v; break;
                case "-home-km": p.homeKm = (float)v; break;
                case "-home-fade-km": p.homeFadeKm = (float)v; break;
                case "-home-share": p.homeShare = (float)v; break;
                default: given = false; break;
            }
            if (given && ReadFrom == "the defaults") ReadFrom = "the command line";
        }
        Mine = p.Given ? p.Fit() : PaceSettings.Default;
        Settings = Mine;
        if (ReadFrom != "the defaults") Debug.Log("PACE " + Settings + ", from " + ReadFrom);
    }
}
