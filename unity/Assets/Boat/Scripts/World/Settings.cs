using UnityEngine;

// What a player sets in the menu and keeps between runs (B14): how loud the world and the voices are, how
// fast the mouse and the pad turn the view and whether up is down, full screen or a window and its size,
// how much detail the picture has, how big it is drawn (0: by itself, #1647), how its edges are smoothed (B405; 0 off, 1 by itself, 2 on: EdgeSmoothing), how wide the view is, first or third person (B244), and how large the words people say are, how strong the glow behind them is and whether they stand under the picture too (D50). Kept in PlayerPrefs, or in a run given a folder of its own in a file there (GameFolder, T73); pushed to where each acts
// by Apply (at the start, from PauseMenu, and after every change).
public static class Settings
{
    public const float SoundDefault = 0.7f, VoicesDefault = 1f, MouseDefault = 1f, PadDefault = 1f, FovDefault = 60f;
    public const int DetailDefault = 1;

    public static float Sound = SoundDefault;
    public static float Voices = VoicesDefault;
    public static float Mouse = MouseDefault, Pad = PadDefault;
    public static bool InvertY;
    public static bool FullScreen = true;
    public static int Width, Height;
    public static int Detail = DetailDefault;
    public static bool DetailGiven, CloudsKeptLight;
    public static string CloudsKeptFor = "";
    public static int Pictures = PicturePace.ByItself;

    public static bool CloudsLightOn(string card) => CloudsKeptLight && (CloudsKeptFor.Length == 0 || CloudsKeptFor == card);

    public static bool LowDetail => Detail <= 0;

    public const int NoRungKept = -1;
    public static int PictureSize, PictureRung = NoRungKept;
    public static string PictureKeptFor = "";
    public static float Fov = FovDefault;
    public static bool ThirdPerson;
    public static bool PlayersHurtPlayers;
    public static int Smoothing = EdgeSmoothing.ByItself;
    public static int WordsSize, WordsGlow;
    public static bool WordsUnder;

    public static bool SizeGiven
    {
        get
        {
            var args = CommandLine.Given;
            return System.Array.IndexOf(args, "-screen-width") >= 0 || System.Array.IndexOf(args, "-screen-fullscreen") >= 0;
        }
    }

    const string Key = "settings.";

    public static bool MadeIslandsKept
    {
        get => GameFolder.GetInt(Key + "madeIslands", 0) != 0;
        set
        {
            GameFolder.SetInt(Key + "madeIslands", value ? 1 : 0);
            GameFolder.SaveSettings();
        }
    }

    public static void Load()
    {
        Sound = Mathf.Clamp01(GameFolder.GetFloat(Key + "sound", SoundDefault));
        Voices = Mathf.Clamp01(GameFolder.GetFloat(Key + "voices", VoicesDefault));
        Mouse = Mathf.Clamp(GameFolder.GetFloat(Key + "mouse", MouseDefault), 0.25f, 3f);
        Pad = Mathf.Clamp(GameFolder.GetFloat(Key + "pad", PadDefault), 0.25f, 3f);
        InvertY = GameFolder.GetInt(Key + "invert", 0) != 0;
        FullScreen = GameFolder.GetInt(Key + "fullscreen", 1) != 0;
        Width = Mathf.Clamp(GameFolder.GetInt(Key + "width", 0), 0, 16384);
        Height = Mathf.Clamp(GameFolder.GetInt(Key + "height", 0), 0, 16384);
        if (Width < 320 || Height < 200) Width = Height = 0;
        (Detail, DetailGiven) = DetailAsked(CommandLine.Given);
        CloudsKeptLight = GameFolder.GetInt(Key + "cloudsLight", 0) != 0;
        CloudsKeptFor = GameFolder.GetString(Key + "cloudsCard", "");
        Pictures = GameFolder.GetInt(Key + "pictures", PicturePace.ByItself);
        PictureSize = GameFolder.GetInt(Key + "picture", 0);
        PictureRung = GameFolder.GetInt(Key + "pictureRung", NoRungKept);
        PictureKeptFor = GameFolder.GetString(Key + "pictureCard", "");
        Fov = Mathf.Clamp(GameFolder.GetFloat(Key + "fov", FovDefault), 60f, 100f);
        ThirdPerson = GameFolder.GetInt(Key + "third", 0) != 0;
        PlayersHurtPlayers = GameFolder.GetInt(Key + "hurt", 0) != 0;
        Smoothing = GameFolder.GetInt(Key + "smooth", EdgeSmoothing.ByItself);
        WordsSize = Mathf.Clamp(GameFolder.GetInt(Key + "wordsSize", 0), 0, 3);
        WordsGlow = Mathf.Clamp(GameFolder.GetInt(Key + "wordsGlow", 0), 0, 2);
        WordsUnder = GameFolder.GetInt(Key + "wordsUnder", 0) != 0;
        var args = CommandLine.Given;
        int k = System.Array.IndexOf(args, "-settings-window");
        if (k >= 0 && k + 2 < args.Length && int.TryParse(args[k + 1], out int sw) && int.TryParse(args[k + 2], out int sh))
        {
            FullScreen = false;
            Width = sw;
            Height = sh;
            Save();
            Debug.Log($"SETTINGS kept: a window {sw}x{sh}");
        }
    }

    public static (int detail, bool given) DetailAsked(string[] args)
    {
        int i = System.Array.IndexOf(args, "-detail");
        bool given = i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out _);
        return (Mathf.Clamp(given ? int.Parse(args[i + 1]) : GameFolder.GetInt(Key + "detail", DetailDefault), 0, 2), given);
    }

    public static void Save()
    {
        GameFolder.SetFloat(Key + "sound", Sound);
        GameFolder.SetFloat(Key + "voices", Voices);
        GameFolder.SetFloat(Key + "mouse", Mouse);
        GameFolder.SetFloat(Key + "pad", Pad);
        GameFolder.SetInt(Key + "invert", InvertY ? 1 : 0);
        GameFolder.SetInt(Key + "fullscreen", FullScreen ? 1 : 0);
        GameFolder.SetInt(Key + "width", Width);
        GameFolder.SetInt(Key + "height", Height);
        GameFolder.SetInt(Key + "detail", Detail);
        GameFolder.SetInt(Key + "cloudsLight", CloudsKeptLight ? 1 : 0);
        GameFolder.SetString(Key + "cloudsCard", CloudsKeptFor);
        GameFolder.SetInt(Key + "pictures", Pictures);
        GameFolder.SetInt(Key + "picture", PictureSize);
        GameFolder.SetInt(Key + "pictureRung", PictureRung);
        GameFolder.SetString(Key + "pictureCard", PictureKeptFor);
        GameFolder.SetFloat(Key + "fov", Fov);
        GameFolder.SetInt(Key + "third", ThirdPerson ? 1 : 0);
        GameFolder.SetInt(Key + "hurt", PlayersHurtPlayers ? 1 : 0);
        GameFolder.SetInt(Key + "smooth", Smoothing);
        GameFolder.SetInt(Key + "wordsSize", WordsSize);
        GameFolder.SetInt(Key + "wordsGlow", WordsGlow);
        GameFolder.SetInt(Key + "wordsUnder", WordsUnder ? 1 : 0);
        GameFolder.SaveSettings();
    }

    public static void Reset()
    {
        Sound = SoundDefault; Voices = VoicesDefault; Mouse = MouseDefault; Pad = PadDefault; InvertY = false;
        FullScreen = true; Width = Height = 0; Detail = DetailDefault; CloudsKeptLight = false; CloudsKeptFor = ""; Pictures = PicturePace.ByItself; PictureSize = 0; PictureRung = NoRungKept; PictureKeptFor = ""; Fov = FovDefault; ThirdPerson = false; Smoothing = EdgeSmoothing.ByItself;
        WordsSize = WordsGlow = 0; WordsUnder = false;
    }

    public static int PlayerNumber
    {
        get
        {
            int n = GameFolder.GetInt(Key + "player", 0);
            if (n != 0) return n;
            n = System.Guid.NewGuid().GetHashCode() & int.MaxValue;
            if (n == 0) n = 1;
            GameFolder.SetInt(Key + "player", n);
            GameFolder.SaveSettings();
            return n;
        }
    }

    public static readonly string[] Keys = { "sound", "voices", "mouse", "pad", "invert", "fullscreen", "width", "height", "detail", "cloudsLight", "cloudsCard", "pictures", "picture", "pictureRung", "pictureCard", "fov", "third", "smooth", "wordsSize", "wordsGlow", "wordsUnder", "player" };
    public static string KeyOf(string name) => Key + name;
}
