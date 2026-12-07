using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// A charm cast by the hands while standing aboard (T153; tools/measure/meteor/cast-aboard.mjs): started by "-cast-aboard <raft|ship> <kind> <out.csv>" in a build, it boards the raft or the ship laid at her pier, puts a charm of that kind in the right hand, looks at the sea AimOut metres off, closes the left hand to gather and lets it go once full, twice; every frame from the round's start to AfterCast seconds after the cast goes in the csv with its phases, our dearest costs, the collections and the bytes made, and a summary of each round in <out>.txt; then it quits.
public class CastAboard : MonoBehaviour
{
    public const string Flag = "-cast-aboard";
    public const float SettleSeconds = 20f, TakeAt = 1f, GatherAt = 3f, AfterCast = 3f, AimOut = 60f, BetweenRounds = 15f, ReadyWithin = 90f, GiveUpAfter = 30f;
    static readonly float[] FirstTurns = { 0f, -30f, 30f, -60f, 60f }, SecondTurns = { 50f, -50f, 100f, -100f, 150f };

    string boatKind, kind, outFile;
    readonly StringBuilder rows = new StringBuilder().AppendLine("round,frame,t_s,ms,main_ms,render_ms,gpu_ms,collections,alloc_kb,look_down_deg,aim_m,events,phases");
    readonly StringBuilder summary = new();
    readonly Dictionary<int, string> events = new();
    readonly FrameTiming[] timing = new FrameTiming[1];
    static readonly WaitForEndOfFrame EndOfFrame = new();
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        var args = System.Environment.GetCommandLineArgs();
        int k = System.Array.IndexOf(args, Flag);
        if (k < 0 || k + 3 >= args.Length) return;
        var go = new GameObject("Cast aboard");
        DontDestroyOnLoad(go);
        var c = go.AddComponent<CastAboard>();
        c.boatKind = args[k + 1];
        c.kind = args[k + 2];
        c.outFile = args[k + 3];
    }

    void Start() => StartCoroutine(Run());

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static float LookDown()
    {
        var view = Camera.main;
        return view != null ? -Mathf.Asin(Mathf.Clamp(view.transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg : 0f;
    }

    static float AimMetres(SpellCharm charm)
    {
        var view = Camera.main;
        if (charm == null || view == null || !charm.Aiming) return -1f;
        return Vector3.Distance(view.transform.position, charm.AimAt);
    }

    void Mark(string what)
    {
        int f = GameClock.Frame;
        events[f] = events.TryGetValue(f, out var was) ? was + ";" + what : what;
        Debug.Log($"CAST ABOARD {what} (frame {f})");
    }

    IEnumerator Run()
    {
        while (Sailor.Mine == null || Raft() == null || CharmHands.Instance == null || OwnRafts.Instance == null || GameClock.RealSeconds < SettleSeconds) yield return null;
        var s = Sailor.Mine;
        Boat boat;
        if (boatKind == "ship")
        {
            boat = OwnRafts.Instance.LayShip();
            while (boat.Stowed) yield return null;
            yield return GameClock.WaitReal(2f);
            s.Board(boat, boat.transform.TransformPoint(ShipPlan.Helm + new Vector3(1f, 0f, 2f)));
        }
        else
        {
            boat = Raft();
            s.Board(boat);
        }
        s.TestMove(Vector2.zero);
        s.TestHands(false, false);
        yield return GameClock.WaitReal(SettleSeconds);
        FramePhases.Install();
        var dock = Village.Instance != null ? Village.Instance.DockHead : Vector3.zero;
        var away = boat.transform.position - dock;
        away.y = 0f;
        away = away.sqrMagnitude > 1f ? away.normalized : Vector3.forward;
        SpellCharm charm = null;
        for (int round = 1; round <= 2; round++)
        {
            var looked = AimFor(boat, away, round);
            s.TestLook(() => looked);
            yield return Round(round, () => charm, c => charm = c, s);
            if (round != 1) continue;
            yield return GameClock.WaitReal(BetweenRounds);
            float waitedFrom = GameClock.RealSeconds;
            while (charm != null && !charm.Ready && GameClock.RealSeconds - waitedFrom < ReadyWithin) yield return null;
        }
        File.WriteAllText(outFile, rows.ToString());
        File.WriteAllText(Path.ChangeExtension(outFile, ".txt"), summary.ToString());
        Debug.Log("CAST ABOARD done: " + outFile);
        Application.Quit();
    }

    Vector3 AimFor(Boat boat, Vector3 away, int round)
    {
        var from = boat.transform.position;
        float level = SeaInScene.Handed.Here ? SeaInScene.Handed.Level : 0f;
        Vector3 aim = default;
        foreach (float turn in round == 1 ? FirstTurns : SecondTurns)
        {
            aim = from + Quaternion.Euler(0f, turn, 0f) * away * AimOut;
            aim.y = level;
            if (kind != "iceberg" || Icebergs.Refusal(Icebergs.Planned(from, aim)) == null) break;
        }
        return aim;
    }

    IEnumerator Round(int round, System.Func<SpellCharm> held, System.Action<SpellCharm> took, Sailor s)
    {
        var ms = new List<float>();
        float start = GameClock.RealSeconds, castAt = -1f;
        bool gathering = false;
        int closedAt = -100;
        int collections = System.GC.CollectionCount(0);
        long allocated = System.GC.GetAllocatedBytesForCurrentThread();
        int gcThis = 0;
        long allocThis = 0;
        string worstSaid = "";
        float worst = 0f;
        int over = 0;
        yield return EndOfFrame;
        while (castAt < 0f || GameClock.RealSeconds - castAt < AfterCast)
        {
            float t = GameClock.RealSeconds - start;
            var charm = held();
            if (round == 1 && charm == null && t >= TakeAt)
            {
                took(SpellCharm.InHand(1, kind));
                Mark("take");
            }
            charm = held();
            if (gathering && castAt < 0f && charm != null && charm.Gathered < 0f && GameClock.Frame - closedAt > 2)
            {
                s.TestHands(false, false);
                gathering = false;
                Mark("gather not begun, the hand opened");
            }
            else if (!gathering && castAt < 0f && charm != null && t >= (round == 1 ? GatherAt : GatherAt - TakeAt) && charm.Ready && charm.Aiming && GameClock.Frame - closedAt > 4)
            {
                s.TestHands(true, false);
                gathering = true;
                closedAt = GameClock.Frame;
                Mark("gather");
            }
            if (gathering && castAt < 0f && charm != null && charm.Gathered >= CharmCasting.GatherSeconds + 0.15f)
            {
                s.TestHands(false, false);
                castAt = GameClock.RealSeconds;
                Mark("cast");
            }
            if (t > GiveUpAfter) break;
            bool got = FrameTimingManager.GetLatestTimings(1, timing) > 0;
            float frameMs = (float)FramePhases.Ms;
            int f = GameClock.Frame - 1;
            events.TryGetValue(f, out var ev);
            rows.AppendLine(string.Format(Inv, "{0},{1},{2:0.000},{3:0.00},{4:0.00},{5:0.00},{6:0.00},{7},{8:0.0},{9:0.00},{10:0.0},{11},{12}", round, f, t, frameMs, got ? timing[0].cpuMainThreadFrameTime : -1.0, got ? timing[0].cpuRenderThreadFrameTime : -1.0, got ? timing[0].gpuFrameTime : -1.0, gcThis, allocThis / 1024.0, LookDown(), AimMetres(charm), ev ?? "", FramePhases.Said.Replace(',', ' ')));
            if (frameMs > 0f)
            {
                ms.Add(frameMs);
                if (frameMs > FrameMeter.LongFrameMs) over++;
                if (frameMs > worst)
                {
                    worst = frameMs;
                    worstSaid = string.Format(Inv, "frame {0} at {1:0.00} s{2} {3}", f, t, ev != null ? " (" + ev + ")" : "", FramePhases.Said);
                }
            }
            int cNow = System.GC.CollectionCount(0);
            long aNow = System.GC.GetAllocatedBytesForCurrentThread();
            gcThis = cNow - collections;
            allocThis = aNow - allocated;
            collections = cNow;
            allocated = aNow;
            yield return EndOfFrame;
        }
        var c = held();
        ms.Sort();
        summary.AppendLine(string.Format(Inv, "{0} {1} round {2}: {3} frames, p95 {4:0.00} ms, worst {5:0.00} ms, over 16.6: {6}; casts {7}, refused {8}; worst {9}",
            boatKind, kind, round, ms.Count, ms.Count > 0 ? ms[Mathf.Min(ms.Count - 1, (int)(ms.Count * 0.95f))] : 0f, worst, over, c != null ? c.Casts : -1, c != null ? c.Refused ?? "-" : "-", worstSaid));
    }
}
