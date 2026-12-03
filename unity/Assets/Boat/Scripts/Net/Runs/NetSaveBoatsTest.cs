using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of a save that keeps every boat (B335; tools/make/net.mjs <folder> 90 local boats), on both copies (-net-test-save-boats; it adds itself once the scene is loaded). Once the joiner is in, the host lays the canoe 500 m off the village's dock and boards her, the joiner boards her when it sees her laid; the host lays the ship at her pier and the first own raft beside the dock with the woven sail fitted, her mast broken and her anchor down, and puts a loose thing aboard the canoe and another aboard the ship. Then it saves, moves the canoe 200 m, puts the own raft's sail, mast and anchor back as at the start, jumps to the open sea, and loads. Each copy logs NET BOATS lines before the save and after the load: the canoe's place, who is aboard her, the own raft's cloth, mast and anchor, and the loose things aboard each boat.
public class NetSaveBoatsTest : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float CanoeOut = 500f;

    int step;
    float stepAt;
    bool boarded;
    Vector3 savedAt;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AddWhenAsked()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-save-boats") >= 0) new GameObject("Net save boats test").AddComponent<NetSaveBoatsTest>();
    }

    static Boat Canoe()
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.name == CanoeYard.CanoeName) return b;
        return null;
    }

    void Update()
    {
        using var cost = Cost.Of("NetSaveBoatsTest.Update");
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || s == null || OwnRafts.Instance == null) return;
        if (Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        var canoe = Canoe();
        if (!Net.IsServer)
        {
            if (canoe != null && !canoe.Stowed && s.boat != canoe && !boarded && GameClock.Time > 20f && (canoe.transform.position - Village.Instance.DockHead).magnitude > CanoeOut * 0.8f)
            {
                boarded = true;
                s.Board(canoe);
                Debug.Log("NET BOATS joiner boards the canoe");
            }
            if (GameClock.Time >= stepAt && step < 99)
            {
                stepAt = GameClock.Time + 2f;
                Debug.Log("NET BOATS joiner " + (s.boat == canoe && canoe != null ? "aboard the canoe" : s.boat != null ? "aboard the " + s.boat.name : "aboard nothing") + At(canoe));
            }
            return;
        }
        var cast = Castaway.Instance;
        if (cast == null || !cast.CanSkip || GameClock.Time < 14f || GameClock.Time < stepAt) return;
        var menu = FindFirstObjectByType<PauseMenu>();
        var own = OwnRafts.Instance.rafts.Length > 0 ? OwnRafts.Instance.rafts[0] : null;
        var ship = OwnRafts.Instance.ship;
        switch (step)
        {
            case 0:
                canoe = CanoeYard.Instance != null ? CanoeYard.Instance.LaunchNow() as Boat : null;
                if (canoe == null) { Next(2f, "found no canoe"); return; }
                var home = IslandPlan.Home(Village.Instance.seed);
                var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
                var at = Village.Instance.DockHead + way * CanoeOut;
                at = canoe.Afloat.Floating(theSea, new Vector3(at.x, theSea.Level, at.z));
                cast.Place(canoe.Root, at, Quaternion.LookRotation(way, Vector3.up));
                s.Board(canoe);
                OwnRafts.Instance.LayShip();
                if (own != null)
                {
                    OwnRafts.Instance.Lay(own, Village.Instance.DockHead + Vector3.Cross(Vector3.up, way) * 25f + way * 10f, Quaternion.LookRotation(way, Vector3.up));
                    own.Rig.Fit(SailCloth.Woven);
                    own.Sharing.ShowMast(true);
                    own.Anchor.Restore(own.transform.position + way * 4f + Vector3.down * 3f, 6f, true);
                }
                Next(6f, "lays the canoe 500 m out and boards her, lays the ship and the own raft with the woven sail, her mast broken and her anchor down");
                break;
            case 1:
                Aboard(canoe, 0);
                Aboard(ship, 1);
                Next(10f, "puts a loose thing aboard the canoe and another aboard the ship");
                break;
            case 2:
                Say("before the save", canoe, own, ship);
                savedAt = canoe != null ? canoe.Root.transform.position : Vector3.zero;
                menu.SaveNow();
                Next(4f, "saves");
                break;
            case 3:
                if (canoe != null) cast.Place(canoe.Root, canoe.Root.transform.position + canoe.transform.right * 200f, canoe.Root.transform.rotation);
                if (own != null) { own.Rig.Fit(SailCloth.Own); own.Sharing.ShowMast(false); own.Anchor.Stow(); }
                cast.SkipToSea();
                Next(8f, "moves the canoe 200 m, takes the own raft's sail, mast and anchor back and jumps to the open sea");
                break;
            case 4:
                menu.LoadNow();
                Next(10f, "loads");
                break;
            case 5:
                Say("after the load", canoe, own, ship);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET BOATS the canoe {0:0.00} m from where she was saved", canoe != null ? Flat(canoe.Root.transform.position - savedAt) : -1f));
                Next(1f, "done");
                break;
        }
    }

    static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;

    static void Aboard(Boat b, int nth)
    {
        var things = LooseThings.Instance;
        if (b == null || things == null) return;
        int n = 0;
        foreach (var x in things.All)
        {
            if (x == null || !x.OneHanded || x.State != LooseState.Free) continue;
            if (n++ < nth) continue;
            things.PutAboard(x, b, new Vector3(0.3f, b.design.levels ? ShipPlan.MainDeck + 0.1f : 0.1f, 0.5f), Quaternion.identity);
            return;
        }
    }

    static int ThingsAboard(Boat b)
    {
        int n = 0;
        if (b == null || LooseThings.Instance == null) return 0;
        foreach (var x in LooseThings.Instance.All)
            if (x != null && x.State == LooseState.Aboard && x.On == b) n++;
        return n;
    }

    static string At(Boat canoe) => canoe != null ? string.Format(CultureInfo.InvariantCulture, " the canoe at ({0:0.0},{1:0.0})", canoe.Root.transform.position.x, canoe.Root.transform.position.z) : " no canoe";

    static void Say(string when, Boat canoe, Boat own, Boat ship)
    {
        int crew = 0;
        foreach (var o in NetSailor.All) if (o != null && !o.IsOwner && canoe != null && o.OnBoat == canoe && !o.InWater) crew++;
        var s = Sailor.Mine;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET BOATS {0}:{1}, the host {2}, the joiner {3}; the own raft {4}, her mast {5}, her anchor {6:0.0} m out; things aboard the canoe {7}, the ship {8}",
            when, At(canoe), s.boat == canoe && canoe != null ? "aboard her" : "not aboard her", crew > 0 ? "aboard her" : "not aboard her",
            own != null ? own.Rig.Cloth.ToString() : "none", own != null && own.Rig.MastBroken ? "broken" : "whole", own != null ? own.Anchor.Out : 0f, ThingsAboard(canoe), ThingsAboard(ship)));
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET BOATS host " + what);
    }
}
