using System.Globalization;
using System.Text;
using Unity.Netcode;
using UnityEngine;

// A test of two players building the raft together (B02; tools/make/net.mjs <folder> 90 local build), on
// both copies (-net-test-build; NetSession adds it). Both begin wrecked. Once the joiner is in, the
// joiner walks to part 0, takes it, is stood at the frame and lets go (laid); the host meanwhile takes
// part 1, drops it at the camp, takes it again and lays it. Then both take part 2 at the same moment of
// the shared clock (a race: only one may have it), the winner lets it go, and the host lays the rest
// (Castaway.Lay). Twice a second each copy logs a NET BUILD line of what it sees: every part's state
// and place, the logs laid, whether it is done, where the raft is, and how far a part the other player
// holds is from that player's eyes.
public class NetBuildTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-build", go => go.AddComponent<NetBuildTest>());
    }

    float began = -1f, stepAt, nextLog, phaseFrom;
    int step;
    double raceAt = -1;
    string doing = "waiting for the other";

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetBuildTest.Update");
        var cast = Castaway.Instance;
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || cast == null || s == null || !cast.Begun || cast.Waiting) return;
        bool host = Net.IsServer;
        if (began < 0f)
        {
            if (host ? Net.ConnectedClientsIds.Count < 2 : !Net.IsConnectedClient) return;
            if (NetWorld.Instance == null || !NetWorld.Instance.IsSpawned || cast.PartCount < 4) return;
            began = GameClock.Time;
            stepAt = GameClock.Time + 6f;
            doing = "both in";
        }
        if (GameClock.Time >= nextLog)
        {
            nextLog = GameClock.Time + 0.5f;
            Log(cast, host);
        }
        // The race for part 2: when both have laid theirs, at the next whole ten seconds of the shared
        // clock that is five or more away (the same moment on both machines).
        if (raceAt < 0 && cast.LogsPlaced >= Castaway.AtStart + 2)
        {
            raceAt = System.Math.Ceiling((GameClock.Now + 5.0) / 10.0) * 10.0;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET BUILD the race for part 2 is at clock {0:0}", raceAt));
        }
        if (GameClock.Time < stepAt) return;
        if (host) Host(cast, s);
        else Joiner(cast, s);
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        phaseFrom = GameClock.Time;
        doing = what;
        Debug.Log("NET BUILD " + (Net.IsServer ? "host" : "joiner") + " step " + step + ": " + what);
    }

    static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

    // A place to stand by a part, toward the camp (or along the shore), and look at it from.
    static Vector3 By(Castaway cast, int i, float side)
    {
        var p = (Vector3)cast.PartPlace(i);
        var toCamp = Flat(cast.Camp - p);
        var dir = toCamp.sqrMagnitude > 0.01f ? toCamp.normalized : Vector3.forward;
        if (side != 0f) dir = Vector3.Cross(Vector3.up, dir) * side;
        var at = p + dir * 1.3f;
        return new Vector3(at.x, Mathf.Max(p.y, 0f), at.z);
    }

    static float Facing(Vector3 from, Vector3 to) { var d = Flat(to - from); return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }

    void StandBy(Castaway cast, Sailor s, int i, float side)
    {
        var at = By(cast, i, side);
        s.Strand(at, Facing(at, cast.PartPlace(i)));
        s.TestLook(() => (Vector3)cast.PartPlace(i));
        s.TestMove(Vector2.zero);
    }

    // Stood in the water at the frame, holding on to what is held.
    static void AtFrame(Castaway cast, Sailor s)
    {
        var toCamp = Flat(cast.Camp - cast.Site).normalized;
        var at = cast.Site + toCamp * 1.2f;
        s.Strand(at, Facing(at, cast.Site));
    }

    bool Race(Castaway cast, Sailor s, bool host)
    {
        if (raceAt < 0) return false;
        if (doing.StartsWith("waiting for the race") && GameClock.Now >= raceAt - 3.0 && GameClock.Now < raceAt)
        {
            StandBy(cast, s, 2, host ? 1f : -1f);
            doing = "at part 2 for the race";
        }
        else if (doing == "at part 2 for the race" && GameClock.Now >= raceAt)
        {
            s.TestClose(true);
            Next(host ? 4f : 1.5f, "took part 2 at clock " + GameClock.Now.ToString("0.00", CultureInfo.InvariantCulture));
            return true;
        }
        return false;
    }

    void Joiner(Castaway cast, Sailor s)
    {
        switch (step)
        {
            case 0:
                s.TestLook(() => (Vector3)cast.PartPlace(0) + Vector3.up * 0.2f);
                s.TestMove(new Vector2(0f, 1f));
                Next(0.2f, "walking to part 0");
                break;
            case 1:
                float off = Flat((Vector3)cast.PartPlace(0) - s.transform.position).magnitude;
                if (off > 1.6f && GameClock.Time - phaseFrom < 25f) break;
                s.TestMove(Vector2.zero);
                if (off > 1.6f) StandBy(cast, s, 0, 0f);
                Next(1f, off > 1.6f ? "did not get to part 0 walking (" + off.ToString("0.0", CultureInfo.InvariantCulture) + " m): stood by it" : "walked to part 0");
                break;
            case 2:
                s.TestClose(true);
                Next(1.5f, "takes part 0");
                break;
            case 3:
                AtFrame(cast, s);
                Next(2f, "stood at the frame holding part " + cast.HeldPart);
                break;
            case 4:
                s.TestClose(false);
                Next(2f, "let go at the frame");
                break;
            case 5:
                doing = "waiting for the race";
                step = 6;
                break;
            case 6:
                Race(cast, s, false);
                break;
            case 7:
                // (The loser of the race turns to watch the winner carry it off: one picture of a crew mate
                // carrying, for the record.)
                s.TestClose(false);
                // (From its side, where the arms reaching forward under what it carries can be seen.)
                if (Other() is NetSailor watched)
                {
                    var ahead = Quaternion.Euler(0f, watched.LookYaw, 0f) * Vector3.forward;
                    var side = Quaternion.Euler(0f, watched.LookYaw, 0f) * Vector3.right;
                    var at = watched.Eyes - Vector3.up * 1.6f + side * 2.6f + ahead * 0.5f;
                    at.y = Mathf.Max(at.y, 0f);
                    s.Strand(at, watched.LookYaw - 90f);
                }
                s.TestLook(() => Other() is NetSailor o ? o.Eyes - Vector3.up * 0.7f + Quaternion.Euler(0f, o.LookYaw, 0f) * Vector3.forward * 0.5f : (Vector3?)null);
                Next(1.2f, "lets go after the race (held part " + cast.HeldPart + "), looks at the other");
                break;
            case 8:
                var film = Film();
                if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, "watching-the-other-carry.png"));
                Next(1f, "a picture of the other carrying" + (film != null ? "" : " (no film folder)"));
                break;
            case 9:
                s.TestLook(() => null);
                doing = "done: watching";
                break;
        }
    }

    static NetSailor Other()
    {
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner) return o;
        return null;
    }

    static string Film()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }

    void Host(Castaway cast, Sailor s)
    {
        switch (step)
        {
            case 0:
                StandBy(cast, s, 1, 0f);
                Next(1f, "stood by part 1");
                break;
            case 1:
                s.TestClose(true);
                Next(1.5f, "takes part 1");
                break;
            case 2:
                s.Strand(cast.Camp, s.Yaw);
                Next(1.5f, "at the camp holding part " + cast.HeldPart);
                break;
            case 3:
                s.TestClose(false);
                Next(2.5f, "dropped it at the camp");
                break;
            case 4:
                s.TestLook(() => (Vector3)cast.PartPlace(1));
                Next(0.5f, "looks at part 1 where it fell");
                break;
            case 5:
                s.TestClose(true);
                Next(1.5f, "takes part 1 again");
                break;
            case 6:
                AtFrame(cast, s);
                Next(1.5f, "stood at the frame holding part " + cast.HeldPart);
                break;
            case 7:
                s.TestClose(false);
                Next(2f, "let go at the frame");
                break;
            case 8:
                doing = "waiting for the race";
                step = 9;
                break;
            case 9:
                Race(cast, s, true);
                break;
            case 10:
                s.TestClose(false);
                Next(3f, "lets go after the race (held part " + cast.HeldPart + ")");
                break;
            case 11:
                cast.Lay(1);
                Next(1f, "lays a log by hand");
                break;
            case 12:
                cast.Lay(1);
                Next(1f, "lays a log by hand");
                break;
            case 13:
                cast.Lay(2);
                Next(1f, "lays the mast by hand");
                break;
            case 14:
                s.TestLook(() => null);
                doing = "done: watching";
                break;
        }
    }

    void Log(Castaway cast, bool host)
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.Append(string.Format(inv, "NET BUILD clock={0:0.00} {1} doing={2} | logs={3} mast={4} done={5} held={6} | parts", GameClock.Now, host ? "host" : "joiner", doing.Replace(' ', '_'), cast.LogsPlaced, cast.MastPlaced, cast.Done, cast.HeldPart));
        for (int i = 0; i < cast.PartCount; i++)
        {
            var p = cast.PartPlace(i);
            sb.Append(string.Format(inv, " {0}:{1}@{2:0.00},{3:0.00},{4:0.00}", i, (int)p.w, p.x, p.y, p.z));
        }
        // A part the other player holds: how far it is from that player's eyes, as this machine draws them.
        sb.Append(" | carried");
        foreach (var other in NetSailor.All)
        {
            if (other == null || other.IsOwner) continue;
            for (int i = 0; i < cast.PartCount; i++)
            {
                var p = cast.PartPlace(i);
                if ((int)p.w == 2 + (int)other.OwnerClientId)
                    sb.Append(string.Format(inv, " {0}:{1:0.00}", i, ((Vector3)p - other.Eyes).magnitude));
            }
        }
        var raft = GameObject.Find("Log raft");
        if (raft != null) sb.Append(string.Format(inv, " | raft {0:0.00},{1:0.00},{2:0.00} stowed={3}", raft.transform.position.x, raft.transform.position.y, raft.transform.position.z, raft.GetComponent<Boat>().Stowed));
        Debug.Log(sb.ToString());
    }
}
