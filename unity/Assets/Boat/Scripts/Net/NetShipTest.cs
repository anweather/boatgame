using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the ship sailed by two players (B247; tools/net.mjs <folder> 150 local ship), on both copies (-net-test-ship; NetSession adds it). Both begin aboard the raft off the village. Once the joiner is in, the host lays the ship off the dock's head as the Debug page does and boards it; the joiner boards it when it sees it laid; the host sets its sails and holds it across the wind (Autopilot, 100 degrees off it). Twice a second of the shared clock each copy logs a NET SHIP line: whether it is laid, who is aboard, where it is, its speed and its sails.
public class NetShipTest : MonoBehaviour
{
    public const float OffWind = 100f;

    double nextLog;
    float stepAt;
    int step;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetShipTest.Update");
        var berth = OwnRafts.Instance;
        var s = Sailor.Mine;
        if (Net == null || !Net.IsListening || berth == null || berth.ship == null || s == null) return;
        if (Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        var ship = berth.ship;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            int crew = 0;
            foreach (var o in NetSailor.All) if (o != null && o.OnBoat == ship) crew++;
            var at = ship.transform.position;
            var v = ship.Body != null ? ship.Body.linearVelocity : Vector3.zero;
            v.y = 0f;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SHIP clock={0:0.0} {1} ship={2} mine={3} crew={4} at=({5:0.0},{6:0.0}) speed={7:0.00} set={8:0.00} heading={9:0}",
                System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", ship.Stowed ? "stowed" : "laid", s.boat == ship ? "aboard" : "not", crew, at.x, at.z, v.magnitude, ship.Sail != null ? ship.Sail.set : 0f, ship.transform.eulerAngles.y));
        }
        if (!host)
        {
            if (!ship.Stowed && s.boat != ship && GameClock.Time >= stepAt)
            {
                s.Board(ship);
                stepAt = GameClock.Time + 3f;
                Debug.Log("NET SHIP joiner boards the ship");
            }
            return;
        }
        if (GameClock.Time < stepAt || GameClock.Time < 14f) return;
        switch (step)
        {
            case 0:
                berth.ShipForMe();
                Next(6f, "lays the ship off the dock and boards it");
                break;
            case 1:
                if (ship.Sail != null) ship.Sail.set = 1f;
                var helm = ship.gameObject.AddComponent<Autopilot>();
                helm.offWind = OffWind;
                helm.bail = true;
                Next(1f, "sets the sails and holds the ship 100 degrees off the wind");
                break;
            case 2:
                Next(1f, "done: sailing");
                break;
        }
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET SHIP host " + what);
    }
}
