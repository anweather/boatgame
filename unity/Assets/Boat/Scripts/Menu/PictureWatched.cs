using UnityEngine;

// Watches how long the graphics card takes a picture once the clouds are light and draws a smaller one when it stays too slow (PictureStepped, PictureSizes, #1647), keeping the size with the card's name and saying each step once in the log. Not in the first minute, while an island or a save is being made or the menu is open, in a game in the background, where the player chose a size or a detail was given, nor in any run with fixed frames or a folder of its own, as every tool's is.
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

    static bool ByItself => Settings.PictureSize == PictureSizes.ByItself && !Settings.DetailGiven && Settings.Detail < 2 && CloudsLight.On;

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
        int was = SettingsApplied.StepByItself;
        int step = pictures.Took(GameClock.FrameTookSeconds, card, processor, was, PictureSizes.Largest(Settings.Detail));
        if (step == was) return;
        Settings.PictureKept = PictureSizes.Steps[step];
        Settings.PictureKeptFor = SystemInfo.graphicsDeviceName;
        Settings.Save();
        SettingsApplied.Picture();
        Debug.Log(step > was
            ? $"PICTURE drawn at {Settings.PictureKept}% of each side from now on: the graphics card stayed over {PictureStepped.CardSlow * 1000f:0} ms a picture for {PictureStepped.SlowFor:0} s"
            : $"PICTURE drawn at {Settings.PictureKept}% of each side from now on: the graphics card stayed under {PictureStepped.CardQuick * 1000f:0} ms a picture for {PictureStepped.QuickFor:0} s");
    }
}
