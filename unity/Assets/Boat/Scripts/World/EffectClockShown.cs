using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The effects' clock handed to every shader once a frame before anything is drawn (X49): EffectClock's wrapped game clock as _EffectTime and its loop as _EffectLoop, in play, in every scene, and in the Editor's own views.
public static class EffectClockShown
{
    static readonly int TimeId = Shader.PropertyToID("_EffectTime"), LoopId = Shader.PropertyToID("_EffectLoop");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void InPlay() => Hook();

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]
    static void InEditor() => Hook();
#endif

    static void Hook()
    {
        RenderPipelineManager.beginContextRendering -= Set;
        RenderPipelineManager.beginContextRendering += Set;
        Set();
    }

    static void Set(ScriptableRenderContext context, List<Camera> cameras) => Set();

    public static void Set()
    {
        Shader.SetGlobalFloat(TimeId, EffectClock.Wrapped(GameClock.Now));
        Shader.SetGlobalFloat(LoopId, (float)EffectClock.Loop);
    }
}
