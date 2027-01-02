using UnityEngine;

// Watches how long the graphics card takes a picture and goes a rung down the ladder when it stays too slow (PictureStepped, PictureRungs, #1647): first the four samples a pixel for an edge filter, then a smaller picture, and only after the smallest do the clouds give way (CloudsWatched). A rung it goes down or up by itself is for this session and is written nowhere (Settings.RungThisSession); each step is said once in the log. Not in the first minute, while an island or a save is being made or the menu is open, in a game in the background, where the player chose both the size and the smoothing or a detail was given, nor in any run with fixed frames or a folder of its own, as every tool's is. On a machine that has never chosen it begins at two thirds of each side and lets the picture grow within seconds to what the card carries (PictureGrows); -picture-grows lets a tool's run do so too. Before all that come the small steps that hold the screen's own rate up to 120 (PictureAim), from half a minute after the start, for the session. No step of either is drawn while the view is still. -picture-follows lets a play build's start file, with a folder of its own, have what a player's own game has.
public sealed class PictureWatched : MonoBehaviour
{
    public const string GrowsFlag = "-picture-grows";
    public const string FollowsFlag = "-picture-follows";
    public const float From = 60f, AimsFrom = 30f, Turning = 25f;

    readonly FrameTiming[] timing = new FrameTiming[1];
    readonly PictureStepped pictures = new();
    readonly PictureGrows grows = new();
    readonly PictureAim aim = new();
    PauseMenu menu;
    Quaternion looked = Quaternion.identity;
    bool growing, stood;
    int due = Settings.NoRungKept;
    string dueFor;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!GameFolder.PlayersOwn && !CommandLine.Has(GrowsFlag) && !CommandLine.Has(FollowsFlag)) return;
        var watch = new GameObject("Picture watched");
        DontDestroyOnLoad(watch);
        watch.AddComponent<PictureWatched>();
    }

    static bool ByItself => !Settings.DetailGiven && Settings.Detail < 2;

    static bool ChoosesASize => !Settings.DetailGiven && Settings.Detail < 2 && Settings.PictureSize == PictureSizes.ByItself;

    static bool HasChosen => Settings.PictureRung != Settings.NoRungKept && Settings.PictureKeptFor == SystemInfo.graphicsDeviceName;

    void Start()
    {
        bool asked = CommandLine.Has(GrowsFlag);
        if (SettingsApplied.BeginsWhole && !asked) Settings.PictureRung = Settings.NoRungKept;
        else growing = ChoosesASize && !HasChosen;
        if (growing) Draw(PictureRungs.Last, "this machine has not chosen yet, and it begins small");
    }

    static bool Stand => GroundHere.Now != null && GroundHere.Now.Ready;

    bool Arriving
    {
        get
        {
            if (menu == null) menu = FindFirstObjectByType<PauseMenu>();
            return menu == null || menu.LoadingSave || PauseMenu.Arriving != null;
        }
    }

    bool Loading => Arriving || !Stand;

    void Update()
    {
        using var cost = Cost.Of("PictureWatched.Update");
        if (growing)
        {
            Grow();
            return;
        }
        bool turns = TurnsNow();
        if (!ByItself || GameClock.FramesFixed || GameClock.Time < AimsFrom || !Application.isFocused || PauseMenu.Open || Loading)
        {
            pictures.Forget();
            aim.Forget();
            return;
        }
        bool told = Timed(out float card);
        float processor = told ? (float)(timing[0].cpuMainThreadFrameTime - timing[0].cpuMainThreadPresentWaitTime) * 0.001f : 0f;
        if (!Aimed(card, processor, turns) || GameClock.Time < From) pictures.Forget();
        else Steps(card, processor, turns);
    }

    bool Aimed(float card, float processor, bool turns)
    {
        if (!SettingsApplied.Aims) return true;
        if (PictureAimed.Now.size != aim.Size) aim.Begin(PictureAimed.Now.size);
        float may = PictureAim.Takes((float)Screen.currentResolution.refreshRateRatio.value, PicturePace.Most(Settings.Pictures, false, SystemInfo.batteryStatus == BatteryStatus.Discharging));
        if (aim.Took(GameClock.FrameTookSeconds, card, processor, may, turns))
        {
            PictureAimed.Now.size = aim.Size;
            Drawn($"for the screen's {1f / may:0} pictures a second, for this session");
        }
        return aim.Smallest;
    }

    void Steps(float card, float processor, bool turns)
    {
        if (due != Settings.NoRungKept)
        {
            if (!turns) return;
            Settings.RungThisSession = due;
            due = Settings.NoRungKept;
            Drawn(dueFor);
            return;
        }
        int was = SettingsApplied.Rung;
        var (first, last) = PictureRungs.Range(Settings.Smoothing, Settings.PictureSize, Settings.Detail);
        float slowOver = SlowOver;
        int rung = pictures.Took(GameClock.FrameTookSeconds, card, processor, was, first, last, slowOver);
        if (rung == was) return;
        due = rung;
        dueFor = "the graphics card stayed " + (rung > was
            ? $"over {slowOver * 1000f:0} ms a picture for {PictureStepped.SlowFor:0} s"
            : $"under {PictureStepped.QuickEnoughFrom(was) * 1000f:0.#} ms a picture for {PictureStepped.QuickFor:0} s") + ", for this session";
    }

    static float SlowOver => CloudsLight.On ? PictureStepped.CardSlow : SlowPictures.CardSlow;

    void Grow()
    {
        if (!ChoosesASize)
        {
            growing = false;
            Settings.PictureRung = Settings.NoRungKept;
            return;
        }
        stood = stood || Stand;
        if (GameClock.FramesFixed || !Application.isFocused || PauseMenu.Open || Arriving || !stood)
        {
            grows.Again();
            return;
        }
        Timed(out float card);
        int was = Settings.PictureRung, first = PictureRungs.Range(Settings.Smoothing, Settings.PictureSize, Settings.Detail).first;
        int rung = grows.Took(GameClock.FrameTookSeconds, card, TurnsNow(), was, first, SettingsApplied.WeakCard);
        if (rung != was) Draw(rung, "the graphics card carries it");
        if (!grows.Settled) return;
        growing = false;
        Settings.Save();
        Debug.Log($"PICTURE settled at {SettingsApplied.PictureNow.size}% of each side, and kept for the next start");
    }

    bool Timed(out float card)
    {
        FrameTimingManager.CaptureFrameTimings();
        bool told = FrameTimingManager.GetLatestTimings(1, timing) > 0;
        card = told ? (float)timing[0].gpuFrameTime * 0.001f : 0f;
        return told;
    }

    bool TurnsNow()
    {
        var cam = Camera.main;
        if (cam == null) return false;
        var now = cam.transform.rotation;
        bool turns = Quaternion.Angle(looked, now) > Turning * GameClock.FrameTookSeconds;
        looked = now;
        return turns;
    }

    static void Draw(int rung, string why)
    {
        Settings.PictureRung = rung;
        Settings.PictureKeptFor = SystemInfo.graphicsDeviceName;
        Drawn(why);
    }

    static void Drawn(string why)
    {
        SettingsApplied.Picture();
        var drawn = SettingsApplied.PictureNow;
        string edges = drawn.samples > 1 ? $"{drawn.samples} samples a pixel" : drawn.filter ? "the edge filter" : "nothing";
        Debug.Log($"PICTURE drawn at {drawn.size}% of each side, its edges smoothed by {edges}, from now on: {why}");
    }
}
