using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// The tour, run by the game itself in a build (tools/check/tour.mjs): started with "-tour <file>" ("-tour-quick" for
// three stretches), it plays the same stretches as the old Editor tour did (TourLegs), through the same Probe, and writes a
// line of numbers for each, then quits. The game clock is scripted (GameClock.UseScript, D17): a fixed step a frame
// from a fixed start, one physics step a frame times the multiplier ("-tour-times <x>"), so the game runs as fast as
// it can draw and every run takes the same steps: no Editor, no clock to wait on. A played build is wrecked at the
// start, as the tour wants.
public class TourRunner : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    const string Flag = "-tour", TimesFlag = "-tour-times", QuickFlag = "-tour-quick", StartFlag = "-tour-start", SwimFlag = "-tour-swim", SeamFlag = "-tour-wrap", FromFlag = "-tour-from";
    const float StartAboardSeconds = 30f, StartAboardMostTipped = 15f, ClockFrom = 30f;

    public static bool Active { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ScriptedFromTheFirstFrame()
    {
        if (!CommandLine.Has(Flag)) return;
        GameClock.SetMultiplier(SwitchValue.Number(TimesFlag, 1f));
        GameClock.ScriptSteps();
    }

    string file;
    int errors;
    readonly List<string> lines = new();

    void Start()
    {
        file = SwitchValue.After(Flag);
        if (file == null) { enabled = false; return; }
        Active = true;
        Application.runInBackground = true;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        Application.logMessageReceived += (text, stack, type) => { if (type == LogType.Error || type == LogType.Exception) errors++; };
        StartCoroutine(CommandLine.Has(StartFlag) ? StartAboard() : Run());
    }

    public void Line(string text)
    {
        lines.Add(text);
        File.WriteAllText(file, string.Join("\n", lines) + "\n");
    }

    static void Quit()
    {
        Active = false;
        GameClock.UseReal();
        Application.Quit();
    }

    IEnumerator StartAboard()
    {
        while (Sailor.Mine == null || Probe.Instance == null) yield return null;
        var p = Probe.Instance;
        p.Begin("0 the start aboard, the raft as it lies", Vector3.zero);
        p.Hurry(1f, StartAboardSeconds);
        float atThree = -1f;
        while (!p.Finished)
        {
            if (atThree < 0f && GameClock.Time >= 3f) atThree = p.Tipped;
            yield return null;
        }
        bool upright = p.Tipped < StartAboardMostTipped && p.AboardShare > 0.999f;
        Line(p.Report() + string.Format(CultureInfo.InvariantCulture, " | tipped to {0:0} deg by 3 s | errors in the log {1} | {2}",
            atThree, errors, upright ? "upright" : "NOT upright"));
        Quit();
    }

    IEnumerator Run()
    {
        float began = GameClock.RealSeconds;
        Castaway c = null;
        while (c == null || !c.Begun || c.Waiting || Sailor.Mine == null || Probe.Instance == null) { c = Castaway.Instance; yield return null; }
        double clock = Clock();
        GameClock.UseScript(clock);
        GameClock.MoveAheadTo(0.0);
        yield return MeasurerWait.Scaled(1f);
        var legs = new TourLegs(this, c);
        if (CommandLine.Has(SwimFlag) || CommandLine.Has(SeamFlag))
        {
            legs.Clear();
            yield return CommandLine.Has(SwimFlag) ? legs.SwimUnder() : new SeamLeg(this, legs).Play();
            Line($"errors in the log: {errors}");
            Quit();
            yield break;
        }
        foreach (var leg in CommandLine.Has(QuickFlag) ? legs.Quick(clock) : legs.Whole(clock))
            while (leg.MoveNext()) yield return leg.Current;
        Line($"errors in the log: {errors}");
        Line($"(the tour took {GameClock.RealSeconds - began:0} s of the clock for {GameClock.Time:0} s of game time)");
        Quit();
    }

    static double Clock() => SwitchValue.After(FromFlag) is { } from && double.TryParse(from, NumberStyles.Float, CultureInfo.InvariantCulture, out double clock) ? clock : ClockFrom;
}
