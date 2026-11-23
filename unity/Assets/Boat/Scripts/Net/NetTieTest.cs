// A two-player test of tying up together (-net-test-tie on both, net.mjs tie, B03; R03 moved it out of NetSession): the host lays the raft bow-on at the dock's head, again every two seconds until the joiner's line is on (untied, it drifts off); the joiner, aboard it, takes the painter, looks at the post and lets go, making it fast, and logs what it held and saw.
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class NetTieTest : MonoBehaviour
{
    float testAt;
    int tieStep;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Register() => NetTests.Add<NetTieTest>("-net-test-tie");

    void Update()
    {
        using var cost = Cost.Of("NetTieTest.Update");
        var net = NetworkManager.Singleton;
        if (net == null || Village.Instance == null || Sailor.Mine == null || GameClock.Time <= 10f) return;
        Boat raft = null;
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) raft = b;
        var home = IslandPlan.Home(Village.Instance.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
        var side = new Vector3(way.z, 0f, -way.x);
        Bollard post = null;
        foreach (var p in Bollard.All) if (p.above > 1f && (post == null || Vector3.Dot(p.Top - Village.Instance.DockHead, side) > 0f)) post = p;
        if (raft != null && post != null && net.IsServer && raft.TiedTo == null && GameClock.Time >= testAt && net.ConnectedClientsIds.Count > 1)
        {
            testAt = GameClock.Time + 2f;
            var at = post.Top + way * 2.2f - side * 0.6f;
            at.y = 0.2f;
            var turn = Quaternion.LookRotation(-way, Vector3.up);
            raft.Body.position = at; raft.Body.rotation = turn; raft.transform.SetPositionAndRotation(at, turn);
            raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
            if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
            raft.Sail.set = 0f;
            if (tieStep++ == 0) Debug.Log("NET TIE the host lays the raft at the dock's head (again every 2 s until it is tied)");
        }
        else if (raft != null && post != null && !net.IsServer && net.IsConnectedClient && GameClock.Time > 18f)
        {
            var s = Sailor.Mine;
            if (tieStep == 0) { tieStep = 1; testAt = GameClock.Time; s.TestTake(null, Vector2.zero); s.TestClose(false); }
            else if (tieStep == 1 && GameClock.Time - testAt > 1f) { tieStep = 2; s.TestTake(Grip.Painter, Vector2.zero); }
            else if (tieStep == 2 && GameClock.Time - testAt > 2f) { tieStep = 3; s.TestLookAndHold(() => post.Top); }
            else if (tieStep == 3 && GameClock.Time - testAt > 3f)
            {
                tieStep = 4;
                var bow = raft.transform.TransformPoint(raft.PainterCleat);
                var eye = Camera.main != null ? Camera.main.transform : null;
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET TIE the joiner lets go of the painter looking at post {0}{1}: holding {2}/{3}, aboard {4}, the bow {5:0.0} m from the post, the look {6:0} degrees off it",
                    post.Index, s.TieAt.HasValue ? "" : " (no post in reach!)", s.Holding[0] != null ? s.Holding[0].grip.ToString() : "-", s.Holding[1] != null ? s.Holding[1].grip.ToString() : "-",
                    s.boat != null ? s.boat.design.name : "no", (post.Top - bow).magnitude, eye != null ? Vector3.Angle(eye.forward, post.Top - eye.position) : -1f));
                s.TestTake(null, Vector2.zero);
                s.TestClose(false);
            }
        }
    }
}
