using UnityEngine;
using UnityEngine.Experimental.Rendering;

// The pipeline states a played round draws with, made before the first frame (T99, PsoLibrary): a build started with -pso-trace <file> records every graphics state it draws with into that file as it quits, added to what the file held (so several runs make one) (Unity's GraphicsStateCollection), kept in the game as Resources/PsoWarm.graphicsstate; every other build start warms the kept states before the first scene loads, so a fresh pipeline library (a new build's first run, T95) makes them behind Unity's start and no frame in play waits on one. -no-pso-warm leaves them cold, for a measure before and after. A build only; never in the Editor.
public static class PsoWarmed
{
    static GraphicsStateCollection traced;
    static string traceTo;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        if (Application.isEditor) return;
        var args = CommandLine.Given;
        traceTo = PsoLibrary.TraceTo(args);
        if (traceTo != null)
        {
            traced = new GraphicsStateCollection();
            if (System.IO.File.Exists(traceTo)) traced.LoadFromFile(traceTo);
            bool begun = traced.BeginTrace();
            Application.quitting += SaveTrace;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "PSO TRACE {0} from {1} graphics states ({2}, {3}), kept at the quit in {4}", begun ? "begun" : "not begun", traced.totalGraphicsStateCount, SystemInfo.graphicsDeviceType, traced.isTracing ? "tracing" : "not tracing", traceTo));
            return;
        }
        if (!PsoLibrary.Warms(args))
        {
            Debug.Log("PSO WARM off");
            return;
        }
        try
        {
            var kept = Resources.Load<GraphicsStateCollection>(PsoLibrary.WarmKept);
            if (kept == null)
            {
                Debug.Log("PSO WARM none kept");
                return;
            }
            float from = GameClock.RealSeconds;
            kept.WarmUp().Complete();
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "PSO WARM {0} variants, {1} graphics states, for {2} {3}, in {4:0.00} s", kept.variantCount, kept.totalGraphicsStateCount, kept.runtimePlatform, kept.graphicsDeviceType, GameClock.RealSeconds - from));
        }
        catch (System.Exception e)
        {
            Debug.Log("PSO WARM failed: " + e.Message);
        }
    }

    static void SaveTrace()
    {
        if (traced == null) return;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "PSO TRACE at the quit: {0}, {1} graphics states", traced.isTracing ? "tracing" : "not tracing", traced.totalGraphicsStateCount));
        traced.EndTrace();
        bool saved = traced.SaveToFile(traceTo);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "PSO TRACE {0}: {1} variants, {2} graphics states, in {3}", saved ? "kept" : "not kept", traced.variantCount, traced.totalGraphicsStateCount, traceTo));
        traced = null;
    }
}
