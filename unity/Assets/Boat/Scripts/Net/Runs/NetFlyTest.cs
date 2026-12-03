using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of flying with two players (B243; tools/make/net.mjs <folder> 50 local fly), on both copies (-net-test-fly; NetSession adds it). Both begin aboard the raft. The joiner takes to the air close beside the host, within its reach, kept there beside the raft as it drifts, and the host pictures it and logs a NET FLY CLOSE line, whether it takes it as in the water and offers a help hold (B332: neither); then it hangs 25 m over the sea beside the raft, flies on along the raft, then stops flying and drops into the sea; the host watches it and saves a picture of it in the air. Twice a second of the shared clock each copy logs a NET FLY line: where the joiner's feet are as it has them, whether it flies and whether it is in the water, and how far its body is laid over from upright (B317: 90 degrees laid flat in its flying pose).
public class NetFlyTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-fly", go => go.AddComponent<NetFlyTest>());
    }

    int step;
    float stepAt;
    double nextLog;
    bool pictured, closePictured, keepClose;
    float closeSince = -1f;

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
        using var cost = Cost.Of("NetFlyTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Log(host, s);
        }
        if (host)
        {
            Watch(s);
            return;
        }
        if (keepClose) s.Strand(raft.transform.position + raft.transform.right * 1.4f + Vector3.up * 0.4f, raft.transform.eulerAngles.y);
        if (!Net.IsConnectedClient || GameClock.Time < 16f || GameClock.Time < stepAt) return;
        switch (step)
        {
            case 0:
                s.Fly(true);
                keepClose = true;
                Next(6f, "the joiner flies close beside the host, within its reach");
                break;
            case 1:
                keepClose = false;
                s.Strand(raft.transform.position + raft.transform.right * 6f + Vector3.up * 25f, raft.transform.eulerAngles.y);
                Next(8f, "the joiner flies, 25 m over the sea beside the raft");
                break;
            case 2:
                s.Strand(s.transform.position + raft.transform.forward * 15f, raft.transform.eulerAngles.y);
                Next(4f, "the joiner flies 15 m on");
                break;
            case 3:
                s.Fly(false);
                Next(1f, "the joiner stops flying and drops");
                break;
        }
    }

    void Watch(Sailor s)
    {
        var o = Other();
        if (o == null) return;
        s.TestLook(() => o.Eyes);
        bool near = o.Flying && (o.Eyes - s.transform.position).magnitude < 4f;
        closeSince = near ? (closeSince < 0f ? GameClock.Time : closeSince) : -1f;
        if (!closePictured && closeSince >= 0f && GameClock.Time - closeSince > 2f)
        {
            closePictured = true;
            var folder = Film();
            if (folder != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(folder, "host-sees-the-joiner-flying-close.png"));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FLY CLOSE the host sees the joiner flying {0:0.0} m off: in the water {1}, a help hold {2}", (o.Eyes - s.transform.position).magnitude, o.InWater ? "yes" : "no", s.CouldHelp != null ? "SHOWN" : "not shown"));
        }
        if (pictured || o.Feet.y < 20f) return;
        pictured = true;
        var film = Film();
        if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, "host-sees-the-joiner-flying.png"));
        Debug.Log("NET FLY a picture: the host sees the joiner in the air" + (film != null ? "" : " (no film folder)"));
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET FLY " + what);
    }

    static void Log(bool host, Sailor s)
    {
        string line;
        if (host)
        {
            var o = Other();
            if (o == null) return;
            line = Where(o.Feet, false, o.InWater) + Laid(o.Robot);
        }
        else line = Where(s.transform.position, s.Flying, s.Swimming) + Laid(s.Robot);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FLY clock={0:0.0} {1} has the joiner {2}", System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", line));
    }

    static string Laid(RobotBody body) => body != null ? string.Format(CultureInfo.InvariantCulture, " laid {0:0}", Vector3.Angle(body.transform.up, Vector3.up)) : "";

    static string Where(Vector3 feet, bool flying, bool wet) =>
        string.Format(CultureInfo.InvariantCulture, "at ({0:0.00},{1:0.00},{2:0.00}){3}{4}", feet.x, feet.y, feet.z, flying ? " flying" : "", wet ? " in the water" : "");

    static string Film()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
