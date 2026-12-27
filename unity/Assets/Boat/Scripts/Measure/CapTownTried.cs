using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// A scripted player in the town in the caps, with -hollow in the city in the cave, or in any kept town (-town <place>, the city above the clouds) (-cap-town-try <file>): once the town is laid it does what the file says, a line at a time, in the town's own metres (at, go, run, look, gaze, watch <x y z seconds>, glide <how fast the eyes turn, for a film>, sound <name> <seconds, what one hears as a wav>, rate <frames a second at most>, keys, turn, jump, wander, hour, wait, shot, fps, say; casts off <part of a name>, casts on, casters, bias <of the sun's shade>), and writes beside it what came of each: reached or stuck and where (it is then set down where it was going), the frame's time, and the pictures; then it leaves the game. tools/measure/city/cap-town-try.mjs writes such files and reads the answers.
public sealed class CapTownTried : MonoBehaviour
{
    public const string Flag = "-cap-town-try";
    public const float Reached = 0.35f, StuckFor = 2.5f, StuckUnder = 0.12f, GoesFor = 90f, LooksAhead = 1.5f;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    string file;
    StreamWriter said;
    Vector3? gaze;
    int stuck, reached;
    readonly ShadeTried shade = new();
    float glides;
    Vector3 way;

    Vector3 Glided(Sailor s, Vector3 at)
    {
        var eye = s.view.transform.position;
        var wanted = (at - eye).normalized;
        way = glides <= 0f || way == Vector3.zero ? wanted : Vector3.Slerp(way, wanted, 1f - Mathf.Exp(-glides * GameClock.FrameTookSeconds)).normalized;
        return eye + way * 20f;
    }

    static Vector3 Corner => HollowInWorld.On ? HollowLaying.Middle : TownInWorld.Asked != null ? TownInWorld.Instance.Corner : CapTownInWorld.Corner;

    static float Zero => TownInWorld.Asked != null ? Corner.y : 0f;

    static bool Ready => HollowInWorld.On ? HollowInWorld.Instance is { Laid: true, Arriving: false } && (!WaysInWorld.On || WaysInWorld.Instance is { Laid: true, Arriving: false }) : TownInWorld.Asked != null ? TownInWorld.Instance is { Laid: true, Arriving: false } : CapTownInWorld.Instance is { Laid: true, Arriving: false };

    static float N(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!(SwitchValue.After(Flag) is { } file) || !(CapTownInWorld.On || HollowInWorld.On || TownInWorld.Asked != null)) return;
        new GameObject("The town in the caps tried").AddComponent<CapTownTried>().file = file;
    }

    void Say(string words)
    {
        var s = Sailor.Mine;
        var at = s != null ? s.transform.position - Corner : Vector3.zero;
        said.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0:0.0} s, {1:0.00} {2:0.00} {3:0.00}{4}{5}: {6}", GameClock.RealSeconds, at.x, at.y, at.z, s != null && s.InAir ? " in the air" : "", s != null && s.Swimming ? " swimming" : "", words));
        said.Flush();
    }

    IEnumerator Start()
    {
        said = new StreamWriter(Path.ChangeExtension(file, ".said.txt"), false, new UTF8Encoding(false)) { NewLine = "\n" };
        while (!Ready) yield return null;
        yield return GameClock.WaitReal(2f);
        Say("begins");
        foreach (string raw in File.ReadAllLines(file))
        {
            string line = raw.Split('#')[0].Trim();
            if (line.Length == 0) continue;
            yield return Done(line, line.Split(' ', System.StringSplitOptions.RemoveEmptyEntries));
        }
        Say(string.Format(CultureInfo.InvariantCulture, "ends: {0} places reached, stuck {1} times", reached, stuck));
        said.Close();
        yield return GameClock.WaitReal(0.5f);
        Application.Quit();
    }

    IEnumerator Done(string line, string[] w)
    {
        var s = Sailor.Mine;
        switch (w[0])
        {
            case "at":
                s.Strand(Corner + new Vector3(N(w[1]), N(w[2]), N(w[3])), w.Length > 4 ? N(w[4]) : s.Yaw);
                break;
            case "go":
            case "run":
                yield return Going(s, new Vector2(N(w[1]), N(w[2])), w.Length > 3 ? N(w[3]) : float.NaN, w[0] == "run", line);
                break;
            case "gaze":
                gaze = w.Length > 3 ? Corner + new Vector3(N(w[1]), N(w[2]), N(w[3])) : null;
                break;
            case "look":
                var at = Corner + new Vector3(N(w[1]), N(w[2]), N(w[3]));
                s.TestLook(() => at);
                yield return GameClock.WaitReal(0.25f);
                s.TestLook(null);
                break;
            case "glide":
                glides = N(w[1]);
                break;
            case "watch":
                var seen = Corner + new Vector3(N(w[1]), N(w[2]), N(w[3]));
                s.TestLook(() => Glided(s, seen));
                yield return GameClock.WaitReal(N(w[4]));
                break;
            case "rate":
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = (int)N(w[1]);
                break;
            case "sound":
                string heard = Path.Combine(Path.GetDirectoryName(file), w[1] + ".wav");
                File.WriteAllText(heard + ".begins", "");
                SoundMeter.Instance.Record(heard, N(w[2]));
                Say(line);
                break;
            case "keys":
                s.TestRun(w.Length > 4 && w[4] == "run");
                s.TestMove(new Vector2(N(w[1]), N(w[2])));
                yield return GameClock.WaitReal(N(w[3]));
                s.TestMove(Vector2.zero);
                s.TestRun(false);
                Say(line);
                break;
            case "turn":
                float yaw = N(w[1]) * Mathf.Deg2Rad;
                var way = new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)) * 20f;
                s.TestLook(() => s.view.transform.position + way);
                yield return GameClock.WaitReal(0.1f);
                s.TestLook(null);
                break;
            case "crouch":
                s.TestMove(new Vector2(0f, 0.3f));
                s.TestRest();
                yield return GameClock.WaitReal(0.15f);
                s.TestMove(Vector2.zero);
                yield return GameClock.WaitReal(1f);
                Say(line);
                break;
            case "jump":
                s.TestJump();
                yield return GameClock.WaitReal(w.Length > 1 ? N(w[1]) : 0f);
                break;
            case "hour":
                if (theSky.Here) theSky.ShiftHour(Mathf.Repeat(N(w[1]) - theSky.Hour, 24f));
                yield return GameClock.WaitReal(1.5f);
                break;
            case "wait":
                yield return GameClock.WaitReal(N(w[1]));
                break;
            case "shot":
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(Path.Combine(Path.GetDirectoryName(file), w[1] + ".png"));
                yield return GameClock.WaitReal(0.4f);
                Say("shot " + w[1]);
                break;
            case "fps":
                yield return Paced(w[1], N(w[2]));
                break;
            case "wander":
                yield return Wandering(s, N(w[1]), int.Parse(w[2]));
                break;
            case "casts":
                Say(line + ": " + shade.Casts(w[1] == "on", line.Substring(w[0].Length + w[1].Length + 1).Trim()));
                break;
            case "casters":
                foreach (string one in ShadeTried.Greatest(24)) Say("caster " + one);
                break;
            case "bias":
                shade.Bias(N(w[1]), w.Length > 2 ? N(w[2]) : 1f);
                Say(line);
                break;
            case "say":
                Say(line.Substring(4));
                break;
            default:
                Say("what is " + line);
                break;
        }
    }

    IEnumerator Going(Sailor s, Vector2 to, float level, bool run, string line)
    {
        var world = new Vector2(Corner.x, Corner.z) + to;
        float began = GameClock.RealFrameTime, since = began;
        var anchor = s.transform.position;
        s.TestRun(run);
        while (true)
        {
            var p = s.transform.position;
            var d = world - new Vector2(p.x, p.z);
            if (d.magnitude < Reached && (float.IsNaN(level) || Mathf.Abs(p.y - Zero - level) < 1f)) break;
            float now = GameClock.RealFrameTime;
            if ((p - anchor).magnitude > StuckUnder) (anchor, since) = (p, now);
            if (now - since > StuckFor || now - began > GoesFor)
            {
                stuck++;
                Say(string.Format(CultureInfo.InvariantCulture, "STUCK {0:0.00} m short of {1}", d.magnitude, line));
                if (!float.IsNaN(level)) s.Strand(new Vector3(world.x, Zero + level + 0.1f, world.y), s.Yaw);
                s.TestMove(Vector2.zero);
                s.TestRun(false);
                s.TestLook(null);
                yield break;
            }
            float yaw = s.Yaw * Mathf.Deg2Rad;
            var ahead = new Vector2(Mathf.Sin(yaw), Mathf.Cos(yaw));
            var unit = d.normalized;
            var eye = s.view.transform.position;
            s.TestLook(() => Glided(s, gaze ?? new Vector3(world.x, eye.y - 0.1f, world.y)));
            s.TestMove(new Vector2(ahead.y * unit.x - ahead.x * unit.y, Vector2.Dot(ahead, unit)) * Mathf.Clamp(d.magnitude / 0.4f, 0.35f, 1f));
            yield return null;
        }
        reached++;
        s.TestMove(Vector2.zero);
        s.TestRun(false);
        s.TestLook(null);
        Say(line);
    }

    IEnumerator Wandering(Sailor s, float seconds, int salt)
    {
        var from = s.transform.position;
        var last = from;
        var anchor = from;
        float began = GameClock.RealFrameTime, next = began, since = began, low = from.y, high = from.y, jump = 0f, held = 0f, far = 0f;
        int k = 0, pops = 0;
        while (GameClock.RealFrameTime - began < seconds)
        {
            float now = GameClock.RealFrameTime;
            if (now >= next)
            {
                k++;
                next = now + Mathf.Lerp(0.35f, 1.4f, Seeded.Unit(salt, k, 1));
                float yaw = Seeded.Unit(salt, k, 2) * 2f * Mathf.PI;
                var way = new Vector3(Mathf.Sin(yaw), -0.1f, Mathf.Cos(yaw)) * 20f;
                s.TestLook(() => s.view.transform.position + way);
                s.TestRun(Seeded.Unit(salt, k, 3) < 0.4f);
                s.TestMove(Seeded.Unit(salt, k, 4) < 0.2f ? new Vector2(0f, -1f) : new Vector2(0.4f * (Seeded.Unit(salt, k, 5) - 0.5f), 1f));
                if (Seeded.Unit(salt, k, 6) < 0.35f) s.TestJump();
            }
            yield return null;
            var p = s.transform.position;
            if (p.y - last.y > 0.62f)
            {
                pops++;
                Say(string.Format(CultureInfo.InvariantCulture, "POPPED up {0:0.00} m in a frame", p.y - last.y));
            }
            if ((p - anchor).magnitude > 0.25f) (anchor, since) = (p, now);
            held = Mathf.Max(held, now - since);
            (low, high, last, far) = (Mathf.Min(low, p.y), Mathf.Max(high, p.y), p, Mathf.Max(far, (p - from).magnitude));
            jump = Mathf.Max(jump, s.JumpTop - p.y);
        }
        s.TestMove(Vector2.zero);
        s.TestRun(false);
        s.TestLook(null);
        Say(string.Format(CultureInfo.InvariantCulture, "WANDERED {0:0} s: {1:0.0} m away at most, from {2:0.00} to {3:0.00} m up, held in one place {4:0.0} s at most, {5} pops", seconds, far, low - Corner.y, high - Corner.y, held, pops));
    }

    IEnumerator Paced(string name, float seconds)
    {
        var took = new List<float>();
        var engine = new FrameTiming[1];
        double main = 0.0, render = 0.0, card = 0.0;
        int timed = 0;
        var spent = new long[1];
        Cost.DearestSince(ref spent, 0, 0.0, false);
        float from = GameClock.RealFrameTime;
        while (GameClock.RealFrameTime - from < seconds)
        {
            yield return null;
            took.Add(GameClock.FrameTookSeconds * 1000f);
            FrameTimingManager.CaptureFrameTimings();
            if (FrameTimingManager.GetLatestTimings(1, engine) == 0) continue;
            main += engine[0].cpuMainThreadFrameTime;
            render += engine[0].cpuRenderThreadFrameTime;
            card += engine[0].gpuFrameTime;
            timed++;
        }
        took.Sort();
        float sum = 0f;
        foreach (float t in took) sum += t;
        Say(string.Format(CultureInfo.InvariantCulture, "FPS {0}: {1:0} frames a second, middle {2:0.0} ms, one in a hundred over {3:0.0} ms, the worst {4:0.0} ms, at {5}x{6}, hour {7:0.0}; the main thread {8:0.0} ms, the render thread {9:0.0} ms, the graphics card {10:0.0} ms",
            name, took.Count * 1000f / sum, took[took.Count / 2], took[took.Count * 99 / 100], took[^1], Screen.width, Screen.height, theSky.Hour, main / Mathf.Max(1, timed), render / Mathf.Max(1, timed), card / Mathf.Max(1, timed)));
        Say(took.Count + " frames cost us " + Cost.DearestSince(ref spent, 16, 1.0, true));
    }
}
