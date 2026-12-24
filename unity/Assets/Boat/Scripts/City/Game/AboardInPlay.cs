using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

// The village's people carried over the sea in the sailing world (#1627, #1631; behind -everybody-aboard, off: without it nothing here is made, loaded or sent). From when the great storm is past over home they are on the beach; the machine that decides looks five times a second at the raised hands, the ship's gangway, how she rolls, the hour and the land about her, and PeopleCarried makes of it what it makes; what is told goes to the others whenever it changes and every few seconds besides, and is saved. AboardShown draws them, and their weight is the ship's (Boat.Passengers). The Debug page sets each moment: the beach with the ship at her pier, everybody aboard, and everybody aboard off the new home.
public sealed class AboardInPlay : MonoBehaviour
{
    public const float LooksEvery = 0.2f, TellsEvery = 3f, Reach = 7f, StillUnder = 0.7f, EyesUp = 1.6f, SeesOver = 1.12f, HerEye = 6f, Unraised = -50f, RopeStays = 330f;
    public const int Rows = 716;

    public static AboardInPlay Instance { get; private set; }

    public PeopleCarried Told { get; private set; } = new();
    public CarryGround Ground { get; private set; }
    public AboardAlive Alive;
    public Vector3[] Stand;

    readonly DeckFelt felt = new();
    readonly HashSet<int> raised = new();
    readonly HashSet<Vector2> pointedAt = new();
    readonly List<int> asked = new();
    string arrived;
    public static LiveNow Guest(int who, NewHomePeople home)
    {
        var now = Instance;
        if (now == null || now.Alive == null || now.Ground == null) return default;
        double world = GameClock.World;
        return NewHomePeople.Shows(who) ? home.Guest(who) : now.Alive.Now(who, now.Told, Lies(), now.Ground, world, HourAboard(world), AboardShown.LineSung, AboardShown.EveningNow);
    }

    float nextLook, nextTell, nextShown;
    bool changed;
    int seed = int.MinValue;
    LandedBy laidFor;
    Vector2 laidBy;
    Task<(HomeVillagePlan plan, Vector3[] beach, float[] turn)> making;
    HomeVillagePlan village;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!CommandLine.Has(AboardKept.Flag) || !CommandLine.Has(PeoplePicked.Flag) || !HomeVillageLaid.Made || Instance != null || Islands.Instance == null) return;
        Instance = new GameObject("Everybody aboard").AddComponent<AboardInPlay>();
        DontDestroyOnLoad(Instance.gameObject);
        MenuRows.Place(Rows, true, add =>
        {
            if (Instance == null || !Shared.Keeper) return;
            add("The village on the beach, the ship at her pier", Instance.OnTheBeach);
            add("Everybody aboard the ship", () => Instance.Aboard(false));
            add("Everybody aboard, off the new home", () => Instance.Aboard(true));
        });
    }

    void Awake()
    {
        AboardKept.Text = () => Told.Text();
        AboardKept.Told += Arrived;
    }

    void OnDestroy()
    {
        AboardKept.Told -= Arrived;
        VillagePeople.Elsewhere = false;
        if (Instance == this) Instance = null;
    }

    void Arrived(string text) => arrived = text;

    ShoreLineShown rope;

    bool RopeOut(double world)
    {
        if (!Told.land.there || Ground?.landed == null || Ship == null) return false;
        if (ComingAshore) return true;
        foreach (var p in Told.people)
            if (p.where == CarriedAt.Home && world < p.gate + RopeStays) return true;
        return false;
    }

    void Rope()
    {
        var shore = World.InScene(Told.land.shore);
        if (!RopeOut(GameClock.World) || (shore - new Vector2(Ship.transform.position.x, Ship.transform.position.z)).magnitude > AshoreWay.Farthest + ShipPlan.Length)
        {
            if (rope != null) Destroy(rope.gameObject);
            rope = null;
            return;
        }
        rope ??= ShoreLineShown.Begin(transform);
        rope.Lay(Lies().World(ShoreLine.AtTheBow), shore, Told.land.inland, Ground.sea, Height);
    }

    static Boat Ship => CityBoats.Ship is { Stowed: false } ship && ship.gameObject.activeInHierarchy ? ship : null;

    public static ShipNow Lies() => Ship is { } s ? new ShipNow { there = true, at = s.transform.position, turn = s.transform.rotation } : default;

    void Update()
    {
        using var cost = Cost.Of("AboardInPlay.Update");
        if (Islands.Instance == null) return;
        if (seed != Islands.Instance.seed) Lay(Islands.Instance.seed);
        if (making is { IsCompleted: true })
        {
            if (making.IsFaulted) Debug.LogException(making.Exception);
            else
            {
                village = making.Result.plan;
                Ground = new CarryGround { beach = making.Result.beach, beachTurn = making.Result.turn, landed = new Vector3[CarryPlan.Everybody], landedTurn = new float[CarryPlan.Everybody], height = Height };
            }
            making = null;
        }
        if (AboardKept.Loaded != null)
        {
            if (!PeopleCarried.TryRead(AboardKept.Loaded, out var loaded)) Debug.Log("SAVE where the village's people were would not read: they are at home");
            loaded.BeginsAgain();
            if (!EmberPot.On) loaded.WithoutThePot();
            Told = loaded;
            AboardKept.Loaded = null;
            changed = true;
        }
        if (!Shared.Keeper && arrived != null && PeopleCarried.TryRead(arrived, out var told)) Told = told;
        arrived = null;
        if (Ground != null) Ways();
        if (Ship is { } ship) felt.Step(Heel(ship.transform), GameClock.Step);
        if (GameClock.Reached(nextShown))
        {
            nextShown = GameClock.Next(1f);
            AboardShown.Begin();
        }
        if (Shared.Keeper && Ground != null && Alive != null) Decide();
        GoesDown();
        VillagePeople.Elsewhere = Shows;
        Weigh();
        Rope();
        PotInPlay.ShowsWhatIsTold(Told);
    }

    public static float HourAboard(double world)
    {
        var sky = SkyInScene.Handed;
        if (!sky.Here) return 12f;
        return Ship is { } s ? sky.HourAt(world, new Vector2(s.transform.position.x, s.transform.position.z)) : sky.Hour;
    }

    static float Heel(Transform ship) => DeckSway.Lean(ship.rotation).y * Mathf.Rad2Deg;

    static float Height(Vector2 xz) => Islands.Instance != null ? Islands.Instance.HeightAt(xz) : -100f;

    void Lay(int world)
    {
        seed = world;
        Ground = null;
        making = LowWork.OutOfSight(() =>
        {
            var island = IslandPlan.Home(world);
            var plan = HomeVillageLaid.PlanOf(island);
            var ruin = HomeVillageRuin.Of(plan, new HomeRuinStorm { way = -plan.site.toSea, wind = RuiningStorm.WindSpeed });
            var at = new Vector3[CarryPlan.Everybody];
            var turn = new float[CarryPlan.Everybody];
            AshoreWay.Beach(plan, ruin.people, at, turn);
            return (plan, at, turn);
        });
    }

    void Ways()
    {
        Ground.sea = SeaInScene.Handed.Here ? SeaInScene.Handed.Level : 0f;
        var gangway = Gangway.Instance;
        if (gangway != null && gangway.Ship != null && gangway.Down && OwnRafts.Instance != null)
        {
            var pier = OwnRafts.Instance.Pier;
            Ground.gangwaySide = gangway.Side < 0f ? -1 : 1;
            Ground.gangwayHead = gangway.Head;
            Ground.toTheGangway = AshoreWay.ToTheGangway(village, pier.from, pier.way, pier.length, gangway.Foot);
        }
        if (!Told.land.there || Told.land.shore == laidFor.shore && World.By == laidBy || Height(World.InScene(Told.land.shore)) < Unraised) return;
        (laidFor, laidBy) = (Told.land, World.By);
        var here = Told.land;
        here.shore = World.InScene(here.shore);
        AshoreWay.Places(here, Height, Ground.landed, Ground.landedTurn);
    }

    int Raised(Vector3 eyes, bool aboard)
    {
        int nearest = -1;
        float least = Reach;
        for (int i = 0; Stand != null && i < CarryPlan.People; i++)
        {
            if (Told.people[i].where != (aboard ? CarriedAt.Aboard : CarriedAt.Ashore)) continue;
            float off = (Stand[i] + Vector3.up - eyes).magnitude;
            if (off < least) (least, nearest) = (off, i);
        }
        return nearest;
    }

    static bool Alongside => Gangway.Instance != null && Gangway.Instance.Down && Gangway.Instance.Ship == Ship && Ship != null;

    public bool Shows => Told.begun && !double.IsNaN(downFor) && walking == null;

    double downFor = double.NaN;
    Task<Vector3[][]> walking;

    void GoesDown()
    {
        if (Ground == null || !Told.begun)
        {
            downFor = double.NaN;
            return;
        }
        if (walking is { IsCompleted: true })
        {
            if (walking.IsFaulted) Debug.LogException(walking.Exception);
            else Ground.down = walking.Result;
            walking = null;
        }
        double at = Told.WentDownAt;
        if (walking != null || downFor == at) return;
        downFor = at;
        Ground.down = null;
        if (GameClock.World - at > AshoreWay.WalksDownFor || VillagePeople.Home is not { alive: HomeVillageAlive home }) return;
        float t = home.SecondsAt(HourAboard(at));
        var stood = new LiveNow[CarryPlan.Everybody];
        for (int i = 0; i < stood.Length; i++) stood[i] = CarryPlan.Guest(i) ? SingersShown.StoodHere(i) : home.life.Now(home.life.people[i], t);
        var after = VillagePeople.Storm?.Invoke()?.morning;
        var (plan, beach) = (village, Ground.beach);
        walking = Task.Run(() => AshoreWay.Down(plan, i => stood[i], after != null ? after.Way : (a, b) => home.crowd.folk.routes.Walk(a, b, true), beach));
    }

    void Decide()
    {
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        double world = GameClock.World;
        if (!Told.begun)
        {
            if (RuiningStorm.StageAt(Pace.Settings, world) != RuinStage.Past) return;
            if (StormOverHome.On && (HomeStormInPlay.Instance?.Storm is not { } storm || !storm.GoesDown(RuiningStorm.Since(Pace.Settings, world), HourAboard(world), Alongside))) return;
            Told.GoDown(world, SingersShown.AtHomeNow);
            changed = true;
        }
        var ship = Ship;
        asked.Clear();
        foreach (var c in SongInPlay.Crew())
        {
            if (!c.raised)
            {
                raised.Remove(c.id);
                continue;
            }
            if (raised.Contains(c.id)) continue;
            int who = Raised(c.eyes, false);
            if (who < 0) who = Raised(c.eyes, true);
            if (who < 0) continue;
            raised.Add(c.id);
            asked.Add(who);
        }
        var s = new CarrySeen
        {
            world = world, hour = HourAboard(world), day = (int)TalkSettings.Default.Day(world, World.HomeCentre), raisedTo = asked,
            gangway = Gangway.Instance != null && Gangway.Instance.Down && Gangway.Instance.Ship == ship && ship != null && Ground.toTheGangway != null ? Ground.gangwaySide : 0,
            singers = SingersShown.AtHomeNow, newHome = NewHomeKept.Lands != null, foot = ship != null ? Ladder(ship) : default, bow = ship != null ? World.Of(AboardAlive.Bow(Lies())) : default,
            lively = ship != null && felt.Lively, heavy = ship != null && felt.Heavy, sighted = ship != null ? Sighted(ship) : null, land = Landing(ship),
            toTheBeach = i => AboardAlive.DownMetres(i, Ground),
            toTheGangway = i => Alive.GangwayMetres(i, Ground), toTheirPlace = i => Alive.DeckMetres(i, Ground.gangwaySide, Told.now), toTheSide = i => Alive.DeckMetres(i, Told.land.side, Told.now), toTheShore = i => Alive.ShoreSeconds(i, Told, Lies(), Ground),
        };
        if (Told.pot != null) s.pot = PotInPlay.Seen(world, s.hour, Lies(), felt);
        string before = Told.TextAlone();
        if (Told.Step(s))
        {
            changed = true;
            if (Told.TextAlone() != before) Debug.Log("ABOARD " + Told.Text());
            if (Told.Handed != 0) NewHomeKept.Land(world, Told.Handed);
            if (Told.Count(CarriedAt.Aboard) > 0 && OwnRafts.Instance != null && OwnRafts.Instance.Story is { LastNight: false } story)
            {
                story.BeforeTheLastVoyage(true);
                KeepSoon.Ask("the village aboard for the last voyage");
            }
        }
        if (Told.pot != null && Told.pot.Kindles(NewHomeInPlay.FirstLanding, NewHomeInPlay.By, NewHomeInPlay.LitAt, Told, s.pot) is { } kindled) NewHomeInPlay.Instance.Lit(kindled.at, kindled.by);
        if (!Shared.Together || !changed && !GameClock.Reached(nextTell)) return;
        changed = false;
        nextTell = GameClock.Next(TellsEvery);
        Shared.Send.AboardText(Told.Text());
    }

    Vector2 Ladder(Boat ship)
    {
        var foot = ship.transform.TransformPoint(AboardAlive.Outside(Told.land.side < 0 ? -1 : 1));
        return World.Of(new Vector2(foot.x, foot.z));
    }

    public bool Placed => Ground?.landed != null && Ground.landed[CarryPlan.OldOne] != Vector3.zero;

    public void AllHome(double landed)
    {
        if (!Told.begun) return;
        Moment(CarriedAt.Home);
        for (int i = 0; i < CarryPlan.People; i++) (Told.people[i].at, Told.people[i].gate) = (landed, landed);
    }

    public bool ComingAshore => Told.begun && Told.Count(CarriedAt.Landing) + Told.Count(CarriedAt.Landed) > 0;

    const double NoShoreFor = 5.0;
    Vector3 noShoreFrom = Vector3.one * float.MaxValue;
    float noShoreTurned;
    double noShoreUntil;

    LandedBy Landing(Boat ship)
    {
        if (ship == null || Told.Count(CarriedAt.Aboard) + Told.Count(CarriedAt.Landing) == 0 || ship.Afloat.Alongside || !ship.Afloat.Resting && ship.Body.linearVelocity.magnitude > StillUnder) return default;
        var at = ship.transform.position;
        if (EveningDoorPlace.Off(World.Of(new Vector2(at.x, at.z))) > EveningDoorPlace.Half) return default;
        var off = World.InScene(Told.land.shore) - new Vector2(at.x, at.z);
        if (Told.land.there && off.magnitude < AshoreWay.Farthest)
        {
            var same = Told.land;
            same.side = Vector2.Dot(off, new Vector2(ship.transform.right.x, ship.transform.right.z)) >= 0f ? 1 : -1;
            return same;
        }
        float turned = ship.transform.eulerAngles.y;
        if ((at - noShoreFrom).sqrMagnitude < 1f && Mathf.Abs(Mathf.DeltaAngle(turned, noShoreTurned)) < 2f && GameClock.World < noShoreUntil) return default;
        if (!AshoreWay.Find(at, turned, Height, out var land))
        {
            (noShoreFrom, noShoreTurned, noShoreUntil) = (at, turned, GameClock.World + NoShoreFor);
            return default;
        }
        land.shore = World.Of(land.shore);
        return land;
    }

    Vector2? Sighted(Boat ship)
    {
        var here = World.Of(new Vector2(ship.transform.position.x, ship.transform.position.z));
        if (Sees(here, EveningDoorPlace.Centre, EveningDoorIsle.Peak)) return EveningDoorPlace.Centre;
        foreach (var p in Islands.Instance.Plans)
            if (Sees(here, p.centre, 60f)) return p.centre;
        return null;
    }

    bool Sees(Vector2 here, Vector2 island, float top)
    {
        if (pointedAt.Contains(island)) return false;
        float off = World.Distance(here, island), first = FirstSeen(top);
        if (off > first * SeesOver) return false;
        pointedAt.Add(island);
        return off > first * 0.9f;
    }

    static float FirstSeen(float top) => global::Reach.OverHorizon(HerEye, top);

    void Weigh()
    {
        var ship = CityBoats.Ship;
        if (ship == null) return;
        ship.Passengers.Clear();
        if (Told.begun) ship.Passengers.AddRange(CarryPlan.Loads(Told.InTheShip, Told.now, Told.singers));
    }

    void Moment(CarriedAt where)
    {
        double world = GameClock.World;
        var fresh = new PeopleCarried();
        fresh.AllOf(where, world);
        fresh.BeginsAgain();
        fresh.singers = SingersShown.AtHomeNow;
        fresh.gathered = world - PeopleCarried.MovesTake - 5.0;
        if (where == CarriedAt.Aboard) fresh.sailedOn = (int)TalkSettings.Default.Day(world, World.HomeCentre) - 1;
        Told = fresh;
        changed = true;
        pointedAt.Clear();
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "ABOARD set by the Debug page: {0} at {1:0}", where, world));
    }

    void OnTheBeach()
    {
        if (OwnRafts.Instance != null) OwnRafts.Instance.ShipForMe();
        Moment(CarriedAt.Ashore);
    }

    void Aboard(bool offTheNewHome)
    {
        var rafts = OwnRafts.Instance;
        if (rafts == null || rafts.ship == null) return;
        if (Ship == null || !offTheNewHome) rafts.ShipForMe();
        Moment(CarriedAt.Aboard);
        rafts.Story?.BeforeTheLastVoyage(true);
        if (!offTheNewHome) return;
        var at = World.InScene(EveningDoorPlace.Centre + EveningDoorIsle.Landing + new Vector2(-72f, 0f));
        rafts.Lay(rafts.ship, new Vector3(at.x, SeaInScene.Handed.Level, at.y), Quaternion.identity);
        rafts.ship.Afloat.MakeFast(null, 0f);
    }
}
