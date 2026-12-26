using System.Globalization;
using UnityEngine;

// A test of the hands on what they hold with two players (B208; tools/make/net.mjs <folder> 160 local hands), on both copies (-net-test-hands; NetSession adds it). Both begin aboard the raft at sea; the host lays it upright 70 m off the village's dock and comes aboard. The joiner takes and works, in turn, the tiller, both oars, both oars again from the rowing place (B318), the sheet, the halyard, the anchor's line, the speaking horn and the bucket (bailing, aboard the village canoe the host launches for it); the host watches it. Twice a second of the shared clock each copy logs a NET HANDS line: what the joiner holds, how far each of its hands is from its grip and how fast each went in the boat in real time, on its own body (the joiner) or the body it sees (the host); the host saves a picture of each. The joiner begins once its game has run three seconds without standing still and with the shared clock, which it catches up to as it joins, so that a hold is judged by seconds that were played. The host writes its report four times a second, so that a pennant's swing as the raft rolls does not fall between two rows. Once a second each logs how many times the joiner's bucket dipped, on its own body or the one the host sees (B230).
public class NetHandsTest : NetRun
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-hands", go => go.AddComponent<NetHandsTest>());

    static readonly Grip[][] Holds =
    {
        new[] { Grip.Tiller },
        new[] { Grip.Oar, Grip.Oar },
        new[] { Grip.Rowing },
        new[] { Grip.Sheet },
        new[] { Grip.Halyard },
        new[] { Grip.Anchor },
        new[] { Grip.Horn },
        new[] { Grip.Bucket },
    };

    public const float DipsBy = 0.05f;

    const float HoldFor = 8f, From = 20f, StoodStill = 0.5f, RunsFor = 3f, CatchesUpBy = 0.25f, PennantsEvery = 0.25f;

    double nextLog;
    bool laid, launched;
    string seenHeld = "nothing";
    float seenSince;
    readonly System.Collections.Generic.HashSet<string> pictured = new();

    static Boat Canoe()
    {
        foreach (var b in Every<Boat>.All)
            if (!b.IsTheRaft && !b.Stowed && b.Handles.Exists(h => h.grip == Grip.Bucket)) return b;
        return null;
    }

    static bool Bails(int hold) => hold >= 0 && hold < Holds.Length && Holds[hold][0] == Grip.Bucket;

    float runs, begins = float.PositiveInfinity;
    double aheadOfOwn;

    static int Hold(float time, float from) => time < from ? -1 : (int)((time - from) / HoldFor);

    int JoinersHold()
    {
        double ahead = GameClock.Now - GameClock.Time;
        bool catchingUp = System.Math.Abs(ahead - aheadOfOwn) > CatchesUpBy;
        if (catchingUp) aheadOfOwn = ahead;
        runs = catchingUp || GameClock.FrameTookSeconds > StoodStill ? 0f : runs + GameClock.FrameTookSeconds;
        if (float.IsPositiveInfinity(begins) && runs > RunsFor && GameClock.Time >= From)
        {
            begins = GameClock.Time;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDS the joiner begins its holds at {0:0.0}, its game having run {1:0} s by the shared clock without standing still", begins, RunsFor));
        }
        return Hold(GameClock.Time, begins);
    }

    static string Name(int hold) => hold >= 0 && hold < Holds.Length ? string.Join("+", System.Array.ConvertAll(Holds[hold], g => g.ToString().ToLowerInvariant())) : "nothing";

    int working = -1;
    float dipHigh = float.MinValue, dipLow = float.MaxValue;
    bool dipping;
    int dips;
    double nextDips;

    void SeeBucket(Boat raft, Handle left, Handle right)
    {
        var bucket = left != null && left.grip == Grip.Bucket ? left : right != null && right.grip == Grip.Bucket ? right : null;
        if (bucket == null)
        {
            dipHigh = float.MinValue;
            dipLow = float.MaxValue;
            dips = 0;
            return;
        }
        float y = (bucket.Boat != null ? bucket.Boat.transform : raft.transform).InverseTransformPoint(bucket.transform.position).y;
        if (dipping)
        {
            dipLow = Mathf.Min(dipLow, y);
            if (y > dipLow + DipsBy)
            {
                dips++;
                dipping = false;
                dipHigh = y;
            }
        }
        else
        {
            dipHigh = Mathf.Max(dipHigh, y);
            if (y < dipHigh - DipsBy)
            {
                dipping = true;
                dipLow = y;
            }
        }
    }

    void LogDips(string who)
    {
        bool first = nextDips == 0.0;
        if (!Due(ref nextDips, EachSecond)) return;
        if (!first && dipHigh > float.MinValue) Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDS clock={0:0.0} {1} sees the joiner's bucket dip {2} times in a second", ToSecond, who, dips));
        dips = 0;
    }
    readonly Vector3?[] wristWas = new Vector3?[2];
    readonly float[] went = new float[2];
    float wentFor;

    void Went(Boat raft, Vector3? left, Vector3? right)
    {
        for (int i = 0; i < 2; i++)
        {
            var w = i == 0 ? left : right;
            var here = w.HasValue ? raft.transform.InverseTransformPoint(w.Value) : (Vector3?)null;
            if (here.HasValue && wristWas[i].HasValue) went[i] += (here.Value - wristWas[i].Value).magnitude;
            wristWas[i] = here;
        }
        wentFor += GameClock.FrameTookSeconds;
    }

    string Going()
    {
        float f = Mathf.Max(wentFor, 1e-3f);
        string said = string.Format(CultureInfo.InvariantCulture, ", going {0:0.00} and {1:0.00} m a second at {2:0.00} times", went[0] / f, went[1] / f, GameClock.Multiplier);
        went[0] = went[1] = wentFor = 0f;
        return said;
    }

    void Start() => StartCoroutine(EveryFrameDrawn());

    System.Collections.IEnumerator EveryFrameDrawn()
    {
        var drawn = new WaitForEndOfFrame();
        while (true)
        {
            yield return drawn;
            MeasureAsDrawn();
        }
    }

    void MeasureAsDrawn()
    {
        var s = Sailor.Mine;
        var raft = Raft();
        if (!InSession || s == null || raft == null) return;
        if (Net.IsServer)
        {
            var o = Other();
            if (o == null || o.Robot == null) return;
            Went(o.OnBoat != null ? o.OnBoat : raft, o.HandleIn(0) != null ? o.Robot.GripAt(0) : null, o.HandleIn(1) != null ? o.Robot.GripAt(1) : null);
            string held = Holding(o.HandleIn(0), o.HandleIn(1));
            if (held == "nothing" || !Due(ref nextLog, EachHalfSecond)) return;
            Log("host", held, Gap(o.HandleIn(0), o.Robot.GripAt(0)), Gap(o.HandleIn(1), o.Robot.GripAt(1)), Going() + Reached(o.Robot, o.HandleIn(0), o.HandleIn(1)));
            return;
        }
        if (s.Robot == null) return;
        Went(s.boat != null ? s.boat : raft, s.Holding[0] != null ? s.Robot.GripAt(0) : null, s.Holding[1] != null ? s.Robot.GripAt(1) : null);
        if (s.Holding[0] == null && s.Holding[1] == null || !Due(ref nextLog, EachHalfSecond)) return;
        Log("joiner", Holding(s.Holding[0], s.Holding[1]), Gap(s.Holding[0], s.Robot.GripAt(0)), Gap(s.Holding[1], s.Robot.GripAt(1)), Going() + Reached(s.Robot, s.Holding[0], s.Holding[1]));
    }

    void Update()
    {
        using var cost = Cost.Of("NetHandsTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (!InSession || s == null || raft == null || HostAlone) return;
        bool host = Net.IsServer;
        if (host && !laid && GameClock.Time > 12f && Village.Instance != null)
        {
            laid = true;
            NetSession.Instance.ReportsEvery = PennantsEvery;
            Lay(raft);
            s.Board(raft, raft.transform.TransformPoint(new Vector3(0f, 0f, 0.9f)));
        }
        if (host && !launched && Bails(Hold(GameClock.Time + HoldFor, From)) && CanoeYard.Instance != null)
        {
            launched = true;
            Debug.Log("NET HANDS the host launches the village canoe for the bucket: " + (CanoeYard.Instance.LaunchNow() != null ? "afloat" : "not afloat"));
        }
        if (host)
        {
            WatchTheJoiner(s, raft);
            return;
        }
        WorkTheHold(s, raft, JoinersHold());
    }

    void WorkTheHold(Sailor s, Boat raft, int hold)
    {
        SeeBucket(raft, s.Holding[0], s.Holding[1]);
        LogDips("joiner");
        if (hold == working && !(Bails(hold) && s.Holding[0] == null && s.Holding[1] == null)) return;
        if (hold == working)
        {
            var canoe = Canoe();
            if (canoe == null) return;
            if (s.boat != canoe) s.Board(canoe);
            if (s.TestGrab(0, Grip.Bucket))
            {
                s.TestMove(new Vector2(0f, 1f));
                Debug.Log("NET HANDS the joiner boards the canoe and bails");
            }
            return;
        }
        working = hold;
        s.TestLetGo();
        s.TestMove(Vector2.zero);
        if (hold < 0 || hold >= Holds.Length)
        {
            if (hold >= Holds.Length) Debug.Log("NET HANDS the joiner lets go: done");
            return;
        }
        if (Holds[hold][0] == Grip.Rowing) s.TestTakeTheOars();
        else for (int i = 0; i < Holds[hold].Length; i++) s.TestGrab(i, Holds[hold][i]);
        s.TestMove(new Vector2(0f, Holds[hold][0] == Grip.Sheet ? -1f : 1f));
        Debug.Log("NET HANDS the joiner takes and works " + Name(hold));
    }

    void WatchTheJoiner(Sailor s, Boat raft)
    {
        var o = Other();
        if (o == null) return;
        s.TestLook(() => o.Eyes - Vector3.up * 0.5f);
        string held = Holding(o.HandleIn(0), o.HandleIn(1));
        SeeBucket(raft, o.HandleIn(0), o.HandleIn(1));
        LogDips("host");
        if (held != seenHeld)
        {
            seenHeld = held;
            seenSince = GameClock.Time;
        }
        if (held == "nothing") return;
        if (!pictured.Contains(held) && GameClock.Time - seenSince > 4f)
        {
            pictured.Add(held);
            string name = "host-sees-the-joiner-hold-" + held.Replace('+', '-');
            RunFilm.Take(name + ".png");
            Debug.Log("NET HANDS a picture: " + name + RunFilm.NoFolder);
        }
    }

    internal static void Lay(Boat raft)
    {
        RunBoats.LayOffDock(raft);
        Debug.Log("NET HANDS the host lays the raft upright 70 m off the village's dock and comes aboard");
    }

    static string Reached(RobotBody robot, Handle left, Handle right)
    {
        string Of(int i, Handle h)
        {
            if (h == null) return "-";
            var (a, b, _) = h.Boat != null ? h.Boat.Gear.GripLine(h) : (h.transform.position, h.transform.position, 0f);
            var shoulder = robot.UpperArmAt(i);
            return string.Format(CultureInfo.InvariantCulture, "{0:0.00}/{1:0.00}", (Grips.Nearest(a, b, shoulder) - shoulder).magnitude, robot.ArmLength(i));
        }
        return "; shoulder to grip over the arm " + Of(0, left) + " and " + Of(1, right) + " m";
    }

    static string Gap(Handle h, Vector3 wrist)
    {
        if (h == null) return "-";
        var (a, b, _) = h.Boat != null ? h.Boat.Gear.GripLine(h) : (h.transform.position, h.transform.position, 0f);
        return (Grips.Nearest(a, b, wrist) - wrist).magnitude.ToString("0.00", CultureInfo.InvariantCulture);
    }

    static string Holding(Handle left, Handle right)
    {
        if (left == null && right == null) return "nothing";
        string Of(Handle h) => h == null ? "" : h.grip.ToString().ToLowerInvariant();
        return left != null && right != null ? Of(left) + "+" + Of(right) : Of(left ?? right);
    }

    static void Log(string who, string held, string left, string right, string going) =>
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDS clock={0:0.0} {1} has the joiner holding {2}: its hands {3} and {4} m from their grips{5}", ToHalfSecond, who, held, left, right, going));
}
