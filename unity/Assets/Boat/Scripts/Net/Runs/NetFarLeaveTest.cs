using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A friend who quits far from the host leaves their boat behind (#1384; tools/make/net.mjs <folder> 120 local farleave), on both copies (-net-test-far-leave): the host stands on the village's dock and lays the raft, the joiner aboard, Out off it in open water, so the joiner's machine runs her; the joiner holds her there HoldFor seconds and leaves the session. The host then counts its boats and the raft's place, saves, reads the save back and logs NET FARLEAVE lines.
public class NetFarLeaveTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-far-leave", go => go.AddComponent<NetFarLeaveTest>());
    }

    public const float LayFrom = 14f, Out = 3200f, RunsHereFrom = 2600f, HoldFor = 10f, LooksAfter = 3f, ReadsAfter = 3f, DeepUnder = -5f;

    bool laid, joinerLeft, looked, read;
    float runHereSince = -1f, leftAt, savedAt, nextSeen;
    int boatsBefore = -1;
    ulong runBy;
    Vector3 lastSeen;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static bool Spawned(Boat b) => b != null && b.TryGetComponent(out NetBoat shared) && shared.IsSpawned;

    static int SpawnedBoats()
    {
        int n = 0;
        foreach (var b in Every<Boat>.All)
            if (Spawned(b)) n++;
        return n;
    }

    static float FromDock(Vector3 p)
    {
        var home = Village.Instance.DockHead;
        return new Vector2(p.x - home.x, p.z - home.z).magnitude;
    }

    static bool OpenWater(out Vector3 at, out Vector3 way)
    {
        var home = Village.Instance.DockHead;
        var plan = IslandPlan.Home(Village.Instance.seed);
        var plans = new List<IslandPlan>();
        float start = Mathf.Atan2(plan.villageWay.y, plan.villageWay.x);
        for (int i = 0; i < 24; i++)
        {
            float a = start + i * Mathf.PI / 12f;
            way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            at = home + way * Out;
            var xz = new Vector2(at.x, at.z);
            plans.Clear();
            IslandPlan.Near(Village.Instance.seed, xz, 2000f, plans);
            bool deep = true;
            foreach (var p in plans)
                if (p.Shape(xz, out _, out _, out _) > DeepUnder) deep = false;
            if (deep) return true;
        }
        at = way = Vector3.zero;
        return false;
    }

    void Update()
    {
        using var cost = Cost.Of("NetFarLeaveTest.Update");
        var s = Sailor.Mine;
        if (Net == null || s == null || Village.Instance == null) return;
        if (Net.IsServer) Host(s);
        else if (Net.IsListening) Joiner();
    }

    void Host(Sailor s)
    {
        if (!Net.IsListening) return;
        var raft = Raft();
        if (!laid)
        {
            if (raft == null || Net.ConnectedClientsIds.Count < 2 || GameClock.Time < LayFrom) return;
            laid = true;
            s.Strand(Village.Instance.DockHead + Vector3.up * 0.2f, 0f);
            if (!OpenWater(out var at, out var way))
            {
                Debug.Log("NET FARLEAVE no open water found to lay the raft in");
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
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FARLEAVE the host lays the raft at ({0:0}, {1:0}), {2:0} m from the village's dock, and stands on the dock", at.x, at.z, FromDock(at)));
            return;
        }
        if (!joinerLeft)
        {
            if (Net.ConnectedClientsIds.Count >= 2)
            {
                if (GameClock.Time < nextSeen || !Spawned(raft)) return;
                nextSeen = GameClock.Time + 1f;
                boatsBefore = SpawnedBoats();
                lastSeen = raft.transform.position;
                runBy = raft.GetComponent<NetBoat>().OwnerClientId;
                return;
            }
            joinerLeft = true;
            leftAt = GameClock.Time;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FARLEAVE the joiner has left; just before, the host had {0} boats and the raft at ({1:0}, {2:0}), {3:0} m from the village's dock, run by player {4}", boatsBefore, lastSeen.x, lastSeen.z, FromDock(lastSeen), runBy));
            return;
        }
        if (!looked && GameClock.Time - leftAt >= LooksAfter)
        {
            looked = true;
            bool there = Spawned(raft);
            var p = there ? raft.transform.position : Vector3.zero;
            float moved = there ? new Vector2(p.x - lastSeen.x, p.z - lastSeen.z).magnitude : -1f;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FARLEAVE AFTER boats before={0} after={1} raft={2} moved={3:0.0} m ranBy={4} runBy={5} at ({6:0}, {7:0})",
                boatsBefore, SpawnedBoats(), there ? "there" : "gone", moved, runBy, there ? raft.GetComponent<NetBoat>().OwnerClientId.ToString(CultureInfo.InvariantCulture) : "none", p.x, p.z));
            var menu = FindFirstObjectByType<PauseMenu>();
            if (menu != null) menu.SaveNow();
            else Debug.Log("NET FARLEAVE no menu to save by");
            savedAt = GameClock.Time;
            return;
        }
        if (looked && !read && GameClock.Time - savedAt >= ReadsAfter)
        {
            read = true;
            var save = SaveGame.Read(PauseMenu.Store, PauseMenu.SaveName, PauseMenu.Format, out string said);
            if (save == null)
            {
                Debug.Log("NET FARLEAVE SAVE read=no said=" + said);
                return;
            }
            float moved = save.raftThere ? new Vector2(save.raftAt.x - lastSeen.x, save.raftAt.z - lastSeen.z).magnitude : -1f;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FARLEAVE SAVE read=yes raftThere={0} moved={1:0.0} m at ({2:0}, {3:0})", save.raftThere ? 1 : 0, moved, save.raftAt.x, save.raftAt.z));
        }
    }

    void Joiner()
    {
        var raft = Raft();
        if (raft == null || raft.remote || FromDock(raft.transform.position) < RunsHereFrom)
        {
            runHereSince = -1f;
            return;
        }
        if (runHereSince < 0f)
        {
            runHereSince = GameClock.Time;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FARLEAVE the joiner's machine runs the raft {0:0} m from the village's dock", FromDock(raft.transform.position)));
        }
        if (GameClock.Time - runHereSince < HoldFor) return;
        var p = raft.transform.position;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET FARLEAVE the joiner leaves the session, the raft it runs at ({0:0}, {1:0}), {2:0} m from the village's dock", p.x, p.z, FromDock(p)));
        Net.Shutdown();
        enabled = false;
    }
}
