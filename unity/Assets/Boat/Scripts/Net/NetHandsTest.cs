using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the hands on what they hold with two players (B208; tools/net.mjs <folder> 120 local hands), on both copies (-net-test-hands; NetSession adds it). Both begin aboard the raft at sea; the host lays it upright 70 m off the village's dock and comes aboard. The joiner takes and works, in turn, the tiller, both oars, the sheet, the halyard, the anchor's line and the speaking horn, then both sit and the joiner rows with the game at 4 times (B220: its hands at the plain pace); the host watches it. Twice a second of the shared clock each copy logs a NET HANDS line: what the joiner holds, how far each of its hands is from its grip and how fast each went in the boat in real time, on its own body (the joiner) or the body it sees (the host); the host saves a picture of each.
public class NetHandsTest : MonoBehaviour
{
    static readonly Grip[][] Holds =
    {
        new[] { Grip.Tiller },
        new[] { Grip.Oar, Grip.Oar },
        new[] { Grip.Sheet },
        new[] { Grip.Halyard },
        new[] { Grip.Anchor },
        new[] { Grip.Horn },
    };

    const float HoldFor = 8f, From = 20f, HurriedFor = 40f, HurriedTimes = 4f;
    static float HurriedFrom => From + HoldFor * Holds.Length;

    double nextLog;
    bool laid;
    string seenHeld = "nothing";
    float seenSince;
    readonly System.Collections.Generic.HashSet<string> pictured = new();

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static NetSailor Other()
    {
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner) return o;
        return null;
    }

    static int Hold(float time) => time < From ? -1 : time < HurriedFrom ? (int)((time - From) / HoldFor) : time < HurriedFrom + HurriedFor ? Holds.Length : Holds.Length + 1;

    static string Name(int hold) => hold >= 0 && hold < Holds.Length ? string.Join("+", System.Array.ConvertAll(Holds[hold], g => g.ToString().ToLowerInvariant())) : hold == Holds.Length ? "oar+oar seated at " + HurriedTimes.ToString(CultureInfo.InvariantCulture) + " times" : "nothing";

    int working = -1, hostStage = -1;
    bool rowsSeated;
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

    static string Hurried(string held) => held != "nothing" && GameClock.Multiplier > 1.01f ? held + "-hurried" : held;

    void HostStage(Sailor s, int hold)
    {
        if (hold == hostStage) return;
        hostStage = hold;
        var hurry = FindAnyObjectByType<Hurrying>(FindObjectsInactive.Include);
        if (hold == Holds.Length)
        {
            if (hurry != null) hurry.enabled = false;
            s.TestRest();
            GameClock.SetMultiplier(HurriedTimes);
            Debug.Log("NET HANDS the host sits and runs the game at " + HurriedTimes.ToString(CultureInfo.InvariantCulture) + " times");
        }
        else if (hold > Holds.Length)
        {
            GameClock.SetMultiplier(1f);
            if (hurry != null) hurry.enabled = true;
        }
    }

    void Update()
    {
        using var cost = Cost.Of("NetHandsTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        if (host && !laid && GameClock.Time > 12f && Village.Instance != null)
        {
            laid = true;
            Lay(raft);
            s.Board(raft, raft.transform.TransformPoint(new Vector3(0f, 0f, 0.9f)));
        }
        int hold = Hold(GameClock.Time);
        if (host)
        {
            var o = Other();
            if (o == null) return;
            HostStage(s, hold);
            s.TestLook(() => o.Eyes - Vector3.up * 0.5f);
            string held = Hurried(Holding(o.HandleIn(0), o.HandleIn(1)));
            if (o.Robot != null) Went(raft, o.HandleIn(0) != null ? o.Robot.HandAt(0) : null, o.HandleIn(1) != null ? o.Robot.HandAt(1) : null);
            if (held != seenHeld)
            {
                seenHeld = held;
                seenSince = GameClock.Time;
            }
            if (held == "nothing") return;
            if (GameClock.Now >= nextLog)
            {
                nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
                if (o.Robot != null) Log("host", held, Gap(o.HandleIn(0), o.Robot.HandAt(0)), Gap(o.HandleIn(1), o.Robot.HandAt(1)), Going());
            }
            if (!pictured.Contains(held) && GameClock.Time - seenSince > 4f)
            {
                pictured.Add(held);
                var film = Film();
                string name = "host-sees-the-joiner-hold-" + held.Replace('+', '-');
                if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, name + ".png"));
                Debug.Log("NET HANDS a picture: " + name + (film != null ? "" : " (no film folder)"));
            }
            return;
        }
        if (s.Robot != null) Went(raft, s.Holding[0] != null ? s.Robot.HandAt(0) : null, s.Holding[1] != null ? s.Robot.HandAt(1) : null);
        if (GameClock.Now >= nextLog && s.Robot != null && (s.Holding[0] != null || s.Holding[1] != null))
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Log("joiner", Hurried(Holding(s.Holding[0], s.Holding[1])), Gap(s.Holding[0], s.Robot.HandAt(0)), Gap(s.Holding[1], s.Robot.HandAt(1)), Going());
        }
        if (hold == Holds.Length && !rowsSeated && Rest.Seated(s.Pose) && GameClock.Time > HurriedFrom + 2f)
        {
            rowsSeated = true;
            s.TestGrab(0, Grip.Oar);
            s.TestGrab(1, Grip.Oar);
            s.TestMove(new Vector2(0f, 1f));
            Debug.Log("NET HANDS the joiner, seated, works " + Name(hold));
        }
        if (hold == working) return;
        working = hold;
        s.TestLetGo();
        s.TestMove(Vector2.zero);
        if (hold == Holds.Length)
        {
            s.TestRest();
            Debug.Log("NET HANDS the joiner sits");
            return;
        }
        if (hold < 0 || hold > Holds.Length)
        {
            if (hold > Holds.Length) Debug.Log("NET HANDS the joiner lets go: done");
            return;
        }
        for (int i = 0; i < Holds[hold].Length; i++) s.TestGrab(i, Holds[hold][i]);
        s.TestMove(new Vector2(0f, Holds[hold][0] == Grip.Sheet ? -1f : 1f));
        Debug.Log("NET HANDS the joiner takes and works " + Name(hold));
    }

    static void Lay(Boat raft)
    {
        var home = IslandPlan.Home(Village.Instance.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        var at = Village.Instance.DockHead + way * 70f;
        at.y = 0.2f;
        var turn = Quaternion.LookRotation(new Vector3(way.z, 0f, -way.x), Vector3.up);
        raft.MakeFast(null, 0f);
        raft.Anchor.Stow();
        raft.Sail.set = 0f;
        raft.Body.position = at;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(at, turn);
        raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
        Debug.Log("NET HANDS the host lays the raft upright 70 m off the village's dock and comes aboard");
    }

    static string Gap(Handle h, Vector3 wrist)
    {
        if (h == null) return "-";
        var (a, b, _) = h.Boat != null ? h.Boat.GripLine(h) : (h.transform.position, h.transform.position, 0f);
        return (Grips.Nearest(a, b, wrist) - wrist).magnitude.ToString("0.00", CultureInfo.InvariantCulture);
    }

    static string Holding(Handle left, Handle right)
    {
        if (left == null && right == null) return "nothing";
        string Of(Handle h) => h == null ? "" : h.grip.ToString().ToLowerInvariant();
        return left != null && right != null ? Of(left) + "+" + Of(right) : Of(left ?? right);
    }

    static void Log(string who, string held, string left, string right, string going) =>
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDS clock={0:0.0} {1} has the joiner holding {2}: its hands {3} and {4} m from their grips{5}", System.Math.Round(GameClock.Now * 2.0) / 2.0, who, held, left, right, going));

    static string Film()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
