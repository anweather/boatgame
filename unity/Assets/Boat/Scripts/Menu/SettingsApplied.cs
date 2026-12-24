using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class SettingsApplied
{
    const string RockWithoutMiddle = "_ROCK_PLAIN";

#if UNITY_EDITOR
    static float editorScale = -1f;
    static int editorSamples = -1;
#endif

    public static int SamplesDrawn => GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp ? urp.msaaSampleCount : 1;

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
                UnityEditor.EditorApplication.playModeStateChanged += change =>
                {
                    if (change == UnityEditor.PlayModeStateChange.ExitingPlayMode && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset back)
                    {
                        back.renderScale = editorScale;
                        back.msaaSampleCount = editorSamples;
                    }
                };
            }
#endif
            float scale = Settings.Detail == 0 ? 0.75f : 1f;
            if (!Mathf.Approximately(urp.renderScale, scale)) urp.renderScale = scale;
            int samples = SamplesFor(Settings.Smoothing);
            if (urp.msaaSampleCount != samples) urp.msaaSampleCount = samples;
        }
        CloudFeature.FullDetail = Settings.Detail >= 2;
        CloudsLight.LowDetail = Settings.Detail == 0;
        if (Settings.Detail == 0) Shader.EnableKeyword(RockWithoutMiddle);
        else Shader.DisableKeyword(RockWithoutMiddle);
        GrassShells.Few = GrassPlan.FewAt(Settings.Detail);
    }
}
