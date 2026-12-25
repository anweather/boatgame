using UnityEngine;

// Watches how long the graphics card takes a picture while a machine draws the full clouds because of that card (CloudsChoice, SlowPictures, #1647): when it has stayed slow with the picture already as small as it may be drawn (PictureRungs.CloudsNext: the picture gives way first, PictureWatched, but where nothing says whether it is the card that is slow, whose picture is left alone) it goes over to the light clouds for this session, writes that nowhere, so that the next start tries the full ones again, and says so in the log. The first minute, a game in the background and a run whose frames are fixed are not counted.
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

    static bool PictureSmallest
    {
        get
        {
            bool weak = CloudsChoice.LightOn(SystemInfo.graphicsDeviceVendor, SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize);
            int rung = PictureRungs.Standing(Settings.Smoothing, Settings.PictureSize, Settings.Detail, Settings.DetailGiven, weak, Settings.RungNow, Settings.RungNowFor(SystemInfo.graphicsDeviceName), SystemInfo.graphicsDeviceName);
            return PictureRungs.CloudsNext(rung, PictureRungs.Range(Settings.Smoothing, Settings.PictureSize, Settings.Detail).last);
        }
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
        bool told = FrameTimingManager.GetLatestTimings(1, timing) > 0;
        float card = told ? (float)timing[0].gpuFrameTime * 0.001f : 0f, processor = told ? (float)(timing[0].cpuMainThreadFrameTime - timing[0].cpuMainThreadPresentWaitTime) * 0.001f : 0f;
        if (PictureStepped.TheCards(GameClock.FrameTookSeconds, card, processor) > 0f && !PictureSmallest)
        {
            pictures.Forget();
            return;
        }
        if (!pictures.Took(GameClock.FrameTookSeconds, card)) return;
        Settings.CloudsSlowThisSession = true;
        CloudsLight.Choose(Settings.Detail, Settings.DetailGiven, true, SystemInfo.graphicsDeviceVendor, SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize);
        Debug.Log($"CLOUDS light for this session: with the full clouds and the smallest picture the graphics card stayed over {SlowPictures.CardSlow * 1000f:0} ms a picture for {SlowPictures.ForSeconds:0} s");
    }
}
