using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The day of a village nobody had written people for (#578): few of them, each with a place, a job and somebody by them, read from the village itself. By day two hang fish at a rack, a boat has one at it and one who talks, somebody old sits on a bench and is spoken to, wood is cut where wood is stacked, neighbours meet at a door and children play where the ways come together, while others go along the ways with something in their arms; at supper a household eats before its door, the old on a bench, and in the middle of the village they sit in a ring; at first light doors open, water is fetched and the boats are seen to. Nobody is put where there is no room (StandingRoom), and with none near the job is left undone. The same for every player, since it is worked out from the plan alone. What each does in their city's own clothes is said by Wears.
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

    public static OrdinaryDay Of(string key, Func<SettlementPlan> plan, Func<ITestGround> ground, Func<IEnumerable<(string name, Vector3[] line, float half)>> onlyOn = null)
    {
        lock (days)
        {
            if (!days.TryGetValue(key, out var d)) days[key] = d = new Lazy<OrdinaryDay>(() => new OrdinaryDay(plan(), ground(), onlyOn?.Invoke()));
            return d.Value;
        }
    }

    readonly SettlementPlan plan;
    readonly StandingRoom room;
    readonly Dictionary<PlaceHour, List<Said>> hours = new();
    readonly SettlementBuilding[] homes;
    readonly Vector2 middle;
    readonly bool shore;
    List<Said> now;
    int hourly;

    static float U(int a, int b) => 0.5f + 0.5f * TestGround.Hash(a, b, 5785);

    OrdinaryDay(SettlementPlan plan, ITestGround ground, IEnumerable<(string name, Vector3[] line, float half)> onlyOn)
    {
        this.plan = plan;
        room = new StandingRoom(plan, ground, onlyOn);
        homes = plan.buildings.Where(b => b.household.lived).ToArray();
        if (homes.Length == 0) homes = plan.buildings.ToArray();
        shore = plan.boats.Count > 0 || plan.racks.Count > 0;
        middle = Middle();
        foreach (var hour in new[] { PlaceHour.Dawn, PlaceHour.Noon, PlaceHour.Dusk })
        {
            (now, hourly) = (hours[hour] = new List<Said>(), 100 * (int)hour);
            if (hour == PlaceHour.Dawn) Dawn();
            else if (hour == PlaceHour.Noon) Noon();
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

    static readonly string[] eats = { "eating, on the ground", "talking, on the ground", "nodding, on the ground", "eating, on the ground", "hands in the lap, on the ground" };

    void Ring(Vector2 at, int many, float round, int salt)
    {
        var hub = room.Near(at, 2.5f, p => Enumerable.Range(0, 6).Count(k => room.Free(p + Turned(Vector2.up, 60f * k) * round)) >= 4) ?? at;
        for (int i = 0; i < many; i++)
        {
            bool child = many > 3 && i % 4 == 3;
            Put(hub + Turned(Vector2.up, 360f * (i + 0.3f * U(i, salt)) / many) * round, hub, PlacePose.Floor, child ? "eating, on the ground" : eats[(i + salt) % eats.Length], child, i == many - 2, 0.7f, hub);
        }
    }

    void Supper()
    {
        Ring(middle, Mathf.Clamp(homes.Length / 2, 4, 6), 1.35f, 51);
        foreach (var b in Doors(Few(0.2f, 1, 3), 26))
        {
            var at = Before(b, 2.1f);
            Ring(at, 3, 0.8f, b.seed % 5);
            Put(at + b.front * 1.4f, at, PlacePose.Stand, "holding it out, standing", reach: 1f);
        }
        foreach (var b in Doors(Few(0.35f, 2, 6), 26).Skip(Few(0.2f, 1, 3))) Two(Before(b, 1.5f), b.Across, "a cup in the hand, standing", "talking, standing", U(b.seed, 27) < 0.35f);
        Along(2, PlacePose.Walk, 61);
    }
}
