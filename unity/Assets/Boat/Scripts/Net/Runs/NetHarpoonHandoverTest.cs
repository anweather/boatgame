using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// The ship's harpoon gun handed between machines (B519; tools/make/net.mjs <folder> 200 local harpoonhand), on both copies (-net-test-harpoon-handover): the host lays the ship Out off the village's dock with the raft Ahead of her bow, both players aboard, and fires the gun into the raft. Then it hands her over three times: it goes to the village's dock (the joiner's machine runs her, her line still holding the raft), boards her again (the host's does); goes ashore again and the joiner stows the raft, so when the host boards her the line it held is gone; and the host winds the empty gun WindsFor seconds before going ashore a last time, so the joiner's machine must wind only the rest. NET HARPOONHAND lines say each.
public class NetHarpoonHandoverTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-harpoon-handover", go => go.AddComponent<NetHarpoonHandoverTest>());

    public const float LaysAt = 14f, Out = 3200f, Ahead = 18f, FiresAfter = 6f, SettlesFor = 12f, WindsFor = 6f, DeepUnder = -5f, Every = 2f;

    enum Step { Laying, Firing, Holding, AwayA, BackB, AwayC, BackC, Winding, AwayD, Done }

    Step step;
    float since, nextSay;
    int joinerRuns;
    bool joinerBoarded, joinerWinding, joinerLoadedSaid;
    float joinerTookAt, joinerWoundAtTaking;

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static Boat RaftEvenStowed()
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.IsTheRaft) return b;
        return null;
    }

    static string Held(BoatHarpoon g) => g.Gun.Now != HarpoonGun.State.Holding ? "none" : g.Gun.HeldFast ? "fast" : g.Gun.Held != null ? "boat" : "none";

    void Say(string who, string when, Boat ship)
    {
        var g = ship.Harpoon;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HARPOONHAND {0} {1}: runs={2} gun={3} held={4} out={5:0.0} wound={6:0.0}",
            who, when, ship.remote ? "there" : "here", ship.remote ? g.Now : g.Gun.Now, ship.remote ? "-" : Held(g), ship.remote ? 0f : g.Gun.Out, ship.remote ? 0f : g.Gun.Wound));
    }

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

    static void Lay(Boat b, Vector3 at, Quaternion turn)
    {
        b.Body.isKinematic = false;
        at = b.Afloat.Floating(SeaInScene.Handed, at);
        b.Body.linearVelocity = b.Body.angularVelocity = Vector3.zero;
        b.Sail.set = 0f;
        b.Body.position = at;
        b.Body.rotation = turn;
        b.transform.SetPositionAndRotation(at, turn);
        if (b.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
    }

    static Vector3 Aboard(Boat ship, float side) => ship.transform.TransformPoint(BoatHarpoon.Swivel + new Vector3(side, 0f, -2.5f));

    void Update()
    {
        using var cost = Cost.Of("NetHarpoonHandoverTest.Update");
        var berth = OwnRafts.Instance;
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || berth == null || berth.ship == null || s == null || Village.Instance == null) return;
        var ship = berth.ship;
        if (Net.IsServer) Host(s, ship, berth);
        else Joiner(s, ship);
    }

    void Host(Sailor s, Boat ship, OwnRafts berth)
    {
        float t = GameClock.Time;
        var raft = Raft();
        switch (step)
        {
            case Step.Laying:
                if (t < LaysAt || Net.ConnectedClientsIds.Count < 2 || raft == null) return;
                berth.LayShip();
                ship.Afloat.MakeFast(null, 0f);
                ship.Afloat.Stir();
                if (!OpenWater(out var at))
                {
                    Debug.Log("NET HARPOONHAND FAIL no open water found to lay the ship in");
                    step = Step.Done;
                    return;
                }
                var turn = Quaternion.LookRotation(Vector3.forward);
                Lay(ship, at, turn);
                Lay(raft, ship.transform.TransformPoint(BoatHarpoon.Swivel + Vector3.forward * Ahead), turn);
                s.Board(ship, Aboard(ship, 1.2f));
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HARPOONHAND the host lays the ship at ({0:0}, {1:0}) with the raft {2:0} m ahead of her gun, and boards her", at.x, at.z, Ahead));
                Next(Step.Firing);
                return;
            case Step.Firing:
                if (t - since < FiresAfter || raft == null || raft.remote || !raft.TryGetComponent(out Collider hull)) return;
                var gun = ship.transform.TransformPoint(BoatHarpoon.Swivel);
                var aimAt = hull.bounds.center;
                float flies = (aimAt - gun).magnitude / HarpoonGun.Speed;
                aimAt.y += 0.5f * Throwing.Gravity * flies * flies;
                ship.Harpoon.Aim(aimAt - gun);
                ship.Harpoon.Trigger();
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HARPOONHAND the host fires at the raft, aim {0:0} deg {1:0} up", ship.Harpoon.Yaw, ship.Harpoon.Pitch));
                Next(Step.Holding);
                return;
            case Step.Holding:
                if (t - since < 3f) return;
                Say("host", "fired", ship);
                if (ship.Harpoon.Gun.Now != HarpoonGun.State.Holding || Held(ship.Harpoon) != "boat")
                {
                    Debug.Log("NET HARPOONHAND FAIL the harpoon does not hold the raft");
                    step = Step.Done;
                    return;
                }
                Ashore(s);
                Next(Step.AwayA);
                return;
            case Step.AwayA:
                if (t - since < SettlesFor) return;
                Say("host", "A", ship);
                s.Board(ship, Aboard(ship, 1.2f));
                Debug.Log("NET HARPOONHAND the host boards the ship again");
                Next(Step.BackB);
                return;
            case Step.BackB:
                if (t - since < SettlesFor) return;
                Say("host", "B", ship);
                Ashore(s);
                Next(Step.AwayC);
                return;
            case Step.AwayC:
                var stowed = RaftEvenStowed();
                if (t - since < SettlesFor || stowed == null || !stowed.Stowed) return;
                s.Board(ship, Aboard(ship, 1.2f));
                Debug.Log("NET HARPOONHAND the host boards the ship again, the raft stowed");
                Next(Step.BackC);
                return;
            case Step.BackC:
                if (t - since < SettlesFor) return;
                Say("host", "C", ship);
                Next(Step.Winding);
                return;
            case Step.Winding:
                if (ship.remote) return;
                ship.Harpoon.Wind(GameClock.Step);
                if (t - since < WindsFor) return;
                Say("host", "wound", ship);
                Ashore(s);
                Next(Step.AwayD);
                return;
            case Step.AwayD:
                if (t - since < SettlesFor) return;
                Say("host", "D", ship);
                Next(Step.Done);
                return;
        }
    }

    void Next(Step to)
    {
        step = to;
        since = GameClock.Time;
    }

    static void Ashore(Sailor s)
    {
        s.Strand(Village.Instance.DockHead + Vector3.up * 0.2f, 0f);
        Debug.Log("NET HARPOONHAND the host goes to the village's dock, so the joiner's machine runs the ship");
    }

    void Joiner(Sailor s, Boat ship)
    {
        if (!joinerBoarded)
        {
            if (ship.Stowed || (ship.transform.position - Village.Instance.DockHead).magnitude < Out * 0.8f) return;
            joinerBoarded = true;
            s.Board(ship, Aboard(ship, -1.2f));
            Debug.Log("NET HARPOONHAND the joiner boards the ship");
            return;
        }
        bool runs = !ship.remote;
        if (runs && joinerTookAt == 0f)
        {
            joinerRuns++;
            joinerTookAt = GameClock.Time;
            joinerWoundAtTaking = ship.Harpoon.Gun.Wound;
            Say("joiner", "took her " + joinerRuns, ship);
            if (joinerRuns == 2 && RaftEvenStowed() is { } raft && !raft.remote)
            {
                raft.Stow(true);
                Debug.Log("NET HARPOONHAND the joiner stows the raft");
            }
            joinerWinding = joinerRuns == 3;
        }
        if (!runs)
        {
            joinerTookAt = 0f;
            joinerWinding = false;
            return;
        }
        if (joinerRuns == 1 && GameClock.Time >= nextSay)
        {
            nextSay = GameClock.Time + Every;
            Say("joiner", "holding", ship);
        }
        if (!joinerWinding || joinerLoadedSaid) return;
        ship.Harpoon.Wind(GameClock.Step);
        if (ship.Harpoon.Gun.Now != HarpoonGun.State.Loaded) return;
        joinerLoadedSaid = true;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HARPOONHAND joiner loaded {0:0.0} s after taking her, wound {1:0.0} s when it took her", GameClock.Time - joinerTookAt, joinerWoundAtTaking));
    }
}
