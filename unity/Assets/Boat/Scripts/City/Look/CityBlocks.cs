using System.Collections.Generic;
using UnityEngine;

// A great city's buildings as plain shapes (C39): every plot of its plan (CityPlot) a block of its building's footprint (BuildingWidth by BuildingDepth, at the plot's Building, turned to its front) and its floors' height (FloorHigh a floor) standing on the lowest ground under it with its floor at the plan's (CityPlot.floor, raised to the shore's line by the water, C41; a step up to a door the floor lifts over the ground), with a roof (pitched along its frontage, flat on the great building and the market's) and a door on its front, the street the plan fronts it to; a type drawn from its kit recipe (FromRecipe, C44: the rib house) laid as that recipe instead (the market, which the plan has no plot for, at its middle facing the quay, or, where the ground under it falls more than MarketLevelEnough, on the levelest ground within the market's radius clear of the plan's buildings and the sea, MarketPlace, C71: Rik's market on a cliff stood its shingle floor carried down 20 m as one grey wall), seeded by its place (a common type's blueprint and hand by KitBlueprints.Pick, none the same as a neighbour's of its type; another type mirrored by the seed), on its floor, each of its parts that stands on that floor carried down to the ground under it in its own stuff (CarryDown, C51: a bone as stacked vertebrae, kelp, baleen or a wall as itself; never a plain plinth), its plot kept with it (C64: its household and its door in the people's town), its box kept for the collider, or for a building made to be entered (C59: KitRecipe.Walled) its shell's boxes (KitShell, held), each wall's top never over LookDown above the lowest ground under it, its floor raised to clear the ground under its rooms and a ramp of the floor's stuff from each door down to the ground before it, and its rooms' floors kept (floors) for the town's people; a plot that holds water (a shipyard, a floating or wading building) a roof on posts and no walls, so the water stays open; the yard on the plan's slip (CitySlip, C42) an open shed down its bed, each post on its own ground, and the ship's cradle along her keel's line (keel blocks and shores). Mesh data in the island's frame, a skin each for walls, roofs and doors, and a box a block for its collider. How much of a block lies on a street (OnStreets, against each street's own width) is counted, to be none.
public sealed class CityBlocks
{
    public const float FloorHigh = 3f, RoofPitch = 0.55f, DoorWide = 1.2f, DoorHigh = 2.2f, PostThick = 0.3f, OpenHigh = 5f, WadesUnder = 1.5f, FootSink = 0.5f, StepOver = 0.25f, StepDeep = 1.2f, ShedOver = 1f, ShedPostsEvery = 8f, CradleHigh = 0.6f, CradleEvery = 2f, CradleWide = 0.8f, CradleLong = 0.6f, ShoreEvery = 4f, ShoreHigh = 1.6f, ShoreThick = 0.25f;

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

        public Laid(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored, CityPlot plot = null)
        {
            this.recipe = recipe;
            this.corner = corner;
            this.turn = turn;
            this.mirrored = mirrored;
            this.plot = plot;
        }

        public bool WalkedInto => recipe.open && !recipe.Walled;
    }

    public static readonly HashSet<string> FromRecipe = new() { "rib house", "kelp hut", "workshop", "rib hall", "rib bay market", "spine slip", "try-works", "baleen screen-house", "oil store", "kelp drying racks", "bone carver", "oil seller", "baleen maker", "fishmonger", "inn", "bone store", "bone garden", "fish landing", "wool hall", "windmill" };
    public const float MarketClear = 1f, KitFloorOverStreet = 0.3f;
    public const int PlotSeedFrom = 83, MirroredFrom = 87;

    public readonly List<Laid> kits = new();

    readonly List<(Vector2 at, string type, int laid)> laidBlueprints = new();

    public KitRecipe Recipe(CityPlot p, float w, float d, Vector2 mid, out bool mirrored)
    {
        mirrored = false;
        if (p.type.kit == null || !FromRecipe.Contains(p.type.kit)) return null;
        int seed = Mathf.FloorToInt(Seeded.Unit(PlotSeedFrom, Mathf.RoundToInt(mid.x * 4f), Mathf.RoundToInt(mid.y * 4f)) * 1e6f);
        if (!KitBlueprints.Has(p.type.kit))
        {
            mirrored = Seeded.Unit(seed, MirroredFrom) >= 0.5f;
            return KitBuildings.Make(p.type.kitCity, p.type.kit, w, d, seed);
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

    public void Market(CityPlan plan, System.Func<Vector2, float> ground)
    {
        marketAt = plan.market;
        var city = KitBuildings.City(CityThemes.KitOf(plan.theme).id);
        if (city == null || plan.marketRadius <= 0f) return;
        var type = System.Array.Find(city.types, t => t.role == BuildingRole.Market);
        if (type == null || !FromRecipe.Contains(type.name)) return;
        int seed = Mathf.FloorToInt(Seeded.Unit(PlotSeedFrom, Mathf.RoundToInt(plan.market.x * 4f), Mathf.RoundToInt(plan.market.y * 4f)) * 1e6f);
        int stalls = 0;
        foreach (var f in plan.furniture) if (f.kind == "stall") stalls++;
        float wide = type.frontage;
        var recipe = KitBuildings.Make(city.id, type.name, wide, type.depth, seed);
        while (recipe != null && StallsIn(recipe) < stalls && wide < MarketWidest)
        {
            wide += 1f;
            recipe = KitBuildings.Make(city.id, type.name, wide, type.depth, seed);
        }
        if (recipe == null) return;
        marketStalls = StallsIn(recipe);
        stallsHeld = marketStalls >= stalls;
        var middle = MarketPlace(plan, wide, type.depth, ground, out marketFall, out marketFallAtPlan);
        marketAt = middle;
        var front = plan.quay - middle;
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        var corner = middle + front * (type.depth * 0.5f) + side * (wide * 0.5f);
        var at = new Vector3(corner.x, ground(middle), corner.y);
        foreach (var (kind, edge, faces) in recipe.placedAt)
        {
            if (!kind.Contains("stall")) continue;
            var facing = -side * faces.x - front * faces.z;
            stallsDrawn.Add((Placed(recipe, at, front, false, edge.x, edge.z), facing.normalized));
        }
        Made(recipe, at, front, false);
        footOver = Mathf.Max(footOver, Over(recipe, at, front, false, ground));
        carried += CarryDown(recipe, at, front, false, ground);
        footGap = Mathf.Max(footGap, Gap(recipe, at, front, false, ground));
        kits.Add(new Laid(recipe, at, Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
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
        way.Add(Placed(r, marketCorner, marketFront, false, outside, -WayInBefore));
        way.Add(Placed(r, marketCorner, marketFront, false, outside, z));
        way.Add(Placed(r, marketCorner, marketFront, false, tx, z));
        way.Add(Placed(r, marketCorner, marketFront, false, rx, z));
        return way;
    }
    public Vector2 marketAt;
    public float marketFall, marketFallAtPlan;

    public const float MarketStep = 3f, MarketSample = 3f, MarketLevelEnough = 1.5f, MarketFallPerMetre = 0.05f, MarketOverSea = 0.5f;

    public static Vector2 MarketPlace(CityPlan plan, float wide, float deep, System.Func<Vector2, float> ground, out float fall, out float fallAtPlan)
    {
        fallAtPlan = Fall(plan, plan.market, wide, deep, ground, out bool fits);
        fall = fallAtPlan;
        if (fallAtPlan <= MarketLevelEnough) return plan.market;
        var best = plan.market;
        float score = fits ? fallAtPlan : float.MaxValue;
        for (float ox = -plan.marketRadius; ox <= plan.marketRadius; ox += MarketStep)
            for (float oz = -plan.marketRadius; oz <= plan.marketRadius; oz += MarketStep)
            {
                var off = new Vector2(ox, oz);
                if (off.magnitude > plan.marketRadius) continue;
                var mid = plan.market + off;
                float f = Fall(plan, mid, wide, deep, ground, out bool ok);
                if (!ok) continue;
                float sc = f + off.magnitude * MarketFallPerMetre;
                if (sc >= score) continue;
                score = sc;
                best = mid;
                fall = f;
            }
        return best;
    }

    static float Fall(CityPlan plan, Vector2 mid, float wide, float deep, System.Func<Vector2, float> ground, out bool fits)
    {
        var front = plan.quay - mid;
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        float lo = float.MaxValue, hi = float.MinValue;
        fits = true;
        for (float x = -wide * 0.5f; x <= wide * 0.5f + 1e-3f; x += MarketSample)
            for (float z = -deep * 0.5f; z <= deep * 0.5f + 1e-3f; z += MarketSample)
            {
                float g = ground(mid + side * x + front * z);
                if (g < CityPlans.Freeboard + MarketOverSea) fits = false;
                lo = Mathf.Min(lo, g);
                hi = Mathf.Max(hi, g);
            }
        float reach = Mathf.Sqrt(wide * wide + deep * deep) * 0.5f + MarketClear;
        foreach (var q in plan.plots)
            if (Drawn(q) && (q.at - mid).magnitude < reach + Mathf.Max(q.width, q.depth) * 0.5f) fits = false;
        return hi - lo;
    }
    public float marketWide, marketDeep;

    public readonly List<(Vector2 mid, Vector2 front, float wide, float deep)> made = new();
    public float footOver, footGap;
    public const float FrontedWithin = 3f;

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

    public const float OnTheGround = 0.05f;

    public static Vector2 Placed(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, float x, float z)
    {
        var side = new Vector2(front.y, -front.x);
        return new Vector2(corner.x, corner.z) - side * (mirrored ? r.frontage - x : x) - front * z;
    }

    public static float Over(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        float most = 0f;
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (lo.y > OnTheGround) continue;
            for (int i = 0; i < 5; i++)
            {
                float x = i == 4 ? (lo.x + hi.x) * 0.5f : (i & 1) == 0 ? lo.x : hi.x, z = i == 4 ? (lo.z + hi.z) * 0.5f : (i & 2) == 0 ? lo.z : hi.z;
                most = Mathf.Max(most, corner.y + lo.y - ground(Placed(r, corner, front, mirrored, x, z)));
            }
        }
        return most;
    }

    public const float CarriedUnder = 0.3f, CarriedFrom = 0.004f;
    public const int CarriedCourses = 4;
    public const string Threshold = "kit.opening";
    public int carried;

    public static int CarryDown(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        var under = new List<KitSolid>();
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (lo.y > OnTheGround) continue;
            float low = float.MaxValue;
            for (int i = 0; i < 5; i++)
            {
                float x = i == 4 ? (lo.x + hi.x) * 0.5f : (i & 1) == 0 ? lo.x : hi.x, z = i == 4 ? (lo.z + hi.z) * 0.5f : (i & 2) == 0 ? lo.z : hi.z;
                low = Mathf.Min(low, ground(Placed(r, corner, front, mirrored, x, z)));
            }
            float drop = corner.y + lo.y - low;
            if (drop < CarriedFrom) continue;
            float from = lo.y - drop - CarriedUnder, to = lo.y;
            var size = new Vector3(hi.x - lo.x, 0f, hi.z - lo.z);
            var mid = new Vector3((lo.x + hi.x) * 0.5f, 0f, (lo.z + hi.z) * 0.5f);
            bool round = s.shape == SolidShape.Round || s.shape == SolidShape.Smooth || s.shape == SolidShape.Cone || s.shape == SolidShape.RoundThatch || s.shape == SolidShape.Dome;
            var bone = KitMesh.BoneOf(s.look);
            if (s.look == Threshold)
            {
                under.Add(new KitSolid(SolidShape.Box, "bone.vertebra", s.part, new Vector3(mid.x, (from + to) * 0.5f, mid.z), new Vector3(size.x, to - from, size.z), Quaternion.identity, 0, 0f, BoneForm.AlongX));
                continue;
            }
            if (bone != KitMesh.Bone.None)
            {
                int n = Mathf.Clamp(Mathf.CeilToInt((to - from) / Mathf.Max(0.2f, Mathf.Min(size.x, size.z))), 1, CarriedCourses);
                float each = (to - from) / n;
                for (int k = 0; k < n; k++)
                    under.Add(new KitSolid(SolidShape.Box, "bone.vertebra", s.part, new Vector3(mid.x, to - each * (k + 0.5f), mid.z), new Vector3(size.x, each, size.z), Quaternion.identity, 0, 0f, BoneForm.AlongY));
                continue;
            }
            under.Add(new KitSolid(round ? SolidShape.Round : SolidShape.Box, s.look, s.part, new Vector3(mid.x, (from + to) * 0.5f, mid.z), new Vector3(size.x, to - from, size.z), Quaternion.identity, 0, 0f, BoneForm.Plain));
        }
        r.near.AddRange(under);
        return under.Count;
    }

    public static void Sheared(KitRecipe r, float fall)
    {
        foreach (var list in new[] { r.near, r.inside })
            for (int i = 0; i < list.Count; i++)
            {
                var s = list[i];
                list[i] = new KitSolid(s.shape, s.look, s.part, s.at - Vector3.up * (s.at.z * fall), s.size, s.turn, s.tris, s.course, s.bone);
            }
    }

    public static float Gap(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        var los = new List<Vector3>();
        var his = new List<Vector3>();
        var below = new List<int>();
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (lo.y < -OnTheGround) below.Add(los.Count);
            los.Add(lo);
            his.Add(hi);
        }
        float most = 0f;
        for (int j = 0; j < los.Count; j++)
        {
            var lo = los[j];
            var hi = his[j];
            if (lo.y > OnTheGround || lo.y < -OnTheGround) continue;
            for (int i = 0; i < 5; i++)
            {
                float x = i == 4 ? (lo.x + hi.x) * 0.5f : (i & 1) == 0 ? lo.x : hi.x, z = i == 4 ? (lo.z + hi.z) * 0.5f : (i & 2) == 0 ? lo.z : hi.z;
                float bottom = lo.y, was;
                do
                {
                    was = bottom;
                    foreach (int u in below)
                        if (los[u].y < bottom && his[u].y >= bottom - 0.01f && x >= los[u].x - 0.01f && x <= his[u].x + 0.01f && z >= los[u].z - 0.01f && z <= his[u].z + 0.01f) bottom = los[u].y;
                } while (bottom < was);
                most = Mathf.Max(most, corner.y + bottom - ground(Placed(r, corner, front, mirrored, x, z)));
            }
        }
        return most;
    }

    public static float Distance((Vector2 mid, Vector2 front, float wide, float deep) k, Vector2 at)
    {
        var off = at - k.mid;
        var side = new Vector2(k.front.y, -k.front.x);
        float u = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(off, side)) - k.wide * 0.5f), v = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(off, k.front)) - k.deep * 0.5f);
        return Mathf.Sqrt(u * u + v * v);
    }

    public Vector3 Fronted(CityStreet s)
    {
        var line = new List<Vector2>();
        foreach (var q in s.way.points) line.Add(new Vector2(q.x, q.z));
        return Fronted(line, _ => s.way.halfWidth);
    }

    public Vector3 Fronted(List<Vector2> line, System.Func<Vector2, float> half)
    {
        float left = 0f, right = 0f, all = 0f;
        for (int i = 0; i + 1 < line.Count; i++)
        {
            var a = line[i];
            var b = line[i + 1];
            float len = (b - a).magnitude;
            if (len < 1e-3f) continue;
            var dir = (b - a) / len;
            var n = new Vector2(-dir.y, dir.x);
            var m = (a + b) * 0.5f;
            float h = half(m);
            all += len;
            for (int sd = -1; sd <= 1; sd += 2)
            {
                var edge = m + n * (sd * h);
                bool hit = false;
                foreach (var k in made)
                {
                    float reach = (k.wide + k.deep) * 0.5f + FrontedWithin;
                    if ((k.mid - edge).sqrMagnitude > reach * reach) continue;
                    if (Vector2.Dot(k.mid - m, n * sd) <= 0f) continue;
                    if (Distance(k, edge) <= FrontedWithin) { hit = true; break; }
                }
                if (!hit) continue;
                if (sd < 0) right += len; else left += len;
            }
        }
        return new Vector3(left, right, all);
    }

    public const int HouseLaneHouses = 4;

    public static int HousesOn(CityPlan plan, CityStreet s)
    {
        int n = 0;
        foreach (var p in plan.plots) if (p.street == s && (p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse)) n++;
        return n;
    }

    public static float HalfWidthAt(CityPlan plan, Vector2 at)
    {
        float best = float.MaxValue, half = 0f;
        foreach (var s in plan.streets)
        {
            float d = s.way.Nearest(at, out _);
            if (d < best) { best = d; half = s.way.halfWidth; }
        }
        return half;
    }

    public string FrontedSaid(CityPlan plan)
    {
        var sb = new System.Text.StringBuilder();
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        foreach (RoadRank rank in System.Enum.GetValues(typeof(RoadRank)))
        {
            var sum = Vector3.zero;
            foreach (var s in plan.streets) if (s.rank == rank) sum += Fronted(s);
            sb.Append(string.Format(inv, "{0} {1:0} m, fronted {2:0}% (left {3:0}%, right {4:0}%); ", rank, sum.z, sum.z > 0f ? 50f * (sum.x + sum.y) / sum.z : 0f, sum.z > 0f ? 100f * sum.x / sum.z : 0f, sum.z > 0f ? 100f * sum.y / sum.z : 0f));
        }
        var lanes = Vector3.zero;
        foreach (var s in plan.streets)
        {
            if (s.rank == RoadRank.Major || HousesOn(plan, s) < HouseLaneHouses) continue;
            lanes += Fronted(s);
        }
        sb.Append(string.Format(inv, "streets and lanes with {0} houses or more on them {1:0} m, fronted {2:0}%; ", HouseLaneHouses, lanes.z, lanes.z > 0f ? 50f * (lanes.x + lanes.y) / lanes.z : 0f));
        var net = new CityNetwork(plan);
        var route = net.Route(net.Nearest(plan.quay), net.Nearest(plan.market));
        var f = Fronted(route, q => HalfWidthAt(plan, q));
        sb.Append(string.Format(inv, "the way from the quay to the market {0:0} m, fronted left {1:0}%, right {2:0}%", f.z, f.z > 0f ? 100f * f.x / f.z : 0f, f.z > 0f ? 100f * f.y / f.z : 0f));
        return sb.ToString();
    }

    public IEnumerable<(Vector2 door, Vector2 front)> Doors()
    {
        foreach (var k in kits)
        {
            if (k.recipe.role == BuildingRole.Furniture) continue;
            var fwd = k.turn * Vector3.forward;
            var front = new Vector2(-fwd.x, -fwd.z);
            foreach (var d in k.recipe.doors) yield return (Placed(k.recipe, k.corner, front, k.mirrored, d.at.x, d.at.z), front);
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

    public static float HighOf(KitRecipe r)
    {
        float high = 0f;
        foreach (var b in r.block) high = Mathf.Max(high, b.at.y + b.size.y * 0.5f);
        return high;
    }

    public readonly Skin walls = new(), roofs = new(), doors = new(), cradle = new();
    public readonly List<Block> blocks = new();
    public int open, overWater, steps, cradles, shores;
    public float shedTop = float.NaN;
    public float onStreets;

    public static bool HoldsWater(CityPlot p) => p.type.water || p.type.floating || p.type.wades || p.type.role == BuildingRole.Shipyard;

    public static bool FlatRoof(CityPlot p) => p.type.role == BuildingRole.Great || p.type.role == BuildingRole.Market;

    public static bool Drawn(CityPlot p) => p.type.role != BuildingRole.Street && p.type.role != BuildingRole.Furniture;

    public void Add(CityPlot p, System.Func<Vector2, float> ground, float seaLevel, CitySlip slip = null)
    {
        if (!Drawn(p)) return;
        if (slip != null && !slip.afloat && slip.yard == p)
        {
            Slipway(p, slip, ground);
            return;
        }
        float w = p.BuildingWidth, d = p.BuildingDepth;
        if (w < 0.5f || d < 0.5f) return;
        var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        var mid = p.Building;
        float low = float.MaxValue;
        foreach (var c in Corners(mid, side, front, w, d)) low = Mathf.Min(low, ground(c));
        low = Mathf.Min(low, ground(mid));
        bool water = HoldsWater(p) || low < seaLevel;
        float foot = water ? Mathf.Max(low, seaLevel - 1f) : low - FootSink;
        float floorAt = water ? Mathf.Max(seaLevel, low) : Mathf.Max(low, p.floor);
        if (!water && p.type.kit != null && FromRecipe.Contains(p.type.kit))
            floorAt = Mathf.Max(low, Mathf.Min(floorAt, ground(mid + front * (d * 0.5f)) + KitFloorOverStreet));
        float top = floorAt + Mathf.Max(1, p.type.floors) * FloorHigh;
        float yaw = Mathf.Atan2(front.x, front.y) * Mathf.Rad2Deg;
        if (water && HoldsWater(p) && low >= seaLevel - WadesUnder)
        {
            var wet = Recipe(p, w, d, mid, out bool wetMirrored);
            if (wet != null)
            {
                float at = Mathf.Max(seaLevel, low);
                var wetCorner = mid + front * (d * 0.5f) + side * (w * 0.5f);
                kits.Add(new Laid(wet, new Vector3(wetCorner.x, at, wetCorner.y), Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), wetMirrored, p));
                Made(wet, new Vector3(wetCorner.x, at, wetCorner.y), front, wetMirrored);
                carried += CarryDown(wet, new Vector3(wetCorner.x, at, wetCorner.y), front, wetMirrored, ground);
                open++;
                overWater++;
                blocks.Add(new Block(new Vector3(mid.x, at + HighOf(wet) * 0.5f, mid.y), new Vector3(w, HighOf(wet), d), yaw, true));
                return;
            }
        }
        if (water)
        {
            open++;
            overWater++;
            top = Mathf.Max(top, seaLevel + OpenHigh);
            foreach (var c in Corners(mid, side, front, w - PostThick, d - PostThick)) Box(walls, new Vector3(c.x, (foot + top) * 0.5f, c.y), side, front, PostThick, top - foot, PostThick);
            Roof(p, mid, side, front, w, d, top);
            made.Add((mid, front, w, d));
            blocks.Add(new Block(new Vector3(mid.x, (foot + top) * 0.5f, mid.y), new Vector3(w, top - foot, d), yaw, true));
            return;
        }
        var recipe = Recipe(p, w, d, mid, out bool mirrored);
        if (recipe != null)
        {
            var corner = mid + front * (d * 0.5f) + side * (w * 0.5f);
            if (recipe.Walled)
            {
                float under = RoomGround(recipe, new Vector3(corner.x, 0f, corner.y), front, mirrored, ground) + OverRoom - recipe.rooms[0].lo.y;
                if (under > floorAt)
                {
                    raised++;
                    raisedMost = Mathf.Max(raisedMost, under - floorAt);
                    floorAt = under;
                }
            }
            kits.Add(new Laid(recipe, new Vector3(corner.x, floorAt, corner.y), Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), mirrored, p));
            Made(recipe, new Vector3(corner.x, floorAt, corner.y), front, mirrored);
            footOver = Mathf.Max(footOver, Over(recipe, new Vector3(corner.x, floorAt, corner.y), front, mirrored, ground));
            carried += CarryDown(recipe, new Vector3(corner.x, floorAt, corner.y), front, mirrored, ground);
            footGap = Mathf.Max(footGap, Gap(recipe, new Vector3(corner.x, floorAt, corner.y), front, mirrored, ground));
            top = floorAt + HighOf(recipe);
            if (recipe.Walled)
            {
                Hold(recipe, new Vector3(corner.x, floorAt, corner.y), front, mirrored, ground);
                Floors(p, recipe, new Vector3(corner.x, floorAt, corner.y), front, mirrored);
                open++;
                blocks.Add(new Block(new Vector3(mid.x, (foot + top) * 0.5f, mid.y), new Vector3(w, top - foot, d), yaw, true));
                return;
            }
            if (recipe.open)
            {
                open++;
                blocks.Add(new Block(new Vector3(mid.x, (foot + top) * 0.5f, mid.y), new Vector3(w, top - foot, d), yaw, true));
                return;
            }
        }
        else
        {
            Box(walls, new Vector3(mid.x, (foot + top) * 0.5f, mid.y), side, front, w, top - foot, d);
            Roof(p, mid, side, front, w, d, top);
            made.Add((mid, front, w, d));
        }
        var door = mid + front * (d * 0.5f + 0.02f);
        float doorFoot = ground(door);
        if (recipe == null) Quad(doors, new Vector3(door.x, Mathf.Max(floorAt, doorFoot), door.y), side, DoorWide, DoorHigh, front);
        if (recipe == null && floorAt - doorFoot > StepOver)
        {
            var step = mid + front * (d * 0.5f + StepDeep * 0.5f);
            Box(walls, new Vector3(step.x, (doorFoot + floorAt) * 0.5f, step.y), side, front, DoorWide + 0.4f, floorAt - doorFoot, StepDeep);
            steps++;
        }
        blocks.Add(new Block(new Vector3(mid.x, (foot + top) * 0.5f, mid.y), new Vector3(w, top - foot, d), yaw, false));
    }

    public const float OverRoom = 0.02f, RampSink = 0.1f, RampGrade = 0.45f, RampFrom = 0.03f, RampThick = 0.15f, RampBeside = 0.3f, LookDown = 2.9f, ShellLeast = 0.5f, ShellUnder = 0.5f, GroundEvery = 0.5f;

    public readonly Dictionary<int, List<(Vector3 centre, Vector3 size, Quaternion turn)>> held = new();
    public readonly List<(Vector2 building, Vector2 at, Vector2 front, float width, float depth)> floors = new();
    public const int RampTries = 5;
    public int raised, ramps;
    public float raisedMost, rampMost;

    static IEnumerable<Vector2> Over(KitRoom q)
    {
        for (float x = q.lo.x; ; x += GroundEvery)
        {
            float cx = Mathf.Min(x, q.hi.x);
            for (float z = q.lo.z; ; z += GroundEvery)
            {
                float cz = Mathf.Min(z, q.hi.z);
                yield return new Vector2(cx, cz);
                if (cz >= q.hi.z) break;
            }
            if (cx >= q.hi.x) break;
        }
    }

    public static float RoomGround(KitRecipe r, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        float most = float.MinValue;
        foreach (var q in r.rooms)
            foreach (var at in Over(q)) most = Mathf.Max(most, ground(Placed(r, corner, front, mirrored, at.x, at.y)));
        foreach (var t in r.thresholds)
        {
            var inside = new KitRoom(new Vector3(t.lo.x, t.lo.y, Mathf.Max(t.lo.z, t.Face)), t.hi, true);
            foreach (var at in Over(inside)) most = Mathf.Max(most, ground(Placed(r, corner, front, mirrored, at.x, at.y)));
        }
        return most;
    }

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
                    low = Mathf.Min(low, ground(Placed(r, corner, front, mirrored, x, z)) - corner.y);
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
            float tx = (t.lo.x + t.hi.x) * 0.5f, face = t.Face, drop = corner.y + t.lo.y - ground(Placed(r, corner, front, mirrored, tx, face - 0.2f));
            if (drop < RampFrom) continue;
            float run = Mathf.Max(0.4f, drop / RampGrade);
            for (int i = 0; i < RampTries; i++)
            {
                drop = corner.y + t.lo.y - ground(Placed(r, corner, front, mirrored, tx, face - run)) + RampSink;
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
            var at = Placed(r, corner, front, mirrored, (q.lo.x + q.hi.x) * 0.5f, (q.lo.z + q.hi.z) * 0.5f);
            floors.Add((p.Building, at, front, q.hi.x - q.lo.x, q.hi.z - q.lo.z));
        }
    }

    void Slipway(CityPlot p, CitySlip slip, System.Func<Vector2, float> ground)
    {
        float w = p.BuildingWidth, d = p.BuildingDepth;
        var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        var mid = p.Building;
        var need = ShipBerth.Needs;
        float top = slip.headHeight + CradleHigh + need.y + ShedOver;
        shedTop = top;
        open++;
        overWater++;
        var yard = Recipe(p, w, d, mid, out bool yardMirrored);
        if (yard != null)
        {
            float run = (slip.shipTo - slip.shipFrom).magnitude, fall = run > 1f ? Mathf.Atan2(slip.keelFrom - slip.keelTo, run) * Mathf.Rad2Deg : 0f;
            var yardCorner = mid + front * (d * 0.5f) + side * (w * 0.5f);
            Sheared(yard, Mathf.Tan(fall * Mathf.Deg2Rad));
            var yardAt = new Vector3(yardCorner.x, slip.headHeight, yardCorner.y);
            kits.Add(new Laid(yard, yardAt, Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), yardMirrored, p));
            footOver = Mathf.Max(footOver, Over(yard, yardAt, front, yardMirrored, ground));
            carried += CarryDown(yard, yardAt, front, yardMirrored, ground);
            footGap = Mathf.Max(footGap, Gap(yard, yardAt, front, yardMirrored, ground));
            shedTop = slip.headHeight + HighOf(yard);
            Made(yard, new Vector3(yardCorner.x, 0f, yardCorner.y), front, yardMirrored);
            blocks.Add(new Block(new Vector3(mid.x, shedTop * 0.5f, mid.y), new Vector3(w, shedTop, d), Mathf.Atan2(side.x, side.y) * Mathf.Rad2Deg, true));
            return;
        }
        int rows = Mathf.Max(1, Mathf.CeilToInt((d - PostThick) / ShedPostsEvery));
        for (int i = 0; i <= rows; i++)
        {
            float v = -(d - PostThick) * 0.5f + (d - PostThick) * i / rows;
            for (int s = -1; s <= 1; s += 2)
            {
                var c = mid + side * (s * (w - PostThick) * 0.5f) + front * v;
                float foot = ground(c) - FootSink;
                Box(walls, new Vector3(c.x, (foot + top) * 0.5f, c.y), side, front, PostThick, top - foot, PostThick);
            }
        }
        Roof(p, mid, side, front, w, d, top);
        float len = (slip.shipTo - slip.shipFrom).magnitude;
        int n = Mathf.Max(1, Mathf.CeilToInt(len / CradleEvery));
        float shoreNext = 0f;
        for (int i = 0; i <= n; i++)
        {
            float t = i / (float)n, along = len * t;
            var at = Vector2.Lerp(slip.shipFrom, slip.shipTo, t);
            float keel = Mathf.Lerp(slip.keelFrom, slip.keelTo, t) + CradleHigh;
            float foot = Mathf.Min(ground(at), keel - CradleHigh) - FootSink;
            Box(cradle, new Vector3(at.x, (foot + keel) * 0.5f, at.y), side, front, CradleWide, keel - foot, CradleLong);
            cradles++;
            if (along + 1e-3f < shoreNext) continue;
            shoreNext = along + ShoreEvery;
            for (int s = -1; s <= 1; s += 2)
            {
                var q = at + side * (s * (need.x * 0.5f + ShoreThick * 0.5f));
                float qFoot = ground(q) - FootSink, qTop = keel + ShoreHigh;
                if (qTop <= qFoot) continue;
                Box(cradle, new Vector3(q.x, (qFoot + qTop) * 0.5f, q.y), side, front, ShoreThick, qTop - qFoot, ShoreThick);
                shores++;
            }
        }
        float yaw = Mathf.Atan2(side.x, side.y) * Mathf.Rad2Deg;
        blocks.Add(new Block(new Vector3(mid.x, top * 0.5f, mid.y), new Vector3(w, top, d), yaw, true));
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

    static IEnumerable<Vector2> Corners(Vector2 mid, Vector2 side, Vector2 front, float w, float d)
    {
        yield return mid - side * (w * 0.5f) - front * (d * 0.5f);
        yield return mid + side * (w * 0.5f) - front * (d * 0.5f);
        yield return mid + side * (w * 0.5f) + front * (d * 0.5f);
        yield return mid - side * (w * 0.5f) + front * (d * 0.5f);
    }

    void Roof(CityPlot p, Vector2 mid, Vector2 side, Vector2 front, float w, float d, float top)
    {
        if (FlatRoof(p))
        {
            Box(roofs, new Vector3(mid.x, top + 0.2f, mid.y), side, front, w + 0.4f, 0.4f, d + 0.4f);
            return;
        }
        float ridge = top + d * 0.5f * RoofPitch;
        var e = 0.3f;
        Vector3 P(Vector2 at, float y) => new Vector3(at.x, y, at.y);
        var l0 = mid - side * (w * 0.5f + e) - front * (d * 0.5f + e);
        var r0 = mid + side * (w * 0.5f + e) - front * (d * 0.5f + e);
        var l1 = mid - side * (w * 0.5f + e) + front * (d * 0.5f + e);
        var r1 = mid + side * (w * 0.5f + e) + front * (d * 0.5f + e);
        var lm = mid - side * (w * 0.5f + e);
        var rm = mid + side * (w * 0.5f + e);
        Face(roofs, P(l0, top), P(r0, top), P(rm, ridge), P(lm, ridge));
        Face(roofs, P(r1, top), P(l1, top), P(lm, ridge), P(rm, ridge));
        Tri(roofs, P(l1, top), P(l0, top), P(lm, ridge));
        Tri(roofs, P(r0, top), P(r1, top), P(rm, ridge));
    }

    static void Box(Skin k, Vector3 c, Vector2 side, Vector2 front, float w, float h, float d)
    {
        var x = new Vector3(side.x, 0f, side.y) * (w * 0.5f);
        var z = new Vector3(front.x, 0f, front.y) * (d * 0.5f);
        var y = Vector3.up * (h * 0.5f);
        Face(k, c - x - z - y, c + x - z - y, c + x - z + y, c - x - z + y);
        Face(k, c + x + z - y, c - x + z - y, c - x + z + y, c + x + z + y);
        Face(k, c - x + z - y, c - x - z - y, c - x - z + y, c - x + z + y);
        Face(k, c + x - z - y, c + x + z - y, c + x + z + y, c + x - z + y);
        Face(k, c - x - z + y, c + x - z + y, c + x + z + y, c - x + z + y);
    }

    static void Quad(Skin k, Vector3 foot, Vector2 side, float w, float h, Vector2 facing)
    {
        var x = new Vector3(side.x, 0f, side.y) * (w * 0.5f);
        var a = foot + x;
        var b = foot - x;
        var f = new Vector3(facing.x, 0f, facing.y);
        if (Vector3.Dot(Vector3.Cross(b - a, Vector3.up), f) > 0f) (a, b) = (b, a);
        Face(k, a, b, b + Vector3.up * h, a + Vector3.up * h);
    }

    static void Face(Skin k, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int i = k.vertices.Count;
        k.vertices.Add(a); k.vertices.Add(b); k.vertices.Add(c); k.vertices.Add(d);
        k.triangles.Add(i); k.triangles.Add(i + 2); k.triangles.Add(i + 1);
        k.triangles.Add(i); k.triangles.Add(i + 3); k.triangles.Add(i + 2);
    }

    static void Tri(Skin k, Vector3 a, Vector3 b, Vector3 c)
    {
        int i = k.vertices.Count;
        k.vertices.Add(a); k.vertices.Add(b); k.vertices.Add(c);
        k.triangles.Add(i); k.triangles.Add(i + 2); k.triangles.Add(i + 1);
    }
}
