using UnityEngine;

// Watches how long the pictures take while a machine draws the full clouds because of its card (CloudsChoice, SlowPictures, #1647): when they have stayed slow it goes over to the light clouds, keeps that in the settings until the player moves the menu's detail, and says so in the log. The first minute, a game in the background and a run whose frames are fixed are not counted.
public sealed class CloudsWatched : MonoBehaviour
{
    public const float From = 60f;

    readonly FrameTiming[] timing = new FrameTiming[1];
    readonly SlowPictures pictures = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        var watch = new GameObject("Clouds watched");
        DontDestroyOnLoad(watch);
        watch.AddComponent<CloudsWatched>();
    }

    void Update()
    {
        using var cost = Cost.Of("CloudsWatched.Update");
        if (!CloudsLight.FullByCard || CloudsLight.On || GameClock.FramesFixed || GameClock.Time < From || !Application.isFocused)
        {
            pictures.Forget();
            return;
        }
        FrameTimingManager.CaptureFrameTimings();
        float card = FrameTimingManager.GetLatestTimings(1, timing) > 0 ? (float)timing[0].gpuFrameTime * 0.001f : 0f;
        if (!pictures.Took(GameClock.FrameTookSeconds, card)) return;
        Settings.CloudsKeptLight = true;
        Settings.Save();
        CloudsLight.Choose(Settings.Detail, Settings.DetailGiven, true, SystemInfo.graphicsDeviceVendor, SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize);
        Debug.Log($"CLOUDS light from now on: the pictures stayed over {SlowPictures.Slow * 1000f:0} ms for {SlowPictures.ForSeconds:0} s with the full clouds");
    }
}
