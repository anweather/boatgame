using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Somebody of the two villages along on the crew's raft, a friend's own or the ship, whichever lies there with somebody of the crew by her (Lying; the crew's canoe takes nobody: TooSmallAt), in the sailing world (-somebody-comes, off: without it nothing here is made, loaded, told or drawn; it needs -people and the made village). The machine that decides looks five times a second at the raft, the crew's places and hands, the weather over her and what lies about (SeaSights), and PassengerVoyage makes of it what is told; that goes to the others as it changes and every few seconds besides, and is saved (PassengersKept). PassengerShown draws them on every machine. The shores home has told of come from the same face, and where they step ashore on one is searched for in the ground round her as she lies (PassengerFindsAWay). Their weight is the raft's where they sit, and while the child has the rudder alone it works her as her peg does, on whichever machine moves her. The Debug page puts each of the four aboard, wherever the raft is.
public sealed partial class PassengerInPlay : MonoBehaviour
{
    public const float LooksEvery = 0.2f, TellsEvery = 3f, FindsEvery = 1f, ShoreWithin = 46f, SameLand = 450f, StormFrom = 0.12f, FoundWithin = 3.2f, Grounded = 0.9f, ChildWeighs = 23f, OldWeighs = 58f, GrownWeighs = 62f, SitsHigh = 0.35f, ToldWithin = 320f, AshoreWithin = 90f, Same = 2f;
    public const int Rows = 718;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public readonly PassengerScene scene = new();
    readonly PassengerSeen seen = new();
    readonly List<(Vector2 at, float round)> taken = new();
    readonly int[] foundOn = PassengersKept.NotYet();
    PassengerVoyage rule;
    NearPeople near;
    PassengerShown shown;
    Boat raft, weighed;
    string arrived;
    float nextLook, nextTell, nextFind, lastReal, lastSpeed;
    double lastWorld;
    Vector2 lastAt;
    bool changed, steering;

    public static Islands Isles => Islands.Instance;

    static PassengersKept Kept => PassengersKept.Now;

    public PassengerTold Told => Kept.told;

    public Boat Boards => raft;

    public int Day => (int)TalkSettings.Default.Day(GameClock.World, World.HomeCentre);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (!SomebodyComesSwitch.On || !CommandLine.Has(PeoplePicked.Flag) || !HomeVillageLaid.Made || Isles == null || FindFirstObjectByType<PassengerInPlay>() != null) return;
        var along = new GameObject("Somebody along").AddComponent<PassengerInPlay>();
        DontDestroyOnLoad(along.gameObject);
        MenuRows.Place(Rows, true, add =>
        {
            if (along == null || !Shared.Keeper || CityBoats.Raft == null) return;
            add("The child of the near village sits on the raft, bound for home", () => along.Puts(PassengerWords.Keo));
            add("Home's weaver sits on the raft, bound for a shore home has told of", () => along.Puts(PassengerWords.Weaver));
            add("Home's boatwright sits on the raft, bound for the trees that bleed (the board's resin must be promised)", () => along.Puts(PassengerWords.Wright));
            add("Home's old net-mender sits on the raft, bound for the near village", () => along.Puts(PassengerWords.NetMender));
        });
    }

    void Awake()
    {
        Shared.Along.told = Hears;
        BentDown.Of = Bends;
    }

    void OnDestroy()
    {
        if (Shared.Along.told == Hears) Shared.Along.told = null;
        if (BentDown.Of == Bends) BentDown.Of = null;
        if (weighed != null) weighed.Passengers.Clear();
    }

    void Hears(string text) => arrived = text;

    void Puts(int who)
    {
        var told = PassengerTold.Fresh();
        told.voyage = Told.voyage + 1;
        var one = told.all[who];
        (one.at, one.since, one.voyages) = (PassengerIs.Aboard, GameClock.World, 1);
        if (who != PassengerWords.Keo) told.all[PassengerWords.Keo].voyages = 1;
        told.seat = PassengerSeats.Free(Taken(CityBoats.Raft));
        told.boat = CityBoats.Raft.name;
        if (PassengerTold.GoesToAShore(who) && !Bound(who, told)) return;
        told.doesSince = GameClock.World;
        Begins(told);
        Debug.Log("ALONG set by the Debug page: " + PassengerWords.Names[who]);
    }

    bool Bound(int who, PassengerTold told)
    {
        HearsOfShores();
        int k = seen.told.FindIndex(x => who == PassengerWords.Wright ? x.good == PassengerWants.Resin : !x.walked && x.good != PassengerWants.Resin);
        if (k < 0)
        {
            Debug.Log("ALONG nobody has told the crew of a shore yet, or promised the board resin");
            return false;
        }
        var to = seen.told[k];
        var wants = PassengerWants.Of(to.good ?? to.land);
        (told.goal, told.goalAt, told.goalHalf, told.want) = (to.key, to.at, to.half, (wants.Count > 0 ? wants : PassengerWants.Of(PassengerWants.AnyLand))[0].name);
        return true;
    }

    void HearsOfShores()
    {
        seen.told.Clear();
        SeaSights.Here.told?.Invoke(seen.told);
        if (CrewBook.Here.Asks is { sea: HomeSea sea } asks) AskedOfTheBoard.Into(asks.journal.asks, sea.Places, World.HomeCentre, seen.told);
    }

    void Begins(PassengerTold told)
    {
        Kept.told = told;
        rule = new PassengerVoyage(told, Isles.seed);
        changed = true;
    }

    void Update()
    {
        using var cost = Cost.Of("PassengerInPlay.Update");
        if (Isles == null) return;
        if (Kept.loaded != null)
        {
            if (!PassengerTold.TryRead(Kept.loaded, out var loaded)) Debug.Log("SAVE who was along on the raft would not read: they are at home");
            loaded.BeginsAgain(GameClock.World);
            Kept.loaded = null;
            Begins(loaded);
        }
        if (!Shared.Keeper && arrived != null && PassengerTold.TryRead(arrived, out var told)) Kept.told = told;
        arrived = null;
        if (rule == null || rule.told != Kept.told) Begins(Kept.told);
        Scene();
        if (GameClock.Reached(nextFind))
        {
            nextFind = GameClock.Next(FindsEvery);
            if (near == null) near = FindFirstObjectByType<NearPeople>();
            if (shown == null) shown = PassengerShown.Begin(this);
        }
        if (Shared.Keeper) Decide();
        CanoesLie();
        Weighs();
    }

    System.Func<Vector2, Vector2> inScene;
    System.Func<Vector2, float> seaAt;

    void Scene()
    {
        raft = Lying();
        scene.railed = raft != null && raft == OwnRafts.TheShip;
        scene.raft = raft != null ? new ShipNow { there = true, at = raft.transform.position, turn = raft.transform.rotation } : default;
        scene.sea = theSea.Here ? raft != null ? theSea.HeightAt(raft.transform.position) : theSea.Level : 0f;
        scene.inScene = inScene ??= World.InScene;
        scene.seaAt = seaAt ??= at => theSea.Here ? theSea.HeightAt(new Vector3(at.x, theSea.Level, at.y)) : 0f;
        (scene.villages[PassengerShores.Home], scene.t[PassengerShores.Home]) = VillagePeople.Home;
        (scene.villages[PassengerShores.Near], scene.t[PassengerShores.Near]) = near != null && near.Now != null ? (near.Now, near.Time) : (null, 0f);
        if (raft != null && Tiller(raft) is { } tiller) scene.rudder = raft.transform.InverseTransformPoint(tiller);
        if (scene.villages[PassengerShores.Home] is HomeVillageAlive home) scene.asks[PassengerShores.Home] = PassengerPlaces.AsksAt(PassengerShores.Home, home.plan, null, default);
        if (scene.villages[PassengerShores.Near] is NearVillageAlive isle) scene.asks[PassengerShores.Near] = PassengerPlaces.AsksAt(PassengerShores.Near, null, isle.Plan, isle.Isle);
        scene.gangway = scene.railed && scene.villages[PassengerShores.Home] is HomeVillageAlive village ? UpThePier(village) : null;
        ToldLand();
        int asker = Told.OnTheirWay;
        PassengersKept.Now.hands.asks = asker >= 0 && Told.all[asker].at == PassengerIs.Asks ? Flat(scene.asks[Told.all[asker].shore]) : null;
    }

    static Vector3? Tiller(Boat boat)
    {
        foreach (var h in boat.Handles)
            if (h != null && h.grip == Grip.Tiller) return boat.Gear.GripLine(h).a;
        return null;
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    Vector2 Seat()
    {
        if (scene.railed) return PassengerSeats.FreeOnTheShip(Taken(raft));
        int who = Told.Along;
        if (who < 0 || Told.all[who].at != PassengerIs.Aboard || Told.railed) return PassengerSeats.Free(Taken(raft));
        if (PassengerSeats.Stays(Told.seat, Taken(raft, false))) return Told.seat;
        var to = PassengerSeats.Free(Taken(raft));
        return PassengerSeats.Stays(to, Taken(raft, false)) ? to : Told.seat;
    }

    List<(Vector2, float)> Taken(Boat boat, bool crew = true)
    {
        taken.Clear();
        foreach (var h in boat.Handles)
            if (h != null && h.grip is Grip.Bucket or Grip.Horn or Grip.Spar or Grip.Anchor or Grip.Peg or Grip.RailPeg or Grip.Painter) taken.Add((Flat(h.Rest), 0.14f));
        foreach (var c in boat.Crew)
            if (crew && Crews.Alive(c)) taken.Add((Flat(c.Place), 0.3f));
        foreach (var x in boat.Cargo)
            if (x != null) taken.Add((Flat(boat.transform.InverseTransformPoint(x.transform.position)), 0.28f));
        if (RaftMadeShown.IsDressed(boat)) taken.AddRange(PassengerSeats.OfTheRaftMade(RaftMadeShown.Carries(boat, RaftStep.MatAndBox), RaftMadeShown.Carries(boat, RaftStep.CargoRack), RaftMadeShown.Carries(boat, RaftStep.Shelter)));
        return taken;
    }

    float RaftsHour(double world)
    {
        if (!theSky.Here) return 12f;
        return raft != null ? theSky.HourAt(world, Flat(raft.transform.position)) : theSky.Hour;
    }

    void Decide()
    {
        if (!GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        See();
        string before = Told.Text();
        bool gone = VillagePeople.Elsewhere || NewHomeInPlay.HasLeft(HomeVillageData.Kept);
        if (gone) seen.atShore = PassengerShores.Nowhere;
        bool did = rule.Step(seen) | (gone && rule.TheVillageHasGone(seen.world));
        did |= Found();
        foreach (var (who, from) in rule.homeAgain)
            if (PassengerTold.OwnShore(who) == PassengerShores.Home) ShelfKept.Now.cameHome?.Invoke(PassengersKept.IndexOf(who), from);
        rule.homeAgain.Clear();
        if (did)
        {
            changed = true;
            if (Told.Text() != before) Debug.Log("ALONG " + Told.Text(false).Replace('\n', '|'));
        }
        if (!Shared.Together || !changed && !GameClock.Reached(nextTell)) return;
        changed = false;
        nextTell = GameClock.Next(TellsEvery);
        Shared.Send.AlongText(Told.Text(false));
    }

    void See()
    {
        double world = GameClock.World;
        float real = Mathf.Clamp(GameClock.RealFrameTime - lastReal, 0f, 1f), passed = (float)System.Math.Max(0.0, world - lastWorld);
        seen.real = passed <= 0f ? 0f : real;
        (lastReal, lastWorld) = (GameClock.RealFrameTime, world);
        seen.world = world;
        seen.hour = RaftsHour(world);
        seen.day = (int)TalkSettings.Default.Day(world, World.HomeCentre);
        (seen.raft, seen.railed, seen.boat) = (raft != null, scene.railed, raft != null ? raft.name : "");
        HearsOfShores();
        seen.carriesFor = CarriesFor();
        PutTheShores();
        if (raft != null) SeeTheRaft(passed);
        SeeTheCrew();
        PutTheToldShore();
        seen.tooSmallAt = TooSmallAt();
        WhoIsUp();
        seen.sights.Clear();
        if (raft != null) SeaSights.Here.near?.Invoke(seen.at, world, seen.sights);
        FindsAWay();
        FindsTheWayHome();
        PassengerPlaces.Metres(seen, Told, scene);
    }

    void PutTheShores()
    {
        int seed = Isles.seed;
        var home = IslandPlan.Home(seed);
        for (int k = 0; k < PassengerShores.Told; k++)
            seen.asks[k] = scene.villages[k] != null ? World.Of(Flat(scene.asks[k])) : k == PassengerShores.Home ? home.DockHead : IslandPlan.NearIsle(seed)?.centre ?? home.DockHead;
        seen.atShore = PassengerShores.Nowhere;
        if (raft == null) return;
        var at = Flat(raft.transform.position);
        bool shallow = Isles.HeightAt(at) > (theSea.Here ? theSea.Level : 0f) - Grounded, meant = false;
        for (int k = 0; k < PassengerShores.Told; k++)
        {
            float far = scene.villages[k] != null ? (at - Flat(scene.asks[k])).magnitude : World.Distance(World.Of(at), seen.asks[k]);
            meant |= far < SameLand * 2f;
            if (scene.villages[k] != null && far < (scene.railed ? LiesWithin(raft) : shallow ? SameLand : ShoreWithin)) seen.atShore = k;
        }
        seen.otherLand = shallow && !meant;
    }

    void SeeTheRaft(float passed)
    {
        var here = raft.transform;
        var at = Flat(here.position);
        float speed = passed > 0f ? (at - lastAt).magnitude / passed : lastSpeed;
        if (speed > 30f) speed = 0f;
        (seen.knock, seen.speed) = (Mathf.Max(0f, lastSpeed - speed), speed);
        (lastSpeed, lastAt) = (speed, at);
        seen.at = World.Wrap(World.Of(at));
        seen.heading = PegPlan.Heading(here.forward);
        seen.heel = Vector3.Angle(here.up, Vector3.up);
        seen.leans = DeckSway.Lean(here.rotation).y * Mathf.Rad2Deg;
        seen.lashed = raft.Helm.Pegged;
        seen.rain = theSky.Here ? theSky.WeatherAt(at).Rain : 0f;
        seen.eveningTaken = seen.atShore == PassengerShores.Home && WhoseEvening.UnderWay;
        seen.storm = theSky.Here && theSky.HasStorms && theSky.StormAt(at) > StormFrom;
        seen.seesTo = theSky.Here ? theSky.InScene.SeeHere : float.PositiveInfinity;
        seen.seat = Seat();
    }

    void SeeTheCrew()
    {
        seen.crew.Clear();
        var me = Crews.Here;
        var eye = Camera.main;
        if (me != null) seen.crew.Add(One(Shared.Me, me as ICrew, me.transform.position, me.HandRaised, me.HandHeldOut, me.Swimming, eye != null ? PegPlan.Heading(eye.transform.forward) : 0f));
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) seen.crew.Add(One(c.Who, c as ICrew, c.Feet, c.HandRaised, c.HandHeldOut, c.InWater, c.LookYaw));
    }

    PassengerCrew One(int id, ICrew hands, Vector3 feet, bool raised, bool handOut, bool swims, float looks)
    {
        bool aboard = raft != null && hands != null && raft.Crew.Contains(hands);
        return new PassengerCrew
        {
            id = id, aboard = aboard, raised = raised, handOut = handOut, swims = swims, looks = looks, at = World.Wrap(World.Of(Flat(feet))), on = raft != null ? Flat(raft.transform.InverseTransformPoint(feet)) : default,
            steers = aboard && hands.HasTiller, rows = aboard && Mathf.Abs(hands.OarPort) + Mathf.Abs(hands.OarStarboard) > 0.05f, sits = hands is ICrewMember { Seated: true },
        };
    }

    bool Found()
    {
        bool said = false;
        for (int who = 0; who < PassengerWords.Many; who++)
        {
            if (Told.all[who].at != PassengerIs.Stays || foundOn[who] == seen.day || Told.OnTheirWay >= 0 || Kept.faces[who] is not { } face) continue;
            foreach (var c in seen.crew)
            {
                if (c.aboard || said || (c.at - World.Of(Flat(face))).magnitude > FoundWithin) continue;
                foundOn[who] = seen.day;
                said = rule.Found(who, c.id, GameClock.World);
            }
        }
        return said;
    }

    void Weighs()
    {
        if (weighed != null && weighed != OwnRafts.TheShip) weighed.Passengers.Clear();
        weighed = raft;
        if (raft == null || scene.railed) return;
        raft.Passengers.Clear();
        int who = Told.Along;
        if (who < 0 || Told.all[who].at != PassengerIs.Aboard) return;
        var on = PassengerSeats.PlaceOf(Told);
        raft.Passengers.Add((who switch { PassengerWords.Keo => ChildWeighs, PassengerWords.NetMender => OldWeighs, _ => GrownWeighs }, new Vector3(on.x, SitsHigh, on.y)));
    }

    void FixedUpdate()
    {
        using var cost = Cost.Of("PassengerInPlay.FixedUpdate");
        if (raft == null) return;
        int who = Told.Along;
        bool has = who >= 0 && !scene.railed && Told.all[who].at == PassengerIs.Aboard && Told.does == PassengerDoes.Steers && !raft.remote && !raft.Helm.Pegged;
        foreach (var c in raft.Crew) has &= !(Crews.Alive(c) && c.HasTiller);
        if (!has)
        {
            if (steering) raft.steer = 0f;
            steering = false;
            return;
        }
        steering = true;
        raft.steer = PassengerVoyage.ChildsHand * PegPlan.Steer(Told.steersFor, PegPlan.Heading(raft.transform.forward), raft.Body != null ? raft.Body.angularVelocity.y * Mathf.Rad2Deg : 0f);
    }
}
