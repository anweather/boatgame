using System.Globalization;
using UnityEngine;

// The frame watch (B504, a measurer; -frame-watch): every frame over SlowFrom seconds, or over the part of a second typed after the switch (-frame-watch 0.02), puts a FRAME SLOW line in the log with its length in seconds, what of ours cost most in it (Cost, the scopes named down to Fog.Plan and Calm.Plan when a plan is made on the main thread), the player loop's phases and the engine's markers in a development build (FramePhases), the world's clock, the collections since the frame before, the islands being made on workers then and the second since the start (by which tools/measure/play/stops.mjs puts it to a place).
public class FrameWatch : MonoBehaviour
{
    public const string Flag = "-frame-watch";
    public const double SlowFrom = 0.3;

    static double slowFrom = SlowFrom;
    int collections;
    bool woke;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        if (!CommandLine.Has(Flag)) return;
        var go = new GameObject("Frame watch");
        DontDestroyOnLoad(go);
        go.AddComponent<FrameWatch>();
        FramePhases.Now.Install();
        float asked = CommandLine.Strength(CommandLine.Given, Flag, 0f);
        if (asked > 0f && asked < 1f) slowFrom = asked;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "FRAME WATCH every frame over {0:0.0##} s said", slowFrom));
    }

    void Update()
    {
        using var cost = Cost.Of("FrameWatch.Update");
        if (!woke && FramePhases.Now.BeforeTheFirst.Length > 0)
        {
            woke = true;
            Debug.Log("FRAME BEFORE THE FIRST ours while the scene woke, ms " + FramePhases.Now.BeforeTheFirst);
        }
        int now = System.GC.CollectionCount(0);
        int gc = now - collections;
        collections = now;
        double seconds = FramePhases.Now.Ms / 1000.0;
        if (seconds <= slowFrom) return;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "FRAME SLOW {0:0.00#} {1}{2} world={3:0.00} gc={4} making={5} real={6:0.00}",
            seconds, FramePhases.Now.Said, FramePhases.Now.Marked, GameClock.World, gc, IslandPlan.Making, GameClock.RealSeconds));
    }
}
