using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The day of a village nobody had written people for (#578): few of them, each with a place, a job and somebody by them, read from the village itself. By day two hang fish at a rack, a boat has one at it and one who talks, somebody old sits on a bench and is spoken to, wood is cut where wood is stacked, neighbours meet at a door and children play where the ways come together, while others go along the ways with something in their arms; at supper (#595) the village sits in a ring round a fire with a pot over it, or, where it has a long table, at that, a household or two round a cloth before their door, the last to come sitting down with the others, and all of them go in one by one afterwards (Visit: from their own door and back); the middle of each is a Supper; at first light doors open, water is fetched and the boats are seen to. Nobody is put where there is no room (StandingRoom), and with none near the job is left undone. The same for every player, since it is worked out from the plan alone. What each does in their city's own clothes is said by Wears.
public sealed class OrdinaryDay
{
    public const float Apart = 0.8f, Together = 1.05f, Reach = 2.2f, SameFloor = 0.4f;

    readonly struct Said
    {
        public readonly PlacePerson who;
        public readonly string act;

        public Said(PlacePerson who, string act) => (this.who, this.act) = (who, act);
    }

    static readonly Dictionary<string, Lazy<OrdinaryDay>> days = new();

    public static OrdinaryDay Of(string key, Func<SettlementPlan> plan, Func<ITestGround> ground, Func<IEnumerable<(string name, Vector3[] line, float half)>> onlyOn = null, bool longTable = false)
    {
        lock (days)
        {
            if (!days.TryGetValue(key, out var d)) days[key] = d = new Lazy<OrdinaryDay>(() => new OrdinaryDay(plan(), ground(), onlyOn?.Invoke(), longTable));
            return d.Value;
        }
    }

    readonly SettlementPlan plan;
    readonly StandingRoom room;
    readonly Dictionary<PlaceHour, List<Said>> hours = new();
    readonly SettlementBuilding[] homes;
    readonly Vector2 middle;
    readonly bool shore, longTable;
    List<Said> now;
    int hourly;

    static float U(int a, int b) => 0.5f + 0.5f * TestGround.Hash(a, b, 5785);

    OrdinaryDay(SettlementPlan plan, ITestGround ground, IEnumerable<(string name, Vector3[] line, float half)> onlyOn, bool longTable)
    {
        this.plan = plan;
        this.longTable = longTable;
        room = new StandingRoom(plan, ground, onlyOn);
        homes = plan.buildings.Where(b => b.household.lived).ToArray();
        if (homes.Length == 0) homes = plan.buildings.ToArray();
        shore = plan.boats.Count > 0 || plan.racks.Count > 0;
        middle = Middle();
        foreach (var hour in new[] { PlaceHour.Dawn, PlaceHour.Noon, PlaceHour.Dusk })
        {
            (now, hourly) = (hours[hour] = new List<Said>(), 100 * (int)hour);
            if (hour == PlaceHour.Dawn) Dawn();
            else if (hour == PlaceHour.Noon)
            {
                Noon();
                Comes(0, float.NaN, float.NaN, GoesInFrom, GoesInBy);
            }
            else Supper();
        }
    }

    public int Count => hours.Values.Max(h => h.Count);

    public IEnumerable<PlacePerson> At(PlaceHour hour) => hours[hour].Select(s => s.who);

    public (string outfit, string act) Wears(PlacePerson p)
    {
        var hour = hours[(PlaceHour)(p.number / 100 % 3)];
        int i = p.number % 100;
        return i < hour.Count ? (null, hour[i].act) : default;
    }

    Vector2 Middle()
    {
        var sum = Vector2.zero;
        foreach (var b in homes) sum += b.at;
        var heart = homes.Length == 0 ? Vector2.zero : sum / homes.Length;
        var at = plan.ways.SelectMany(w => w.line).Where(p => room.Near(p, 1.5f) != null).ToArray();
        float Open(Vector2 p) => Enumerable.Range(0, 12).Count(k => room.Free(p + new Vector2(Mathf.Sin(k * Mathf.PI / 6f), Mathf.Cos(k * Mathf.PI / 6f)) * 2f));
        return at.Length == 0 ? heart : at.OrderBy(p => (p - heart).magnitude - 1.6f * Open(p)).First();
    }

    static float Bearing(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float s = Mathf.Sin(degrees * Mathf.Deg2Rad), c = Mathf.Cos(degrees * Mathf.Deg2Rad);
        return new Vector2(v.x * c + v.y * s, v.y * c - v.x * s);
    }

    Vector2? Put(Vector2 want, Vector2 faces, PlacePose pose, string act = null, bool child = false, bool old = false, float reach = Reach, Vector2? by = null)
    {
        bool Alone(Vector2 p) => now.All(o => (new Vector2(o.who.at.x, o.who.at.z) - p).magnitude > Apart) && (by is not { } with || (with - p).magnitude < Together * 1.7f && Mathf.Abs(room.Floor(with) - room.Floor(p)) < SameFloor);
        if (room.Near(want, reach, Alone) is not { } at) return null;
        int n = hourly + now.Count;
        float tall = child ? 1.02f + 0.22f * U(n, 1) : old ? 1.54f + 0.12f * U(n, 2) : 1.58f + 0.2f * U(n, 3);
        var to = faces - at;
        now.Add(new Said(new PlacePerson(new Vector3(at.x, room.Floor(at), at.y), to.sqrMagnitude > 1e-4f ? Bearing(to) : 360f * U(n, 4), pose, n, tall, null, old), act));
        return at;
    }

    void Two(Vector2 at, Vector2 along, string says, string hears, bool oldOne = false, bool withChild = false)
    {
        along = along.normalized;
        if (Put(at - along * (Together * 0.5f), at, PlacePose.Stand, says, false, oldOne) is not { } first) return;
        int own = now.Count - 1;
        if (Put(first + along * Together, first, PlacePose.Stand, hears, withChild, false, 1.2f, first) is not { } second)
        {
            now.RemoveAt(own);
            return;
        }
        Turn(own, second);
    }

    void Turn(int i, Vector2 to)
    {
        var p = now[i].who;
        now[i] = new Said(new PlacePerson(p.at, Bearing(to - new Vector2(p.at.x, p.at.z)), p.pose, p.number, p.tall, p.cloth, p.old), now[i].act);
    }

    static Vector2 Before(SettlementBuilding b, float out_)
    {
        float door = b.kit == null ? CottageDress.DoorAt(b) + 0.45f : b.wide * 0.5f + (b.mirrored ? -b.doorOff : b.doorOff);
        return CottageDress.Corner(b) + b.Across * door + b.front * out_;
    }

    IEnumerable<T> Some<T>(IEnumerable<T> all, Func<T, Vector2> at, int most) => all.OrderBy(t => (at(t) - middle).magnitude).Take(most);

    IEnumerable<(QuarterThing kind, Vector2 at, float turn)> Things(int most, params QuarterThing[] of) => Some(plan.things.Where(t => Array.IndexOf(of, t.kind) >= 0), t => t.at, most);

    void Racks(int most)
    {
        foreach (var (from, to) in Some(plan.racks, r => (r.from + r.to) * 0.5f, most))
        {
            Vector2 at = (from + to) * 0.5f, along = (to - from).normalized, side = new(along.y, -along.x);
            if (room.Near(at + side * 0.75f, 0.6f) == null) side = -side;
            if (Put(at + side * 0.75f - along * 0.55f, at - along * 0.55f, PlacePose.Reach, "hanging fish, standing", reach: 0.9f) is not { } first) continue;
            Put(first + along * 1.15f, first + along * 1.15f - side, U(now.Count, 6) < 0.6f ? PlacePose.Reach : PlacePose.Carry, null, reach: 1f, by: first);
        }
    }

    void Boats(int most, bool sets)
    {
        foreach (var (at, heading, _) in Some(plan.boats, b => b.at, most))
        {
            var along = new Vector2(Mathf.Sin(heading * Mathf.Deg2Rad), Mathf.Cos(heading * Mathf.Deg2Rad));
            var side = new Vector2(along.y, -along.x) * (U(now.Count, 7) < 0.5f ? 1f : -1f);
            if (Put(at + side * 1.25f, at, PlacePose.Work, sets ? "hauling" : "scraping a hull", reach: 1.6f) is { } first) Put(first + side * 0.5f + along * 1f, first, PlacePose.Stand, sets ? "listening, standing" : "talking, standing", old: !sets, reach: 1.3f, by: first);
        }
    }

    void Benches(int most, string sits)
    {
        foreach (var (_, at, turn) in Things(most, QuarterThing.Bench))
        {
            var out_ = new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));
            if (!room.Free(at + out_ * 0.9f)) out_ = -out_;
            if (Put(at + out_ * 1.1f, at, PlacePose.Stand, "talking, standing", reach: 0.8f) is not { } stood) continue;
            Put(stood + Turned(out_, 90f) * 0.95f, stood, PlacePose.Floor, sits, old: true, reach: 1f, by: stood);
        }
    }

    void Wood()
    {
        foreach (var (_, at, _) in Things(2, QuarterThing.Woodpile, QuarterThing.Hurdle, QuarterThing.Stones))
            if (Put(at + (middle - at).normalized * 1.1f, at, PlacePose.Work, "hammering", reach: 1.5f) is { } first)
                Put(first + (middle - at).normalized * 1.1f, first, PlacePose.Carry, null, reach: 1.2f, by: first);
    }

    void Nets(int most)
    {
        foreach (var (_, at, _) in Things(most, QuarterThing.NetHeap, QuarterThing.Coil, QuarterThing.Basket))
            if (Put(at + (middle - at).normalized * 0.85f, at, PlacePose.Floor, "twisting cord, on the ground", reach: 1.3f) is { } first)
                Put(first + (middle - at).normalized, first, PlacePose.Floor, "talking, on the ground", reach: 1.2f, by: first);
    }

    void Along(int many, PlacePose pose, int salt)
    {
        var ways = plan.ways.Where(w => w.line.Length > 1).ToArray();
        for (int i = 0; i < many && ways.Length > 0; i++)
        {
            var line = ways[(int)(U(i, salt) * ways.Length) % ways.Length].line;
            int k = 1 + (int)(U(i, salt + 1) * (line.Length - 1)) % (line.Length - 1);
            Vector2 a = line[k - 1], b = line[k], at = Vector2.Lerp(a, b, U(i, salt + 2)), way = U(i, salt + 3) < 0.5f ? b - a : a - b;
            Put(at, at + way.normalized * 50f, i % 3 == 2 ? PlacePose.Walk : pose, null, reach: 1.4f);
        }
    }

    int Few(float share, int least, int most) => Mathf.Clamp(Mathf.RoundToInt(homes.Length * share), least, most);

    IEnumerable<SettlementBuilding> Doors(int most, int salt) => homes.OrderBy(b => U(b.seed, salt)).Take(most);

    const float GoesInFrom = 16.1f, GoesInBy = 16.75f;

    void Dawn()
    {
        Boats(Few(0.2f, 1, 3), true);
        foreach (var b in Doors(Few(0.3f, 2, 5), 21)) Two(Before(b, 1.6f), b.Across, "talking, standing", "listening, standing");
        Along(Few(0.3f, 2, 5), PlacePose.Carry, 31);
    }

    void Noon()
    {
        if (shore)
        {
            Racks(Few(0.25f, 1, 3));
            Boats(Few(0.2f, 1, 3), false);
        }
        Benches(2, "nodding, on the ground");
        Wood();
        Nets(Few(0.1f, 1, 2));
        foreach (var b in Doors(Few(0.2f, 2, 3), 22)) Two(Before(b, 1.7f), b.Across, "talking, standing", U(b.seed, 23) < 0.5f ? "hands on the hips, standing" : "nodding, standing", U(b.seed, 24) < 0.3f, U(b.seed, 25) < 0.3f);
        for (int i = 0; i < 3; i++) Put(middle + Turned(Vector2.up, 120f * i) * 1.6f, middle, PlacePose.Play, i == 0 ? "clapping, standing" : null, true);
        Along(Few(0.2f, 2, 4), PlacePose.Carry, 41);
    }

    readonly List<Supper> suppers = new();
    readonly Dictionary<int, (float comes, float goes)> hoursOf = new();
    readonly Dictionary<int, TownVisit> visits = new();

    public IReadOnlyList<Supper> Suppers => suppers;

    public (RainRun[] runs, bool[] dry) InTheRain(PlaceHour hour) => RainRuns.Of(room, At(hour).ToArray(), null, plan.buildings.Select(b => Before(b, 0.85f)).ToArray());

    public const float SupperFrom = 17f, SetOutFrom = 16.9f, Late = 18.45f, AllIn = 22.4f, RingRound = 1.5f, ClothRound = 0.98f, CookRound = 0.66f, CookAt = -35f;
    const float Gap = 70f, DoorWithin = 1f, FarFromHome = 48f;

    public TownVisit Visit(PlacePerson p)
    {
        if (!hoursOf.TryGetValue(p.number, out var between)) return null;
        lock (visits)
        {
            if (visits.TryGetValue(p.number, out var known)) return known;
            var ways = new FootWays(room);
            Vector3[] way = null;
            foreach (var c in ways.Reach(p.at, FarFromHome))
            {
                var at = new Vector2(c.at.x, c.at.z);
                if (!homes.Any(b => (Before(b, 0.85f) - at).magnitude < DoorWithin)) continue;
                way = ways.Way(c);
                Array.Reverse(way);
                break;
            }
            return visits[p.number] = new TownVisit(between.comes, between.goes, way);
        }
    }

    public TownPerson One(PlacePerson p) => new(p) { does = Wears(p).act, visit = Visit(p) };

    void Comes(int since, float from, float to, float goesFrom, float goesTo)
    {
        for (int i = since; i < now.Count; i++)
        {
            int n = now[i].who.number;
            hoursOf.TryAdd(n, (float.IsNaN(from) ? float.NaN : Mathf.Lerp(from, to, U(n, 11)), Mathf.Lerp(goesFrom, goesTo, now[i].who.Young ? 0.3f * U(n, 12) : U(n, 12))));
        }
    }

    static Vector2 Way(float degrees) => Turned(Vector2.up, degrees);

    static string Eats(int i, bool seated) => i % 4 == 2 ? seated ? "eating, on a seat" : "eating, on the ground" : (i % 4 == 3 ? "at supper: Listens, " : "at supper: Sups, ") + (seated ? "Seat" : "Floor");

    Vector3 On(Vector2 at) => new(at.x, room.Floor(at), at.y);

    void Ring(SupperKind kind, Vector2 at, int many, float round, int late, float away)
    {
        float Seat(float gap, int i) => gap + Gap * 0.5f + (360f - Gap) * (i + 0.5f) / many;
        int Room(Vector2 hub, float gap) => Enumerable.Range(0, many).Count(i => room.Free(hub + Way(Seat(gap, i)) * round)) - (kind == SupperKind.Fire && !room.Free(hub + Way(gap + CookAt) * CookRound) ? 2 : 0);
        var hub = room.Near(at, away, p => Enumerable.Range(0, 6).Max(k => Room(p, 60f * k)) == many) ?? room.Near(at, away * 1.7f, p => Enumerable.Range(0, 6).Max(k => Room(p, 60f * k)) >= many - 1);
        if (hub is not { } middle_) return;
        float gap = 60f * Enumerable.Range(0, 6).OrderByDescending(k => Room(middle_, 60f * k)).ThenBy(k => U(now.Count, 13 + k)).First();
        int first = now.Count;
        for (int i = 0; i < many; i++)
        {
            bool child = many > 3 && i % 4 == 3;
            Put(middle_ + Way(Seat(gap, i)) * round, middle_, PlacePose.Floor, Eats(i + first, false), child, i == 1, 0.4f, middle_);
        }
        if (now.Count - first < 2)
        {
            now.RemoveRange(first, now.Count - first);
            return;
        }
        Arrive(first, late);
        if (kind == SupperKind.Fire) Cook(middle_, gap + CookAt);
        suppers.Add(new Supper(kind, On(middle_), gap, round, hourly + suppers.Count));
    }

    void Arrive(int first, int late)
    {
        int last = now.Count - late;
        for (int i = last; i < now.Count; i++) hoursOf[now[i].who.number] = (Late + 0.5f * U(now[i].who.number, 14), Mathf.Lerp(20.6f, 21.6f, U(now[i].who.number, 15)));
        Comes(first, SupperFrom + 0.25f, SupperFrom + 0.95f, 20.3f, 21.7f);
    }

    void Cook(Vector2 fire, float turn)
    {
        int own = now.Count;
        if (Put(fire + Way(turn) * CookRound, fire, PlacePose.Work, "at supper: Ladles, Stand", old: true, reach: 0f) != null) Comes(own, SupperFrom + 0.02f, SupperFrom + 0.1f, 20.2f, 20.5f);
    }

    bool Table(Vector2 at, int many, int late)
    {
        const float apart = 0.64f;
        int side = (many + 1) / 2;
        Vector2 Seat(Vector2 hub, Vector2 along, int i) => hub + along * (apart * (i / 2 - (side - 1) * 0.5f)) + new Vector2(along.y, -along.x) * (i % 2 == 0 ? BenchOff : -BenchOff);
        for (int k = 0; k < 6; k++)
        {
            var along = Way(30f * k);
            bool Fits(Vector2 p) => Enumerable.Range(0, side * 2).All(i => room.Free(Seat(p, along, i))) && Mathf.Abs(room.Floor(p + along * 1.3f) - room.Floor(p - along * 1.3f)) < 0.12f && room.Free(p + along * 1.3f) && room.Free(p - along * 1.3f);
            if (room.Near(at, 9f, Fits) is not { } hub) continue;
            int first = now.Count;
            for (int i = 0; i < many; i++)
            {
                var to = Seat(hub, along, i);
                now.Add(Seated(to, hub + along * Vector2.Dot(to - hub, along), i == many - 3, Eats(i, true)));
            }
            Arrive(first, late);
            suppers.Add(new Supper(SupperKind.Table, On(hub), Bearing(new Vector2(-along.y, along.x)), BenchOff, hourly));
            foreach (float off in new[] { 2.9f, -2.9f })
                if (room.Near(hub + along * off, 0.9f, p => (p - hub).magnitude > 2.5f && room.Free(p + (p - hub).normalized * CookRound)) is { } fire)
                {
                    Cook(fire, Bearing(fire - hub));
                    suppers.Add(new Supper(SupperKind.Fire, On(fire), Bearing(fire - hub) - CookAt, CookRound, hourly + 1));
                    break;
                }
            return true;
        }
        return false;
    }

    public const float BenchOff = 0.66f;

    Said Seated(Vector2 at, Vector2 faces, bool child, string act)
    {
        int n = hourly + now.Count;
        return new Said(new PlacePerson(On(at), Bearing(faces - at), PlacePose.Floor, n, child ? 1.02f + 0.22f * U(n, 1) : 1.58f + 0.2f * U(n, 3), null, n % 7 == 3), act);
    }

    void Supper()
    {
        int many = Mathf.Clamp(homes.Length / 2 + 1, 4, 6);
        if (!longTable || !Table(middle, Mathf.Clamp(homes.Length / 2 + 3, 6, 8), 2)) Ring(SupperKind.Fire, middle, many, RingRound, 2, 7f);
        foreach (var b in Doors(Few(0.2f, 1, 3), 26)) Ring(SupperKind.Cloth, Before(b, 2.2f), 3, ClothRound, 1, 1.6f);
        int stands = now.Count;
        foreach (var b in Doors(Few(0.35f, 2, 6), 26).Skip(Few(0.2f, 1, 3))) Two(Before(b, 1.5f), b.Across, "a cup in the hand, standing", "talking, standing", U(b.seed, 27) < 0.35f);
        Along(2, PlacePose.Walk, 61);
        Comes(stands, float.NaN, float.NaN, 20.8f, AllIn);
    }
}
