using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A friend runs the ship onto a reef far from the host, and both see what it did to her (#1575, #1577; tools/make/net.mjs <folder> 240 local reef), on both copies (-net-test-reef): the host casts the ship off Short of a hard reef From to To from the village's dock and stays on the dock, the joiner aboard, so the joiner's machine runs her and drives her on; both write her strikes, broken patches, leak and water once a second; WatersFor later the joiner lays her BacksOff out in deep water, the host comes Near her, so its machine takes her over, and for WatchesFor neither may hear a strike again.
public class NetReefTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-reef", go => go.AddComponent<NetReefTest>());

    public const float LaysAt = 14f, From = 3500f, To = 9000f, FromMiddle = 2500f, Short = 45f, Clear = 1.5f, Hard = 0.6f, Rises = 0.8f, Speed = 6.5f, PushFor = 25f, WatersFor = 20f, BacksOff = 90f, LiesFor = 8f, Near = 300f, Over = 30f, WatchesFor = 20f, Every = 1f;

    enum Step { Laying, Waiting, Driving, Filling, Lying, Together, Done }

    Step step;
    float since, nextRow, seen = -100f;
    int strikes;
    Vector3 way;

    NetworkManager Net => NetworkManager.Singleton;
    string Who => Net.IsServer ? "host" : "joiner";

    public static bool Reef(int seed, Vector2 from, out Vector2 at, out Vector2 way)
    {
        at = way = Vector2.zero;
        var plans = new List<IslandPlan>();
        IslandPlan.Near(seed, from, To, plans);
        plans.Sort((a, b) => (a.centre - from).sqrMagnitude.CompareTo((b.centre - from).sqrMagnitude));
        foreach (var plan in plans)
        {
            float off = (plan.centre - from).magnitude;
            if (off < From || off > To) continue;
            for (int turn = 0; turn < 24; turn++)
            {
                float a = Mathf.Atan2(from.y - plan.centre.y, from.x - plan.centre.x) + (turn % 2 == 0 ? turn : -turn - 1) * 0.5f * Mathf.PI / 12f;
                var inward = -new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                for (float d = FromMiddle; d > 0f; d -= 1f)
                {
                    var p = plan.centre - inward * d;
                    if (plan.Shape(p, out float coral, out float rock, out _) < -ShipPlan.Draft) continue;
                    bool open = plan.Shape(p - inward * Short, out _, out _, out _) < -ShipPlan.Draft - Clear;
                    bool steep = plan.Shape(p + inward * 4f, out _, out _, out _) > -ShipPlan.Draft + Rises;
                    if (!open || !steep || Mathf.Max(coral, rock) < Hard) break;
                    at = p;
                    way = inward;
                    return true;
                }
            }
        }
        return false;
    }

    void Update()
    {
        using var cost = Cost.Of("NetReefTest.Update");
        var berth = OwnRafts.Instance;
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || berth == null || berth.ship == null || s == null || Village.Instance == null) return;
        var ship = berth.ship;
        if (Net.IsServer) Host(s, ship, berth);
        else Joiner(s, ship);
        if (ship.Stowed || step < Step.Waiting) return;
        if (ship.Afloat.StruckAt > seen)
        {
            seen = ship.Afloat.StruckAt;
            if (seen > 0f)
            {
                strikes++;
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET REEF {0} knows of strike {1} at {2:0.00} m/s, world={3:0.0}", Who, strikes, ship.Afloat.StruckBy, GameClock.World));
            }
        }
        if (GameClock.Time < nextRow) return;
        nextRow = GameClock.Time + Every;
        Row(ship);
    }

    void Row(Boat ship)
    {
        int broken = 0;
        var set = PatchesShown.Instance != null ? PatchesShown.Instance.Set : null;
        if (set != null)
            foreach (int i in BoatFire.HullOf(set))
                if (set.Broken(i)) broken++;
        var v = ship.Body.linearVelocity;
        v.y = 0f;
        var from = Village.Instance.DockHead - ship.transform.position;
        from.y = 0f;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET REEF {0} world={1:0.0} step={2} runs={3} strikes={4} broken={5} leak={6:0.00} water={7:0.000} speed={8:0.00} aground={9} off={10:0}",
            Who, GameClock.World, step, ship.remote ? "there" : "here", strikes, broken, PatchesShown.Instance != null ? PatchesShown.Instance.LeakLitres : 0f, ship.Bilge.Water, v.magnitude, ship.Afloat.Aground ? 1 : 0, from.magnitude));
    }

    void Next(Step to, string said)
    {
        step = to;
        since = GameClock.Time;
        Debug.Log("NET REEF " + said);
    }

    void Host(Sailor s, Boat ship, OwnRafts berth)
    {
        float t = GameClock.Time, held = t - since;
        switch (step)
        {
            case Step.Laying:
                if (t < LaysAt || Net.ConnectedClientsIds.Count < 2) return;
                var dock = Village.Instance.DockHead;
                if (!Reef(Village.Instance.seed, new Vector2(dock.x, dock.z), out var at, out var inward))
                {
                    Next(Step.Done, "FAIL no hard reef found to lay the ship before");
                    return;
                }
                berth.LayShip();
                ship.Afloat.MakeFast(null, 0f);
                ship.Afloat.Stir();
                var out45 = at - inward * Short;
                NetHandbackTest.Lay(ship, new Vector3(out45.x, 0f, out45.y), Quaternion.LookRotation(new Vector3(inward.x, 0f, inward.y)));
                s.Strand(dock + Vector3.up * 0.2f, 0f);
                Next(Step.Waiting, string.Format(CultureInfo.InvariantCulture, "the host lays the ship {0:0} m short of the reef at ({1:0}, {2:0}), {3:0} m from the village's dock, and stays on the dock", Short, at.x, at.y, (at - new Vector2(dock.x, dock.z)).magnitude));
                return;
            case Step.Waiting:
                if (strikes > 0) Next(Step.Filling, "the host hears of the strike");
                else if (held > 120f) Next(Step.Done, "FAIL the host never heard of a strike");
                return;
            case Step.Filling:
                if (held < WatersFor + LiesFor) return;
                Next(Step.Together, string.Format(CultureInfo.InvariantCulture, "the host comes to {0:0} m from the ship", Near));
                s.Fly(true);
                Hang(s, ship);
                return;
            case Step.Together:
                Hang(s, ship);
                if (held >= WatchesFor) Next(Step.Done, "done");
                return;
        }
    }

    static void Hang(Sailor s, Boat ship)
    {
        var p = ship.transform.position - ship.transform.forward * Near;
        p.y = SeaInScene.Handed.Level + Over;
        s.Strand(p, ship.transform.eulerAngles.y);
    }

    static bool SolidAhead(Boat ship, Vector3 way) => Physics.Raycast(ship.transform.position + way * (Short + 4f) + Vector3.up * 30f, Vector3.down, out var hit, 80f, ~0, QueryTriggerInteraction.Ignore) && hit.rigidbody == null && hit.point.y > -ShipPlan.Draft;

    void Joiner(Sailor s, Boat ship)
    {
        float held = GameClock.Time - since;
        switch (step)
        {
            case Step.Laying:
                if (ship.Stowed || (ship.transform.position - Village.Instance.DockHead).magnitude < From * 0.8f) return;
                s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new Vector3(1f, 0f, 2f)));
                Next(Step.Waiting, "the joiner boards the ship");
                return;
            case Step.Waiting:
                way = NetAgroundTest.Flat(ship.transform.forward);
                if (ship.remote || held < 5f || !SolidAhead(ship, way)) return;
                Next(Step.Driving, string.Format(CultureInfo.InvariantCulture, "the joiner's machine runs the ship and drives her at the reef at {0:0.0} m/s", Speed));
                return;
            case Step.Driving:
                if (strikes > 0) Next(Step.Filling, string.Format(CultureInfo.InvariantCulture, "the joiner struck at {0:0.00} m/s", ship.Afloat.StruckBy));
                else if (held > PushFor) Next(Step.Done, "FAIL the joiner's ship did not strike" + (ship.Afloat.Aground ? ", she is aground" : ""));
                else if (!ship.Afloat.Aground) ship.Body.linearVelocity = way * Speed + Vector3.up * ship.Body.linearVelocity.y;
                return;
            case Step.Filling:
                if (held < WatersFor) return;
                NetHandbackTest.Lay(ship, ship.transform.position - way * BacksOff, Quaternion.LookRotation(way));
                Next(Step.Lying, string.Format(CultureInfo.InvariantCulture, "the joiner lays the ship {0:0} m out in deep water", BacksOff));
                return;
            case Step.Lying:
                if (ship.remote) Next(Step.Together, "the joiner's machine hands the ship over");
                return;
        }
    }
}
