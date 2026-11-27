using System.Collections.Generic;
using UnityEngine;

// A great city's buildings as plain shapes (C39): every plot of its plan (CityPlot) a block of its building's footprint (BuildingWidth by BuildingDepth, at the plot's Building, turned to its front) and its floors' height (FloorHigh a floor) standing on the lowest ground under it with its floor at the plan's (CityPlot.floor, raised to the shore's line by the water, C41; a step up to a door the floor lifts over the ground), with a roof (pitched along its frontage, flat on the great building and the market's) and a door on its front, the street the plan fronts it to; a type drawn from its kit recipe (FromRecipe, C44: the rib house) laid as that recipe instead, seeded by its place (a common type's blueprint and hand by KitBlueprints.Pick, none the same as a neighbour's of its type; another type mirrored by the seed), on its floor over a footing to its foot the size of what its recipe stands on the ground (Underneath: its near parts that reach within UnderneathBelow of its floor), its box kept for the collider; a plot that holds water (a shipyard, a floating or wading building) a roof on posts and no walls, so the water stays open; the yard on the plan's slip (CitySlip, C42) an open shed down its bed, each post on its own ground, and the ship's cradle along her keel's line (keel blocks and shores). Mesh data in the island's frame, a skin each for walls, roofs and doors, and a box a block for its collider. How much of a block lies on a street (OnStreets, against each street's own width) is counted, to be none.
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

        public Laid(KitRecipe recipe, Vector3 corner, Quaternion turn, bool mirrored)
        {
            this.recipe = recipe;
            this.corner = corner;
            this.turn = turn;
            this.mirrored = mirrored;
        }

        public bool WalkedInto => recipe.open;
    }

    public static readonly HashSet<string> FromRecipe = new() { "rib house", "kelp hut", "workshop", "rib hall", "rib bay market", "spine slip", "try-works", "baleen screen-house", "oil store", "kelp drying racks", "bone carver", "oil seller", "baleen maker", "fishmonger", "inn", "bone store", "bone garden", "fish landing" };
    public const float MarketClear = 1f, KitFloorOverStreet = 0.3f, KitFootingOver = 0.05f, KitFootingRound = 0.1f, UnderneathBelow = 0.5f;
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
        var city = KitBuildings.City(CityThemes.KitOf(plan.theme).id);
        if (city == null || plan.marketRadius <= 0f) return;
        var type = System.Array.Find(city.types, t => t.role == BuildingRole.Market);
        if (type == null || !FromRecipe.Contains(type.name)) return;
        var front = plan.quay - plan.market;
        front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        int seed = Mathf.FloorToInt(Seeded.Unit(PlotSeedFrom, Mathf.RoundToInt(plan.market.x * 4f), Mathf.RoundToInt(plan.market.y * 4f)) * 1e6f);
        var recipe = KitBuildings.Make(city.id, type.name, type.frontage, type.depth, seed);
        if (recipe == null) return;
        var corner = plan.market + front * (type.depth * 0.5f) + side * (type.frontage * 0.5f);
        kits.Add(new Laid(recipe, new Vector3(corner.x, ground(plan.market), corner.y), Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), false));
        kept.Add((plan.market, front, type.frontage + MarketClear * 2f, type.depth + MarketClear * 2f));
    }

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

    public static Vector4 Underneath(KitRecipe r, bool mirrored)
    {
        float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
        foreach (var b in r.near)
        {
            if (b.at.y - b.size.y * 0.5f > UnderneathBelow) continue;
            x0 = Mathf.Min(x0, b.at.x - b.size.x * 0.5f);
            x1 = Mathf.Max(x1, b.at.x + b.size.x * 0.5f);
            z0 = Mathf.Min(z0, b.at.z - b.size.z * 0.5f);
            z1 = Mathf.Max(z1, b.at.z + b.size.z * 0.5f);
        }
        if (x0 > x1) return new Vector4(r.frontage * 0.5f, r.depth * 0.5f, r.frontage, r.depth);
        float cx = (x0 + x1) * 0.5f;
        return new Vector4(mirrored ? r.frontage - cx : cx, (z0 + z1) * 0.5f, x1 - x0, z1 - z0);
    }

    public static float HighOf(KitRecipe r)
    {
        float high = 0f;
        foreach (var b in r.block) high = Mathf.Max(high, b.at.y + b.size.y * 0.5f);
        return high;
    }

    public readonly Skin walls = new(), roofs = new(), doors = new(), cradle = new();
    public readonly List<Block> blocks = new();
    public int open, steps, cradles, shores;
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
        float yaw = Mathf.Atan2(side.x, side.y) * Mathf.Rad2Deg;
        if (water && HoldsWater(p) && low >= seaLevel - WadesUnder)
        {
            var wet = Recipe(p, w, d, mid, out bool wetMirrored);
            if (wet != null)
            {
                float at = Mathf.Max(seaLevel, low);
                var wetCorner = mid + front * (d * 0.5f) + side * (w * 0.5f);
                kits.Add(new Laid(wet, new Vector3(wetCorner.x, at, wetCorner.y), Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), wetMirrored));
                open++;
                blocks.Add(new Block(new Vector3(mid.x, at + HighOf(wet) * 0.5f, mid.y), new Vector3(w, HighOf(wet), d), yaw, true));
                return;
            }
        }
        if (water)
        {
            open++;
            top = Mathf.Max(top, seaLevel + OpenHigh);
            foreach (var c in Corners(mid, side, front, w - PostThick, d - PostThick)) Box(walls, new Vector3(c.x, (foot + top) * 0.5f, c.y), side, front, PostThick, top - foot, PostThick);
            Roof(p, mid, side, front, w, d, top);
            blocks.Add(new Block(new Vector3(mid.x, (foot + top) * 0.5f, mid.y), new Vector3(w, top - foot, d), yaw, true));
            return;
        }
        var recipe = Recipe(p, w, d, mid, out bool mirrored);
        if (recipe != null)
        {
            var corner = mid + front * (d * 0.5f) + side * (w * 0.5f);
            kits.Add(new Laid(recipe, new Vector3(corner.x, floorAt, corner.y), Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)), mirrored));
            if (floorAt - foot > KitFootingOver)
            {
                var under = Underneath(recipe, mirrored);
                var at = corner - side * under.x - front * under.y;
                Box(walls, new Vector3(at.x, (foot + floorAt) * 0.5f, at.y), side, front, under.z + KitFootingRound * 2f, floorAt - foot, under.w + KitFootingRound * 2f);
            }
            top = floorAt + HighOf(recipe);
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

    void Slipway(CityPlot p, CitySlip slip, System.Func<Vector2, float> ground)
    {
        float w = p.BuildingWidth, d = p.BuildingDepth;
        var front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        var mid = p.Building;
        var need = KitRecipe.ShipNeeds;
        float top = slip.headHeight + CradleHigh + need.y + ShedOver;
        shedTop = top;
        open++;
        var yard = Recipe(p, w, d, mid, out bool yardMirrored);
        if (yard != null)
        {
            float run = (slip.shipTo - slip.shipFrom).magnitude, fall = run > 1f ? Mathf.Atan2(slip.keelFrom - slip.keelTo, run) * Mathf.Rad2Deg : 0f;
            var yardCorner = mid + front * (d * 0.5f) + side * (w * 0.5f);
            kits.Add(new Laid(yard, new Vector3(yardCorner.x, slip.headHeight, yardCorner.y), Quaternion.LookRotation(new Vector3(-front.x, 0f, -front.y)) * Quaternion.Euler(fall, 0f, 0f), yardMirrored));
            shedTop = slip.headHeight + HighOf(yard);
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
