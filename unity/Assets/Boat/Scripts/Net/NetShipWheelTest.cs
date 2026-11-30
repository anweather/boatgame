using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the ship sailed from her wheel by a guest (B359, D51; tools/make/net.mjs <folder> 150 local shipwheel), on both copies (-net-test-ship-wheel; it adds itself once the scene is loaded). Once the joiner is in, the host lays the ship alongside her pier as the Debug page does, boards her, furls her sails and stands aboard. The joiner boards her, takes her wheel and nothing else, presses forward twice (half sail, full sail: her painter cast off on the host), steers her by A and D to OffWind degrees off the wind for Sails seconds, presses back twice (furled) and lets the wheel go. The host meanwhile stands at the navigator's place by her chart table (B369, D52: a role a second player takes) and takes up the chart. Twice a second of the shared clock each copy logs a NET SHIPWHEEL line: where she is, her heading, each mast's sail as set, the order, whether she is tied and whether her crew hold her course, and how far the host stands from the navigator's place and whether it holds the chart, as this copy has them.
public class NetShipWheelTest : MonoBehaviour
{
    public const float OffWind = 100f, Sails = 70f, Furls = 20f, Press = 0.4f;

    double nextLog;
    float stepAt;
    int step;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AddWhenAsked()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-ship-wheel") >= 0) new GameObject("Net ship wheel test").AddComponent<NetShipWheelTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetShipWheelTest.Update");
        var berth = OwnRafts.Instance;
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || berth == null || berth.ship == null || s == null) return;
        if (Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        var ship = berth.ship;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Log(ship, host);
        }
        if (host) Host(s, ship, berth);
        else Joiner(s, ship);
    }

    static void Log(Boat ship, bool host)
    {
        var at = ship.transform.position;
        string sets = "";
        for (int m = 0; m < ship.MastCount; m++) sets += (m > 0 ? "," : "") + ship.SailOf(m).set.ToString("0.00", CultureInfo.InvariantCulture);
        Vector3? navigator = null;
        bool chart = false;
        if (host && Sailor.Mine != null)
        {
            navigator = Sailor.Mine.transform.position;
            chart = Sailor.Mine.ChartUp;
        }
        foreach (var o in NetSailor.All)
            if (!host && o != null && o.OwnerClientId == NetworkManager.ServerClientId)
            {
                navigator = o.transform.position;
                chart = o.ChartUp;
            }
        float nav = -1f;
        if (navigator.HasValue)
        {
            var off = ship.transform.InverseTransformPoint(navigator.Value) - ShipPlan.Navigator;
            nav = new Vector2(off.x, off.z).magnitude;
        }
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SHIPWHEEL clock={0:0.0} {1} ship={2} x={3:0.00} z={4:0.00} heading={5:0.0} sets={6} order={7} tied={8} held={9} nav={10:0.00} chart={11}",
            System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", ship.Stowed ? "stowed" : "laid", at.x, at.z, PegPlan.Heading(ship.transform.forward), sets, ship.SailOrdered, ship.TiedTo != null ? 1 : 0, ship.Pegged ? 1 : 0, nav, chart ? 1 : 0));
    }

    void Host(Sailor s, Boat ship, OwnRafts berth)
    {
        if (GameClock.Time < 14f || GameClock.Time < stepAt) return;
        switch (step)
        {
            case 0:
                berth.ShipForMe();
                ship.SetSails(0f);
                step = 1;
                stepAt = GameClock.Time + 6f;
                Debug.Log("NET SHIPWHEEL host lays the ship alongside her pier, furls her and boards her");
                return;
            case 1:
                s.Board(ship, ship.transform.TransformPoint(ShipPlan.Navigator));
                s.TestMove(Vector2.zero);
                step = 2;
                stepAt = GameClock.Time + 2f;
                Debug.Log("NET SHIPWHEEL host stands at the navigator's place");
                return;
            case 2:
                if (ChartSheet.Instance != null) ChartSheet.Instance.Hold(true);
                step = 3;
                Debug.Log("NET SHIPWHEEL host takes up the chart: " + (s.ChartUp ? "held" : "not held"));
                return;
        }
    }

    void Joiner(Sailor s, Boat ship)
    {
        if (ship.Stowed || !ship.Alongside && step == 0) return;
        if (GameClock.Time < stepAt) return;
        switch (step)
        {
            case 0:
                stepAt = GameClock.Time + 4f;
                step = 1;
                return;
            case 1:
                s.Board(ship);
                Next(2f, "boards her");
                return;
            case 2:
                Next(1f, s.TestGrab(0, Grip.Tiller) ? "takes her wheel" : "found her wheel taken");
                return;
            case 3:
            case 5:
                s.TestMove(new Vector2(0f, 1f));
                Next(Press, "presses forward");
                return;
            case 4:
            case 6:
                s.TestMove(Vector2.zero);
                Next(Press, "lets forward go");
                return;
            case 7:
                stepAt = GameClock.Time + Sails;
                step = 8;
                Debug.Log("NET SHIPWHEEL joiner steers her " + OffWind + " degrees off the wind");
                return;
            case 8:
                Steer(s, ship);
                if (GameClock.Time >= stepAt) Next(0f, "has sailed her");
                return;
            case 9:
            case 11:
                s.TestMove(new Vector2(0f, -1f));
                Next(Press, "presses back");
                return;
            case 10:
            case 12:
                s.TestMove(Vector2.zero);
                Next(Press, "lets back go");
                return;
            case 13:
                Next(Furls, "waits while her crew furl her");
                return;
            case 14:
                s.TestLetGo();
                Next(1f, "lets the wheel go: done");
                return;
        }
    }

    static void Steer(Sailor s, Boat ship)
    {
        var sea = Sea.Instance;
        if (sea == null) return;
        var w = sea.weather.Wind;
        var from = -new Vector3(w.x, 0f, w.z);
        if (from.sqrMagnitude < 1e-4f) return;
        var want = Quaternion.Euler(0f, OffWind, 0f) * from.normalized;
        var fwd = Vector3.ProjectOnPlane(ship.transform.forward, Vector3.up).normalized;
        float error = Vector3.SignedAngle(fwd, want, Vector3.up);
        float rate = ship.Body.angularVelocity.y * Mathf.Rad2Deg;
        float wanted = Rudder.Most * Mathf.Clamp(error / 25f - rate / 40f, -1f, 1f);
        s.TestMove(new Vector2(Mathf.Clamp((wanted - ship.Rudder.angle) / 4f, -1f, 1f), 0f));
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET SHIPWHEEL joiner " + what);
    }
}
