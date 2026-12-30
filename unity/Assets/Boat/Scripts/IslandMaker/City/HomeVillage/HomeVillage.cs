using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Lays the starting village's plan on the island's own ground (C149): the game's pieces where play keeps them; each hut from HomeVillageData set on the ground it stands on (the walk-in hut on the village's level round as it stands today; a hut on ground that falls more than PadFrom across it on a pad cut into the slope and filled below, a stone platform on top; a house on the low slope to the bay on stilts, each post as long as its ground asks, a notched log for steps from its door); the pads worked by GroundWorks; worn ways from each door to the fire, from the fire to the landing, the bay and the canoe yard, and from the fishers' doors to their canoes, bent round every hut and piece; the canoes drawn up above the water with their bows to the sea, the net racks along the shore; every footprint, the fire's ground and the shelter cleared to bare trodden earth with a margin fading into the grass; and the households' things by HomeHouseholds.
public static class HomeVillage
{
    public const float PadFrom = 0.2f, Apron = 0.9f, ApronLeast = 0.45f, PlatformUp = 0.3f, FloorUp = 0.1f, StiltClear = 0.8f, StiltLowest = 0.5f, StiltApart = 1.7f, StepRise = 1.25f;
    public const float ShedDugIn = 0.3f, LowGround = 2.6f, Fringe = 1.8f, FireRing = 3.6f, FireClear = 6.6f, FireFringe = 2f, ShelterClear = 3.1f;
    public const float CanoeEndHigh = 1.3f, CanoeMiddleMost = 3.2f, WayRoom = 0.45f, WayStep = 0.6f, JoinGain = 0.5f, JoinAlong = 0.45f, Meander = 0.7f, Ragged = 0.3f, DoorSwing = 36f, WaterEdge = 0.3f, WashUpClear = 1.1f;
    public const float OwnStep = 1.6f;
    public const int Salt = 14960, WayPasses = 80;

    public static HomeVillagePlan Lay(HomeVillageSite site) => Lay(site, HomeVillageLayout.Home);

    public static HomeVillagePlan Lay(HomeVillageSite site, HomeVillageLayout layout) => Lay(site, layout, HomeGoodGround.OffAWay);

    static HomeVillagePlan Lay(HomeVillageSite site, HomeVillageLayout layout, float offAWay)
    {
        var plan = new HomeVillagePlan { site = site, layout = layout, hearth = site.middle };
        plan.pieces.AddRange(layout.pieces(site));
        for (int i = 0; i < layout.huts.Length; i++) plan.huts.Add(Hut(site, layout.huts[i], i, layout.kept));
        if (layout.kept >= 0) Ashore(plan);
        if (layout.made) HomeGoodGround.Moved(plan, offAWay);
        Pads(plan);
        foreach (var h in plan.huts) Raised(plan, h);
        foreach (var s in layout.shore) plan.shore.Add(Shore(plan, s));
        Ways(plan);
        if (layout.made && offAWay < HomeGoodGround.OffAWayMost && HomeGoodGround.ShedInAWay(plan)) return Lay(site, layout, offAWay + 1.5f);
        Clearings(plan);
        HomeHouseholds.Furnish(plan);
        return plan;
    }

    static float U(HomeVillageSite site, int i, int k) => Seeded.Unit(site.seed, i, Salt + k);

    public static float DoorTo(HomeVillageSite site, HomeHutPlace p, int i, Vector2 at)
    {
        var toFire = site.middle - at;
        return p.form == HomeForm.Shed ? site.Facing + p.turn : Mathf.Atan2(toFire.x, toFire.y) * Mathf.Rad2Deg + p.turn + (U(site, i, 4) - 0.5f) * DoorSwing;
    }

    static HomeHut Hut(HomeVillageSite site, HomeHutPlace p, int i, int kept)
    {
        var h = new HomeHut { index = i, name = p.name, form = p.form, walls = p.walls };
        h.household = new HomeHousehold { trade = p.trade, grown = p.grown, old = p.old, children = p.children, who = p.who };
        h.age = U(site, i, 1);
        h.mended = U(site, i, 2) < 0.2f;
        if (i == kept)
        {
            var old = site.OldHut(HomeVillageSite.WalkInHut);
            h.kept = true;
            h.at = old.middle;
            h.wide = h.deep = old.r * 2f;
            h.doorTo = old.doorTo;
            h.wall = old.wall;
            h.eaves = old.eaves;
            h.peak = old.Peak;
            return h;
        }
        h.at = site.At(p.u, p.v);
        h.wide = p.wide;
        h.deep = p.deep;
        h.doorTo = DoorTo(site, p, i, h.at);
        if (p.form == HomeForm.Round)
        {
            float r = h.Radius, roof = r * 0.85f + 0.4f;
            h.wall = 1.95f + 0.15f * U(site, i, 3);
            float f = HomeVillageSite.HutOverhang / (r + HomeVillageSite.HutOverhang);
            h.eaves = h.wall - roof * (f - HomeVillageSite.ThatchSag * Mathf.Sin(f * Mathf.PI));
            h.peak = h.eaves + roof;
        }
        else
        {
            h.wall = p.form == HomeForm.Shed ? 2.1f : 1.8f;
            h.eaves = h.wall - 0.3f;
            h.peak = h.wall + Mathf.Min(h.wide, h.deep) * 0.6f;
        }
        return h;
    }

    public const float DryFoot = 0.4f, FromAHouse = 2.4f, CloseToAHouse = 1.4f, FromAPiece = 0.4f, IntoTheYard = 2.5f, FarthestMoved = 45f;

    static readonly (Vector2 at, float round)[] stands = { (HomeVillageWorks.Tree, 2f), (HomeVillageWorks.Board, 1.8f), (HomeVillageWorks.StallAt, 3f), (HomeVillageWorks.SpringAt, 2.4f), (HomeVillageWorks.Cook, 1.6f) };

    static void Ashore(HomeVillagePlan plan)
    {
        foreach (var h in plan.huts)
            if (!h.kept && !Dry(plan, h) && !MovedAshore(plan, h, FromAHouse)) MovedAshore(plan, h, CloseToAHouse);
    }

    static bool MovedAshore(HomeVillagePlan plan, HomeHut h, float room)
    {
        var drawn = h.at;
        for (float r = 0.5f; r <= FarthestMoved; r += 0.5f)
            for (int k = 0; k < 24; k++)
            {
                float a = 7.5f * (k % 2 == 0 ? k : -k - 1);
                h.at = drawn + HomeVillageSite.Compass(plan.site.Facing + 180f + a) * r;
                if (Dry(plan, h) && HasRoom(plan, h, room)) return true;
            }
        h.at = drawn;
        return false;
    }

    static bool Dry(HomeVillagePlan plan, HomeHut h)
    {
        foreach (var p in h.Footprint())
            if (plan.site.Ground(p) < DryFoot) return false;
        return true;
    }

    public static bool HasRoom(HomeVillagePlan plan, HomeHut h, float room)
    {
        foreach (var p in h.Footprint())
        {
            foreach (var o in plan.huts)
                if (o != h && o.Outside(p) < room) return false;
            foreach (var o in plan.pieces)
                if (o.Outside(p) < (o.kind == HomePieceKind.CanoeYard ? -IntoTheYard : FromAPiece)) return false;
            foreach (var (at, round) in stands)
                if ((plan.site.At(at.x, at.y) - p).magnitude < round) return false;
        }
        return true;
    }

    static void Measure(HomeVillagePlan plan, HomeHut h, Func<Vector2, float> ground)
    {
        h.groundLow = float.MaxValue;
        h.groundHigh = float.MinValue;
        foreach (var p in h.Footprint())
        {
            float g = ground(p);
            h.groundLow = Mathf.Min(h.groundLow, g);
            h.groundHigh = Mathf.Max(h.groundHigh, g);
        }
        h.onTheRound = (h.at - plan.site.middle).magnitude + Mathf.Max(h.wide, h.deep) * 0.5f < plan.site.round - 0.5f;
    }

    const float ThroughTheFloor = 0.02f;

    static float GroundWithin(HomeHut h, Func<Vector2, float> ground)
    {
        float high = float.MinValue;
        foreach (var p in h.Footprint(0.25f)) high = Mathf.Max(high, ground(p));
        return high;
    }

    static void Pads(HomeVillagePlan plan)
    {
        var site = plan.site;
        var earth = new List<EarthPad>();
        foreach (var h in plan.huts)
        {
            Measure(plan, h, site.Ground);
            if (h.kept && plan.layout.made && GroundWithin(h, site.Ground) > site.level + HomeVillageSite.HutFloorUp + ThroughTheFloor)
            {
                float across = 2f * (h.Radius + Apron);
                var cut = new EarthPad(h.at, across, across, h.doorTo, site.level, 1f);
                plan.pads.Add(new HomePad { name = h.name, hut = h.index, pad = cut });
                earth.Add(cut);
            }
            if (h.kept || h.form == HomeForm.Shed) { h.raise = HomeRaise.Footing; continue; }
            bool low = h.groundLow < LowGround || h.groundHigh - h.groundLow > 0.6f && h.walls == HomeWalls.Woven;
            if ((low || plan.layout.handed) && h.walls == HomeWalls.Woven) { h.raise = HomeRaise.Stilts; continue; }
            if (h.onTheRound || h.groundHigh - h.groundLow <= PadFrom) { h.raise = HomeRaise.Footing; continue; }
            h.raise = HomeRaise.Platform;
            float side = Mathf.Max(h.wide, h.deep) + 2f * Apron;
            float floor = GroundWorks.Balanced((x, z) => site.height(x, z), h.at, h.Front, side, side);
            var pad = new EarthPad(h.at, side, side, h.doorTo, floor, 1f);
            h.pad = plan.pads.Count;
            plan.pads.Add(new HomePad { name = h.name, hut = h.index, pad = pad });
            earth.Add(pad);
        }
        plan.works = Worked(site, earth);
        if (plan.layout.made && plan.huts.Find(h => h.kept) is { } hut && RisesInto(plan, hut)) plan.works = Worked(site, OffTheHut(plan, hut));
        foreach (var p in plan.pads)
        {
            for (float x = -0.5f; x <= 0.501f; x += 0.125f)
                for (float y = -0.5f; y <= 0.501f; y += 0.125f)
                {
                    var at = p.pad.World(new Vector2(x * p.pad.wide, y * p.pad.deep));
                    float before = site.Ground(at);
                    p.cut = Mathf.Max(p.cut, before - p.pad.floor);
                    p.fill = Mathf.Max(p.fill, p.pad.floor - before);
                }
            foreach (var w in plan.works.walls)
                if ((plan.works.Pads[w.pad].centre - p.pad.centre).sqrMagnitude < 1e-4f) p.wall = Mathf.Max(p.wall, w.Highest);
        }
    }

    static GroundWorks Worked(HomeVillageSite site, List<EarthPad> earth) => new((x, z) => site.height(x, z), (x, z) => GroundWorks.EarthStands, earth);

    static bool RisesInto(HomeVillagePlan plan, HomeHut hut)
    {
        foreach (var p in hut.Footprint(0.25f))
            if (plan.Ground(p) > plan.site.level + HomeVillageSite.HutFloorUp + ThroughTheFloor) return true;
        return false;
    }

    static List<EarthPad> OffTheHut(HomeVillagePlan plan, HomeHut hut)
    {
        var site = plan.site;
        var earth = new List<EarthPad>();
        foreach (var p in plan.pads)
        {
            var h = plan.huts[p.hut];
            for (float apron = Apron; h != hut && apron >= ApronLeast && Reaches(p.pad, hut); apron -= 0.1f)
            {
                float wide = h.wide + 2f * apron, deep = h.deep + 2f * apron;
                p.pad = new EarthPad(h.at, wide, deep, h.doorTo, GroundWorks.Balanced((x, z) => site.height(x, z), h.at, h.Front, wide, deep), 1f);
            }
            earth.Add(p.pad);
        }
        return earth;
    }

    static bool Reaches(EarthPad pad, HomeHut hut)
    {
        foreach (var p in hut.Footprint(0.25f))
            if (pad.Outside(p) < GroundWorks.WallBack + ThroughTheFloor) return true;
        return false;
    }

    static void Raised(HomeVillagePlan plan, HomeHut h)
    {
        var site = plan.site;
        Measure(plan, h, plan.Ground);
        switch (h.raise)
        {
            case HomeRaise.Footing when h.kept:
                h.floor = site.level + HomeVillageSite.HutFloorUp;
                break;
            case HomeRaise.Footing when h.form == HomeForm.Shed:
                h.floor = h.groundLow;
                Posts(plan, h, 2.4f);
                break;
            case HomeRaise.Footing:
                h.floor = h.groundHigh + FloorUp;
                float within = GroundWithin(h, plan.Ground);
                if (plan.layout.made && within > h.floor + ThroughTheFloor) h.floor = within + FloorUp;
                break;
            case HomeRaise.Platform:
                h.floor = plan.pads[h.pad].pad.floor + PlatformUp;
                break;
            default:
                h.floor = Mathf.Max(h.groundHigh + StiltClear, h.groundLow + StiltClear + StiltLowest);
                Posts(plan, h, StiltApart);
                Steps(plan, h);
                break;
        }
    }

    public static float ShedEaves(HomeHut h) => Mathf.Max(h.floor, h.groundHigh - ShedDugIn) + h.wall;

    static void Posts(HomeVillagePlan plan, HomeHut h, float apart)
    {
        int nx = Mathf.Max(2, Mathf.CeilToInt((h.wide - 0.4f) / apart) + 1), ny = Mathf.Max(2, Mathf.CeilToInt((h.deep - 0.4f) / apart) + 1);
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < ny; j++)
            {
                if (h.form == HomeForm.Shed && j > 0 && j < ny - 1 && i > 0 && i < nx - 1) continue;
                var p = h.World(new Vector2(Mathf.Lerp(-h.wide * 0.5f + 0.2f, h.wide * 0.5f - 0.2f, i / (nx - 1f)), Mathf.Lerp(-h.deep * 0.5f + 0.2f, h.deep * 0.5f - 0.2f, j / (ny - 1f))));
                h.posts.Add(p);
                h.postsHigh.Add(h.form == HomeForm.Shed ? h.wall : h.floor - plan.Ground(p));
            }
    }

    static void Steps(HomeVillagePlan plan, HomeHut h)
    {
        for (float run = 0.4f; run < 5f; run += 0.1f)
        {
            var foot = h.Door + h.Front * run;
            float drop = h.floor - plan.Ground(foot);
            if (drop <= run * StepRise || run >= 4.9f)
            {
                h.stepFoot = foot;
                h.stepFootHigh = plan.Ground(foot);
                return;
            }
        }
    }

    static HomeShore Shore(HomeVillagePlan plan, HomeShorePlace p)
    {
        var site = plan.site;
        var s = new HomeShore { kind = p.kind, name = p.name, hut = p.hut, at = site.At(p.u, p.v), lng = p.lng, upturned = p.upturned };
        s.wide = p.kind switch { HomeShoreKind.Canoe => 2.2f, HomeShoreKind.NetRack => 0.6f, _ => 1.2f };
        if (p.hut >= 0 && plan.huts[p.hut].form == HomeForm.Shed || p.hut >= 0 && p.hut == plan.layout.boatwright && p.kind == HomeShoreKind.Canoe)
        {
            var shed = plan.huts[plan.layout.shed];
            s.at = shed.at;
            s.turn = shed.doorTo;
            s.ground = plan.Ground(s.at);
            return s;
        }
        var down = Downhill(plan, s.at);
        s.turn = Mathf.Atan2(down.x, down.y) * Mathf.Rad2Deg + (p.alongShore ? 90f : 0f);
        if (p.kind == HomeShoreKind.Canoe)
        {
            for (int k = 0; k < 40; k++)
            {
                var end = s.at + s.Along * (s.lng * 0.5f);
                if ((plan.Ground(end) >= CanoeEndHigh || plan.Ground(s.at) >= CanoeMiddleMost) && OffWashUp(site, s)) break;
                s.at -= down * 0.25f;
            }
        }
        else
        {
            for (int k = 0; k < 60 && (k < 24 && !OffWashUp(site, s) || plan.layout.kept >= 0 && plan.Ground(s.at) < DryFoot); k++) s.at -= down * 0.25f;
        }
        if (plan.layout.made) HomeGoodGround.OffTheHouses(plan, s);
        s.ground = plan.Ground(s.at);
        return s;
    }

    public static bool OffWashUp(HomeVillageSite site, HomeShore s)
    {
        foreach (var w in site.washUp)
            if (s.Outside(w) < WashUpClear) return false;
        return true;
    }

    public static Vector2 Downhill(HomeVillagePlan plan, Vector2 p)
    {
        const float d = 1.5f;
        var g = new Vector2(plan.Ground(p + Vector2.right * d) - plan.Ground(p - Vector2.right * d), plan.Ground(p + Vector2.up * d) - plan.Ground(p - Vector2.up * d));
        return g.sqrMagnitude < 1e-6f ? plan.site.toSea : -g.normalized;
    }

    static void Ways(HomeVillagePlan plan)
    {
        var site = plan.site;
        var fire = site.middle;
        var along = new List<float[]>();
        var landing = plan.Piece(HomePieceKind.Landing).at;
        Rooted(plan, along, HomeWayKind.Landing, plan.Has(HomePieceKind.Dock) ? "the way to the landing and the dock" : "the way to the landing", -1, 1.4f, landing);
        var bay = Vector2.zero;
        int canoes = 0;
        foreach (var s in plan.shore)
            if (s.kind == HomeShoreKind.Canoe && (s.hut < 0 || s.hut != plan.layout.boatwright)) { bay += s.at - s.Along * (s.lng * 0.5f + 1f); canoes++; }
        bay /= Mathf.Max(1, canoes);
        if (plan.layout.bay) Rooted(plan, along, HomeWayKind.Bay, "the way down to the canoes in the bay", -1, 1.1f, bay, plan.layout.made ? plan.site.At(-6f, 9.8f) : null);
        if (plan.Has(HomePieceKind.CanoeYard))
        {
            var yard = plan.Piece(HomePieceKind.CanoeYard);
            Rooted(plan, along, HomeWayKind.Yard, "the way to the canoe yard", -1, 1f, yard.at + (fire - yard.at).normalized * (HomeVillageSite.YardRadius - 0.5f));
        }
        foreach (var work in plan.pieces)
            if (plan.layout.ledTo(work.kind)) Rooted(plan, along, HomeWayKind.Work, $"the way to {work.name}", -1, WorkWay, BeforeIt(work, fire));
        if (plan.layout.shed >= 0 && plan.layout.boatwright < 0)
        {
            var alone = plan.huts[plan.layout.shed];
            Rooted(plan, along, HomeWayKind.Shed, "the way to the canoe shed", -1, WorkWay, alone.at - alone.Front * (alone.deep * 0.5f + 0.6f));
        }
        var doors = new List<HomeHut>(plan.huts.FindAll(h => h.form != HomeForm.Shed));
        doors.Sort((a, b) => (a.DoorOut - fire).sqrMagnitude.CompareTo((b.DoorOut - fire).sqrMagnitude));
        foreach (var h in doors) Rooted(plan, along, HomeWayKind.Door, $"the way from {h.name}", h.index, 0.8f, h.DoorOut, plan.layout.made && h.index == HomeVillageData.NetMender ? plan.site.At(-6.4f, -0.9f) : null);
        var ashore = plan.layout.bay ? bay : landing;
        var water = ashore;
        for (int k = 0; k < 80 && plan.Ground(water) > WaterEdge; k++) water += Downhill(plan, water) * 0.25f;
        if (plan.layout.bay || (water - ashore).magnitude > WayStep) Lead(plan, HomeWayKind.Shore, "the way on down to the water's edge", -1, 1f, ashore, water);
        if (plan.layout.boatwright >= 0 && plan.layout.shed >= 0)
        {
            var wright = plan.huts[plan.layout.boatwright];
            var shed = plan.huts[plan.layout.shed];
            Lead(plan, HomeWayKind.Shed, "from the boatwright's door to the canoe shed", wright.index, 0.8f, wright.DoorOut, shed.at - shed.Front * (shed.deep * 0.5f + 0.6f), plan.layout.made && HomeGoodGround.AsDrawn(plan, shed) ? plan.site.At(15.6f, 30.8f) : null);
        }
        if (plan.layout.made) Lanes(plan);
        foreach (var s in plan.shore)
        {
            if (s.kind != HomeShoreKind.Canoe || s.hut < 0 || s.hut == plan.layout.boatwright) continue;
            var h = plan.huts[s.hut];
            bool lane = plan.layout.made && s.hut == HomeVillageData.FisherFamily;
            Lead(plan, HomeWayKind.Shore, $"from {(lane ? "Net Lane" : h.name)} to {s.name}", lane ? -1 : h.index, 0.7f, lane ? plan.site.At(-18.6f, 10.4f) : h.DoorOut, s.at - s.Along * (s.lng * 0.5f + 0.8f));
        }
        foreach (var w in plan.ways)
        {
            int using_ = 0;
            foreach (var o in plan.ways)
                if (o != w && (o.joins == plan.ways.IndexOf(w) || Shares(w, o))) using_++;
            w.worn = Mathf.Clamp01(0.4f + 0.15f * using_ + (w.kind == HomeWayKind.Landing ? 0.3f : 0f));
        }
    }

    public const float WorkWay = 0.9f;

    public static bool WorkPlace(HomePieceKind kind) => kind is HomePieceKind.AskBoard or HomePieceKind.Stall or HomePieceKind.SaltPans or HomePieceKind.FlaxPlot;

    public static Vector2 BeforeIt(HomePiece piece, Vector2 from)
    {
        var way = (from - piece.at).normalized;
        var at = piece.at;
        while (piece.Outside(at) < piece.keep + WorkWay * 0.5f + 0.1f) at += way * 0.05f;
        return at;
    }

    static void Lanes(HomeVillagePlan plan)
    {
        var site = plan.site;
        Lead(plan, HomeWayKind.Spring, "the way to the spring, from the hill path", -1, 0.9f, site.At(-7.6f, -6f), site.At(-0.7f, -14.4f), site.At(-6.1f, -10.2f));
        Lead(plan, HomeWayKind.Spring, "from the spring to the old folk's way", -1, 0.7f, site.At(2.3f, -16.6f), site.At(9.6f, -16.4f));
        Lead(plan, HomeWayKind.Shore, "Net Lane, from the hill path to the bay", HomeVillageData.FisherFamily, 1f, site.At(-18.3f, -11.6f), site.At(-18.6f, 10.4f));
    }

    static void Rooted(HomeVillagePlan plan, List<float[]> along, HomeWayKind kind, string name, int hut, float wide, Vector2 end, Vector2? via = null)
    {
        var fire = plan.site.middle;
        var start = fire + ((via ?? end) - fire).normalized * FireRing;
        float best = (end - start).magnitude - JoinGain, startAlong = 0f;
        int joins = -1;
        for (int k = 0; k < plan.ways.Count; k++)
        {
            var o = plan.ways[k];
            int last = o.kind == HomeWayKind.Door ? o.line.Length - 3 : o.line.Length - 1;
            for (int i = 1; i < last; i++)
            {
                float cost = (end - o.line[i]).magnitude + along[k][i] * JoinAlong;
                if (cost < best) { best = cost; start = o.line[i]; startAlong = along[k][i]; joins = k; }
            }
        }
        var w = new HomeWay { kind = kind, label = name, name = joins < 0 ? $"{name}, from the fire" : $"{name}, off {plan.ways[joins].label}", hut = hut, wide = wide, joins = joins };
        w.line = via is { } by ? Route(plan, w, start, by, plan.ways.Count).Concat(Route(plan, w, by, end, plan.ways.Count + 20).Skip(1)).ToArray() : Route(plan, w, start, end, plan.ways.Count);
        var a = new float[w.line.Length];
        a[0] = startAlong;
        for (int i = 1; i < a.Length; i++) a[i] = a[i - 1] + (w.line[i] - w.line[i - 1]).magnitude;
        plan.ways.Add(w);
        along.Add(a);
    }

    public static void Lead(HomeVillagePlan plan, HomeWayKind kind, string name, int hut, float wide, Vector2 from, Vector2 to, Vector2? via = null)
    {
        var w = new HomeWay { kind = kind, name = name, label = name, hut = hut, wide = wide };
        w.line = via is { } by ? Route(plan, w, from, by, plan.ways.Count + 50).Concat(Route(plan, w, by, to, plan.ways.Count + 70).Skip(1)).ToArray() : Route(plan, w, from, to, plan.ways.Count + 50);
        plan.ways.Add(w);
    }

    static bool Shares(HomeWay a, HomeWay b)
    {
        foreach (var p in a.line)
            if (b.Distance(p) < (a.wide + b.wide) * 0.5f) return true;
        return false;
    }

    public static float Blocked(HomeVillagePlan plan, Vector2 p, int ownHut)
    {
        float least = float.MaxValue;
        foreach (var h in plan.huts)
        {
            if (h.raise == HomeRaise.Stilts && h.index == ownHut && (!plan.layout.made || (p - h.DoorOut).magnitude < OwnStep)) continue;
            least = Mathf.Min(least, h.Outside(p));
        }
        foreach (var piece in plan.pieces)
        {
            if (piece.keep <= 0f || piece.kind is HomePieceKind.Fire or HomePieceKind.Dock or HomePieceKind.DockHead or HomePieceKind.Bell or HomePieceKind.CanoeYard) continue;
            least = Mathf.Min(least, piece.Outside(p) - piece.keep + WayRoom);
        }
        foreach (var s in plan.shore) least = Mathf.Min(least, s.Outside(p));
        if (plan.layout.handed)
            foreach (var pad in plan.pads)
                if (pad.hut != ownHut) least = Mathf.Min(least, pad.pad.Outside(p) - GroundWorks.WallBack);
        least = Mathf.Min(least, (p - plan.site.middle).magnitude - (FireRing - 0.3f));
        return least;
    }

    public static float Length(Vector2[] line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Length; k++) sum += (line[k] - line[k - 1]).magnitude;
        return sum;
    }

    public static Vector2 Along(Vector2[] line, float share)
    {
        float left = Length(line) * Mathf.Clamp01(share);
        for (int k = 1; k < line.Length; k++)
        {
            float d = (line[k] - line[k - 1]).magnitude;
            if (left <= d && d > 0f) return Vector2.Lerp(line[k - 1], line[k], left / d);
            left -= d;
        }
        return line[line.Length - 1];
    }

    static Vector2[] Route(HomeVillagePlan plan, HomeWay w, Vector2 a, Vector2 b, int salt)
    {
        var trail = plan.layout.trail?.Invoke(a, b);
        int n = Mathf.Max(2, Mathf.CeilToInt((trail == null ? (b - a).magnitude : Length(trail)) / WayStep));
        var pts = new Vector2[n + 1];
        var across = (b - a).sqrMagnitude > 1e-6f ? new Vector2((b - a).normalized.y, -(b - a).normalized.x) : Vector2.zero;
        float sway = Mathf.Min(Meander, (b - a).magnitude * 0.05f);
        float f1 = 0.6f + Seeded.Unit(plan.site.seed, salt, Salt + 31) * 0.9f, f2 = 1.7f + Seeded.Unit(plan.site.seed, salt, Salt + 32) * 1.3f;
        float p1 = Seeded.Unit(plan.site.seed, salt, Salt + 33), p2 = Seeded.Unit(plan.site.seed, salt, Salt + 34);
        for (int i = 0; i <= n; i++)
        {
            float s = i / (float)n;
            float off = Mathf.Sin(Mathf.PI * s) * (0.65f * Mathf.Sin(2f * Mathf.PI * (s * f1 + p1)) + 0.35f * Mathf.Sin(2f * Mathf.PI * (s * f2 + p2)));
            pts[i] = trail == null ? Vector2.Lerp(a, b, s) + across * (off * sway) : Along(trail, s);
        }
        float room = w.wide * 0.5f + WayRoom;
        for (int pass = 0; pass < WayPasses; pass++)
        {
            for (int i = 1; i < n; i++)
            {
                var p = pts[i];
                float d = Blocked(plan, p, w.hut);
                if (d < room)
                {
                    const float e = 0.05f;
                    var g = new Vector2(Blocked(plan, p + Vector2.right * e, w.hut) - Blocked(plan, p - Vector2.right * e, w.hut), Blocked(plan, p + Vector2.up * e, w.hut) - Blocked(plan, p - Vector2.up * e, w.hut));
                    if (g.sqrMagnitude > 1e-8f) p += g.normalized * Mathf.Min(0.4f, room - d + 0.02f);
                }
                pts[i] = Vector2.Lerp(p, (pts[i - 1] + pts[i + 1]) * 0.5f, pass < WayPasses - 10 ? 0.12f : 0.03f);
            }
        }
        return pts;
    }

    static void Clearings(HomeVillagePlan plan)
    {
        var site = plan.site;
        plan.clearings.Add(new HomeClearing { what = "the trodden ground round the fire, its seats, the posts, the gong and the bench", at = site.middle, round = FireClear, margin = FireFringe });
        if (plan.Has(HomePieceKind.Shelter)) plan.clearings.Add(new HomeClearing { what = "under and round the shelter and its loom", at = plan.Piece(HomePieceKind.Shelter).at, round = ShelterClear, margin = 1.2f });
        if (plan.Has(HomePieceKind.TorchRack)) plan.clearings.Add(new HomeClearing { what = "the torch rack's foot", at = plan.Piece(HomePieceKind.TorchRack).at, round = 1.4f, margin = 0.8f });
        foreach (var h in plan.huts)
            plan.clearings.Add(new HomeClearing { what = $"{h.name}'s footprint, its eaves' drip and its door", hut = h.index, at = h.at, margin = Fringe + (h.form == HomeForm.Shed ? 0.6f : 0f) });
        foreach (var p in plan.pads)
            plan.clearings.Add(new HomeClearing { what = $"{p.name}'s pad", at = p.pad.centre, round = p.pad.wide * 0.5f, margin = 1f });
        for (int i = 0; i < plan.clearings.Count; i++)
        {
            plan.clearings[i].phase1 = Seeded.Unit(site.seed, i, Salt + 41);
            plan.clearings[i].phase2 = Seeded.Unit(site.seed, i, Salt + 42);
        }
    }

    public static bool Overlap(Vector2[] a, Vector2[] b, params Vector2[] axes)
    {
        foreach (var axis in axes)
        {
            float a0 = float.MaxValue, a1 = float.MinValue, b0 = float.MaxValue, b1 = float.MinValue;
            foreach (var p in a) { float d = Vector2.Dot(p, axis); a0 = Mathf.Min(a0, d); a1 = Mathf.Max(a1, d); }
            foreach (var p in b) { float d = Vector2.Dot(p, axis); b0 = Mathf.Min(b0, d); b1 = Mathf.Max(b1, d); }
            if (a1 <= b0 + 1e-4f || b1 <= a0 + 1e-4f) return false;
        }
        return true;
    }
}
