// The islands a crew comes to, laid from the game's own plans: the grown home with the village C149 laid, its palms, forest, plants and rocks; the wreck cay with its logs; the forest island; and a made island by the island maker with its growth, its town's houses, or, for a farmstead, a hermit or a small village (which the game lays but does not draw yet), a stand-in of so many homes round the place its plan gives. People stand in the settlements by the same rule everywhere: a stated number near where a crew stands.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Grounds
{
    const float Finest = 4f, Margin = 90f;
    const int MostCells = 560;

    static Ground Bare(string name, Vector2 centre, float half)
    {
        float step = Mathf.Max(Finest, 2f * half / MostCells);
        int n = Mathf.CeilToInt(2f * half / step) + 1;
        return new Ground { name = name, centre = centre, half = half, step = step, n = n, heights = new float[n * n], cover = new Thing[n * n], wooded = new bool[n * n] };
    }

    static Vector2 Local(Ground g, int k) => new(-g.half + k % g.n * g.step, -g.half + k / g.n * g.step);

    static float Slope(Ground g, Vector2 p)
    {
        float d = g.step;
        return new Vector2(g.At(p + new Vector2(d, 0f)) - g.At(p - new Vector2(d, 0f)), g.At(p + new Vector2(0f, d)) - g.At(p - new Vector2(0f, d))).magnitude / (2f * d);
    }

    public static Ground Planned(IslandPlan plan, int seed, string name)
    {
        var g = Bare(name, plan.centre, plan.half);
        g.biome = plan.tall != null ? "pines" : "palms";
        var coral = new float[g.n * g.n];
        var rock = new float[g.n * g.n];
        Parallel.For(0, g.n, j =>
        {
            for (int i = 0; i < g.n; i++)
            {
                int k = j * g.n + i;
                g.heights[k] = plan.Shape(plan.centre + Local(g, k), out coral[k], out rock[k], out _);
            }
        });
        var paths = plan.WornPaths();
        Parallel.For(0, g.n * g.n, k =>
        {
            var p = Local(g, k);
            float h = g.heights[k], slope = Slope(g, p);
            var ground = h < 0f ? coral[k] > 0.3f ? Thing.Reef : Thing.Shallows : rock[k] > 0.4f || slope > 1f ? Thing.Rock : LandLook.SandOn(plan, p, h, 1f / Mathf.Sqrt(1f + slope * slope)) > 0.5f ? Thing.Sand : Thing.Grass;
            g.cover[k] = ground;
        });
        foreach (var path in paths ?? new List<WornPath>())
            foreach (var q in PointsOf(path)) g.cover[g.Cell(q - plan.centre)] = Thing.Path;
        foreach (var p in PalmGroves.Place(plan, seed)) g.Add(Thing.Palm, p.Foot, g.At(p.Foot), p.height + 1f, PalmPlan.CrownReach(p.height), p.height * 0.75f);
        int fine = plan.GridPoints(out float step);
        var heights = new float[fine * fine];
        Parallel.For(0, fine, j =>
        {
            for (int i = 0; i < fine; i++) heights[j * fine + i] = plan.Height(plan.centre + new Vector2(-plan.half + i * step, -plan.half + j * step));
        });
        var stems = g.all.Select(s => s.at).ToList();
        if (plan.tall != null || plan.Grown != null) AddTrees(g, plan.Grown != null ? GrownForest.Place(plan, heights, fine, step) : ForestTrees.Place(plan), stems);
        foreach (var r in IslandRocks.Build(IslandWorld.Current.Options, plan, heights, fine, step, stems, GroundLayers.WeatherFrom(seed)).rocks) g.Add(Thing.Rock, new Vector2(r.at.x, r.at.z), r.at.y - r.size.y * 0.2f, r.size.y, Mathf.Max(r.size.x, r.size.z) * 0.5f);
        if (plan.tall != null) return g;
        var beach = BeachPlants.Build(plan, heights, fine, step, stems);
        foreach (var b in beach) g.Add(b.kind == BeachPlants.Kind.Driftwood ? Thing.Wreckage : Thing.BeachPlant, b.Local, b.at.y, b.size.y, Mathf.Max(b.size.x, b.size.z) * 0.5f);
        var layers = GroundLayers.Make(heights, fine, step, plan.half, GroundLayers.WeatherFrom(seed), plan.seed, plan.AnchorShift, GrownGroundLook.WetOf(plan));
        foreach (var b in InlandPlants.Build(plan, heights, fine, step, layers, PalmGroves.Shade(PalmGroves.Place(plan, seed)), beach, new List<InlandPlants.Round>())) g.Add(Thing.Bush, b.Local, b.at.y, b.size.y, b.Reach);
        return g;
    }

    static IEnumerable<Vector2> PointsOf(WornPath path)
    {
        for (int k = 1; k < path.line.Count; k++)
        {
            Vector2 a = path.line[k - 1], b = path.line[k];
            for (float u = 0f; u <= 1f; u += Mathf.Max(0.02f, 2f / Mathf.Max(1f, (b - a).magnitude))) yield return Vector2.Lerp(a, b, u);
        }
    }

    static void AddTrees(Ground g, List<ForestTrees.Tree> trees, List<Vector2> stems)
    {
        foreach (var t in trees)
        {
            if (t.kind == ForestTrees.Kind.Windfall) continue;
            bool low = ForestTrees.Low(t.kind);
            g.Add(low ? Thing.Bush : Thing.Tree, t.Local, t.foot.y, t.height, low ? t.height * 0.6f : t.height * 0.17f, low ? 0f : t.height * 0.35f);
            if (!low) stems?.Add(t.Local);
        }
    }

    public static Ground Home(int seed)
    {
        var plan = IslandPlan.Home(seed);
        var g = Planned(plan, seed, "home");
        g.home = g.peopled = true;
        var site = HomeVillageSite.Of(seed, plan.village, plan.villageWay, plan.villageLevel, plan.villageRound, plan.dockFrom, plan.dockLength, (x, z) => plan.Height(new Vector2(x, z)));
        site.windBlows = new WindBelts(seed).Wind(plan.village);
        if (plan.path != null) site.keptWays.Add(plan.path.points.Select(q => new Vector2(q.x, q.z)).ToArray());
        var laid = HomeVillage.Lay(site);
        foreach (var h in laid.huts) g.Add(Thing.HomeHut, h.at - g.centre, g.At(h.at - g.centre), Mathf.Max(h.peak - g.At(h.at - g.centre), 3f), Mathf.Max(h.wide, h.deep) * 0.5f + 0.5f);
        foreach (var t in laid.things)
            if (!t.inside) g.Add(Thing.HomeThing, t.at - g.centre, g.At(t.at - g.centre), 0.9f, Mathf.Max(0.25f, Mathf.Max(t.half.x, t.half.y)));
        foreach (var p in laid.pieces) g.Add(p.kind == HomePieceKind.Fire ? Thing.HomeFire : Thing.HomeThing, p.at - g.centre, g.At(p.at - g.centre), p.kind is HomePieceKind.Seat or HomePieceKind.Bench ? 0.45f : p.kind == HomePieceKind.Fire ? 0.9f : 1.4f, p.kind == HomePieceKind.Fire ? 0.5f : Mathf.Clamp(Mathf.Max(p.half.x, p.half.y), 0.4f, 2.5f));
        g.landing = plan.DockHead - g.centre;
        g.landingOut = plan.villageWay;
        g.spot = laid.hearth - g.centre + new Vector2(2.4f, 1.8f);
        g.top = plan.path != null ? new Vector2(plan.path.top.x, plan.path.top.z) - g.centre : TopOf(g);
        Built(g, plan.dockFrom - g.centre, g.landing, VillageLayout.DeckUp, Thing.HomeThing);
        People(g, Thing.Villager, laid.hearth - g.centre, 24, 34f, seed);
        return g;
    }

    public static Ground Wreck(int seed)
    {
        var g = Planned(IslandPlan.Wreck(seed), seed, "the wreck cay");
        g.wreck = true;
        var toHome = (IslandPlan.Home(seed).centre - g.centre).normalized;
        g.landing = g.ShoreToward(toHome);
        g.landingOut = toHome;
        g.spot = g.landing - toHome * 5f;
        g.top = TopOf(g);
        for (int k = 0; k < 14; k++)
        {
            float a = Seeded.Unit(seed * 31 + k, 5) * 6.283f, r = 3f + 13f * Seeded.Unit(seed * 31 + k, 6);
            var at = g.spot + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
            g.Add(Thing.Wreckage, at, g.At(at), k == 0 ? 2.6f : 0.4f, k == 0 ? 3f : 1.4f);
        }
        return g;
    }

    public static Ground Forest(int seed)
    {
        var plan = IslandPlan.Forest(seed);
        var g = Planned(plan, seed, "the forest island");
        g.forest = true;
        g.landing = plan.tall.landing - g.centre;
        g.landingOut = (plan.tall.landingWater - plan.tall.landing).normalized;
        g.spot = g.landing - g.landingOut * 45f;
        g.top = plan.tall.top - g.centre;
        return g;
    }

    static void Built(Ground g, Vector2 from, Vector2 to, float high, Thing thing)
    {
        for (float u = 0f; u <= 1f; u += 1f / Mathf.Max(1f, (to - from).magnitude))
        {
            int k = g.Cell(Vector2.Lerp(from, to, u));
            g.heights[k] = Mathf.Max(g.heights[k], high);
            g.cover[k] = thing;
        }
    }

    static Vector2 TopOf(Ground g)
    {
        int best = 0;
        for (int k = 1; k < g.heights.Length; k++)
            if (g.heights[k] > g.heights[best]) best = k;
        return Local(g, best);
    }

    public static Ground Made(int seed, PlacedIsland p, WorldSites sites, Isle isle, Vector2 from)
    {
        var (shape, plan) = IslandsKeptInTheCore.Settled(seed, p, sites.GrantOf(p), sites.OrderOf(p));
        var g = Bare(isle.name, isle.centre, isle.land + Margin);
        g.biome = isle.biome;
        g.theme = isle.theme;
        g.town = isle.people == SettlementKind.City;
        g.peopled = isle.people != null;
        Parallel.For(0, g.n, j =>
        {
            for (int i = 0; i < g.n; i++)
            {
                int k = j * g.n + i;
                var q = Local(g, k);
                g.heights[k] = shape.Height(q);
                g.cover[k] = Of(shape.GroundAt(q, 2f), g.town);
            }
        });
        var growth = IslandGrowth.For(shape, plan, seed, GroundLayers.WeatherFrom(seed));
        foreach (var t in growth.Every())
        {
            AddTrees(g, t.trees, null);
            foreach (var palm in t.palms) g.Add(Thing.Palm, palm.Foot, palm.foot.y, palm.height + 1f, PalmPlan.CrownReach(palm.height), palm.height * 0.75f);
        }
        var landings = IslandCheck.Landings(shape);
        var toward = (from - g.centre).normalized;
        var best = landings.OrderBy(l => Vector2.Angle(l.shore, toward)).FirstOrDefault();
        g.landing = best != null ? best.shore : g.ShoreToward(toward);
        g.landingOut = g.landing.normalized;
        g.top = TopOf(g);
        g.spot = g.landing - g.landingOut * Mathf.Min(45f, g.landing.magnitude * 0.6f);
        if (g.town) Town(g, plan.city, seed);
        else if (g.peopled) Country(g, plan, seed);
        return g;
    }

    static Thing Of(IslandGround ground, bool town) => ground switch
    {
        IslandGround.Deep or IslandGround.Shallows => Thing.Shallows,
        IslandGround.Reef => Thing.Reef,
        IslandGround.Beach => Thing.Sand,
        IslandGround.Cliff => Thing.Rock,
        IslandGround.Lake or IslandGround.River => Thing.Stream,
        IslandGround.Road => town ? Thing.TownStreet : Thing.Path,
        IslandGround.Field => Thing.Field,
        _ => Thing.Grass,
    };

    static void Town(Ground g, CityPlan city, int seed)
    {
        foreach (var plot in city.plots)
        {
            if (plot.Open) continue;
            int floors = Math.Max(1, Math.Max(plot.storeys, plot.Form != null ? Math.Max(plot.type.floors, 1) : plot.type.floors));
            g.Add(Thing.TownHouse, plot.Building, g.At(plot.Building), floors * 2.9f + 2f, 0.25f * (plot.BuildingWidth + plot.BuildingDepth) + 0.4f);
        }
        foreach (var f in city.furniture) g.Add(Thing.TownStreet, f.at, g.At(f.at), 1.4f, 0.5f);
        void Paved(Vector2 at, float r)
        {
            for (float y = -r; y <= r; y += g.step * 0.7f)
                for (float x = -r; x <= r; x += g.step * 0.7f)
                    if (x * x + y * y <= r * r && g.At(at + new Vector2(x, y)) > 0f) g.cover[g.Cell(at + new Vector2(x, y))] = Thing.TownStreet;
        }
        Paved(city.market, Mathf.Max(8f, city.marketRadius));
        foreach (var a in city.areas) Paved(a.at, a.radius > 0f ? a.radius : Mathf.Min(a.width, a.depth) * 0.5f);
        foreach (var street in city.streets)
            foreach (var q in street.way.points) Paved(new Vector2(q.x, q.z), 3f);
        g.landing = city.quayEnd.magnitude > 1f ? city.quayEnd : city.quay;
        g.landingOut = city.seaward.magnitude > 0.1f ? city.seaward.normalized : g.landing.normalized;
        Built(g, city.quay, g.landing, 1.4f, Thing.TownStreet);
        g.spot = city.market;
        People(g, Thing.TownPeople, city.market, 30, 28f, seed);
        People(g, Thing.TownPeople, city.quay, 16, 30f, seed + 1);
    }

    static void Country(Ground g, IslandSites plan, int seed)
    {
        var s = plan.sites.Where(x => x.type.kind == SiteKind.Settlement).OrderByDescending(x => x.type.id == "village" ? 3 : x.type.id == "farmstead" ? 2 : 1).FirstOrDefault();
        if (s == null) return;
        int homes = s.type.tier == SiteTier.Great ? 14 : s.type.id == "village" ? 8 : s.type.id == "farmstead" ? 3 : 1;
        for (int k = 0; k < homes; k++)
        {
            float a = 6.283f * (k + 0.4f * Seeded.Unit(seed + k, 3)) / homes, r = homes == 1 ? 6f : 11f + 7f * Seeded.Unit(seed + k, 4);
            var at = s.at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
            g.Add(Thing.CountryHome, at, g.At(at), 4.6f, 3.2f);
        }
        g.spot = s.at;
        People(g, Thing.CountryPeople, s.at, homes == 1 ? 1 : homes == 3 ? 4 : 10, homes == 1 ? 4f : 16f, seed);
    }

    static void People(Ground g, Thing who, Vector2 round, int count, float within, int seed)
    {
        for (int k = 0; k < count; k++)
        {
            float a = Seeded.Unit(seed * 17 + k, 11) * 6.283f, r = 2.5f + within * Seeded.Unit(seed * 17 + k, 12);
            var at = round + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * r;
            if (g.At(at) > 0.3f) g.Add(who, at, g.At(at), 1.7f, 0.28f);
        }
    }
}
