using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A farmstead, a hamlet or a small village laid by rules on an island it has never seen (HomesMaker.Lay), in its people's hand (HomesHand): it finds where a boat lands, the driest gentle ground near the place the plan names for its middle, then sets the houses round a green, along a lane or in knots by twos and threes, the first with its back to the weather so the rest stand in its lee, every door reached on foot from the landing (over the island's own paths when the shore is far), the well low by the middle, a few beds of its own earth, and one odd thing on the height, by the shore or in the middle; over a farmstead that lies inland, one thing more on the brow of its hill, on the skyline as a boat sees it. What cannot be laid is said (faults). The same island always gives the same place.
public enum HomesShape { Green, Lane, Knots }

public sealed class HomesHouse
{
    public HomesLot lot;
    public Vector2 at, front;
    public float floor;
    public int seed;

    public Vector2 Across => new(-front.y, front.x);
    public Vector2 Spot(float across, float ahead) => at + Across * across + front * ahead;
    public Vector2 Door(HomesHand hand) => Spot(hand.DoorOff(this), lot.deep * 0.5f);

    public float Outside(Vector2 p)
    {
        var d = p - at;
        float x = Mathf.Abs(Vector2.Dot(d, Across)) - lot.wide * 0.5f, z = Mathf.Abs(Vector2.Dot(d, front)) - lot.deep * 0.5f;
        return x > 0f && z > 0f ? Mathf.Sqrt(x * x + z * z) : Mathf.Max(x, z);
    }

    public IEnumerable<Vector2> Over(float past, float step = 0.25f)
    {
        for (float a = -0.5f; a <= 0.501f; a += step)
            for (float b = -0.5f; b <= 0.501f; b += step) yield return Spot(a * (lot.wide + 2f * past), b * (lot.deep + 2f * past));
    }
}

public readonly struct HomesBed
{
    public readonly Vector2 at, along;
    public readonly float wide, deep, floor;
    public readonly int crop;

    public HomesBed(Vector2 at, Vector2 along, float wide, float deep, float floor, int crop)
    {
        this.at = at;
        this.along = along;
        this.wide = wide;
        this.deep = deep;
        this.floor = floor;
        this.crop = crop;
    }

    public Vector2 Up => new(-along.y, along.x);
    public Vector2 Spot(float a, float b) => at + along * a + Up * b;

    public float Outside(Vector2 p)
    {
        var d = p - at;
        return Mathf.Max(Mathf.Abs(Vector2.Dot(d, along)) - wide * 0.5f, Mathf.Abs(Vector2.Dot(d, Up)) - deep * 0.5f);
    }
}

public sealed class HomesLaid
{
    public string key;
    public IslandHome home;
    public IslandHomeGround ground;
    public HomesHand hand;
    public HomesShape shape;
    public Vector2 middle, well, landing, seaward, oddAt;
    public Vector2? browAt;
    public HomesOdd odd;
    public readonly List<HomesHouse> houses = new();
    public readonly List<HomesHouse> apart = new();
    public readonly List<HomesBed> beds = new();
    public readonly List<(Vector2[] line, float half)> ways = new();
    public readonly List<(Vector2[] line, float half)> yards = new();
    public readonly List<string> faults = new(), leftOut = new();
    public Vector2[] road;
    public Vector2? brow;
    public bool byTheShore;
    public int remade;
    public (Vector2[] line, float half, float[] level)? deck;
    public readonly List<(Vector2 at, float reach, string what, float turn)> spots = new();
    public Func<Vector2, float> level;
    SettlementPlan plan;

    public IEnumerable<HomesHouse> Homes => houses.Where(h => h.lot.part == HomesPart.Home);
    public int People => houses.Sum(h => h.lot.People);
    public Vector2 Lee => -ground.Weather;

    public float ToWays(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var (line, half) in ways)
            for (int k = 1; k < line.Length; k++) best = Mathf.Min(best, WornNet.Segment(p, line[k - 1], line[k]) - half);
        return best;
    }

    public IEnumerable<Vector2> Stands() => Plan().pieces.Select(p => new Vector2(p.corner.x, p.corner.z));

    public SettlementPlan Plan()
    {
        if (plan != null) return plan;
        plan = new SettlementPlan(key);
        foreach (var h in houses)
        {
            plan.buildings.Add(hand.Building(h, h.seed, home.island.recipe.biome.id));
            plan.pads.Add(new EarthPad(h.at + h.front * 0.1f, h.lot.wide + 0.5f, h.lot.deep + 0.9f, FishingQuarter.Bearing(h.front), h.floor - 0.06f, 0.8f));
        }
        foreach (var b in beds) plan.pads.Add(new EarthPad(b.at, b.wide, b.deep, FishingQuarter.Bearing(b.Up), b.floor, 0.9f));
        plan.ways.AddRange(ways);
        plan.ways.AddRange(yards);
        var l = new HomesLaying(this, new GroundWorks((x, z) => ground.Height(x, z), (x, z) => GroundWorks.EarthStands, plan.Worked()));
        level = p => Mathf.Max(l.High(p), plan.DeckAt(p));
        hand.Lay(l);
        if (!byTheShore && hand.Marked) HomesBrow.Lay(l);
        if (browAt is { } brow && hand.Brow is { } top)
        {
            l.taken.Add((brow, top.reach, top.name, 0f));
            l.Put(top.name, brow, HomesLaying.Heading(-seaward), top.make);
        }
        plan.pieces.AddRange(l.pieces);
        spots.AddRange(l.taken);
        if (deck is { } d) plan.decks.Add(d);
        return plan;
    }
}

public sealed class HomesMaker
{
    public const float Rise = 0.95f, RiseLeast = 0.45f, Steep = 0.24f, FallMost = 1.5f, SteepLeast = 0.38f, ShoreRise = 0.6f, FallLeast = 2.3f, Between = 1.7f, StepOut = 1.5f, ShoreWithin = 125f, BedFall = 1.2f, ClimbMost = 7f, ClimbVillage = 13f, HighFree = 6f, HighCost = 0.09f;
    public const int HomesLeast = 4;
    const int RemakesMost = 14;

    readonly IslandHome home;
    readonly HomesHand hand;
    readonly HashSet<(int, int)> struck;
    readonly HomesLaid laid;
    readonly IslandHomeGround g;
    readonly int seed;
    readonly float rise, steep, fall;
    readonly bool byRoad;
    readonly List<Vector2[]> roads = new();
    WayField field;

    HomesMaker(IslandHome home, HomesHand hand, string key, IslandHomeGround ground, HashSet<(int, int)> struck, float rise, bool hard, bool byRoad)
    {
        steep = hard ? SteepLeast : Steep;
        fall = hard ? FallLeast : FallMost;
        this.byRoad = byRoad;
        this.home = home;
        this.hand = hand;
        this.struck = struck;
        this.rise = rise;
        g = ground;
        seed = home.Seed;
        laid = new HomesLaid { key = key, home = home, ground = ground, hand = hand };
    }

    public static HomesLaid Lay(IslandHome home, string key = null, HomesHand hand = null, Func<Vector2, float> drawn = null)
    {
        hand ??= HomesHands.Of(home.people);
        if (hand == null) return null;
        key ??= $"home-{home.worldSeed}-{home.island.key}-{(int)home.kind}";
        var ground = new IslandHomeGround(home, key, drawn);
        HomesLaid best = null;
        foreach (var (rise, hard, byRoad) in new[] { (Rise, false, false), (RiseLeast, false, false), (Rise, true, false), (Rise, false, true), (RiseLeast, true, true) })
        {
            var struck = new HashSet<(int, int)>();
            for (int n = 0; n < RemakesMost; n++)
            {
                var maker = new HomesMaker(home, hand, key, ground, struck, rise, hard, byRoad);
                var made = maker.Whole();
                made.remade = n;
                if (best == null || made.faults.Count < best.faults.Count || made.faults.Count == best.faults.Count && made.houses.Count > best.houses.Count) best = made;
                if (made.faults.Count == 0 || !maker.Strike()) break;
            }
            if (best.faults.Count == 0) break;
        }
        ground.kept = p => best.houses.Any(h => h.Outside(p) < 5f) || best.beds.Any(b => b.Outside(p) < 2.5f) || best.ToWays(p) < 2.2f || Vector2.Distance(p, best.middle) < 9f || Vector2.Distance(p, best.landing) < 9f || Vector2.Distance(p, best.oddAt) < 5f || (best.browAt ?? best.brow) is { } brow && Vector2.Distance(p, brow) < 26f ? 1f : 0f;
        return best;
    }

    static float U(int seed, int k, int salt) => HomesHands.U(seed, k, salt);

    readonly List<(Vector2 step, (int, int) slot, string name)> doors = new();
    readonly List<(int, int)> unreached = new();

    bool Strike()
    {
        foreach (var s in unreached) struck.Add(s);
        return unreached.Count > 0;
    }

    HomesLaid Whole()
    {
        Shore();
        Middle();
        if (!laid.byTheShore)
        {
            laid.road = Road() ?? OwnRoad();
            if (laid.road == null) laid.faults.Add("no path comes to it from the shore");
        }
        Field();
        Houses();
        Well();
        Beds();
        Odd();
        Ways();
        Brow();
        foreach (var h in laid.houses)
        {
            var door = h.Door(hand);
            laid.yards.Add((new[] { door + h.front * 0.6f, door + h.front * 2.4f + (laid.middle - door).normalized * 1.2f }, 1.5f));
        }
        float worn = home.kind == HomesKind.Farmstead ? 3.4f : 4.4f;
        laid.yards.Add((new[] { laid.middle - laid.seaward * 1.2f, laid.middle + laid.seaward * 1.2f }, worn));
        return laid;
    }

    public static Landing? LandingOf(IslandShape shape, IslandSite site)
    {
        var landings = IslandCheck.Landings(shape);
        if (landings.Count == 0) return null;
        var roads = shape.ways.Where(w => w.kind != WayKind.Bridge).SelectMany(w => w.points).Select(p => new Vector2(p.x, p.z)).ToArray();
        float ToRoads(Vector2 p) => roads.Length == 0 ? 0f : roads.Min(q => Vector2.Distance(p, q));
        return landings.OrderBy(l => Vector2.Distance(l.shore, site.at) is var d && d < ShoreWithin ? d : d + 3f * ToRoads(l.shore)).First();
    }

    void Shore()
    {
        var at = g.Here(home.site.at);
        if (LandingOf(home.shape, home.site) is not { } best)
        {
            laid.faults.Add("the island has no landing");
            return;
        }
        foreach (var w in home.shape.ways)
            if (w.kind != WayKind.Bridge) roads.Add(w.points.Select(p => g.Here(new Vector2(p.x, p.z))).ToArray());
        var shore = g.Here(best.shore);
        var sea = Seaward(shore, IslandShape.Compass(best.bearing));
        for (float s = 0f; s < 24f && g.Height(shore.x, shore.y) < 0.5f; s += 0.5f) shore -= sea * 0.5f;
        laid.landing = shore;
        laid.seaward = Seaward(shore, sea);
        laid.byTheShore = !byRoad && Vector2.Distance(shore, at) < ShoreWithin;
    }

    Vector2 Seaward(Vector2 p, Vector2 near)
    {
        Vector2 best = near;
        float least = float.MaxValue;
        for (int k = 0; k < 24; k++)
        {
            var way = IslandShape.Compass(15f * k);
            float mean = 0f;
            foreach (float d in new[] { 6f, 12f, 20f, 30f }) mean += Mathf.Clamp(g.Height(p.x + way.x * d, p.y + way.y * d), -6f, 6f);
            mean -= 2f * Vector2.Dot(way, near);
            if (mean >= least) continue;
            least = mean;
            best = way;
        }
        return best;
    }

    bool Dry(Vector2 p, float over) => g.Height(p.x, p.y) >= over && !g.Wet(p.x, p.y);

    void Middle()
    {
        var at = g.Here(home.site.at);
        float reach = home.kind == HomesKind.Farmstead ? 36f : 78f, room = home.kind == HomesKind.Farmstead ? 12f : home.kind == HomesKind.Hamlet ? 20f : 28f;
        const float step = 4f;
        int n = Mathf.CeilToInt((reach + room) / step);
        var good = new bool[2 * n + 1, 2 * n + 1];
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
            {
                var p = at + new Vector2(i, j) * step;
                good[i + n, j + n] = Dry(p, rise + 0.1f) && TestGrounds.Slope(g, p.x, p.y) < steep;
            }
        float top = float.MinValue;
        int r = Mathf.RoundToInt(room / step), m = Mathf.RoundToInt(reach / step);
        for (int j = -m; j <= m; j++)
            for (int i = -m; i <= m; i++)
            {
                if (!good[i + n, j + n]) continue;
                var p = at + new Vector2(i, j) * step;
                int all = 0, held = 0;
                for (int b = -r; b <= r; b++)
                    for (int a = -r; a <= r; a++)
                    {
                        if (a * a + b * b > r * r) continue;
                        all++;
                        if (good[i + a + n, j + b + n]) held++;
                    }
                var down = SettlementSums.Downhill(g, p.x, p.y);
                float score = 3.2f * held / all - Vector2.Distance(p, at) / 70f - (laid.byTheShore ? Mathf.Max(0f, Vector2.Distance(p, laid.landing) - 30f) / 60f : 0f) - 2f * Vector2.Dot(down, g.Weather) - 2.4f * down.magnitude - (laid.byTheShore ? HighCost * Mathf.Max(0f, g.Height(p.x, p.y) - HighFree) : 0f);
                if (score <= top) continue;
                top = score;
                laid.middle = p;
            }
        if (top > float.MinValue) return;
        laid.middle = at;
        laid.faults.Add("no dry gentle ground");
    }

    void Field()
    {
        float around = home.kind == HomesKind.Farmstead ? 44f : home.kind == HomesKind.Hamlet ? 58f : 74f;
        Vector2 lo = laid.middle - Vector2.one * around, hi = laid.middle + Vector2.one * around;
        if (laid.byTheShore)
        {
            lo = Vector2.Min(lo, laid.landing - Vector2.one * 16f);
            hi = Vector2.Max(hi, laid.landing + Vector2.one * 16f);
        }
        lo = new Vector2(Mathf.Floor(Mathf.Max(1f, lo.x)), Mathf.Floor(Mathf.Max(1f, lo.y)));
        hi = new Vector2(Mathf.Ceil(Mathf.Min(g.Size - 1f, hi.x)), Mathf.Ceil(Mathf.Min(g.Size - 1f, hi.y)));
        float Going(Vector2 p) => !Dry(p, 0.25f) ? WayField.Closed : 1f + 0.4f * SettlementSums.Noise(p.x / 12f, p.y / 12f, 9761);
        bool Leads(Vector2 p) => laid.byTheShore ? Vector2.Distance(p, laid.landing) < 3f : laid.road != null && Enumerable.Range(1, laid.road.Length - 1).Any(k => WornNet.Segment(p, laid.road[k - 1], laid.road[k]) < 1.4f);
        field = new WayField(lo, hi, g.Height, Going, Leads);
    }

    IEnumerable<(Vector2 at, Vector2 front)> Slots(HomesLot lot, int k, int of)
    {
        foreach (var s in Slots(laid.shape, lot, k, of)) yield return s;
        foreach (HomesShape other in Enum.GetValues(typeof(HomesShape)))
            if (other != laid.shape)
                foreach (var s in Slots(other, lot, k, of)) yield return s;
        for (int t = 0; t < 420; t++)
        {
            float a = t * 137.5f, off = 9f + 1.9f * Mathf.Sqrt(t);
            var p = laid.middle + IslandShape.Compass(a) * off;
            yield return (p, IslandShape.Compass(a + 180f + 60f * (U(seed, k + t, 9799) - 0.5f)));
        }
    }

    IEnumerable<(Vector2 at, Vector2 front)> Slots(HomesShape shape, HomesLot lot, int k, int of)
    {
        var toSea = laid.byTheShore ? (laid.landing - laid.middle).normalized : laid.seaward;
        float Bearing(Vector2 v) => Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg;
        if (shape == HomesShape.Green)
        {
            float ring = (home.kind == HomesKind.Farmstead ? 5.2f : 8.4f + 0.55f * of) + lot.deep * 0.5f, first = Bearing(g.Weather), sea = Bearing(toSea);
            foreach (float more in new[] { 0f, 2.6f, 5.2f, 9f, 13f })
                for (int t = 0; t < 30; t++)
                {
                    float a = first + (t % 2 == 0 ? 1f : -1f) * ((t + 1) / 2) * 12f + 7f * (U(seed, k * 31 + t, 9763) - 0.5f);
                    if (Mathf.Abs(Mathf.DeltaAngle(a, sea)) < (home.kind == HomesKind.Farmstead ? 34f : 24f)) continue;
                    var way = IslandShape.Compass(a);
                    yield return (laid.middle + way * (ring + more + 1.6f * U(seed, k, 9765)), IslandShape.Compass(a + 180f + 26f * (U(seed, k, 9767) - 0.5f)));
                }
            yield break;
        }
        if (shape == HomesShape.Lane)
        {
            var from = laid.byTheShore ? laid.landing - laid.seaward * 13f : laid.middle - toSea * -26f;
            var along = (laid.middle - from).magnitude > 8f ? (laid.middle - from).normalized : -toSea;
            var side = new Vector2(along.y, -along.x);
            float length = Vector2.Distance(from, laid.middle) + 46f;
            foreach (float back in new[] { 0f, 1.8f, 4f, 12f, 15f })
                for (float s = 2f; s < length; s += 2.5f)
                    foreach (int which in U(seed, k, 9769) < 0.5f ? new[] { -1, 1 } : new[] { 1, -1 })
                    {
                        float bend = 3.4f * Mathf.Sin((s + 9f * U(seed, 0, 9771)) / 13f), jut = back < 5f ? 1.5f * U(seed, k, 9773) : 0f;
                        var p = from + along * s + side * (bend + which * (2.6f + jut + back + lot.deep * 0.5f));
                        yield return (p, Turned(-side * which, 16f * (U(seed, k, 9775) - 0.5f)));
                    }
            yield break;
        }
        int knots = Mathf.Max(2, Mathf.CeilToInt(of / 3f));
        for (int turn = 0; turn < knots; turn++)
        {
            int own = (k + turn) % knots;
            float spread = 360f / knots, a0 = Bearing(toSea) + spread * (own + 0.5f) + 22f * (U(seed, own, 9777) - 0.5f);
            foreach (float far in new[] { 15f, 20f, 26f, 33f, 41f })
            {
                var yard = laid.middle + IslandShape.Compass(a0) * (far + 0.8f * of);
                for (int t = 0; t < 12; t++)
                {
                    float a = Bearing(g.Weather) + (t % 2 == 0 ? 1f : -1f) * ((t + 1) / 2) * 30f + 60f * U(seed, own, 9779);
                    yield return (yard + IslandShape.Compass(a) * (4.2f + lot.deep * 0.5f), IslandShape.Compass(a + 180f + 22f * (U(seed, k, 9781) - 0.5f)));
                }
            }
        }
    }

    Vector2 Square(Vector2 way)
    {
        float sea = HomesLaying.Heading(laid.seaward);
        return IslandShape.Compass(sea + 90f * Mathf.Round((HomesLaying.Heading(way) - sea) / 90f));
    }

    static Vector2 Turned(Vector2 v, float degrees)
    {
        float a = degrees * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    void Houses()
    {
        float roll = U(seed, 3, 9783);
        laid.shape = home.kind == HomesKind.Farmstead ? HomesShape.Green : home.kind == HomesKind.Hamlet ? roll < 0.4f ? HomesShape.Green : roll < 0.75f ? HomesShape.Lane : HomesShape.Knots : roll < 0.3f ? HomesShape.Green : roll < 0.7f ? HomesShape.Lane : HomesShape.Knots;
        int homes = home.kind switch { HomesKind.Farmstead => home.site.rooms, HomesKind.Hamlet => Mathf.Clamp(home.site.rooms - (U(seed, 5, 9785) < 0.4f ? 1 : 0), 4, 6), _ => Mathf.Clamp(home.site.rooms + 3, 10, 14) };
        var lots = hand.Lots(home.kind, homes, seed);
        HomesHands.Few(lots);
        HomesHands.Name(lots, seed);
        for (int k = 0; k < lots.Count; k++)
        {
            if (lots[k].form == HomesLot.BoatHouse)
            {
                if (!AtTheLanding(lots[k], k)) laid.leftOut.Add(lots[k].called);
                continue;
            }
            int t = 0;
            bool set = false;
            foreach (var (at, facing) in Slots(lots[k], k, lots.Count))
            {
                var front = hand.Squared ? Square(facing) : facing;
                var slot = (k, t++);
                if (struck.Contains(slot)) continue;
                var h = new HomesHouse { lot = lots[k], at = at, front = front, seed = seed * 7 + k * 131 };
                if (!Stands(h)) continue;
                laid.houses.Add(h);
                doors.Add((h.Door(hand) + h.front * StepOut, slot, h.lot.called));
                Close(h);
                set = true;
                break;
            }
            if (set) continue;
            laid.leftOut.Add(lots[k].called);
        }
        int least = home.kind == HomesKind.Farmstead ? 1 : HomesLeast;
        if (laid.Homes.Count() < least) laid.faults.Add($"room for {laid.Homes.Count()} homes, and {least} are the least");
    }

    bool AtTheLanding(HomesLot lot, int k)
    {
        Vector2 sea = laid.seaward, along = new(-sea.y, sea.x);
        foreach (float side in new[] { 7f, -7f, 10f, -10f, 14f, -14f, 19f, -19f, 25f, -25f })
            foreach (float back in new[] { 8.5f, 10f, 12f, 15f, 19f })
            {
                var h = new HomesHouse { lot = lot, at = laid.landing - sea * back + along * side, front = Turned(sea, side * 1.2f), seed = seed * 7 + k * 131 };
                if (!Stands(h, 5f, ShoreRise)) continue;
                laid.houses.Add(h);
                laid.apart.Add(h);
                Close(h);
                return true;
            }
        return false;
    }

    bool Stands(HomesHouse h, float fromLanding = 11f, float over = float.NaN)
    {
        if (float.IsNaN(over)) over = rise;
        float lo = float.MaxValue, hi = float.MinValue;
        foreach (var p in h.Over(0.7f))
        {
            if (!Dry(p, over)) return false;
            float y = g.Height(p.x, p.y);
            lo = Mathf.Min(lo, y);
            hi = Mathf.Max(hi, y);
            if (hi - lo > fall) return false;
        }
        var door = h.Door(hand);
        for (float s = 0.5f; s <= 3.4f; s += 0.7f)
            if (!Dry(door + h.front * s, over * 0.8f)) return false;
        if (Vector2.Distance(h.at, laid.middle) < 3.4f + h.lot.deep * 0.5f || Vector2.Distance(h.at, laid.landing) < fromLanding + h.lot.deep * 0.5f) return false;
        foreach (var o in laid.houses)
        {
            if (Meet(h, o, Between)) return false;
            foreach (var (a, b) in new[] { (h, o), (o, h) })
                for (float s = 0f; s <= 3.6f; s += 0.6f)
                    if (b.Outside(a.Door(hand) + a.front * s) < 0.9f) return false;
        }
        foreach (var p in h.Over(0.4f, 0.125f))
            foreach (var r in roads)
                for (int k = 1; k < r.Length; k++)
                    if (WornNet.Segment(p, r[k - 1], r[k]) < 1.5f) return false;
        if (h.lot.form != HomesLot.BoatHouse && Mathf.Abs(lo - g.Height(laid.middle.x, laid.middle.y)) > (home.kind == HomesKind.Farmstead ? ClimbMost : ClimbVillage)) return false;
        float before = g.Height((door + h.front).x, (door + h.front).y);
        h.floor = Mathf.Clamp(before + 0.1f, hi - 0.75f, Mathf.Max(lo + 0.95f, hi - 0.75f));
        return true;
    }

    public static bool Meet(HomesHouse a, HomesHouse b, float apart)
    {
        var d = b.at - a.at;
        foreach (var axis in new[] { a.front, a.Across, b.front, b.Across })
        {
            float Reach(HomesHouse h) => Mathf.Abs(Vector2.Dot(h.front, axis)) * h.lot.deep * 0.5f + Mathf.Abs(Vector2.Dot(h.Across, axis)) * h.lot.wide * 0.5f;
            if (Mathf.Abs(Vector2.Dot(d, axis)) > Reach(a) + Reach(b) + apart) return false;
        }
        return true;
    }

    void Close(HomesHouse h)
    {
        float r = (h.lot.wide + h.lot.deep) * 0.5f + 2f;
        Shut(h.at, r, p => h.Outside(p) < 0.75f);
    }

    void Shut(Vector2 at, float r, Func<Vector2, bool> on)
    {
        for (float z = at.y - r; z <= at.y + r; z += WayField.Cell)
            for (float x = at.x - r; x <= at.x + r; x += WayField.Cell)
            {
                int k = field.CellOf(new Vector2(x, z));
                if (k >= 0 && on(field.At(k))) field.going[k] = WayField.Closed;
            }
    }

    bool Free(Vector2 p, float reach)
    {
        foreach (var h in laid.houses)
        {
            if (h.Outside(p) < reach + 0.7f) return false;
            var door = h.Door(hand);
            if (Mathf.Abs(Vector2.Dot(p - door, h.Across)) < reach + 0.8f && Vector2.Dot(p - door, h.front) is > -0.5f and < 3.2f) return false;
        }
        foreach (var b in laid.beds)
            if (b.Outside(p) < reach + 0.6f) return false;
        foreach (var r in roads)
            for (int k = 1; k < r.Length; k++)
                if (WornNet.Segment(p, r[k - 1], r[k]) < reach + 1.3f) return false;
        return true;
    }

    void Well()
    {
        float best = float.MaxValue;
        laid.well = laid.middle;
        for (int k = 0; k < 90; k++)
        {
            float a = k * 2.399f, off = 0.75f * Mathf.Sqrt(k);
            var p = laid.middle + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * off;
            if (!Dry(p, rise * 0.9f) || !Free(p, 1.5f)) continue;
            float cost = off * 0.16f + g.Height(p.x, p.y);
            if (cost >= best) continue;
            best = cost;
            laid.well = p;
        }
        Shut(laid.well, 3f, p => Vector2.Distance(p, laid.well) < 1.7f);
        doors.Add((laid.well + (laid.middle - laid.well is var d && d.magnitude > 0.5f ? d.normalized : -laid.seaward) * 2.6f, (-1, 0), "the well"));
    }

    void Beds()
    {
        int want = home.kind == HomesKind.Farmstead ? 3 : home.kind == HomesKind.Hamlet ? 3 : 5;
        foreach (var h in laid.houses.OrderBy(h => U(h.seed, 1, 9787)).Concat(laid.houses))
            for (int k = 0; k < 10 && laid.beds.Count < want; k++)
            {
                float a = 36f * k + 50f * U(h.seed, 2, 9789), wide = 7f + 4f * U(h.seed, k, 9791), deep = 3.8f + 1.4f * U(h.seed, k, 9793);
                var way = IslandShape.Compass(a);
                if (Vector2.Dot(way, h.front) > 0.35f) continue;
                var at = h.at + way * (h.lot.deep * 0.5f + deep * 0.5f + 2.6f + 1.5f * U(h.seed, k, 9795));
                var down = SettlementSums.Downhill(g, at.x, at.y);
                var along = down.magnitude > 0.03f ? new Vector2(-down.y, down.x).normalized : h.Across;
                var bed = new HomesBed(at, along, wide, deep, 0f, laid.beds.Count);
                float lo = float.MaxValue, hi = float.MinValue, sum = 0f;
                int n = 0;
                bool ok = Vector2.Distance(at, laid.well) > 6f && Vector2.Distance(at, laid.middle) > 7f && Vector2.Distance(at, laid.landing) > 14f;
                for (float u = -0.5f; ok && u <= 0.501f; u += 0.125f)
                    for (float v = -0.5f; ok && v <= 0.501f; v += 0.25f)
                    {
                        var p = bed.Spot(u * (wide + 0.8f), v * (deep + 0.8f));
                        ok = Dry(p, rise) && Free(p, 0.3f);
                        float y = g.Height(p.x, p.y);
                        lo = Mathf.Min(lo, y);
                        hi = Mathf.Max(hi, y);
                        sum += y;
                        n++;
                    }
                if (!ok || hi - lo > BedFall) continue;
                laid.beds.Add(new HomesBed(at, along, wide, deep, sum / n, laid.beds.Count));
                var b = laid.beds[^1];
                Shut(at, wide, p => b.Outside(p) < 0.7f);
            }
    }

    bool Seen(Vector2 p, float high)
    {
        var eye = laid.landing + laid.seaward * 300f;
        float top = g.Height(p.x, p.y) + high * 0.7f;
        for (float t = 0.04f; t < 0.97f; t += 0.02f)
        {
            var q = Vector2.Lerp(p, eye, t);
            if (g.Height(q.x, q.y) > Mathf.Lerp(top, 2f, t)) return false;
        }
        return true;
    }

    void Brow()
    {
        if (laid.byTheShore || hand.Marked || hand.Brow is not { } top || laid.odd?.name == top.name) return;
        const float reach = 260f, step = 9f;
        var eye = laid.landing + laid.seaward * 300f;
        var high = new List<(Vector2 at, float up)>();
        for (float z = -reach; z <= reach; z += step)
            for (float x = -reach; x <= reach; x += step)
            {
                var p = laid.middle + new Vector2(x, z);
                if (x * x + z * z > reach * reach || p.x < 4f || p.y < 4f || p.x > g.Size - 4f || p.y > g.Size - 4f || !Dry(p, 2f)) continue;
                high.Add((p, g.Height(p.x, p.y)));
            }
        float best = float.MinValue;
        foreach (var (p, up) in high.OrderByDescending(q => q.up / Vector2.Distance(q.at, eye)).Take(260))
        {
            if (laid.ToWays(p) < top.reach + 0.6f || laid.houses.Any(h => h.Outside(p) < 8f) || laid.beds.Any(b => b.Outside(p) < 3f) || Vector2.Distance(p, laid.oddAt) < 12f || TestGrounds.Slope(g, p.x, p.y) > 0.5f || !Seen(p, top.high)) continue;
            float off = Vector2.Distance(p, eye), tall = (up + top.high - 2f) / off, behind = 0f;
            for (float t = 8f; t < 400f; t += 12f)
            {
                var q = p + (p - eye) / off * t;
                if (q.x < 0f || q.y < 0f || q.x > g.Size || q.y > g.Size) break;
                behind = Mathf.Max(behind, (g.Height(q.x, q.y) - 2f) / (off + t));
            }
            float shown = Mathf.Clamp01((tall - behind) * off / (0.8f * top.high)), score = 9f * shown - Vector2.Distance(p, laid.middle) / 60f - Mathf.Abs(Vector2.Dot((p - laid.landing) / 90f, new Vector2(-laid.seaward.y, laid.seaward.x)));
            if (score <= best) continue;
            best = score;
            laid.browAt = p;
        }
    }

    void Odd()
    {
        laid.odd = hand.Odd[HomesHands.Pick(seed, 7, 9797, hand.Odd.Count)];
        float best = float.MinValue;
        var o = laid.odd;
        for (int k = 0; k < 700; k++)
        {
            float a = k * 2.399f, off = 1.7f * Mathf.Sqrt(k);
            var from = o.place == HomesPlace.Shore ? laid.landing : laid.middle;
            var p = from + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * off;
            if (!Dry(p, o.place == HomesPlace.Shore ? 0.6f : rise) || !Free(p, o.reach + 0.6f) || Vector2.Distance(p, laid.well) < o.reach + 3f || Vector2.Distance(p, laid.landing) < o.reach + 5f || TestGrounds.Slope(g, p.x, p.y) > 0.4f) continue;
            float score = o.place switch { HomesPlace.Height => g.Height(p.x, p.y) - off * 0.09f + (Seen(p, o.high) ? 5f : 0f), HomesPlace.Shore => -Mathf.Abs(off - 11f) - 2f * Mathf.Abs(g.Height(p.x, p.y) - 1.2f), _ => -Mathf.Abs(off - 7f) };
            if (score <= best) continue;
            best = score;
            laid.oddAt = p;
        }
        if (best == float.MinValue)
        {
            laid.leftOut.Add(o.name);
            laid.odd = null;
            return;
        }
        Shut(laid.oddAt, o.reach + 2f, p => Vector2.Distance(p, laid.oddAt) < o.reach + 0.3f);
        var to = laid.middle - laid.oddAt;
        doors.Add((laid.oddAt + to.normalized * (o.reach + 1.4f), (-2, 0), o.name));
    }

    void Ways()
    {
        foreach (var d in doors) Shut(d.step, 1.5f, _ => false);
        var far = field.Far(VillageWalk.Walker);
        var reached = new List<WayDoor>();
        foreach (var (step, slot, name) in doors)
        {
            int k = field.CellOf(step);
            if (k >= 0 && field.Open(k) && far[k] < 1e6f)
            {
                reached.Add(new WayDoor(step, step));
                continue;
            }
            if (slot.Item1 >= 0) unreached.Add(slot);
            if (slot.Item1 == -2)
            {
                laid.leftOut.Add(name);
                continue;
            }
            laid.faults.Add($"{name} cannot be walked to");
        }
        if (reached.Count == 0) return;
        foreach (var h in laid.apart) laid.ways.Add((new[] { h.Door(hand) + h.front * 0.3f, h.Door(hand) + h.front * 2.4f, laid.landing - laid.seaward * 2f }, 0.5f));
        foreach (var h in laid.houses.Except(laid.apart)) laid.ways.Add((new[] { h.Door(hand) + h.front * 0.3f, h.Door(hand) + h.front * StepOut }, 0.5f));
        foreach (var s in WornNet.Lay(field, reached, VillageWalk.Walker).stretches)
            if (s.line.Length > 1) laid.ways.Add((s.line, s.Half));
        if (laid.byTheShore)
        {
            laid.ways.Add((new[] { laid.landing + laid.seaward * 1.5f, laid.landing - laid.seaward * 2f }, 1.1f));
            return;
        }
        if (laid.road != null) laid.ways.Add((laid.road, 0.8f));
    }

    Vector2[] OwnRoad()
    {
        var shape = home.shape;
        var inland = laid.landing;
        for (float s = 0f; s < 30f && g.Height(inland.x, inland.y) < 1f; s += 2f) inland = laid.landing + (laid.middle - laid.landing).normalized * s;
        var way = WayFinder.Find(shape.Height, g.OnIsland(inland), g.OnIsland(laid.middle), WayKind.Path, 4f, shape.Water);
        if (way == null || way.points.Count < 2) return null;
        var line = way.points.Select(p => g.Here(new Vector2(p.x, p.z))).ToList();
        if (Vector2.Distance(line[0], laid.landing) > Vector2.Distance(line[^1], laid.landing)) line.Reverse();
        line.Insert(0, laid.landing);
        while (line.Count > 2 && Vector2.Distance(line[^1], laid.middle) < 7f) line.RemoveAt(line.Count - 1);
        roads.Add(line.ToArray());
        return line.ToArray();
    }

    const float RoadSteepest = 0.95f;

    bool Walked(Vector2 a, Vector2 b)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) / 1.5f));
        for (int k = 0; k < n; k++)
        {
            Vector2 p = Vector2.Lerp(a, b, k / (float)n), q = Vector2.Lerp(a, b, (k + 1f) / n);
            if (Mathf.Abs(g.Height(p.x, p.y) - g.Height(q.x, q.y)) > RoadSteepest * Mathf.Max(0.4f, Vector2.Distance(p, q))) return false;
        }
        return true;
    }

    Vector2[] Road()
    {
        var at = new List<Vector2>();
        var beside = new List<List<int>>();
        var first = new List<int>();
        foreach (var r in roads)
        {
            first.Add(at.Count);
            for (int k = 0; k < r.Length; k++)
            {
                at.Add(r[k]);
                beside.Add(new List<int>());
                if (k == 0 || !Walked(r[k - 1], r[k])) continue;
                beside[^1].Add(at.Count - 2);
                beside[^2].Add(at.Count - 1);
            }
        }
        if (at.Count == 0) return null;
        for (int a = 0; a < roads.Count; a++)
            foreach (int end in new[] { first[a], first[a] + roads[a].Length - 1 })
                for (int k = 0; k < at.Count; k++)
                    if ((k < first[a] || k >= first[a] + roads[a].Length) && Vector2.Distance(at[end], at[k]) < 5f && Walked(at[end], at[k]))
                    {
                        beside[end].Add(k);
                        beside[k].Add(end);
                    }
        var cost = Enumerable.Repeat(float.MaxValue, at.Count).ToArray();
        var back = Enumerable.Repeat(-1, at.Count).ToArray();
        var open = new WayFinder.Heap();
        for (int k = 0; k < at.Count; k++)
            if (Vector2.Distance(at[k], laid.landing) < 64f)
            {
                cost[k] = Vector2.Distance(at[k], laid.landing) * 1.4f;
                open.Push(k, cost[k]);
            }
        while (open.Count > 0)
        {
            int k = open.Pop(out float c);
            if (c > cost[k] + 1e-3f) continue;
            foreach (int m in beside[k])
            {
                float to = cost[k] + Vector2.Distance(at[k], at[m]);
                if (to >= cost[m]) continue;
                cost[m] = to;
                back[m] = k;
                open.Push(m, to);
            }
        }
        int goal = -1;
        float least = 60f;
        for (int k = 0; k < at.Count; k++)
            if (cost[k] < float.MaxValue && Vector2.Distance(at[k], laid.middle) is var d && d < least)
            {
                least = d;
                goal = k;
            }
        if (goal < 0) return null;
        var line = new List<Vector2>();
        for (int k = goal; k >= 0; k = back[k]) line.Add(at[k]);
        line.Add(laid.landing);
        line.Reverse();
        return line.ToArray();
    }
}
