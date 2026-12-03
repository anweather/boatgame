// A test of a raft of one's own with two players (B182; tools/make/net.mjs <folder> 1000 local own), on both copies (-net-test-own; NetSession adds it). Both begin aboard the raft off the village; the host asks for a raft of its own, then the joiner for one (its ask goes to the host). The host sets a fresh wind by hand, hurries the game twice over and sails both rafts on opposite beam reaches (Autopilot) until they are 1 km apart, each player aboard their own, then back until they meet. Twice a second of the shared clock each copy logs a NET OWN line: where it has each own raft and who is aboard what; each saves a picture of the other's raft when they are 70 m apart. Moored (B215, B255; net.mjs ... moored, -net-test-moored): the host stays aboard the raft and the joiner strikes the dock's bell, walks onto the dock, boards the raft it brought to the berth and casts it off, making it theirs; sailed apart and back as before, then the host saves and loads with both aboard.
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

public class NetOwnRaftTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-own", go => go.AddComponent<NetOwnRaftTest>());
        NetSession.RunWhenAsked("-net-test-moored", go => go.AddComponent<NetOwnRaftTest>().moored = true);
    }

    public const float Apart = 1000f, MooredApart = 400f, Met = 60f, PictureAt = 70f, Wind = 3f, Times = 2f;

    public bool moored;
    bool struck;
    float savedAt = -1f, loadedAt = -1f;
    Vector3 hostStood, joinerStood;

    double nextLog;
    int step;
    float closest = float.MaxValue;
    bool pictured;
    float pictureAt = -1f;

    NetworkManager Net => NetworkManager.Singleton;

    void Update()
    {
        using var cost = Cost.Of("NetOwnRaftTest.Update");
        var s = Sailor.Mine;
        var own = OwnRafts.Instance;
        if (Net == null || !Net.IsListening || s == null || own == null || own.rafts.Length < 2 || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        Boat a = moored ? TheRaft() : own.rafts[0], b = moored ? own.rafts[0] : own.rafts[1];
        if (a == null) return;
        float apart = Vector3.Distance(Flat(a.transform.position), Flat(b.transform.position));
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            var p = a.transform.position;
            var q = b.transform.position;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET OWN clock={0:0.0} {1} a=({2:0.00},{3:0.00},{4:0.00}) b=({5:0.00},{6:0.00},{7:0.00}) shown={8}{9} apart={10:0.0} on={11} times={12:0.0}",
                System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", p.x, p.y, p.z, q.x, q.y, q.z, a.Stowed ? 0 : 1, b.Stowed ? 0 : 1, apart, s.boat != null ? s.boat.name.Replace(' ', '_') : "none", GameClock.Multiplier));
        }
        if (moored && step == 0)
        {
            if (host && b.Afloat.TiedTo == null && b.Crew.Count > 0) step = 1;
            if (host || GameClock.Time < 18f) return;
            var village = Village.Instance;
            if (village == null || DockBell.Instance == null) return;
            if (b.Stowed || b.Afloat.TiedTo == null)
            {
                if (!struck)
                {
                    struck = true;
                    DockBell.Instance.Strike();
                    Debug.Log("NET OWN the joiner strikes the dock's bell");
                }
                return;
            }
            var plan = IslandPlan.Home(village.seed);
            var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
            s.Strand(new Vector3(plan.dockFrom.x, 1.1f, plan.dockFrom.y) + way * (plan.dockLength * 0.7f), Quaternion.LookRotation(way).eulerAngles.y);
            s.Board(b);
            b.Afloat.MakeFast(null, 0f);
            Debug.Log("NET OWN the joiner walks onto the dock, boards " + b.name + ", brought by the bell, and casts it off");
            step = 1;
            return;
        }
        if (step == 0 && host && GameClock.Time > 12f)
        {
            own.Ask();
            Debug.Log("NET OWN the host asks: aboard " + (s.boat != null ? s.boat.name : "none"));
            step = 1;
            return;
        }
        if (step == 0 && !host && GameClock.Time > 18f)
        {
            own.Ask();
            Debug.Log("NET OWN the joiner asks");
            step = 1;
            return;
        }
        if (!pictured && pictureAt < 0f && step >= 1 && !a.Stowed && !b.Stowed && apart > PictureAt && apart < PictureAt + 60f && s.boat != null)
        {
            var theirs = s.boat == a ? b : a;
            s.TestLook(() => theirs.transform.position + Vector3.up * 1.2f);
            pictureAt = GameClock.Time + 2f;
        }
        if (!pictured && pictureAt > 0f && GameClock.Time > pictureAt)
        {
            pictured = true;
            string name = host ? "host-sees-the-joiners-raft" : "joiner-sees-the-hosts-raft";
            var film = Film();
            if (film != null) ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(film, name + ".png"));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET OWN a picture: {0}, {1:0} m apart{2}", name, apart, film != null ? "" : " (no film folder)"));
            s.TestLook(null);
        }
        if (!host) return;
        if (step == 1 && GameClock.Time > 28f && !a.Stowed && !b.Stowed && own.Book.OwnerOf(own.IndexOf(b)) != null && (moored || own.Book.OwnerOf(0) != null))
        {
            if (theSky.Here) theSky.InScene.driveSea = false;
            var sea = theSea.InScene;
            var w = sea.weather;
            w.windStrength = Wind;
            w.windToward = new Vector2(0f, -1f);
            w.gusts = 0f;
            sea.weather = w;
            if (moored)
            {
                var village = Village.Instance;
                var plan = IslandPlan.Home(village.seed);
                var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
                own.Lay(b, village.DockHead + way * 30f, Quaternion.LookRotation(way, Vector3.up));
                Debug.Log("NET OWN the host tows the joiner's raft clear of the dock, 30 m off its head");
            }
            Sail(a, 90f);
            Sail(b, -90f);
            GameClock.SetMultiplier(Times);
            Debug.Log("NET OWN the host sails both apart on beam reaches, the wind by hand, the game twice over");
            step = 2;
            return;
        }
        if (step == 2 && apart > (moored ? MooredApart : Apart))
        {
            Sail(a, -90f);
            Sail(b, 90f);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET OWN {0:0} m apart: back together", apart));
            step = 3;
            return;
        }
        if (step == 3)
        {
            closest = Mathf.Min(closest, apart);
            if (moored && apart > MooredApart * 2f)
            {
                var beside = a.transform.position + a.transform.right * 40f;
                own.Lay(b, new Vector3(beside.x, 0f, beside.z), a.transform.rotation);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET OWN {0:0} m apart and opening: the host lays the joiner's raft 40 m beside the raft (the autopilot does not sail them back)", apart));
                return;
            }
            if (apart < Met || closest < 3f * Met && apart > closest + 20f)
            {
                Stop(a);
                Stop(b);
                GameClock.SetMultiplier(1f);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET OWN met again, {0:0} m apart (closest {1:0} m)", apart, closest));
                step = 4;
                savedAt = GameClock.Time + 5f;
            }
        }
        if (moored && step == 4 && GameClock.Time > savedAt)
        {
            FindFirstObjectByType<PauseMenu>().SaveNow();
            hostStood = s.Feet;
            joinerStood = Joiner() != null ? Joiner().Place : Vector3.zero;
            Debug.Log("NET OWN the host saves: " + Who(a, b));
            step = 5;
            loadedAt = GameClock.Time + 5f;
            return;
        }
        if (moored && step == 5 && GameClock.Time > loadedAt)
        {
            FindFirstObjectByType<PauseMenu>().LoadNow();
            Debug.Log("NET OWN the host loads");
            step = 6;
            loadedAt = GameClock.Time + 6f;
            return;
        }
        if (moored && step == 6 && GameClock.Time > loadedAt)
        {
            Debug.Log("NET OWN after the load: " + Who(a, b));
            var j = Joiner();
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET OWN back aboard: the host on {0}, {1:0.00} m from where it stood; the joiner on {2}, {3:0.00} m from where it stood",
                s.boat != null ? s.boat.name : "none", s.boat != null ? (s.Feet - hostStood).magnitude : -1f,
                j != null && j.OnBoat != null ? j.OnBoat.name : "none", j != null && j.OnBoat != null ? (j.Place - joinerStood).magnitude : -1f));
            step = 7;
        }
    }

    static string Who(Boat a, Boat b) => $"{a.name} has {a.Crew.Count} aboard, {b.name} {b.Crew.Count}, its owner {OwnRafts.Instance.Book.OwnerOf(OwnRafts.Instance.IndexOf(b)) ?? "none"}";

    static NetSailor Joiner()
    {
        foreach (var o in NetSailor.All) if (o != null && !o.IsOwner) return o;
        return null;
    }

    static Boat TheRaft()
    {
        foreach (var b in Every<Boat>.All) if (b.IsTheRaft) return b;
        return null;
    }

    static Vector3 Flat(Vector3 p) => new(p.x, 0f, p.z);

    static void Sail(Boat raft, float offWind)
    {
        var pilot = raft.GetComponent<Autopilot>();
        if (pilot == null) pilot = raft.gameObject.AddComponent<Autopilot>();
        pilot.offWind = offWind;
        pilot.enabled = true;
        if (raft.Sail != null) raft.Sail.set = 1f;
    }

    static void Stop(Boat raft)
    {
        var pilot = raft.GetComponent<Autopilot>();
        if (pilot != null) pilot.enabled = false;
        raft.steer = 0f;
        if (raft.Sail != null) raft.Sail.set = 0f;
    }

    static string Film()
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, "-net-film");
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
