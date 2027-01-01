using System.Collections.Generic;
using UnityEngine;

// What lies along a great city's worn streets (#1790, brief 503): at the edge of the bare part (CityTrodden.Bare), thick by doors and crossings and thin between, stones set or kicked aside and now and then a log to sit on; where nobody treads, tufts, tall weeds and flowers (StreetWeeds draws them); at a door a mat, a pot, a basket (StreetBeside makes them in the city's own stuffs). Each by the place alone, none in a way, in a doorway, on boards or under a house.
public sealed class StreetSides
{
    public const float Every = 1.15f, NearDoor = 5f, NearCrossing = 9f, Between = 0.28f, DoorFree = 1.3f, Steepest = 0.35f, SeaOver = 0.35f, Clear = 0.25f, MatOut = 0.62f, MatRise = 0.12f, DoorEvery = 0.55f, DoorReach = 3f;
    const int Salt = 5060;
    const float Cell = 8f;

    public readonly struct Thing
    {
        public readonly string kind;
        public readonly Vector2 at, facing;
        public readonly float y;

        public Thing(string kind, Vector2 at, Vector2 facing, float y)
        {
            this.kind = kind;
            this.at = at;
            this.facing = facing;
            this.y = y;
        }
    }

    public readonly List<Thing> things = new();
    public readonly List<(PavingGrowth growth, Vector3 at, Vector2 slope)> growths = new();
    readonly CityPlan plan;
    readonly CityUnderfoot underfoot;
    readonly System.Func<Vector2, float> ground;
    readonly CityHoused houses;
    readonly StreetUpkeep upkeep;
    readonly Dictionary<(int, int), List<(Vector2 at, Vector2 front)>> doors = new();
    readonly Dictionary<(int, int), List<CityStreet>> streets = new();
    readonly List<Vector2> crossings = new();
    readonly float sea;

    StreetSides(CityPlan plan, CityUnderfoot underfoot, System.Func<Vector2, float> ground, float sea)
    {
        this.plan = plan;
        this.underfoot = underfoot;
        this.ground = ground;
        this.sea = sea;
        houses = new CityHoused(plan);
        upkeep = new StreetUpkeep(plan);
    }

    static (int, int) CellOf(Vector2 p) => (Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell));

    static void Into<T>(Dictionary<(int, int), List<T>> cells, Vector2 lo, Vector2 hi, T held)
    {
        var (x0, z0) = CellOf(lo);
        var (x1, z1) = CellOf(hi);
        for (int x = x0; x <= x1; x++)
            for (int z = z0; z <= z1; z++)
            {
                if (!cells.TryGetValue((x, z), out var list)) cells[(x, z)] = list = new List<T>();
                if (!list.Contains(held)) list.Add(held);
            }
    }

    public static StreetSides Lay(CityPlan plan, CityBlocks blocks, CityUnderfoot underfoot, System.Func<Vector2, float> ground, float sea)
    {
        var made = new StreetSides(plan, underfoot, ground, sea);
        if (!CityFloors.Earthen(plan) && !(plan.wornEdges && CityFloors.On)) return made;
        foreach (var d in blocks.Doors()) Into(made.doors, d.door - Vector2.one * NearDoor, d.door + Vector2.one * NearDoor, d);
        foreach (var s in plan.streets) made.Know(s);
        foreach (var a in plan.areas)
            if (CityJoins.IsJoint(a) || a.kind == CityYard.Square) made.crossings.Add(a.at);
        foreach (var s in plan.streets) made.Along(s);
        foreach (var d in blocks.Doors()) made.AtADoor(d.door, d.front);
        foreach (var p in plan.planted) made.OnALedge(p);
        foreach (var p in QuayTrodden.Tufts(plan)) made.Growth(p, NearDoor, 1f);
        return made;
    }

    void Along(CityStreet s)
    {
        if (s.kind == CityStreetKind.Bridge) return;
        foreach (var run in CityFloors.Runs(plan, s, ground))
            if (run.floor == CityFloor.Worn || plan.wornEdges && run.floor == CityFloor.Flags) Along(s, run.line);
    }

    void Know(CityStreet s)
    {
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            Vector2 a = new(pts[k - 1].x, pts[k - 1].z), b = new(pts[k].x, pts[k].z);
            var round = Vector2.one * (s.way.halfWidth + 1f);
            Into(streets, Vector2.Min(a, b) - round, Vector2.Max(a, b) + round, s);
        }
    }

    float U(Vector2 at, int k) => Seeded.Unit(Salt + k, Mathf.RoundToInt(at.x * 16f), Mathf.RoundToInt(at.y * 16f));

    (float near, bool shut) DoorBy(Vector2 at)
    {
        float near = float.MaxValue;
        bool shut = false;
        if (!doors.TryGetValue(CellOf(at), out var held)) return (near, false);
        foreach (var (door, front) in held)
        {
            var off = at - door;
            near = Mathf.Min(near, off.magnitude);
            float ahead = Vector2.Dot(off, front), aside = Mathf.Abs(off.x * front.y - off.y * front.x);
            shut |= ahead > -0.4f && ahead < NearDoor && aside < DoorFree * 0.75f;
        }
        return (near, shut);
    }

    bool OnAWay(Vector2 at, float past)
    {
        if (plan.OffTheMarket(at) < 0f) return true;
        if (!streets.TryGetValue(CellOf(at), out var held)) return false;
        foreach (var s in held)
            if (s.way.Nearest(at, out _) < Trod(s, at) + past) return true;
        return false;
    }

    float Trod(CityStreet s, Vector2 at) => CityFloors.Of(plan, s, KitFloors.Dry) == CityFloor.Worn ? CityTrodden.Bare(upkeep, s, at) : s.way.halfWidth;

    float Thick(Vector2 at, float door)
    {
        float near = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(NearDoor * 0.4f, NearDoor, door)), away = float.MaxValue;
        foreach (var c in crossings) away = Mathf.Min(away, (c - at).magnitude);
        return Mathf.Max(Between, Mathf.Max(near, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(NearCrossing * 0.5f, NearCrossing, away))));
    }

    bool Free(Vector2 at, float past, out Vector2 slope)
    {
        slope = Vector2.zero;
        if (OnAWay(at, past) || houses.Holds(at, Clear) || underfoot.On(at, out _)) return false;
        float h = ground(at);
        if (h < sea + SeaOver) return false;
        slope = new Vector2(ground(at + Vector2.right * 0.3f) - ground(at - Vector2.right * 0.3f), ground(at + Vector2.up * 0.3f) - ground(at - Vector2.up * 0.3f)) / 0.6f;
        return slope.magnitude < Steepest;
    }

    void Along(CityStreet s, List<Vector3> line)
    {
        float next = Every * 0.5f;
        for (int k = 1; k < line.Count; k++)
        {
            Vector2 a = new(line[k - 1].x, line[k - 1].z), way = new Vector2(line[k].x, line[k].z) - a;
            float run = way.magnitude;
            if (run < 1e-3f) continue;
            way /= run;
            Vector2 side = new(way.y, -way.x);
            for (; next < run; next += Every)
                foreach (float hand in new[] { -1f, 1f }) Beside(s, a + way * next, side * hand, way);
            next -= run;
        }
    }

    void Beside(CityStreet s, Vector2 mid, Vector2 outward, Vector2 way)
    {
        float bare = Trod(s, mid);
        var seedAt = mid + outward;
        var edge = mid + outward * bare + way * (Every * (U(seedAt, 1) - 0.5f));
        var (door, shut) = DoorBy(edge);
        if (shut) return;
        float thick = Thick(edge, door), kept = upkeep.At(s, mid).upkeep, wild = Mathf.Lerp(1f, 0.55f, kept);
        if (U(seedAt, 2) < 0.6f * thick)
        {
            var at = edge + outward * (0.25f + 0.5f * U(seedAt, 3));
            if (Free(at, 0.1f, out _)) things.Add(new Thing(StreetBeside.Stones, at, U(seedAt, 4) < 0.5f ? way : outward, ground(at)));
        }
        else if (U(seedAt, 5) < 0.09f * thick)
        {
            var at = edge + outward * (0.55f + 0.3f * U(seedAt, 6));
            if (Free(at, 0.2f, out var slope) && slope.magnitude < 0.12f && Free(at + way * 0.9f, 0.1f, out _) && Free(at - way * 0.9f, 0.1f, out _)) things.Add(new Thing(StreetBeside.Log, at, -outward, ground(at)));
        }
        float gathered = 0.5f + 0.5f * Mathf.Sin(edge.x * 0.71f + 1.9f * Mathf.Sin(edge.y * 0.37f)) * Mathf.Sin(edge.y * 0.53f + 1.3f * Mathf.Sin(edge.x * 0.29f));
        int weeds = Mathf.FloorToInt(5.5f * wild * gathered + 1.2f * U(seedAt, 7));
        for (int n = 0; n < weeds; n++) Growth(edge + outward * (0.1f + 1.3f * U(seedAt, 10 + n)) + way * (1.2f * (U(seedAt, 20 + n) - 0.5f)), door, gathered);
    }

    void Growth(Vector2 at, float door, float gathered)
    {
        if (plan.lashed || !Free(at, 0.02f, out var slope)) return;
        float roll = U(at, 30), tall = U(at, 31);
        var kind = roll < 0.5f ? PavingGrowth.Kind.Tuft : roll < 0.88f ? PavingGrowth.Kind.Weed : PavingGrowth.Kind.Flower;
        float size = (kind == PavingGrowth.Kind.Weed ? Mathf.Lerp(0.9f, 2.6f, tall * tall) : Mathf.Lerp(0.8f, 1.7f, tall)) * Mathf.Lerp(0.8f, 1.15f, gathered) * (door < 3f ? 0.7f : 1f);
        growths.Add((new PavingGrowth(kind, at, size, U(at, 32) * 360f, false, Mathf.Sqrt(U(at, 33))), new Vector3(at.x, ground(at) - 0.02f, at.y), slope));
    }

    void OnALedge(Vector3 p)
    {
        Vector2 at = new(p.x, p.z);
        float roll = U(at, 60), tall = U(at, 61);
        var kind = roll < 0.3f ? PavingGrowth.Kind.Tuft : roll < 0.7f ? PavingGrowth.Kind.Weed : PavingGrowth.Kind.Flower;
        growths.Add((new PavingGrowth(kind, at, Mathf.Lerp(1.5f, 3f, tall), U(at, 62) * 360f, false, Mathf.Sqrt(U(at, 63))), new Vector3(p.x, p.y - 0.02f, p.z), Vector2.zero));
    }

    void AtADoor(Vector2 door, Vector2 front)
    {
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        if (plan.OffTheMarket(door) < 2f || !Outside(door, front, MatOut, out var mat)) return;
        Vector2 side = new(front.y, -front.x);
        if (Mathf.Abs(ground(mat - front * 0.4f) - ground(mat + front * 0.4f)) < MatRise && U(door, 40) < DoorEvery) things.Add(new Thing(StreetBeside.Mat, mat, front, Stands(mat)));
        foreach (float hand in new[] { -1f, 1f })
        {
            float roll = U(door, hand > 0f ? 41 : 42);
            if (roll > DoorEvery || !Outside(door + side * (hand * (1f + 0.35f * U(door, 43))), front, 0.42f, out var at) || DoorBy(at).near < 0.8f || Mathf.Abs(ground(at) - ground(mat)) > 0.3f) continue;
            things.Add(new Thing(roll < DoorEvery * 0.7f ? StreetBeside.Pot : StreetBeside.Basket, at, front, Stands(at)));
        }
    }

    float Stands(Vector2 at) => plan.wornEdges && underfoot.On(at, out float laid) ? Mathf.Max(laid, ground(at)) : ground(at);

    bool Outside(Vector2 from, Vector2 front, float least, out Vector2 at)
    {
        for (float past = least; past < least + DoorReach; past += 0.3f)
        {
            at = from + front * past;
            if (!houses.Holds(at, 0.25f)) return ground(at) > sea + SeaOver && (plan.wornEdges || !underfoot.On(at, out _));
        }
        at = from;
        return false;
    }

    public string Said()
    {
        var many = new SortedDictionary<string, int>(System.StringComparer.Ordinal);
        foreach (var t in things) many[t.kind] = many.TryGetValue(t.kind, out int n) ? n + 1 : 1;
        var parts = new List<string>();
        foreach (var kv in many) parts.Add(kv.Value + " " + kv.Key);
        return "along the streets: " + string.Join(", ", parts) + $", {growths.Count} plants";
    }
}
