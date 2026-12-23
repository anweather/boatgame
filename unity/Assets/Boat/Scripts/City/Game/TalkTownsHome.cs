// The starting village made into the talk's town (#1556), beside a great city's (TalkTowns.From): from its plan (HomeVillagePlan, C149) its homes with their doors and the household the plan gives each (Household: who, how old, which job and trade), its places (the fire, the dock, the canoe yard and shed, the loom's shelter, the canoes and net racks of the shore, the smokehouse where the game stands one, two gardens on the gentlest ground landward of the huts, the shrine at the top of the hill path), its worn ways, the dock's deck, the fire's round, the gardens' ways and the hill path as its streets, and what is under foot (TownGround): round and long footprints, the things walked round, the ground kept clear before each door and at each mat laid out, the bench, the mats round the fire between its log seats (left for the players), where the children play, and the dry land from the plan's own ground. It carries its people's own numbers (Habits, Standing): a village is small, so they stand near their work and its ways meet only where they touch.
using System.Collections.Generic;
using UnityEngine;

public static partial class TalkTowns
{
    public const string HomeVoice = "home", TheFire = "fire", TheLoom = "loom", TheShed = "canoe shed", ACanoe = "canoe", ANetRack = "net rack", TheSmokehouse = "smokehouse", TaroGround = "taro ground", BreadfruitTrees = "breadfruit trees";
    public const float WaysMeet = 2f, WayEvery = 1.8f, HillEvery = 4f, RoundAt = 4.5f, MatApart = 0.9f, MatFromLog = 0.8f, MatFromWay = 0.4f, LeastDry = 0.1f, GroundPad = 14f;
    public const float DoorClearDeep = 2.2f, DoorClearWide = 1.2f, SmallThing = 0.25f, GardenPast = 4f, GardenRound = 3f, GardenApart = 45f, GardenLow = 1.5f, HulkLong = 6.4f;
    public static readonly float[] MatRings = { 2.7f, 3.7f, 4.7f, 5.6f };
    public static readonly (float u, float v, float wide, float deep)[] Greens = { (7.5f, 17f, 9f, 9f), (-3.5f, -11.5f, 4f, 4f) };

    public static PeopleSettings Habits() => new()
    {
        spotSpreadMetres = 2f,
        straightWalkMetres = 20f,
        farWalkShare = 1f,
        crewWalkSpareHours = 0f,
        homeSpreadMetres = 1.5f,
        outsideMetres = 5f,
        outsideSpreadMetres = 2f,
        lingerMostHours = 0.5f,
        lingerBenchMetres = 20f,
        childPlayShare = 1f,
        playSquareMetres = 8f,
        homeCrafts =
        {
            [Job.Weaver] = new HomeCraft { word = "plaiting a mat", thing = "mat" },
            [Job.Elder] = new HomeCraft { word = "plaiting leaf", thing = "basket" },
        },
    };

    public static CrowdSettings Standing() => new() { oldAtTheirCraft = true, standSearchMetres = 12f, benchMetres = 12f, keeperMetres = 0.8f };

    public static TalkTown Home(IslandPlan island, int place = 0, string name = "home")
    {
        var plan = HomeVillageLaid.PlanOf(island);
        return Home(plan, HomeVillageLaid.Made ? null : SmokehouseOf(island, plan), place, name);
    }

    public static TalkTown Home(HomeVillagePlan plan, HutPlan.Hut? smokehouse, int place = 0, string name = "home")
    {
        var t = new TalkTown { seed = plan.site.seed, place = place, centre = plan.site.middle, name = name, voice = HomeVoice, cast = PeopleLines.Home, kind = SettlementKind.Village, habits = Habits(), standing = Standing(), waysMeetWithin = WaysMeet };
        Places(t, plan, smokehouse);
        Ways(t, plan);
        Gardens(t, plan);
        foreach (var h in plan.huts)
        {
            if (h.household.People == 0) continue;
            var way = t.NearestStreet(h.DoorOut);
            t.homes.Add(new TalkHome { at = h.at, door = h.Door, front = h.Front, quarter = NameOf(h), street = way.TalkSaid, dwellers = h.household.People, household = Household(h.household, h.kept), craft = CraftOf(plan, h) });
            t.people += h.household.People;
        }
        t.ground = GroundOf(t, plan, smokehouse);
        return t;
    }

    public static string NameOf(HomeHut h) => h.kept ? "the growers' hut" : h.name;

    public static TalkMember[] Household(HomeHousehold h, bool withTheCook)
    {
        var (job, trades, old, oldTrades) = h.trade switch
        {
            HomeTrade.Grower => (Job.Grower, new[] { "taro grower", "breadfruit grower" }, withTheCook ? Job.Cook : Job.Elder, new[] { withTheCook ? "cook" : "coconut grater" }),
            HomeTrade.Fisher when h.old == 0 && h.children == 2 => (Job.Fisher, new[] { "reef fisher" }, Job.Fisher, new[] { "net-mender" }),
            HomeTrade.Fisher => (Job.Fisher, new[] { "canoe fisher", "net drier" }, Job.Fisher, new[] { "net-mender" }),
            HomeTrade.NetMender => (Job.Fisher, new[] { "net drier" }, Job.Fisher, new[] { "net-mender" }),
            HomeTrade.Weaver => (Job.Weaver, new[] { "weaver" }, Job.Weaver, new[] { "mat plaiter" }),
            HomeTrade.Boatwright => (Job.Boatwright, new[] { "boatwright", "canoe builder" }, Job.Elder, new[] { "leaf plaiter" }),
            _ => (Job.Gatherer, new[] { "gatherer" }, Job.Elder, new[] { "leaf plaiter", "coconut grater" }),
        };
        var all = new List<TalkMember>();
        for (int k = 0; k < h.grown; k++) all.Add(new TalkMember(AgeBand.Grown, job, trades[k % trades.Length]));
        for (int k = 0; k < h.old; k++) all.Add(new TalkMember(AgeBand.Old, old, oldTrades[k % oldTrades.Length]));
        for (int k = 0; k < h.children; k++) all.Add(new TalkMember(AgeBand.Child, Job.Child, "child"));
        return all.ToArray();
    }

    static TalkThing CraftOf(HomeVillagePlan plan, HomeHut h)
    {
        var want = h.household.trade switch
        {
            HomeTrade.NetMender => ThingKind.NetFrame,
            HomeTrade.Weaver or HomeTrade.Elders => ThingKind.SleepingMat,
            _ => ThingKind.Stool,
        };
        var t = plan.things.Find(x => x.hut == h.index && !x.inside && !x.under && x.kind == want);
        if (t == null) return null;
        var side = Vector2.Dot(t.Front, t.at - h.at) >= 0f ? t.Front : -t.Front;
        return new TalkThing { at = t.at, facing = side, what = ThingKinds.Words(t.kind) };
    }

    static void Places(TalkTown t, HomeVillagePlan plan, HutPlan.Hut? smokehouse)
    {
        void Add(TalkSpotKind kind, TalkZone zone, string building, string name, Vector2 at) => t.spots.Add(new TalkSpot { kind = kind, zone = zone, building = building, name = name, at = at });
        var site = plan.site;
        Add(TalkSpotKind.Great, TalkZone.Civic, TheFire, "the fire", site.middle);
        Add(TalkSpotKind.Quay, TalkZone.Waterfront, "dock", "the dock", plan.Piece(HomePieceKind.Landing).at);
        if (plan.Piece(HomePieceKind.CanoeYard) is { name: not null } yard) Add(TalkSpotKind.Yard, TalkZone.Craft, "canoe yard", "the canoe yard", yard.at - site.toSea * (HulkLong * 0.5f + 1f));
        var shed = plan.huts[HomeVillageData.Shed];
        Add(TalkSpotKind.Works, TalkZone.Craft, TheShed, "the canoe shed", shed.at - shed.Front * (shed.deep * 0.5f + 1.5f));
        var shelter = plan.Piece(HomePieceKind.Shelter);
        Add(TalkSpotKind.Works, TalkZone.Craft, TheLoom, "the loom", shelter.at + site.Side * (shelter.half.x * 0.6f));
        foreach (var s in plan.shore)
        {
            if (s.kind == HomeShoreKind.Canoe && s.hut != HomeVillageData.Boatwright) Add(TalkSpotKind.Works, TalkZone.Waterfront, ACanoe, "the canoes", s.at - s.Along * (s.lng * 0.5f + 0.8f));
            if (s.kind == HomeShoreKind.NetRack) Add(TalkSpotKind.Works, TalkZone.Waterfront, ANetRack, "the net rack", s.at + s.Across * (Vector2.Dot(s.Across, plan.site.middle - s.at) > 0f ? 1.2f : -1.2f));
        }
        if (smokehouse is { } hut) Add(TalkSpotKind.Works, TalkZone.Waterfront, TheSmokehouse, "the smokehouse", Flat(hut.middle) + HomeVillageSite.Compass(hut.doorTo) * (hut.r + 1.4f));
        if (site.keptWays.Count > 0 && site.keptWays[0].Length > 0) Add(TalkSpotKind.Sacred, TalkZone.None, "shrine", "the shrine", site.keptWays[0][site.keptWays[0].Length - 1]);
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static void Ways(TalkTown t, HomeVillagePlan plan)
    {
        var site = plan.site;
        foreach (var w in plan.ways)
        {
            string word = w.kind switch
            {
                HomeWayKind.Landing => "the dock path",
                HomeWayKind.Bay or HomeWayKind.Shore => "the shore path",
                HomeWayKind.Yard or HomeWayKind.Shed => "the yard path",
                _ => "the path",
            };
            Street(t, word, w.kind == HomeWayKind.Landing ? 0 : 1, w.wide * 0.5f, w.line, WayEvery);
        }
        var foot = plan.Piece(HomePieceKind.Landing).at;
        Street(t, "the dock", 1, HomeVillageSite.DockWide * 0.5f, new[] { foot, site.DockHead }, WayEvery);
        Street(t, "the dock", 1, HomeVillageSite.HeadLong * 0.5f, new[] { site.DockHead - site.Side * (HomeVillageSite.HeadHalfWide - 1f), site.DockHead, site.DockHead + site.Side * (HomeVillageSite.HeadHalfWide - 1f) }, WayEvery);
        var round = new Vector2[17];
        for (int k = 0; k < round.Length; k++) round[k] = site.middle + HomeVillageSite.Compass(k * 22.5f) * RoundAt;
        Street(t, "the fire", 1, 0.6f, round, WayEvery);
        if (site.keptWays.Count > 0) Street(t, "the hill path", 2, HillPath.Worn, site.keptWays[0], HillEvery);
    }

    static void Street(TalkTown t, string word, int rank, float half, IReadOnlyList<Vector2> line, float every)
    {
        var st = new TalkStreet { word = word, rank = rank, half = half };
        for (int k = 0; k < line.Count; k++)
            if (k == 0 || k == line.Count - 1 || (line[k] - st.points[st.points.Count - 1]).magnitude >= every) st.points.Add(line[k]);
        if (st.points.Count > 0) t.streets.Add(st);
    }

    static void Gardens(TalkTown t, HomeVillagePlan plan)
    {
        var found = new List<Vector2>();
        foreach (var name in new[] { TaroGround, BreadfruitTrees })
            if (Garden(plan, found) is { } at)
            {
                found.Add(at);
                t.spots.Add(new TalkSpot { kind = TalkSpotKind.Field, zone = TalkZone.Garden, building = name, name = "the " + name, at = at });
                var near = t.streets[0].points[0];
                foreach (var st in t.streets)
                    if (st.word != "the hill path")
                        foreach (var p in st.points)
                            if ((p - at).sqrMagnitude < (near - at).sqrMagnitude) near = p;
                Street(t, "the garden path", 1, 0.4f, new[] { near, at }, WayEvery);
            }
    }

    static Vector2? Garden(HomeVillagePlan plan, List<Vector2> found)
    {
        var site = plan.site;
        float reach = 0f, least = float.PositiveInfinity;
        foreach (var h in plan.huts)
            if (h.form != HomeForm.Shed) reach = Mathf.Max(reach, (h.at - site.middle).magnitude + Mathf.Max(h.wide, h.deep) * 0.5f);
        Vector2? best = null;
        for (float turn = -78f; turn <= 78f; turn += 6f)
            for (float r = reach - 12f; r <= reach + GardenPast; r += 2f)
            {
                var at = site.middle + HomeVillageSite.Compass(site.Facing + 180f + turn) * r;
                if (found.Exists(f => Vector2.Angle(f - site.middle, at - site.middle) < GardenApart)) continue;
                if (plan.huts.Exists(h => h.Outside(at) < GardenRound + 1.5f) || plan.ways.Exists(w => w.Distance(at) < GardenRound) || NearTheHillPath(site, at, GardenRound + 1f)) continue;
                float lo = float.PositiveInfinity, hi = float.NegativeInfinity;
                for (int k = 0; k < 8; k++)
                {
                    float g = plan.Ground(at + HomeVillageSite.Compass(k * 45f) * GardenRound);
                    lo = Mathf.Min(lo, g);
                    hi = Mathf.Max(hi, g);
                }
                float cost = hi - lo + r * 0.02f;
                if (lo < GardenLow || cost >= least) continue;
                least = cost;
                best = at;
            }
        return best;
    }

    static bool NearTheHillPath(HomeVillageSite site, Vector2 at, float within)
    {
        foreach (var way in site.keptWays)
            for (int k = 1; k < way.Length; k++)
                if (TalkStreet.Segment(at, way[k - 1], way[k]) < within) return true;
        return false;
    }

    static TalkBox BoxOf(HomePiece p) => new() { at = p.at, front = p.Along, width = p.half.x * 2f, depth = p.half.y * 2f, what = p.name };

    static TownGround GroundOf(TalkTown t, HomeVillagePlan plan, HutPlan.Hut? smokehouse)
    {
        var g = new TownGround();
        var site = plan.site;
        foreach (var h in plan.huts)
        {
            g.buildings.Add(new TalkBox { at = h.at, front = h.Front, width = h.wide, depth = h.deep, round = h.Round, what = NameOf(h) });
            if (h.form != HomeForm.Shed) g.clear.Add(new TalkBox { at = h.Door + h.Front * (DoorClearDeep * 0.5f), front = h.Front, width = DoorClearWide, depth = DoorClearDeep, what = "before a door" });
        }
        if (smokehouse is { } hut)
        {
            var front = HomeVillageSite.Compass(hut.doorTo);
            g.buildings.Add(new TalkBox { at = Flat(hut.middle), front = front, width = hut.r * 2f, depth = hut.r * 2f, round = true, what = TheSmokehouse });
            g.clear.Add(new TalkBox { at = Flat(hut.middle) + front * (hut.r + 0.5f), front = front, width = DoorClearWide, depth = 1f, what = "before a door" });
        }
        foreach (var p in plan.pieces)
            switch (p.kind)
            {
                case HomePieceKind.Fire or HomePieceKind.Seat or HomePieceKind.GamePost or HomePieceKind.RaceStake or HomePieceKind.TorchRack or HomePieceKind.Gong or HomePieceKind.Loom or HomePieceKind.NewMast or HomePieceKind.FlaxRack or HomePieceKind.MouldShelf or HomePieceKind.Bell:
                    g.things.Add(BoxOf(p));
                    break;
                case HomePieceKind.Bench:
                    g.benches.Add(new TalkThing { at = p.at, facing = (site.middle - p.at).normalized, what = p.name });
                    break;
                case HomePieceKind.CanoeYard:
                    g.things.Add(new TalkBox { at = p.at, front = site.toSea, width = 1.2f, depth = HulkLong, what = "the hull in the yard" });
                    break;
            }
        foreach (var s in plan.shore)
            if (s.hut != HomeVillageData.Boatwright) g.things.Add(new TalkBox { at = s.at, front = s.Along, width = s.wide, depth = s.lng, what = s.name });
        foreach (var x in plan.things)
        {
            if (x.inside || x.under) continue;
            var box = new TalkBox { at = x.at, front = x.Front, width = x.half.x * 2f, depth = x.half.y * 2f, what = ThingKinds.Words(x.kind) };
            if (x.kind == ThingKind.SleepingMat) g.clear.Add(box);
            else if (Mathf.Max(x.half.x, x.half.y) >= SmallThing) g.things.Add(box);
        }
        foreach (var (u, v, wide, deep) in Greens) g.greens.Add(new TalkBox { at = site.At(u, v), front = site.toSea, width = wide, depth = deep, what = "where the children play" });
        Mats(g, plan);
        var (lo, hi) = HomeVillageGround.Bounds(plan);
        foreach (var s in t.spots)
            if (s.kind != TalkSpotKind.Sacred)
            {
                lo = Vector2.Min(lo, s.at);
                hi = Vector2.Max(hi, s.at);
            }
        foreach (var end in new[] { site.DockHead - site.Side * HomeVillageSite.HeadHalfWide, site.DockHead + site.Side * HomeVillageSite.HeadHalfWide })
        {
            lo = Vector2.Min(lo, end);
            hi = Vector2.Max(hi, end);
        }
        g.Lattice(lo - Vector2.one * GroundPad, hi + Vector2.one * GroundPad);
        for (int j = 0; j < g.up; j++)
            for (int i = 0; i < g.across; i++) g.dry[j * g.across + i] = plan.Ground(g.Point(i, j)) >= LeastDry;
        StreetsDry(t, g, st => st.word == "the dock");
        return g;
    }

    static void Mats(TownGround g, HomeVillagePlan plan)
    {
        var fire = plan.site.middle;
        var seats = plan.pieces.FindAll(p => p.kind == HomePieceKind.Seat);
        foreach (float r in MatRings)
        {
            int n = Mathf.FloorToInt(2f * Mathf.PI * r / MatApart);
            for (int k = 0; k < n; k++)
            {
                var at = fire + HomeVillageSite.Compass(plan.site.Facing + k * 360f / n) * r;
                if (seats.Exists(s => s.Outside(at) < MatFromLog) || plan.ways.Exists(w => w.Distance(at) < w.wide * 0.5f + MatFromWay)) continue;
                if (g.things.Exists(x => x.Outside(at) < 0.6f) || g.buildings.Exists(x => x.Outside(at) < 1f) || g.clear.Exists(x => x.Holds(at, 0.3f)) || g.benches.Exists(x => (x.at - at).magnitude < 1.6f)) continue;
                g.mats.Add(new TalkThing { at = at, facing = (fire - at).normalized, what = "a mat by the fire" });
            }
        }
    }

    public static HutPlan.Hut? SmokehouseOf(IslandPlan island, HomeVillagePlan plan)
    {
        const float wallThick = 0.07f, mastReach = 0.5f;
        var site = plan.site;
        var huts = new List<HutPlan.Hut>();
        var houses = new List<(Vector2 at, float reach)>();
        foreach (var h in plan.huts)
        {
            if (h.Round) huts.Add(new HutPlan.Hut(new Vector3(h.at.x, h.floor, h.at.y), h.Radius, h.wall, h.peak - h.eaves, h.eaves, h.doorTo));
            else if (h.form == HomeForm.Long) houses.Add((h.at, new Vector2(h.wide * 0.5f - wallThick, h.deep * 0.5f - wallThick).magnitude + 0.2f + HutPlan.Overhang));
        }
        var laid = new List<(Vector2 at, float reach)>(houses)
        {
            (plan.Piece(HomePieceKind.MouldShelf).at, HomeVillageSite.ShelfLong * 0.5f),
            (plan.Piece(HomePieceKind.NewMast).at, mastReach),
            (plan.Piece(HomePieceKind.FlaxRack).at, HomeVillageSite.RackLong * 0.5f),
        };
        if (plan.Piece(HomePieceKind.CanoeYard) is { name: not null } yard) laid.Add((yard.at, Haul.TimberLength * 0.5f));
        var paths = new List<WornPath>();
        if (island.path != null) paths.Add(island.path.AsWorn(island.seed));
        paths.AddRange(HomeVillageGround.Paths(plan));
        var dock = new Vector3(site.dockFrom.x, 0f, site.dockFrom.y);
        var middle = new Vector3(site.middle.x, site.level, site.middle.y);
        System.Func<Vector2, float> height = plan.Ground;
        return SmokehousePlan.Find(huts, dock, site.Facing, height, laid, SmokehousePlan.ByTheDock, SmokehousePlan.OffTheWalk, paths)
            ?? SmokehousePlan.Find(huts, middle, site.Facing, height, laid, null, 0f, paths)
            ?? SmokehousePlan.Find(huts, middle, site.Facing, height, houses);
    }
}
