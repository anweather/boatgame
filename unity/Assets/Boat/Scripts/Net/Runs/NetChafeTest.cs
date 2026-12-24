using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// A chafed sheet in play on both machines (B512; tools/make/net.mjs <folder> 150 local chafe), on both copies (-net-test-chafe): the host lays the raft on the sea under her Off metres off the village's dock on a beam reach under her autopilot, both aboard, and SettlesFor seconds later, once she rides the waves (set down flat and hauled hard at once she could heel past 40 degrees and throw both players off, and an unmanned sail spills: #1494), sets her sail and hauls its sheet hard (the autopilot trims nothing); the wind set by hand to Wind (a fresh breeze) with no gusts, and lays her sheet worn to Worn as a save would bring it (ChafedSheets.Load), so it frays in seconds, not in ten minutes. The chance book's own bags (ChanceBook.Bags, the -chance-bag experiment's hook) give the chafed line Hurried times its odds on both machines, so a frayed line loaded over half its strength parts at its first draw (at Hurried 3 the moment passed unparted in two runs of four, the load dipping under half); no rule of play is changed. KnotsAfter seconds after the joiner sees it parted, the joiner stands by the sheet's end where it is made fast, looks at it and closes an empty hand, which knots it on the host (Shared.Send.KnotLine); if the line is still parted HandTries seconds later it says the hand did not knot it and knots it by ChafedSheets.Knot, so the network's half is still tried. Each machine logs NET CHAFE: the line frayed, parted and whole again as it sees them, by the shared clock, and every Every seconds its wear, whether it is parted, the sail's SheetParted and its push; reports.chafe sets them side by side. With -net-test-chafe-far as well (local chafefar, 200 s, #1579) the raft is laid FarOff off with the joiner alone aboard and the host stays on the dock, so the joiner's machine runs her, steers and hauls, and the host wears her sheet by the pull it is told.
public class NetChafeTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    static readonly bool Far = CommandLine.Has("-net-test-chafe-far");
    static float Out => Far ? FarOff : Off;

    public const float Off = 400f, FarOff = 3200f, Wind = 2.25f, Worn = 0.97f, Hurried = 12f, Every = 1f;
    public const double SettlesFor = 3.0, KnotsAfter = 6.0, Closes = 1.5, Opens = 1.0, HandTries = 8.0;

    static readonly System.Func<ChanceKind, ChanceBag> Hurry = kind => kind == ChanceKind.ChafedLine ? new ChanceBag(Hurried, 0f) : new ChanceBag(1f, 0f);

    NetworkManager Net => NetworkManager.Singleton;
    bool laid, set, wasFrayed, wasParted, tried;
    double laidAt = double.NaN, partedAt = double.NaN, lookedAt = double.NaN, closedAt = double.NaN, nextLog = double.NaN;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register() => NetSession.RunWhenAsked("-net-test-chafe", go => go.AddComponent<NetChafeTest>());

    void Update()
    {
        using var cost = Cost.Of("NetChafeTest.Update");
        if (Net == null || !Net.IsListening) return;
        Boat raft = null;
        foreach (var b in Every<Boat>.All) if (b != null && b.IsTheRaft && !b.Stowed) raft = b;
        if (raft == null) return;
        var book = ChancesInPlay.Book;
        if (book != null && book.Bags != Hurry) book.Bags = Hurry;
        bool host = Net.IsServer;
        if (host) Lead(raft);
        else if (Far) Sails(raft);
        Watch(host, raft);
        if (!host) Knot(raft);
    }

    void Lead(Boat raft)
    {
        if (!laid) Lay(raft);
        else if (!set && GameClock.World - laidAt >= SettlesFor && raft.remote == Far) Set(raft);
    }

    void Sails(Boat raft)
    {
        var village = Village.Instance;
        if (raft.remote || village == null || !theSea.Here) return;
        if (!laid)
        {
            if ((raft.transform.position - village.DockHead).magnitude < FarOff * 0.8f) return;
            laid = true;
            laidAt = GameClock.World;
            Steady(raft, ToSea(village));
        }
        else if (!set && GameClock.World - laidAt >= SettlesFor)
        {
            set = true;
            Haul(raft);
        }
    }

    static Vector3 ToSea(Village village)
    {
        var plan = IslandPlan.Home(village.seed);
        return new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
    }

    void Lay(Boat raft)
    {
        var c = Castaway.Instance;
        var village = Village.Instance;
        if (c == null || village == null || Sailor.Mine == null || Net.ConnectedClientsIds.Count < 2 || !theSea.Here) return;
        laid = true;
        laidAt = GameClock.World;
        var toSea = ToSea(village);
        var on = raft.Afloat.Floating(theSea, village.DockHead + toSea * Out);
        c.Place(raft, on, raft.Afloat.Level(theSea, on, Quaternion.LookRotation(Vector3.Cross(toSea, Vector3.up), Vector3.up)));
        raft.Afloat.LayOnSeaAgain();
        if (Far) Sailor.Mine.Strand(village.DockHead + Vector3.up * 0.2f, 0f);
        else Steady(raft, toSea);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHAFE the host puts the raft on the sea {0:0} m off the dock, {1} aboard, her sail down while she settles, at world={2:0.0}", Out, Far ? "the joiner alone" : "both", GameClock.World));
    }

    void Steady(Boat raft, Vector3 toSea)
    {
        var sea = theSea.InScene;
        if (theSky.Here) theSky.InScene.driveSea = false;
        var w = sea.weather;
        w.windStrength = Wind;
        w.windToward = new Vector2(toSea.x, toSea.z);
        w.gusts = 0f;
        sea.weather = w;
        var pilot = raft.GetComponent<Autopilot>();
        if (pilot == null) pilot = raft.gameObject.AddComponent<Autopilot>();
        pilot.offWind = 90f;
        pilot.trim = false;
        pilot.enabled = true;
    }

    static void Haul(Boat raft)
    {
        var sail = raft.SailOf(0);
        sail.set = 1f;
        sail.sheet = sail.minBoom;
    }

    void Set(Boat raft)
    {
        set = true;
        if (!Far) Haul(raft);
        ChafedSheets.Load(new List<ChafeSaved> { new() { boat = raft.name, mast = 0, chafe = Worn } });
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHAFE the host lays the raft {0:0} m off the dock on a beam reach, {5} aboard, her sail set and its sheet hauled hard {1:0} s after she was laid, the wind set by hand to {2:0.00}, her sheet worn to {3:0.00} as a save brings it, at world={4:0.0}", Out, SettlesFor, Wind, Worn, GameClock.World, Far ? "the joiner alone" : "both"));
    }

    void Watch(bool host, Boat raft)
    {
        var lines = ChafedSheets.Lines;
        bool frayed = lines.Frayed(raft.name, 0), parted = lines.Parted(raft.name, 0);
        if (frayed && !wasFrayed) Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHAFE {0} frayed {1} sheet 0 world={2:0.00}", Who(host), raft.name, GameClock.World));
        if (parted && !wasParted)
        {
            partedAt = GameClock.World;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHAFE {0} parted {1} sheet 0 world={2:0.00}", Who(host), raft.name, GameClock.World));
        }
        if (!parted && wasParted) Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHAFE {0} whole {1} sheet 0 world={2:0.00}", Who(host), raft.name, GameClock.World));
        wasFrayed = frayed;
        wasParted = parted;
        if (!double.IsNaN(nextLog) && GameClock.World < nextLog) return;
        nextLog = System.Math.Floor(GameClock.World / Every) * Every + Every;
        var line = lines.Find(raft.name, 0);
        var sail = raft.SailOf(0);
        var book = ChancesInPlay.Book;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHAFE {0} world={1:0.0} chafe={2:0.000} frayed={3} parted={4} sheetParted={5} knots={6} crew={13} push={7:0} straining={8} remote={9} load={10:0.00} waiting={11} quietUntil={12:0.0}",
            Who(host), GameClock.World, line != null ? line.Chafe : 0f, frayed ? 1 : 0, parted ? 1 : 0, sail != null && sail.SheetParted ? 1 : 0, line != null ? line.Knots : 0,
            sail != null ? sail.Force.magnitude : 0f, lines.Straining(book, raft.name, 0) ? 1 : 0, raft.remote ? 1 : 0,
            line != null && sail != null ? line.Load(sail.Force.magnitude) : 0f, book != null && book.IsWaiting ? book.Waiting.Kind.ToString() : "none", book != null ? book.Shared.quietUntil : 0.0, raft.Crew.Count));
    }

    void Knot(Boat raft)
    {
        var s = Sailor.Mine;
        if (s == null || double.IsNaN(partedAt) || tried) return;
        double now = GameClock.World;
        if (double.IsNaN(lookedAt))
        {
            if (now - partedAt < KnotsAfter || !wasParted) return;
            if (raft.Rig.SheetMadeFast(0) is not Vector3 end)
            {
                Debug.Log("NET CHAFE joiner: FAIL, the parted sheet has no end made fast to knot");
                tried = true;
                return;
            }
            lookedAt = now;
            var local = raft.transform.InverseTransformPoint(end);
            s.Board(raft, raft.transform.TransformPoint(new Vector3(local.x * 0.5f, 0f, local.z * 0.6f)));
            s.TestMove(Vector2.zero);
            s.TestLook(() => raft.Rig.SheetMadeFast(0));
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHAFE joiner stands by the parted sheet's end and looks at it, world={0:0.00}", now));
            return;
        }
        if (double.IsNaN(closedAt))
        {
            if (now - lookedAt < Closes) return;
            closedAt = now;
            var cam = Camera.main;
            var end = raft.Rig.SheetMadeFast(0);
            float off = cam != null && end.HasValue ? (end.Value - cam.transform.position).magnitude : -1f;
            float angle = cam != null && end.HasValue ? Vector3.Angle(cam.transform.forward, end.Value - cam.transform.position) : -1f;
            s.TestClose(true);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHAFE joiner closes an empty hand ({0}) on the parted sheet's end {1:0.00} m off, {2:0.0} degrees from its look, world={3:0.00}", s.HandsEmpty ? "empty" : "NOT empty", off, angle, now));
            return;
        }
        if (now - closedAt >= Opens) s.TestClose(false);
        if (!wasParted)
        {
            tried = true;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHAFE joiner: the hand knotted it, world={0:0.00}", now));
            return;
        }
        if (now - closedAt < HandTries) return;
        tried = true;
        s.TestClose(false);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET CHAFE joiner: FAIL, the hand did NOT knot it in {0:0} s; knotting by ChafedSheets.Knot to try the network, world={1:0.00}", HandTries, now));
        ChafedSheets.Knot(raft.name, 0);
    }

    static string Who(bool host) => host ? "host" : "joiner";
}
