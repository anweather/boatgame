using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of resting with two players (B120; tools/make/net.mjs <folder> 90 local rest), on both copies (-net-test-rest; NetSession adds it). Both begin aboard the raft at sea; the host lays it upright 70 m off the village's dock and comes aboard. The joiner goes to the raft's starboard side, facing out, and sits on its edge, lies back, sits up and stands by walking in; then the host does the same on the port side. Each watches the other and saves a picture of the other sitting and lying (in its film folder). Twice a second of the shared clock each copy logs a NET REST line: the pose, the edge and the eyes' height over the feet of the joiner and of the host, as it has them.
public class NetRestTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-rest", go => go.AddComponent<NetRestTest>());
    }

    float stepAt;
    double nextLog;
    int step;
    bool laid;
    Rest.Pose seen;
    bool seenEdge;
    float seenSince = -1f;
    readonly System.Collections.Generic.HashSet<string> taken = new();

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static NetSailor Other()
    {
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner) return o;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetRestTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Log(host, s);
        }
        Watch(host);
        if (host && !laid && GameClock.Time > 12f && Village.Instance != null)
        {
            laid = true;
            Lay(raft);
            s.Board(raft);
        }
        if (!laid && host || GameClock.Time < 16f) return;
        if (GameClock.Time < stepAt || !host && !Net.IsConnectedClient) return;
        float from = host ? 52f : 20f, side = host ? -1f : 1f;
        if (step == 0 && GameClock.Time < from)
        {
            if (Other() is NetSailor o) s.TestLook(() => o.Eyes - Vector3.up * 0.4f);
            return;
        }
        string who = host ? "the host" : "the joiner";
        switch (step)
        {
            case 0:
                s.Board(raft, raft.transform.TransformPoint(new Vector3(side * 5f, 0f, host ? -0.4f : 0.4f)));
                s.TestLook(() => raft.transform.position + raft.transform.right * (side * 12f) + Vector3.up * 0.6f);
                Next(2f, who, "at the raft's side, looking out");
                break;
            case 1:
                s.TestRest();
                Next(5f, who, "presses rest");
                break;
            case 2:
                Said(who, s);
                s.TestRest();
                Next(5f, who, "presses rest again");
                break;
            case 3:
                Said(who, s);
                s.TestRest();
                Next(3f, who, "presses rest again");
                break;
            case 4:
                Said(who, s);
                s.TestMove(new Vector2(0f, -1f));
                Next(0.6f, who, "walks in");
                break;
            case 5:
                s.TestMove(Vector2.zero);
                Said(who, s);
                if (Other() is NetSailor o) s.TestLook(() => o.Eyes - Vector3.up * 0.4f);
                Next(1f, who, "done: watching");
                break;
        }
    }

    static void Lay(Boat raft)
    {
        var home = IslandPlan.Home(Village.Instance.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        var at = Village.Instance.DockHead + way * 70f;
        at.y = 0.2f;
        var turn = Quaternion.LookRotation(new Vector3(way.z, 0f, -way.x), Vector3.up);
        raft.Afloat.MakeFast(null, 0f);
        raft.Anchor.Stow();
        raft.Sail.set = 0f;
        raft.Body.position = at;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(at, turn);
        raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
        Debug.Log("NET REST the host lays the raft upright 70 m off the village's dock and comes aboard");
    }

    void Watch(bool host)
    {
        var o = Other();
        if (o == null) return;
        if (o.Pose != seen || o.OnEdge != seenEdge)
        {
            seen = o.Pose;
            seenEdge = o.OnEdge;
            seenSince = GameClock.Time;
            return;
        }
        string name = (host ? "host-sees-the-joiner-" : "joiner-sees-the-host-") + seen.ToString().ToLowerInvariant() + (seenEdge ? "-on-the-edge" : "");
        if (!Rest.Seated(seen) || seenSince < 0f || GameClock.Time - seenSince < 2.5f || taken.Contains(name)) return;
        taken.Add(name);
        var film = Film();
        if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, name + ".png"));
        Debug.Log("NET REST a picture: " + name + (film != null ? "" : " (no film folder)"));
    }

    void Next(float seconds, string who, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET REST " + who + " " + what);
    }

    static string Of(Rest.Pose pose, bool edge, float eyes) => string.Format(CultureInfo.InvariantCulture, "{0},{1},{2:0.00}", pose.ToString().ToLowerInvariant(), edge ? "edge" : "ground", eyes);

    static void Said(string who, Sailor s) => Debug.Log("NET REST " + who + " is " + Of(s.Pose, s.OnEdge, EyesOver(s)) + (s.Aboard ? " aboard" : " not aboard"));

    static float EyesOver(Sailor s) => s.view.transform.position.y - s.transform.position.y;

    static void Log(bool host, Sailor s)
    {
        var o = Other();
        if (o == null) return;
        string mine = Of(s.Pose, s.OnEdge, EyesOver(s)), theirs = Of(o.Pose, o.OnEdge, o.Eyes.y - o.Seen.y);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET REST clock={0:0.0} {1} has the joiner {2} and the host {3}", System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", host ? theirs : mine, host ? mine : theirs));
    }

    static string Film()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
