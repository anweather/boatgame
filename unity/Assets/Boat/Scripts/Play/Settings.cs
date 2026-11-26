using UnityEngine;

// What a player sets in the menu and keeps between runs (B14): how loud the world and the voices are, how
// fast the mouse and the pad turn the view and whether up is down, full screen or a window and its size,
// how much detail the picture has, how wide the view is, and first or third person (B244). Kept in PlayerPrefs, or in a run given a folder of its own in a file there (GameFolder, T73); pushed to where each acts
// by Apply (at the start, from PauseMenu, and after every change).
public static class Settings
{
    public const float SoundDefault = 0.7f, VoicesDefault = 1f, MouseDefault = 1f, PadDefault = 1f, FovDefault = 60f;
    public const int DetailDefault = 1;

    /// <summary>The world's sound (0..1): AudioListener.volume.</summary>
    public static float Sound = SoundDefault;
    /// <summary>The other players' voices (0..1), on top of the world's sound.</summary>
    public static float Voices = VoicesDefault;
    /// <summary>The mouse's and the pad's turning, times what Sailor has (0.25..3).</summary>
    public static float Mouse = MouseDefault, Pad = PadDefault;
    /// <summary>Up on the mouse or the stick looks down.</summary>
    public static bool InvertY;
    /// <summary>The whole screen (else a window), and the size (0 by 0: the screen's own).</summary>
    public static bool FullScreen = true;
    public static int Width, Height;
    /// <summary>0 low (the picture drawn at three quarters and scaled up), 1 normal, 2 high (the clouds traced
    /// whole every frame).</summary>
    public static int Detail = DetailDefault;
    /// <summary>The view's width (degrees, up and down).</summary>
    public static float Fov = FovDefault;
    public static bool ThirdPerson;

    /// <summary>The size was given on the command line (the tools do): it is not the settings' to change.</summary>
    public static bool SizeGiven
    {
        get
        {
            var args = System.Environment.GetCommandLineArgs();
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
        Detail = Mathf.Clamp(GameFolder.GetInt(Key + "detail", DetailDefault), 0, 2);
        Fov = Mathf.Clamp(GameFolder.GetFloat(Key + "fov", FovDefault), 60f, 100f);
        ThirdPerson = GameFolder.GetInt(Key + "third", 0) != 0;
        var args = System.Environment.GetCommandLineArgs();
        // (A test: a window of a size, kept as the menu would keep it.)
        int k = System.Array.IndexOf(args, "-settings-window");
        if (k >= 0 && k + 2 < args.Length && int.TryParse(args[k + 1], out int sw) && int.TryParse(args[k + 2], out int sh))
        {
            FullScreen = false;
            Width = sw;
            Height = sh;
            Save();
            Debug.Log($"SETTINGS kept: a window {sw}x{sh}");
        }
        // (A run may ask for a detail on its command line, for the benchmark: not kept.)
        int i = System.Array.IndexOf(args, "-detail");
        if (i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int d)) Detail = Mathf.Clamp(d, 0, 2);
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
        GameFolder.SetFloat(Key + "fov", Fov);
        GameFolder.SetInt(Key + "third", ThirdPerson ? 1 : 0);
        GameFolder.SaveSettings();
    }

    /// <summary>Back to the defaults (not saved until Save).</summary>
    public static void Reset()
    {
        Sound = SoundDefault; Voices = VoicesDefault; Mouse = MouseDefault; Pad = PadDefault; InvertY = false;
        FullScreen = true; Width = Height = 0; Detail = DetailDefault; Fov = FovDefault; ThirdPerson = false;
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

    /// <summary>Every key the settings keep (for a test that must leave PlayerPrefs as it found them).</summary>
    public static readonly string[] Keys = { "sound", "voices", "mouse", "pad", "invert", "fullscreen", "width", "height", "detail", "fov", "third", "player" };
    public static string KeyOf(string name) => Key + name;
}
