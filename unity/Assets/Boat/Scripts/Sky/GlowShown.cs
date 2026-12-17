using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// The glow shown (X36): Unity's bloom, set by GlowLook, on the game's camera in every scene, with the camera's post-processing turned on for it (the game had none before); -no-glow leaves both off, to measure what the glow costs. URP's own tone curve is off on the same volume, ours (ToneCurve, ToneCurveFeature) drawn before the glow, so the glow's threshold is ToneCurve.GlowFrom, where the curve puts GlowLook.Threshold.
public static class GlowShown
{
    static Volume volume;

    public static bool On { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        On = GlowLook.Wanted(System.Environment.GetCommandLineArgs());
        if (!On) return;
        SceneManager.sceneLoaded += (_, _) => Light();
        Light();
    }

    static void Light()
    {
        if (volume == null)
        {
            var go = new GameObject("Glow") { hideFlags = HideFlags.DontSave };
            Object.DontDestroyOnLoad(go);
            volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 10f;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.hideFlags = HideFlags.DontSave;
            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(ToneCurve.GlowFrom);
            bloom.intensity.Override(GlowLook.Intensity);
            bloom.scatter.Override(GlowLook.Scatter);
            bloom.maxIterations.Override(GlowLook.MostSteps);
            bloom.downscale.Override(BloomDownscaleMode.Quarter);
            bloom.highQualityFiltering.Override(false);
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.None);
            volume.sharedProfile = profile;
        }
        var cam = Camera.main;
        if (cam != null) cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
    }
}
