using System.Globalization;
using System.IO;
using UnityEngine;

// The world's pace (B43, GLOSSARY: pace): how long a day is, the hour the world begins at, how fast the weather runs against the game clock and how far into the seed's weather the world begins, and each kind of weather's settings (W01: declared by the kind, WeatherKind; storms, the stormy seas, the home waters, the land and sea breezes, calm, fog). Read at the start from pace.json beside the save (not in a scripted run), then from the command line (-day-minutes, -start-hour, -weather-pace, -weather-start, -storm-in, -calm-in, -fog-in, and each setting by its name, -storm-days for stormDays); the host's is everyone's (Net/NetWorld), a save keeps it (a kind a save or a host lacks stays the world's), and the debug panel changes it in play. Two numbers stay fixed in the code: TrackSpread, how far across its slot a low's track may lie each time the slot's low is born again (B48), and StormShare, the share of a cold front's towers that become storms (none since B50: the storms are Storms').
public static partial class Pace
{
    static readonly ISky theSky = SkyInScene.Handed;

    public static string ReadFrom { get; private set; } = "the defaults";

    public static string FilePath => Path.Combine(GameFolder.Path, "pace.json");

    public static double WeatherNow => Settings.Weather(GameClock.World);

    static float stormInAtStart = float.NaN, calmInAtStart = float.NaN, fogInAtStart = float.NaN;

    public static bool StormInAsked(out float seconds)
    {
        seconds = stormInAtStart;
        stormInAtStart = float.NaN;
        return !float.IsNaN(seconds);
    }

    public static bool CalmInAsked(out float seconds)
    {
        seconds = calmInAtStart;
        calmInAtStart = float.NaN;
        return !float.IsNaN(seconds);
    }

    public static bool FogInAsked(out float seconds)
    {
        seconds = fogInAtStart;
        fogInAtStart = float.NaN;
        return !float.IsNaN(seconds);
    }

    public static void Change(PaceSettings next)
    {
        if (!next.Given) return;
        next = next.FilledFrom(Settings).Fit();
        double world = GameClock.World;
        var was = Settings;
        if (next.weatherPace != was.weatherPace && next.weatherStart == was.weatherStart)
            next.weatherStart = Weather(world) - world * next.weatherPace;
        var sky = theSky.InScene;
        if (sky != null && next.dayMinutes != was.dayMinutes && next.startHour == was.startHour)
            sky.HourShift = Mathf.Repeat((float)(sky.HourShift + 24.0 * (world / was.DaySeconds - world / next.DaySeconds)), 24f);
        Settings = next;
        Debug.Log("PACE changed in play: " + Settings);
    }

    public static void Keep()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
        File.WriteAllText(FilePath, Settings.ToJson());
        Debug.Log("PACE kept in " + FilePath + ": " + Settings);
    }

    public static bool InFile(out PaceSettings kept)
    {
        kept = PaceSettings.Default;
        if (!File.Exists(FilePath)) return false;
        try
        {
            kept = PaceSettings.FromJson(File.ReadAllText(FilePath), PaceSettings.Default, out _);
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
        calmInAtStart = float.NaN;
        fogInAtStart = float.NaN;
        if (System.Array.IndexOf(args, "-tour") < 0 && InFile(out var kept))
        {
            p = kept;
            ReadFrom = FilePath;
        }
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (args[i] == "-storm-in" && double.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out double v)) stormInAtStart = (float)v;
            if (args[i] == "-calm-in" && double.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out double c)) calmInAtStart = (float)c;
            if (args[i] == "-fog-in" && double.TryParse(args[i + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out double fg)) fogInAtStart = (float)fg;
        }
        p = PaceSettings.FromFlags(args, "-", p, out bool given);
        if ((given || !float.IsNaN(stormInAtStart) || !float.IsNaN(calmInAtStart) || !float.IsNaN(fogInAtStart)) && ReadFrom == "the defaults") ReadFrom = "the command line";
        Mine = p.Given ? p.Fit() : PaceSettings.Default;
        Settings = Mine;
        if (ReadFrom != "the defaults") Debug.Log("PACE " + Settings + ", from " + ReadFrom);
    }
}
