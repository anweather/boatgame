using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the iceberg charm playing together (X25, D19; tools/make/net.mjs <folder> 150 local iceberg), on both copies (-net-test-iceberg; it adds itself; with -net-test-iceberg-late, mode iceberglate, the host casts alone and the joiner comes 40 s later, B451). The host lays the ship and takes her out to water over 60 m deep for 250 m round (a berg's keel is 40 m), both board her by her wheel, and the host freshens the wind (its own, the keeper's, which the berg drifts by). At 30 s the joiner casts a berg 145 m off her, of sixteen ways round her the one not refused with the most water round it (so it drifts, not aground) (a crew member's cast goes to the host, which checks it and sends it risen, and sends its wind a leg a minute). Each copy logs the berg it raised (NET ICEBERG berg: its cast tick, lumps, long way and spur side) and, ten seconds after every third of the berg's drift steps (30 s), where its plan has it at that step to the millimetre (NET ICEBERG at tick); both copies' lines must be the same. At 50 s each pictures the berg from her deck (iceberg-host.png, iceberg-joiner.png in its film folder).
public class NetIcebergTest : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float Off = 145f;
    public const int Ways = 16;
    public const long LogEvery = Iceberg.DriftStepTicks * 3;

    bool windSet;
    int step, logged;
    long nextAt = -1;
    bool shot;

    NetworkManager Net => NetworkManager.Singleton;

    static readonly bool Late = CommandLine.Has("-net-test-iceberg-late");
    static readonly bool Ram = CommandLine.Has("-net-test-iceberg-ram");

    public const float RamSpeed = 5f, RamFor = 30f, RamFrom = 45f, LeaveAt = 95f, JoinerRamsFrom = 110f, FarOut = 2700f;

    int rammed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (!CommandLine.Has("-net-test-iceberg")) return;
        var go = new GameObject("Net iceberg test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetIcebergTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetIcebergTest.Update");
        var s = Sailor.Mine;
        var berth = OwnRafts.Instance;
        if (!windSet && Net != null && Net.IsListening && Net.IsServer && theSea.Here && SkyInScene.Handed.Here)
        {
            windSet = true;
            SkyInScene.Handed.InScene.driveSea = false;
            var sea = theSea.InScene;
            var w = sea.weather;
            w.windStrength = 4f;
            w.windToward = new Vector2(0.6f, 0.8f);
            sea.weather = w;
        }
        if (Net == null || !Net.IsListening || s == null || berth == null || berth.ship == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2 && !Late) return;
        bool host = Net.IsServer;
        var ship = berth.ship;
        Report();
        if (step == 0 && host && GameClock.Time > 12f)
        {
            berth.LayShip();
            step = 1;
            return;
        }
        if (step == 1 && host && !ship.Stowed && GameClock.Time > 14f)
        {
            Sail(ship);
            step = 2;
            return;
        }
        if (step <= 2 && (!host || step == 2) && !ship.Stowed && GameClock.Time > (host ? 17f : 24f))
        {
            s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new Vector3(host ? -1f : 1f, 0f, 2f)));
            s.TestMove(Vector2.zero);
            step = 3;
            return;
        }
        if (step == 3 && GameClock.Time > 30f)
        {
            if (host == Late) CastClear(s, ship, host);
            step = 4;
            return;
        }
        if (Ram && step >= 4) Ramming(s, ship, host);
        if (step == 4 && !shot && GameClock.Time > 50f && Icebergs.Instance != null && Icebergs.Instance.Last != null)
        {
            shot = true;
            var at = Icebergs.Instance.Last.Place;
            s.TestLook(() => at + Vector3.up * 8f);
            Invoke(nameof(Shoot), 1.5f);
        }
    }

    static void Sail(Boat ship)
    {
        var from = ship.transform.position;
        for (int d = Ram ? (int)FarOut : 600; d <= 3000; d += 300)
            for (int k = 0; k < 16; k++)
            {
                float a = k * Mathf.PI / 8f;
                var c = from + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * d;
                bool deep = true;
                for (int j = 0; j < 24 && deep; j++)
                    for (int r = 0; r <= 250 && deep; r += 50) deep = Icebergs.Depth(c.x + Mathf.Cos(j * Mathf.PI / 12f) * r, c.z + Mathf.Sin(j * Mathf.PI / 12f) * r) > 60.0;
                if (!deep) continue;
                var sea = SeaInScene.Handed;
                ship.Afloat.HeldBy = null;
                ship.Afloat.ShowTie(null, 0f);
                c.y = sea.Level;
                var at = ship.Afloat.Floating(sea, c);
                Castaway.Instance.Place(ship, at, ship.Afloat.Level(sea, at, ship.transform.rotation));
                ship.Afloat.Stir();
                Debug.Log($"NET ICEBERG the host takes the ship {d} m out to ({at.x:0}, {at.z:0}), {Icebergs.Depth(at.x, at.z):0} m deep");
                return;
            }
        Debug.Log("NET ICEBERG no deep water found for the ship");
    }

    void Ramming(Sailor s, Boat ship, bool host)
    {
        var berg = Icebergs.Instance != null ? Icebergs.Instance.Last : null;
        if (berg == null) return;
        if (rammed == 0 && host && GameClock.Time > RamFrom)
        {
            rammed = 1;
            StartCoroutine(RamAt(ship, berg, "the host, the joiner aboard with her"));
            return;
        }
        if (rammed == 1 && host && GameClock.Time > LeaveAt && Village.Instance != null)
        {
            rammed = 2;
            s.Strand(Village.Instance.DockHead + Vector3.up * 0.2f, 0f);
            Debug.Log($"NET ICEBERG the host leaves the ship for the village's dock, {Vector3.Distance(Village.Instance.DockHead, ship.transform.position):0} m off");
            return;
        }
        if (rammed == 0 && !host && GameClock.Time > JoinerRamsFrom)
        {
            rammed = 1;
            if (ship.remote) Debug.Log("NET ICEBERG the joiner does NOT run the ship: it is still run by the host");
            else StartCoroutine(RamAt(ship, berg, "the joiner, alone aboard and running her"));
        }
    }

    System.Collections.IEnumerator RamAt(Boat ship, IcebergBody berg, string who)
    {
        float from = GameClock.Time;
        Debug.Log($"NET ICEBERG {who} rams the berg at {RamSpeed} m/s from {Vector3.Distance(ship.transform.position, berg.Place):0} m off");
        while (GameClock.Time - from < RamFor && !ship.remote && !Icebergs.StruckSince(ship, from))
        {
            var aim = berg.Place - ship.transform.position;
            aim.y = 0f;
            var v = aim.normalized * RamSpeed;
            ship.Body.linearVelocity = new Vector3(v.x, ship.Body.linearVelocity.y, v.z);
            yield return new WaitForFixedUpdate();
        }
        Debug.Log($"NET ICEBERG {who}: {(Icebergs.StruckSince(ship, from) ? "the ship struck the berg" : "the ship did NOT strike the berg")} after {GameClock.Time - from:0.0} s");
    }

    static void CastClear(Sailor s, Boat ship, bool host)
    {
        Vector3 best = Vector3.zero;
        double deepest = -1.0;
        for (int k = 0; k < Ways; k++)
        {
            float a = k * Mathf.PI * 2f / Ways;
            var aim = ship.transform.position + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * Off;
            aim.y = 0f;
            var plan = Icebergs.Planned(s.transform.position, aim);
            string why = Icebergs.Refusal(plan);
            if (why != null) continue;
            double least = Icebergs.Depth(plan.X, plan.Z);
            foreach (var (x, z) in plan.Outline(plan.X, plan.Z, 30.0, 12)) least = System.Math.Min(least, Icebergs.Depth(x, z));
            Debug.Log($"NET ICEBERG the way {k} round her: {least:0} m of water at the least round it");
            if (least <= deepest) continue;
            deepest = least;
            best = aim;
        }
        if (deepest < 0.0)
        {
            Debug.Log("NET ICEBERG every way round her is refused");
            return;
        }
        Icebergs.Here.Cast(s.transform.position, best);
        Debug.Log($"NET ICEBERG {(host ? "the host, alone," : "the joiner")} casts a berg {Off:0} m off her where the water is deepest ({deepest:0} m)");
    }

    void Report()
    {
        var all = Icebergs.Instance;
        if (all == null) return;
        while (logged < all.Bergs.Count)
        {
            var p = all.Bergs[logged++].Plan;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET ICEBERG berg {0}: cast tick {1} at ({2:0.000}, {3:0.000}), {4} lumps, its long way ({5:0.0000}, {6:0.0000}), its spur {7}", logged, p.Cast.Tick, p.X, p.Z, p.Lumps.Length, p.WayX, p.WayZ, p.Spur));
            nextAt = p.Cast.Tick + LogEvery;
        }
        if (all.Last == null || nextAt < 0 || Icebergs.TickNow < nextAt + 60) return;
        var plan = all.Last.Plan;
        int k = (int)((nextAt - plan.Cast.Tick) / Iceberg.DriftStepTicks);
        var (x, z) = plan.AtStepMm(k, Icebergs.Depth);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET ICEBERG at tick {0}: ({1}, {2}) mm, aground {3}", nextAt, x, z, plan.AgroundBy(nextAt)));
        nextAt += LogEvery;
    }

    void Shoot()
    {
        var args = CommandLine.Given;
        int i = System.Array.IndexOf(args, "-net-film");
        string name = Net != null && Net.IsServer ? "iceberg-host.png" : "iceberg-joiner.png";
        if (i >= 0 && i + 1 < args.Length) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(args[i + 1], name));
        Debug.Log("NET ICEBERG pictured " + name);
    }
}
