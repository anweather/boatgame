using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The fjord town's plan (FjordTown.Make) as the settlement plan every place gives: its buildings with their kit, walls, roof and household, its bounds, ways and what stands at the doors.
public static class FjordTownSettled
{
    public static SettlementPlan Settlement(ISettlementGround ground) => Settlement(FjordTown.Make(FjordVillage.Make(ground)));

    public static SettlementPlan Settlement(FjordTownPlan plan)
    {
        var village = FjordVillage.Settlement(plan.village);
        var v = new SettlementPlan(FjordTown.Key);
        v.pads.AddRange(village.pads);
        v.buildings.AddRange(village.buildings);
        v.bounds.AddRange(village.bounds);
        v.gates.AddRange(village.gates);
        v.ways.AddRange(village.ways);
        v.boats.AddRange(village.boats);
        v.racks.AddRange(village.racks);
        v.things.AddRange(village.things);
        foreach (var b in plan.buildings) v.pads.Add(new EarthPad(b.pad.centre, b.pad.size.x, b.pad.size.y, -b.pad.turn, b.pad.floor, 0.6f));
        foreach (var p in plan.plots)
        {
            if (p.kind != FjordTownPlotKind.Terrace) continue;
            int n = p.edge.Length / 2;
            for (int k = 0; k + 1 < n; k++) v.pads.Add(SettlementPlan.Pad(new[] { p.edge[k], p.edge[k + 1], p.edge[2 * n - 2 - k], p.edge[2 * n - 1 - k] }, p.floor, 0f));
        }
        for (int i = 0; i < plan.buildings.Count; i++) v.buildings.Add(BuildingOf(plan.buildings[i], SeedOf(i)));
        foreach (var bound in plan.Bounds)
        {
            if (bound.kind is FjordTownBoundKind.None or FjordTownBoundKind.RetainingWall) continue;
            foreach (var clear in ClearOfHouses(plan, bound)) v.bounds.Add((clear, bound.kind switch { FjordTownBoundKind.DryStoneWall => VillageBound.DryStone, FjordTownBoundKind.PicketFence => VillageBound.Paling, _ => VillageBound.Rails }));
        }
        foreach (var w in plan.ways)
            if (w.kind is not FjordTownWayKind.Bridge and not FjordTownWayKind.Quay) v.ways.Add((w.line, w.width * 0.5f));
        foreach (var w in plan.works)
        {
            if (w.kind is FjordTownWorkKind.Slipway or FjordTownWorkKind.Landing) v.ways.Add((new[] { w.from, w.to }, w.width * 0.5f));
        }
        v.pieces.AddRange(FjordTownWorks.Of(plan));
        var worked = new GroundWorks(plan.ground.Height, (_, _) => GroundWorks.Stands(false), v.Worked());
        foreach (var w in plan.ways)
            if (w.kind == FjordTownWayKind.Steps) v.pieces.AddRange(FjordTownWorks.Flight(w, worked.Height));
        int before = v.things.Count;
        foreach (var b in plan.buildings) AtTheDoor(v, b);
        foreach (var t in FjordTownLife.Of(plan, v.things.Skip(before).Select(k => k.at))) v.pieces.Add((t.recipe, new Vector3(t.at.x, t.up, t.at.y), t.turn));
        foreach (var b in plan.buildings)
            if (b.Home || b.use is FjordTownUse.Church or FjordTownUse.School) v.ways.Add((new[] { b.door - (b.door - b.pad.centre).normalized * 0.2f, b.door + Outward(b) * DoorstepLong }, DoorstepHalf));
        var paths = plan.buildings.Where(b => b.use == FjordTownUse.Loft).Select(b => ToAWay(plan, b)).Where(p => p != null).ToList();
        foreach (var path in paths) v.ways.Add((path, 0.5f));
        v.Gated();
        v.gates.RemoveAll(o => paths.Exists(p => FjordVillage.ToLine(p, o.at) < 0.3f) || plan.buildings.Exists(b => Vector2.Distance(o.at, b.door) < DoorstepLong));
        for (int i = v.gates.Count - 1; i > 0; i--)
            if (v.gates.FindIndex(o => Vector2.Distance(o.at, v.gates[i].at) < 0.5f) < i) v.gates.RemoveAt(i);
        return v;
    }

    const float HouseClear = 0.35f;

    static IEnumerable<Vector2[]> ClearOfHouses(FjordTownPlan plan, FjordTownBound bound)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(bound.a, bound.b) / 0.1f));
        var hit = plan.buildings.FindAll(b => Built(b, bound.a, bound.b));
        int from = 0;
        for (int i = 0; i <= n + 1; i++)
        {
            bool open = i <= n && !hit.Exists(b => Within(b, Vector2.Lerp(bound.a, bound.b, i / (float)n)));
            if (open) continue;
            if (i - from > 5) yield return new[] { Vector2.Lerp(bound.a, bound.b, from / (float)n), Vector2.Lerp(bound.a, bound.b, (i - 1) / (float)n) };
            from = i + 1;
        }
    }

    static bool Within(FjordTownBuilding b, Vector2 p)
    {
        var d = p - b.pad.centre;
        var along = b.pad.Along;
        return Mathf.Abs(Vector2.Dot(d, along)) < b.pad.size.x * 0.5f + HouseClear && Mathf.Abs(Vector2.Dot(d, new Vector2(-along.y, along.x))) < b.pad.size.y * 0.5f + HouseClear;
    }

    const float DoorstepLong = 2.2f, DoorstepHalf = 0.9f;

    static Vector2[] ToAWay(FjordTownPlan plan, FjordTownBuilding b)
    {
        var step = b.door + Outward(b) * DoorstepLong;
        Vector2[] best = null;
        foreach (var w in plan.ways)
        {
            if (w.kind is FjordTownWayKind.Bridge or FjordTownWayKind.Quay) continue;
            for (int i = 1; i < w.line.Length; i++)
                for (float t = 0f; t <= 1f; t += 0.1f)
                {
                    var to = Vector2.Lerp(w.line[i - 1], w.line[i], t);
                    if (best != null && Vector2.Distance(step, to) >= Vector2.Distance(best[1], best[2]) || Vector2.Distance(step, to) > 40f) continue;
                    if (!plan.buildings.Exists(o => Built(o, step, to))) best = new[] { b.door, step, to };
                }
        }
        var side = new Vector2(-Outward(b).y, Outward(b).x);
        for (float far = 9f; best == null && far > 4f; far -= 1f)
            foreach (float s in new[] { 1f, -1f })
                if (best == null && !plan.buildings.Exists(o => Built(o, step, step + side * (s * far)))) best = new[] { b.door, step, step + side * (s * far) };
        return best;
    }

    static bool Built(FjordTownBuilding b, Vector2 from, Vector2 to)
    {
        int n = Mathf.CeilToInt(Vector2.Distance(from, to) / 0.4f);
        for (int k = 0; k <= n; k++)
        {
            var p = Vector2.Lerp(from, to, k / (float)Mathf.Max(1, n)) - b.pad.centre;
            if (Mathf.Abs(Vector2.Dot(p, b.pad.Along)) < b.pad.size.x * 0.5f + 0.4f && Mathf.Abs(Vector2.Dot(p, b.pad.Across)) < b.pad.size.y * 0.5f + 0.4f) return true;
        }
        return false;
    }

    static Vector2 Outward(FjordTownBuilding b)
    {
        var way = b.door - b.pad.centre;
        float along = Vector2.Dot(way, b.pad.Along) / b.pad.size.x, across = Vector2.Dot(way, b.pad.Across) / b.pad.size.y;
        return Mathf.Abs(along) > Mathf.Abs(across) ? b.pad.Along * Mathf.Sign(along) : b.pad.Across * Mathf.Sign(across);
    }

    static void AtTheDoor(SettlementPlan v, FjordTownBuilding b)
    {
        var outward = b.outward;
        var side = new Vector2(-outward.y, outward.x);
        void Put(QuarterThing kind, Vector2 at, int salt) => v.things.Add((kind, at, 360f * FjordTown.Unit(at, salt)));
        if (!b.Home || b.use == FjordTownUse.WharfHouse) return;
        float half = Mathf.Abs(Vector2.Dot(b.pad.Along * b.pad.size.x * 0.5f, side)) + Mathf.Abs(Vector2.Dot(b.pad.Across * b.pad.size.y * 0.5f, side));
        float hand = Mathf.Abs(b.DoorOff) > 0.4f ? -Mathf.Sign(b.DoorOff) : FjordTown.Unit(b.door, 875) < 0.5f ? -1f : 1f;
        var corner = b.Front + side * (hand * (half - 0.6f)) + outward * 0.55f;
        Put(FjordTown.Unit(b.door, 876) < 0.55f ? QuarterThing.Barrel : QuarterThing.Tub, corner, 877);
    }

    internal static int SeedOf(int i) => 9001 + (i + 1) * 37;

    static SettlementBuilding BuildingOf(FjordTownBuilding b, int seed)
    {
        var pad = b.pad;
        var toDoor = b.door - pad.centre;
        bool endOn = Mathf.Abs(Vector2.Dot(toDoor, pad.Along)) * pad.size.y > Mathf.Abs(Vector2.Dot(toDoor, pad.Across)) * pad.size.x;
        var front = endOn ? pad.Along * Mathf.Sign(Vector2.Dot(toDoor, pad.Along)) : pad.Across * Mathf.Sign(Vector2.Dot(toDoor, pad.Across));
        float wide = endOn ? pad.size.y : pad.size.x, deep = endOn ? pad.size.x : pad.size.y;
        float rise = Mathf.Min(wide, deep) * 0.5f * Mathf.Tan(b.pitch * Mathf.Deg2Rad);
        bool fire = b.Home || b.use is FjordTownUse.FireHouse or FjordTownUse.Smithy or FjordTownUse.Smokehouse;
        var household = new SettlementHousehold(b.use.ToString(), b.name, b.Home, TradeOf(b.trade), StandingOf(b), b.people);
        return new SettlementBuilding(pad.centre, front, wide, deep, pad.floor, b.eaves, rise, WallOf(b), RoofOf(b.roof), false, fire, seed, household, WallingOf(b), KitOf(b), b.use == FjordTownUse.WharfStore && front.y > 0f, doorOff: b.DoorOff, porch: b.porch);
    }

    static string KitOf(FjordTownBuilding b) => b.use switch
    {
        FjordTownUse.WharfStore => FjordTownKit.WharfStore,
        FjordTownUse.Church => FjordTownKit.Church,
        FjordTownUse.Loft => FjordTownKit.Loft,
        FjordTownUse.Boathouse => FjordTownKit.Boathouse,
        FjordTownUse.WharfHouse or FjordTownUse.TownHouse or FjordTownUse.MerchantHouse or FjordTownUse.Inn or FjordTownUse.CustomsHouse or FjordTownUse.Bakery or FjordTownUse.Rectory or FjordTownUse.School or FjordTownUse.FarmHouse or FjordTownUse.MillHouse => FjordTownKit.TownHouse,
        FjordTownUse.Cottage => b.paint is FjordTownPaint.Tar or FjordTownPaint.Bare ? FjordTownKit.Cottage : FjordTownKit.TownHouse,
        FjordTownUse.Barn => FjordTownKit.Barn,
        FjordTownUse.Byre => FjordTownKit.Byre,
        FjordTownUse.Smithy or FjordTownUse.FireHouse => FjordTownKit.HearthHouse,
        FjordTownUse.Mill or FjordTownUse.Sawmill => FjordTownKit.Mill,
        FjordTownUse.Woodshed or FjordTownUse.TarHouse or FjordTownUse.Smokehouse => FjordTownKit.Shed,
        _ => throw new System.ArgumentException($"no kind for {b.use}"),
    };

    static CottageTrade TradeOf(string trade) => trade switch
    {
        "farmer" or "cotter and farmhand" or "cotter and goatherd" => CottageTrade.Farmer,
        "smith" => CottageTrade.Smith,
        "miller" => CottageTrade.Miller,
        "innkeeper" => CottageTrade.Alewife,
        "fisherman" or "skipper" or "net maker" or "pilot" => CottageTrade.Fisher,
        _ => CottageTrade.Labourer,
    };

    static Standing StandingOf(FjordTownBuilding b) => b.paint == FjordTownPaint.White ? Standing.High : b.use is FjordTownUse.Cottage || b.paint is FjordTownPaint.Tar or FjordTownPaint.Bare ? Standing.Low : Standing.Middle;

    static string WallOf(FjordTownBuilding b) => b.use switch
    {
        FjordTownUse.Boathouse or FjordTownUse.FireHouse or FjordTownUse.Smithy => CityLooks.Rubble,
        _ => b.paint switch
        {
            FjordTownPaint.Red => CityLooks.RedBoard,
            FjordTownPaint.Ochre => CityLooks.OchreBoard,
            FjordTownPaint.White => CityLooks.WhiteBoard,
            FjordTownPaint.Tar => CityLooks.Tarred,
            _ => CityLooks.WornPlank,
        },
    };

    static string RoofOf(FjordTownRoof roof) => roof switch
    {
        FjordTownRoof.Turf => CityLooks.Turf,
        FjordTownRoof.Slate => CityLooks.Slate,
        _ => CityLooks.OldPlank,
    };

    static VillageWalling WallingOf(FjordTownBuilding b) => b.use switch
    {
        FjordTownUse.Boathouse or FjordTownUse.FireHouse or FjordTownUse.Smithy => VillageWalling.Rubble,
        FjordTownUse.Cottage or FjordTownUse.Loft or FjordTownUse.Byre => VillageWalling.Log,
        _ => VillageWalling.Plank,
    };
}
