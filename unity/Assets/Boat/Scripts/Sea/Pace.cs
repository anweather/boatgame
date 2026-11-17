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
// of the world's rate (0; 1 makes them like anywhere else), with -home-km, -home-fade-km and -home-share; and nine for
// the land and sea breezes (B61, LandAndSeaBreeze): seaBreeze and landBreeze, how strong each is at most (wind levels 2
// and 3; 0 takes it away), breezeKm, how far out from the shore they reach (3), and the hours each begins, is
// strongest and ends (the sea breeze 11, 15, 20; the land breeze 21, 5.5, 11: the user's stronger, longer land breeze), with -sea-breeze, -land-breeze,
// -breeze-km, -sea-breeze-from, -sea-breeze-most, -sea-breeze-to, -land-breeze-from, -land-breeze-most and
// -land-breeze-to. A save or
// a host from before them leaves the world's own. Two numbers stay fixed in the code:
// TrackSpread, how far across its slot a low's track may lie each time the slot's low is born again (B48), and
// StormShare, the share of a cold front's towers that become storms (none since B50: the storms are Storms').
public static partial class Pace
{
    public static string ReadFrom { get; private set; } = "the defaults";

    public static string FilePath => Path.Combine(Application.persistentDataPath, "pace.json");

    public static double WeatherNow => Settings.Weather(GameClock.World);

    static float stormInAtStart = float.NaN;

    public static bool StormInAsked(out float seconds)
    {
        seconds = stormInAtStart;
        stormInAtStart = float.NaN;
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
            seaBreeze = Settings.seaBreeze, landBreeze = Settings.landBreeze, breezeKm = Settings.breezeKm,
            seaBreezeFrom = Settings.seaBreezeFrom, seaBreezeMost = Settings.seaBreezeMost, seaBreezeTo = Settings.seaBreezeTo,
            landBreezeFrom = Settings.landBreezeFrom, landBreezeMost = Settings.landBreezeMost, landBreezeTo = Settings.landBreezeTo,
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
        public float seaBreeze = 2f, landBreeze = 3f, breezeKm = 3f;
        public float seaBreezeFrom = 11f, seaBreezeMost = 15f, seaBreezeTo = 20f, landBreezeFrom = 21f, landBreezeMost = 5.5f, landBreezeTo = 11f;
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
                seaBreeze = f.seaBreeze, landBreeze = f.landBreeze, breezeKm = f.breezeKm,
                seaBreezeFrom = f.seaBreezeFrom, seaBreezeMost = f.seaBreezeMost, seaBreezeTo = f.seaBreezeTo,
                landBreezeFrom = f.landBreezeFrom, landBreezeMost = f.landBreezeMost, landBreezeTo = f.landBreezeTo,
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
                case "-sea-breeze": p.seaBreeze = (float)v; break;
                case "-land-breeze": p.landBreeze = (float)v; break;
                case "-breeze-km": p.breezeKm = (float)v; break;
                case "-sea-breeze-from": p.seaBreezeFrom = (float)v; break;
                case "-sea-breeze-most": p.seaBreezeMost = (float)v; break;
                case "-sea-breeze-to": p.seaBreezeTo = (float)v; break;
                case "-land-breeze-from": p.landBreezeFrom = (float)v; break;
                case "-land-breeze-most": p.landBreezeMost = (float)v; break;
                case "-land-breeze-to": p.landBreezeTo = (float)v; break;
                default: given = false; break;
            }
            if (given && ReadFrom == "the defaults") ReadFrom = "the command line";
        }
        Mine = p.Given ? p.Fit() : PaceSettings.Default;
        Settings = Mine;
        if (ReadFrom != "the defaults") Debug.Log("PACE " + Settings + ", from " + ReadFrom);
    }
}
