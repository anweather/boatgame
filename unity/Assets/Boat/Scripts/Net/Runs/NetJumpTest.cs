using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of jumping between the dock and the raft with two players (B79; tools/make/net.mjs <folder> 70 local jump), on both copies (-net-test-jump; NetSession adds it). Both begin aboard the raft; once the joiner is in, the host lays the raft alongside the dock's head and ties it, and stands still. The joiner jumps from the raft's edge onto the dock, then from the dock's edge back onto the raft, and logs where it came down each time. Twice a second of the shared clock each copy logs a NET JUMP line: where it has the joiner (on the raft, ashore, in the water) and its feet in the world.
public class NetJumpTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-jump", go => go.AddComponent<NetJumpTest>());
    }

    float stepAt;
    double nextLog;
    int step;
    Vector3 laidAt;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetJumpTest.Update");
        var s = Sailor.Mine;
        var village = Village.Instance;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || village == null || raft == null) return;
        bool host = Net.IsServer;
        var home = IslandPlan.Home(village.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        var side = new Vector3(way.z, 0f, -way.x);
        var face = village.DockHead + way * 1.3f;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Log(host);
        }
        if (host)
        {
            Lay(raft, face, way, side);
            return;
        }
        if (GameClock.Time < stepAt || !Net.IsConnectedClient) return;
        switch (step)
        {
            case 0:
                if (GameClock.Time < 20f || (raft.transform.position - (face + way * (HullShape.HalfWidth(raft.design, 0f) + 0.35f))).magnitude > 2f) return;
                Next(1f, "the raft lies alongside");
                break;
            case 1:
                {
                    var toDock = raft.transform.InverseTransformDirection(-way);
                    toDock.y = 0f;
                    s.Board(raft, raft.transform.TransformPoint(toDock.normalized * 5f));
                    var look = face - way * 1.3f + Vector3.up * 1.2f;
                    s.TestLook(() => look);
                }
                Next(2f, "at the raft's edge, looking at the dock");
                break;
            case 2:
                s.TestJump();
                Next(2.5f, "jumps for the dock");
                break;
            case 3:
                Landed(s, raft);
                s.Strand(face - way * 0.35f + Vector3.up * 0.02f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                s.TestLook(() => raft.transform.position + Vector3.up * 0.2f);
                Next(2f, "at the dock's edge, looking at the raft");
                break;
            case 4:
                s.TestMove(new Vector2(0f, 1f));
                s.TestJump();
                Next(0.1f, "jumps for the raft");
                break;
            case 5:
                s.TestMove(Vector2.zero);
                Next(2.5f, "in the air");
                break;
            case 6:
                Landed(s, raft);
                s.TestLook(() => null);
                Next(1f, "done: watching");
                break;
        }
    }

    void Lay(Boat raft, Vector3 face, Vector3 way, Vector3 side)
    {
        if (Net.ConnectedClientsIds.Count < 2 || GameClock.Time < 12f || GameClock.Time < stepAt) return;
        stepAt = GameClock.Time + 4f;
        bool joinerAboard = false;
        foreach (var other in NetSailor.All)
            if (other != null && !other.IsOwner && other.OnBoat == raft) joinerAboard = true;
        if (step > 0 && (!joinerAboard || (raft.transform.position - laidAt).magnitude < 1.5f)) return;
        laidAt = face + way * (HullShape.HalfWidth(raft.design, 0f) + 0.35f);
        laidAt.y = 0.2f;
        var turn = Quaternion.LookRotation(side, Vector3.up);
        raft.Anchor.Stow();
        raft.Body.position = laidAt;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(laidAt, turn);
        raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(laidAt, turn);
        raft.Sail.set = 0f;
        Bollard post = null;
        foreach (var p in Bollard.All) if (p.above > 1f && (post == null || Vector3.Dot(p.Top - Village.Instance.DockHead, side) > 0f)) post = p;
        raft.Afloat.ShowTie(post, 3f);
        if (step++ == 0) Debug.Log("NET JUMP the host lays the raft alongside the dock's head and ties it (again while the joiner is aboard and it has moved 1.5 m)");
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET JUMP the joiner " + what);
    }

    static void Landed(Sailor s, Boat raft)
    {
        var p = s.transform.position;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET JUMP the joiner came down on {0} at {1:0.00},{2:0.00},{3:0.00}, having risen {4:0.00} m", s.Aboard ? (s.boat == raft ? "the raft" : s.boat.design.name) : s.Swimming ? "the water" : "the dock", p.x, p.y, p.z, s.JumpTop - s.JumpedFrom.y));
    }

    static void Log(bool host)
    {
        var inv = CultureInfo.InvariantCulture;
        string on;
        Vector3 feet;
        if (!host)
        {
            var s = Sailor.Mine;
            on = s.Aboard ? "raft" : s.Swimming ? "water" : "ashore";
            feet = s.transform.position;
        }
        else
        {
            NetSailor joiner = null;
            foreach (var other in NetSailor.All) if (other != null && !other.IsOwner) joiner = other;
            if (joiner == null) return;
            on = joiner.OnBoat != null ? "raft" : joiner.InWater ? "water" : "ashore";
            feet = joiner.Feet;
        }
        Debug.Log(string.Format(inv, "NET JUMP clock={0:0.0} {1} has the joiner {2} at {3:0.00},{4:0.00},{5:0.00}", System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", on, feet.x, feet.y, feet.z));
    }
}
