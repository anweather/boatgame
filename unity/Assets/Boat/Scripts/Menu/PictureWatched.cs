using UnityEngine;

// Watches how long the graphics card takes a picture once the clouds are light and goes a rung down the ladder when it stays too slow (PictureStepped, PictureRungs, #1647): first the four samples a pixel for an edge filter, then a smaller picture. Keeps the rung with the card's name and saying each step once in the log. Not in the first minute, while an island or a save is being made or the menu is open, in a game in the background, where the player chose both the size and the smoothing or a detail was given, nor in any run with fixed frames or a folder of its own, as every tool's is.
public sealed class PictureWatched : MonoBehaviour
{
    public const float From = 60f;

    readonly FrameTiming[] timing = new FrameTiming[1];
    readonly PictureStepped pictures = new();
    PauseMenu menu;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!GameFolder.PlayersOwn) return;
        var watch = new GameObject("Picture watched");
        DontDestroyOnLoad(watch);
        watch.AddComponent<PictureWatched>();
    }

    static bool ByItself => !Settings.DetailGiven && Settings.Detail < 2 && CloudsLight.On;

    bool Loading
    {
        get
        {
            if (menu == null) menu = FindFirstObjectByType<PauseMenu>();
            return menu == null || menu.LoadingSave || PauseMenu.Arriving != null || Islands.Instance == null || !Islands.Instance.Ready;
        }
    }

    void Update()
    {
        using var cost = Cost.Of("PictureWatched.Update");
        if (!ByItself || GameClock.FramesFixed || GameClock.Time < From || !Application.isFocused || PauseMenu.Open || Loading)
        {
            pictures.Forget();
            return;
        }
        FrameTimingManager.CaptureFrameTimings();
        bool told = FrameTimingManager.GetLatestTimings(1, timing) > 0;
        float card = told ? (float)timing[0].gpuFrameTime * 0.001f : 0f;
        float processor = told ? (float)(timing[0].cpuMainThreadFrameTime - timing[0].cpuMainThreadPresentWaitTime) * 0.001f : 0f;
        int was = SettingsApplied.Rung;
        var (first, last) = PictureRungs.Range(Settings.Smoothing, Settings.PictureSize, Settings.Detail);
        int rung = pictures.Took(GameClock.FrameTookSeconds, card, processor, was, first, last);
        if (rung == was) return;
        Settings.PictureRung = rung;
        Settings.PictureKeptFor = SystemInfo.graphicsDeviceName;
        Settings.Save();
        SettingsApplied.Picture();
        var drawn = SettingsApplied.PictureNow;
        string now = $"PICTURE drawn at {drawn.size}% of each side, its edges smoothed by {(drawn.samples > 1 ? $"{drawn.samples} samples a pixel" : drawn.filter ? "the edge filter" : "nothing")}, from now on: the graphics card stayed ";
        Debug.Log(now + (rung > was
            ? $"over {PictureStepped.CardSlow * 1000f:0} ms a picture for {PictureStepped.SlowFor:0} s"
            : $"under {PictureStepped.QuickEnoughFrom(was) * 1000f:0.#} ms a picture for {PictureStepped.QuickFor:0} s"));
    }
}
