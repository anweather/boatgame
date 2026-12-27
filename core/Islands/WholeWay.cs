// The whole way of the village's people without Unity (#1631): a world's own beach after the storm, the plank, the crossing, the arch, the sand inside the Evening Door, the first fire and the first morning, stepped as the machine that decides steps it (AboardInPlay, NewHomeInPlay) and shown as every machine shows it: by the crossing until somebody is the new home's, and by the new home from then on. The crossing's forty kilometres go by in a few minutes. For the tests and for the kit bench's film of the landing.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class WholeWay
{
    public const double Day = 1200.0;
    public const float Hour = 50f, HandEvery = 22f, AtSea = 260f, ThroughTheArch = 90f;

    public readonly int seed;
    public readonly NewHomeLaid laid;
    public readonly Vector2 centre;
    public readonly PeopleRows rows;
    public readonly IReadOnlyDictionary<string, PersonFrame> frames;
    public readonly AboardAlive alive;
    public readonly Vector2 anchors;
    public readonly float lies;
    public CarryGround ground;
    public PeopleCarried told = new();
    public RisingDeeds deeds = new();
    public ShipNow ship;
    public readonly List<(double world, string told, string deeds, DeckSway sway)> kept = new();
    public bool keeps;
    public double world, sails = double.PositiveInfinity, stills = double.PositiveInfinity;
    public int landings, singers;
    public float atSea = AtSea;
    public Func<int, bool> comes = _ => true;
    public Action<WholeWay, PotSeen> crewDoes;
    public double times = 1.0;

    readonly Vector3 pierAt;
    readonly Quaternion pierTurn;
    readonly int gangway;
    readonly Queue<int> hands = new();
    double nextHand;
    LandedBy land;
    NewHomeAlive home;
    string homeKey;
    int homeDay;

    public WholeWay(int seed, NewHomeLaid laid, PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, double begins, Vector2 centre, Vector2? anchors = null, float lies = 0f)
    {
        this.seed = seed;
        this.laid = laid;
        this.rows = rows;
        this.frames = frames;
        this.centre = centre;
        this.anchors = anchors ?? new Vector2(150f, 6f);
        this.lies = lies;
        world = begins;
        alive = new AboardAlive(rows, frames, null, seed) { taken = Taken };
        var island = IslandPlan.Home(seed);
        var plan = HomeVillageLaid.PlanOf(island);
        var ruin = HomeVillageRuin.Of(plan, new HomeRuinStorm { way = -plan.site.toSea, wind = RuiningStorm.WindSpeed });
        ground = new CarryGround { beach = new Vector3[CarryPlan.Everybody], beachTurn = new float[CarryPlan.Everybody], height = p => (p - centre).magnitude < EveningDoorPlace.Half ? laid.Ground(p - centre) : island.Height(p) };
        AshoreWay.Beach(plan, ruin.people, ground.beach, ground.beachTurn);
        var pier = OwnRaftPlan.ShipPier(plan.site.dockFrom, plan.site.toSea, plan.site.dockLength, 2.6f, ShipPlan.Length, ShipPlan.Breadth, ShipPlan.Draft, island.Height, 0f);
        var foot = new Vector3(pier.gangwayFoot.x, OwnRaftPlan.PierHigh, pier.gangwayFoot.y);
        ground.toTheGangway = AshoreWay.ToTheGangway(plan, pier.from, pier.way, pier.length, foot);
        ground.gangwaySide = gangway = -1;
        var away = new Vector2(pier.way.y, -pier.way.x);
        pierTurn = Quaternion.Euler(0f, Mathf.Atan2(pier.way.x, pier.way.y) * Mathf.Rad2Deg, 0f);
        var port = pierTurn * AboardAlive.Head(gangway);
        if (Vector2.Dot(new Vector2(port.x, port.z), away) > 0f) (pierTurn, port) = (pierTurn * Quaternion.Euler(0f, 180f, 0f), -port);
        pierAt = new Vector3(foot.x - port.x + away.x * 0.6f, -ShipPlan.Waterline, foot.z - port.z + away.y * 0.6f);
        ship = new ShipNow { there = true, at = pierAt, turn = pierTurn };
        told.AllOf(CarriedAt.Ashore, begins);
        told.BeginsAgain();
        nextHand = begins + 4.0;
        Asks();
    }

    public void ComesDownFrom(Func<int, LiveNow> stood, Func<Vector2, Vector2, IReadOnlyList<Vector2>> way)
    {
        told.GoDown(world, singers);
        ground.down = AshoreWay.Down(HomeVillageLaid.PlanOf(IslandPlan.Home(seed)), stood, way, ground.beach);
        nextHand = world + Enumerable.Range(0, CarryPlan.Everybody).Max(i => AboardAlive.DownMetres(i, ground) / PeopleCarried.Pace(i)) + 6.0;
    }

    void Asks()
    {
        for (int h = 0; h < CarryPlan.Households.Length; h++)
            if (comes(h * 3 % 8)) hands.Enqueue(CarryPlan.Households[h * 3 % 8][0]);
    }

    public void OnlyThese(Func<int, bool> households)
    {
        comes = households;
        hands.Clear();
        Asks();
    }

    public float HourNow => (float)(world % Day) / Hour;

    bool Going => told.Count(CarriedAt.Boarding) + told.Count(CarriedAt.Aboard) + told.Count(CarriedAt.Landing) > 0;

    ShipNow Sailed()
    {
        float into = (float)(world - sails);
        var off = new Vector3(centre.x + anchors.x, -ShipPlan.Waterline, centre.y + anchors.y);
        if (into < 0f) return new ShipNow { there = true, at = pierAt, turn = pierTurn };
        var gate = new Vector3(centre.x - 900f, -ShipPlan.Waterline, centre.y + EveningDoorIsle.SeawayNorth);
        if (into < atSea) return new ShipNow { there = true, at = Vector3.Lerp(pierAt, gate, into / atSea), turn = Quaternion.Euler(2f * Mathf.Sin(into), 90f, 5f * Mathf.Sin(into * 0.8f) * Mathf.Clamp01(into / 20f) * Mathf.Clamp01((AtSea - into) / 20f)) };
        float u = Mathf.Clamp01((into - atSea) / ThroughTheArch), turned = Mathf.SmoothStep(90f, lies, (u - 0.8f) / 0.2f);
        var at = Vector3.Lerp(gate, new Vector3(off.x, off.y, gate.z), u);
        at.z = Mathf.Lerp(gate.z, off.z, Mathf.SmoothStep(0f, 1f, (u - 0.7f) / 0.3f));
        if (u >= 1f && double.IsInfinity(stills)) stills = world;
        return new ShipNow { there = true, at = at, turn = Quaternion.Euler(0f, turned, 0f) };
    }

    bool Taken(int who) => home != null && home.landfall != null && home.came.here[who];

    public void Step(double dt)
    {
        world += dt;
        ship = Sailed();
        alive.sway.Step(ship.turn, (float)dt);
        bool atThePier = world < sails, still = world > stills + 3.0;
        if (still && !land.there)
        {
            if (!AshoreWay.Find(ship.at, ship.Heading, ground.height, out land)) throw new InvalidOperationException("no beach to land on");
            hands.Clear();
            Asks();
            nextHand = world + 2.0;
        }
        var s = new CarrySeen
        {
            world = world, hour = HourNow, day = (int)(world / Day), gangway = atThePier ? gangway : 0, raisedTo = new List<int>(), land = still ? land : default, newHome = true, singers = singers,
            toTheBeach = i => AboardAlive.DownMetres(i, ground),
            toTheGangway = i => alive.GangwayMetres(i, ground), toTheirPlace = i => alive.DeckMetres(i, gangway, told.now), toTheSide = i => alive.DeckMetres(i, told.land.side, told.now), toTheShore = i => alive.ShoreSeconds(i, told, ship, ground),
        };
        var foot = ship.World(AboardAlive.Outside(land.there ? land.side : 1));
        (s.foot, s.bow) = (new Vector2(foot.x, foot.z), AboardAlive.Bow(ship));
        if (hands.Count > 0 && world >= nextHand && (atThePier || still && told.Settled(world)))
        {
            s.raisedTo.Add(hands.Dequeue());
            nextHand = world + HandEvery;
        }
        if (told.pot != null)
        {
            s.pot = new PotSeen { world = world, seconds = (float)(dt / times), hour = HourNow };
            crewDoes?.Invoke(this, s.pot);
        }
        var had = told.land;
        told.Step(s);
        if (told.land.there && (ground.landed == null || had.shore != told.land.shore))
        {
            (ground.landed, ground.landedTurn) = (new Vector3[CarryPlan.Everybody], new float[CarryPlan.Everybody]);
            AshoreWay.Places(told.land, ground.height, ground.landed, ground.landedTurn);
        }
        if (told.Handed != 0)
        {
            deeds.Land(world, told.Handed);
            landings++;
        }
        if (told.pot?.Kindles(deeds.FirstLanding, deeds.fireBy, deeds.fireAt, told, s.pot) is { } kindled) deeds.Lights(kindled.at, kindled.by);
        if (double.IsInfinity(sails) && hands.Count == 0 && told.Count(CarriedAt.Boarding) == 0 && told.Count(CarriedAt.Aboard) > 0 && world > nextHand) sails = world + 5.0;
        if (keeps) kept.Add((world, told.Text(), deeds.Text, alive.sway.Kept()));
        Lives();
    }

    public void Show(double at)
    {
        int lo = 0, hi = kept.Count - 1;
        while (lo < hi)
        {
            int mid = (lo + hi + 1) / 2;
            if (kept[mid].world <= at + 1e-6) lo = mid;
            else hi = mid - 1;
        }
        if (at != world)
        {
            PeopleCarried.TryRead(kept[lo].told, out told);
            RisingDeeds.TryRead(kept[lo].deeds, out deeds);
            alive.sway = kept[lo].sway;
        }
        world = at;
        ship = Sailed();
        Lives();
    }

    public double HandedAt => deeds.FirstLanding;

    public void AboardAlready(double seconds)
    {
        told.AllOf(CarriedAt.Aboard, world);
        for (int i = 0; i < CarryPlan.People; i++)
            if (!comes(CarryPlan.HouseholdOf(i))) told.people[i] = default;
        (told.sailedOn, told.gathered) = ((int)(world / Day) - 1, world - 1000.0);
        told.BeginsAgain();
        hands.Clear();
        sails = world - atSea - ThroughTheArch + seconds;
    }

    public void SavedAndLoaded()
    {
        if (!PeopleCarried.TryRead(told.Text(), out var read) || !RisingDeeds.TryRead(deeds.Text, out var kept)) throw new InvalidOperationException("not read back: " + told.Text() + " " + deeds.Text);
        read.BeginsAgain();
        (told, deeds) = (read, kept);
    }

    public WholeWay Joined(double at)
    {
        var friend = new WholeWay(seed, laid, rows, frames, at, centre, anchors, lies);
        friend.Hears(this);
        return friend;
    }

    public void Hears(WholeWay other)
    {
        if (!PeopleCarried.TryRead(other.told.Text(), out told) || !RisingDeeds.TryRead(other.deeds.Text, out deeds)) throw new InvalidOperationException("not read back");
        (world, ship) = (other.world, other.ship);
        if (told.land.there && ground.landed == null)
        {
            (ground.landed, ground.landedTurn) = (new Vector3[CarryPlan.Everybody], new float[CarryPlan.Everybody]);
            AshoreWay.Places(told.land, ground.height, ground.landed, ground.landedTurn);
        }
        alive.sway.Step(ship.turn, 0.2f);
        Lives();
    }

    void Lives()
    {
        if (deeds.ashore.Count == 0) return;
        int day = (int)(world / Day);
        string key = deeds.Text + CameAshore.KeyOf(told);
        if (key == homeKey && day == homeDay) return;
        (homeKey, homeDay) = (key, day);
        home = new NewHomeAlive(laid.Plan, deeds, day * Day, centre, rows, frames, Hour, CameAshore.Of(told, ground, seed));
    }

    public NewHomeAlive Home => home;

    public VillageRising Rising => deeds.ashore.Count == 0 ? null : VillageRising.At(world, deeds, null, laid.Plan.places);

    public bool AtHome(int who) => CarryPlan.Guest(who) ? AtHomeToo(who) : Taken(who) && told.people[who].where == CarriedAt.Home;

    public LiveNow Now(int who) => AtHome(who) ? home.Now(who, (float)(world - homeDay * Day)) : alive.Now(who, told, ship, ground, world, HourNow);

    public bool OnTheShip(int who) => told.people[who].where is CarriedAt.Aboard or CarriedAt.Landing or CarriedAt.Boarding;

    public bool Lies(int who, out PersonThing thing, out Vector3 at, out Quaternion turn) => AtHome(who) ? home.Lies(who, (float)(world - homeDay * Day), out thing, out at, out turn) : alive.Lies(who, told, ship, ground, world, out thing, out at, out turn);

    public bool AtHomeToo(int who) => home != null && home.came != null && home.came.here[who];

    public bool RollLies(int hers, out Vector3 at, out Quaternion turn)
    {
        (at, turn) = (default, Quaternion.identity);
        return home != null && home.RollLies(hers, (float)(world - homeDay * Day), out at, out turn);
    }

    public IEnumerable<int> Seen => Enumerable.Range(0, CarryPlan.People).Where(i => Now(i).seen);
}
