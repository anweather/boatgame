using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// A boat handed between machines keeps her leaks and her lashed tiller (B517; tools/make/net.mjs <folder> 120 local handover), on both copies (-net-test-handover): the host lays the raft, the joiner aboard, Out off the village's dock heading Course, so the joiner's machine runs her; the joiner holes her and lashes her tiller; the host swims to Near metres off her and its machine takes her for HoldFor seconds; it goes back to the dock and the joiner's machine takes her again; the joiner leaves and she sleeps where she lies; the host swims back and wakes her. Each machine logs NET HANDOVER lines a second: who runs her, her leak, her peg and her heading.
public class NetHandoverTest : NetRun
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-handover", go => go.AddComponent<NetHandoverTest>());

    public const float LayFrom = 14f, Out = 3200f, Course = 200f, Holed = 2f, PeggedFor = 5f, Near = 300f, HoldFor = 15f, RetakenFor = 10f, SwimsBackAfter = 5f, Every = 1f, DeepUnder = -5f, SailSet = 0.6f;

    enum Stage { Laying, Waiting, Near, Back, Left, Again }

    Stage stage;
    bool joinerSet, joinerLost, joinerLeft;
    float peggedSince = -1f, hereSince = -1f, retakenSince = -1f, leftAt, nextLog;

    static float Heading(Boat b) => PegPlan.Heading(b.transform.forward);

    void Update()
    {
        using var cost = Cost.Of("NetHandoverTest.Update");
        var s = Sailor.Mine;
        if (!InSession || s == null || Village.Instance == null) return;
        var raft = Raft();
        if (raft == null) return;
        if (Net.IsServer) Host(s, raft);
        else Joiner(raft);
        if (GameClock.Time >= nextLog && raft.TryGetComponent(out NetBoat shared) && shared.IsSpawned)
        {
            nextLog = GameClock.Time + Every;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDOVER {0} world={1:0.0} runs={2} holed={3:0.00} pegged={4} peg={5:0.0} heading={6:0.0} owner={7}",
                Copy, GameClock.World, raft.remote ? "there" : "here", raft.Bilge != null ? raft.Bilge.holed : -1f, raft.Helm.Pegged ? 1 : 0, raft.Helm.PegHeading, Heading(raft), shared.OwnerClientId));
        }
    }

    void Host(Sailor s, Boat raft)
    {
        switch (stage)
        {
            case Stage.Laying:
                LayTheRaft(s, raft);
                return;
            case Stage.Waiting:
                if (!raft.Helm.Pegged || !raft.remote)
                {
                    peggedSince = -1f;
                    return;
                }
                if (peggedSince < 0f) peggedSince = GameClock.Time;
                if (GameClock.Time - peggedSince < PeggedFor) return;
                stage = Stage.Near;
                var p = raft.transform.position;
                var swim = p - raft.transform.right * Near;
                swim.y = SeaInScene.Handed.Level;
                s.Strand(swim, Course);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDOVER the host swims to {0:0} m off the raft at ({1:0}, {2:0})", Near, p.x, p.z));
                return;
            case Stage.Near:
                if (raft.remote)
                {
                    hereSince = -1f;
                    return;
                }
                if (hereSince < 0f)
                {
                    hereSince = GameClock.Time;
                    Debug.Log("NET HANDOVER the host's machine runs the raft now");
                }
                if (GameClock.Time - hereSince < HoldFor) return;
                stage = Stage.Back;
                s.Strand(Village.Instance.DockHead + Vector3.up * 0.2f, 0f);
                Debug.Log("NET HANDOVER the host goes back to the village's dock");
                return;
            case Stage.Back:
                if (Net.ConnectedClientsIds.Count >= 2) return;
                stage = Stage.Left;
                leftAt = GameClock.Time;
                Debug.Log("NET HANDOVER the joiner has left");
                return;
            case Stage.Left:
                if (GameClock.Time - leftAt < SwimsBackAfter) return;
                stage = Stage.Again;
                var q = raft.transform.position;
                var back = q - raft.transform.right * Near;
                back.y = SeaInScene.Handed.Level;
                s.Strand(back, Course);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDOVER the host swims back to {0:0} m off the raft, asleep at ({1:0}, {2:0})", Near, q.x, q.z));
                return;
        }
    }

    void LayTheRaft(Sailor s, Boat raft)
    {
        if (Net.ConnectedClientsIds.Count < 2 || GameClock.Time < LayFrom) return;
        stage = Stage.Waiting;
        s.Strand(Village.Instance.DockHead + Vector3.up * 0.2f, 0f);
        if (!RunPlaces.OpenWater(Out, DeepUnder, 2500f, out var at, out _))
        {
            Debug.Log("NET HANDOVER FAIL no open water found to lay the raft in");
            return;
        }
        at = RunBoats.LayFloating(raft, at, Quaternion.Euler(0f, Course, 0f));
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDOVER the host lays the raft at ({0:0}, {1:0}) heading {2:0}, and stands on the village's dock", at.x, at.z, Course));
    }

    void Joiner(Boat raft)
    {
        if (joinerLeft) return;
        if (raft.remote)
        {
            if (joinerSet) joinerLost = true;
            return;
        }
        if (!joinerSet)
        {
            if (Mathf.Abs(Mathf.DeltaAngle(Heading(raft), Course)) > 5f) return;
            joinerSet = true;
            raft.Bilge.holed = Holed;
            raft.Sail.set = SailSet;
            raft.Helm.Peg(true);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDOVER the joiner's machine runs the raft: it holes her ({0:0.00}), sets her sail and lashes her tiller at {1:0.0} deg", Holed, raft.Helm.PegHeading));
            return;
        }
        if (!joinerLost) return;
        if (retakenSince < 0f)
        {
            retakenSince = GameClock.Time;
            Debug.Log("NET HANDOVER the joiner's machine runs the raft again");
        }
        if (GameClock.Time - retakenSince < RetakenFor) return;
        joinerLeft = true;
        Debug.Log("NET HANDOVER the joiner leaves the session");
        Net.Shutdown();
        enabled = false;
    }
}
