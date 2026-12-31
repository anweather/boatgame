// A test of the berth at the village dock's end with three players (B246, B255; tools/make/net.mjs <folder> 75 local dock --three), on every copy (-net-test-dock; NetSession adds it). All begin aboard the raft off the village. Each step follows on what its player sees, not on an hour of its copy's own clock, for the copies start as late as the machine lets them. They stay aboard together for 12 s from when the first joiner sees all three, so that their pennants can be set side by side in one wind; then it stands by the dock's bell and strikes it: a raft comes to the berth. The second joiner, having seen it there for 4 s, strikes while the berth is taken (flat, nothing comes), and 6 s later boards the raft and casts it off, making it theirs. The host, having seen it taken for 10 s, tows it 30 m off the dock's head and sails it on a beam reach. Once the first joiner has seen it over 20 m off for 2 s it strikes again, the berth empty, and 6 s later boards the second raft and casts it off. When a copy has seen both rafts taken for 8 s it says how often it heard the bell rung and flat, and 3 s after that the run is over. Every frame each copy keeps where it has each own raft; twice a second of the shared clock it logs a NET DOCK line for each: where, whether stowed, its post, resting and kinematic, its owner, and over that half second how far it went frame to frame against how far it ended from where it began, its largest step in one frame and how often it turned back (a flicker turns back often). With -net-film each copy pictures the dock once a raft has lain at the berth for 1 s and films it, 40 pictures 0.1 s apart.
using System.Globalization;
using System.Text;
using UnityEngine;

public class NetDockTest : NetRun
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun() => NetSession.RunWhenAsked("-net-test-dock", go => go.AddComponent<NetDockTest>());

    public const float FirstStrike = 12f, SecondStrike = 4f, Boards = 6f, Tows = 10f, Pictured = 1f, StrikesAgain = 2f, Counted = 8f, Over = 3f, TowedOff = 20f;

    public const int Players = 3;

    double nextLog;
    int step, ending;
    float seenSince = -1f, berthSince = -1f, bothSince = -1f, didAt;
    bool pictured;
    Vector3[] last, lastStep, began;
    float[] path, most;
    int[] turns;

    void LateUpdate()
    {
        using var cost = Cost.Of("NetDockTest.LateUpdate");
        var s = Sailor.Mine;
        var own = OwnRafts.Instance;
        if (!InSession || s == null || own == null || own.rafts.Length < 3) return;
        if (Net.IsServer && Net.ConnectedClientsIds.Count < Players) return;
        Track(own.rafts);
        bool host = Net.IsServer;
        ulong me = Net.LocalClientId;
        string who = Named(host) + me;
        if (GameClock.Time > 8f && Due(ref nextLog, EachHalfSecond))
        {
            Log(who, own);
        }
        Snap(s);
        if (SeenFor(ref berthSince, own.AtBerth() != null, Pictured) && !pictured)
        {
            pictured = true;
            Picture(who, s);
        }
        if (host)
        {
            NetSession.Instance.ReportsEvery = NetSession.PennantsEvery;
            HostTows(own);
        }
        else if (me == 1) FirstJoiner(s, own);
        else if (me == 2) SecondJoiner(s, own);
        Ends(own, who);
    }

    static bool SeenFor(ref float since, bool seen, float seconds)
    {
        if (!seen) since = -1f;
        else if (since < 0f) since = GameClock.Time;
        return seen && GameClock.Time - since >= seconds;
    }

    void Did()
    {
        step++;
        didAt = GameClock.Time;
        seenSince = -1f;
    }

    bool SinceThen(float seconds) => GameClock.Time - didAt >= seconds;

    static void Strikes(Sailor s, string what)
    {
        AtTheBell(s);
        DockBell.Instance?.Strike();
        Debug.Log("NET DOCK " + what);
    }

    void FirstJoiner(Sailor s, OwnRafts own)
    {
        if (step == 0 && SeenFor(ref seenSince, NetSailor.All.Count >= Players, FirstStrike))
        {
            Did();
            Strikes(s, "joiner1 strikes the bell");
        }
        else if (step == 1 && SeenFor(ref seenSince, own.AtBerth() == null && AnyTowedOff(own), StrikesAgain))
        {
            Did();
            Strikes(s, "joiner1 strikes the bell again, the berth empty");
        }
        else if (step == 2 && SinceThen(Boards))
        {
            Did();
            TakeFromTheBerth(s, own, "joiner1");
        }
    }

    void SecondJoiner(Sailor s, OwnRafts own)
    {
        if (step == 0 && SeenFor(ref seenSince, own.AtBerth() != null, SecondStrike))
        {
            Did();
            Strikes(s, "joiner2 strikes the bell while the berth is taken");
        }
        else if (step == 1 && SinceThen(Boards))
        {
            Did();
            TakeFromTheBerth(s, own, "joiner2");
        }
    }

    void HostTows(OwnRafts own)
    {
        if (step != 0 || !SeenFor(ref seenSince, TakenFromTheBerth(own) >= 0, Tows)) return;
        Did();
        TowOne(own);
    }

    void Ends(OwnRafts own, string who)
    {
        bool both = System.Array.FindAll(own.rafts, CastOff).Length >= 2;
        if (ending == 0 && SeenFor(ref bothSince, both, Counted))
        {
            ending = 1;
            var bell = DockBell.Instance;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET DOCK {0} heard the bell rung {1} times and flat {2}", who, bell != null ? bell.Rung : -1, bell != null ? bell.Flat : -1));
        }
        else if (ending == 1 && SeenFor(ref bothSince, both, Counted + Over))
        {
            ending = 2;
            Debug.Log("NET DOCK over");
        }
    }

    static bool CastOff(Boat raft) => raft != null && !raft.Stowed && raft.Afloat.TiedTo == null && raft.Crew.Count > 0;

    static bool AnyTowedOff(OwnRafts own)
    {
        var village = Village.Instance;
        return village != null && System.Array.Exists(own.rafts, r => CastOff(r) && Vector3.Distance(r.transform.position, village.DockHead) > TowedOff);
    }

    void TowOne(OwnRafts own)
    {
        int i = TakenFromTheBerth(own);
        var village = Village.Instance;
        var way = RunPlaces.Seaward(village.seed);
        var raft = own.rafts[i];
        raft.Afloat.LayAt(village.DockHead + way * 30f, Quaternion.LookRotation(Vector3.Cross(way, Vector3.up), Vector3.up));
        SetWind(theSky, theSea, 3f, new Vector2(way.x, way.z));
        RunBoats.Steer(raft, 90f);
        if (raft.Sail != null) raft.Sail.set = 1f;
        Debug.Log("NET DOCK the host tows " + raft.name + " 30 m off the dock's head and sails it on a beam reach, owner " + (own.Book.OwnerOf(i) ?? "none") + ", " + raft.Crew.Count + " aboard");
    }

    static void AtTheBell(Sailor s)
    {
        var bell = DockBell.Instance;
        var village = Village.Instance;
        if (bell == null || village == null) return;
        var way = RunPlaces.Seaward(village.seed);
        var feet = bell.Bell - way * 1.1f;
        feet.y = 1.1f;
        s.Strand(feet, Quaternion.LookRotation(way).eulerAngles.y);
    }

    static void TakeFromTheBerth(Sailor s, OwnRafts own, string who)
    {
        var raft = own.AtBerth();
        if (raft == null) { Debug.Log("NET DOCK " + who + ": no raft at the berth to take"); return; }
        var village = Village.Instance;
        var way = RunPlaces.Seaward(village.seed);
        s.Strand(village.DockHead - way * 0.5f + Vector3.up * 0.1f, Quaternion.LookRotation(way).eulerAngles.y);
        s.Board(raft);
        raft.Afloat.MakeFast(null, 0f);
        Debug.Log("NET DOCK " + who + " boards " + raft.name + " at the berth and casts it off");
    }

    static int TakenFromTheBerth(OwnRafts own)
    {
        for (int i = 0; i < own.rafts.Length; i++)
        {
            if (CastOff(own.rafts[i]) && own.Book.OwnerOf(i) != null && own.Book.OwnerOf(i) != OwnRafts.MyKey) return i;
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
        sb.Append(string.Format(inv, "NET DOCK clock={0:0.0} {1} on={2}", ToHalfSecond, who, Sailor.Mine.boat != null ? Sailor.Mine.boat.name.Replace(' ', '_') : "none"));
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
        var film = RunFilm.Folder;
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
}
