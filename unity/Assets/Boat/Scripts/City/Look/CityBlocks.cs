using System.Collections.Generic;
using UnityEngine;

// A great city's buildings as plain shapes (C39): every plot of its plan (CityPlot) a block of its building's footprint (BuildingWidth by BuildingDepth, at the plot's Building, turned to its front) and its floors' height (FloorHigh a floor) standing on the lowest ground under it with its floor at the plan's (CityPlot.floor, raised to the shore's line by the water, C41; a step up to a door the floor lifts over the ground), with a roof (pitched along its frontage, flat on the great building and the market's) and a door on its front, the street the plan fronts it to; a type drawn from its kit recipe (FromRecipe, C44: the rib house) laid as that recipe instead (the market, which the plan has no plot for, at its middle facing the quay, or, where the ground under it falls more than MarketLevelEnough, on the levelest ground within the market's radius clear of the plan's buildings and the sea, MarketPlace, C71: Rik's market on a cliff stood its shingle floor carried down 20 m as one grey wall), seeded by its place (a common type's blueprint and hand by KitBlueprints.Pick, none the same as a neighbour's of its type; another type mirrored by the seed), on its floor, each of its parts that stands on that floor carried down to the ground under it in its own stuff (CarryDown, C51: a bone as stacked vertebrae, kelp, baleen or a wall as itself; never a plain plinth), its plot kept with it (C64: its household and its door in the people's town), its box kept for the collider, or for a building made to be entered (C59: KitRecipe.Walled) its shell's boxes (KitShell, held), each wall's top never over LookDown above the lowest ground under it, its floor raised to clear the ground under its rooms and a ramp of the floor's stuff from each door down to the ground before it, and its rooms' floors kept (floors) for the town's people; a plot that holds water (a shipyard, a floating or wading building) a roof on posts and no walls, so the water stays open; the yard on the plan's slip (CitySlip, C42) an open shed down its bed, each post on its own ground, and the ship's cradle along her keel's line (keel blocks and shores). Mesh data in the island's frame, a skin each for walls, roofs and doors, and a box a block for its collider. How much of a block lies on a street (OnStreets, against each street's own width) is counted, to be none.
public sealed class CityBlocks
{
    public const string CarriedLook = "bone.vertebra";
    public const float FloorHigh = 3f, DoorWide = 1.2f, DoorHigh = 2.2f, PostThick = 0.3f, OpenHigh = 5f, WadesUnder = 1.5f, FootSink = 0.5f, StepOver = 0.25f, StepDeep = 1.2f, ShedOver = 1f, ShedPostsEvery = 8f, CradleHigh = 0.6f, CradleEvery = 2f, CradleWide = 0.8f, CradleLong = 0.6f, ShoreEvery = 4f, ShoreHigh = 1.6f, ShoreThick = 0.25f;

    public sealed class Skin
    {
        public readonly List<Vector3> vertices = new();
        public readonly List<int> triangles = new();
    }

    public readonly struct Block
    {
        public readonly Vector3 centre, size;
        public readonly float yaw;
        public readonly bool open;

        public Block(Vector3 centre, Vector3 size, float yaw, bool open)
        {
            this.centre = centre;
            this.size = size;
            this.yaw = yaw;
            this.open = open;
        }
    }

    public readonly struct Laid
    {
        public readonly KitRecipe recipe;
        public readonly Vector3 corner;
        public readonly Quaternion turn;
        public readonly bool mirrored;
        public readonly CityPlot plot;
        public readonly bool stands;

        public Laid(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored, CityPlot plot = null, bool stands = false)
        {
            this.stands = stands;
            this.recipe = recipe;
            this.corner = corner;
            this.turn = turn;
            this.mirrored = mirrored;
            this.plot = plot;
        }

        public bool WalkedInto => (recipe.open || stands) && !recipe.Walled;

        public void Solid(KitMesh open, KitMesh closed) => (recipe.open ? open : closed).Add(recipe, corner, turn, mirrored);
    }

    public static KitMesh Closed() => new() { plain = true, plainBones = true, leavesApart = true };

    public static readonly HashSet<string> FromRecipe = new() { "rib house", "kelp hut", "workshop", "rib hall", "rib bay market", "spine slip", "try-works", "baleen screen-house", "oil store", "kelp drying racks", "bone carver", "oil seller", "baleen maker", "fishmonger", "inn", "bone store", "bone garden", "fish landing", "wool hall", "windmill" };
    public bool? waitingLaid;

    bool Whole(string city) => city != null && KitBuildings.City(city) != null && (waitingLaid ?? CommandLine.Has(KitBuildings.FlagOf(city)));

    bool Drawn(string city, string kind) => kind != null && (FromRecipe.Contains(kind) || KitBuildings.Waits(city, kind) && Whole(city));

    bool Drawn(BuildingType t) => Drawn(t.kitCity, t.kit);

    public const float OverTheSea = 0.15f;

    public int doorsteps, causeways;

    bool Settled(BuildingType t) => t.kit != null && t.kitCity != null && KitBuildings.City(t.kitCity) is { braced: true } && Whole(t.kitCity);

    public const float MarketClear = 1f, KitFloorOverStreet = 0.3f;
    public const int PlotSeedFrom = 83, MirroredFrom = 87;

    public readonly List<Laid> kits = new();
    public readonly HashSet<KitRecipe> apart = new();

    readonly List<(Vector2 at, string type, int laid)> laidBlueprints = new();

    static KitRecipe SeenInto(KitRecipe r)
    {
        if (r == null || !r.open || r.Walled) return r;
        r.near.AddRange(r.inside);
        r.inside.Clear();
        return r;
    }

    bool Steps(BuildingType t) => t.kit != null && t.kitCity != null && KitBuildings.City(t.kitCity) is { stepsLaid: true, Stepped: true } && Whole(t.kitCity);

    public KitRecipe Recipe(CityPlot p, float w, float d, Vector2 mid, out bool mirrored) => Settled(p.type) ? SeenInto(Made(p, w, d, mid, out mirrored)) : Made(p, w, d, mid, out mirrored);

    public const float TideLine = 1.7f;
    public int tideHomes, dryHomes;
    float under;

    KitRecipe Homed(CityPlot p, float w, float d, int seed)
    {
        var city = KitBuildings.City(p.type.kitCity);
        if (p.underACap && city.grown?.Invoke(p.type.kit, w, d, seed) is { } grown) return grown;
        if (city.ashore == null || !Whole(city.id) || p.type.role is not (BuildingRole.House or BuildingRole.PoorHouse)) return KitBuildings.Make(p.type.kitCity, p.type.kit, w, d, seed);
        string poor = city.OfRole(BuildingRole.PoorHouse).name;
        if (p.onBoards) return KitBuildings.Make(city.id, p.type.kit, w, d, seed);
        if (under <= TideLine)
        {
            tideHomes++;
            return KitBuildings.Make(city.id, poor, Mathf.Min(w, 4.6f), Mathf.Min(d, 5.6f), seed);
        }
        if (p.type.kit != poor) return KitBuildings.Make(city.id, p.type.kit, w, d, seed);
        dryHomes++;
        return city.ashore(w, d, seed);
    }

    KitRecipe Made(CityPlot p, float w, float d, Vector2 mid, out bool mirrored)
    {
        mirrored = false;
        if (!Drawn(p.type)) return null;
        int seed = Mathf.FloorToInt(Seeded.Unit(PlotSeedFrom, Mathf.RoundToInt(mid.x * 4f), Mathf.RoundToInt(mid.y * 4f)) * 1e6f);
        if (!KitBlueprints.Has(p.type.kit))
        {
            mirrored = Seeded.Unit(seed, MirroredFrom) >= 0.5f;
            return Homed(p, w, d, seed);
        }
        if (p.form >= 0 && p.type.forms != null && p.form < p.type.forms.Length)
        {
            mirrored = p.mirrored;
            laidBlueprints.Add((mid, p.type.kit, p.form * KitBlueprints.Hands + (p.mirrored ? 1 : 0)));
            return KitBlueprints.Make(p.type.kitCity, p.type.kit, w, d, seed, p.form);
        }
        var beside = new HashSet<int>();
        foreach (var b in laidBlueprints)
            if (b.type == p.type.kit && (b.at - mid).sqrMagnitude < KitBlueprints.Beside * KitBlueprints.Beside) beside.Add(b.laid);
        int laid = KitBlueprints.Pick(p.type.kit, w, d, seed, beside);
        laidBlueprints.Add((mid, p.type.kit, laid));
        mirrored = laid % KitBlueprints.Hands == 1;
        return KitBlueprints.Make(p.type.kitCity, p.type.kit, w, d, seed, laid / KitBlueprints.Hands);
    }

    public readonly List<(Vector2 mid, Vector2 front, float wide, float deep)> kept = new();

    KitRecipe MarketMade(CityPlan plan, KitCity city, KitType type, int stalls, ref float wide)
    {
        int seed = Mathf.FloorToInt(Seeded.Unit(PlotSeedFrom, Mathf.RoundToInt(plan.market.x * 4f), Mathf.RoundToInt(plan.market.y * 4f)) * 1e6f);
        var recipe = KitBuildings.Make(city.id, type.name, wide, type.depth, seed);
        while (recipe != null && StallsIn(recipe) < stalls && wide < MarketWidest)
        {
            wide += 1f;
            recipe = KitBuildings.Make(city.id, type.name, wide, type.depth, seed);
        }
        if (recipe == null) return null;
        if (city.braced) SeenInto(recipe);
        if (!city.braced && Whole(city.id)) recipe = KitBuildings.Dressed(recipe, seed, seed);
        return recipe;
    }

    public void Market(CityPlan plan, System.Func<Vector2, float> ground)
    {
        marketAt = plan.market;
        var city = KitBuildings.City(CityThemes.KitOf(plan.theme).id);
        if (city == null || plan.marketRadius <= 0f || !plan.hall) return;
        var type = System.Array.Find(city.types, t => t.role == BuildingRole.Market);
        if (type == null || !Drawn(city.id, type.name)) return;
        int stalls = plan.furniture.FindAll(f => f.kind == "stall").Count;
        float wide = type.frontage;
        var recipe = MarketMade(plan, city, type, stalls, ref wide);
        if (recipe == null) return;
        marketStalls = StallsIn(recipe);
        stallsHeld = marketStalls >= stalls;
        var middle = CityMarketPlace.MarketPlace(plan, wide, type.depth, ground, out marketFall, out marketFallAtPlan, city.braced && !city.Lashed && Whole(city.id));
        marketAt = middle;
        var front = plan.quay - middle;
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        var corner = middle + front * (type.depth * 0.5f) + side * (wide * 0.5f);
        bool lashed = CityAfloat.Lashed(city.id, ground(middle), 0f);
        openFrom = made.Count;
        var at = new Vector3(corner.x, lashed ? CityAfloat.Rides(recipe, 0f) : ground(middle), corner.y);
        foreach (var (kind, edge, faces) in recipe.placedAt)
        {
            if (!kind.Contains("stall")) continue;
            var facing = -side * faces.x - front * faces.z;
            stallsDrawn.Add((KitOnGround.Placed(recipe, at, front, false, edge.x, edge.z), facing.normalized));
        }
        if (lashed)
        {
            Made(recipe, at, front, false);
            carried += KitOnGround.CarryDown(recipe, at, front, false, ground, true);
        }
        else
        {
            if (city.braced) at.y = Mathf.Max(at.y, KitDoorstep.Clears(recipe, new Vector3(at.x, 0f, at.z), front, false, ground));
            if (city.braced) doorsteps += KitDoorstep.Steps(recipe, at, front, false, ground);
            Footed(recipe, at, front, false, ground, city.underFloor);
        }
        openTo = made.Count;
        kits.Add(new Laid(recipe, at, Facing(front), false));
        kept.Add((middle, front, wide + MarketClear * 2f, type.depth + MarketClear * 2f));
        marketFront = front;
        marketRecipe = recipe;
        marketCorner = at;
        marketWide = wide;
        marketDeep = type.depth;
    }

    public Vector2 marketFront = Vector2.up;
    public KitRecipe marketRecipe;
    public Vector3 marketCorner;
    public const float WayInOut = 3f, WayInBefore = 2f;

    public bool InMarket(Vector2 at) => marketWide > 0f && InKept(new[] { (marketAt, marketFront, marketWide + MarketClear * 2f, marketDeep + MarketClear * 2f) }, at);

    public const float RoundBy = 2f;

    public List<Vector2> RoundMarket(Vector2 from, Vector2 to)
    {
        var round = new List<Vector2>();
        if (marketWide <= 0f) return round;
        var side = new Vector2(marketFront.y, -marketFront.x);
        float hw = marketWide * 0.5f + MarketClear + RoundBy, hd = marketDeep * 0.5f + MarketClear + RoundBy;
        var corners = new[] { marketAt + side * hw + marketFront * hd, marketAt - side * hw + marketFront * hd, marketAt - side * hw - marketFront * hd, marketAt + side * hw - marketFront * hd };
        int NearestTo(Vector2 p)
        {
            int best = 0;
            for (int k = 1; k < 4; k++)
                if ((corners[k] - p).sqrMagnitude < (corners[best] - p).sqrMagnitude) best = k;
            return best;
        }
        int first = NearestTo(from), last = NearestTo(to);
        List<Vector2> Go(int step)
        {
            var l = new List<Vector2> { corners[first] };
            for (int k = first; k != last;)
            {
                k = (k + step + 4) % 4;
                l.Add(corners[k]);
            }
            return l;
        }
        float Length(List<Vector2> l)
        {
            float sum = (l[0] - from).magnitude + (to - l[l.Count - 1]).magnitude;
            for (int k = 1; k < l.Count; k++) sum += (l[k] - l[k - 1]).magnitude;
            return sum;
        }
        var left = Go(1);
        var right = Go(-1);
        return Length(left) <= Length(right) ? left : right;
    }

    public List<Vector2> RoundTheMarket(List<Vector2> route)
    {
        var kept = new List<Vector2>();
        bool inside = false;
        foreach (var r in route)
        {
            if (InMarket(r))
            {
                inside = true;
                continue;
            }
            if (inside && kept.Count > 0) kept.AddRange(RoundMarket(kept[kept.Count - 1], r));
            inside = false;
            kept.Add(r);
        }
        return kept;
    }

    public List<Vector2> MarketWayIn()
    {
        var way = new List<Vector2>();
        var r = marketRecipe;
        if (r == null || r.thresholds.Count == 0 || r.rooms.Count == 0)
        {
            way.Add(marketAt);
            return way;
        }
        var t = r.thresholds[0];
        var room = r.rooms[0];
        float tx = (t.lo.x + t.hi.x) * 0.5f, rx = (room.lo.x + room.hi.x) * 0.5f, z = (room.lo.z + room.hi.z) * 0.5f;
        float outward = Mathf.Sign(tx - rx);
        float outside = outward > 0f ? Mathf.Max(r.frontage, tx) + WayInOut : Mathf.Min(0f, tx) - WayInOut;
        way.Add(KitOnGround.Placed(r, marketCorner, marketFront, false, outside, -WayInBefore));
        way.Add(KitOnGround.Placed(r, marketCorner, marketFront, false, outside, z));
        way.Add(KitOnGround.Placed(r, marketCorner, marketFront, false, tx, z));
        way.Add(KitOnGround.Placed(r, marketCorner, marketFront, false, rx, z));
        return way;
    }
    public Vector2 marketAt;
    public float marketFall, marketFallAtPlan;
    public float marketWide, marketDeep;

    public readonly List<(Vector2 mid, Vector2 front, float wide, float deep)> made = new();
    int openFrom, openTo;

    public List<(Vector2 mid, Vector2 front, float wide, float deep)> StopPaving()
    {
        var walled = new List<(Vector2 mid, Vector2 front, float wide, float deep)>(made);
        walled.RemoveRange(openFrom, openTo - openFrom);
        return walled;
    }

    public float footOver, footGap;

    public void Made(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored)
    {
        float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            x0 = Mathf.Min(x0, lo.x); x1 = Mathf.Max(x1, hi.x);
            z0 = Mathf.Min(z0, lo.z); z1 = Mathf.Max(z1, hi.z);
        }
        if (x0 > x1) return;
        var side = new Vector2(front.y, -front.x);
        float mx = (x0 + x1) * 0.5f, mz = (z0 + z1) * 0.5f;
        if (mirrored) mx = r.frontage - mx;
        made.Add((new Vector2(corner.x, corner.z) - side * mx - front * mz, front, x1 - x0, z1 - z0));
    }
    public int carried;

    public static float Distance((Vector2 mid, Vector2 front, float wide, float deep) k, Vector2 at)
    {
        var off = at - k.mid;
        var side = new Vector2(k.front.y, -k.front.x);
        float u = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(off, side)) - k.wide * 0.5f), v = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(off, k.front)) - k.deep * 0.5f);
        return Mathf.Sqrt(u * u + v * v);
    }

    public string FrontedSaid(CityPlan plan) => CityFronted.Said(made, plan);

    static int StreetSeed(CityPlot p, Vector2 mid)
    {
        var from = p.street is { way: { points: { Count: > 0 } points } } ? points[0] : new Vector3(Mathf.Floor(mid.x / 60f), 0f, Mathf.Floor(mid.y / 60f));
        return Mathf.RoundToInt(from.x * 4f) * 7919 + Mathf.RoundToInt(from.z * 4f);
    }

    KitRecipe Dressed(CityPlot p, KitRecipe r, Vector2 mid, bool mirrored, System.Func<Vector2, float> ground)
    {
        if (r == null || Braced(r.city) || !Whole(r.city)) return r;
        int house = Mathf.RoundToInt(mid.x * 4f) * 7919 + Mathf.RoundToInt(mid.y * 4f);
        KitBuildings.City(r.city).sides?.Invoke(r, p.seen, mirrored, Slopes(new Site(p), ground), house);
        return KitBuildings.Dressed(r, StreetSeed(p, mid), house);
    }

    const float Level = 0.35f, FloorOver = 0.5f;

    static bool Slopes(Site s, System.Func<Vector2, float> ground)
    {
        float low = float.MaxValue, high = float.MinValue;
        foreach (var c in CityBlockSkin.Corners(s.mid, s.side, s.front, s.w, s.d)) (low, high) = (Mathf.Min(low, ground(c)), Mathf.Max(high, ground(c)));
        float before = ground(s.mid + s.front * (s.d * 0.5f));
        return high - low > Level || CityBeside.Raised(s.plot, Mathf.Max(low, Mathf.Min(s.plot.floor, before + KitFloorOverStreet)), before, true) - low > FloorOver;
    }

    static bool Braced(string city) => KitBuildings.City(city) is { braced: true };

    static bool Stepped(Laid k) => k.recipe.dressed && !Braced(k.recipe.city) && !k.recipe.Walled && k.plot != null && !HoldsWater(k.plot);

    public void DressPieces()
    {
        for (int i = 0; i < kits.Count; i++)
        {
            var k = kits[i];
            if (k.recipe.dressed || k.recipe.role != BuildingRole.Furniture && !Braced(k.recipe.city) || !Whole(k.recipe.city)) continue;
            int seed = Mathf.RoundToInt(k.corner.x * 4f) * 7919 + Mathf.RoundToInt(k.corner.z * 4f), street = k.plot != null ? StreetSeed(k.plot, new Vector2(k.corner.x, k.corner.z)) : seed;
            kits[i] = new Laid(KitBuildings.Dressed(k.recipe, street, seed), k.corner, k.turn, k.mirrored, k.plot, k.stands);
        }
    }

    static float Sill(Site s, KitRecipe r, bool mirrored, float floorAt, System.Func<Vector2, float> ground)
    {
        foreach (var d in r.doors)
            if (d.at.y < 0.3f) floorAt = Mathf.Max(floorAt, CityDoorSteps.Floor(KitOnGround.Placed(r, s.Corner(0f), s.front, mirrored, d.at.x, d.at.z), s.front, floorAt, ground));
        return floorAt;
    }

    public IEnumerable<(int kit, Vector2 door, Vector2 front, float floor)> Sills()
    {
        for (int i = 0; i < kits.Count; i++)
        {
            var k = kits[i];
            if (!Stepped(k)) continue;
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            foreach (var d in k.recipe.doors) yield return (i, KitOnGround.Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z), front, k.corner.y + Mathf.Min(d.at.y, 0.3f));
        }
    }

    public IEnumerable<(Vector2 door, Vector2 front)> Doors(bool undressed = false)
    {
        foreach (var k in kits)
        {
            if (k.recipe.role == BuildingRole.Furniture || undressed && Stepped(k)) continue;
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            foreach (var d in k.recipe.doors) yield return (KitOnGround.Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z), front);
        }
    }

    public const float MarketWidest = 40f;
    public int marketStalls;
    public readonly List<(Vector2 at, Vector2 facing)> stallsDrawn = new();
    public bool stallsHeld;

    public static int StallsIn(KitRecipe r) => r.placed.FindAll(t => t.Contains("stall")).Count;

    public static bool InKept(IEnumerable<(Vector2 mid, Vector2 front, float wide, float deep)> kept, Vector2 at)
    {
        foreach (var k in kept)
        {
            var off = at - k.mid;
            var side = new Vector2(k.front.y, -k.front.x);
            if (Mathf.Abs(Vector2.Dot(off, side)) <= k.wide * 0.5f && Mathf.Abs(Vector2.Dot(off, k.front)) <= k.deep * 0.5f) return true;
        }
        return false;
    }

    public readonly Skin walls = new(), roofs = new(), doors = new(), cradle = new();
    public readonly List<Block> blocks = new();
    public int open, overWater, steps, cradles, shores;
    public float shedTop = float.NaN;
    public float onStreets;

    public static bool HoldsWater(CityPlot p) => p.type.water || p.type.floating || p.type.wades || p.type.role == BuildingRole.Shipyard;

    public static bool Drawn(CityPlot p) => !(p.underACap && p.type.role == BuildingRole.Great) && p.type.role != BuildingRole.Street && p.type.role != BuildingRole.Furniture;

    readonly struct Site
    {
        public readonly CityPlot plot;
        public readonly Vector2 mid, front, side;
        public readonly float w, d;

        public Site(CityPlot plot)
        {
            this.plot = plot;
            mid = plot.Building;
            front = plot.front.sqrMagnitude > 1e-6f ? plot.front.normalized : Vector2.up;
            side = new Vector2(front.y, -front.x);
            w = plot.BuildingWidth;
            d = plot.BuildingDepth;
        }

        public float Yaw => Mathf.Atan2(front.x, front.y) * Mathf.Rad2Deg;

        public Vector3 Corner(float y)
        {
            var corner = mid + front * (d * 0.5f) + side * (w * 0.5f);
            return new Vector3(corner.x, y, corner.y);
        }
    }

    public static Quaternion Facing(Vector2 front) => Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y));

    void Boxed(Site s, float foot, float top, bool open) => blocks.Add(new Block(new Vector3(s.mid.x, (foot + top) * 0.5f, s.mid.y), new Vector3(s.w, top - foot, s.d), s.Yaw, open));

    public void Add(CityPlot p, System.Func<Vector2, float> ground, float seaLevel, CitySlip slip = null)
    {
        if (!Drawn(p)) return;
        if (slip != null && !slip.afloat && slip.yard == p)
        {
            Slipway(new Site(p), slip, ground);
            return;
        }
        var s = new Site(p);
        if (s.w < 0.5f || s.d < 0.5f) return;
        float low = float.MaxValue;
        foreach (var c in CityBlockSkin.Corners(s.mid, s.side, s.front, s.w, s.d)) low = Mathf.Min(low, ground(c));
        low = Mathf.Min(low, ground(s.mid));
        under = low;
        bool lashed = Settled(p.type) && CityAfloat.Lashed(p.type.kitCity, low, seaLevel);
        if (Settled(p.type) && !HoldsWater(p) && !lashed) low = Mathf.Max(low, seaLevel + OverTheSea);
        if (HoldsWater(p) || low < seaLevel)
        {
            if (Settled(p.type))
            {
                OnTheWater(s, seaLevel, ground, lashed);
                return;
            }
            float waded = Mathf.Max(seaLevel, low);
            if (HoldsWater(p) && low >= seaLevel - WadesUnder && Wading(s, waded, ground)) return;
            OnPosts(s, Mathf.Max(low, seaLevel - 1f), Mathf.Max(waded + Mathf.Max(1, p.type.floors) * FloorHigh, seaLevel + OpenHigh));
            return;
        }
        float floorAt = Mathf.Max(low, p.floor);
        if (Drawn(p.type))
        {
            float before = ground(s.mid + s.front * (s.d * 0.5f));
            floorAt = CityBeside.Raised(p, Mathf.Max(low, Mathf.Min(floorAt, before + KitFloorOverStreet)), before, Whole(p.type.kitCity) && KitBuildings.City(p.type.kitCity).Stepped);
        }
        var recipe = Dressed(p, Recipe(p, s.w, s.d, s.mid, out bool mirrored), s.mid, mirrored, ground);
        if (recipe is { dressed: true, Walled: false }) floorAt = Sill(s, recipe, mirrored, floorAt, ground);
        if (recipe != null) FromKit(s, recipe, mirrored, low - FootSink, floorAt, ground);
        else Plain(s, low - FootSink, floorAt, ground);
    }

    bool Wading(Site s, float at, System.Func<Vector2, float> ground)
    {
        var recipe = Dressed(s.plot, Recipe(s.plot, s.w, s.d, s.mid, out bool mirrored), s.mid, mirrored, ground);
        if (recipe == null) return false;
        kits.Add(new Laid(recipe, s.Corner(at), Facing(s.front), mirrored, s.plot, true));
        Made(recipe, s.Corner(at), s.front, mirrored);
        carried += KitOnGround.CarryDown(recipe, s.Corner(at), s.front, mirrored, ground);
        open++;
        overWater++;
        float high = KitOnGround.HighOf(recipe);
        blocks.Add(new Block(new Vector3(s.mid.x, at + high * 0.5f, s.mid.y), new Vector3(s.w, high, s.d), s.Yaw, true));
        return true;
    }

    public int walkPieces;

    public void Walkways(CityPlan plan, System.Func<Vector2, float> ground, float sea, CityUnderfoot underfoot = null)
    {
        var city = CityThemes.KitOf(plan.theme);
        if (!city.Lashed || !(waitingLaid ?? CommandLine.Has(KitBuildings.FlagOf(city.id)))) return;
        int before = kits.Count;
        kits.AddRange(CityAfloat.Walkways(plan, ground, sea, underfoot));
        kits.AddRange(CityAfloat.Boardings(plan, kits, ground, sea));
        kits.AddRange(CityAfloat.Moored(plan, made, kept, ground, sea));
        walkPieces = kits.Count - before;
    }

    void OnTheWater(Site s, float sea, System.Func<Vector2, float> ground, bool lashed)
    {
        var recipe = Recipe(s.plot, s.w, s.d, s.mid, out bool mirrored);
        bool floats = lashed || s.plot.type.floating || recipe.Rides;
        float at = CityAfloat.Rides(recipe, sea);
        if (!floats)
        {
            at = CityAfloat.Jetty(recipe, sea, CityBlockSkin.Corners(s.mid, s.side, s.front, s.w, s.d), s.Corner(0f), s.front, mirrored, ground);
            doorsteps += KitDoorstep.Steps(recipe, s.Corner(at), s.front, mirrored, p => Mathf.Max(sea, ground(p)));
        }
        kits.Add(new Laid(recipe, s.Corner(at), Facing(s.front), mirrored, s.plot, true));
        Made(recipe, s.Corner(at), s.front, mirrored);
        carried += KitOnGround.CarryDown(recipe, s.Corner(at), s.front, mirrored, ground, floats);
        open++;
        overWater++;
        float high = KitOnGround.HighOf(recipe);
        blocks.Add(new Block(new Vector3(s.mid.x, at + high * 0.5f, s.mid.y), new Vector3(s.w, high, s.d), s.Yaw, true));
    }

    void OnPosts(Site s, float foot, float top)
    {
        open++;
        overWater++;
        foreach (var c in CityBlockSkin.Corners(s.mid, s.side, s.front, s.w - PostThick, s.d - PostThick)) CityBlockSkin.Box(walls, new Vector3(c.x, (foot + top) * 0.5f, c.y), s.side, s.front, PostThick, top - foot, PostThick);
        CityBlockSkin.Roof(roofs, s.plot, s.mid, s.side, s.front, s.w, s.d, top);
        made.Add((s.mid, s.front, s.w, s.d));
        Boxed(s, foot, top, true);
    }

    void FromKit(Site s, KitRecipe recipe, bool mirrored, float foot, float floorAt, System.Func<Vector2, float> ground)
    {
        if (recipe.Walled)
        {
            float under = KitOnGround.RoomGround(recipe, s.Corner(0f), s.front, mirrored, ground) + KitOnGround.OverRoom - recipe.rooms[0].lo.y;
            if (under > floorAt)
            {
                raised++;
                raisedMost = Mathf.Max(raisedMost, under - floorAt);
                floorAt = under;
            }
        }
        bool stepped = Steps(s.plot.type), settled = stepped || Settled(s.plot.type);
        if (settled && !recipe.Rides) floorAt = Mathf.Max(floorAt, KitDoorstep.Clears(recipe, s.Corner(0f), s.front, mirrored, ground));
        if (settled && recipe.doors.Count > 0 && KitDoorstep.StreetOver(s.plot, KitOnGround.Placed(recipe, s.Corner(0f), s.front, mirrored, recipe.doors[0].at.x, 0f), floorAt, out float street, out float away))
        {
            floorAt = street;
            causeways++;
            KitDoorstep.Causeway(recipe, recipe.doors[0].at.x, recipe.doors[0].wide, away, KitBuildings.City(s.plot.type.kitCity).underFloor ?? KitBuildings.City(s.plot.type.kitCity).earthwork.coping, KitBuildings.City(s.plot.type.kitCity).earthwork);
        }
        var at = s.Corner(floorAt);
        kits.Add(new Laid(recipe, at, Facing(s.front), mirrored, s.plot, true));
        if (settled && (stepped || !recipe.Walled)) doorsteps += KitDoorstep.Steps(recipe, at, s.front, mirrored, KitDoorstep.WithItsStreet(s.plot, ground), s.plot.onPoles ? KitBuildings.City(s.plot.type.kitCity).underFloor : null);
        Footed(recipe, at, s.front, mirrored, ground, settled ? KitBuildings.City(s.plot.type.kitCity).underFloor : null, s.plot.onPoles);
        float top = floorAt + KitOnGround.HighOf(recipe);
        if (recipe.Walled)
        {
            Hold(recipe, at, s.front, mirrored, ground);
            Floors(s.plot, recipe, at, s.front, mirrored);
        }
        bool isOpen = recipe.Walled || recipe.open;
        if (isOpen) open++;
        Boxed(s, foot, top, true);
    }

    public void Stand(KitRecipe recipe, Vector2 middle, float y, Vector2 front, System.Func<Vector2, float> ground)
    {
        var side = new Vector2(front.y, -front.x);
        var corner = middle + side * (recipe.frontage * 0.5f) + front * (recipe.depth * 0.5f);
        var at = new Vector3(corner.x, y, corner.y);
        kits.Add(new Laid(recipe, at, Facing(front), false));
        carried += KitOnGround.CarryDown(recipe, at, front, false, ground);
    }

    void Footed(KitRecipe recipe, Vector3 at, Vector2 front, bool mirrored, System.Func<Vector2, float> ground, string footing = null, bool poles = false)
    {
        Made(recipe, at, front, mirrored);
        footOver = Mathf.Max(footOver, KitOnGround.Over(recipe, at, front, mirrored, ground));
        carried += KitOnGround.CarryDown(recipe, at, front, mirrored, ground, false, footing, poles);
        footGap = Mathf.Max(footGap, KitOnGround.Gap(recipe, at, front, mirrored, ground));
    }

    void Plain(Site s, float foot, float floorAt, System.Func<Vector2, float> ground)
    {
        float top = floorAt + Mathf.Max(1, s.plot.type.floors) * FloorHigh;
        CityBlockSkin.Box(walls, new Vector3(s.mid.x, (foot + top) * 0.5f, s.mid.y), s.side, s.front, s.w, top - foot, s.d);
        CityBlockSkin.Roof(roofs, s.plot, s.mid, s.side, s.front, s.w, s.d, top);
        made.Add((s.mid, s.front, s.w, s.d));
        var door = s.mid + s.front * (s.d * 0.5f + 0.02f);
        float doorFoot = ground(door);
        CityBlockSkin.Quad(doors, new Vector3(door.x, Mathf.Max(floorAt, doorFoot), door.y), s.side, DoorWide, DoorHigh, s.front);
        if (floorAt - doorFoot > StepOver)
        {
            var step = s.mid + s.front * (s.d * 0.5f + StepDeep * 0.5f);
            CityBlockSkin.Box(walls, new Vector3(step.x, (doorFoot + floorAt) * 0.5f, step.y), s.side, s.front, DoorWide + 0.4f, floorAt - doorFoot, StepDeep);
            steps++;
        }
        Boxed(s, foot, top, false);
    }

    public const float RampSink = 0.1f, RampGrade = 0.45f, RampFrom = 0.03f, RampThick = 0.15f, RampBeside = 0.3f, LookDown = 2.9f, ShellLeast = 0.5f, ShellUnder = 0.5f;

    public readonly Dictionary<int, List<(Vector3 centre, Vector3 size, Quaternion turn)>> held = new();
    public readonly List<(Vector2 building, Vector2 at, Vector2 front, float width, float depth)> floors = new();
    public const int RampTries = 5;
    public int raised, ramps;
    public float raisedMost, rampMost;

    void Hold(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        var list = new List<(Vector3, Vector3, Quaternion)>();
        float Mx(float x) => mirrored ? r.frontage - x : x;
        float floor = r.rooms[0].lo.y;
        foreach (var b in KitShell.Of(r))
        {
            float lo = b.lo.y, hi = b.hi.y;
            if (!b.floor)
            {
                float low = float.MaxValue;
                for (int i = 0; i < 5; i++)
                {
                    float x = i == 4 ? (b.lo.x + b.hi.x) * 0.5f : (i & 1) == 0 ? b.lo.x : b.hi.x, z = i == 4 ? (b.lo.z + b.hi.z) * 0.5f : (i & 2) == 0 ? b.lo.z : b.hi.z;
                    low = Mathf.Min(low, ground(KitOnGround.Placed(r, corner, front, mirrored, x, z)) - corner.y);
                }
                hi = Mathf.Max(floor + ShellLeast, Mathf.Min(hi, low + LookDown));
                lo = Mathf.Min(lo, low - ShellUnder);
            }
            list.Add((new Vector3(Mx((b.lo.x + b.hi.x) * 0.5f), (lo + hi) * 0.5f, (b.lo.z + b.hi.z) * 0.5f), new Vector3(b.hi.x - b.lo.x, hi - lo, b.hi.z - b.lo.z), Quaternion.identity));
        }
        string look = CityLooks.Stone;
        foreach (var s in r.within) { look = s.look; break; }
        foreach (var t in r.thresholds)
        {
            float tx = (t.lo.x + t.hi.x) * 0.5f, face = t.Face, drop = corner.y + t.lo.y - ground(KitOnGround.Placed(r, corner, front, mirrored, tx, face - 0.2f));
            if (drop < RampFrom) continue;
            float run = Mathf.Max(0.4f, drop / RampGrade);
            for (int i = 0; i < RampTries; i++)
            {
                drop = corner.y + t.lo.y - ground(KitOnGround.Placed(r, corner, front, mirrored, tx, face - run)) + RampSink;
                run = Mathf.Max(0.4f, drop / RampGrade);
            }
            float a = Mathf.Atan2(drop, run), len = Mathf.Sqrt(run * run + drop * drop) + 0.1f, wide = t.hi.x - t.lo.x + RampBeside * 2f;
            var mid = new Vector3(tx, t.lo.y - drop * 0.5f - Mathf.Cos(a) * RampThick * 0.5f, face - run * 0.5f + Mathf.Sin(a) * RampThick * 0.5f);
            var turn = Quaternion.Euler(-a * Mathf.Rad2Deg, 0f, 0f);
            r.near.Add(new KitSolid(SolidShape.Box, look, 0, mid, new Vector3(wide, RampThick, len), turn, 0, 0f, BoneForm.Plain));
            list.Add((new Vector3(Mx(mid.x), mid.y, mid.z), new Vector3(wide, RampThick, len), turn));
            ramps++;
            rampMost = Mathf.Max(rampMost, drop);
        }
        held[kits.Count - 1] = list;
    }

    void Floors(CityPlot p, KitRecipe r, Vector3 corner, Vector2 front, bool mirrored)
    {
        foreach (var q in r.rooms)
        {
            var at = KitOnGround.Placed(r, corner, front, mirrored, (q.lo.x + q.hi.x) * 0.5f, (q.lo.z + q.hi.z) * 0.5f);
            floors.Add((p.Building, at, front, q.hi.x - q.lo.x, q.hi.z - q.lo.z));
        }
    }

    void Slipway(Site s, CitySlip slip, System.Func<Vector2, float> ground)
    {
        shedTop = slip.headHeight + CradleHigh + ShipBerth.Needs.y + ShedOver;
        open++;
        overWater++;
        var yard = Dressed(s.plot, Recipe(s.plot, s.w, s.d, s.mid, out bool mirrored), s.mid, mirrored, ground);
        if (yard != null) SlipFromKit(s, slip, yard, mirrored, ground);
        else
        {
            Shed(s, ground);
            Cradle(s, slip, ground);
        }
        blocks.Add(new Block(new Vector3(s.mid.x, shedTop * 0.5f, s.mid.y), new Vector3(s.w, shedTop, s.d), Mathf.Atan2(s.side.x, s.side.y) * Mathf.Rad2Deg, true));
    }

    void SlipFromKit(Site s, CitySlip slip, KitRecipe yard, bool mirrored, System.Func<Vector2, float> ground)
    {
        float run = (slip.shipTo - slip.shipFrom).magnitude, fall = run > 1f ? Mathf.Atan2(slip.keelFrom - slip.keelTo, run) * Mathf.Rad2Deg : 0f;
        KitOnGround.Sheared(yard, Mathf.Tan(fall * Mathf.Deg2Rad));
        var at = s.Corner(slip.headHeight);
        kits.Add(new Laid(yard, at, Facing(s.front), mirrored, s.plot, true));
        footOver = Mathf.Max(footOver, KitOnGround.Over(yard, at, s.front, mirrored, ground));
        carried += KitOnGround.CarryDown(yard, at, s.front, mirrored, ground);
        footGap = Mathf.Max(footGap, KitOnGround.Gap(yard, at, s.front, mirrored, ground));
        shedTop = slip.headHeight + KitOnGround.HighOf(yard);
        Made(yard, s.Corner(0f), s.front, mirrored);
    }

    void Shed(Site s, System.Func<Vector2, float> ground)
    {
        int rows = Mathf.Max(1, Mathf.CeilToInt((s.d - PostThick) / ShedPostsEvery));
        for (int i = 0; i <= rows; i++)
        {
            float v = -(s.d - PostThick) * 0.5f + (s.d - PostThick) * i / rows;
            for (int hand = -1; hand <= 1; hand += 2)
            {
                var c = s.mid + s.side * (hand * (s.w - PostThick) * 0.5f) + s.front * v;
                float foot = ground(c) - FootSink;
                CityBlockSkin.Box(walls, new Vector3(c.x, (foot + shedTop) * 0.5f, c.y), s.side, s.front, PostThick, shedTop - foot, PostThick);
            }
        }
        CityBlockSkin.Roof(roofs, s.plot, s.mid, s.side, s.front, s.w, s.d, shedTop);
    }

    void Cradle(Site s, CitySlip slip, System.Func<Vector2, float> ground)
    {
        float len = (slip.shipTo - slip.shipFrom).magnitude;
        int n = Mathf.Max(1, Mathf.CeilToInt(len / CradleEvery));
        float shoreNext = 0f;
        for (int i = 0; i <= n; i++)
        {
            float t = i / (float)n, along = len * t;
            var at = Vector2.Lerp(slip.shipFrom, slip.shipTo, t);
            float keel = Mathf.Lerp(slip.keelFrom, slip.keelTo, t) + CradleHigh;
            float foot = Mathf.Min(ground(at), keel - CradleHigh) - FootSink;
            CityBlockSkin.Box(cradle, new Vector3(at.x, (foot + keel) * 0.5f, at.y), s.side, s.front, CradleWide, keel - foot, CradleLong);
            cradles++;
            if (along + 1e-3f < shoreNext) continue;
            shoreNext = along + ShoreEvery;
            for (int hand = -1; hand <= 1; hand += 2)
            {
                var q = at + s.side * (hand * (ShipBerth.Needs.x * 0.5f + ShoreThick * 0.5f));
                float qFoot = ground(q) - FootSink, qTop = keel + ShoreHigh;
                if (qTop <= qFoot) continue;
                CityBlockSkin.Box(cradle, new Vector3(q.x, (qFoot + qTop) * 0.5f, q.y), s.side, s.front, ShoreThick, qTop - qFoot, ShoreThick);
                shores++;
            }
        }
    }

    public void CountOnStreets(CityPlan plan)
    {
        foreach (var p in plan.plots)
        {
            if (!Drawn(p) || HoldsWater(p)) continue;
            var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
            var side = new Vector2(front.y, -front.x);
            float w = p.BuildingWidth, d = p.BuildingDepth;
            for (float u = -w * 0.5f + 0.25f; u < w * 0.5f; u += 0.5f)
                for (float v = -d * 0.5f + 0.25f; v < d * 0.5f; v += 0.5f)
                {
                    var q = p.Building + side * u + front * v;
                    foreach (var s in plan.streets)
                        if (s.way.Nearest(q, out _) < s.way.halfWidth)
                        {
                            onStreets += 0.25f;
                            break;
                        }
                }
        }
    }

    public const float FrontedWithin = CityFronted.FrontedWithin, RoofPitch = CityBlockSkin.RoofPitch;

    public static bool FlatRoof(CityPlot p) => CityBlockSkin.FlatRoof(p);

    public static Vector2 Placed(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, float x, float z) => KitOnGround.Placed(r, corner, front, mirrored, x, z);
}
