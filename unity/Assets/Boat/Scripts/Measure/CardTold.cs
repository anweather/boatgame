using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Profiling;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// What the graphics card spends its time on, asked by a scripted player (ScriptedPlayer, PlaySaid): card <name> <seconds> says the card's time by pass, the dearest first (a pass holds those drawn inside it; only a development build's card tells them); picture <hundredths of a side> <4|1|filter> draws the picture at that size with four samples a pixel, one, or one and the edge filter; features names the renderer's own passes that can be left out, leave and give <name> take one out and put it back (shadows: every light's); shaders <name> <seconds> [<part of a name> ...] says what each shader costs (CardByShader).
public static class CardTold
{
    const int Most = 2000;
    const double Said = 0.02;

    static readonly float[] kept = { -1f };

    static string F(System.FormattableString s) => s.ToString(CultureInfo.InvariantCulture);

    static UniversalRenderPipelineAsset Urp => GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;

    public static IEnumerator Deed(string[] w, System.Action<string> say)
    {
        switch (w[0])
        {
            case "card":
                return Spent(w[1], float.Parse(w[2], CultureInfo.InvariantCulture), say);
            case "picture":
                return Picture(int.Parse(w[1], CultureInfo.InvariantCulture), w[2], say);
            case "shaders":
                return CardByShader.Weigh(w[1], float.Parse(w[2], CultureInfo.InvariantCulture), w[3..], say);
            case "turns":
                return CardByShader.Turned(w[1], w[2], float.Parse(w[3], CultureInfo.InvariantCulture), say);
            case "clouds":
                CloudsChoice.MostRows = int.Parse(w[1], CultureInfo.InvariantCulture);
                return Says(say, "CLOUDS of at most " + w[1] + " rows");
            case "word":
                Shader.SetKeyword(GlobalKeyword.Create(w[1]), w[2] == "on");
                return Says(say, "WORD " + w[1] + " " + w[2]);
            case "features":
                return Says(say, "FEATURES " + string.Join(", ", System.Array.ConvertAll(Resources.FindObjectsOfTypeAll<ScriptableRendererFeature>(), f => f.name + (f.isActive ? "" : " (off)"))));
            case "leave":
            case "give":
                return Left(string.Join(" ", w, 1, w.Length - 1), w[0] == "give", say);
            default:
                return null;
        }
    }

    static IEnumerator Says(System.Action<string> say, string words)
    {
        say(words);
        yield break;
    }

    static IEnumerator Left(string name, bool on, System.Action<string> say)
    {
        int found = 0;
        if (name == "shadows" && Urp is { } urp)
        {
            if (kept[0] < 0f) kept[0] = urp.shadowDistance;
            urp.shadowDistance = on ? kept[0] : 0f;
            found++;
        }
        foreach (var f in Resources.FindObjectsOfTypeAll<ScriptableRendererFeature>())
            if (f.name == name)
            {
                f.SetActive(on);
                found++;
            }
        say($"{(on ? "GIVEN" : "LEFT")} {name}: {found} found");
        yield return GameClock.WaitReal(1f);
    }

    static IEnumerator Picture(int size, string edges, System.Action<string> say)
    {
        if (Urp is not { } urp) yield break;
        int samples = edges == "4" ? 4 : 1;
        urp.renderScale = size * 0.01f;
        urp.upscalingFilter = size < 100 ? UpscalingFilterSelection.FSR : UpscalingFilterSelection.Auto;
        urp.msaaSampleCount = samples;
        PictureDrawn.Share = size * 0.01f;
        Camera.main.GetUniversalAdditionalCameraData().antialiasing = edges == "filter" ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None;
        say($"PICTURE at {size}%, {edges}");
        yield return GameClock.WaitReal(1.5f);
    }

    static IEnumerator Spent(string name, float seconds, System.Action<string> say)
    {
        var all = new List<ProfilerRecorderHandle>();
        ProfilerRecorderHandle.GetAvailable(all);
        var told = new List<(string name, ProfilerRecorder recorder)>();
        foreach (var h in all)
        {
            var d = ProfilerRecorderHandle.GetDescription(h);
            if ((d.Flags & MarkerFlags.SampleGPU) != 0) told.Add((d.Name, new ProfilerRecorder(h, Most, ProfilerRecorderOptions.GpuRecorder | ProfilerRecorderOptions.SumAllSamplesInFrame | ProfilerRecorderOptions.StartImmediately)));
        }
        yield return GameClock.WaitReal(seconds);
        var rows = new List<(string name, double ms)>();
        foreach (var (marker, r) in told)
        {
            double sum = 0.0;
            for (int i = 0; i < r.Count; i++) sum += r.GetSample(i).Value;
            double ms = r.Count > 0 ? sum / r.Count / 1e6 : 0.0;
            if (ms >= Said) rows.Add((marker, ms));
            r.Dispose();
        }
        rows.Sort((a, b) => b.ms.CompareTo(a.ms));
        say(F($"CARD {name} at {Screen.width}x{Screen.height}, {told.Count} passes known, {rows.Count} over {Said} ms, the card can tell them: {SystemInfo.supportsGpuRecorder}"));
        foreach (var (marker, ms) in rows) say(F($"CARD {name} | {ms:0.000} | {marker}"));
    }
}
