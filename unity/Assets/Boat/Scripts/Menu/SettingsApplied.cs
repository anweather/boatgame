using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// The player's settings put where they act: the sound's level, the screen, the picture's size and smoothing in URP (PictureRungs; the edge filter is FXAA, one pass on the finished picture and none of its own when the picture is spread, where SMAA takes three), the clouds, the grass. Only a picture drawn smaller goes through URP's sharpening upscaler (FSR): chosen at full size too, it would run its two passes over the whole screen for nothing. At low detail the picture is stretched plainly, as 0.0.13 did: those two passes take 2,650 million sums on a 2560x1440 screen, more than half the sea's own (docs/research/low-detail/README.md).
public static class SettingsApplied
{
    const string RockWithoutMiddle = "_ROCK_PLAIN";

#if UNITY_EDITOR
    static float editorScale = -1f;
    static int editorSamples = -1;
    static UpscalingFilterSelection editorFilter;
#endif

    static string cloudsSaid, edgesSaid;

    public static int SamplesDrawn => GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp ? urp.msaaSampleCount : 1;

    public static bool WeakCard => CloudsChoice.LightOn(SystemInfo.graphicsDeviceVendor, SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize);

    public static bool BeginsWhole => CloudsChoice.BeginsWhole(SystemInfo.graphicsDeviceVendor, SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize);

    public static int Rung => PictureRungs.Standing(Settings.Smoothing, Settings.PictureSize, Settings.Detail, Settings.DetailGiven, WeakCard, Settings.RungNow, Settings.RungNowFor(SystemInfo.graphicsDeviceName), SystemInfo.graphicsDeviceName);

    public static PictureRungs.Drawn PictureNow => PictureRungs.On(Rung, Settings.Smoothing, Settings.PictureSize, Aims ? PictureAimed.Now.size : PictureSizes.Whole);

    public static bool Aims => !Settings.DetailGiven && Settings.Detail < 2 && PictureSizes.Known(Settings.PictureSize) == PictureSizes.ByItself;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void EveryScenesCamera() => SceneManager.sceneLoaded += (_, _) => Filter();

    static void Filter()
    {
        var cam = Camera.main;
        if (cam != null) cam.GetUniversalAdditionalCameraData().antialiasing = PictureNow.filter ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None;
    }

    public static void Picture()
    {
        if (GraphicsSettings.currentRenderPipeline is not UniversalRenderPipelineAsset urp) return;
        var drawn = PictureNow;
        float scale = drawn.size / (float)PictureSizes.Whole;
        var spread = PictureRungs.Sharpened(drawn.size, Settings.Detail) ? UpscalingFilterSelection.FSR : UpscalingFilterSelection.Auto;
        if (!Mathf.Approximately(urp.renderScale, scale)) urp.renderScale = scale;
        if (urp.upscalingFilter != spread) urp.upscalingFilter = spread;
        if (urp.msaaSampleCount != drawn.samples) urp.msaaSampleCount = drawn.samples;
        PictureDrawn.Share = scale;
        Filter();
        string edges = $"EDGES smoothed {(drawn.samples > 1 ? $"with {drawn.samples} samples a pixel" : drawn.filter ? "by the edge filter, one sample a pixel, chosen by the game itself" : "not at all")}, the picture at {drawn.size}%, {SystemInfo.graphicsDeviceName}";
        if (edges != edgesSaid) Debug.Log(edgesSaid = edges);
    }

    public static void Apply(bool screen = true)
    {
        AudioListener.volume = Settings.Sound;
        if (screen && !Application.isEditor && !Settings.SizeGiven)
        {
            int w = Settings.Width > 0 ? Settings.Width : Display.main.systemWidth, h = Settings.Height > 0 ? Settings.Height : Display.main.systemHeight;
            var mode = Settings.FullScreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            if (Screen.width != w || Screen.height != h || Screen.fullScreenMode != mode) Screen.SetResolution(w, h, mode);
            Debug.Log($"SETTINGS the screen {w}x{h} {(Settings.FullScreen ? "full screen" : "in a window")}");
        }
#if UNITY_EDITOR
        if (editorScale < 0f && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
        {
            editorScale = urp.renderScale;
            editorSamples = urp.msaaSampleCount;
            editorFilter = urp.upscalingFilter;
            UnityEditor.EditorApplication.playModeStateChanged += change =>
            {
                if (change == UnityEditor.PlayModeStateChange.ExitingPlayMode && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset back)
                {
                    back.renderScale = editorScale;
                    back.msaaSampleCount = editorSamples;
                    back.upscalingFilter = editorFilter;
                    PictureDrawn.Share = editorScale;
                    ShadeByDetail.Apply(back, ShadeDrawn.Whole);
                }
            };
        }
#endif
        Picture();
        CloudFeature.FullDetail = Settings.Detail >= 2;
        CloudsLight.Choose(Settings.Detail, Settings.DetailGiven, Settings.CloudsSlowThisSession, SystemInfo.graphicsDeviceVendor, SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize);
        string clouds = $"CLOUDS {(CloudsLight.On ? "light" : "full")}: detail {Settings.Detail}{(Settings.DetailGiven ? " as given" : "")}, {SystemInfo.graphicsDeviceName}, {SystemInfo.graphicsMemorySize} MB";
        if (clouds != cloudsSaid) Debug.Log(cloudsSaid = clouds);
        if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset drawnBy) ShadeByDetail.Apply(drawnBy, ShadeByDetail.Asked);
        if (Settings.Detail == 0) Shader.EnableKeyword(RockWithoutMiddle);
        else Shader.DisableKeyword(RockWithoutMiddle);
        GrassShells.Few = GrassPlan.FewAt(Settings.Detail);
    }
}
