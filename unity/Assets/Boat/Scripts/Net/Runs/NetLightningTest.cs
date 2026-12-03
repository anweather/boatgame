using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the lightning charm playing together (X24, D19; tools/make/net.mjs <folder> 120 local lightning), on both copies (-net-test-lightning; it adds itself). The host lays the ship at her pier and both board her near her wheel. At 30 s the joiner casts a bolt 12 m off her beam (a crew member's cast goes to the host, which sends it to everyone; the host, the keeper, resolves it at its strike tick and sends what it struck): it takes her main mast's head, dry, which catches. At 70 s the host soaks her fore mast and casts a bolt beside it after the main mast's sail is split, which bursts its head. At 95 s the joiner casts one onto the open water 80 m off her bow. Each copy logs each bolt it drew (NET LIGHTNING bolt: what it struck, where to the decimetre, its tick), the patches' hash and burning at every 40th patch step past the first bolt (NET LIGHTNING step=), and, standing by the struck mast, pictures its head 8 s after each bolt on a mast (lightning-*.png in its film folder); so both copies' bolt lines must be the same, and their step lines too.
public class NetLightningTest : MonoBehaviour
{
    int step, logged, shots;
    long stepLogged = -1;
    float shootAt = -1f;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Join()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-lightning") < 0) return;
        var go = new GameObject("Net lightning test");
        DontDestroyOnLoad(go);
        go.AddComponent<NetLightningTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetLightningTest.Update");
        var s = Sailor.Mine;
        var berth = OwnRafts.Instance;
        if (Net == null || !Net.IsListening || s == null || berth == null || berth.ship == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        var ship = berth.ship;
        var ps = PatchesShown.Instance;
        Report(host, ps, s, ship);
        if (shootAt > 0f && GameClock.Time >= shootAt)
        {
            Shoot((shots == 1 ? "lightning-main-" : "lightning-fore-") + (host ? "host.png" : "joiner.png"));
            shootAt = -1f;
        }
        if (step == 0 && host && GameClock.Time > 12f)
        {
            berth.LayShip();
            step = 1;
            return;
        }
        if (step <= 1 && !ship.Stowed && ps != null && GameClock.Time > (host ? 16f : 22f))
        {
            s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new Vector3(host ? -1f : 1f, 0f, 2f)));
            s.TestMove(Vector2.zero);
            step = 2;
            return;
        }
        if (step == 2 && GameClock.Time > 30f)
        {
            if (!host)
            {
                var aim = ship.transform.TransformPoint(new Vector3(12f, 0f, ShipPlan.MainMast.z));
                Lightnings.Here.Cast(s.transform.position, new Vector3(aim.x, 0f, aim.z));
                Debug.Log("NET LIGHTNING the joiner casts a bolt 12 m off her beam by the main mast");
            }
            step = 3;
            return;
        }
        if (step == 3 && GameClock.Time > 70f)
        {
            if (host && ps != null)
            {
                var fore = MastLightning.MastSkin(ps.Set, 1);
                for (int i = fore.first; i < fore.End; i++) ps.Set.Wet(i, Wetness.Soaked);
                var aim = ship.transform.TransformPoint(new Vector3(-10f, 0f, ShipPlan.Masts[1].z + 3f));
                Lightnings.Here.Cast(s.transform.position, new Vector3(aim.x, 0f, aim.z));
                Debug.Log("NET LIGHTNING the host soaks her fore mast and casts a bolt beside it");
            }
            step = 4;
            return;
        }
        if (step == 4 && GameClock.Time > 95f)
        {
            if (!host)
            {
                var aim = ship.transform.TransformPoint(new Vector3(0f, 0f, 80f));
                Lightnings.Here.Cast(s.transform.position, new Vector3(aim.x, 0f, aim.z));
                Debug.Log("NET LIGHTNING the joiner casts a bolt onto the water 80 m off her bow");
            }
            step = 5;
            return;
        }
        if (step == 5 && GameClock.Time > 110f)
        {
            var l = Lightnings.Instance;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LIGHTNING done: {0} casts heard, {1} bolts drawn, {2} burning", l != null ? l.Heards : 0, l != null ? l.Bolts.Count : 0, ps != null ? ps.Burning : -1));
            step = 6;
        }
    }

    static void Look(Sailor s, Boat ship, int mast)
    {
        var spot = new Vector3(2.2f, ShipPlan.MainDeck, ShipPlan.Masts[mast].z - 4f);
        s.Board(ship, ship.transform.TransformPoint(spot));
        s.TestMove(Vector2.zero);
        var head = LightningTargets.HeadOf(ship, mast) + Vector3.down * 2f;
        s.TestLook(() => head);
    }

    void Report(bool host, PatchesShown ps, Sailor s, Boat ship)
    {
        var l = Lightnings.Instance;
        if (l == null) return;
        while (logged < l.Bolts.Count)
        {
            var b = l.Bolts[logged++];
            if (b.On == BoltOn.Mast && shots < 2)
            {
                shots++;
                Look(s, ship, b.Part);
                shootAt = GameClock.Time + 8f;
            }
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LIGHTNING bolt {0}: struck {1} {2} at ({3:0.0}, {4:0.0}) tick {5}", logged, b.On, b.On == BoltOn.Mast ? b.Part : -1, b.X, b.Z, b.StrikesAt));
        }
        if (l.Bolts.Count == 0 || ps == null || ps.Set == null || ps.Set.Steps == stepLogged || ps.Set.Steps % 40 != 0) return;
        stepLogged = ps.Set.Steps;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET LIGHTNING step={0} {1} hash={2:X16} burning={3} broken={4}", ps.Set.Steps, host ? "host" : "joiner", ps.Set.Hash(), ps.Burning, ps.Set.CountOf(ps.Set.Broken)));
    }

    static void Shoot(string name)
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        if (i >= 0 && i + 1 < args.Length) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(args[i + 1], name));
        Debug.Log("NET LIGHTNING pictured " + name);
    }
}
