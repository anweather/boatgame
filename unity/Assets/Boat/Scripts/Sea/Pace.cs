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
// How often storms come (B48) is three numbers beside it, fixed in the code: TrackSpread, how far across its slot a
// low's track may lie each time the slot's low is born again (0.5: anywhere in it, so every place is crossed now and
// then); StormShare, the share of a cold front's towers that become storms; QuietStart, the seed's weather's first
// seconds in which no grid low's tower that lives then becomes a storm (the quiet start).
[System.Serializable]
public struct PaceSettings : Unity.Netcode.INetworkSerializeByMemcpy, System.IEquatable<PaceSettings>
{
    public float dayMinutes, startHour, weatherPace;
    public double weatherStart;

    public static PaceSettings Default => new() { dayMinutes = 48f, startHour = 10f, weatherPace = 1f, weatherStart = 0.0 };

    public bool Given => dayMinutes > 0f && weatherPace > 0f;

    public double DaySeconds => dayMinutes * 60.0;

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
    };

    public bool Equals(PaceSettings o) => dayMinutes == o.dayMinutes && startHour == o.startHour && weatherPace == o.weatherPace && weatherStart == o.weatherStart;

    public override bool Equals(object o) => o is PaceSettings p && Equals(p);

    public override int GetHashCode() => System.HashCode.Combine(dayMinutes, startHour, weatherPace, weatherStart);

    public override string ToString() => string.Format(CultureInfo.InvariantCulture,
        "a day of {0:0.##} min, the world begins at {1:0.##} h, the weather at {2:0.##} times from {3:0.#} s into the seed's weather",
        dayMinutes, startHour, weatherPace, weatherStart);
}

public static class Pace
{
    public const float TrackSpread = 0.5f, StormShare = 0.75f, QuietStart = 2400f;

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

    public static void Use(PaceSettings p) => Settings = p.Given ? p.Fit() : Settings;

    public static void Change(PaceSettings next)
    {
        if (!next.Given) return;
        next = next.Fit();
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
        var f = new PaceFile { dayMinutes = Settings.dayMinutes, startHour = Settings.startHour, weatherPace = Settings.weatherPace, weatherStart = Settings.weatherStart };
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
        File.WriteAllText(FilePath, JsonUtility.ToJson(f, true).Replace("\r\n", "\n") + "\n");
        Debug.Log("PACE kept in " + FilePath + ": " + Settings);
    }

    [System.Serializable]
    class PaceFile
    {
        public float dayMinutes = 48f, startHour = 10f, weatherPace = 1f;
        public double weatherStart;
    }

    public static bool InFile(out PaceSettings kept)
    {
        kept = PaceSettings.Default;
        if (!File.Exists(FilePath)) return false;
        try
        {
            var f = new PaceFile();
            JsonUtility.FromJsonOverwrite(File.ReadAllText(FilePath), f);
            kept = new PaceSettings { dayMinutes = f.dayMinutes, startHour = f.startHour, weatherPace = f.weatherPace, weatherStart = f.weatherStart };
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
                default: given = false; break;
            }
            if (given && ReadFrom == "the defaults") ReadFrom = "the command line";
        }
        Mine = p.Given ? p.Fit() : PaceSettings.Default;
        Settings = Mine;
        if (ReadFrom != "the defaults") Debug.Log("PACE " + Settings + ", from " + ReadFrom);
    }
}
