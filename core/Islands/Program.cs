// The island tool (D26): `census` counts the islands the world holds today and could hold, `sheet` draws generated islands seen from above into a PNG, `world` draws the island maker's whole world map, `winds` and `currents` the W14 and W15 studies' passages.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static int Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "census";
        IslandHomesHanded.Fill();
        if (PlaceToolAttribute.Find(what) is { } tool) return tool(args);
        if (what == "evening-door") return EveningDoorTool.Run(args);
        if (what == "planexport") return PlanExport.Run(args);
        if (what == "buildings") return BuildingSheet.Run(args);
        if (what == "walked") return TownWalkTool.Run(args);
        if (what == "route") return TownRoute.Run(args);
        if (what == "kind") return KindPicture.Run(args);
        if (what == "rooms") return RoomsTool.Run(args);
        if (what == "furniture") return FurnitureAudit.Run(args);
        if (what == "shore") return ShoreTool.Run(args);
        if (what == "water") return WaterTool.Run(args);
        if (what == "bays") return BaysTool.Run(args);
        if (what == "yards") return YardTool.Run(args);
        if (what == "furnishing") return FurnishingTool.Run(args);
        if (what == "plots") return PlotsTool.Run(args);
        if (what == "above") return AboveTool.Run(args);
        if (what == "plank-sites") return PlankSitesTool.Run(args);
        if (what == "plank-rock") return PlankSitesTool.Rock(args);
        if (what == "plank-places") return PlankPlacesTool.Run(args);
        if (what == "rows") return RowsTool.Run(args);
        if (what == "mainstreet") return MainStreetTool.Run(args);
        if (what == "sights") return SightsTool.Run(args);
        if (what == "quarters") return QuartersTool.Run(args);
        if (what == "meets") return MeetsTool.Run(args);
        if (what == "level") return LevelTool.Run(args);
        if (what == "edges") return EdgesTool.Run(args);
        if (what == "open") return OpenSpaceTool.Run(args);
        if (what == "walls") return WallTool.Run(args);
        if (what == "litter") return LitterTool.Run(args);
        if (what == "stops") return StopsTool.Run(args);
        if (what == "crowd") return CrowdTool.Run(args);
        if (what == "evening") return EveningTool.Run(args);
        if (what == "doors") return DoorsTool.Run(args);
        if (what == "households") return HouseholdsTool.Run(args);
        if (what == "crews") return CrewsTool.Run(args);
        if (what == "inns") return InnsTool.Run(args);
        if (what == "villages") return VillagesTool.Run(args);
        if (what == "passage") return PassageTool.Run(args);
        if (what == "lanes") return LanesTool.Run(args);
        if (what == "nearer") return NearerTool.Run(args);
        if (what == "hinterland") return HinterlandTool.Run(args);
        if (what == "neck") return HinterlandTool.Neck(args);
        if (what == "valley") return ValleyTool.Run(args);
        if (what == "valley-places") return ValleyPlacesTool.Run(args);
        if (what == "testground") return TestGroundTool.Run(args);
        if (what == "earthwork") return EarthworkTool.Run(args);
        if (what == "parts") return PartsTool.Run(args);
        if (what == "ground-tundra") return TundraGroundTool.Run(args);
        if (what == "ground-mountain") return MountainGroundTool.Run(args);
        if (what == "village-mountain") return MountainVillageTool.Run(args);
        if (what == "ground-coastal") return CoastalGroundTool.Run(args);
        if (what == "ground-fjord") return FjordGroundTool.Run(args);
        if (what == "village-fjord") return FjordVillageTool.Run(args);
        if (what == "near-isle") return NearIsleTool.Run(args);
        if (what == "near-isle-place") return NearIslePlaceTool.Run(args);
        if (what == "fjord-island") return FjordIslandTool.Run(args);
        if (what == "forest-cliffs") return ForestCliffsTool.Run(args);
        if (what == "forest-rock") return ForestRockTool.Run(args);
        if (what == "cave") return CaveTool.Run(args);
        if (what == "village-folk") return VillageFolkTool.Run(args);
        if (what == "cap-town-keep") return CapTownTool.Keep(args);
        if (what == "village-coastal") return CoastalVillageTool.Run(args);
        if (what == "village-field") return FieldVillageTool.Run(args);
        if (what == "village-forest") return ForestVillageTool.Run(args);
        if (what == "village-tundra") return TundraVillageTool.Run(args);
        if (what == "village-views") return VillageViewsTool.Run(args);
        if (what == "things-kit") return ThingsKitTool.Run(args);
        if (what == "things-interior") return ThingsInteriorTool.Run(args);
        if (what == "things-yard") return ThingsYardTool.Run(args);
        if (what == "home-village-map") return HomeVillageMapTool.Run(args);
        if (what == "people" && args.Length > 1 && args[1] == "home") return HomePeopleTool.Run(args.Length > 2 ? int.Parse(args[2]) : 1, args.Length > 3 ? args[3] : "docs/design/studies/home-people");
        if (what == "spoken-book") return SpokenBookTool.Run(args.Length > 1 ? args[1] : "docs/design/studies/their-own-words");
        if (what == "home-board") return HomeBoardTool.Run(args);
        if (what == "voyage") return VoyageTool.Run(args);
        if (what == "first-hour") return FirstHourTool.Run(args);
        if (what == "village-ways") return VillageWaysTool.Run(args);
        if (what == "village-laid") return VillageLaidTool.Run(args);
        if (what == "new-home") return NewHomeTool.Run(args);
        if (what == "new-village") return NewVillageTool.Run(args);
        if (what == "home-ruin") return HomeRuinTool.Run(args);
        if (what == "flora") return FloraTool.Run(args);
        if (what == "sizes") return SizesTool.Run(args);
        if (what == "home-island") return HomeIslandTool.Run(args);
        if (what == "sleepers") return SleepersTool.Run(args);
        if (what == "great-wave") return GreatWaveTool.Run(args);
        if (what == "current") return CurrentTool.Run(args);
        if (what == "hands") return HandsTool.Run(args);
        if (what == "home-places") return HomePlacesTool.Run(args);
        if (what == "legend") return LegendTool.Run(args);
        if (what == "citytable")
        {
            var chosen = args.Length > 1 ? args.Skip(1).ToArray() : new[] { "1:1", "1:2", "1:3", "1:4", "1:5", "6:chalk", "9:grid", "13:bone", "5:stilt", "4:caps" };
            CityTool.Table(chosen.Select(x => int.Parse(x.Split(':')[0])).ToArray(), chosen.Select(x => x.Split(':')[1]).ToArray());
            return 0;
        }
        if (what == "streets")
        {
            var chosen = args.Length > 1 ? args.Skip(1).ToArray() : CityTool.Studied.Select(x => $"{x.seed}:{x.which}").ToArray();
            CityTool.Streets(chosen.Select(x => int.Parse(x.Split(':')[0])).ToArray(), chosen.Select(x => x.Split(':')[1]).ToArray());
            return 0;
        }
        if (what == "workplaces")
        {
            var chosen = args.Length > 1 ? args.Skip(1).ToArray() : CityTool.Studied.Select(x => $"{x.seed}:{x.which}").ToArray();
            WorkTool.Run(chosen.Select(x => int.Parse(x.Split(':')[0])).ToArray(), chosen.Select(x => x.Split(':')[1]).ToArray());
            return 0;
        }
        int seed = args.Length > 1 ? int.Parse(args[1]) : 1;
        switch (what)
        {
            case "census":
                Census(seed);
                return 0;
            case "sheet":
                Sheet(seed, args.Length > 2 ? args[2] : "islands.png", args.Length > 3 ? int.Parse(args[3]) : 20, args.Length > 4 && args[4] == "world");
                return 0;
            case "asks":
                Asks(seed, args.Length > 2 ? int.Parse(args[2]) : 3);
                return 0;
            case "pace":
                AskPaceTable.Print(seed);
                return 0;
            case "faults":
                Faults(seed);
                return 0;
            case "cities":
                Cities(seed, args.Length > 2 ? args[2] : "cities.png");
                return 0;
            case "dials":
                Horizon.Dials(seed);
                return 0;
            case "horizon":
                Horizon.Report(seed);
                return 0;
            case "chart":
                return ChartTool.Main(seed, args.Length > 2 ? args[2] : "all", args.Length > 3 ? args[3] : "unity/Builds/pictures/chart", !(args.Length > 4 && args[4] == "squares"));
            case "atlas":
                Atlas.Write(seed, args.Length > 2 ? args[2] : "tools/atlas/out", !(args.Length > 3 && args[3] == "squares"));
                return 0;
            case "lineup":
                Lineup(seed, args.Length > 2 ? args[2] : "lineup.png");
                return 0;
            case "biome":
                Tiles(args.Length > 3 ? args[3] : "biome.png", Enumerable.Range(0, 10).Select(k =>
                {
                    return IslandsKeptInTheCore.Of(IslandRecipe.Of(Biomes.Find(args[2]), seed * 7 + k * 131, k < 2 ? IslandScale.Small : k < 6 ? IslandScale.Medium : k < 9 ? IslandScale.Large : IslandScale.Huge), SiteGrant.Own);
                }).ToList());
                return 0;
            case "gorge":
                GorgePictures(seed, args.Length > 2 ? args[2] : "gorge.png");
                return 0;
            case "views":
                if (args.Length > 2 && args[2] == "counts") ViewsTool.Counts(seed, args.Length > 3 ? int.Parse(args[3]) : 88);
                else ViewsTool.Pictures(seed, args.Length > 2 ? args[2] : "views.png");
                return 0;
            case "spectacle":
                ViewsTool.Spectacles(seed, args.Length > 2 ? args[2] : "spectacles");
                return 0;
            case "ground":
                GroundTool.Run(seed, args.Length > 2 ? args[2] : "error", args.Length > 3 ? int.Parse(args[3]) : 1);
                return 0;
            case "loop":
                LoopExport.Write(seed, args.Length > 2 ? args[2] : "tools/loop/out");
                return 0;
            case "nature":
                NatureExport.Write(args.Length > 2 ? args[2] : "tools/nature/out");
                return 0;
            case "closeup":
                Closeup(seed, args.Length > 2 ? args[2] : "closeup.png");
                return 0;
            case "mouth":
                Mouth(seed, args.Length > 2 ? args[2] : "mouth.png");
                return 0;
            case "themes":
                CityTool.Themes(seed, args.Length > 2 ? int.Parse(args[2]) : seed);
                return 0;
            case "regions":
                CityTool.Regions(seed);
                return 0;
            case "city":
                CityTool.City(seed, args.Length > 2 ? args[2] : "1");
                return 0;
            case "talk":
                TalkTool.Run(seed, args.Length > 2 ? args[2] : "docs/design/studies/talk-D50");
                return 0;
            case "people":
                PeopleTool.Run(seed, args.Length > 2 ? args[2] : "docs/design/studies/people-K31", args.Length > 3 ? args[3] : "chalk");
                return 0;
            case "towns":
                CityTool.Towns(seed, args.Length > 2 ? args[2] : "chalk");
                return 0;
            case "winds":
            case "currents":
                return WindsTool.Run(args);
            case "world":
                WorldMap(seed, args.Length > 2 ? args[2] : "world.png");
                return 0;
        }
        Console.WriteLine("islands census|sheet|world|cities|regions|city|citytable|streets|workplaces|towns|themes|talk|people|crowd|evening|doors|mouth|asks|faults [seed] [out.png] [count] [world]");
        return 1;
    }

    static void Census(int seed)
    {
        Console.WriteLine($"# The world today (seed {seed}): {World.SquaresAround} x {World.SquaresNorthSouth} squares of {IslandPlan.Square / 1000f:0} km, {World.Around / 1000f:0} x {World.NorthSouth / 1000f:0} km");
        var kinds = new Dictionary<IslandKind, int>();
        var all = new List<IslandPlan>();
        double land = 0;
        for (int j = -10; j < 10; j++)
            for (int i = -20; i < 20; i++)
            {
                var p = IslandPlan.For(seed, i, j);
                if (p == null) continue;
                all.Add(p);
                kinds[p.kind] = kinds.TryGetValue(p.kind, out var n) ? n + 1 : 1;
                land += Math.PI * p.radius * p.radius * p.stretch;
            }
        all.Add(IslandPlan.Wreck(seed));
        all.Add(IslandPlan.Forest(seed));
        Console.WriteLine($"islands: {all.Count} ({string.Join(", ", kinds.Select(k => $"{k.Key} {k.Value}"))}, plus the wreck cay and the forest island)");
        Console.WriteLine($"land: about {land / 1e6:0.0} km2 of {World.Around * World.NorthSouth / 1e6:0} km2 of sea ({land / (World.Around * World.NorthSouth) * 100:0.000}%)");
        var gaps = all.Select(a => all.Where(b => b != a).Min(b => World.Distance(a.centre, b.centre))).OrderBy(d => d).ToList();
        Console.WriteLine($"nearest neighbour: least {gaps[0] / 1000f:0.0} km, median {gaps[gaps.Count / 2] / 1000f:0.0} km, most {gaps[^1] / 1000f:0.0} km");
        Console.WriteLine();
        Console.WriteLine("# How far an island's top is seen (over the curve; haze aside)");
        Console.WriteLine("| world radius | from the deck (2.5 m) to a 20 m palm top | to a 60 m hill | to a 150 m peak | from a 60 m hilltop to a 60 m hill |");
        Console.WriteLine("|---|---|---|---|---|");
        foreach (float km in new[] { 600f, 2000f, 6371f })
        {
            var s = new SphereWorld(km * 1000f);
            string F(float eye, float top) => $"{(s.Horizon(eye) + s.Horizon(top)) / 1000f:0.0} km";
            Console.WriteLine($"| {km:0} km | {F(2.5f, 20f)} | {F(2.5f, 60f)} | {F(2.5f, 150f)} | {F(60f, 60f)} |");
        }
        Console.WriteLine();
        Console.WriteLine("# How many islands other layouts would hold (the same 240 x 120 km)");
        Console.WriteLine("| layout | squares | islands | typical gap | raft (4 kn) | ship (8 kn) |");
        Console.WriteLine("|---|---|---|---|---|---|");
        foreach (var (name, sq, share) in new[] { ("today: 6 km, 62% hold one", 6f, 0.62f), ("5 km, 62%", 5f, 0.62f), ("4 km, 62%", 4f, 0.62f), ("3 km, 50%", 3f, 0.5f), ("8 km, 75%", 8f, 0.75f), ("12 km archipelagos of 5", 12f, 0.7f * 5f) })
        {
            int squares = (int)(240f / sq) * (int)(120f / sq);
            float gap = sq / Mathf.Sqrt(Mathf.Min(share, 1f)) * (share > 1f ? 0.45f : 1f);
            Console.WriteLine($"| {name} | {squares} | {squares * share:0} | {gap:0.0} km | {Hours(gap, 2.06f)} | {Hours(gap, 4.1f)} |");
        }
        Console.WriteLine($"| sailing round the world, east to west | | | {World.Around / 1000f:0} km | {Hours(World.Around / 1000f, 2.06f)} | {Hours(World.Around / 1000f, 4.1f)} |");
        Console.WriteLine();
        Console.WriteLine("# The island maker over today's squares");
        var biomes = new Dictionary<string, int>();
        var forms = new Dictionary<Landform, int>();
        int tried = 0, forced = 0, beaches = 0, landings = 0, islands = 0, points = 0, minors = 0, majors = 0, faulty = 0;
        var profiles = new Dictionary<IslandProfile, int>();
        var sizes = new Dictionary<SiteSize, int>();
        var greats = new Dictionary<string, int>();
        var ws = Sites(seed);
        var greatAt = new List<Vector2Int>();
        int berths = 0, anchors = 0, smallOnly = 0;
        var rows = new List<float>();
        var scales = new Dictionary<IslandScale, int>();
        var lands = new List<float>();
        for (int j = -10; j < 10; j++)
            for (int i = -20; i < 20; i++)
            {
                if (IslandPlan.For(seed, i, j) == null || (i == 0 && j == 0)) continue;
                var shape = IslandMaker.Fitted(IslandRecipe.Roll(seed, i, j), out int tries);
                islands++;
                tried += tries;
                if (tries > IslandMaker.Tries) forced++;
                biomes[shape.recipe.biome.name] = biomes.TryGetValue(shape.recipe.biome.name, out var b) ? b + 1 : 1;
                scales[shape.recipe.scale] = scales.TryGetValue(shape.recipe.scale, out var scc) ? scc + 1 : 1;
                lands.Add(shape.recipe.EstimatedLand);
                forms[shape.recipe.form] = forms.TryGetValue(shape.recipe.form, out var f) ? f + 1 : 1;
                beaches += shape.recipe.beaches;
                landings += IslandCheck.Landings(shape).Count;
                var plan = IslandMaker.Settle(shape, ws.GrantOf(i, j));
                if (plan.Count(SiteTier.Great) > 0) greatAt.Add(new Vector2Int(i, j));
                var anchorage = ShipAccess.Best(shape);
                if (anchorage != null && (anchorage.quay || anchorage.close)) berths++;
                else if (anchorage != null && anchorage.row <= ShipAccess.LongestRow) anchors++;
                else smallOnly++;
                if (anchorage != null) rows.Add(anchorage.row);
                profiles[plan.profile] = profiles.TryGetValue(plan.profile, out var pc) ? pc + 1 : 1;
                sizes[plan.size] = sizes.TryGetValue(plan.size, out var sc) ? sc + 1 : 1;
                points += plan.Points;
                minors += plan.Count(SiteTier.Minor);
                majors += plan.Count(SiteTier.Major);
                if (plan.Count(SiteTier.Great) > 0) greats[plan.draw.type.name] = greats.TryGetValue(plan.draw.type.name, out var gc) ? gc + 1 : 1;
                faulty += SiteRules.Faults(plan).Count > 0 ? 1 : 0;
            }
        Console.WriteLine($"{islands} islands shaped and checked; {tried / (float)islands:0.00} shapings each, {forced} given beaches by force; {beaches / (float)islands:0.0} beaches and {landings / (float)islands:0.0} landings an island");
        Console.WriteLine("biomes: " + string.Join(", ", biomes.OrderByDescending(k => k.Value).Select(k => $"{k.Key} {k.Value}")));
        Console.WriteLine("scales: " + string.Join(", ", scales.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value}")) + $"; land from {lands.Min() / 1e4f:0.##} ha to {lands.Max() / 1e4f:0} ha, median {lands.OrderBy(x => x).ElementAt(lands.Count / 2) / 1e4f:0.#} ha");
        Console.WriteLine("landforms: " + string.Join(", ", forms.OrderByDescending(k => k.Value).Select(k => $"{k.Key} {k.Value}")));
        Console.WriteLine();
        Console.WriteLine("# Sites (D28)");
        Console.WriteLine("sizes: " + string.Join(", ", sizes.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value}")) + $" (land under {SiteRules.TinyLand / 1e4f:0.#} ha tiny, {SiteRules.SmallLand / 1e4f:0.#} small, {SiteRules.MediumLand / 1e4f:0.#} medium)");
        Console.WriteLine("profiles: " + string.Join(", ", profiles.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value}")));
        Console.WriteLine($"an island: {points / (float)islands:0.0} points, {minors / (float)islands:0.0} minor and {majors / (float)islands:0.0} major sites; islands breaking a site rule: {faulty}");
        Console.WriteLine("great sites: " + string.Join(", ", greats.OrderByDescending(k => k.Value).Select(k => $"{k.Key} {k.Value}")));
        Console.WriteLine($"the ship (draws {ShipAccess.Draft} m, swings {ShipAccess.Swing * 2f:0} m): a quay or a deep landing at {berths} islands, an anchorage within {ShipAccess.LongestRow:0} m of a landing at {anchors}, small boats only at {smallOnly} of {islands}; rows to the beach median {(rows.Count > 0 ? rows.OrderBy(x => x).ElementAt(rows.Count / 2) : 0):0} m");
        int touching = 0;
        for (int a = 0; a < greatAt.Count; a++)
            for (int b = a + 1; b < greatAt.Count; b++)
                if (WorldSites.Apart(greatAt[a], greatAt[b]) <= WorldSites.GreatClear) touching++;
        var nearest = greatAt.Select(a => greatAt.Where(b => b != a).Min(b => World.Distance(WorldSites.Middle(a), WorldSites.Middle(b))) / 1000f).OrderBy(x => x).ToList();
        Console.WriteLine($"great sites in neighbouring squares: {touching}; great site to its nearest great site: least {nearest[0]:0.0} km, median {nearest[nearest.Count / 2]:0.0} km");
        Console.WriteLine();
        Console.WriteLine("# The great cities and their sea lanes (D29)");
        foreach (var c in ws.cities)
        {
            var shape = IslandMaker.For(seed, c.x, c.y);
            Console.WriteLine($"({c.x},{c.y}) {World.Distance(Vector2.zero, WorldSites.Middle(c)) / 1000f:0} km from home: {shape.recipe.biome.name}, {shape.recipe.form}, {shape.recipe.radius:0} m");
        }
        foreach (var c in ws.cities)
        {
            var (shape, _) = IslandsKeptInTheCore.For(seed, c.x, c.y, SiteGrant.City);
            var a = ShipAccess.Best(shape);
            Console.WriteLine($"  city ({c.x},{c.y}): {(a == null ? "no anchorage" : a.quay ? $"a quay, {a.depth:0.0} m" : a.close ? $"a deep landing, no quay, {a.depth:0.0} m" : $"anchors {a.row:0} m off, {a.depth:0.0} m")}");
        }
        foreach (var l in ws.lanes) Console.WriteLine($"lane ({l.from.x},{l.from.y}) to ({l.to.x},{l.to.y}): {l.km:0} km, {l.traders} trader{(l.traders == 1 ? "" : "s")}, one leaves each end every {SeaLane.LeavesEvery / GameDay.Seconds:0} game days, a round trip {l.Round / GameDay.Seconds:0} game days");
    }

    static WorldSites Sites(int seed)
    {
        var ws = WorldSites.Make(seed, (i, j) => IslandPlan.For(seed, i, j) != null);
        ws.LayWays(IslandWorld.Current.HandMade(seed));
        return ws;
    }

    static void Cities(int seed, string path)
    {
        var ws = Sites(seed);
        var shapes = new List<(IslandShape, IslandSites)>();
        foreach (var c in ws.cities)
        {
            shapes.Add(IslandsKeptInTheCore.For(seed, c.x, c.y, SiteGrant.City));
        }
        Tiles(path, shapes);
    }

    static void Tiles(string path, List<(IslandShape shape, IslandSites plan)> islands)
    {
        const int Tile = 240, Cols = 5;
        int rows = (islands.Count + Cols - 1) / Cols;
        var pic = new Picture(Tile * Cols, Tile * rows);
        for (int k = 0; k < islands.Count; k++)
        {
            var (shape, plan) = islands[k];
            Draw(pic, shape, plan, (k % Cols) * Tile, (k / Cols) * Tile, Tile);
            pic.Number((k % Cols) * Tile + 6, (k / Cols) * Tile + 6, k + 1, 3);
            var landings = IslandCheck.Landings(shape);
            Console.WriteLine($"{k + 1,2}. {shape.recipe.Line()}; {landings.Count} landing{(landings.Count == 1 ? "" : "s")}");
            Console.WriteLine($"    {plan.size} {plan.profile}, {plan.Points} points; draw: {plan.Why}{(shape.works.Count > 0 ? "; earthworks: " + string.Join(", ", shape.works.Select(w => w.kind)) : "")}{(shape.ways.Count > 0 ? $"; {shape.ways.Count} ways, {shape.ways.Sum(w => w.Length) / 1000f:0.0} km" : "")}{(shape.fields.Count > 0 ? $"; {shape.fields.Count} field patch{(shape.fields.Count == 1 ? "" : "es")}" : "")}");
            foreach (var site in plan.sites.OrderByDescending(x => x.type.tier)) Console.WriteLine($"      {site.Line()}{(site.mouths.Count > 0 ? $"; {site.mouths.Count} cave mouth{(site.mouths.Count == 1 ? "" : "s")}" : "")}");
            var faults = SiteRules.Faults(plan);
            if (faults.Count > 0) Console.WriteLine("    FAULTS: " + string.Join("; ", faults));
        }
        pic.Save(path);
        Console.WriteLine($"wrote {path}");
    }

    static void Lineup(int seed, string path)
    {
        const float Mpp = 8f;
        const int Width = 1400;
        var shapes = new List<IslandShape>();
        foreach (var scale in new[] { IslandScale.Islet, IslandScale.Small, IslandScale.Medium, IslandScale.Large, IslandScale.Huge })
            for (int k = 0; k < 3; k++)
            {
                var b = Biomes.All[(k * 7 + (int)scale * 3) % Biomes.All.Length];
                shapes.Add(IslandMaker.Fitted(IslandRecipe.Of(b, seed * 17 + k * 101 + (int)scale * 997, scale), out _));
            }
        var cells = shapes.Select(x => Mathf.CeilToInt(x.recipe.radius * x.recipe.stretch * 2.4f / Mpp) + 12).ToList();
        int x0 = 0, y0 = 0, rowH = 0;
        var at = new List<(int x, int y)>();
        foreach (var c in cells)
        {
            if (x0 + c > Width)
            {
                x0 = 0;
                y0 += rowH;
                rowH = 0;
            }
            at.Add((x0, y0));
            x0 += c;
            rowH = Mathf.Max(rowH, c);
        }
        var pic = new Picture(Width, y0 + rowH);
        for (int y = 0; y < pic.height; y++)
            for (int x = 0; x < pic.width; x++) pic.Set(x, y, Biomes.DeepWater.colour.r, Biomes.DeepWater.colour.g, Biomes.DeepWater.colour.b);
        for (int n = 0; n < shapes.Count; n++)
        {
            var shape = shapes[n];
            int size = cells[n];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    var p = new Vector2((x - size / 2) * Mpp, (size / 2 - y) * Mpp);
                    float h = shape.Height(p);
                    if (h <= 0f) continue;
                    var c = shape.recipe.biome.Look(shape.GroundAt(p, Mpp)).colour;
                    float light = Mathf.Clamp(1f + (shape.Height(p + new Vector2(-Mpp, Mpp)) - h) / Mpp * 0.5f, 0.6f, 1.3f);
                    pic.Set(at[n].x + x, at[n].y + y, c.r * light, c.g * light, c.b * light);
                }
            Console.WriteLine($"{n + 1,2}. {shape.recipe.Line()}; about {shape.recipe.EstimatedLand / 1e4f:0.##} ha");
        }
        int bar = Mathf.RoundToInt(500f / Mpp);
        for (int x = 0; x < bar; x++)
            for (int t = 0; t < 3; t++) pic.Set(10 + x, pic.height - 12 + t, 1f, 1f, 1f);
        pic.Save(path);
        Console.WriteLine($"wrote {path}: every island at one scale, {Mpp:0} m a pixel; the white bar is 500 m");
    }

    static void GorgePictures(int seed, string path)
    {
        var shapes = new List<IslandShape>();
        for (int k = 0; k < 80 && shapes.Count < 3; k++)
        {
            var shape = IslandMaker.Fitted(IslandRecipe.Of(Biomes.Find("jungle"), seed * 300 + k * 17, k % 3 == 0 ? IslandScale.Huge : IslandScale.Large), out _);
            var plan = SitePlanner.Plan(shape, SiteGrant.Own);
            if (!plan.sites.Any(x => x.type.work == SiteWork.Gorge)) continue;
            IslandMaker.Shape(shape, plan);
            if (shape.gorge != null) shapes.Add(shape);
        }
        const int Size = 420;
        var pic = new Picture(Size * 2, Size * shapes.Count);
        for (int n = 0; n < shapes.Count; n++)
        {
            var shape = shapes[n];
            var g = shape.gorge;
            var eye = Gorge.Eye(g);
            var lip = Gorge.Lip(g);
            var mid = (new Vector2(eye.x, eye.z) + new Vector2(lip.x, lip.z)) * 0.5f;
            float span = Mathf.Max(260f, (new Vector2(eye.x, eye.z) - g.rimWalkFrom).magnitude * 2.4f);
            float mpp = span / Size;
            Close(pic, shape, mid, mpp, 0, n * Size, Size);
            (int, int) Px(Vector2 p) => ((int)((p.x - mid.x) / mpp) + Size / 2, n * Size + Size / 2 - (int)((p.y - mid.y) / mpp));
            foreach (var w in shape.ways)
            {
                bool bridge = w.kind == WayKind.Bridge;
                for (int k = 1; k < w.points.Count; k++)
                {
                    var (ax, ay) = Px(new Vector2(w.points[k - 1].x, w.points[k - 1].z));
                    var (bx, by) = Px(new Vector2(w.points[k].x, w.points[k].z));
                    for (int t = 0; t <= 8; t++)
                    {
                        int qx = ax + (bx - ax) * t / 8, qy = ay + (by - ay) * t / 8;
                        if (qx < 3 || qx >= Size - 3 || qy < n * Size + 3 || qy >= (n + 1) * Size - 3) continue;
                        pic.Dot(qx, qy, bridge ? 2 : 1, bridge ? 0.45f : 0.95f, bridge ? 0.28f : 0.85f, bridge ? 0.12f : 0.55f);
                    }
                }
            }
            var (fx, fy) = Px(new Vector2(lip.x, lip.z));
            pic.Dot(fx, fy, 4, 1f, 1f, 1f);
            var (ex, ey) = Px(new Vector2(eye.x, eye.z));
            pic.Dot(ex, ey, 3, 1f, 0.82f, 0.1f);
            var (sx, sy) = Px(g.rimWalkFrom);
            pic.Dot(sx, sy, 3, 1f, 0.5f, 0.05f);
            Profile(pic, shape, g, Size, n * Size, Size);
            pic.Number(6, n * Size + 6, n + 1, 3);
            Console.WriteLine($"{n + 1}. {shape.recipe.Line()}: falls {g.fallDrop:0} m; from the bridge's middle the lip is {lip.y - eye.y:0} m above your eye and the pool {eye.y - Gorge.Pool(g).y:0} m below; bridge {(g.bridgeA - g.bridgeB).magnitude:0} m; the rim walk {Gorge.WalkLength:0} m; plan {span:0} m across");
        }
        pic.Save(path);
        Console.WriteLine($"wrote {path}: left, from above (trail cream, bridge brown, falls white, your eye on the bridge gold, where the trail reaches the rim orange); right, the gorge cut along the river (ground grey, bed and water blue, the bridge brown, the two lines of sight gold)");
    }

    static void Profile(Picture pic, IslandShape shape, GorgePlan g, int ox, int oy, int size)
    {
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++) pic.Set(ox + x, oy + y, 0.93f, 0.95f, 0.97f);
        var r = g.river;
        int from = Mathf.Max(0, g.falls - 4), to = Mathf.Min(r.Count - 1, g.bridge + 6);
        var dist = new List<float> { 0f };
        for (int k = from + 1; k <= to; k++) dist.Add(dist[dist.Count - 1] + (r[k].at - r[k - 1].at).magnitude);
        float lo = float.MaxValue, hi = float.MinValue;
        for (int k = from; k <= to; k++)
        {
            lo = Mathf.Min(lo, r[k].bed);
            hi = Mathf.Max(hi, r[k].ground);
        }
        lo -= 5f;
        hi += 10f;
        float scale = Mathf.Min((size - 40) / dist[dist.Count - 1], (size - 40) / (hi - lo));
        (int, int) P(float d, float h) => (ox + 20 + (int)(d * scale), oy + size - 20 - (int)((h - lo) * scale));
        for (int k = from; k < to; k++)
        {
            float d0 = dist[k - from], d1 = dist[k - from + 1];
            for (int t = 0; t <= 20; t++)
            {
                float d = Mathf.Lerp(d0, d1, t / 20f);
                float ground = Mathf.Lerp(r[k].ground, r[k + 1].ground, t / 20f);
                float bed = k == g.falls ? (t < 10 ? r[k].bed : r[k + 1].bed) : Mathf.Lerp(r[k].bed, r[k + 1].bed, t / 20f);
                var (gx, gy) = P(d, ground);
                var (bx, by) = P(d, bed);
                for (int y = gy; y <= oy + size - 20; y++) pic.Set(gx, y, 0.55f, 0.53f, 0.50f);
                for (int y = by; y <= oy + size - 20; y++) pic.Set(bx, y, 0.35f, 0.33f, 0.31f);
                for (int y = by - 2; y < by; y++) pic.Set(bx, y, 0.24f, 0.46f, 0.6f);
            }
        }
        var (lx, ly) = P(dist[g.falls - from] + (dist[g.falls - from + 1] - dist[g.falls - from]) * 0.5f, r[g.falls].bed);
        var (px2, py2) = P(dist[g.falls - from] + (dist[g.falls - from + 1] - dist[g.falls - from]) * 0.5f, r[g.falls + 1].bed);
        for (int y = ly; y <= py2; y++)
            for (int w = -2; w <= 2; w++) pic.Set(lx + w, y, 1f, 1f, 1f);
        float bd = dist[g.bridge - from];
        var (dx, dy) = P(bd, g.deck);
        for (int w = -12; w <= 12; w++)
            for (int t = 0; t < 3; t++) pic.Set(dx + w, dy + t, 0.45f, 0.28f, 0.12f);
        var (eyeX, eyeY) = P(bd, g.deck + 1.6f);
        foreach (var (tx, ty) in new[] { (lx, ly), (px2, py2) })
            for (int t = 0; t <= 60; t++)
                if (t % 4 < 2) pic.Dot(eyeX + (tx - eyeX) * t / 60, eyeY + (ty - eyeY) * t / 60, 1, 0.9f, 0.7f, 0.1f);
        pic.Dot(eyeX, eyeY, 3, 1f, 0.82f, 0.1f);
    }

    static void Closeup(int seed, string path)
    {
        var ws = Sites(seed);
        var picks = new List<(IslandShape shape, IslandSites plan, IslandSite site)>();
        foreach (var c in ws.cities.Take(2))
        {
            var (shape, plan) = IslandsKeptInTheCore.For(seed, c.x, c.y, SiteGrant.City);
            picks.Add((shape, plan, plan.draw));
        }
        foreach (var want in new[] { SiteWork.Crag, SiteWork.MarketTown, SiteWork.Farm, SiteWork.Knoll })
        {
            bool found = false;
            for (int k = 0; k < 4000 && !found; k++)
            {
                var b = Biomes.All[k % Biomes.All.Length];
                var shape = IslandMaker.Fitted(IslandRecipe.Of(b, 9000 + k * 37, k % 2 == 0 ? IslandScale.Large : IslandScale.Medium), out _);
                var plan = SitePlanner.Plan(shape, want == SiteWork.Farm ? SiteGrant.None : SiteGrant.Great);
                var site = plan.sites.FirstOrDefault(x => x.type.work == want);
                if (site == null) continue;
                IslandMaker.Shape(shape, plan);
                picks.Add((shape, plan, site));
                found = true;
            }
        }
        const int Size = 400;
        var pic = new Picture(Size * 3, Size * ((picks.Count + 2) / 3));
        for (int n = 0; n < picks.Count; n++)
        {
            var (shape, plan, site) = picks[n];
            float span = Mathf.Max(site.type.work == SiteWork.Farm ? 500f : 360f, site.type.radius * 3.2f);
            Close(pic, shape, site.at, span / Size, (n % 3) * Size, (n / 3) * Size, Size);
            pic.Number((n % 3) * Size + 6, (n / 3) * Size + 6, n + 1, 3);
            Console.WriteLine($"{n + 1}. {site.Line()} on {shape.recipe.Line()}; {shape.ways.Count} ways ({string.Join(", ", shape.ways.GroupBy(w => w.kind).Select(g => $"{g.Count()} {g.Key}"))}), {shape.ways.Sum(w => w.Length) / 1000f:0.00} km, {shape.ways.Sum(w => w.steps)} stepped stretches; {span:0} m across, contours every 2 m");
        }
        pic.Save(path);
        Console.WriteLine($"wrote {path}");
    }

    public static void Close(Picture pic, IslandShape shape, Vector2 centre, float mpp, int ox, int oy, int size)
    {
        var biome = shape.recipe.biome;
        var h = new float[(size + 1) * (size + 1)];
        for (int y = 0; y <= size; y++)
            for (int x = 0; x <= size; x++) h[y * (size + 1) + x] = shape.Height(centre + new Vector2((x - size / 2) * mpp, (size / 2 - y) * mpp));
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var p = centre + new Vector2((x - size / 2) * mpp, (size / 2 - y) * mpp);
                float z = h[y * (size + 1) + x];
                var g = shape.GroundAt(p, Mathf.Max(1f, mpp));
                var c = biome.Look(g).colour;
                if (g == IslandGround.Field && shape.FieldAt(p, out int crop, out bool hedge)) c = hedge ? (biome.hedge ?? Biomes.Hedgerow).colour : biome.Crops[crop % biome.Crops.Length].colour;
                if (g == IslandGround.Deep || g == IslandGround.Shallows) c = Color.Lerp(Biomes.ShallowWater.colour, Biomes.DeepWater.colour, Mathf.Sqrt(Mathf.Clamp01(-z / 14f)));
                else if (g != IslandGround.Lake)
                {
                    float dx = h[y * (size + 1) + x + 1] - z, dz = h[(y + 1) * (size + 1) + x] - z;
                    float light = Mathf.Clamp(1f + (-dx - dz) / mpp * 0.5f, 0.5f, 1.4f);
                    c = new Color(c.r * light, c.g * light, c.b * light, 1f);
                    if (z > 0f && Mathf.Floor(z / 2f) != Mathf.Floor(h[y * (size + 1) + x + 1] / 2f)) c = new Color(c.r * 0.7f, c.g * 0.7f, c.b * 0.7f, 1f);
                }
                pic.Set(ox + x, oy + y, c.r, c.g, c.b);
            }
        for (int k = 0; k < size; k++)
        {
            pic.Set(ox + k, oy, 0f, 0f, 0f);
            pic.Set(ox, oy + k, 0f, 0f, 0f);
        }
        int bar = Mathf.RoundToInt(50f / mpp);
        for (int x = 0; x < bar; x++)
            for (int t = 0; t < 2; t++) pic.Set(ox + 8 + x, oy + size - 10 + t, 1f, 1f, 1f);
    }

    static void Mouth(int seed, string path)
    {
        var ws = Sites(seed);
        IslandShape shape = null;
        IslandSites plan = null;
        foreach (var kv in ws.grants.OrderBy(k => k.Key.x * 1000 + k.Key.y))
        {
            if (kv.Value != SiteGrant.Great) continue;
            var (s, p) = IslandsKeptInTheCore.For(seed, kv.Key.x, kv.Key.y, kv.Value);
            if (p.sites.Exists(x => x.mouths.Count > 0 && x.type.tier == SiteTier.Great))
            {
                shape = s;
                plan = p;
                Console.WriteLine($"({kv.Key.x},{kv.Key.y}): {s.recipe.Line()}");
                break;
            }
        }
        var site = plan.sites.First(x => x.mouths.Count > 0 && x.type.tier == SiteTier.Great);
        var m = site.mouths[0];
        const float Step = 2f;
        var origin = new Vector2(Mathf.Floor(m.at.x / Step) * Step - 24f, Mathf.Floor(m.at.y / Step) * Step - 24f);
        var cut = CaveMouth.Cut(shape.Height, Vector2.zero, Step, m.at, m.into, m.width, 10f);
        const int Px = 20, Cells = 24;
        var pic = new Picture(Cells * Px, Cells * Px);
        int c0 = Mathf.FloorToInt(origin.x / Step), r0 = Mathf.FloorToInt(origin.y / Step);
        for (int j = 0; j < Cells; j++)
            for (int i = 0; i < Cells; i++)
            {
                var cell = new Vector2Int(c0 + i, r0 + j);
                float h = shape.Height(cut.CellMiddle(cell));
                bool hole = cut.cut.Contains(cell);
                float g = Mathf.Clamp01(0.25f + h / 80f);
                for (int y = 1; y < Px; y++)
                    for (int x = 1; x < Px; x++) pic.Set(i * Px + x, (Cells - 1 - j) * Px + y, hole ? 0.05f : g * 0.6f, hole ? 0.05f : g, hole ? 0.08f : g * 0.5f);
            }
        for (int k = 0; k < cut.collarCorners.Count; k++)
        {
            var a = cut.collarCorners[k] - new Vector2Int(c0, r0);
            var b = cut.collarCorners[(k + 1) % cut.collarCorners.Count] - new Vector2Int(c0, r0);
            for (int t = 0; t <= Px; t++)
            {
                float x = Mathf.Lerp(a.x, b.x, t / (float)Px) * Px, y = (Cells - Mathf.Lerp(a.y, b.y, t / (float)Px)) * Px;
                pic.Dot((int)x, (int)y, 1, 1f, 0.82f, 0.1f);
            }
            pic.Dot(a.x * Px, (Cells - a.y) * Px, 3, 1f, 0.3f, 0.1f);
        }
        pic.Save(path);
        Console.WriteLine($"{site.Line()}: mouth {m.width:0} m wide facing {IslandShape.Bearing(-m.into):0} degrees; {cut.cut.Count} cells cut from a {Step:0} m grid, a collar of {cut.collar.Count} grid corners (each a throat vertex {Vector3.Distance(cut.collar[0], cut.throat[0]):0.0} m in); wrote {path}");
    }

    static void Asks(int seed, int days)
    {
        var sea = new MadeSea(seed);
        int home = IslandRecipe.Key(0, 0);
        foreach (var p in sea.Near(home, 3)) sea.sighted.Add(p);
        sea.charted.Add(sea.Near(home, 1)[0]);
        for (int day = 0; day < days; day++)
        {
            Console.WriteLine($"Day {day} at home:");
            foreach (var a in AskBoard.For(seed, home, day, sea))
                Console.WriteLine($"  [{a.archetype}] \"{a.words}\" {string.Join(", then ", a.steps.Select(s => $"{s.kind} {(s.what == AskStep.AnyThing ? "" : s.what + " ")}x{s.need}{(s.where >= 0 ? " at " + sea.Name(s.where) : "")}"))}{(double.IsInfinity(a.DueBy(a.offered)) ? "" : $", within {(a.DueBy(a.offered) - a.offered) / 60:0} min of play")} -> {a.reward}");
        }
    }

    static void Faults(int seed)
    {
        var counts = new Dictionary<string, int>();
        foreach (var b in Biomes.All)
            for (int k = 0; k < 30; k++)
            {
                var r = IslandRecipe.Of(b, seed * 7 + k * 31);
                var shape = new IslandShape(r);
                IslandCheck.Fit(shape, out var faults);
                string key = $"{r.reef}: " + (faults.Count == 0 ? "fit" : string.Join("; ", faults.Select(f => f.Split('(')[0])));
                counts[key] = counts.TryGetValue(key, out var n) ? n + 1 : 1;
            }
        foreach (var kv in counts.OrderBy(k => k.Key)) Console.WriteLine($"{kv.Value,4}  {kv.Key}");
    }

    static string Hours(float km, float metresASecond)
    {
        float h = km * 1000f / metresASecond / 3600f;
        return h < 1f ? $"{h * 60f:0} min" : $"{h:0.0} h";
    }

    static void Sheet(int seed, string path, int count, bool fromWorld)
    {
        var shapes = new List<IslandShape>();
        if (fromWorld)
        {
            var squares = new List<(int i, int j)>();
            for (int j = -10; j < 10; j++)
                for (int i = -20; i < 20; i++)
                    if (!(i == 0 && j == 0) && IslandPlan.For(seed, i, j) != null) squares.Add((i, j));
            var ws = Sites(seed);
            var made = new List<(IslandShape, IslandSites)>();
            foreach (var (i, j) in squares.OrderBy(s => s.i * s.i + s.j * s.j).Take(count))
            {
                made.Add(IslandsKeptInTheCore.For(seed, i, j, ws.GrantOf(i, j)));
            }
            Tiles(path, made);
            return;
        }

        Tiles(path, IslandMaker.Sheet(seed, count).Select(x => IslandsKeptInTheCore.Of(x.recipe, SiteGrant.Own)).ToList());
    }

    static void Draw(Picture pic, IslandShape shape, IslandSites plan, int ox, int oy, int tile)
    {
        var d = new IslandDraft(shape, tile + 1);
        var biome = shape.recipe.biome;
        for (int y = 0; y < tile; y++)
            for (int x = 0; x < tile; x++)
            {
                int j = tile - 1 - y, k = j * d.cells + x;
                var g = d.grounds[k];
                float h = d.heights[k];
                var c = biome.Look(g).colour;
                if (g == IslandGround.Field && shape.FieldAt(d.At(x, j), out int crop, out bool hedge)) c = hedge ? (biome.hedge ?? Biomes.Hedgerow).colour : biome.Crops[crop % biome.Crops.Length].colour;
                if (g == IslandGround.Deep || g == IslandGround.Shallows)
                {
                    float t = Mathf.Clamp01(-h / 14f);
                    c = Color.Lerp(Biomes.ShallowWater.colour, Biomes.DeepWater.colour, Mathf.Sqrt(t));
                }
                else if (g >= IslandGround.Beach && g != IslandGround.Lake)
                {
                    float dx = d.heights[k + 1] - h, dz = d.heights[k + d.cells] - h;
                    float light = Mathf.Clamp(1f + (-dx + dz) / d.step * 0.6f, 0.55f, 1.35f);
                    c = new Color(c.r * light, c.g * light, c.b * light, 1f);
                }
                pic.Set(ox + x, oy + y, c.r, c.g, c.b);
            }
        foreach (var l in IslandCheck.Landings(shape))
        {
            int px = ox + (int)((l.shore.x + d.reach) / d.step), py = oy + tile - 1 - (int)((l.shore.y + d.reach) / d.step);
            pic.Dot(px, py, 3, 0.9f, 0.1f, 0.1f);
        }
        foreach (var site in plan.sites)
        {
            foreach (var m in site.mouths) pic.Dot(ox + (int)((m.at.x + d.reach) / d.step), oy + tile - 1 - (int)((m.at.y + d.reach) / d.step), 2, 0.1f, 0.1f, 0.1f);
            int px = ox + (int)((site.at.x + d.reach) / d.step), py = oy + tile - 1 - (int)((site.at.y + d.reach) / d.step);
            if (site.type.tier == SiteTier.Great) Ring(pic, px, py, Mathf.Max(5, (int)(site.type.radius / d.step)), 1f, 0.82f, 0.1f);
            else if (site.type.tier == SiteTier.Major) Square(pic, px, py, 3, 1f, 0.5f, 0.05f);
            else pic.Dot(px, py, 2, 1f, 1f, 1f);
        }
        int bar = Mathf.RoundToInt(100f / d.step);
        for (int x = 0; x < bar; x++)
            for (int t = 0; t < 2; t++) pic.Set(ox + 8 + x, oy + tile - 10 + t, 1f, 1f, 1f);
        for (int x = 0; x < tile; x++)
        {
            pic.Set(ox + x, oy, 0f, 0f, 0f);
            pic.Set(ox, oy + x, 0f, 0f, 0f);
        }
    }

    static void Ring(Picture pic, int cx, int cy, int r, float cr, float cg, float cb)
    {
        for (int a = 0; a < 360; a += 2)
            for (int t = 0; t < 2; t++)
            {
                float rad = a * Mathf.Deg2Rad;
                pic.Set(cx + (int)Mathf.Round(Mathf.Cos(rad) * (r + t)), cy + (int)Mathf.Round(Mathf.Sin(rad) * (r + t)), cr, cg, cb);
            }
        pic.Dot(cx, cy, 2, cr, cg, cb);
    }

    static void Square(Picture pic, int cx, int cy, int r, float cr, float cg, float cb)
    {
        for (int y = -r; y <= r; y++)
            for (int x = -r; x <= r; x++)
                if (System.Math.Abs(x) == r || System.Math.Abs(y) == r) pic.Set(cx + x, cy + y, cr, cg, cb);
    }

    static void WorldMap(int seed, string path)
    {
        const int PerSquare = 12;
        int w = World.SquaresAround * PerSquare, h = World.SquaresNorthSouth * PerSquare;
        var pic = new Picture(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++) pic.Set(x, y, 0.05f, 0.16f, 0.30f);
        var ws = Sites(seed);
        (int x, int y) At(Vector2 p) => ((int)((p.x - World.West) / IslandRecipe.Square * PerSquare), (int)((World.North - p.y) / IslandRecipe.Square * PerSquare));
        foreach (var l in ws.lanes)
        {
            for (int t = 0; t <= 400; t++)
            {
                var (x, y) = At(World.Wrap(l.way.At(l.way.length * t / 400f, out _)));
                pic.Set(x, y, 0.55f, 0.65f, 0.8f);
            }
            for (int n = 0; n < l.traders; n++)
            {
                var (x, y) = At(ws.TraderAt(l, n, 0.0).at);
                pic.Dot(x, y, 1, 1f, 0.3f, 0.3f);
            }
        }
        for (int j = -10; j < 10; j++)
            for (int i = -20; i < 20; i++)
            {
                if (IslandPlan.For(seed, i, j) == null) continue;
                int cx = (i + 20) * PerSquare + PerSquare / 2, cy = (9 - j) * PerSquare + PerSquare / 2;
                Color c = i == 0 && j == 0 ? new Color(1f, 1f, 1f, 1f) : IslandRecipe.Roll(seed, i, j).biome.Look(IslandGround.Low).colour;
                pic.Dot(cx, cy, 2, c.r, c.g, c.b);
                var g = ws.GrantOf(i, j);
                if (g == SiteGrant.City) Ring(pic, cx, cy, 6, 1f, 1f, 1f);
                else if (g == SiteGrant.Great) Ring(pic, cx, cy, 4, 1f, 0.82f, 0.1f);
            }
        pic.Save(path);
        Console.WriteLine($"wrote {path} ({w} x {h}: a dot an island coloured by its biome; gold rings may hold a great site, white rings the five great cities, joined by their sea lanes with the traders red at time 0; north up, home white)");
    }
}
