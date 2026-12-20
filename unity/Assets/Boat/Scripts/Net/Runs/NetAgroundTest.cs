using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A friend's boat far from the host strikes what their own screen shows (B491, B228; tools/make/net.mjs <folder> 260 local aground), on both copies (-net-test-aground): the host stands on the village's dock; the joiner, aboard, has the raft laid 40 m short of a reef 3 to 7 km from home, then 20 m short of a floe of the drifting ice; the machine that runs her pushes her at it, and each copy logs whether she struck and was holed and who ran her. With -net-test-aground-aboard (net.mjs agroundtwo, #1389) both stay aboard, the host's machine runs her and lays her AboardShort from the reef and pushes her at AboardSpeed, fast and near enough that she strikes the reef rather than grinding aground on it, so the friend aboard her copy has a thump to hear. The raft is turned to the way she is pushed as the push begins, so a few degrees of drift while she waits cannot glance her off the reef's edge.
public class NetAgroundTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-aground", go => go.AddComponent<NetAgroundTest>());
    }

    const float ReefFrom = 20f, IceFrom = 120f, Each = 100f, PushFor = 25f, Speed = 3.5f, AboardSpeed = 6f, ReefShort = 15f, AboardShort = 6f, ShallowAt = 0.1f, IceShort = 20f, IceOff = 600f;

    static readonly bool BothAboard = CommandLine.Has("-net-test-aground-aboard");
    static float Pushed => BothAboard ? AboardSpeed : Speed;
    static float Short => BothAboard ? AboardShort : ReefShort;

    int laid = -1, pushed = -1, told = -1;
    float pushedAt;
    Vector3 aim;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static bool Reef(out Vector3 at, out Vector3 way)
    {
        at = way = Vector3.zero;
        var home = Village.Instance.DockHead;
        var home2 = new Vector2(home.x, home.z);
        var plans = new List<IslandPlan>();
        IslandPlan.Near(Village.Instance.seed, home2, 8000f, plans);
        plans.Sort((a, b) => (a.centre - home2).sqrMagnitude.CompareTo((b.centre - home2).sqrMagnitude));
        foreach (var plan in plans)
        {
            float off = (plan.centre - home2).magnitude;
            if (off < 3500f || off > 7000f) continue;
            var toward = (plan.centre - home2) / off;
            float highest = float.MinValue;
            for (float d = 1500f; d > 0f; d -= 2f)
            {
                var p = plan.centre - toward * d;
                float ground = plan.Shape(p, out float coral, out float rock, out _);
                highest = Mathf.Max(highest, ground);
                if (ground < ShallowAt) continue;
                way = new Vector3(toward.x, 0f, toward.y);
                at = new Vector3(p.x, 0f, p.y) - way * Short;
                return true;
            }
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET AGROUND the island at ({0:0}, {1:0}), {2:0} m off: its ground along the way in rises to {3:0.00} m at most", plan.centre.x, plan.centre.y, off, highest));
        }
        return false;
    }

    internal static bool Floe(out Vector3 at, out Vector3 way)
    {
        at = Vector3.zero;
        way = Vector3.forward;
        var list = new List<IceDrift.Piece>();
        double now = GameClock.World;
        IceDrift.Near(FarFaces.Islands.Seed, new Vector2(0f, IceWall.Line - IceOff), now, 500f, null, list);
        float bestAway = float.MaxValue;
        bool any = false;
        foreach (var p in list)
        {
            if (p.size < 6f || p.size > 16f || p.clear < 150f || p.kind != IceDrift.Kind.Floe && p.kind != IceDrift.Kind.BergyBit) continue;
            float away = Mathf.Abs(World.Toward(0f, p.x));
            if (away >= bestAway) continue;
            bestAway = away;
            at = new Vector3(IceDrift.XAt(p.u, now), 0f, p.z - 0.5f * p.size - IceShort);
            any = true;
        }
        return any;
    }

    void Update()
    {
        using var cost = Cost.Of("NetAgroundTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        if (Net == null || !Net.IsListening || s == null || raft == null || Village.Instance == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        float t = (float)GameClock.World;
        int phase = t < ReefFrom ? -1 : t < ReefFrom + Each ? 0 : t < IceFrom + Each ? 1 : 2;
        if (t >= IceFrom && phase == 0) phase = 1;
        if (phase < 0 || phase > (BothAboard ? 0 : 1)) return;
        string what = phase == 0 ? "the reef" : "the drifting ice";
        if (host && laid < phase)
        {
            laid = phase;
            if (phase == 0 && !BothAboard) s.Strand(Village.Instance.DockHead + Vector3.up * 0.2f, 0f);
            bool found = phase == 0 ? Reef(out var at, out var way) : Floe(out at, out way);
            if (!found)
            {
                Debug.Log("NET AGROUND no " + what + " found to lay the raft at");
                return;
            }
            at = raft.Afloat.Floating(SeaInScene.Handed, at);
            var turn = Quaternion.LookRotation(way);
            raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
            raft.Sail.set = 0f;
            raft.Body.position = at;
            raft.Body.rotation = turn;
            raft.transform.SetPositionAndRotation(at, turn);
            if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
            var home = Village.Instance.DockHead;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET AGROUND the host lays the raft {0:0} m short of {1} at ({2:0}, {3:0}), {4:0} m from the village's dock", phase == 0 ? Short : IceShort, what, at.x, at.z, new Vector2(at.x - home.x, at.z - home.z).magnitude));
        }
        if (raft.remote || pushed >= phase || t < (phase == 0 ? ReefFrom : IceFrom) + 5f || !Ready(raft, phase)) return;
        pushed = phase;
        pushedAt = GameClock.Time;
        aim = phase == 0 ? (Reef(out _, out var reefWay) ? reefWay : raft.transform.forward) : FloeNow(raft, out var floe) ? Flat(floe - raft.transform.position) : Vector3.forward;
        Debug.Log($"NET AGROUND {(host ? "host" : "joiner")} runs the raft and pushes her at {what} at {Pushed} m/s");
        StartCoroutineFor(raft, phase);
    }

    internal static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v.normalized;
    }

    internal static bool FloeNow(Boat raft, out Vector3 at)
    {
        at = Vector3.zero;
        var list = new List<IceDrift.Piece>();
        double now = GameClock.World;
        var p = raft.transform.position;
        IceDrift.Near(FarFaces.Islands.Seed, new Vector2(p.x, p.z), now, 120f, null, list);
        float best = float.MaxValue;
        foreach (var piece in list)
        {
            if (piece.size < 6f || piece.kind != IceDrift.Kind.Floe && piece.kind != IceDrift.Kind.BergyBit) continue;
            var c = new Vector3(IceDrift.XAt(piece.u, now), 0f, piece.z);
            float d = (c - p).sqrMagnitude;
            if (d >= best) continue;
            best = d;
            at = c;
        }
        return best < float.MaxValue;
    }

    static bool Ready(Boat raft, int phase)
    {
        if (phase == 1)
        {
            var drift = Object.FindFirstObjectByType<IceDriftDrawn>();
            return drift != null && drift.Solids > 0;
        }
        var ahead = raft.transform.position + raft.transform.forward * (Short + 5f);
        return Physics.Raycast(ahead + Vector3.up * 30f, Vector3.down, out var hit, 80f, ~0, QueryTriggerInteraction.Ignore) && hit.rigidbody == null && hit.point.y > -3f;
    }

    void StartCoroutineFor(Boat raft, int phase) => StartCoroutine(Push(raft, phase));

    System.Collections.IEnumerator Push(Boat raft, int phase)
    {
        string what = phase == 0 ? "the reef" : "the drifting ice";
        float struckSeen = raft.Afloat.StruckAt;
        var along = new Vector3(aim.x, 0f, aim.z);
        if (along.sqrMagnitude > 1e-4f)
        {
            var turned = Quaternion.LookRotation(along.normalized, Vector3.up);
            raft.Body.rotation = turned;
            raft.Body.angularVelocity = Vector3.zero;
            raft.Sharing.Jump(raft.Body.position, turned);
        }
        raft.Body.linearVelocity = aim * Pushed;
        raft.row = 1f;
        bool grounded = false;
        while (GameClock.Time - pushedAt < PushFor && !raft.remote && raft.Afloat.StruckAt == struckSeen)
        {
            grounded |= raft.Afloat.Aground;
            yield return null;
        }
        raft.row = 0f;
        yield return new WaitForSeconds(3f);
        bool struck = raft.Afloat.StruckAt != struckSeen;
        var p = raft.transform.position;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET AGROUND {0} at {1}: {2}, the hull holed {3:0.00} L/s, {4:0.00} m/s left, at ({5:0}, {6:0}), run {7}, her hold {8:0} L",
            Net.IsServer ? "host" : "joiner", what, struck ? string.Format(CultureInfo.InvariantCulture, "struck at {0:0.00} m/s", raft.Afloat.StruckBy) : grounded ? "aground" : "NOT struck", raft.Bilge.holed, new Vector2(raft.Body.linearVelocity.x, raft.Body.linearVelocity.z).magnitude, p.x, p.z, raft.remote ? "elsewhere" : "here", raft.Bilge.Hold));
    }
}
