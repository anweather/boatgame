using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// Lightning on the mast in play on both machines (B511; tools/make/net.mjs <folder> 240 local mastlightning), on both copies (-net-test-mast-lightning): the host moves the shared clock to the far run's great storm of seed 1 (NetFarTest) and lays the ship at her mooring, both board her and the host sets her sails there, out of any storm, for LaysAfter seconds; then, at the start of a spell of the clock (MastLightning.Spell), the host lays her Off metres from the heart of the storm flashing most within StormWithin of NetFarTest.StormPlace, her sails set and their sheets eased so she lies there, the sea's wind set by hand to Wind so the sea is never a great storm's and no freak wave's moment takes the one chance book first. The chance book's own bags (ChanceBook.Bags, the -chance-bag experiment's hook) give lightning Hurried times its odds on both machines, so a strike follows the first glow's first draw; no rule of play is changed. Each machine logs NET MASTGLOW: the glow coming and going and every strike down a mast as they happen, by the shared clock, and every Every seconds the flash near the ship, what glows and how bright; reports.mastLightning sets them side by side.
public class NetMastLightningTest : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float Off = 600f, StormWithin = 10000f, Wind = 2f, Hurried = 12f, Every = 2f;
    public const double LaysAfter = 20.0, SpellStartWithin = 2.0, LitStep = 300.0, LitWithin = 2.0 * 86400.0;
    public const int LitAround = 1;
    public const float LitApart = 40000f, LitFrom = 0.2f, GlowsFrom = MastLightning.GlowFrom * MastLightning.FlashFull * 1.2f;

    static readonly System.Func<ChanceKind, ChanceBag> Hurry = kind => kind == ChanceKind.Lightning ? new ChanceBag(Hurried, 0f) : new ChanceBag(1f, 0f);

    readonly WeatherCells.Systems systems = new();
    NetworkManager Net => NetworkManager.Singleton;
    bool moved, boarded, laid;
    double sailsSetAt = double.NaN, nextLog = double.NaN;
    string glowing = "none";
    int bolts;
    float flash;
    Vector2 litNear = new(NetFarTest.StormPlace.x, NetFarTest.StormPlace.z);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register() => NetSession.RunWhenAsked("-net-test-mast-lightning", go => go.AddComponent<NetMastLightningTest>());

    void Update()
    {
        using var cost = Cost.Of("NetMastLightningTest.Update");
        var s = Sailor.Mine;
        var berth = OwnRafts.Instance;
        if (Net == null || !Net.IsListening || s == null || berth == null || berth.ship == null || Net.IsServer && Net.ConnectedClientsIds.Count < 2) return;
        bool host = Net.IsServer;
        var ship = berth.ship;
        var book = ChancesInPlay.Book;
        if (book != null && book.Bags != Hurry) book.Bags = Hurry;
        if (host && !moved && GameClock.Time > 12f)
        {
            moved = true;
            double from = NetFarTest.StormOverhead + NetFarTest.Ripened;
            double lit = Lit(from, out float litFlash);
            if (double.IsNaN(lit)) Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MASTGLOW FAIL no storm within {0:0} m of the nine places round the far run's flashes at {1:0.00} or more in the {2:0} h from {3:0.0} s, the brightest {4:0.00}", StormWithin, GlowsFrom, LitWithin / 3600.0, from, litFlash));
            GameClock.MoveWorldTo(double.IsNaN(lit) ? from : lit);
            berth.LayShip();
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MASTGLOW the host moves the world's clock to {0:0.0} s, the first from {1:0.0} s a storm within 50 km of the far run's place flashes at {2:0.00}, at ({3:0}, {4:0}), and lays the ship at her mooring", GameClock.World, from, litFlash, litNear.x, litNear.y));
            return;
        }
        if (!boarded && !ship.Stowed && (!host || moved) && GameClock.Time > (host ? 16f : 22f))
        {
            boarded = true;
            s.Board(ship, ship.transform.TransformPoint(ShipPlan.Helm + new Vector3(host ? -1f : 1f, 0f, 2f)));
            s.TestMove(Vector2.zero);
            Debug.Log($"NET MASTGLOW {Who(host)} boards the ship");
            return;
        }
        if (!boarded) return;
        if (host) Lead(ship);
        Watch(host, ship);
    }

    double Lit(double from, out float flashOf)
    {
        flashOf = 0f;
        var sky = theSky.InScene;
        if (sky == null) return double.NaN;
        var pace = Pace.Settings;
        var far = new Vector2(NetFarTest.StormPlace.x, NetFarTest.StormPlace.z);
        double brightest = double.NaN;
        var brightestAt = far;
        for (double t = from; t < from + LitWithin; t += LitStep)
            for (int a = -LitAround; a <= LitAround; a++)
                for (int b = -LitAround; b <= LitAround; b++)
                {
                    var centre = far + new Vector2(a, b) * LitApart;
                    WeatherCells.Now(sky.seed, pace.Weather(t), pace, centre, systems, MastLightningInPlay.GatherWithin, sky.HourShift);
                    for (int i = 0; systems.sites != null && i < Storms.Count(systems); i++)
                    {
                        var site = systems.sites[i];
                        if ((site.at - centre).magnitude >= StormWithin || site.flash <= flashOf) continue;
                        flashOf = site.flash;
                        brightest = t;
                        brightestAt = site.at;
                        if (site.flash >= LitFrom)
                        {
                            litNear = site.at;
                            return t;
                        }
                    }
                }
        litNear = brightestAt;
        return flashOf >= GlowsFrom ? brightest : double.NaN;
    }

    void Lead(Boat ship)
    {
        if (double.IsNaN(sailsSetAt) && ship.Crew.Count >= 2)
        {
            sailsSetAt = GameClock.World;
            ship.SetSails(1f);
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MASTGLOW the host sets the ship's sails at her mooring, out of any storm, at world={0:0.0}", sailsSetAt));
        }
        if (laid || double.IsNaN(sailsSetAt) || GameClock.World - sailsSetAt < LaysAfter) return;
        double intoSpell = GameClock.World - System.Math.Floor(GameClock.World / MastLightning.Spell) * MastLightning.Spell;
        if (intoSpell < 0.5 || intoSpell > SpellStartWithin + 0.5) return;
        laid = true;
        var sky = theSky.InScene;
        var c = Castaway.Instance;
        if (sky == null || c == null || !theSea.Here)
        {
            Debug.Log("NET MASTGLOW FAIL the host has no sky, sea or castaway to lay the ship by");
            return;
        }
        var pace = Pace.Settings;
        var near = litNear;
        WeatherCells.Now(sky.seed, pace.Weather(GameClock.World), pace, near, systems, MastLightningInPlay.GatherWithin, sky.HourShift);
        int best = -1;
        float most = 0f;
        for (int i = 0; systems.sites != null && i < Storms.Count(systems); i++)
        {
            var site = systems.sites[i];
            if (site.flash > most && (site.at - near).magnitude < StormWithin)
            {
                most = site.flash;
                best = i;
            }
        }
        if (best < 0)
        {
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MASTGLOW FAIL no storm flashes within {0:0} m of ({1:0}, {2:0}) at world={3:0.0}: the weather has changed", StormWithin, near.x, near.y, GameClock.World));
            return;
        }
        var heart = systems.sites[best].at;
        var away = near - heart;
        away = away.sqrMagnitude > 1f ? away.normalized : Vector2.up;
        var spot = heart + away * Off;
        var at = new Vector3(spot.x, theSea.Level + 0.3f, spot.y);
        theSky.InScene.driveSea = false;
        var sea = theSea.InScene;
        var w = sea.weather;
        w.windStrength = Wind;
        w.windToward = -away;
        w.gusts = 0f;
        sea.weather = w;
        c.Place(ship, at, Quaternion.LookRotation(new Vector3(away.x, 0f, away.y), Vector3.up));
        ship.SetSails(1f);
        for (int m = 0; m < ship.MastCount; m++) ship.SailOf(m).sheet = ship.SailOf(m).maxBoom;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MASTGLOW the host lays the ship {0:0} m off a {1} storm's heart at ({2:0}, {3:0}), its flash {4:0.00}, at world={5:0.0}; her sails set, their sheets eased, the wind set by hand to {6:0.0}",
            Off, Storms.Kind(systems.sites[best].size), heart.x, heart.y, most, GameClock.World, Wind));
    }

    void Watch(bool host, Boat ship)
    {
        var mast = MastLightningInPlay.Instance;
        string now = mast != null && mast.GlowingOn != null ? $"{mast.GlowingOn.name} mast {mast.GlowingMast}" : "none";
        if (now != glowing)
        {
            glowing = now;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, now == "none" ? "NET MASTGLOW {0} glow gone world={1:0.00}" : "NET MASTGLOW {0} glow on {2} world={1:0.00} flash={3:0.000}", Who(host), GameClock.World, now, flash));
        }
        var l = Lightnings.Instance;
        while (l != null && bolts < l.Bolts.Count)
        {
            var b = l.Bolts[bolts++];
            if (b.On != BoltOn.Mast) continue;
            Boat struck = null;
            foreach (var each in Every<Boat>.All) if (each != null && each.GetInstanceID() == b.Id) struck = each;
            var sail = struck != null ? struck.SailOf(b.Part) : null;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MASTGLOW {0} strike {1} mast {2} world={3:0.00} split={4}", Who(host), struck != null ? struck.name : "?", b.Part, GameClock.World, sail != null && sail.Split ? 1 : 0));
        }
        if (!double.IsNaN(nextLog) && GameClock.World < nextLog) return;
        nextLog = System.Math.Floor(GameClock.World / Every) * Every + Every;
        Log(host, ship, mast);
    }

    void Log(bool host, Boat ship, MastLightningInPlay mast)
    {
        var sky = theSky.InScene;
        var p = ship.transform.position;
        var xz = new Vector2(p.x, p.z);
        if (sky != null)
        {
            var pace = Pace.Settings;
            WeatherCells.Now(sky.seed, pace.Weather(GameClock.World), pace, xz, systems, MastLightningInPlay.GatherWithin, sky.HourShift);
            flash = MastLightning.FlashNear(systems, xz);
        }
        int split = 0;
        for (int m = 0; m < ship.MastCount; m++) if (ship.SailOf(m).Split) split++;
        var book = ChancesInPlay.Book;
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "NET MASTGLOW {0} world={1:0.0} flash={2:0.000} glowing={3} sign={4:0.00} waiting={5} split={6} ship={7:0},{8:0} sea={9:0.0} remote={10}",
            Who(host), GameClock.World, flash, glowing.Replace(" mast ", ":"), mast != null ? mast.Bright : 0f, book != null && book.IsWaiting ? book.Waiting.Kind.ToString() : "none", split, p.x, p.z,
            theSea.Here ? theSea.InScene.weather.SeaStrength : -1f, ship.remote ? 1 : 0));
    }

    static string Who(bool host) => host ? "host" : "joiner";
}
