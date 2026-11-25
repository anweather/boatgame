using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the ship sailed by two players (B247, B256; tools/make/net.mjs <folder> 150 local ship), on both copies (-net-test-ship; NetSession adds it). Both begin aboard the raft off the village. Once the joiner is in, the host lays the ship off the dock's head as the Debug page does and boards it; the joiner boards it when it sees it laid. Each then raises a sail by its own mast's halyard, by hand: the host the middle mast's, the joiner the fore mast's; the aft one stays furled. Then the host holds it across the wind (Autopilot, 100 degrees off it). The joiner then stands on the lower deck at the rowers' place (B261), the host on the wheel deck where boarding put them; then the joiner takes the main mast's port ladder 3 m up and holds on with both hands (B312), and the host stands on the main deck 4 m aft of it, looks at it and logs a NET SHIP LADDER line twice a second, how far each wrist of the body it sees is from its rung, and saves a picture of it. Twice a second of the shared clock each copy logs a NET SHIP line: whether it is laid, who is aboard, where it is, its speed, each mast's sail and each crew member's eyes' height in the ship's frame as this copy has them (levels).
public class NetShipTest : MonoBehaviour
{
    public const float OffWind = 100f;

    public const float Raises = 6f;

    double nextLog;
    float stepAt;
    int step, joinerStep;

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
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SHIP clock={0:0.0} {1} ship={2} mine={3} crew={4} at=({5:0.0},{6:0.0}) speed={7:0.00} set={8:0.00} heading={9:0} sets={10} levels={11}",
                System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", ship.Stowed ? "stowed" : "laid", s.boat == ship ? "aboard" : "not", crew, at.x, at.z, v.magnitude, ship.Sail != null ? ship.Sail.set : 0f, ship.transform.eulerAngles.y, Sets(ship), Levels(ship)));
        }
        if (!host)
        {
            if (!ship.Stowed && s.boat != ship && GameClock.Time >= stepAt)
            {
                s.Board(ship);
                stepAt = GameClock.Time + 3f;
                joinerStep = 0;
                Debug.Log("NET SHIP joiner boards the ship");
            }
            else if (s.boat == ship && GameClock.Time >= stepAt && joinerStep == 0)
            {
                bool took = s.TestGrab(0, Grip.Halyard, 1);
                s.TestMove(new Vector2(0f, 1f));
                stepAt = GameClock.Time + Raises;
                joinerStep = 1;
                Debug.Log("NET SHIP joiner " + (took ? "hauls on the fore mast's halyard" : "found no fore halyard"));
            }
            else if (joinerStep == 1 && GameClock.Time >= stepAt)
            {
                s.TestMove(Vector2.zero);
                s.TestLetGo();
                joinerStep = 2;
                stepAt = GameClock.Time + 2f;
                Debug.Log("NET SHIP joiner lets the fore halyard go: " + Sets(ship));
            }
            else if (joinerStep == 2 && GameClock.Time >= stepAt && s.boat == ship)
            {
                s.TestStand(ShipPlan.RowingPlaces[0]);
                joinerStep = 3;
                stepAt = GameClock.Time + 6f;
                Debug.Log("NET SHIP joiner stands on the lower deck at the rowers' place");
            }
            else if (joinerStep == 3 && GameClock.Time >= stepAt && s.boat == ship)
            {
                s.TestStand(ShipPlan.Ladders[0].stand);
                bool on = s.TestClimb(0, 3f);
                s.TestHands(true, true);
                joinerStep = 4;
                Debug.Log("NET SHIP joiner " + (on ? "climbs the main mast's port ladder 3 m up" : "found no ladder"));
            }
            return;
        }
        SeeTheLadder(s);
        if (GameClock.Time < stepAt || GameClock.Time < 14f) return;
        switch (step)
        {
            case 0:
                berth.ShipForMe();
                ship.MakeFast(null, 0f);
                ship.SetSails(0f);
                Next(6f, "lays the ship off the dock and boards it");
                break;
            case 1:
                bool took = s.TestGrab(0, Grip.Halyard, 0);
                s.TestMove(new Vector2(0f, 1f));
                Next(Raises, took ? "hauls on the middle mast's halyard" : "found no middle halyard");
                break;
            case 2:
                s.TestMove(Vector2.zero);
                s.TestLetGo();
                var helm = ship.gameObject.AddComponent<Autopilot>();
                helm.offWind = OffWind;
                helm.bail = true;
                Next(1f, "lets the halyard go (" + Sets(ship) + ") and holds the ship 100 degrees off the wind");
                break;
            case 3:
                Next(1f, "done: sailing");
                break;
        }
    }

    static string Levels(Boat ship)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var o in NetSailor.All)
            if (o != null && o.OnBoat == ship)
                sb.Append(sb.Length > 0 ? "/" : "").Append(o.OwnerClientId).Append(o.IsOwner ? "me" : "").Append(':').Append(ship.transform.InverseTransformPoint(o.Eyes).y.ToString("0.00", CultureInfo.InvariantCulture));
        return sb.ToString();
    }

    static string Sets(Boat ship)
    {
        var sb = new System.Text.StringBuilder();
        for (int m = 0; m < ship.MastCount; m++) sb.Append(m > 0 ? "/" : "").Append(ship.SailOf(m).set.ToString("0.00", CultureInfo.InvariantCulture));
        return sb.ToString();
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET SHIP host " + what);
    }

    double nextLadderLog;
    float onLadderSince = -1f;
    bool pictured;

    void SeeTheLadder(Sailor s)
    {
        NetSailor o = null;
        foreach (var x in NetSailor.All) if (x != null && !x.IsOwner) o = x;
        if (o == null || !o.OnALadder || o.Robot == null)
        {
            onLadderSince = -1f;
            return;
        }
        if (onLadderSince < 0f)
        {
            onLadderSince = GameClock.Time;
            var ladder = ShipPlan.Ladders[0];
            s.TestStand(new Vector3(ladder.side * 0.8f, ShipPlan.MainDeck, ladder.foot.z - 4f));
            s.TestLook(() => o.Eyes - Vector3.up * 0.3f);
            return;
        }
        if (GameClock.Now >= nextLadderLog)
        {
            nextLadderLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SHIP LADDER host sees the joiner on a ladder: wrists {0:0.000} {1:0.000} m from their rungs", (o.Robot.HandAt(0) - o.HandsOnRungs[0]).magnitude, (o.Robot.HandAt(1) - o.HandsOnRungs[1]).magnitude));
        }
        if (pictured || GameClock.Time - onLadderSince < 3f) return;
        pictured = true;
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        if (i >= 0 && i + 1 < args.Length) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(args[i + 1], "host-sees-the-joiner-on-a-ladder.png"));
        Debug.Log("NET SHIP LADDER a picture");
    }
}
