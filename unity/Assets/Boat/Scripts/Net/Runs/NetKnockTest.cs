using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of knocked down and helped up with two players (B296; tools/make/net.mjs <folder> 110 local knock), on both copies (-net-test-knock; NetSession adds it). Both begin aboard the raft; the host lays it upright 70 m off the village's dock and comes aboard. The joiner takes the steering oar and is knocked down (as a blow would): it lies, its hands let go. The host, the first time it sees the joiner lying, looks at the body and holds a hand closed on it until the joiner is up (about 2 s); the joiner is knocked down again and left alone, and comes to by itself (about 30 s). Each copy logs NET KNOCK lines: the joiner's state, its hands, and how and when it got up; the host films the joiner (a frame an eighth of a second) while it helps and for 3 s after each fall and each getting up, in its film folder. With -net-test-knock-ashore (make/net.mjs <folder> 110 local knockashore, #1356) the raft is not laid: both are set on the home island's ground a few metres up the beach from the village's dock, the joiner lying along the shore and the host beside it, and the joiner reaches for nothing.
public class NetKnockTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-knock", go => go.AddComponent<NetKnockTest>());
    }

    const float Stand = 18f, Take = 21f, Knocked = 24f, Help = 27f, Again = 40f;

    double nextLog, nextFrame, filmUntil;
    bool laid, stood, took, knocked, helping, helped, again, sawLying;
    float downAt = -1f, helpFrom = -1f;
    int frames;
    bool wasDown;
    readonly bool ashore = CommandLine.Has("-net-test-knock-ashore");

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

    static Vector3 Middle(NetSailor o)
    {
        float r = o.BodyYawSeen * Mathf.Deg2Rad;
        return o.Eyes + new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)) * (HelpUp.BodyLong * 0.4f);
    }

    void Update()
    {
        using var cost = Cost.Of("NetKnockTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        float t = GameClock.Time;
        if (GameClock.Now >= nextLog && t > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Log(host, s);
        }
        if (host && !laid && t > 12f && Village.Instance != null)
        {
            laid = true;
            if (!ashore)
            {
                Lay(raft);
                s.Board(raft);
            }
        }
        if (!laid && host || t < Stand) return;
        if (!stood)
        {
            if (ashore)
            {
                if (Village.Instance == null || Islands.Instance == null) return;
                stood = true;
                Strand(s, host);
            }
            else
            {
                stood = true;
                s.Board(raft, raft.transform.TransformPoint(new Vector3(host ? -0.7f : 0.6f, 0f, host ? -0.6f : 0.5f)));
                Debug.Log("NET KNOCK " + (host ? "the host" : "the joiner") + " stands on the raft");
            }
        }
        if (host) Helper(s, t);
        else Downed(s, t);
    }

    void Downed(Sailor s, float t)
    {
        if (!took && t >= Take)
        {
            took = true;
            if (ashore) return;
            s.TestTake(Grip.Oar, Vector2.zero);
            Debug.Log("NET KNOCK the joiner reaches for the steering oar");
        }
        if (!knocked && t >= Knocked)
        {
            knocked = true;
            string held = Holds(s);
            s.TestKnockDown(KnockedDown.ComesToAfter);
            downAt = t;
            Debug.Log("NET KNOCK the joiner is knocked down; before it held " + held);
        }
        if (knocked && !again && downAt >= 0f && !s.Knocked.Down && t > downAt + 0.1f)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET KNOCK the joiner up: {0} after {1:0.0} s down", s.LastUp, t - downAt));
            downAt = -1f;
        }
        if (!again && t >= Again)
        {
            again = true;
            s.TestKnockDown(KnockedDown.ComesToAfter);
            downAt = t;
            Debug.Log("NET KNOCK the joiner is knocked down again, alone");
        }
        if (again && downAt >= 0f && !s.Knocked.Down)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET KNOCK the joiner up: {0} after {1:0.0} s down", s.LastUp, t - downAt));
            downAt = -1f;
        }
        if (s.Knocked.Down != wasDown)
        {
            wasDown = s.Knocked.Down;
            Debug.Log("NET KNOCK the joiner " + (wasDown ? "lies down" : "stands up") + ", pose " + s.Pose + ", holding " + Holds(s));
        }
    }

    void Helper(Sailor s, float t)
    {
        var o = Other();
        if (o == null) return;
        bool lying = o.Pose == Rest.Pose.Lying;
        if (t < Knocked) return;
        s.TestLook(() => helped ? o.Eyes - Vector3.up * 0.5f : Middle(o));
        if (lying != sawLying)
        {
            sawLying = lying;
            filmUntil = GameClock.Now + 3.0;
            Debug.Log("NET KNOCK the host sees the joiner " + (lying ? "fall" : "get up"));
        }
        if ((helping || GameClock.Now < filmUntil) && GameClock.Now >= nextFrame && frames < 120)
        {
            nextFrame = GameClock.Now + 0.125;
            Picture("knock-" + frames.ToString("000", CultureInfo.InvariantCulture));
            frames++;
        }
        if (helped) return;
        if (lying && helpFrom < 0f && t >= Help)
        {
            helpFrom = t;
            helping = true;
            Debug.Log("NET KNOCK the host closes a hand on the joiner");
        }
        if (!helping) return;
        s.TestHands(true, false);
        if (!lying && t > helpFrom + 0.5f)
        {
            helping = false;
            helped = true;
            s.TestHands(false, false);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET KNOCK the host sees the joiner up {0:0.0} s after its hand closed on it", t - helpFrom));
        }
    }

    readonly System.Collections.Generic.HashSet<string> taken = new();

    void Picture(string name)
    {
        if (!taken.Add(name)) return;
        var film = Film();
        if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, name + ".png"));
    }

    static string Holds(Sailor s) => (s.Holding[0] != null ? s.Holding[0].grip.ToString() : "nothing") + " and " + (s.Holding[1] != null ? s.Holding[1].grip.ToString() : "nothing");

    static void Strand(Sailor s, bool host)
    {
        var home = IslandPlan.Home(Village.Instance.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        var along = new Vector3(way.z, 0f, -way.x);
        var shore = Village.Instance.DockHead;
        for (float d = 0f; d < 400f; d += 0.5f)
        {
            shore = Village.Instance.DockHead - way * d;
            if (GroundAt(shore) > 0.8f) break;
        }
        var lies = shore - way * 3f;
        var at = host ? lies + along * (HelpUp.BodyLong * 0.4f) - way * 1.1f : lies;
        at.y = GroundAt(at) + 0.05f;
        float yaw = host ? Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg : Mathf.Atan2(along.x, along.z) * Mathf.Rad2Deg;
        s.Strand(at, yaw);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET KNOCK {0} stands ashore at ({1:0.0},{2:0.0},{3:0.0}), the ground {4:0.00} m over the sea, aboard nothing", host ? "the host" : "the joiner", at.x, at.y, at.z, GroundAt(at)));
    }

    static float GroundAt(Vector3 p) => Islands.Instance != null ? Islands.Instance.HeightAt(new Vector2(p.x, p.z)) : -100f;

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
        Debug.Log("NET KNOCK the host lays the raft upright 70 m off the village's dock and comes aboard");
    }

    static void Log(bool host, Sailor s)
    {
        var o = Other();
        string theirs = o != null ? o.Pose.ToString().ToLowerInvariant() : "unseen";
        string mine = s.Pose.ToString().ToLowerInvariant() + (s.Aboard ? " aboard" : " ashore") + (s.Knocked.Down ? string.Format(CultureInfo.InvariantCulture, " down {0:0.0} s", s.Knocked.DownFor) : "") + ", holding " + Holds(s);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET KNOCK clock={0:0.0} {1}: me {2}; the other {3}", System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", mine, theirs));
    }

    static string Film()
    {
        var args = CommandLine.Given;
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
