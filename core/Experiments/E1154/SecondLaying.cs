// The hand-made village laid a second time (#1154): its settlement plan mirrored with its ground, its buildings re-dressed from the second island's seed (walls, roof cover, openings, trade) with every place, size and way kept, either each drawn from the coast's one mix or leaning to the island's own wall and roof; and the shape changes tried after it: houses dropped, and the houses slid along their lanes.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum Dressing { AsMade, OneMix, IslandsOwn }

public static class SecondLaying
{
    public const float Middle = 200f, OwnShare = 0.8f;
    public const int Salt = 1154;

    static readonly VillageWalling[] HomeWalls = { VillageWalling.Limewash, VillageWalling.Rubble, VillageWalling.Cob };
    static readonly VillageWalling[] WorkWalls = { VillageWalling.Rubble, VillageWalling.Plank };
    static readonly string[] HomeRoofs = { CityLooks.Thatch, CityLooks.Slate };
    static readonly string[] WorkRoofs = { CityLooks.Slate, CityLooks.WornPlank, CityLooks.Thatch };
    static readonly YardTrade[] Trades = { YardTrade.Fisher, YardTrade.Cottager, YardTrade.Woodman, YardTrade.Farmer, YardTrade.Smith, YardTrade.Baker };

    public static Vector2 Flip(Vector2 p) => new(2f * Middle - p.x, p.y);

    static Vector2 FlipWay(Vector2 d) => new(-d.x, d.y);

    public static bool Home(SettlementBuilding h) => h.household.lived;

    public static string Wall(VillageWalling w) => w == VillageWalling.Plank ? CityLooks.WornPlank : CityLooks.Rubble;

    public static (VillageWalling wall, string roof) Own(int seed) => (HomeWalls[Mathf.Min(2, (int)(Seeded.Unit(seed, Salt) * 3f))], HomeRoofs[Mathf.Min(1, (int)(Seeded.Unit(seed, Salt + 1) * 2f))]);

    static T Pick<T>(T[] from, int seed, int salt) => from[Mathf.Min(from.Length - 1, (int)(Seeded.Unit(seed, Salt + salt) * from.Length))];

    public static SettlementBuilding Dressed(SettlementBuilding h, int island, Dressing how)
    {
        if (how == Dressing.AsMade) return h;
        int seed = h.seed + island * 7919;
        bool home = Home(h) || h.chimney;
        var wall = Pick(home ? HomeWalls : WorkWalls, seed, 11);
        var roof = Pick(home ? HomeRoofs : WorkRoofs, seed, 12);
        if (h.lean && roof == CityLooks.Thatch) roof = CityLooks.WornPlank;
        if (how == Dressing.IslandsOwn && home)
        {
            var own = Own(island);
            if (Seeded.Unit(seed, Salt + 13) < OwnShare) wall = own.wall;
            if (Seeded.Unit(seed, Salt + 14) < OwnShare) roof = own.roof;
        }
        return new SettlementBuilding(h.at, h.front, h.wide, h.deep, h.floor, h.eaves, h.rise, Wall(wall), roof, h.lean, h.chimney, seed, h.household, wall);
    }

    public static SettlementPlan Lay(SettlementPlan made, int island, Dressing how, bool mirrored)
    {
        Vector2 P(Vector2 p) => mirrored ? Flip(p) : p;
        Vector2 W(Vector2 d) => mirrored ? FlipWay(d) : d;
        float T(float turn) => mirrored ? -turn : turn;
        var v = new SettlementPlan(made.key);
        foreach (var h in made.buildings)
        {
            var d = Dressed(h, island, how);
            v.buildings.Add(new SettlementBuilding(P(d.at), W(d.front), d.wide, d.deep, d.floor, d.eaves, d.rise, d.wall, d.roof, d.lean, d.chimney, d.seed, d.household, d.walling));
        }
        foreach (var (line, kind) in made.bounds) v.bounds.Add((line.Select(P).ToArray(), kind));
        foreach (var (line, half) in made.ways) v.ways.Add((line.Select(P).ToArray(), half));
        foreach (var (at, heading, over) in made.boats) v.boats.Add((P(at), T(heading), over));
        foreach (var (from, to) in made.racks) v.racks.Add((P(from), P(to)));
        foreach (var (kind, at, turn) in made.things) v.things.Add((kind, P(at), T(turn)));
        return v;
    }

    public static YardSite Yard(SettlementPlan v, int island, Dressing how, Func<float, float, float> height, Func<float, float, float> water)
    {
        var site = new YardSite("second", height, water);
        for (int i = 0; i < v.buildings.Count; i++)
        {
            var h = v.buildings[i];
            var trade = YardSites.TradeOf(YardSites.Coastal, h.household.use ?? "", h.household.name ?? "");
            if (trade == null) { site.buildings.Add(new YardBuilding(h.at, h.front, h.wide, h.deep)); continue; }
            int seed = 32000 + h.seed;
            var own = how == Dressing.AsMade ? trade.Value : Seeded.Unit(seed, Salt + 21) < 0.4f ? YardTrade.Fisher : Pick(Trades, seed, 22);
            site.homes.Add(new YardHome(h.at, h.front, VillageDrawn.Door(h), h.wide, h.deep, h.floor, seed, h.household.name, YardHousehold.Of(own, seed)));
        }
        foreach (var (line, half) in v.ways) site.ways.Add((line, half));
        foreach (var (line, _) in v.bounds) site.bounds.Add(line);
        foreach (var (at, _, _) in v.boats) site.laid.Add((at, 2.6f, null));
        foreach (var (from, to) in v.racks)
            for (float t = 0f; t <= 1f; t += 0.25f) site.laid.Add((Vector2.Lerp(from, to, t), 0.6f, null));
        foreach (var (kind, at, _) in v.things) site.laid.Add((at, YardSizes.Reach(kind), YardSizes.OfQuarter(kind)));
        return site;
    }

    public static string Owner(string name, List<CoastalBuilding> all)
    {
        string best = name;
        foreach (var b in all)
            if (name.StartsWith(b.name + " ") && b.name.Length < best.Length) best = b.name;
        return best;
    }

    public static SettlementPlan Without(SettlementPlan v, Func<SettlementBuilding, bool> gone)
    {
        var o = Lay(v, 0, Dressing.AsMade, false);
        o.buildings.RemoveAll(h => gone(h));
        return o;
    }

    public static SettlementPlan Slid(SettlementPlan v, CoastalVillagePlan plan, int island, Func<float, float, float> height)
    {
        var o = Lay(v, 0, Dressing.AsMade, false);
        var lanes = new[] { CoastalVillage.Cove, CoastalVillage.Back, CoastalVillage.Water, CoastalVillage.Hill }.Select(plan.Way).ToArray();
        var owners = plan.buildings.Where(b => b.use is CoastalUse.Cottage or CoastalUse.Alehouse).ToList();
        for (int i = 0; i < o.buildings.Count; i++)
        {
            var h = o.buildings[i];
            var owner = owners.Find(b => b.name == Owner(h.household.name, plan.buildings));
            if (owner == null) continue;
            var lane = lanes.OrderBy(l => l.From(owner.at)).First();
            float along = Along(lane, owner.at), pivot = lane.length * 0.35f;
            float stretch = 1.2f + 0.2f * Seeded.Unit(island, Salt + 40 + Array.IndexOf(lanes, lane));
            float to = Mathf.Clamp(pivot + (along - pivot) * stretch, 2f, lane.length - 2f);
            var from = lane.At(along, out var d0);
            var there = lane.At(to, out var d1);
            float turn = Mathf.Atan2(d1.x, d1.y) - Mathf.Atan2(d0.x, d0.y), c = Mathf.Cos(turn), s = Mathf.Sin(turn);
            Vector2 R(Vector2 p) => new(p.x * c + p.y * s, -p.x * s + p.y * c);
            var at = there + R(h.at - from);
            float floor = h.floor + height(at.x, at.y) - height(h.at.x, h.at.y);
            o.buildings[i] = new SettlementBuilding(at, R(h.front), h.wide, h.deep, floor, h.eaves, h.rise, h.wall, h.roof, h.lean, h.chimney, h.seed, h.household, h.walling);
        }
        return o;
    }

    static float Along(CoastalWay lane, Vector2 p)
    {
        float best = float.MaxValue, at = 0f;
        for (float s = 0f; s <= lane.length; s += 0.5f)
        {
            float d = Vector2.Distance(lane.At(s, out _), p);
            if (d < best) { best = d; at = s; }
        }
        return at;
    }

    public static int Overlaps(SettlementPlan v)
    {
        int n = 0;
        for (int i = 0; i < v.buildings.Count; i++)
            for (int j = i + 1; j < v.buildings.Count; j++)
            {
                var a = v.buildings[i];
                var b = new YardBuilding(v.buildings[j].at, v.buildings[j].front, v.buildings[j].wide, v.buildings[j].deep);
                bool hit = false;
                for (float x = -0.4f; x <= 0.41f && !hit; x += 0.2f)
                    for (float y = -0.4f; y <= 0.41f && !hit; y += 0.2f)
                        hit = b.Outside(a.at + a.Across * (a.wide * x) + a.front * (a.deep * y)) < 0f;
                if (hit) n++;
            }
        return n;
    }
}
