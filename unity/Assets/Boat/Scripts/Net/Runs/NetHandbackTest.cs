using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// One standing run that catches whatever a handover forgets (B520, #1407; tools/make/net.mjs <folder> 200 local handback), on both copies (-net-test-handback): the host casts the ship off Out from the village's dock heading Course, holes her, lashes the raft alongside, burns a sail, loads twelve flax bundles, lashes her tiller, lights a fire at her waterline and harpoons the first own raft laid ahead. It then hands her over four times: to the joiner (the host goes to the dock), back (it boards her), to the joiner again, and after the joiner quits, to the host as it swims back and wakes her. Every machine logs her fingerprint from her live parts each second (NET HANDBACK rows); reports.handback compares the last before each handover with the new runner's. With -net-test-handback-forget <piece> (peg, leaks, sails, gun) the machine that takes her drops that piece of her record, so the run must fail.
public class NetHandbackTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-handback", go => go.AddComponent<NetHandbackTest>());

    public const int RopesShown = 2;
    public const float LaysAt = 14f, Out = 3200f, Course = 200f, Holed = 1.5f, SailBurnt = 0.3f, Ahead = 18f, Near = 300f, SettlesFor = 8f, HeldFor = 15f, JoinerQuitsAfter = 12f, SwimsBackAfter = 5f, DeepUnder = -5f, Every = 1f;
    public const int Bundles = 12;

    enum Step { Laying, Harming, Firing, Settling, ToJoiner, ToHost, ToJoinerAgain, JoinerLeft, Woken, Done }

    Step step;
    float since, nextRow;
    bool joinerBoarded, joinerLeft;
    int joinerSpells;
    float joinerSpellFrom = -1f;

    NetworkManager Net => NetworkManager.Singleton;

    void Start()
    {
        var args = CommandLine.Given;
        int i = System.Array.IndexOf(args, "-net-test-handback-forget");
        if (i < 0 || i + 1 >= args.Length) return;
        if (System.Enum.TryParse(args[i + 1], true, out BoatKeepings.Pieces forget))
        {
            NetBoat.ForgetOnTakeOver = forget;
            Debug.Log("NET HANDBACK the machine that takes her over forgets her " + forget);
        }
    }

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.IsTheRaft) return b;
        return null;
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

    internal static void Lay(Boat b, Vector3 at, Quaternion turn)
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

    static Vector3 Aboard(Boat ship, float side) => ship.transform.TransformPoint(ShipPlan.Helm + new Vector3(side, 0f, 2f));

    static string Held(BoatHarpoon g) => g.Gun.Now != HarpoonGun.State.Holding ? "none" : g.Gun.HeldFast ? "fast" : g.Gun.Held != null ? "boat" : "none";

    void Row(Boat ship, Boat raft)
    {
        string who = Net.IsServer ? "host" : "joiner";
        if (ship.remote)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDBACK {0} world={1:0.0} runs=there", who, GameClock.World));
            return;
        }
        float sails = 0f;
        int parted = 0;
        var sailsOf = ship.Step?.Sails;
        if (sailsOf != null)
            for (int m = 0; m < sailsOf.Length; m++)
            {
                sails += sailsOf[m].Burnt;
                if (sailsOf[m].SheetParted) parted |= 1 << m;
            }
        bool roped = raft != null && BoatRope.RopedTo(raft) == ship, lashed = raft != null && raft.LashedTo == ship || roped;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HANDBACK {0} world={1:0.0} runs=here holed={2:0.000} fought={3:0.000} burnt={4:0.000} pegged={5} peg={6:0.0} sails={7:0.000} parted={8} lashed={9} beams={10} riding={11} gun={12} held={13} cargo={14} water={15:0}",
            who, GameClock.World, ship.Bilge.holed, ship.Bilge.fought, ship.Bilge.burnt, ship.Helm.Pegged ? 1 : 0, ship.Helm.PegHeading, sails, parted, lashed ? 1 : 0, roped ? RopesShown : lashed ? ship.Lashing.BeamsTo(raft) : 0, roped || lashed && raft.Lashing.OnRootsBody ? 1 : 0,
            ship.Harpoon.Gun.Now, Held(ship.Harpoon), ship.Cargo.Count, ship.Bilge.Water));
    }

    void Update()
    {
        using var cost = Cost.Of("NetHandbackTest.Update");
        var berth = OwnRafts.Instance;
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || berth == null || berth.ship == null || s == null || Village.Instance == null) return;
        var ship = berth.ship;
        var raft = Raft();
        if (Net.IsServer) Host(s, ship, raft, berth);
        else Joiner(s, ship);
        if (step >= Step.Settling || !Net.IsServer && joinerBoarded)
        {
            if (GameClock.Time < nextRow || ship.Stowed) return;
            nextRow = GameClock.Time + Every;
            Row(ship, raft);
        }
    }

    void Next(Step to, string said = null)
    {
        step = to;
        since = GameClock.Time;
        if (said != null) Debug.Log("NET HANDBACK " + said);
    }

    void Host(Sailor s, Boat ship, Boat raft, OwnRafts berth)
    {
        float t = GameClock.Time, held = t - since;
        var own = berth.rafts.Length > 0 ? berth.rafts[0] : null;
        switch (step)
        {
            case Step.Laying:
                if (t < LaysAt || Net.ConnectedClientsIds.Count < 2 || raft == null || own == null) return;
                berth.LayShip();
                ship.Afloat.MakeFast(null, 0f);
                ship.Afloat.Stir();
                if (!OpenWater(out var at))
                {
                    Next(Step.Done, "FAIL no open water found to lay the ship in");
                    return;
                }
                var turn = Quaternion.Euler(0f, Course, 0f);
                Lay(ship, at, turn);
                Lay(raft, ship.transform.position + ship.transform.right * (ship.design.beam * 0.5f + raft.design.beam * 0.5f + 0.3f), turn);
                berth.Lay(own, ship.transform.TransformPoint(BoatHarpoon.Swivel + Vector3.forward * Ahead), turn);
                s.Board(ship, Aboard(ship, -1f));
                Next(Step.Harming, string.Format(CultureInfo.InvariantCulture, "the host lays the ship at ({0:0}, {1:0}) heading {2:0}, the raft alongside and the own raft ahead, and boards her", at.x, at.z, Course));
                return;
            case Step.Harming:
                if (held < 2f) return;
                bool lashed = BoatLashing.Restore(ship, raft, LashPlan.MostBeams);
                ship.Bilge.holed = Holed;
                var sails = ship.Step?.Sails;
                if (sails != null && sails.Length > 0) sails[0].Burn(SailBurnt);
                ship.Helm.Peg(true);
                var things = LooseThings.Instance;
                if (things != null)
                    for (int k = 0; k < Bundles; k++)
                        things.MakeThing(LooseKind.Flax, 5000 + k, ship.transform.TransformPoint(new Vector3((k % 3 - 1) * 0.8f, 4f, -3f + (k / 3) * 0.8f)), ship.transform.rotation);
                var ps = PatchesShown.Instance;
                if (ps != null) ps.Deed(PatchesShown.DeedLight, ps.WaterlineAt(0f) + Vector3.up * 0.3f, 0.6f);
                Next(Step.Firing, string.Format(CultureInfo.InvariantCulture, "the host lashes the raft alongside ({0}), holes her ({1:0.0}), burns her first sail ({2:0.0}), lashes her tiller at {3:0}, loads {4} flax bundles and lights a fire at her waterline", lashed ? "lashed" : "NOT lashed", Holed, SailBurnt, ship.Helm.PegHeading, Bundles));
                return;
            case Step.Firing:
                if (held < 4f || own == null || own.remote || !own.TryGetComponent(out Collider hull)) return;
                var gun = ship.transform.TransformPoint(BoatHarpoon.Swivel);
                var aimAt = hull.bounds.center;
                float flies = (aimAt - gun).magnitude / HarpoonGun.Speed;
                aimAt.y += 0.5f * Throwing.Gravity * flies * flies;
                ship.Harpoon.Aim(aimAt - gun);
                ship.Harpoon.Trigger();
                Next(Step.Settling, "the host fires the harpoon at the own raft");
                return;
            case Step.Settling:
                if (held < SettlesFor) return;
                if (ship.Harpoon.Gun.Now != HarpoonGun.State.Holding) Debug.Log("NET HANDBACK FAIL the harpoon does not hold the own raft: " + ship.Harpoon.Gun.Now);
                Ashore(s);
                Next(Step.ToJoiner);
                return;
            case Step.ToJoiner:
                if (held < HeldFor) return;
                s.Board(ship, Aboard(ship, -1f));
                Next(Step.ToHost, "the host boards the ship again");
                return;
            case Step.ToHost:
                if (held < HeldFor) return;
                Ashore(s);
                Next(Step.ToJoinerAgain);
                return;
            case Step.ToJoinerAgain:
                if (Net.ConnectedClientsIds.Count >= 2) return;
                Next(Step.JoinerLeft, "the joiner has left");
                return;
            case Step.JoinerLeft:
                if (held < SwimsBackAfter) return;
                var p = ship.transform.position - ship.transform.right * Near;
                p.y = SeaInScene.Handed.Level;
                s.Strand(p, Course);
                Next(Step.Woken, string.Format(CultureInfo.InvariantCulture, "the host swims back to {0:0} m off the ship", Near));
                return;
            case Step.Woken:
                if (held < HeldFor) return;
                Next(Step.Done, "done");
                return;
        }
    }

    static void Ashore(Sailor s)
    {
        s.Strand(Village.Instance.DockHead + Vector3.up * 0.2f, 0f);
        Debug.Log("NET HANDBACK the host goes to the village's dock, so the joiner's machine runs the ship");
    }

    void Joiner(Sailor s, Boat ship)
    {
        if (joinerLeft) return;
        if (!joinerBoarded)
        {
            if (ship.Stowed || (ship.transform.position - Village.Instance.DockHead).magnitude < Out * 0.8f) return;
            joinerBoarded = true;
            s.Board(ship, Aboard(ship, 1f));
            Debug.Log("NET HANDBACK the joiner boards the ship");
            return;
        }
        if (ship.remote)
        {
            joinerSpellFrom = -1f;
            return;
        }
        if (joinerSpellFrom < 0f)
        {
            joinerSpellFrom = GameClock.Time;
            joinerSpells++;
            Debug.Log("NET HANDBACK the joiner's machine runs the ship, time " + joinerSpells);
        }
        if (joinerSpells < 2 || GameClock.Time - joinerSpellFrom < JoinerQuitsAfter) return;
        joinerLeft = true;
        Debug.Log("NET HANDBACK the joiner leaves the session");
        Net.Shutdown();
        enabled = false;
    }
}
