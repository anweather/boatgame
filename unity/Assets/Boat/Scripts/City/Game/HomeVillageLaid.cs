using System.Runtime.CompilerServices;
using UnityEngine;

// The starting village's plan as play lays it (C149), plain, so the core can test it: the island maker's plan (HomeVillage.Lay) on the home island's own ground, kept a plan per island (and one for the village as made, one for it as before) and laid only once the island's plan is finished (its hill path found, IslandPlan.finished), never against a path still being tried; the old folk's pad worked into the island's height (IslandPlan.VillageWorks) and drawn round in the ground's fine skin (IslandPlan.FineAreasOf, FineGround), whose ground behind a retaining wall is the slope's own from the pad's edge, under the wall's solid stones, never a step drawn in front of them (VillageWorksDrawnFine) and the village's ground handed to it (IslandPlan.VillageGroundOf), both filled by Fill as the game's assemblies load.
public static class HomeVillageLaid
{
    static readonly object gate = new();
    static readonly ConditionalWeakTable<IslandPlan, HomeVillagePlan> laidAsMade = new(), laidAsBefore = new();
    [System.ThreadStatic] static bool laying;
    [System.ThreadStatic] static IslandPlan lastIsland;
    [System.ThreadStatic] static HomeVillagePlan lastPlan;
    [System.ThreadStatic] static bool lastMade;

    public const float Reach = 80f;

    public static void Fill()
    {
        IslandPlan.VillageWorks = Worked;
        IslandPlan.VillageGroundOf = GroundOf;
        IslandPlan.FineAreasOf = FineAreas;
        IslandPlan.VillageWorksDrawnFine = WorkedDrawnFine;
        IslandPlan.VillageReachOf = ReachOf;
        HomeVillageWorks.Traded = Trades;
        HomesLaying.BeastsGoAbout = VillageAnimals.On;
        Coconuts.Gathered = Trades;
        IslandPlan.VillageStandsOn = Made ? StandsOn : null;
        IslandPlan.VillageRoofsOf = Made ? Roofs : null;
    }

    public const float CrownReach = HomeFlameTree.Spread * 1.3f + 6f, CrownUnder = 8f;

    static Vector4 Crown(HomeVillagePlan plan)
    {
        var tree = plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y);
        return new Vector4(tree.x, tree.y, CrownReach, plan.Ground(tree) + CrownUnder);
    }

    public const float ReachEaves = 1.5f, PlantsOff = 0.7f, TreeRoom = 8f;

    static bool StandsOn(IslandPlan island, Vector2 xz)
    {
        if (!Ready(island)) return false;
        var plan = PlanOf(island);
        if ((xz - plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y)).magnitude < TreeRoom) return true;
        foreach (var h in plan.huts)
            if (h.Outside(xz) < PlantsOff) return true;
        foreach (var s in plan.shore)
            if (island.seed != PlantedAsItWas && OnTheShoreThing(s, xz)) return true;
        return Trades && OnATrade(plan, xz);
    }

    public const int PlantedAsItWas = 1;

    public const float FloatOut = 1.75f, HasAFloat = 5.5f, PlantsOffABoat = 0.4f;

    public static bool OnTheShoreThing(HomeShore s, Vector2 xz)
    {
        if (s.kind == HomeShoreKind.Floats) return false;
        float half = s.kind == HomeShoreKind.Canoe && !s.upturned && s.lng > HasAFloat ? FloatOut : s.wide * 0.5f;
        var d = xz - s.at;
        return Mathf.Abs(Vector2.Dot(d, s.Across)) < half + PlantsOffABoat && Mathf.Abs(Vector2.Dot(d, s.Along)) < s.lng * 0.5f + PlantsOffABoat;
    }

    static System.Collections.Generic.List<VillageRoof> Roofs(IslandPlan island)
    {
        var roofs = new System.Collections.Generic.List<VillageRoof>();
        if (!Ready(island)) return roofs;
        var plan = PlanOf(island);
        var straw = KitMesh.ColourOf(CityLooks.HomeStraw).linear * 0.72f;
        foreach (var h in plan.huts)
            if (h.form != HomeForm.Shed) roofs.Add(new VillageRoof { at = h.at, turn = h.doorTo * Mathf.Deg2Rad, wide = h.wide + ReachEaves, deep = h.deep + ReachEaves, foot = h.groundLow, eaves = h.floor + h.eaves, top = h.floor + h.peak, colour = straw });
        var tree = plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y);
        float foot = plan.Ground(tree);
        var flower = KitMesh.ColourOf(CityLooks.Flame).linear * 0.32f;
        roofs.Add(new VillageRoof { at = tree, foot = foot, eaves = foot, top = foot + HomeFlameTree.High - 3f, wide = HomeFlameTree.TrunkRound * 1.8f });
        foreach (var c in HomeFlameTree.Crown()) roofs.Add(new VillageRoof { at = tree + new Vector2(c.at.x, c.at.z), foot = foot, eaves = foot + c.at.y - c.size.y, top = foot + c.at.y + c.size.y * 0.6f, wide = c.size.x * 1.1f, colour = flower });
        return roofs;
    }

    static bool OnATrade(HomeVillagePlan plan, Vector2 xz)
    {
        var p = plan.site.Local(xz);
        return Mathf.Abs(p.x - (HomeVillageWorks.Board.x + 1f)) < 1.6f && Mathf.Abs(p.y - (HomeVillageWorks.Board.y + 0.5f)) < 1.6f || Mathf.Abs(p.x - (HomeVillageWorks.StallAt.x - 0.6f)) < 2f && Mathf.Abs(p.y - HomeVillageWorks.StallAt.y) < 2.1f;
    }

    static float ReachOf(IslandPlan island)
    {
        if (!Ready(island)) return 0f;
        float most = 0f;
        foreach (var h in PlanOf(island).huts)
            if (h.form != HomeForm.Shed) most = Mathf.Max(most, (h.at - island.village).magnitude + 0.5f * Mathf.Max(h.wide, h.deep) + ReachEaves);
        return most;
    }

    static float WorkedDrawnFine(IslandPlan island, Vector2 xz, float h)
    {
        float worked = Worked(island, xz, h);
        if (worked == h) return h;
        var at = PlanOf(island).works.At(xz.x, xz.y, h);
        return at.wall && at.outside > 0f ? h : worked;
    }

    static System.Collections.Generic.List<FineArea> FineAreas(IslandPlan island)
    {
        if (!Ready(island)) return null;
        var plan = PlanOf(island);
        if (plan.works == null || plan.pads.Count == 0) return null;
        var areas = new System.Collections.Generic.List<FineArea>();
        foreach (var p in plan.pads) areas.Add(new FineArea(p.pad.centre, p.pad.wide, p.pad.deep, p.pad.turn));
        return areas;
    }

    public static bool Ready(IslandPlan island) => island.Finished && island.path != null && island.villageRound > 0f;

    public const string MadeFlag = "-home-village-made";

    public static bool Made = CommandLine.Has(MadeFlag);

    public const string TradeFlag = "-trade";

    public static bool Trades = Made && CommandLine.Has(TradeFlag);

    public static HomeVillagePlan PlanOf(IslandPlan island)
    {
        if (ReferenceEquals(island, lastIsland) && lastMade == Made) return lastPlan;
        HomeVillagePlan plan;
        bool made = Made;
        var laid = made ? laidAsMade : laidAsBefore;
        lock (gate)
        {
            if (!laid.TryGetValue(island, out plan))
            {
                laying = true;
                try { plan = HomeVillage.Lay(Site(island), made ? HomeVillageLayout.Made : HomeVillageLayout.Home); }
                finally { laying = false; }
                laid.Add(island, plan);
            }
        }
        if (island.Finished)
        {
            lastIsland = island;
            lastPlan = plan;
            lastMade = made;
        }
        return plan;
    }

    public static HomeVillageSite Site(IslandPlan p)
    {
        var site = HomeVillageSite.Of(p.seed, p.village, p.villageWay, p.villageLevel, p.villageRound, p.dockFrom, p.dockLength, (x, z) => p.Height(new Vector2(x, z)));
        site.windBlows = new WindBelts(p.seed).Wind(p.village);
        if (p.path != null)
        {
            var way = new Vector2[p.path.points.Count];
            for (int i = 0; i < way.Length; i++) way[i] = new Vector2(p.path.points[i].x, p.path.points[i].z);
            site.keptWays.Add(way);
        }
        for (int k = 0; k < 360; k++)
        {
            float a = k * 2f * Mathf.PI / 360f;
            if (Strewn.Edge(p, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), IslandPlan.WashedUpAbove, out var at) && (at - p.village).magnitude < 150f) site.washUp.Add(at);
        }
        return site;
    }

    static VillageGroundMap GroundOf(IslandPlan island)
    {
        if (!Ready(island)) return null;
        var plan = PlanOf(island);
        var map = HomeVillageGround.Of(plan);
        var g = new VillageGroundMap { corner = map.corner - island.centre, texel = map.texel, width = map.width, height = map.height, rgba = map.rgba, crown = Made ? Crown(plan) : default };
        g.bare = GrassByStones.Laid(VillageGroundMap.Trodden(g.corner, g.texel, g.width, g.height, g.rgba), HomeVillageWorks.StonesInGrass(plan).ConvertAll(k => k.From(island.centre)));
        foreach (WornPath path in map.paths) g.paths.Add(path);
        TroddenGiven.To(g, plan, island.centre);
        foreach (var t in HomeVillageGround.Tucked(plan)) g.plants.Add((t.at - island.centre, t.size, t.turn, (int)t.kind));
        return g;
    }

    static float Worked(IslandPlan island, Vector2 xz, float h)
    {
        if (laying || !Ready(island) || (xz - island.village).sqrMagnitude > Reach * Reach) return h;
        var plan = PlanOf(island);
        if (plan.works == null || plan.pads.Count == 0) return h;
        bool near = false;
        foreach (var p in plan.pads)
        {
            float r = Mathf.Max(p.pad.wide, p.pad.deep) + GroundWorks.Influence;
            if ((xz - p.pad.centre).sqrMagnitude < r * r) near = true;
        }
        if (!near) return h;
        return plan.works.Height(xz.x, xz.y, h);
    }
}
