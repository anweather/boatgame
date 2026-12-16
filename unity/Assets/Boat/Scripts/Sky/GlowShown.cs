using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// The glow shown (X36): Unity's bloom, set by GlowLook, on the game's camera in every scene, with the camera's post-processing turned on for it (the game had none before); -no-glow leaves both off, to measure what the glow costs. The tone curve's experiment (#1113, ToneCurve) puts URP's Neutral or ACES on the same volume, or for our own curve (ToneCurveFeature, drawn before the glow) lowers the glow's threshold to ToneCurve.GlowFrom, where the curve puts GlowLook.Threshold.
public static class GlowShown
{
    static Volume volume;
    static Tonemapping tone;
    static Bloom glow;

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
            var bloom = glow = profile.Add<Bloom>(true);
            bloom.threshold.Override(GlowLook.Threshold);
            bloom.intensity.Override(GlowLook.Intensity);
            bloom.scatter.Override(GlowLook.Scatter);
            bloom.maxIterations.Override(GlowLook.MostSteps);
            bloom.downscale.Override(BloomDownscaleMode.Quarter);
            bloom.highQualityFiltering.Override(false);
            tone = profile.Add<Tonemapping>(true);
            volume.sharedProfile = profile;
        }
        Curve();
        var cam = Camera.main;
        if (cam != null) cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
    }

    public static void Curve()
    {
        if (tone != null) tone.mode.Override(ToneCurve.Now switch { ToneCurve.Kind.Neutral => TonemappingMode.Neutral, ToneCurve.Kind.Aces => TonemappingMode.ACES, _ => TonemappingMode.None });
        if (glow != null) glow.threshold.Override(ToneCurve.Now == ToneCurve.Kind.Ours ? ToneCurve.GlowFrom : GlowLook.Threshold);
    }
}
