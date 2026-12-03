// A test of the berth at the village dock's end with three players (B246, B255; tools/make/net.mjs <folder> 75 local dock --three), on every copy (-net-test-dock; NetSession adds it). All begin aboard the raft off the village. At 12 s the first joiner stands by the dock's bell and strikes it: a raft comes to the berth; at 16 s the second joiner strikes it while the berth is taken (flat, nothing comes) and at 22 s boards the raft at the berth and casts it off, making it theirs; at 42 s (by its own clock: the joiners came in 6 and 10 s after it) the host tows it 30 m off the dock's head and sails it on a beam reach; at 44 s the first joiner strikes again, the berth empty, and at 50 s boards the second raft and casts it off. At 58 s each says how often it heard the bell rung and flat. Every frame each copy keeps where it has each own raft; twice a second of the shared clock it logs a NET DOCK line for each: where, whether stowed, its post, resting and kinematic, its owner, and over that half second how far it went frame to frame against how far it ended from where it began, its largest step in one frame and how often it turned back (a flicker turns back often). With -net-film each copy pictures the dock at 26 s and films it, 40 pictures 0.1 s apart.
using System.Globalization;
using System.Text;
using Unity.Netcode;
using UnityEngine;

public class NetDockTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-dock", go => go.AddComponent<NetDockTest>());
    }

    public const float FirstStrike = 12f, SecondStrike = 16f, Boards = 22f, Tows = 42f, Pictured = 26f, StrikesAgain = 44f, BoardsAgain = 50f, Counted = 58f;

    double nextLog;
    bool counted;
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
        if (!host && me == 1 && step == 0 && GameClock.Time > FirstStrike)
        {
            step = 1;
            AtTheBell(s);
            DockBell.Instance?.Strike();
            Debug.Log("NET DOCK joiner1 strikes the bell");
        }
        if (!host && me == 2 && step == 0 && GameClock.Time > SecondStrike)
        {
            step = 1;
            AtTheBell(s);
            DockBell.Instance?.Strike();
            Debug.Log("NET DOCK joiner2 strikes the bell while the berth is taken");
        }
        if (!host && me == 2 && step == 1 && GameClock.Time > Boards)
        {
            step = 2;
            TakeFromTheBerth(s, own, "joiner2");
        }
        if (!host && me == 1 && step == 1 && GameClock.Time > StrikesAgain)
        {
            step = 2;
            AtTheBell(s);
            DockBell.Instance?.Strike();
            Debug.Log("NET DOCK joiner1 strikes the bell again, the berth empty");
        }
        if (!host && me == 1 && step == 2 && GameClock.Time > BoardsAgain)
        {
            step = 3;
            TakeFromTheBerth(s, own, "joiner1");
        }
        if (host && step == 0 && GameClock.Time > Tows)
        {
            step = 1;
            int i = TakenFromTheBerth(own);
            if (i < 0) { Debug.Log("NET DOCK the host: no raft taken from the berth to tow"); return; }
            var village = Village.Instance;
            var plan = IslandPlan.Home(village.seed);
            var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
            var raft = own.rafts[i];
            own.Lay(raft, village.DockHead + way * 30f, Quaternion.LookRotation(Vector3.Cross(way, Vector3.up), Vector3.up));
            if (theSky.Here) theSky.InScene.driveSea = false;
            var sea = theSea.InScene;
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
        if (host && step == 1 && GameClock.Time > Counted)
        {
            step = 2;
            var bell = DockBell.Instance;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET DOCK the host heard the bell rung {0} times and flat {1}; at the berth: {2}", bell != null ? bell.Rung : -1, bell != null ? bell.Flat : -1, own.AtBerth() != null ? own.AtBerth().name : "none"));
        }
        if (!host && step >= 2 && !counted && GameClock.Time > Counted)
        {
            counted = true;
            var bell = DockBell.Instance;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET DOCK {0} heard the bell rung {1} times and flat {2}", who, bell != null ? bell.Rung : -1, bell != null ? bell.Flat : -1));
        }
    }

    static void AtTheBell(Sailor s)
    {
        var bell = DockBell.Instance;
        var village = Village.Instance;
        if (bell == null || village == null) return;
        var plan = IslandPlan.Home(village.seed);
        var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
        var feet = bell.Bell - way * 1.1f;
        feet.y = 1.1f;
        s.Strand(feet, Quaternion.LookRotation(way).eulerAngles.y);
    }

    static void TakeFromTheBerth(Sailor s, OwnRafts own, string who)
    {
        var raft = own.AtBerth();
        if (raft == null) { Debug.Log("NET DOCK " + who + ": no raft at the berth to take"); return; }
        var village = Village.Instance;
        var plan = IslandPlan.Home(village.seed);
        var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
        s.Strand(village.DockHead - way * 0.5f + Vector3.up * 0.1f, Quaternion.LookRotation(way).eulerAngles.y);
        s.Board(raft);
        raft.Afloat.MakeFast(null, 0f);
        Debug.Log("NET DOCK " + who + " boards " + raft.name + " at the berth and casts it off");
    }

    static int TakenFromTheBerth(OwnRafts own)
    {
        for (int i = 0; i < own.rafts.Length; i++)
        {
            var r = own.rafts[i];
            if (r != null && !r.Stowed && r.Afloat.TiedTo == null && r.Crew.Count > 0 && own.Book.OwnerOf(i) != null && own.Book.OwnerOf(i) != OwnRafts.MyKey) return i;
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
                i + 1, p.x, p.y, p.z, r.Stowed ? 1 : 0, r.Afloat.TiedTo != null ? r.Afloat.TiedTo.Index : -1, r.Afloat.Resting ? 1 : 0, r.Body != null && r.Body.isKinematic ? 1 : 0, r.remote ? 1 : 0, r.Crew.Count,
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
