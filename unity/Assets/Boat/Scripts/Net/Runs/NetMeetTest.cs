using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// Two wave masters meet and part (B229, D19; tools/make/net.mjs <folder> 180 local meet), on both copies (-net-test-meet): the host lays the raft, the joiner aboard, Out off the village's dock and stands on the dock, so the joiner's machine runs her; the joiner sets her sail and lashes her tiller; an hour of the shared clock passes (a leap everywhere) and LeapSettles seconds more; the host flies in from MeetFrom to TogetherAt off her, so the two domains meet and the host's machine takes her, holds there HoldFor seconds, then flies out to PartTo, so they part and the joiner's machine takes her again. Each machine logs NET MEET lines every Every seconds of the shared clock: her place and turn, the sea's height under her, who runs her, the largest move of a frame past her going and the largest turn of a frame, and whether the joiner is aboard.
[DefaultExecutionOrder(1000)]
public class NetMeetTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-meet", go => go.AddComponent<NetMeetTest>());

    public const float LayFrom = 14f, Out = 3200f, Course = 200f, SailSet = 0.6f, PeggedFor = 5f, Hour = 3600f, MeetFrom = 2300f, TogetherAt = 1600f, PartTo = 2900f, Closing = 4f, LeapSettles = 8f, HoldFor = 15f, Overhead = 30f, Every = 0.25f, GoingOver = 0.5f, DeepUnder = -5f;

    enum Stage { Laying, Waiting, Leaping, Meeting, Together, Parting, Apart, Done }

    Stage stage;
    bool joinerSet, flying, wasRemote;
    float peggedSince = -1f, stageAt;
    double nextLog = double.NaN;
    Vector3 side, lastAt;
    Quaternion lastTurn;
    float lastWhen = float.NaN, step, turn;
    int closely;
    const int Closely = 40;
    readonly Queue<(float when, Vector3 at)> trail = new();

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static float Heading(Boat b) => PegPlan.Heading(b.transform.forward);

    static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

    static bool OpenWater(out Vector3 at)
    {
        var home = Village.Instance.DockHead;
        var plan = IslandPlan.Home(Village.Instance.seed);
        var plans = new List<IslandPlan>();
        float start = Mathf.Atan2(plan.villageWay.y, plan.villageWay.x);
        for (int i = 0; i < 24; i++)
        {
            float a = start + i * Mathf.PI / 12f;
            at = home + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * Out;
            var xz = new Vector2(at.x, at.z);
            plans.Clear();
            IslandPlan.Near(Village.Instance.seed, xz, 2500f, plans);
            bool deep = true;
            foreach (var p in plans)
                if (p.Shape(xz, out _, out _, out _) > DeepUnder) deep = false;
            if (deep) return true;
        }
        at = Vector3.zero;
        return false;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("NetMeetTest.LateUpdate");
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || s == null || Village.Instance == null) return;
        var raft = Raft();
        if (raft == null || !raft.TryGetComponent(out NetBoat shared) || !shared.IsSpawned) return;
        bool host = Net.IsServer;
        if (host) Host(s, raft);
        else Joiner(raft);
        Watch(host, s, raft);
    }

    void Host(Sailor s, Boat raft)
    {
        float t = GameClock.Time;
        switch (stage)
        {
            case Stage.Laying:
                if (Net.ConnectedClientsIds.Count < 2 || t < LayFrom) return;
                stage = Stage.Waiting;
                s.Strand(Village.Instance.DockHead + Vector3.up * 0.2f, 0f);
                if (!OpenWater(out var at))
                {
                    Debug.Log("NET MEET FAIL no open water found to lay the raft in");
                    stage = Stage.Done;
                    return;
                }
                at = raft.Afloat.Floating(SeaInScene.Handed, at);
                var turned = Quaternion.Euler(0f, Course, 0f);
                raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
                raft.Sail.set = 0f;
                raft.Body.position = at;
                raft.Body.rotation = turned;
                raft.transform.SetPositionAndRotation(at, turned);
                if (raft.TryGetComponent(out NetBoat laid)) laid.Jump(at, turned);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MEET the host lays the raft at ({0:0}, {1:0}) heading {2:0}, and stands on the village's dock", at.x, at.z, Course));
                return;
            case Stage.Waiting:
                if (!raft.Helm.Pegged || !raft.remote)
                {
                    peggedSince = -1f;
                    return;
                }
                if (peggedSince < 0f) peggedSince = t;
                if (t - peggedSince < PeggedFor) return;
                stage = Stage.Leaping;
                double to = GameClock.World + Hour;
                var landing = new[] { LeapPlanned.Flat(raft.transform.position), LeapPlanned.Flat(Village.Instance.DockHead) };
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MEET an hour passes: the host leaps the shared clock from {0:0.0} to {1:0.0} s", GameClock.World, to));
                if (NetWorld.Instance != null) NetWorld.Instance.LeapPlannedEverywhere(to, landing, () => Leapt(to));
                else Leapt(to);
                return;
            case Stage.Leaping:
                return;
            case Stage.Meeting:
            case Stage.Together:
            case Stage.Parting:
            case Stage.Apart:
                Hang(s, raft, t);
                return;
        }
    }

    void Leapt(double to)
    {
        GameClock.MoveWorldTo(to);
        var raft = Raft();
        if (raft == null) return;
        side = Flat(raft.transform.right).normalized;
        stage = Stage.Meeting;
        stageAt = GameClock.Time;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MEET the clock is at {0:0.0} s; the host flies in from {1:0} m off the raft at ({2:0}, {3:0}) to {4:0} m", GameClock.World, MeetFrom, raft.transform.position.x, raft.transform.position.z, TogetherAt));
    }

    void Hang(Sailor s, Boat raft, float t)
    {
        float since = t - stageAt;
        float off = stage switch
        {
            Stage.Meeting => Mathf.Lerp(MeetFrom, TogetherAt, (since - LeapSettles) / Closing),
            Stage.Together => TogetherAt,
            Stage.Parting => Mathf.Lerp(TogetherAt, PartTo, since / Closing),
            _ => PartTo,
        };
        if (!flying)
        {
            flying = true;
            s.Fly(true);
        }
        var at = Flat(raft.transform.position) + side * off;
        at.y = SeaInScene.Handed.Level + Overhead;
        s.Strand(at, 0f);
        if (stage == Stage.Meeting && since >= LeapSettles + Closing && !raft.remote) Next(Stage.Together, "the host's machine runs the raft; they hold together");
        else if (stage == Stage.Together && since >= HoldFor) Next(Stage.Parting, "the host flies out to " + PartTo.ToString("0", CultureInfo.InvariantCulture) + " m off her");
        else if (stage == Stage.Parting && since >= Closing && raft.remote) Next(Stage.Apart, "the joiner's machine runs the raft again; they hold apart");
        else if (stage == Stage.Apart && since >= HoldFor) Next(Stage.Done, "done");
    }

    void Next(Stage to, string said)
    {
        stage = to;
        stageAt = GameClock.Time;
        Debug.Log("NET MEET " + said);
    }

    void Joiner(Boat raft)
    {
        if (joinerSet || raft.remote) return;
        if (Mathf.Abs(Mathf.DeltaAngle(Heading(raft), Course)) > 5f) return;
        joinerSet = true;
        raft.Sail.set = SailSet;
        raft.Helm.Peg(true);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MEET the joiner's machine runs the raft: it sets her sail and lashes her tiller at {0:0.0} deg", raft.Helm.PegHeading));
    }

    void Watch(bool host, Sailor s, Boat raft)
    {
        float now = GameClock.Time;
        var at = raft.transform.position;
        var turned = raft.transform.rotation;
        if (!float.IsNaN(lastWhen) && now > lastWhen)
        {
            float dt = now - lastWhen;
            while (trail.Count > 1 && now - trail.Peek().when > GoingOver) trail.Dequeue();
            var going = Vector3.zero;
            if (trail.Count > 1)
            {
                var first = trail.Peek();
                if (lastWhen > first.when) going = Flat(lastAt - first.at) / (lastWhen - first.when);
            }
            float moved = (Flat(at - lastAt) - going * dt).magnitude;
            if (moved < 50f) step = Mathf.Max(step, moved);
            turn = Mathf.Max(turn, Quaternion.Angle(lastTurn, turned));
            bool closing = host && stage == Stage.Meeting && GameClock.Time - stageAt > LeapSettles + Closing - 3f;
            if (closely > 0 || closing)
            {
                if (closely > 0) closely--;
                var body = raft.Body;
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MEET FRAME {0} t={1:0.0000} moved={2:0.0000} at={3:0.000},{4:0.000},{5:0.000} body={6:0.000},{7:0.000},{8:0.000} kinematic={9} going={10:0.00} remote={11} frame={12} interp={13}",
                    host ? "host" : "joiner", now, moved, at.x, at.y, at.z, body.position.x, body.position.y, body.position.z, body.isKinematic ? 1 : 0, going.magnitude, raft.remote ? 1 : 0, GameClock.Frame, body.interpolation));
            }
        }
        if (raft.remote != wasRemote || float.IsNaN(lastWhen))
        {
            if (!float.IsNaN(lastWhen)) closely = Closely;
            wasRemote = raft.remote;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MEET {0} world={1:0.000} runs {2} now, at ({3:0.00}, {4:0.00})", host ? "host" : "joiner", GameClock.World, raft.remote ? "elsewhere" : "here", at.x, at.z));
        }
        trail.Enqueue((now, at));
        lastAt = at;
        lastTurn = turned;
        lastWhen = now;
        if (!joinerSet && !host || host && stage < Stage.Waiting) return;
        if (double.IsNaN(nextLog)) nextLog = System.Math.Ceiling(GameClock.World / Every) * Every;
        if (GameClock.World < nextLog) return;
        if (GameClock.World > nextLog + 5.0) nextLog = System.Math.Ceiling(GameClock.World / Every) * Every;
        var sea = SeaInScene.Handed.InScene;
        float water = sea != null ? sea.HeightAt(at) : 0f;
        var e = turned.eulerAngles;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MEET {0} world={1:0.00} at={2:0.000},{3:0.000},{4:0.000} turn={5:0.00},{6:0.00},{7:0.00} water={8:0.000} runs={9} step={10:0.0000} spin={11:0.000} aboard={12} stage={13}",
            host ? "host" : "joiner", nextLog, at.x, at.y, at.z, e.x, e.y, e.z, water, raft.remote ? "there" : "here", step, turn, s.Aboard && s.boat == raft ? 1 : 0, stage));
        nextLog += Every;
        step = turn = 0f;
    }
}
