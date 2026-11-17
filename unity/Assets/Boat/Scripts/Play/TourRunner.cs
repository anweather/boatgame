using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// The tour, run by the game itself in a build (tools/tour.mjs): started with "-tour <file>" ("-tour-quick" for
// three stretches), it plays the same stretches as the old Editor tour did, through the same Probe, and writes a
// line of numbers for each, then quits. The game clock is scripted (GameClock.UseScript, D17): a fixed step a frame
// from a fixed start, one physics step a frame times the multiplier ("-tour-times <x>"), so the game runs as fast as
// it can draw and every run takes the same steps: no Editor, no clock to wait on. A played build is wrecked at the
// start, as the tour wants.
public class TourRunner : MonoBehaviour
{
    public static bool Active { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ScriptedFromTheFirstFrame()
    {
        var args = System.Environment.GetCommandLineArgs();
        if (System.Array.IndexOf(args, "-tour") < 0) return;
        float times = 1f;
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == "-tour-times") float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out times);
        GameClock.SetMultiplier(times);
        GameClock.ScriptSteps();
    }

    string file;
    bool quick;
    int errors;
    readonly List<string> lines = new();

    void Start()
    {
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-tour") file = args[i + 1];
        quick = System.Array.IndexOf(args, "-tour-quick") >= 0;
        if (file == null) { enabled = false; return; }
        Active = true;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        Application.logMessageReceived += (text, stack, type) => { if (type == LogType.Error || type == LogType.Exception) errors++; };
        StartCoroutine(Run());
    }

    static IEnumerator Seconds(float s) { yield return new WaitForSeconds(s); }

    void Line(string text)
    {
        lines.Add(text);
        File.WriteAllText(file, string.Join("\n", lines) + "\n"); // (LF, as the repository is)
    }

    IEnumerator Leg(Probe p)
    {
        while (!p.Finished) yield return null;
        Line(p.Report());
    }

    IEnumerator Run()
    {
        float began = Time.realtimeSinceStartup;
        Castaway c = null;
        while (c == null || !c.Begun || c.Waiting || Sailor.Mine == null || Probe.Instance == null) { c = Castaway.Instance; yield return null; }
        double clock = 30.0;
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == "-tour-from") double.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out clock);
        GameClock.UseScript(clock);
        GameClock.Ahead = 0.0;
        yield return Seconds(1f);
        var p = Probe.Instance;
        var s = Sailor.Mine;
        Boat raft = null;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None)) if (b.design.awash) raft = b;
        var home = IslandPlan.Home(1);
        var wreck = IslandPlan.Wreck(1);
        var up = Vector3.up;
        var wreckWay = new Vector3(wreck.villageWay.x, 0f, wreck.villageWay.y);
        var homeWay = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        void Clear()
        {
            s.TestTake(null, Vector2.zero);
            s.TestLook(() => null);
            s.TestMove(Vector2.zero);
            s.TestRun(false);
            raft.row = raft.steer = 0f;
        }
        // The raft put on the water where it is, as it is at that moment: put at the sea's level, it was put under a
        // crest as often as not and thrown out of the water, and that throw was the worst the first crossing tipped
        // (20 to 26 degrees in its first second, under 10 for the rest of it; B35).
        Vector3 Afloat(Vector3 at)
        {
            at.y = (Sea.Instance != null ? Sea.Instance.HeightAt(at) : 0f) + 0.15f;
            return at;
        }
        void Facing(Vector3 way)
        {
            var q = Quaternion.LookRotation(way, up);
            raft.Body.rotation = q;
            raft.transform.rotation = q;
        }

        if (!quick)
        {
            // 1. Walk the beach from where you wake to the raft's frame.
            s.TestLook(() => c.Site + up);
            s.TestHaul();
            p.Begin("1 walk down the beach to the frame", Vector3.zero);
            yield return Seconds(8f);
            Line(p.Report());
            Clear();
            // 10. One's own body in one's own view.
            p.BodyTour();
            yield return Leg(p);
        }

        // 9. The first crossing, while the world is fresh: the raft built where it is built, the sail up, the
        // helm for the village's dock head, until within 30 m or 40 minutes of game time.
        Clear();
        c.SkipToRaft();
        c.Place(Afloat(c.Site), Quaternion.LookRotation(wreckWay, up));
        c.SkipToRaft();
        raft.Sail.set = 1f;
        s.TestTake(Grip.Tiller, Vector2.zero);
        p.Begin("9 the first crossing", wreckWay);
        p.SteerTo(Village.Instance.DockHead);
        p.Hurry(1f, 2400f);
        yield return Leg(p);
        p.SteerTo(null);

        // 2. Away from the wreck island under sail.
        Clear();
        c.Place(Afloat(c.Site), Quaternion.LookRotation(wreckWay, up));
        c.SkipToRaft();
        raft.Sail.set = 1f;
        s.TestTake(Grip.Tiller, Vector2.zero);
        p.Begin("2 away from the wreck island under sail", wreckWay);
        p.Hurry(1f, 60f);
        yield return Leg(p);

        if (!quick)
        {
            // 3. Away from the village by oar.
            Clear();
            c.SkipToVillage();
            raft.row = 1f;
            s.TestTake(Grip.Tiller, Vector2.zero);
            Facing(homeWay);
            p.Begin("3 away from the village by oar", homeWay);
            p.Hurry(1f, 60f);
            yield return Leg(p);
            // 4. Away from the village under sail.
            Clear();
            c.SkipToVillage();
            raft.Sail.set = 1f;
            s.TestTake(Grip.Tiller, Vector2.zero);
            Facing(homeWay);
            p.Begin("4 away from the village under sail", homeWay);
            p.Hurry(1f, 60f);
            yield return Leg(p);
            // 5. The open sea before the wind.
            Clear();
            c.SkipToSea();
            raft.Sail.set = 1f;
            s.TestTake(Grip.Tiller, Vector2.zero);
            var w = Sea.Instance.weather.windToward;
            p.Begin("5 the open sea before the wind", new Vector3(w.x, 0f, w.y));
            p.Hurry(1f, 45f);
            yield return Leg(p);
            // 13. Tied at the dock.
            Clear();
            p.Moor();
            yield return Leg(p);
            // 11. Over the side under sail.
            Clear();
            p.Overboard(false, true, 8f);
            yield return Leg(p);
        }

        // 6. The storm, a hand on the anchor's post.
        Clear();
        c.SkipToStorm();
        s.TestTake(Grip.Anchor, Vector2.zero);
        p.Begin("6 the storm, holding on", Vector3.zero);
        p.Hurry(1f, 40f);
        yield return Leg(p);

        if (!quick)
        {
            // 7. The storm with empty hands.
            Clear();
            c.SkipToStorm();
            p.Begin("7 the storm, hands empty", Vector3.zero);
            p.Hurry(1f, 30f);
            yield return Leg(p);
            // 12. Over the side in the storm.
            Clear();
            p.Overboard(true, true, 8f);
            yield return Leg(p);
            // 8. Swimming at and under the raft in fair weather.
            Clear();
            c.SkipToSea();
            s.Strand(raft.transform.position + raft.transform.right * 3f - up * 1.5f, 0f);
            s.TestLook(() => raft.transform.position - up * 0.6f);
            s.TestHaul();
            p.Begin("8 swimming at and under the raft", Vector3.zero);
            p.Hurry(1f, 20f);
            yield return Leg(p);
        }

        Line($"errors in the log: {errors}");
        Line($"(the tour took {Time.realtimeSinceStartup - began:0} s of the clock for {GameClock.Time:0} s of game time)");
        Active = false;
        GameClock.UseReal();
        Application.Quit();
    }
}
