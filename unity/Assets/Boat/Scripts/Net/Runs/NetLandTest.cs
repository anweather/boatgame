using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of things left on land (L17; tools/make/net.mjs <folder> 150 local land), on both copies (-net-test-land; it adds itself). Both aboard off the village. The host lays a woven sail, a lump of resin and the village's new mast on the beach by the dock and notes where they lie; it lays the raft 4 km from the first island flax grows on, the joiner goes ashore by a stand there, pulls a bundle and lets it go, then takes a woven sail the host lays by it and lets that go; each logs where it has both. The host lays the raft back off the village, notes the beach's three again, saves, loads and notes them again. NET LAND lines say each.
public class NetLandTest : MonoBehaviour
{
    const double Begin = 24.0;

    int step;
    Vector3 standAt, standWater;
    IslandPlan isle;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-land") < 0) return;
        var go = new GameObject("Net land test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetLandTest>();
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static string At(Vector3 p) => string.Format(CultureInfo.InvariantCulture, "{0:0.00},{1:0.00},{2:0.00}", p.x, p.y, p.z);

    void Update()
    {
        using var cost = Cost.Of("NetLandTest.Update");
        var s = Sailor.Mine;
        var things = LooseThings.Instance;
        var village = Village.Instance;
        if (Net == null || !Net.IsListening || s == null || things == null || village == null) return;
        bool host = Net.IsServer;
        if (host && Net.ConnectedClientsIds.Count < 2 && step == 0) return;
        if (isle == null)
        {
            isle = Flax.FirstIsland(village.seed);
            Flax.Landing(isle, out standAt, out standWater);
        }
        double t = GameClock.Now - Begin;
        if (t < 0) return;
        if (host) Host(t, s, things, village);
        else Joiner(t, s, things);
    }

    Vector3 Beach(Village village, float side)
    {
        var home = IslandPlan.Home(village.seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        var across = Vector3.Cross(Vector3.up, way);
        var at = new Vector3(home.dockFrom.x, 0f, home.dockFrom.y) - way * 6f + across * side;
        at.y = home.Height(new Vector2(at.x, at.z)) + 0.6f;
        return at;
    }

    void Host(double t, Sailor s, LooseThings things, Village village)
    {
        var raft = Raft();
        if (step == 0 && Islands.Instance != null && Islands.Instance.Ready)
        {
            var sail = things.MakeNew(LooseKind.WovenSail, Beach(village, 4f), Quaternion.Euler(0f, 30f, 0f));
            things.DropAt(sail, sail.transform.position, sail.transform.rotation, Vector3.zero);
            var resin = things.MakeNew(LooseKind.Resin, Beach(village, 6f), Quaternion.identity);
            things.DropAt(resin, resin.transform.position, resin.transform.rotation, Vector3.zero);
            if (CanoeYard.Instance != null) CanoeYard.Instance.Load(0, CanoeBuild.Lumps, double.NaN, GameClock.World);
            if (VillageMast.Instance != null) VillageMast.Instance.DropAt(Beach(village, 8f), Quaternion.Euler(0f, 90f, 90f));
            Debug.Log("NET LAND the host lays a woven sail, a lump of resin and the new mast on the village's beach");
            step = 1;
            return;
        }
        if (step == 1 && (t > 22.0 || t > 6.0 && AllStill()))
        {
            Note("laid", village);
            step = 2;
            return;
        }
        if (step == 2 && raft != null)
        {
            var home = IslandPlan.Home(village.seed);
            Lay(raft, village.DockHead + new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized * 6000f);
            Debug.Log("NET LAND the host lays the raft 6 km off the village's dock");
            step = 20;
            return;
        }
        if (step == 20 && t > 32.0)
        {
            var home = IslandPlan.Home(village.seed);
            Debug.Log("NET LAND 6 km off: the village's island " + (Islands.Instance != null && Islands.Instance.PlanAt(home.centre) != null ? "still built" : "dropped"));
            Note("6km", village);
            step = 21;
            return;
        }
        if (step == 21 && t > 34.0 && raft != null)
        {
            var away = new Vector3(standAt.x - isle.centre.x, 0f, standAt.z - isle.centre.y).normalized;
            var to = standAt + away * 4000f;
            Lay(raft, to);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LAND the host lays the raft 4 km from the flax stand at {0}, {1:0} m from the village's dock", At(standAt), (to - village.DockHead).magnitude));
            step = 3;
            return;
        }
        if (step == 3 && t > 50.0)
        {
            foreach (var other in Crews.Shared)
            {
                if (!Crews.Alive(other) || other.IsOwner) continue;
                var at = other.Feet + Vector3.up * 0.4f;
                var sail = things.MakeNew(LooseKind.WovenSail, at, Quaternion.identity);
                things.DropAt(sail, at, Quaternion.identity, Vector3.zero);
                Debug.Log("NET LAND the host lays a woven sail at the joiner's feet " + At(at));
            }
            step = 4;
            return;
        }
        if (step == 4 && t > 66.0)
        {
            NoteFar(things, false);
            step = 5;
            return;
        }
        if (step == 5 && t > 68.0 && raft != null)
        {
            var home = IslandPlan.Home(village.seed);
            Lay(raft, village.DockHead + new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized * 250f);
            Debug.Log("NET LAND the host lays the raft back 250 m off the village's dock");
            step = 6;
            return;
        }
        if (step == 6 && t > 78.0 && Islands.Instance != null && Islands.Instance.Ready)
        {
            stepAt = t;
            step = 7;
            return;
        }
        if (step == 7 && t > stepAt + 8.0)
        {
            Note("back", village);
            FindFirstObjectByType<PauseMenu>().SaveNow();
            step = 8;
            return;
        }
        if (step == 8 && t > stepAt + 10.0)
        {
            FindFirstObjectByType<PauseMenu>().LoadNow();
            step = 9;
            return;
        }
        if (step == 9 && t > stepAt + 24.0)
        {
            Note("loaded", village);
            step = 10;
        }
    }

    double stepAt;
    bool pulled, sailTaken;

    void Joiner(double t, Sailor s, LooseThings things)
    {
        if (step == 0 && t > 38.0)
        {
            var to = new Vector3(standAt.x - standWater.x, 0f, standAt.z - standWater.z).normalized;
            var at = standAt - to * 1.2f;
            at.y = isle.Height(new Vector2(at.x, at.z));
            s.Strand(at, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg);
            Debug.Log("NET LAND the joiner goes ashore by the flax stand at " + At(standAt));
            step = 1;
            return;
        }
        if (step == 1 && t > 42.0 && FlaxStand.All.Count > 0)
        {
            FlaxStand near = null;
            foreach (var st in FlaxStand.All) if (near == null || (st.transform.position - standAt).sqrMagnitude < (near.transform.position - standAt).sqrMagnitude) near = st;
            s.TestLook(() => near.Look);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LAND the joiner reaches for the stand, {0} left", near.Left));
            step = 2;
            return;
        }
        if (step == 2 && t > 43.5)
        {
            s.TestClose(true);
            step = 3;
            return;
        }
        if (step == 3 && t > 46.0)
        {
            pulled = things.InHand(0) != null;
            Debug.Log("NET LAND the joiner " + (pulled ? "pulled a bundle" : "pulled nothing"));
            s.TestLook(() => s.transform.position + s.transform.forward * 1.2f);
            step = 4;
            return;
        }
        if (step == 4 && t > 47.0)
        {
            s.TestClose(false);
            step = 5;
            return;
        }
        if (step == 5 && t > 53.0)
        {
            Loose sail = null;
            foreach (var x in things.All)
                if (x != null && x.IsSail && x.State == LooseState.Free && (x.transform.position - s.transform.position).sqrMagnitude < 25f) sail = x;
            Debug.Log("NET LAND the joiner " + (sail != null ? "sees the woven sail at " + At(sail.transform.position) : "sees no sail by it"));
            if (sail != null) s.TestLook(() => sail.transform.position);
            step = 6;
            return;
        }
        if (step == 6 && t > 54.5)
        {
            s.TestClose(true);
            step = 7;
            return;
        }
        if (step == 7 && t > 57.0)
        {
            sailTaken = things.InHand(0) != null && things.InHand(0).IsSail;
            Debug.Log("NET LAND the joiner " + (sailTaken ? "holds the sail" : "holds no sail"));
            s.TestLook(() => s.transform.position + s.transform.forward * 1.5f);
            step = 8;
            return;
        }
        if (step == 8 && t > 58.0)
        {
            s.TestClose(false);
            s.TestLook(() => null);
            step = 9;
            return;
        }
        if (step == 9 && t > 66.0)
        {
            NoteFar(things, true);
            step = 10;
        }
    }

    void NoteFar(LooseThings things, bool joiner)
    {
        foreach (var x in things.All)
        {
            if (x == null || !(x.IsSail || x.Kind == LooseKind.Flax) || x.State != LooseState.Free) continue;
            if ((x.transform.position - standAt).sqrMagnitude > 400f * 400f) continue;
            var p = x.transform.position;
            float ground = isle.Height(new Vector2(p.x, p.z));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LAND far {0} {1} {2} at {3} ground {4:0.00} kinematic {5}", joiner ? "joiner" : "host", x.Id, x.Kind, At(p), ground, x.Body != null && x.Body.isKinematic));
        }
    }

    static void Note(string when, Village village)
    {
        var things = LooseThings.Instance;
        var home = IslandPlan.Home(village.seed);
        foreach (var x in things.All)
        {
            if (x == null || !(x.Kind == LooseKind.WovenSail || x.IsResin) || x.State != LooseState.Free) continue;
            var p = x.transform.position;
            if ((new Vector2(p.x, p.z) - home.dockFrom).magnitude > 60f) continue;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LAND {0} {1} at {2} ground {3:0.00}", when, x.Kind, At(p), home.Height(new Vector2(p.x, p.z))));
        }
        var mast = VillageMast.Instance;
        if (mast != null)
        {
            var p = mast.transform.position;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LAND {0} Mast at {1} ground {2:0.00}", when, At(p), home.Height(new Vector2(p.x, p.z))));
        }
    }

    static bool AllStill()
    {
        foreach (var x in LooseThings.Instance.All)
            if (x != null && (x.Kind == LooseKind.WovenSail || x.IsResin) && x.State == LooseState.Free && !x.Body.isKinematic) return false;
        return true;
    }

    static void Lay(Boat raft, Vector3 at)
    {
        at.y = 0.2f;
        var turn = raft.transform.rotation;
        raft.Afloat.MakeFast(null, 0f);
        raft.Anchor.Stow();
        raft.Sail.set = 0f;
        raft.Body.position = at;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(at, turn);
        raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        raft.Afloat.LayOnSeaAgain();
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
    }
}
