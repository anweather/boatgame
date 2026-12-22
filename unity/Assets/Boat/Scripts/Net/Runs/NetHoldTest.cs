using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of one handle held by one player across machines (B439; tools/make/net.mjs <folder> 60 local hold), on both copies (-net-test-hold; NetSession adds it): the host lays the raft 70 m off the village's dock, takes the tiller and puts it hard over; the joiner then looks at the tiller and closes a hand on it for 3 s, and lets go; then both grab the speaking horn in the same moment without looking (TestGrab), as two hands reaching at once, and the higher-numbered player's lets go. Each copy says every half second what its player holds and the rudder's angle.
public class NetHoldTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-hold", go => go.AddComponent<NetHoldTest>());
    }

    public const float Stand = 18f, HostTakes = 21f, HostSteers = 1f, JoinerReaches = 26f, JoinerHolds = 3f, BothGrab = 34f;

    bool laid, stood, hostTook, steered, reached, letGo, grabbed;
    double nextLog;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static Handle Tiller(Boat raft) => raft.Handles.Find(h => h.grip == Grip.Tiller);

    void Update()
    {
        using var cost = Cost.Of("NetHoldTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        float t = GameClock.Time;
        if (GameClock.Now >= nextLog && t > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HOLD {0} at {1:0.0} s: holding {2} and {3}, the rudder {4:0.0} deg", host ? "host" : "joiner", t,
                s.Holding[0] != null ? s.Holding[0].Label : "nothing", s.Holding[1] != null ? s.Holding[1].Label : "nothing", raft.Rudder.angle));
        }
        if (host && !laid && t > 12f && Village.Instance != null)
        {
            laid = true;
            Lay(raft);
            s.Board(raft);
        }
        if (!laid && host || t < Stand) return;
        if (!stood)
        {
            stood = true;
            s.Board(raft, raft.transform.TransformPoint(host ? new Vector3(-0.3f, 0f, -raft.design.length * 0.5f + 0.9f) : new Vector3(0.4f, 0f, -raft.design.length * 0.5f + 1.3f)));
            Debug.Log("NET HOLD " + (host ? "the host" : "the joiner") + " stands near the tiller");
        }
        if (host) Host(s, t);
        else Joiner(s, raft, t);
        if (!grabbed && t >= BothGrab)
        {
            grabbed = true;
            bool took = s.TestGrab(1, Grip.Horn);
            Debug.Log($"NET HOLD the {(host ? "host" : "joiner")} grabs the speaking horn in the same moment: {(took ? "took it" : "could not")}");
        }
    }

    void Host(Sailor s, float t)
    {
        if (!hostTook && t >= HostTakes)
        {
            hostTook = true;
            bool took = s.TestGrab(0, Grip.Tiller);
            s.TestMove(new Vector2(1f, 0f));
            Debug.Log($"NET HOLD the host {(took ? "takes" : "could not take")} the tiller and puts it over");
        }
        if (hostTook && !steered && t >= HostTakes + HostSteers)
        {
            steered = true;
            s.TestMove(Vector2.zero);
        }
    }

    void Joiner(Sailor s, Boat raft, float t)
    {
        if (!reached && t >= JoinerReaches)
        {
            reached = true;
            var tiller = Tiller(raft);
            s.TestLookAndHold(() => tiller.transform.position);
            Debug.Log("NET HOLD the joiner looks at the tiller and closes a hand");
        }
        if (reached && !letGo && t >= JoinerReaches + JoinerHolds)
        {
            letGo = true;
            s.TestLetGo();
            s.TestLook(null);
            Debug.Log("NET HOLD the joiner opens its hands");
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
    }
}
