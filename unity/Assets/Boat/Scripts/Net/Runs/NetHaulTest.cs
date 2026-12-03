using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A test of hauling timber with two players (B152; tools/make/net.mjs <folder> 300 local haul), on both copies (-net-test-haul; NetSession adds it). Both begin aboard the raft; the host lays it off the forest island's landing. The host takes a timber log's lower end and the joiner its upper end, and the two carry it down the logs' slope into the cove's water and let it go; the host lays the raft by it, ties it astern and sails 500 m on the autopilot with the joiner aboard, then jumps the raft off the village's beach; the joiner swims to the log, casts it off by taking it and drags it ashore at the village alone. Twice a second of the shared clock each copy logs a NET HAUL line: the log's state, its holders and its place, the raft's place and this player's pace.
public class NetHaulTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterRun()
    {
        NetSession.RunWhenAsked("-net-test-haul", go => go.AddComponent<NetHaulTest>());
    }

    const int Log = Haul.FirstTimber;

    double nextLog;
    float stepAt;
    int step;
    Vector3 towFrom;
    bool pastFoot;
    string doing = "waiting";

    NetworkManager Net => NetworkManager.Singleton;

    static Boat Raft()
    {
        foreach (var b in Every<Boat>.All)
            if (b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    static Vector3 Flat(Vector3 d)
    {
        d.y = 0f;
        return d.normalized;
    }

    static float Yaw(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;

    static Vector3 W(IslandPlan plan, Vector2 p) => new(p.x, plan.Height(p), p.y);

    static void Ends(Loose x, out Vector3 low, out Vector3 high)
    {
        var a = x.transform.position - x.transform.forward * (Haul.TimberLength * 0.5f);
        var b = x.transform.position + x.transform.forward * (Haul.TimberLength * 0.5f);
        low = a.y < b.y ? a : b;
        high = a.y < b.y ? b : a;
    }

    void Update()
    {
        using var cost = Cost.Of("NetHaulTest.Update");
        var s = Sailor.Mine;
        var raft = Raft();
        var things = LooseThings.Instance;
        var village = Village.Instance;
        if (Net == null || !Net.IsListening || s == null || raft == null || things == null || village == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        var x = things.Find(Log);
        if (x == null) return;
        var plan = IslandPlan.Forest(village.seed);
        var t = plan.tall;
        if (GameClock.Now >= nextLog && GameClock.Time > 8f)
        {
            nextLog = System.Math.Floor(GameClock.Now * 2.0 + 1.0) / 2.0;
            var p = x.transform.position;
            var r = raft.transform.position;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HAUL clock={0:0.0} {1} log={2},{3},{4} at=({5:0.00},{6:0.00},{7:0.00}) raft=({8:0.0},{9:0.0}) pace={10:0.00} doing={11} me=({12:0.0},{13:0.0},{14:0.0}) swimming={15} sail={16:0.00} broken={17} speed={18:0.00} wind={19:0.0}", System.Math.Round(GameClock.Now * 2.0) / 2.0, host ? "host" : "joiner", x.State, x.State == LooseState.Held ? x.Who : -1, x.State == LooseState.Held ? x.Slot : -1, p.x, p.y, p.z, r.x, r.z, s.Hauls, doing.Replace(' ', '_'), s.transform.position.x, s.transform.position.y, s.transform.position.z, s.Swimming, raft.Sail.set, raft.Rig.MastBroken, raft.Body.linearVelocity.magnitude, theSea.Weather.windStrength));
        }
        if (GameClock.Time < stepAt) return;
        if (host) Host(s, raft, things, x, plan, t, village);
        else Joiner(s, raft, x, plan, t, village);
    }

    void Host(Sailor s, Boat raft, LooseThings things, Loose x, IslandPlan plan, TallLand t, Village village)
    {
        switch (step)
        {
            case 0:
                if (GameClock.Time < 14f) return;
                Lay(raft, new Vector3(t.landingWater.x, 0f, t.landingWater.y), Flat(W(plan, t.landing) - new Vector3(t.landingWater.x, 0f, t.landingWater.y)));
                Next(14f, "at the forest island");
                break;
            case 1:
                if (Islands.Instance == null || !Islands.Instance.Ready || ResinTree.All.Count == 0) return;
                {
                    Ends(x, out var low, out var high);
                    var d = Flat(low - high);
                    var at = low + d * 0.6f;
                    at.y = plan.Height(new Vector2(at.x, at.z));
                    s.Strand(at, Yaw(-d));
                    s.TestLook(() => low);
                }
                Next(1.5f, "at the lower end");
                break;
            case 2:
                s.TestClose(true);
                Next(1f, "takes the lower end");
                break;
            case 3:
                if (x.State != LooseState.Held || x.Slot < 0) return;
                Walk(s, () => Toward(s, plan, t));
                Next(2f, "carries it down with the joiner");
                break;
            case 4:
                {
                    var feet = s.transform.position;
                    bool deep = theSea.HeightAt(feet) - plan.Height(new Vector2(feet.x, feet.z)) > 0.7f;
                    if (!s.Swimming && !deep) return;
                }
                Next(3f, "in the water");
                break;
            case 5:
                s.TestMove(Vector2.zero);
                s.TestClose(false);
                Next(1f, "lets it go");
                break;
            case 6:
                if (x.State != LooseState.Free) return;
                Next(4f, "it floats");
                break;
            case 7:
                {
                    var d = Flat(x.transform.position - W(plan, t.landing));
                    Lay(raft, x.transform.position + d * 3.5f, d);
                }
                Next(1.5f, "lays the raft by it");
                break;
            case 8:
                s.Board(raft, raft.transform.position);
                s.TestLook(() => x.transform.position);
                Next(1f, "aboard, looks at it");
                break;
            case 9:
                s.TestClose(true);
                Next(1f, "ties it astern");
                break;
            case 10:
                s.TestClose(false);
                s.TestLook(() => null);
                if (x.State != LooseState.Towed) return;
                {
                    var outTo = Flat(new Vector3(t.landingWater.x - t.landing.x, 0f, t.landingWater.y - t.landing.y));
                    Lay(raft, new Vector3(t.landingWater.x, 0f, t.landingWater.y) + outTo * 200f, outTo);
                    var sky = theSky.InScene;
                    var sea = theSea.InScene;
                    sky.driveSea = false;
                    var w = sea.weather;
                    w.windStrength = 2.5f;
                    var off = Flat(raft.transform.position - W(plan, t.landing));
                    w.windToward = new Vector2(off.x, off.z);
                    sea.weather = w;
                    raft.Sail.set = 1f;
                    var pilot = raft.gameObject.AddComponent<Autopilot>();
                    pilot.offWind = 160f;
                    GameClock.SetMultiplier(4f);
                    towFrom = raft.transform.position;
                }
                Next(4f, "sails with it in tow");
                break;
            case 11:
                {
                    float gone = new Vector2(raft.transform.position.x - towFrom.x, raft.transform.position.z - towFrom.z).magnitude;
                    raft.Sail.set = 1f;
                    if (gone < 500f) return;
                    Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET HAUL host towed it {0:0} m, the log {1}", gone, x.State));
                    Destroy(raft.GetComponent<Autopilot>());
                    GameClock.SetMultiplier(1f);
                    raft.Sail.set = 0f;
                    theSky.InScene.driveSea = true;
                    Shore(village, out var beach, out var way, out _);
                    Lay(raft, village.DockHead + (beach - village.Hearth) + way * 25f, -way);
                }
                Next(3f, "jumps the raft off the village's beach");
                break;
            case 12:
                if (!things.Landed(x.Id)) return;
                Next(1f, "done: landed at the village");
                break;
        }
    }

    void Joiner(Sailor s, Boat raft, Loose x, IslandPlan plan, TallLand t, Village village)
    {
        switch (step)
        {
            case 0:
                if (x.State != LooseState.Held || x.Who == (int)Net.LocalClientId) return;
                {
                    Ends(x, out var low, out var high);
                    var d = Flat(high - low);
                    var at = high + d * 0.6f;
                    at.y = plan.Height(new Vector2(at.x, at.z));
                    s.Strand(at, Yaw(-d));
                    s.TestLook(() => high);
                }
                Next(1.5f, "at the upper end");
                break;
            case 1:
                s.TestClose(true);
                Next(1f, "lifts the upper end");
                break;
            case 2:
                if (x.State != LooseState.Held || x.Slot != (int)Net.LocalClientId && x.Who != (int)Net.LocalClientId) return;
                Walk(s, () => Toward(s, plan, t));
                Next(2f, "carries it down with the host");
                break;
            case 3:
                if (x.State == LooseState.Held && x.Slot >= 0) return;
                Next(2f, "the host let go");
                break;
            case 4:
                s.TestMove(Vector2.zero);
                s.TestClose(false);
                Next(1f, "lets it go");
                break;
            case 5:
                if (x.State != LooseState.Towed) return;
                Next(2f, "it is towed");
                break;
            case 6:
                s.Board(raft, raft.transform.TransformPoint(new Vector3(0f, 0f, 0.6f)));
                Next(2f, "aboard");
                break;
            case 7:
                if ((raft.transform.position - village.DockHead).magnitude > 150f || x.State != LooseState.Towed) return;
                Next(4f, "off the village");
                break;
            case 8:
                {
                    var near = x.transform.position;
                    var to = Flat(village.Hearth - near);
                    var at = near - to * 0.5f + Vector3.Cross(Vector3.up, to) * 0.6f;
                    var sea = theSea;
                    s.Strand(new Vector3(at.x, sea.HeightAt(at) - 0.6f, at.z), Yaw(to));
                    s.TestLook(() => x.transform.position);
                }
                Next(1f, "swims to the log");
                break;
            case 9:
                s.TestClose(true);
                Next(1f, "casts it off and takes it");
                break;
            case 10:
                if (x.State != LooseState.Held) return;
                Shore(village, out var beach, out _, out _);
                Walk(s, () => beach);
                Next(2f, "drags it ashore");
                break;
            case 11:
                {
                    var p = x.transform.position;
                    if (!(p.y > theSea.HeightAt(p) + 1.2f && Vector3.Distance(p, village.Hearth) < 50f)) return;
                }
                s.TestMove(Vector2.zero);
                s.TestClose(false);
                Next(2f, "lets it go at the village");
                break;
            case 12:
                Next(1f, "done");
                break;
        }
    }

    Vector3 Toward(Sailor s, IslandPlan plan, TallLand t)
    {
        var foot = W(plan, t.logFoot);
        if (new Vector2(foot.x - s.transform.position.x, foot.z - s.transform.position.z).magnitude < 4f) pastFoot = true;
        var to = pastFoot ? W(plan, t.landingWater) - Vector3.up * 3f : foot;
        return to + Vector3.up * 1.2f;
    }

    static void Walk(Sailor s, System.Func<Vector3> to)
    {
        s.TestLookAndHold(() => to());
        s.TestMove(new Vector2(0f, 1f));
    }

    static void Shore(Village village, out Vector3 beach, out Vector3 way, out Vector3 side)
    {
        var home = IslandPlan.Home(village.seed);
        way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        side = Vector3.Cross(Vector3.up, way);
        beach = village.Hearth + side * 22f;
    }

    static void Lay(Boat raft, Vector3 at, Vector3 facing)
    {
        var sea = SeaInScene.Handed;
        at = raft.Afloat.Floating(sea, at);
        var turn = raft.Afloat.Level(sea, at, Quaternion.LookRotation(facing, Vector3.up));
        raft.Afloat.MakeFast(null, 0f);
        raft.Anchor.Stow();
        raft.Body.position = at;
        raft.Body.rotation = turn;
        raft.transform.SetPositionAndRotation(at, turn);
        raft.Body.linearVelocity = raft.Body.angularVelocity = Vector3.zero;
        raft.Afloat.LayOnSeaAgain();
        if (raft.TryGetComponent(out NetBoat shared)) shared.Jump(at, turn);
    }

    void Next(float seconds, string what)
    {
        step++;
        stepAt = GameClock.Time + seconds;
        doing = what;
        Debug.Log("NET HAUL " + (Net.IsServer ? "host" : "joiner") + " " + what);
    }
}
