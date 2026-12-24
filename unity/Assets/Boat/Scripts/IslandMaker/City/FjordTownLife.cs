using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where the fjord town's things out of doors stand (#1028), by plain rules on its plan, no dice: the cargo boat lies along the quay's straightest stretch and rowing boats at its other mooring posts; goods stand against the stores beside their loading doors and nets and coils at the quay's edge, the middle left to walk; boats are drawn up between the boathouses' slips; the plan's racks carry fish, nets and hay; stalls face the market's way; a home has firewood under its eaves, a bench by its door, washing behind it, a sledge, a cart or a chopping block in its yard; boards and logs lie by the saw mill, the boathouses and the quay's end. Whatever would stand in a doorway, across a way, in a wall, on a ramp, in the well or on another thing is not laid (Free).
public readonly struct FjordTownThing
{
    public readonly KitRecipe recipe;
    public readonly Vector2 at, half;
    public readonly float turn, up;
    public readonly FjordTownSpot spot;

    public FjordTownThing(KitRecipe recipe, FjordTownSpot spot, Vector2 at, Vector2 half, float turn, float up = float.NaN)
    {
        this.recipe = recipe;
        this.spot = spot;
        this.at = at;
        this.half = half;
        this.turn = turn;
        this.up = up;
    }

    public Vector2 Along => new(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));

    public Vector2 Across => new(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));

    public bool Holds(Vector2 p, float margin = 0f) => Mathf.Abs(Vector2.Dot(p - at, Along)) <= half.x + margin && Mathf.Abs(Vector2.Dot(p - at, Across)) <= half.y + margin;

    public IEnumerable<Vector2> Points(float every = 0.3f)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(half.x * 2f / every)), m = Mathf.Max(1, Mathf.CeilToInt(half.y * 2f / every));
        for (int i = 0; i <= n; i++)
            for (int j = 0; j <= m; j++) yield return at + Along * (half.x * (2f * i / n - 1f)) + Across * (half.y * (2f * j / m - 1f));
    }
}

public enum FjordTownSpot { Ground, Quay, Water }

public sealed class FjordTownLife
{
    public const float WayClear = 0.12f, WallClear = 0.05f, DoorHalf = 0.75f, DoorBefore = 1.5f, BoundClear = 0.12f, ThingClear = 0.15f, QuayHalf = 2f;

    readonly FjordTownPlan plan;
    readonly List<Vector2> small;
    readonly List<FjordTownBound> bounds;
    readonly float deck;
    public readonly List<FjordTownThing> things = new();

    public static List<FjordTownThing> Of(FjordTownPlan plan, IEnumerable<Vector2> already) => new FjordTownLife(plan, already).things;

    FjordTownLife(FjordTownPlan plan, IEnumerable<Vector2> already)
    {
        this.plan = plan;
        small = already.ToList();
        bounds = plan.Bounds.ToList();
        deck = FjordTownWorks.QuayLevel(plan);
        Racks();
        Quay();
        Shore();
        Market();
        foreach (var b in plan.buildings.Where(b => b.Home)) Yard(b);
        Works();
    }

    static float Unit(Vector2 at, int salt) => 0.5f + 0.5f * SettlementSums.Hash(Mathf.RoundToInt(at.x * 4f), Mathf.RoundToInt(at.y * 4f), salt);

    static int Seed(Vector2 at) => Mathf.RoundToInt(at.x * 7f) * 31 + Mathf.RoundToInt(at.y * 7f);

    static float Turn(Vector2 along) => Mathf.Atan2(-along.y, along.x) * Mathf.Rad2Deg;

    static Vector2 Left(Vector2 d) => new(-d.y, d.x);

    public static Vector2 Outward(FjordTownBuilding b) => b.outward;

    public static IEnumerable<(Vector2 at, Vector2 outward, float half, float before)> Doorways(FjordTownPlan plan)
    {
        foreach (var b in plan.buildings)
        {
            float half = b.use is FjordTownUse.Barn or FjordTownUse.Boathouse or FjordTownUse.Smithy ? 1.4f : b.porch > 0f ? 1.2f : DoorHalf;
            yield return (b.door, Outward(b), half, b.use == FjordTownUse.Barn ? 3.2f : b.use == FjordTownUse.Boathouse ? 4f : DoorBefore + b.porch);
            if (b.use == FjordTownUse.WharfStore) yield return (b.pad.centre + b.pad.Along * (b.pad.size.x * 0.5f), b.pad.Along, 1.15f, DoorBefore);
            if (b.use == FjordTownUse.Barn && b.eaves > 4f)
            {
                var side = Left(Outward(b)) * -1f;
                float reach = Mathf.Max(b.pad.size.x, b.pad.size.y) * 0.5f;
                yield return (b.pad.centre - side * reach, -side, FjordTownSteads.RampWide * 0.5f + 0.1f, FjordTownSteads.RampLong + 1f);
            }
        }
    }

    bool Free(FjordTownThing t)
    {
        foreach (var o in things)
            if (Vector2.Distance(o.at, t.at) < o.half.magnitude + t.half.magnitude + ThingClear && (t.Points().Any(p => o.Holds(p, ThingClear)) || o.Points().Any(p => t.Holds(p, ThingClear)))) return false;
        if (small.Any(p => t.Holds(p, 0.4f))) return false;
        float reach = t.half.magnitude;
        foreach (var (at, outward, half, before) in Doorways(plan))
            if (Vector2.Distance(at, t.at) < reach + before + half && t.Points().Any(p => Vector2.Dot(p - at, outward) is var o && o > -0.1f && o < before && Mathf.Abs(Vector2.Dot(p - at, Left(outward))) < half)) return false;
        foreach (var pad in plan.buildings.Select(b => b.pad).Concat(plan.village.buildings.Select(b => b.pad)))
            if (Vector2.Distance(pad.centre, t.at) < reach + pad.size.magnitude && t.Points().Any(p => pad.Holds(p, WallClear))) return false;
        foreach (var w in plan.ways)
        {
            if (t.spot != FjordTownSpot.Ground && w.kind == FjordTownWayKind.Quay) continue;
            if (t.Points().Any(p => FjordVillage.ToLine(w.line, p) < w.width * 0.5f + WayClear)) return false;
        }
        foreach (var w in plan.works)
        {
            if (w.kind is FjordTownWorkKind.FishRack or FjordTownWorkKind.NetRack or FjordTownWorkKind.HayRack) continue;
            if (w.kind == FjordTownWorkKind.Crane)
            {
                if (t.spot != FjordTownSpot.Water && t.Holds(FjordTownWorks.CraneFoot(w), 0.9f)) return false;
                continue;
            }
            float clear = w.kind == FjordTownWorkKind.Well ? w.width * 0.5f + 1.1f : w.width * 0.5f + 0.1f;
            var line = w.kind == FjordTownWorkKind.Well ? new[] { w.from, w.from + new Vector2(0.01f, 0f) } : new[] { w.from, w.to };
            if (t.Points().Any(p => FjordVillage.ToLine(line, p) < clear)) return false;
        }
        if (t.spot != FjordTownSpot.Water)
            foreach (var b in bounds)
                if (t.Points().Any(p => FjordVillage.ToLine(new[] { b.a, b.b }, p) < BoundClear) || t.Points(10f).Any(p => FjordTown.Cross(t.at, p, b.a, b.b, out _))) return false;
        return true;
    }

    bool Lay(KitRecipe recipe, Vector2 at, Vector2 along, float? wide = null, float? deep = null, FjordTownSpot spot = FjordTownSpot.Ground, float up = float.NaN)
    {
        var t = new FjordTownThing(recipe, spot, at, new Vector2((wide ?? recipe.frontage) * 0.5f, (deep ?? recipe.depth) * 0.5f), Turn(along), up);
        if (!Free(t)) return false;
        things.Add(t);
        return true;
    }

    void Racks()
    {
        foreach (var w in plan.works)
        {
            if (w.kind is not (FjordTownWorkKind.FishRack or FjordTownWorkKind.NetRack or FjordTownWorkKind.HayRack)) continue;
            var mid = (w.from + w.to) * 0.5f;
            var along = (w.to - w.from).normalized;
            int seed = Seed(mid);
            Lay(w.kind == FjordTownWorkKind.FishRack ? FjordTownThings.FishRack(seed, w.Length) : w.kind == FjordTownWorkKind.NetRack ? FjordTownThings.NetPoles(seed, w.Length) : FjordTownThings.HayRack(seed, w.Length), mid, along);
        }
    }

    static Vector2 On(Vector2[] line, float s, out Vector2 along)
    {
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            if (s <= l || i == line.Length - 1)
            {
                along = (line[i] - line[i - 1]).normalized;
                return line[i - 1] + along * s;
            }
            s -= l;
        }
        along = Vector2.up;
        return line[0];
    }

    void Quay()
    {
        var quay = plan.ways.Find(w => w.kind == FjordTownWayKind.Quay);
        float length = quay.Length, need = FjordTownThings.CargoLong + 1.5f, best = float.MaxValue, from = 0f;
        for (float s = need * 0.5f; s < length - need * 0.5f; s += 0.5f)
        {
            Vector2 a = On(quay.line, s - need * 0.5f, out _), b = On(quay.line, s + need * 0.5f, out _), across = Left((b - a).normalized);
            float bend = 0f;
            for (float d = 0f; d <= need; d += 1f) bend = Mathf.Max(bend, Mathf.Abs(Vector2.Dot(On(quay.line, s - need * 0.5f + d, out _) - a, across)));
            if (bend < best - 0.02f) (best, from) = (bend, s - need * 0.5f);
        }
        Vector2 aft = On(quay.line, from, out _), fore = On(quay.line, from + need, out _), way = (fore - aft).normalized, out1 = -Left(way);
        var berth = (aft + fore) * 0.5f + out1 * (QuayHalf + best + 0.55f + FjordTownThings.CargoWide * 0.5f);
        var cargo = FjordTownThings.CargoBoat(5);
        var posts = new[] { 0.36f, -0.4f };
        foreach (float p in posts)
        {
            Vector2 boat = new(p * FjordTownThings.CargoLong, FjordTownThings.CargoWide * 0.36f), shore = new(p * FjordTownThings.CargoLong + (p > 0f ? 1.4f : -1.2f), FjordTownThings.CargoWide * 0.5f + 0.9f + best);
            KitParts.Beam(cargo, CityLooks.Rope, new Vector3(boat.x, 1.75f, boat.y), new Vector3(shore.x, deck + 0.3f, shore.y), 0.045f);
        }
        cargo.Begin(KitPart.Decking, CityLooks.WornPlank);
        KitParts.Beam(cargo, CityLooks.WornPlank, new Vector3(0.1f, 1.42f, FjordTownThings.CargoWide * 0.42f), new Vector3(0.1f, deck + 0.07f, FjordTownThings.CargoWide * 0.5f + 1.5f + best), 0.07f, false);
        KitParts.Beam(cargo, CityLooks.WornPlank, new Vector3(0.42f, 1.42f, FjordTownThings.CargoWide * 0.42f), new Vector3(0.42f, deck + 0.07f, FjordTownThings.CargoWide * 0.5f + 1.5f + best), 0.07f, false);
        Lay(cargo, berth, way, spot: FjordTownSpot.Water, up: plan.ground.Water);

        Rowboats(quay, length);

        QuayGoods();
        CoilsAndNets(quay, length);
        var end = On(quay.line, 0f, out _);
        foreach (float west in new[] { 4f, 6f, 8f })
            if (Lay(FjordTownThings.Boards(11), end + new Vector2(-west, -2.2f), Vector2.right)) break;
    }

    void Rowboats(FjordTownWay quay, float length)
    {
        for (float s = 5f; s < length - 4f; s += 7.5f)
        {
            var p = On(quay.line, s, out var along);
            var at = p - Left(along) * (QuayHalf + 0.75f + FjordTownThings.RowboatWide * 0.5f + 0.35f * Unit(p, 3701));
            if (Unit(p, 3703) < 0.3f) continue;
            var boat = FjordTownThings.Rowboat(Seed(at), true);
            KitParts.Beam(boat, CityLooks.Rope, new Vector3(FjordTownThings.RowboatLong * 0.48f, 0.72f, 0f), new Vector3(FjordTownThings.RowboatLong * 0.5f + 0.5f, deck + 0.1f, FjordTownThings.RowboatWide * 0.5f + 1f), 0.03f);
            float yaw = 0.06f * (Unit(p, 3705) - 0.5f);
            Lay(boat, at, (along + Left(along) * yaw).normalized, spot: FjordTownSpot.Water, up: plan.ground.Water);
        }
    }

    void QuayGoods()
    {
        foreach (var b in plan.buildings.Where(b => b.use == FjordTownUse.WharfStore))
        {
            var face = b.pad.centre + b.pad.Along * (b.pad.size.x * 0.5f);
            foreach (float side in new[] { -1f, 1f })
            {
                var at = face + b.pad.Along * 0.68f + b.pad.Across * (side * (b.pad.size.y * 0.5f - 0.95f));
                if (Unit(at, 3707) < 0.88f) Lay(FjordTownThings.Goods(Seed(at), Mathf.Min(3, (int)(4f * Unit(at, 3709)))), at, b.pad.Across * -1f, spot: FjordTownSpot.Quay, up: deck);
            }
        }
    }

    void CoilsAndNets(FjordTownWay quay, float length)
    {
        for (float s = 3f; s < length - 2f; s += 5.5f)
        {
            var p = On(quay.line, s, out var along);
            var at = p - Left(along) * (QuayHalf - 0.5f);
            float u = Unit(p, 3711);
            if (u < 0.45f) continue;
            var r = new KitRecipe(FjordTownKit.Id, "coil and net", BuildingRole.Furniture, false, 0.9f, 0.7f, Seed(at));
            r.Begin(KitPart.Lashing, CityLooks.Rope);
            if (u < 0.75f)
                for (int k = 0; k < 3; k++) r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(0f, 0.05f + 0.08f * k, 0f), new Vector3(0.62f - 0.09f * k, 0.09f, 0.62f - 0.09f * k), Quaternion.identity);
            else
                for (int k = 0; k < 3; k++) r.Add(SolidShape.Dome, CityLooks.Net, new Vector3(-0.25f + 0.25f * k, 0.12f, 0.08f * (k % 2)), new Vector3(0.6f, 0.26f + 0.08f * (k % 2), 0.55f), Quaternion.Euler(0f, 50f * k, 0f));
            Lay(r, at, along, spot: FjordTownSpot.Quay, up: deck);
        }
    }

    void Shore()
    {
        var houses = plan.buildings.Where(b => b.use == FjordTownUse.Boathouse).OrderBy(b => b.pad.centre.x).ToList();
        for (int k = 0; k + 1 < houses.Count; k++)
        {
            var between = (houses[k].door + houses[k + 1].door) * 0.5f;
            var seaward = Outward(houses[k]);
            if (Unit(between, 3713) < 0.25f) continue;
            for (float outBy = 1.8f; outBy <= 4f; outBy += 0.6f)
                if (Lay(FjordTownThings.Rowboat(Seed(between), false, k % 2 == 0), between + seaward * outBy, seaward)) break;
        }
        var row = houses[houses.Count - 1];
        var inland = -Outward(row);
        foreach (var b in houses)
        {
            var behind = b.pad.centre + inland * (b.pad.size.x * 0.5f + 1.2f);
            float u = Unit(behind, 3715);
            if (u < 0.4f) Lay(FjordTownThings.NetPoles(Seed(behind), 4.6f), behind + inland * 0.4f, Left(inland));
            else if (u < 0.65f) Lay(FjordTownThings.Goods(Seed(behind), 0), behind - inland * 0.35f, Left(inland));
            else if (u < 0.85f) Lay(FjordTownThings.Logs(Seed(behind)), behind + inland * 0.5f, Left(inland));
        }
        foreach (var b in plan.buildings.Where(b => b.use is FjordTownUse.Smokehouse or FjordTownUse.TarHouse))
            foreach (float s in new[] { -1f, 1f })
            {
                float half = Mathf.Abs(Vector2.Dot(b.pad.Along * b.pad.size.x * 0.5f, Left(Outward(b)))) + Mathf.Abs(Vector2.Dot(b.pad.Across * b.pad.size.y * 0.5f, Left(Outward(b))));
                var at = b.pad.centre + Left(Outward(b)) * (s * (half + 0.75f));
                if (s < 0f) Lay(FjordTownThings.Goods(Seed(at), 0), at, Outward(b));
                else Lay(FjordTownThings.Woodpile(Seed(at), 2.4f), at, Outward(b));
            }
    }

    void Market()
    {
        var way = plan.ways.Find(w => w.name == "the market's way");
        var square = plan.plots.Find(p => p.kind == FjordTownPlotKind.Square);
        int sold = 0;
        for (float s = 4f; s < way.Length; s += 1.1f)
            foreach (float side in new[] { 1f, -1f })
            {
                if (sold >= 6) return;
                var p = On(way.line, s, out var along);
                var outBy = Left(along) * side;
                var at = p + outBy * (way.width * 0.5f + 0.55f + FjordTownThings.StallDeep * 0.5f);
                if (!square.Holds(at)) continue;
                var stall = FjordTownThings.Stall(Seed(at), sold % FjordTownThings.StallGoods.Length);
                if (Lay(stall, at, -Left(outBy), FjordTownThings.StallWide + 1.1f, FjordTownThings.StallDeep + 0.5f)) sold++;
            }
    }

    void Yard(FjordTownBuilding b)
    {
        var f = Outward(b);
        var s = Left(f);
        float deep = Mathf.Abs(Vector2.Dot(b.pad.Along * b.pad.size.x * 0.5f, f)) + Mathf.Abs(Vector2.Dot(b.pad.Across * b.pad.size.y * 0.5f, f)), wide = Mathf.Abs(Vector2.Dot(b.pad.Along * b.pad.size.x * 0.5f, s)) + Mathf.Abs(Vector2.Dot(b.pad.Across * b.pad.size.y * 0.5f, s));
        bool gable = deep > wide;
        float hand = Unit(b.door, 3721) < 0.5f ? 1f : -1f;
        if (b.use == FjordTownUse.WharfHouse || b.quarter == FjordTownQuarter.Scree) return;
        if (Unit(b.door, 3723) < 0.55f)
            foreach (float side in new[] { hand, -hand })
                if (Mathf.Abs(b.DoorOff + side * 1.75f) < wide - 0.75f && Lay(FjordTownThings.Bench(Seed(b.door)), b.door + s * (side * 1.75f) + f * 0.34f, -s)) break;
        if (Unit(b.door, 3725) < 0.8f)
        {
            float pile = Mathf.Min(3.2f, (gable ? deep : wide) * 2f - 1.4f);
            foreach (float side in new[] { hand, -hand })
            {
                var at = gable ? b.pad.centre + s * (side * (wide + 0.36f)) - f * (deep - pile * 0.5f - 0.5f) : b.pad.centre - f * (deep + 0.36f) + s * (side * (wide - pile * 0.5f - 0.5f));
                if (Lay(FjordTownThings.Woodpile(Seed(at), pile), at, gable ? f : s)) break;
            }
        }
        if (Unit(b.door, 3727) < 0.42f)
            foreach (float line in new[] { 5.2f, 3.8f })
            {
                bool laid = false;
                foreach (float back in new[] { 1.8f, 2.6f, 3.6f })
                    if (laid = Lay(FjordTownThings.Washing(Seed(b.door), line), b.pad.centre - f * (deep + back), s, line + 1.7f, 0.7f)) break;
                if (laid) break;
            }
        float yard = Unit(b.door, 3729);
        var thing = yard < 0.2f ? FjordTownThings.Sledge(Seed(b.door)) : yard < 0.38f ? FjordTownThings.Handcart(Seed(b.door)) : yard < 0.62f ? FjordTownThings.ChoppingBlock(Seed(b.door)) : null;
        if (thing == null) return;
        foreach (float back in new[] { 0.4f, -1f, 1.6f })
            foreach (float side in new[] { -hand, hand })
                if (Lay(thing, b.pad.centre + s * (side * (wide + 1.5f)) - f * (deep * back), f)) return;
    }

    void Works()
    {
        foreach (var b in plan.buildings)
        {
            var f = Outward(b);
            var s = Left(f);
            float wide = Mathf.Abs(Vector2.Dot(b.pad.Along * b.pad.size.x * 0.5f, s)) + Mathf.Abs(Vector2.Dot(b.pad.Across * b.pad.size.y * 0.5f, s));
            void Before(KitRecipe r, float side, float outBy)
            {
                foreach (float shift in new[] { 0f, 1.2f, 2.4f })
                    if (Lay(r, b.door + s * side + f * (outBy + shift), s)) return;
            }
            switch (b.use)
            {
                case FjordTownUse.Sawmill:
                    Before(FjordTownThings.Boards(Seed(b.door)), 4.2f, 2.2f);
                    Before(FjordTownThings.Logs(Seed(b.door)), -4.4f, 2.6f);
                    Before(FjordTownThings.Boards(Seed(b.door) + 1), 9.2f, 2.2f);
                    break;
                case FjordTownUse.Smithy:
                    Before(FjordTownThings.LeaningWheel(1), 2.4f, 0.28f);
                    Before(FjordTownThings.LeaningWheel(2), -2.6f, 0.28f);
                    Lay(FjordTownThings.Handcart(9), b.pad.centre + s * (wide + 1.3f), f);
                    break;
                case FjordTownUse.Barn when b.eaves > 4f:
                    Before(FjordTownThings.Sledge(Seed(b.door)), 4f, 1.1f);
                    Before(FjordTownThings.Handcart(Seed(b.door)), -4f, 1.2f);
                    break;
                case FjordTownUse.FireHouse:
                    Lay(FjordTownThings.Woodpile(Seed(b.door), 3f), b.pad.centre + s * (wide + 0.4f), f);
                    Lay(FjordTownThings.Woodpile(Seed(b.door) + 1, 3f), b.pad.centre - s * (wide + 0.4f), f);
                    break;
                case FjordTownUse.Woodshed when Unit(b.door, 3731) < 0.45f:
                    Before(FjordTownThings.ChoppingBlock(Seed(b.door)), 1.7f, 1.2f);
                    break;
            }
        }
    }
}
