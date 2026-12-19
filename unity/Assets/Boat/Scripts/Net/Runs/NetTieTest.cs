using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// Tying up at the dock with two players (net.mjs tie, -net-test-tie): the host lays the raft at the dock's head every 2 s until it is tied; the joiner takes the painter, looks at the bollard beside it and lets the painter go there, logging NET TIE.
public class NetTieTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-tie", go => go.AddComponent<NetTieTest>());
    }

    bool on = true;
    float testAt;
    int tieStep;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetTieTest.Update");
        if (Net == null) return;
        if (on && Village.Instance != null && Sailor.Mine != null && GameClock.Time > 10f)
        {
            Boat raft = null;
            foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) raft = b;
            var home = IslandPlan.Home(Village.Instance.seed);
            var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y);
            var side = new Vector3(way.z, 0f, -way.x);
            Bollard post = null;
            foreach (var p in Bollard.All) if (p.above > 1f && (post == null || Vector3.Dot(p.Top - Village.Instance.DockHead, side) > 0f)) post = p;
            if (raft != null && post != null && Net.IsServer && raft.Afloat.TiedTo == null && GameClock.Time >= testAt && Net.ConnectedClientsIds.Count > 1)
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
            else if (raft != null && post != null && !Net.IsServer && Net.IsConnectedClient && GameClock.Time > 18f)
            {
                var s = Sailor.Mine;
                if (tieStep == 0) { tieStep = 1; testAt = GameClock.Time; s.TestTake(null, Vector2.zero); s.TestClose(false); }
                else if (tieStep == 1 && GameClock.Time - testAt > 1f) { tieStep = 2; s.TestTake(Grip.Painter, Vector2.zero); }
                else if (tieStep == 2 && GameClock.Time - testAt > 2f) { tieStep = 3; s.TestLookAndHold(() => post.Top); }
                else if (tieStep == 3 && GameClock.Time - testAt > 3f)
                {
                    tieStep = 4;
                    var bow = raft.transform.TransformPoint(raft.Gear.PainterCleat);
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
}
