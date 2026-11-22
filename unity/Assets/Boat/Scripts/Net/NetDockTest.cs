// A test of the rafts moored at the village dock with three players (B246; tools/net.mjs <folder> 120 local dock --three), on every copy (-net-test-dock; NetSession adds it). All begin aboard the raft off the village. The host and the first joiner step onto the village dock at 9 and 13 s and there ask for a raft of their own, at 12 s and 16 s, as the playtest's players did; at 30 s the second joiner walks onto the dock, boards a raft still moored there and casts it off, making it theirs, and at 45 s the host tows it 30 m off the dock's head and sails it on a beam reach. Every frame each copy keeps where it has each own raft; twice a second of the shared clock it logs a NET DOCK line for each: where, whether stowed, its post, resting and kinematic, its owner, and over that half second how far it went frame to frame against how far it ended from where it began, its largest step in one frame and how often it turned back (a flicker turns back often). With -net-film each copy pictures the dock at 26 s and films it, 40 pictures 0.1 s apart.
using System.Globalization;
using System.Text;
using Unity.Netcode;
using UnityEngine;

public class NetDockTest : MonoBehaviour
{
    public const float HostAsks = 12f, JoinerAsks = 16f, Boards = 30f, Tows = 45f, Pictured = 26f;

    double nextLog;
    bool onDock;
    int step;
    bool pictured;
    Vector3[] last, lastStep, began;
    float[] path, most;
    int[] turns;

    NetworkManager Net => NetworkManager.Singleton;

    void LateUpdate()
    {
        using var cost = Cost.Of("NetDockTest.LateUpdate");
        var s = Sailor.Mine;
        var own = OwnRafts.Instance;
        if (Net == null || !Net.IsListening || s == null || own == null || own.rafts.Length < 3) return;
        if (Net.IsServer && Net.ConnectedClientsIds.Count < 3) return;
        Track(own.rafts);
        bool host = Net.IsServer;
        ulong me = Net.LocalClientId;
        string who = host ? "host" : "joiner" + me;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            Log(who, own);
        }
        Snap(s);
        if (!pictured && GameClock.Time > Pictured)
        {
            pictured = true;
            Picture(who, s);
        }
        if (step == 0 && (host || me == 1) && !onDock && GameClock.Time > (host ? HostAsks : JoinerAsks) - 3f)
        {
            onDock = true;
            OntoTheDock(s, host ? 0.9f : 0.5f);
        }
        if (host && step == 0 && GameClock.Time > HostAsks)
        {
            own.Ask();
            Debug.Log("NET DOCK the host asks for a raft of its own: aboard " + (s.boat != null ? s.boat.name : "none"));
            step = 1;
        }
        if (!host && me == 1 && step == 0 && GameClock.Time > JoinerAsks)
        {
            own.Ask();
            Debug.Log("NET DOCK joiner1 asks for a raft of its own");
            step = 1;
        }
        if (!host && me == 2 && step == 0 && GameClock.Time > Boards)
        {
            var raft = StillMoored(own);
            step = 1;
            if (raft == null) { Debug.Log("NET DOCK joiner2: no raft moored at the dock to take"); return; }
            var village = Village.Instance;
            var plan = IslandPlan.Home(village.seed);
            var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
            s.Strand(new Vector3(plan.dockFrom.x, 1.1f, plan.dockFrom.y) + way * (plan.dockLength * 0.7f), Quaternion.LookRotation(way).eulerAngles.y);
            s.Board(raft);
            raft.MakeFast(null, 0f);
            Debug.Log("NET DOCK joiner2 walks onto the dock, boards " + raft.name + " and casts it off");
        }
        if (host && step == 1 && GameClock.Time > Tows)
        {
            step = 2;
            int i = TakenFromTheDock(own);
            if (i < 0) { Debug.Log("NET DOCK the host: no raft taken from the dock to tow"); return; }
            var village = Village.Instance;
            var plan = IslandPlan.Home(village.seed);
            var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
            var raft = own.rafts[i];
            own.Lay(raft, village.DockHead + way * 30f, Quaternion.LookRotation(Vector3.Cross(way, Vector3.up), Vector3.up));
            if (Sky.Instance != null) Sky.Instance.driveSea = false;
            var sea = Sea.Instance;
            var w = sea.weather;
            w.windStrength = 3f;
            w.windToward = new Vector2(way.x, way.z);
            w.gusts = 0f;
            sea.weather = w;
            var pilot = raft.GetComponent<Autopilot>();
            if (pilot == null) pilot = raft.gameObject.AddComponent<Autopilot>();
            pilot.offWind = 90f;
            pilot.enabled = true;
            if (raft.Sail != null) raft.Sail.set = 1f;
            Debug.Log("NET DOCK the host tows " + raft.name + " 30 m off the dock's head and sails it on a beam reach, owner " + (own.Book.OwnerOf(i) ?? "none") + ", " + raft.Crew.Count + " aboard");
        }
    }

    static void OntoTheDock(Sailor s, float along)
    {
        var village = Village.Instance;
        if (village == null) return;
        var plan = IslandPlan.Home(village.seed);
        var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
        s.Strand(new Vector3(plan.dockFrom.x, 1.1f, plan.dockFrom.y) + way * (plan.dockLength * along), Quaternion.LookRotation(way).eulerAngles.y);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET DOCK {0} stands on the dock, {1:0}% along it", NetworkManager.Singleton.IsServer ? "the host" : "joiner" + NetworkManager.Singleton.LocalClientId, along * 100f));
    }

    static Boat StillMoored(OwnRafts own)
    {
        foreach (int i in OwnRaftPlan.Moored)
        {
            var r = own.rafts[i];
            if (r != null && !r.Stowed && r.TiedTo != null && r.Crew.Count == 0) return r;
        }
        return null;
    }

    static int TakenFromTheDock(OwnRafts own)
    {
        for (int k = OwnRaftPlan.Moored.Length - 1; k >= 0; k--)
        {
            int i = OwnRaftPlan.Moored[k];
            var r = own.rafts[i];
            if (r != null && !r.Stowed && r.TiedTo == null && r.Crew.Count > 0 && own.Book.OwnerOf(i) != null && own.Book.OwnerOf(i) != OwnRafts.MyKey) return i;
        }
        return -1;
    }

    void Track(Boat[] rafts)
    {
        int n = rafts.Length;
        if (last == null || last.Length != n)
        {
            last = new Vector3[n];
            lastStep = new Vector3[n];
            began = new Vector3[n];
            path = new float[n];
            most = new float[n];
            turns = new int[n];
            for (int i = 0; i < n; i++) last[i] = began[i] = rafts[i] != null ? rafts[i].transform.position : Vector3.zero;
            return;
        }
        for (int i = 0; i < n; i++)
        {
            if (rafts[i] == null) continue;
            var p = rafts[i].transform.position;
            var d = p - last[i];
            path[i] += d.magnitude;
            most[i] = Mathf.Max(most[i], d.magnitude);
            if (d.magnitude > 0.01f && lastStep[i].magnitude > 0.01f && Vector3.Dot(d, lastStep[i]) < 0f) turns[i]++;
            if (d.magnitude > 1e-5f) lastStep[i] = d;
            last[i] = p;
        }
    }

    void Log(string who, OwnRafts own)
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        sb.Append(string.Format(inv, "NET DOCK clock={0:0.0} {1} on={2}", System.Math.Round(GameClock.Now * 2.0) / 2.0, who, Sailor.Mine.boat != null ? Sailor.Mine.boat.name.Replace(' ', '_') : "none"));
        for (int i = 0; i < own.rafts.Length; i++)
        {
            var r = own.rafts[i];
            if (r == null) continue;
            var p = r.transform.position;
            sb.Append(string.Format(inv, " | raft{0} at=({1:0.00},{2:0.00},{3:0.00}) stowed={4} post={5} resting={6} kinematic={7} remote={8} crew={9} owner={10} path={11:0.000} net={12:0.000} most={13:0.000} turns={14}",
                i + 1, p.x, p.y, p.z, r.Stowed ? 1 : 0, r.TiedTo != null ? r.TiedTo.Index : -1, r.Resting ? 1 : 0, r.Body != null && r.Body.isKinematic ? 1 : 0, r.remote ? 1 : 0, r.Crew.Count,
                (own.Book.OwnerOf(i) ?? "none").Replace(' ', '_'), path[i], (p - began[i]).magnitude, most[i], turns[i]));
            path[i] = 0f;
            most[i] = 0f;
            turns[i] = 0;
            began[i] = p;
        }
        Debug.Log(sb.ToString());
    }

    string snapTo;
    float snapAt = -1f, lookBackAt = -1f;

    void Picture(string who, Sailor s)
    {
        var film = Film();
        var village = Village.Instance;
        if (film == null || village == null) return;
        var head = village.DockHead;
        s.TestLook(() => head);
        snapTo = System.IO.Path.Combine(film, who + "-sees-the-dock.png");
        snapAt = GameClock.Time + 1.5f;
    }

    public const int FilmFrames = 40;
    public const float FilmEvery = 0.1f;
    int filmed;

    void Snap(Sailor s)
    {
        if (snapAt > 0f && GameClock.Time > snapAt)
        {
            if (filmed == 0) Debug.Log("NET DOCK a picture: " + snapTo);
            ScreenCapture.CaptureScreenshot(filmed == 0 ? snapTo : snapTo.Replace(".png", "-" + filmed.ToString("00") + ".png"));
            filmed++;
            snapAt = filmed < FilmFrames ? GameClock.Time + FilmEvery : -1f;
            if (snapAt < 0f) lookBackAt = GameClock.Time + 0.5f;
        }
        if (lookBackAt > 0f && GameClock.Time > lookBackAt)
        {
            lookBackAt = -1f;
            s.TestLook(null);
        }
    }

    static string Film()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
