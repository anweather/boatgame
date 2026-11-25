using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the ship sailed by two players (B247, B256; tools/make/net.mjs <folder> 400 local ship), on both copies (-net-test-ship; NetSession adds it). Both begin aboard the raft off the village. Once the joiner is in, the host lays the ship alongside her pier as the Debug page does and boards her; each copy logs a NET SHIP POSTS line, its posts' count, the ship's post's number and place and the sum of every post's place (B329: the pier, its post and the gangway are built on the joiner too); the joiner, put on the dock's head, takes a picture of her alongside and walks out along the pier, up the gangway, across her main deck and up the stair to her wheel five times (NET SHIP WALK lines: at her wheel or not, dry or in the water), then stays at her wheel. When the host has seen the joiner aboard for AboardDone seconds it casts her off. Each then raises a sail by its own mast's halyard, by hand: the host the middle mast's, the joiner the fore mast's; the aft one stays furled. Then the host holds it across the wind (Autopilot, 100 degrees off it). The joiner then stands on the lower deck at the rowers' place (B261), the host on the wheel deck where boarding put them; then the joiner takes the main mast's port ladder 3 m up and holds on with both hands (B312), and the host stands on the main deck 4 m aft of it, looks at it and logs a NET SHIP LADDER line twice a second, how far each wrist of the body it sees is from its rung, and saves a picture of it. Twice a second of the shared clock each copy logs a NET SHIP line: whether it is laid, who is aboard, where it is, its speed, each mast's sail and each crew member's eyes' height in the ship's frame as this copy has them (levels), and whether she is alongside.
public class NetShipTest : MonoBehaviour
{
    public const float OffWind = 100f;

    public const float Raises = 6f;

    public const int Walks = 5;

    public const float AboardDone = 15f, WalksAtMost = 420f;

    static readonly float[] Within = { 0.6f, 0.35f, -1f, 0.4f, 0.4f, 0.5f };
    static readonly float[] LegSeconds = { 40f, 10f, 20f, 25f, 25f, 25f };

    double nextLog;
    float stepAt;
    int step, joinerStep;

    int walks, walkLeg;
    float legUntil, walkFrom, joinerAboardSince = -1f, castOffBy;
    bool walking, walkWet, postsSaid, pierPictured;
    string missed = "";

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
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SHIP clock={0:0.0} {1} ship={2} mine={3} crew={4} at=({5:0.0},{6:0.0}) speed={7:0.00} set={8:0.00} heading={9:0} sets={10} levels={11} alongside={12}",
                System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", ship.Stowed ? "stowed" : "laid", s.boat == ship ? "aboard" : "not", crew, at.x, at.z, v.magnitude, ship.Sail != null ? ship.Sail.set : 0f, ship.transform.eulerAngles.y, Sets(ship), Levels(ship), ship.Alongside ? 1 : 0));
        }
        if (!postsSaid && !ship.Stowed && berth.ShipMooring != null)
        {
            postsSaid = true;
            Debug.Log("NET SHIP POSTS " + (host ? "host " : "joiner ") + Posts(berth.ShipMooring));
        }
        if (!host)
        {
            Joiner(s, ship);
            return;
        }
        SeeTheLadder(s);
        if (GameClock.Time < stepAt || GameClock.Time < 14f) return;
        switch (step)
        {
            case 0:
                berth.ShipForMe();
                ship.SetSails(0f);
                castOffBy = GameClock.Time + WalksAtMost;
                Next(3f, "lays the ship alongside her pier and boards her");
                break;
            case 1:
                if (JoinerAboard(ship) && joinerAboardSince < 0f) joinerAboardSince = GameClock.Time;
                if (!JoinerAboard(ship)) joinerAboardSince = -1f;
                bool done = joinerAboardSince >= 0f && GameClock.Time - joinerAboardSince >= AboardDone;
                if (!done && GameClock.Time < castOffBy) return;
                ship.MakeFast(null, 0f);
                Next(3f, done ? "casts her off with the joiner aboard" : "casts her off: the joiner never stayed aboard");
                break;
            case 2:
                bool took = s.TestGrab(0, Grip.Halyard, 0);
                s.TestMove(new Vector2(0f, 1f));
                Next(Raises, took ? "hauls on the middle mast's halyard" : "found no middle halyard");
                break;
            case 3:
                s.TestMove(Vector2.zero);
                s.TestLetGo();
                var helm = ship.gameObject.AddComponent<Autopilot>();
                helm.offWind = OffWind;
                helm.bail = true;
                Next(1f, "lets the halyard go (" + Sets(ship) + ") and holds the ship 100 degrees off the wind");
                break;
            case 4:
                Next(1f, "done: sailing");
                break;
        }
    }

    static bool JoinerAboard(Boat ship)
    {
        foreach (var o in NetSailor.All)
            if (o != null && !o.IsOwner && o.OnBoat == ship && !o.InWater) return true;
        return false;
    }

    void Joiner(Sailor s, Boat ship)
    {
        var g = Gangway.Instance;
        bool alongside = !ship.Stowed && ship.Alongside && g != null && g.Down;
        if (walking)
        {
            Walk(s, ship, g);
            return;
        }
        if (walks < Walks && alongside && GameClock.Time >= stepAt)
        {
            s.Strand(Village.Instance.DockHead + Vector3.up * 0.3f, 0f);
            walking = true;
            walkWet = false;
            missed = "";
            walkLeg = 0;
            walkFrom = GameClock.Time + (pierPictured ? 0f : 2.5f);
            legUntil = walkFrom + LegSeconds[0];
            if (!pierPictured)
            {
                s.TestLook(() => g.Foot + Vector3.up * 0.5f);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SHIP joiner sees her alongside: the pier {0}, the gangway {1} ({2:0.0} m), her line to post {3} (the ship's post {4})", OwnRafts.Instance.ShipMooring != null ? "built" : "NOT built", g.Down ? "down" : "NOT down", (g.Head - g.Foot).magnitude, ship.TiedTo != null ? ship.TiedTo.Index : -1, OwnRafts.Instance.ShipMooring != null ? OwnRafts.Instance.ShipMooring.Index : -1));
            }
            return;
        }
        if (walks < Walks) return;
        if (!ship.Stowed && s.boat != ship && GameClock.Time >= stepAt)
        {
            s.Board(ship);
            stepAt = GameClock.Time + 3f;
            joinerStep = 0;
            Debug.Log("NET SHIP joiner boards the ship");
        }
        else if (s.boat == ship && GameClock.Time >= stepAt && joinerStep == 0 && !ship.Alongside)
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
    }

    static Vector3 Leg(Boat ship, Gangway g, int leg)
    {
        var t = ship.transform;
        switch (leg)
        {
            case 0: return g.Foot - t.forward * 2f;
            case 1: return g.Foot;
            case 2: return g.Head + (g.Head - g.Foot).normalized * 1.5f;
            case 3: return t.TransformPoint(new Vector3(-ShipPlan.WheelStairOut, ShipPlan.MainDeck, ShipPlan.Break + 3.8f));
            case 4: return t.TransformPoint(new Vector3(-ShipPlan.WheelStairOut, ShipPlan.WheelDeck, ShipPlan.Break - 0.5f));
            default: return t.TransformPoint(ShipPlan.Helm);
        }
    }

    static float Flat(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    void Walk(Sailor s, Boat ship, Gangway g)
    {
        if (g == null)
        {
            walking = false;
            return;
        }
        if (GameClock.Time < walkFrom)
        {
            if (!pierPictured && GameClock.Time >= walkFrom - 0.5f)
            {
                pierPictured = true;
                Film("joiner-sees-the-pier.png");
            }
            return;
        }
        var to = Leg(ship, g, walkLeg);
        float flat = Flat(to, s.transform.position);
        int leg = walkLeg;
        s.TestLook(() => Leg(ship, g, leg) + Vector3.up * 1.5f);
        s.TestMove(new Vector2(0f, flat < 0.8f ? 0.5f : 1f));
        if (s.Swimming) walkWet = true;
        bool reached = Within[walkLeg] < 0f ? s.boat == ship : flat < Within[walkLeg];
        if (!reached && GameClock.Time < legUntil) return;
        if (!reached) missed += (missed.Length > 0 ? "," : "") + (walkLeg + 1);
        walkLeg++;
        if (walkLeg < Within.Length)
        {
            legUntil = GameClock.Time + LegSeconds[walkLeg];
            return;
        }
        s.TestMove(Vector2.zero);
        s.TestLook(null);
        bool atWheel = s.boat == ship && Flat(ship.transform.TransformPoint(ShipPlan.Helm), s.transform.position) < 1f;
        walks++;
        walking = false;
        stepAt = GameClock.Time + (walks < Walks ? 2f : 0f);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SHIP WALK {0}: {1}, {2}{3}", walks, atWheel ? "at her wheel" : "never at her wheel", walkWet ? "IN THE WATER" : "dry", missed.Length > 0 ? ", legs " + missed + " not reached in their time" : ""));
    }

    static string Posts(Bollard mooring)
    {
        float sx = 0f, sz = 0f;
        foreach (var p in Bollard.All)
        {
            sx += p.transform.position.x;
            sz += p.transform.position.z;
        }
        var m = mooring.transform.position;
        return string.Format(CultureInfo.InvariantCulture, "count={0} mooring={1} at=({2:0.00},{3:0.00}) sum=({4:0.0},{5:0.0})", Bollard.All.Count, mooring.Index, m.x, m.z, sx, sz);
    }

    static void Film(string name)
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        if (i >= 0 && i + 1 < args.Length) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(args[i + 1], name));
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
        Film("host-sees-the-joiner-on-a-ladder.png");
        Debug.Log("NET SHIP LADDER a picture");
    }
}
