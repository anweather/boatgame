// The bridge from the island maker to the talk (D50, K31), for the core's tests and tools and the city's crowd in play (C57; its weather signs in the core's TalkWeather): a great city's plan (CityPlan) made into the talk's town (its spots, each in its plan's zone, by the plan's market, the fields (its fields quarter and every street's end out at the city's edge that the market's streets reach), quay, great building, yard, well-head, gates, shops by their signs and owners, works, stores, sacred ground and quarters; its streets' points; its homes with their quarter and street, a home of several households (K35) a TalkHome for each at its door) and the islands round it as neighbours, and the weather here and now read as the sign a person sees. Play will need the same from a module that may use both the island maker and the talk. K33: the ground its people stand and walk on (TownGround: each building's footprint, each home's and building's door, the play greens and open plots, the wall and its gates, the benches, stalls and well-heads, and the dry land on a lattice from the island's heights, Land).
using System.Collections.Generic;
using UnityEngine;

public static partial class TalkTowns
{
    public const float HomeStreetMetres = 120f, StreetsTouch = 4.2f, StormOverhead = 0.3f, FogLook = 0.35f, RainFrom = 0.35f, CalmBelow = 0.4f, RisingBy = 0.6f, RisingTo = 3f;
    public const double RisingSeconds = 600.0;

    public static string StreetWord(CityStreetKind kind) => kind switch
    {
        CityStreetKind.Main => "the main street",
        CityStreetKind.Street => "the street",
        CityStreetKind.Lane => "the lane",
        CityStreetKind.Stair => "the stair",
        CityStreetKind.Dike => "the dike",
        CityStreetKind.Spine => "the spine walk",
        CityStreetKind.Rib => "the rib lane",
        CityStreetKind.Girth => "the girth",
        CityStreetKind.Walkway => "the boardwalk",
        CityStreetKind.Bridge => "the bridge",
        CityStreetKind.Gallery => "the gallery",
        _ => "the terrace",
    };

    public const string FieldsQuarter = "fields";
    public const float FieldEdgeShare = 0.7f, FieldApartMetres = 60f;

    public static TalkZone ZoneOf(CityZone z) => z switch
    {
        CityZone.Waterfront => TalkZone.Waterfront,
        CityZone.Market => TalkZone.Market,
        CityZone.Craft => TalkZone.Craft,
        CityZone.Dwelling => TalkZone.Dwelling,
        CityZone.Civic => TalkZone.Civic,
        CityZone.Store => TalkZone.Store,
        _ => TalkZone.Garden,
    };

    public static TalkTown From(int seed, int place, CityPlan plan, Vector2? islandAt = null)
    {
        var t = new TalkTown { seed = seed, place = place, centre = islandAt is { } island ? plan.Laid(island) : World.HomeCentre, name = plan.name, voice = plan.theme.id, people = plan.people, kind = SettlementKind.City, waysMeetWithin = OnLedges(plan) ? StreetsTouch : plan.ships != null ? HerWaysMeet : 0f };
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Market, zone = TalkZone.Market, name = "the market", at = plan.market });
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Quay, zone = TalkZone.Waterfront, name = "the quay", at = plan.quay });
        foreach (var l in plan.quayLandings) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Quay, zone = TalkZone.Waterfront, name = "the landing", at = l });
        if (plan.great != null) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Great, zone = ZoneOf(plan.great.zone), building = plan.great.type.name, name = plan.great.type.name, at = plan.great.Building, door = DoorOf(plan.great), front = plan.great.front });
        if (plan.shipyard != null) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Yard, zone = ZoneOf(plan.shipyard.zone), building = plan.shipyard.type.name, name = plan.shipyard.type.name, at = plan.shipyard.Building, door = DoorOf(plan.shipyard), front = plan.shipyard.front });
        foreach (var f in plan.furniture)
            if (f.kind == "well-head") t.spots.Add(new TalkSpot { kind = TalkSpotKind.Well, zone = TalkZone.Market, name = "the well", at = f.at });
        foreach (var g in plan.signs)
            if (g.on == "gate") t.spots.Add(new TalkSpot { kind = TalkSpotKind.Gate, zone = TalkZone.Garden, name = "the gate", at = g.at });
        foreach (var p in plan.plots)
        {
            var type = p.type;
            var door = p.Door;
            if (type.role == BuildingRole.Shop)
            {
                string owner = p.name != null && p.name.Contains("'s ") ? p.name.Substring(0, p.name.IndexOf("'s ")) : null;
                string trade = type.trade ?? (type.name == "inn" ? "innkeeper" : type.name);
                t.spots.Add(new TalkSpot { kind = type.name == "inn" ? TalkSpotKind.Inn : TalkSpotKind.Shop, zone = ZoneOf(p.zone), building = type.name, name = p.name ?? "the " + type.name, owner = owner, trade = trade, at = p.Building, door = door, front = p.front });
            }
            else if (type.role == BuildingRole.Works) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Works, zone = ZoneOf(p.zone), building = type.name, name = type.workshop ? "the workshops" : "the " + type.name, trade = type.trade, at = p.Building, door = door, front = p.front });
            else if (type.role == BuildingRole.Store) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Store, zone = ZoneOf(p.zone), building = type.name, name = "the " + type.name, at = p.Building, door = door, front = p.front });
            else if (type.role == BuildingRole.Sacred) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Sacred, zone = ZoneOf(p.zone), building = type.name, name = "the " + type.name, at = p.Building, door = door, front = p.front });
        }
        foreach (var q in plan.quarters) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Quarter, name = q.name, at = q.at });
        StreetsAndFloors(t, plan);
        string fields = plan.name;
        foreach (var q in plan.quarters)
            if (q.kind == FieldsQuarter)
            {
                fields = q.name;
                t.spots.Add(new TalkSpot { kind = TalkSpotKind.Field, zone = TalkZone.Garden, name = q.name, at = OnStreet(t, q.at) });
            }
        var graph = new StreetGraph(t, TalkSettings.Default);
        float[] reach = graph.nodes.Count > 0 ? graph.Costs(graph.Nearest(plan.market), -1, out _) : null;
        foreach (var at in EdgeEnds(t, plan.centre, plan.radius))
            if (reach != null && !float.IsPositiveInfinity(reach[graph.Nearest(at)])) t.spots.Add(new TalkSpot { kind = TalkSpotKind.Field, zone = TalkZone.Garden, name = fields, at = at });
        foreach (var p in plan.plots)
        {
            if (p.type.role != BuildingRole.House && p.type.role != BuildingRole.PoorHouse) continue;
            var named = t.NearestStreet(p.at, true);
            var street = named != null && named.Distance(p.at) <= HomeStreetMetres ? named : t.NearestStreet(p.at);
            var sizes = p.households != null && p.households.Length > 0 ? p.households : new[] { p.dwellers };
            for (int h = 0; h < sizes.Length; h++)
                t.homes.Add(new TalkHome { at = p.at, door = DoorOf(p), front = p.front, quarter = p.quarter ?? t.QuarterAt(p.at), street = street?.TalkSaid ?? plan.name, poor = p.type.role == BuildingRole.PoorHouse, byYard = p.byYard, dwellers = sizes[h], flat = sizes.Length > 1 ? h + 1 : 0, zone = ZoneOf(p.zone) });
        }
        t.ground = GroundOf(plan);
        if (plan.ships != null || plan.furniture.Exists(f => f.kind == StallUnderACap)) SquareCalls.AtTheStalls(t);
        return t;
    }

    static void StreetsAndFloors(TalkTown t, CityPlan plan)
    {
        bool ledges = OnLedges(plan);
        foreach (var s in plan.streets)
        {
            var st = new TalkStreet { name = s.name, word = StreetWord(s.kind), rank = (int)s.rank, half = s.way.halfWidth };
            foreach (var p in s.way.points) st.points.Add(new Vector2(p.x, p.z));
            if (ledges) st.heights.AddRange(s.way.points.ConvertAll(p => p.y));
            if (st.points.Count > 0) t.streets.Add(st);
        }
        if (!ledges) return;
        foreach (var p in plan.plots) t.floors.AddRange(new[] { (p.Door, p.floor), (p.Building, p.floor) });
    }

    static bool OnLedges(CityPlan plan) => plan.wornEdges && !plan.uncut && plan.ships == null;

    public static Vector2 DoorOf(CityPlot p) => p.Door;

    public static TownGround GroundOf(CityPlan plan)
    {
        var g = new TownGround { marketRadius = plan.marketRadius, boards = plan.ships != null ? OnHerWays(plan) : plan.boarded ? OnTheWalks(plan) : null, stands = plan.ships != null ? OnHerPlanks(plan) : null, laid = plan.ships == null ? OnTheQuays(plan) : null };
        foreach (var p in plan.plots)
            if (!p.Open) g.buildings.Add(new TalkBox { at = p.Building, front = p.front, width = p.BuildingWidth, depth = p.BuildingDepth, what = p.type.name });
        foreach (var p in plan.open) g.open.Add(new TalkBox { at = p.at, front = p.front, width = p.width, depth = p.depth, what = p.use ?? "open plot" });
        foreach (var a in plan.areas)
            if (plan.boarded && a.radius > 0f) Decks(g, a);
        foreach (var a in plan.areas)
            if (a.kind == CityOpen.Green) g.greens.Add(new TalkBox { at = a.at, front = a.front, width = a.width, depth = a.depth, what = a.kind });
        if (plan.wall != null && plan.wall.Stands)
        {
            foreach (var run in plan.wall.runs)
            {
                var w = new TalkWall { closed = run.closed, inner = plan.wall.style.Inner, outer = plan.wall.style.Outer };
                w.line.AddRange(run.line);
                g.walls.Add(w);
            }
            foreach (var gate in plan.wall.gates) g.gates.Add(new TalkGate { at = gate.at, along = gate.along, width = gate.width });
        }
        foreach (var f in plan.furniture)
        {
            var thing = new TalkThing { at = f.at, facing = f.facing.sqrMagnitude > 1e-6f ? f.facing.normalized : Vector2.up };
            if (f.kind == "bench") g.benches.Add(thing);
            else if (f.kind is "stall" or "raft stall" or StallUnderACap) g.stalls.Add(thing);
            else if (f.kind == "well-head") g.wells.Add(thing);
            else if (f.kind == "inn table") g.tables.Add(thing);
            else if (f.kind == "inn bench") g.tableBenches.Add(thing);
            else if (f.kind == "inn lamp" || f.kind == "inn fire") g.innLights.Add(thing);
            thing.what = f.kind;
        }
        return g;
    }

    const string StallUnderACap = "spore stall";

    static void Decks(TownGround g, CityArea a)
    {
        if (a.form == null)
        {
            g.decks.Add((a.at, a.radius));
            return;
        }
        int n = Mathf.CeilToInt(a.radius / DeckEvery);
        for (int k = 0; k < (n * 2 + 1) * (n * 2 + 1); k++)
        {
            var p = a.at + new Vector2(k % (n * 2 + 1) - n, k / (n * 2 + 1) - n) * DeckEvery;
            if (a.form.Off(p) < -DeckHalf && !a.form.InTheWater(p, DeckHalf)) g.decks.Add((p, DeckHalf));
        }
    }

    const float DeckEvery = 2f, DeckHalf = 1.6f;

    public static void Land(TalkTown t, IslandShape shape, float pad = 80f)
    {
        var g = t.ground;
        if (g == null) return;
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        void Take(Vector2 p)
        {
            lo = Vector2.Min(lo, p);
            hi = Vector2.Max(hi, p);
        }
        foreach (var sp in t.spots) Take(sp.at);
        foreach (var b in g.buildings) Take(b.at);
        foreach (var h in t.homes) Take(h.at);
        foreach (var w in g.walls)
            foreach (var p in w.line) Take(p);
        g.Lattice(lo - Vector2.one * pad, hi + Vector2.one * pad);
        for (int j = 0; j < g.up; j++)
            for (int i = 0; i < g.across; i++)
            {
                float h = shape.Height(g.Point(i, j), out _, out bool lake);
                g.dry[j * g.across + i] = h >= 0f && !lake;
            }
        WallsStand(g, shape);
        var planks = g.stands;
        g.stands = p => planks != null ? planks(p) : g.boards != null && g.boards(p) || LevelRound(shape, g.laid, p);
        DecksDry(g);
        if (g.boards == null) StreetsDry(t, g);
    }

    public const float WallStands = 0.9f, FeetRound = 0.55f, LevelWithin = 0.4f;

    static bool LevelRound(IslandShape shape, System.Func<Vector2, float?> laid, Vector2 p)
    {
        float low = float.MaxValue, high = float.MinValue;
        for (int k = 0; k < 8; k++)
        {
            var q = p + IslandShape.Compass(k * 45f) * FeetRound;
            float h = Mathf.Max(Mathf.Max(shape.Height(q), shape.banks.Masonry(q)), laid?.Invoke(q) ?? float.MinValue);
            (low, high) = (Mathf.Min(low, h), Mathf.Max(high, h));
        }
        return high - low <= LevelWithin;
    }

    static System.Func<Vector2, float?> OnTheQuays(CityPlan plan)
    {
        var quays = new CityUnderfoot(null);
        foreach (var e in plan.waterfront)
            if (e.kind == CityEdgeKind.Quay)
                for (int k = 1; k < e.line.Count; k++) quays.Add(e.line[k - 1], e.line[k], e.half + CityShore.FillPad, e.top);
        var (from, to) = CityPaving.QuayLine(plan);
        quays.Add(from, to, CityPaving.QuayWide * 0.5f, CityPaving.QuayDeck(0f));
        return p => quays.OnBoards(p);
    }

    static void WallsStand(TownGround g, IslandShape shape)
    {
        foreach (var run in shape.beds.runs)
            foreach (var p in run.line) WallStandsAt(g, (new Vector2(p.x, p.z) - g.origin) / TownGround.LatticeMetres);
    }

    static void WallStandsAt(TownGround g, Vector2 at)
    {
        int reach = Mathf.CeilToInt(WallStands / TownGround.LatticeMetres);
        for (int j = Mathf.Max(0, Mathf.FloorToInt(at.y) - reach); j <= Mathf.Min(g.up - 1, Mathf.CeilToInt(at.y) + reach); j++)
            for (int i = Mathf.Max(0, Mathf.FloorToInt(at.x) - reach); i <= Mathf.Min(g.across - 1, Mathf.CeilToInt(at.x) + reach); i++)
                if ((new Vector2(i, j) - at).magnitude * TownGround.LatticeMetres <= WallStands) g.dry[j * g.across + i] = false;
    }

    static void DecksDry(TownGround g)
    {
        foreach (var (at, radius) in g.decks)
            for (int c = 0; c < g.dry.Length; c++)
                if ((g.Point(c % g.across, c / g.across) - at).magnitude < radius - TownGround.LatticeMetres * 0.5f) g.dry[c] = true;
    }

    public const float FromAnEnd = 0.4f, WaysTouch = 0.6f, ADeckIsWider = 4.5f, StepsOver = 0.5f, HerWaysMeet = 4.2f;

    const float FromTheEdge = 0.25f, InOnADeck = 0.7f;

    static System.Predicate<Vector2> OnTheWalks(CityPlan plan)
    {
        var boards = new CityUnderfoot(null);
        foreach (var s in plan.streets)
            for (int k = 1; k < s.way.points.Count; k++)
                boards.Add(new Vector2(s.way.points[k - 1].x, s.way.points[k - 1].z), new Vector2(s.way.points[k].x, s.way.points[k].z), Mathf.Min(s.way.halfWidth, CityBoardwalks.WideMost * 0.5f) - FromTheEdge, 0f);
        var decks = plan.areas.FindAll(a => a.radius > 0f);
        return p => boards.OnBoards(p) != null || decks.Exists(a => a.form != null ? a.form.Off(p) < -InOnADeck && !a.form.InTheWater(p, InOnADeck) : (a.at - p).magnitude < a.radius - InOnADeck);
    }

    const float BehindAStall = 1.4f, BeforeAStall = 3.6f, AStallsHalf = 1.5f;

    static System.Predicate<Vector2> OnHerWays(CityPlan plan)
    {
        var boards = new CityUnderfoot(null);
        var ways = plan.streets.ConvertAll(s => s.way.points.ConvertAll(p => new Vector2(p.x, p.z)));
        for (int s = 0; s < ways.Count; s++)
        {
            var w = ways[s];
            Vector2 End(Vector2 at, Vector2 next)
            {
                if (!Meets(plan, ways, s, at, out var on)) return at + (next - at).normalized * FromAnEnd;
                boards.Add(at, on, StepsOver, 0f);
                return at;
            }
            Vector2 first = End(w[0], w[1]), last = End(w[w.Count - 1], w[w.Count - 2]);
            for (int k = 1; k < w.Count; k++) boards.Add(k == 1 ? first : w[k - 1], k == w.Count - 1 ? last : w[k], plan.streets[s].way.halfWidth, 0f);
        }
        AtTheStalls(plan, boards);
        return p => boards.OnBoards(p) != null;
    }

    static System.Predicate<Vector2> OnHerPlanks(CityPlan plan)
    {
        var planks = new CityUnderfoot(null);
        foreach (var s in plan.streets)
            for (int k = 1; k < s.way.points.Count; k++)
            {
                Vector2 a = new(s.way.points[k - 1].x, s.way.points[k - 1].z), b = new(s.way.points[k].x, s.way.points[k].z);
                planks.Add(a, b, Mathf.Max(s.way.halfWidth - FromTheEdge, s.way.halfWidth * 0.5f), 0f);
            }
        AtTheStalls(plan, planks);
        return p => planks.OnBoards(p) != null;
    }

    static void AtTheStalls(CityPlan plan, CityUnderfoot boards)
    {
        foreach (var f in plan.furniture)
            if (f.kind == "stall") boards.Add(f.at - f.facing.normalized * BehindAStall, f.at + f.facing.normalized * BeforeAStall, AStallsHalf, 0f);
    }

    static bool Meets(CityPlan plan, List<List<Vector2>> ways, int own, Vector2 end, out Vector2 on)
    {
        on = end;
        float least = float.MaxValue;
        for (int s = 0; s < ways.Count; s++)
            for (int k = 1; k < ways[s].Count; k++)
            {
                if (s == own) continue;
                Vector2 a = ways[s][k - 1], along = ways[s][k] - a, near = a + along * Mathf.Clamp01(Vector2.Dot(end - a, along) / Mathf.Max(1e-6f, along.sqrMagnitude));
                float gap = (near - end).magnitude - plan.streets[s].way.halfWidth;
                if (gap >= least || gap > (plan.streets[s].name == null ? ADeckIsWider : WaysTouch)) continue;
                (least, on) = (gap, near);
            }
        return least < float.MaxValue;
    }

    static void StreetsDry(TalkTown t, TownGround g, System.Predicate<TalkStreet> which = null)
    {
        foreach (var st in t.streets)
        {
            if (which != null && !which(st)) continue;
            for (int k = 0; k < st.points.Count; k++)
            {
                var a = st.points[System.Math.Max(0, k - 1)];
                var b = st.points[k];
                float r = st.half;
                var box0 = Vector2.Min(a, b) - Vector2.one * r;
                var box1 = Vector2.Max(a, b) + Vector2.one * r;
                int i0 = Mathf.Max(0, Mathf.FloorToInt((box0.x - g.origin.x) / TownGround.LatticeMetres)), i1 = Mathf.Min(g.across - 1, Mathf.CeilToInt((box1.x - g.origin.x) / TownGround.LatticeMetres));
                int j0 = Mathf.Max(0, Mathf.FloorToInt((box0.y - g.origin.y) / TownGround.LatticeMetres)), j1 = Mathf.Min(g.up - 1, Mathf.CeilToInt((box1.y - g.origin.y) / TownGround.LatticeMetres));
                for (int j = j0; j <= j1; j++)
                    for (int i = i0; i <= i1; i++)
                        if (TalkStreet.Segment(g.Point(i, j), a, b) <= r) g.dry[j * g.across + i] = true;
            }
        }
    }

    public static List<Vector2> EdgeEnds(TalkTown t, Vector2 centre, float radius)
    {
        var ends = new List<Vector2>();
        foreach (var st in t.streets)
            foreach (var e in new[] { st.points[0], st.points[st.points.Count - 1] })
                if ((e - centre).magnitude >= radius * FieldEdgeShare) ends.Add(e);
        ends.Sort((a, b) =>
        {
            int c = Mathf.Atan2(a.y - centre.y, a.x - centre.x).CompareTo(Mathf.Atan2(b.y - centre.y, b.x - centre.x));
            return c != 0 ? c : (a - centre).sqrMagnitude.CompareTo((b - centre).sqrMagnitude);
        });
        var kept = new List<Vector2>();
        foreach (var e in ends)
            if (kept.TrueForAll(k => (k - e).magnitude >= FieldApartMetres)) kept.Add(e);
        return kept;
    }

    public static Vector2 OnStreet(TalkTown t, Vector2 p)
    {
        var best = p;
        float d = float.PositiveInfinity;
        foreach (var st in t.streets)
            for (int k = 1; k < st.points.Count; k++)
            {
                var a = st.points[k - 1];
                var ab = st.points[k] - a;
                float u = ab.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                var q = a + ab * u;
                float e = (q - p).sqrMagnitude;
                if (e < d)
                {
                    d = e;
                    best = q;
                }
            }
        return best;
    }

    public const float IslandsTold = 20000f;
    public const int IslandsKnown = 8;

    public static void Sea(TalkTown t, int seed, System.Func<Vector2, string> nameOf)
    {
        if (nameOf == null) return;
        var near = new List<IslandPlan>();
        IslandPlan.Near(seed, t.centre, IslandsTold, near);
        var told = new List<(int key, string name, Vector2 centre, bool peopled)>();
        for (int k = 0; k < near.Count; k++)
            if (World.Distance(near[k].centre, t.centre) > near[k].radius + 200f && nameOf(near[k].centre) is { Length: > 0 } name) told.Add((k + 1, name, near[k].centre, false));
        Neighbours(t, t.centre, told, IslandsKnown);
    }

    public static void Neighbours(TalkTown t, Vector2 centre, IEnumerable<(int key, string name, Vector2 centre, bool peopled)> others, int most, int untold = Untold.None)
    {
        var all = new List<TalkNeighbour>();
        foreach (var o in others)
        {
            if (o.key == t.place || o.key == untold) continue;
            all.Add(new TalkNeighbour { place = o.key, name = o.name, offset = World.Offset(centre, o.centre), peopled = o.peopled });
            t.names[o.key] = o.name;
        }
        all.Sort((a, b) => a.Km != b.Km ? a.Km.CompareTo(b.Km) : a.place.CompareTo(b.place));
        for (int k = 0; k < all.Count && k < most; k++) t.neighbours.Add(all[k]);
    }
}
