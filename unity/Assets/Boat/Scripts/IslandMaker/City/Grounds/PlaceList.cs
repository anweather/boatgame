using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Every settlement there is, in one list (All): each place's key, the plan laid on its ground, the ground it is drawn on and its own kinds of building (PlaceKit), said by the place's own file. A new place is one line in that list; the grounds, the plans, the building kinds, the kit bench and the tests all read it, and name no place themselves (PlaceListTests). A place whose ground another module makes (the home village, on the grown home island) is in the list and ready once that module has handed it over.
public sealed class PlaceKit
{
    public readonly string[] kinds;
    public readonly Func<SettlementBuilding, Func<Vector2, float>, KitRecipe> make;
    public readonly Func<SettlementBuilding, string> said;
    public readonly Func<SettlementBuilding, string[]> features;
    public Func<SettlementBuilding, (float floor, float under)> alone = _ => (0f, 0f);
    public Func<SettlementBuilding, int> firstShown = _ => 0;

    public PlaceKit(string[] kinds, Func<SettlementBuilding, Func<Vector2, float>, KitRecipe> make, Func<SettlementBuilding, string> said, Func<SettlementBuilding, string[]> features)
    {
        this.kinds = kinds;
        this.make = make;
        this.said = said;
        this.features = features;
    }

    public bool Has(string kit) => Array.IndexOf(kinds, kit) >= 0;
}

public readonly struct PlaceGlow
{
    public readonly string look;
    public readonly float share, lights, ball, body, reach;
    public readonly bool burns;

    public PlaceGlow(string look, float share, float lights = 1.4f, bool burns = false, float ball = 0.62f, float body = 1f, float reach = 0f)
    {
        this.reach = reach;
        this.body = body;
        this.ball = ball;
        this.look = look;
        this.share = share;
        this.lights = lights;
        this.burns = burns;
    }
}

public readonly struct PlaceColumn
{
    public readonly Vector3 at;
    public readonly float reach, rise, lean, pale, fire;

    public PlaceColumn(Vector3 at, float reach, float rise, float lean, float pale, float fire)
    {
        this.at = at;
        this.reach = reach;
        this.rise = rise;
        this.lean = lean;
        this.pale = pale;
        this.fire = fire;
    }
}

public readonly struct PlaceShip
{
    public readonly Vector3 at;
    public readonly Quaternion turn;
    public readonly int stage;

    public PlaceShip(Vector3 at, Quaternion turn, int stage)
    {
        this.at = at;
        this.turn = turn;
        this.stage = stage;
    }
}

public readonly struct PlacePool
{
    public readonly string look;
    public readonly Color colour;
    public readonly float deep;

    public PlacePool(string look, Color colour, float deep)
    {
        this.look = look;
        this.colour = colour;
        this.deep = deep;
    }
}

public sealed class MadePlace
{
    public readonly string key;
    public readonly PlaceKit kit;
    public Func<bool> ready = () => true;
    public Func<int> people;
    public Func<PlaceHour, IEnumerable<PlacePerson>> folk;
    public PersonDress dress;
    public PlaceGlow[] glows = Array.Empty<PlaceGlow>();
    public IReadOnlyDictionary<string, Color> colours;
    public Func<SettlementBuilding, float, (Vector3 corner, Quaternion turn)> stands = (h, _) => Upright(h);
    public Func<IEnumerable<(string name, Vector2[] line, float half)>> ways;
    public Func<IEnumerable<(string name, Vector3[] line, float half)>> heights;
    public PlacePool[] still = Array.Empty<PlacePool>();
    public PlaceColumn? column;
    public PlaceShip? ship;
    public float groundFine = 120f;
    public Func<TroddenSite> trodden;
    public int sightMost = TownLight.SightMost;
    public bool sheer, settles;
    public Func<IEnumerable<(Vector2[] line, float wide)>> surf;
    public Func<IEnumerable<(Vector3 a, Vector3 b, Vector3 c, Color colour)>> afar;
    public Func<float, float> swell;
    public Func<Vector2, float> shut;
    public Func<float, IReadOnlyList<Vector3>, PlaceMoment> alive;
    public Func<string, bool> meets = _ => true;
    public float tall = float.PositiveInfinity, doorLamps;
    public Action<PlacePerson, PersonSkins, float> body;
    public Func<PlacePerson, (string outfit, string act)> wears;
    public Func<PlacePerson, TownPerson> lives;
    public Func<IReadOnlyList<Supper>> suppers;
    public Func<PlaceHour, (RainRun[] runs, bool[] dry)> inTheRain;
    public float supperFrom = float.NaN;
    public Vector2? quay;
    public bool wholeUnderfoot;
    public Func<ITestGround> isle;
    public (Vector3 stand, Vector3 faces)? begins;
    public float lostUnder = float.NegativeInfinity;
    public Func<Vector3, bool> lost;
    public Func<MadePlace, MadePlace> inPlay;
    public PlaceLift lift;
    public string standsOn;
    public (string keys, Action hand)? further;
    public PlaceChair chair;
    public PlaceWings wings;
    public Vector3[] eyes;
    public bool aloft;
    public Func<IEnumerable<PlaceStir>> stirs;

    readonly Lazy<SettlementPlan> plan;
    readonly Lazy<ITestGround> ground;

    public MadePlace(string key, Func<SettlementPlan> plan, Func<ITestGround> ground, PlaceKit kit = null)
    {
        this.key = key;
        this.kit = kit;
        this.plan = new Lazy<SettlementPlan>(plan);
        this.ground = new Lazy<ITestGround>(ground);
        body = (p, into, step) => PersonBody.Drawn(p, into, step, dress);
    }

    public static (Vector3 corner, Quaternion turn) Upright(SettlementBuilding h) => (new Vector3(CottageDress.Corner(h).x, h.floor, CottageDress.Corner(h).y), Quaternion.Euler(0f, h.Turn, 0f));

    public IEnumerable<(string name, Vector2[] line, float half)> Ways => ways != null ? ways() : Plan.ways.Select((w, i) => ($"way {i}", w.line, w.half));

    public IEnumerable<(string name, Vector3[] line, float half)> Heights => heights != null ? heights() : Ways.Select(w => (w.name, w.line.Select(p => new Vector3(p.x, Ground.Height(p.x, p.y), p.y)).ToArray(), w.half));

    public bool Moves(string piece) => lift != null && lift.Moves(piece) || chair != null && piece == chair.piece;

    public MadePlace InPlay => inPlay?.Invoke(this) ?? this;

    public bool Lost(Vector3 at) => lost?.Invoke(at) ?? at.y < lostUnder;

    public SettlementPlan Plan => plan.Value;
    public ITestGround Ground => ground.Value;
}

public static class PlacePeopled
{
    public static MadePlace Peopled(this MadePlace p, bool onlyOnWays = false, bool longTable = false)
    {
        OrdinaryDay Day() => OrdinaryDay.Of(p.key, () => p.Plan, () => p.Ground, onlyOnWays ? () => p.Heights : null, longTable);
        (p.folk, p.people, p.wears, p.settles) = (hour => Day().At(hour), p.people ?? (() => Day().Count), who => Day().Wears(who), true);
        (p.lives, p.suppers, p.inTheRain, p.supperFrom) = (who => Day().One(who), () => Day().Suppers, hour => Day().InTheRain(hour), OrdinaryDay.SupperFrom);
        return p;
    }
}

public static class PlaceList
{
    static MadePlace Village(string key, Func<SettlementPlan> plan, Func<ITestGround> bare, bool longTable = false) => new MadePlace(key, plan, () => VillageGround.Make(bare(), () => TestGroundVillages.Plan(key), key)) { doorLamps = 0.16f }.Peopled(false, longTable);

    public static readonly MadePlace[] All = new[]
    {
        new[] { Village(FjordVillage.Key, () => FjordVillage.Settlement(TestGroundVillages.Fjord), () => new FjordTestGround()) },
        new[] { Village(CoastalVillage.Key, () => CoastalVillage.Settlement(TestGroundVillages.Coastal), () => new CoastalTestGround()) },
        new[] { Village(FieldVillage.Key, () => FieldVillage.Settlement(TestGroundVillages.Field), () => new FieldGround(), true) },
        new[] { Village(ForestVillage.Key, () => ForestVillage.Settlement(TestGroundVillages.ForestPads), () => new ForestGround()) },
        new[] { Village(MountainVillage.Key, () => MountainVillage.Settlement(TestGroundVillages.MountainPads), () => new MountainTestGround()) },
        new[] { Village(TundraVillage.Key, () => TundraVillage.Settlement(TestGroundVillages.TundraPads), () => new TundraTestGround()) },
        new[] { new MadePlace(FishingQuarter.Key, () => FishingQuarter.Settlement(TestGroundVillages.Quarter), FishingQuarterDrawn.Make).Peopled() },
        FjordTownDrawn.Places,
        StiltGround.Places,
        CapLandingDrawn.Places,
        HomeVillageMade.Places,
        HomeVillageAfter.Places,
        HulkLandingGround.Places,
        GiantLandingGround.Places,
        RookeryLandingDrawn.Places,
        ConeLanding.Places,
        ChalkQuarter.Places,
        SaltGround.Places,
        BoneLandingGround.Places,
        IslandHomePlaces.Places,
        NearVillageMade.Places,
        PeakDrawn.Places,
        PeakHangingGround.Places,
        PeakStopGround.Places,
    }.SelectMany(p => p).ToArray();

    static readonly Dictionary<string, MadePlace> byKey = All.ToDictionary(p => p.key);

    public static IEnumerable<string> Keys => All.Where(p => p.ready()).Select(p => p.key);

    public static void Hand(MadePlace place) => byKey[place.key] = place;

    public static MadePlace Find(string key)
    {
        if (!byKey.TryGetValue(key, out var p))
        {
            foreach (var by in All)
                if (by.further is { } more && key.StartsWith(more.keys)) more.hand();
            byKey.TryGetValue(key, out p);
        }
        return p != null && p.ready() ? p : null;
    }

    static readonly Dictionary<string, PlaceKit> byKind = All.Select(p => p.kit).Where(k => k != null).Distinct().SelectMany(k => k.kinds.Select(n => (n, k))).ToDictionary(x => x.n, x => x.k);

    public static PlaceKit KitOf(string kind) => kind != null && byKind.TryGetValue(kind, out var k) ? k : throw new ArgumentException($"no place has the kind {kind}: one of {string.Join(", ", byKind.Keys)}");
}
