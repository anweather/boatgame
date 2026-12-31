using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where the starting village's things may stand on a home island they were not drawn for (#1797): a house that would be built out over a slope and a canoe shed on steep or wet ground, in a way or between the fire and the dock is moved to the nearest place that is good, and a boat or a net rack that would lie in a house is moved along the shore. What stands well where it was drawn is not touched, so world 1's village is as it was.
public static class HomeGoodGround
{
    public const float ShedFall = 1.5f, StiltFall = 1.8f, PadFill = 1.3f, ShedHighest = 4.5f, OffTheWalk = 4.7f, OffAWay = 2.4f, OffAWayMost = 9f, OffThePath = 2.6f, OffABoat = 1.6f, FarthestAtAll = 75f, NoFartherHome = 1f;
    public const float RackOffAHouse = 0.6f, BoatOffAHouse = 1.2f, AlongTheShore = 12f, BowLeast = 1.05f;

    static readonly (Vector2 at, float round)[] rests = { (HomeVillageWorks.OldBench, 1.6f), (HomeVillageWorks.GreenAt, 1.8f), (new Vector2(26.7f, 9.35f), 2.8f) };

    public static void Moved(HomeVillagePlan plan, float offAWay)
    {
        foreach (var h in plan.huts)
        {
            if (h.kept || Stands(plan.site, h) && HomeLived.Spares(plan, h) && OffTheWalkInHut(plan, h) && (h.form != HomeForm.Shed || OutOfTheWay(plan, h, offAWay))) continue;
            if (Moved(plan, h, offAWay, HomeVillage.FromAHouse, 0f, HomeVillage.FarthestMoved, NoFartherHome)) continue;
            if (Moved(plan, h, offAWay, HomeVillage.CloseToAHouse, 0f, HomeVillage.FarthestMoved, NoFartherHome)) continue;
            if (Moved(plan, h, offAWay, HomeVillage.CloseToAHouse, 0f, HomeVillage.FarthestMoved, FarthestAtAll)) continue;
            if (Moved(plan, h, offAWay, HomeVillage.CloseToAHouse, 0f, HomeVillage.FarthestMoved, FarthestAtAll, float.MaxValue)) continue;
            Moved(plan, h, offAWay, HomeVillage.CloseToAHouse, HomeVillage.FarthestMoved, FarthestAtAll, FarthestAtAll, float.MaxValue);
        }
    }

    static bool Moved(HomeVillagePlan plan, HomeHut h, float offAWay, float room, float from, float to, float farther, float highest = ShedHighest)
    {
        var place = plan.layout.huts[h.index];
        var (was, turned) = (h.at, h.doorTo);
        var drawn = plan.site.At(place.u, place.v);
        float home = h.form == HomeForm.Shed ? float.MaxValue : (drawn - plan.site.middle).magnitude + farther;
        foreach (var at in Round(plan.site, drawn, from, to))
        {
            if ((at - plan.site.middle).magnitude > home) continue;
            h.at = at;
            h.doorTo = HomeVillage.DoorTo(plan.site, place, h.index, at);
            if (DryAllTheWay(plan.site, at) && Stands(plan.site, h, highest) && OutOfTheWay(plan, h, offAWay) && HomeLived.Spares(plan, h) && OffTheWalkInHut(plan, h) && HomeVillage.HasRoom(plan, h, room) && h.Footprint().All(p => FreeOfPaths(plan, p))) return true;
        }
        (h.at, h.doorTo) = (was, turned);
        return false;
    }

    static IEnumerable<Vector2> Round(HomeVillageSite site, Vector2 middle, float from, float to)
    {
        for (float r = from + 0.5f; r <= to; r += 0.5f)
            for (int k = 0; k < 24; k++) yield return middle + HomeVillageSite.Compass(site.Facing + 180f + 7.5f * (k % 2 == 0 ? k : -k - 1)) * r;
    }

    static bool DryAllTheWay(HomeVillageSite site, Vector2 to)
    {
        for (float s = 0f; s <= 1f; s += 0.025f)
            if (site.Ground(Vector2.Lerp(site.middle, to, s)) < HomeVillage.DryFoot) return false;
        return true;
    }

    public static bool AsDrawn(HomeVillagePlan plan, HomeHut h) => (h.at - plan.site.At(plan.layout.huts[h.index].u, plan.layout.huts[h.index].v)).magnitude < 0.01f;

    public static bool Stands(HomeVillageSite site, HomeHut h, float highest = ShedHighest)
    {
        float low = float.MaxValue, high = float.MinValue;
        foreach (var p in h.Footprint())
        {
            float g = site.Ground(p);
            low = Mathf.Min(low, g);
            high = Mathf.Max(high, g);
        }
        if (low < HomeVillage.DryFoot) return false;
        if (h.form == HomeForm.Shed) return high - low <= ShedFall && high <= highest;
        return h.walls == HomeWalls.Woven ? high - low <= StiltFall : high - low <= HomeVillage.PadFrom || Filled(site, h) <= PadFill;
    }

    static bool OffTheWalkInHut(HomeVillagePlan plan, HomeHut h)
    {
        var site = plan.site;
        var kept = plan.huts.Find(o => o.kept);
        if (kept == null || h.form == HomeForm.Shed || h.walls == HomeWalls.Woven || Falls(site, h) <= HomeVillage.PadFrom) return true;
        float side = Mathf.Max(h.wide, h.deep) + 2f * HomeVillage.Apron, floor = GroundWorks.Balanced((x, z) => site.height(x, z), h.at, h.Front, side, side), over = floor - site.level - HomeVillageSite.HutFloorUp;
        if (over <= 0f) return true;
        var pad = new EarthPad(h.at, side, side, h.doorTo, floor, 1f);
        float reach = over > GroundWorks.WallFrom ? GroundWorks.WallBack : over / GroundWorks.BankStands;
        return kept.Footprint().All(p => pad.Outside(p) > reach);
    }

    static float Falls(HomeVillageSite site, HomeHut h) => h.Footprint().Max(p => site.Ground(p)) - h.Footprint().Min(p => site.Ground(p));

    static float Filled(HomeVillageSite site, HomeHut h)
    {
        float side = Mathf.Max(h.wide, h.deep) + 2f * HomeVillage.Apron, low = float.MaxValue;
        for (float x = -0.5f; x <= 0.501f; x += 0.125f)
            for (float y = -0.5f; y <= 0.501f; y += 0.125f) low = Mathf.Min(low, site.Ground(h.World(new Vector2(x, y) * side)));
        return GroundWorks.Balanced((x, z) => site.height(x, z), h.at, h.Front, side, side) - low;
    }

    public static bool OutOfTheWay(HomeVillagePlan plan, HomeHut h, float offAWay)
    {
        var fire = plan.site.middle;
        var landing = plan.Piece(HomePieceKind.Landing).at;
        bool yarded = plan.Has(HomePieceKind.CanoeYard);
        Vector2 yard = yarded ? plan.Piece(HomePieceKind.CanoeYard).at : fire, leaves = fire;
        float best = float.MaxValue;
        for (float s = 0f; s <= 1f; s += 0.02f)
        {
            var on = Vector2.Lerp(fire, landing, s);
            float cost = (yard - on).magnitude + (on - fire).magnitude * HomeVillage.JoinAlong;
            if (cost < best) (best, leaves) = (cost, on);
        }
        foreach (var p in h.Footprint())
            if (HomeWay.Segment(p, fire, landing) < OffTheWalk || yarded && HomeWay.Segment(p, leaves, yard) < offAWay) return false;
        return true;
    }

    static bool FreeOfPaths(HomeVillagePlan plan, Vector2 p)
    {
        foreach (var path in plan.site.keptWays)
            for (int k = 1; k < path.Length; k++)
                if (HomeWay.Segment(p, path[k - 1], path[k]) < OffThePath) return false;
        foreach (var (at, round) in rests)
            if ((plan.site.At(at.x, at.y) - p).magnitude < round) return false;
        foreach (var boat in plan.layout.shore)
            if ((boat.hut != plan.layout.boatwright || boat.kind != HomeShoreKind.Canoe) && (plan.site.At(boat.u, boat.v) - p).magnitude < boat.lng * 0.5f + OffABoat) return false;
        return true;
    }

    public static bool ShedInAWay(HomeVillagePlan plan)
    {
        var shed = plan.huts[plan.layout.shed];
        return plan.ways.Exists(w => w.kind != HomeWayKind.Shed && w.line.Any(p => shed.Outside(p) < w.wide * 0.5f));
    }

    public static void OffTheHouses(HomeVillagePlan plan, HomeShore s)
    {
        if (ClearOfHouses(plan, s)) return;
        var drawn = s.at;
        var way = s.kind == HomeShoreKind.Canoe ? s.Across : s.Along;
        for (int k = 2; k < 2 + 2 * AlongTheShore / 0.25f; k++)
        {
            s.at = drawn + way * (0.25f * (k / 2) * (k % 2 == 0 ? 1f : -1f));
            if (ClearOfHouses(plan, s) && HomeVillage.OffWashUp(plan.site, s) && DryEnough(plan, s) && plan.shore.TrueForAll(o => Apart(o, s))) return;
        }
        s.at = drawn;
    }

    static bool DryEnough(HomeVillagePlan plan, HomeShore s) => s.kind == HomeShoreKind.Canoe ? plan.Ground(s.at + s.Along * (s.lng * 0.5f)) >= BowLeast : plan.Ground(s.at) >= HomeVillage.DryFoot;

    static IEnumerable<Vector2> AllAlong(HomeShore s)
    {
        for (float d = -0.5f; d <= 0.5f; d += 0.125f) yield return s.at + s.Along * (d * s.lng);
    }

    static bool Apart(HomeShore a, HomeShore b) => AllAlong(b).All(p => a.Outside(p) >= b.wide * 0.5f + 0.2f);

    static bool ClearOfHouses(HomeVillagePlan plan, HomeShore s)
    {
        float room = s.kind == HomeShoreKind.Canoe ? BoatOffAHouse : RackOffAHouse;
        return AllAlong(s).All(p => plan.huts.TrueForAll(h => h.Outside(p) >= room));
    }
}
