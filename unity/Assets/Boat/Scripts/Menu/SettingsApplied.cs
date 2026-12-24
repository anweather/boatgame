using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// The player's settings put where they act: the sound's level, the screen, the picture's size and smoothing in URP, the clouds, the grass. Only a picture drawn smaller goes through URP's sharpening upscaler (FSR): chosen at full size too, it would run its two passes over the whole screen for nothing.
public static class SettingsApplied
{
#if UNITY_EDITOR
    static float editorScale = -1f;
    static int editorSamples = -1;
    static UpscalingFilterSelection editorFilter;
#endif

    static string cloudsSaid;

    public static int SamplesDrawn => GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp ? urp.msaaSampleCount : 1;

    public static int StepByItself => PictureSizes.StepByItself(Settings.Detail, Settings.DetailGiven, Settings.PictureKept, Settings.PictureKeptFor, SystemInfo.graphicsDeviceName);

    public static void Picture()
    {
        if (GraphicsSettings.currentRenderPipeline is not UniversalRenderPipelineAsset urp) return;
        int size = PictureSizes.Drawn(Settings.PictureSize, Settings.Detail, Settings.DetailGiven, Settings.PictureKept, Settings.PictureKeptFor, SystemInfo.graphicsDeviceName);
        float scale = size / (float)PictureSizes.Whole;
        var filter = size < PictureSizes.Whole ? UpscalingFilterSelection.FSR : UpscalingFilterSelection.Auto;
        if (!Mathf.Approximately(urp.renderScale, scale)) urp.renderScale = scale;
        if (urp.upscalingFilter != filter) urp.upscalingFilter = filter;
        PictureDrawn.Share = scale;
    }

    public static int SamplesFor(bool smoothing) => smoothing ? 4 : 1;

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
        if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)
        {
#if UNITY_EDITOR
            if (editorScale < 0f)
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
                    }
                };
            }
#endif
            int samples = SamplesFor(Settings.Smoothing);
            if (urp.msaaSampleCount != samples) urp.msaaSampleCount = samples;
        }
        Picture();
        CloudFeature.FullDetail = Settings.Detail >= 2;
        CloudsLight.Choose(Settings.Detail, Settings.DetailGiven, Settings.CloudsKeptLight, SystemInfo.graphicsDeviceVendor, SystemInfo.graphicsDeviceName, SystemInfo.graphicsMemorySize);
        string clouds = $"CLOUDS {(CloudsLight.On ? "light" : "full")}: detail {Settings.Detail}{(Settings.DetailGiven ? " as given" : "")}, {SystemInfo.graphicsDeviceName}, {SystemInfo.graphicsMemorySize} MB";
        if (clouds != cloudsSaid) Debug.Log(cloudsSaid = clouds);
        GrassShells.Few = GrassPlan.FewAt(Settings.Detail);
    }
}
