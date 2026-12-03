using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of the ship rowed from her rowing station by one player, seen by another (B349; tools/make/net.mjs <folder> 120 local shiprow), on both copies (-net-test-ship-row; it adds itself once the scene is loaded). Once the joiner is in, the host lays the ship alongside her pier as the Debug page does, boards her, casts her off, takes the oars at her rowing station and rows ahead for RowAhead seconds, then backs every oar for Backs seconds, then lets go. The joiner flies (as the Debug page's flying does) at Watch in her frame, off her starboard side, looking at her, and films her rowed off the pier (-net-film: clientfilm/rowed/). Twice a second of the shared clock each copy logs a NET SHIPROW line: her speed over the last half second along her heading, her oars' efforts each side, the stroke shown and the first oar's sweep as this copy draws them.
public class NetShipRowTest : MonoBehaviour
{
    public static readonly Vector3 Watch = new Vector3(18f, 1f, 6f);

    public const float RowAhead = 50f, Backs = 20f, FilmFrom = 1f, FilmFor = 24f, FilmRate = 15f;

    double nextLog;
    float stepAt;
    int step;
    bool joinerPlaced, filming;
    Vector3 lastAt;
    double lastAtClock = -1.0;

    NetworkManager Net => NetworkManager.Singleton;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AddWhenAsked()
    {
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-net-test-ship-row") >= 0) new GameObject("Net ship row test").AddComponent<NetShipRowTest>();
    }

    void Update()
    {
        using var cost = Cost.Of("NetShipRowTest.Update");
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

    void Log(Boat ship, bool host)
    {
        var at = ship.transform.position;
        float speed = 0f;
        if (lastAtClock >= 0.0 && GameClock.Now > lastAtClock)
        {
            var moved = at - lastAt;
            moved.y = 0f;
            var ahead = Vector3.ProjectOnPlane(ship.transform.forward, Vector3.up).normalized;
            speed = Vector3.Dot(moved, ahead) / (float)(GameClock.Now - lastAtClock);
        }
        lastAt = at;
        lastAtClock = GameClock.Now;
        var o = ship.Oars;
        float stroke = ship.Rowing.ShownStroke;
        float sweep = ShipOars.Angle(stroke, o.port, out float lifted);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET SHIPROW clock={0:0.0} {1} ship={2} alongside={3} speed={4:0.000} port={5:0.00} starboard={6:0.00} stroke={7:0.000} sweep={8:0.0} lifted={9:0.00}",
            System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", ship.Stowed ? "stowed" : "laid", ship.Afloat.Alongside ? 1 : 0, speed, o.port, o.starboard, stroke, sweep, lifted));
    }

    void Host(Sailor s, Boat ship, OwnRafts berth)
    {
        if (GameClock.Time < stepAt || GameClock.Time < 14f) return;
        switch (step)
        {
            case 0:
                berth.ShipForMe();
                ship.SetSails(0f);
                Next(6f, "lays the ship alongside her pier and boards her");
                break;
            case 1:
                ship.Afloat.MakeFast(null, 0f);
                Next(3f, "casts her off");
                break;
            case 2:
                bool took = s.TestTakeTheOars();
                s.TestMove(new Vector2(0f, 1f));
                Next(RowAhead, took ? "takes the oars at her rowing station and rows ahead" : "found the oars at her rowing station taken or none");
                break;
            case 3:
                s.TestMove(new Vector2(0f, -1f));
                Next(Backs, "backs every oar");
                break;
            case 4:
                s.TestMove(Vector2.zero);
                s.TestLetGo();
                Next(1f, "lets the oars go: done");
                break;
        }
    }

    void Joiner(Sailor s, Boat ship)
    {
        if (ship.Stowed) return;
        if (!joinerPlaced && ship.Afloat.Alongside)
        {
            joinerPlaced = true;
            s.Strand(ship.transform.TransformPoint(Watch), 0f);
            s.Fly(true);
            s.TestLook(() => ship.transform.TransformPoint(new Vector3(0f, ShipPlan.Waterline + 1f, 0f)));
            Debug.Log("NET SHIPROW joiner flies beside her starboard side looking at her");
        }
        if (!filming && joinerPlaced && Mathf.Abs(ship.Oars.port) > 0.5f && GameClock.Time >= stepAt)
        {
            if (stepAt <= 0f)
            {
                stepAt = GameClock.Time + FilmFrom;
                return;
            }
            filming = true;
            var path = FilmPath("rowed");
            var meter = FindFirstObjectByType<FrameMeter>();
            if (path != null && meter != null)
            {
                System.IO.Directory.CreateDirectory(path);
                meter.Record(path, FilmFor, FilmRate);
                Debug.Log("NET SHIPROW joiner films her rowed off the pier: " + path);
            }
        }
    }

    static string FilmPath(string name)
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? System.IO.Path.Combine(args[i + 1], name) : null;
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        Debug.Log("NET SHIPROW host " + what);
    }
}
