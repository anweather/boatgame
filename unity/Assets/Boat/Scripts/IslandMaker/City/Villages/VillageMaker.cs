using System;
using System.Collections.Generic;
using UnityEngine;

// A small fjord village laid by rules on ground it has never seen (#1595, from the trial #1120): handed only a ground, it lays the landing first (VillageLandings), finds the village's heart (the place near the landing with the most ground to build on), sets the cottages close round it and the better houses up the slope beyond, each on a pad chosen from the ground and taken only while every door is still reached from the landing, and none farther than SpreadMost from the rest; then what the houses need round them (VillageFields), the ways feet wear from every door (WornNet), and a cover on the ground near it nobody can reach; then it checks the whole, and lays it again without the place at fault. It gives the fjord village's own plan words, so FjordVillage.Settlement turns it into the one settlement plan. Every choice that varies is a hash of the ground's seed and the place.
public enum VillageCover { Cliff, Scree, Trees, Bog }

public sealed class LaidVillage
{
    public const string Key = "laid-fjord-village";

    public FjordVillagePlan plan;
    public VillageLanding landing;
    public Vector2 heart;
    public VillageWalk walk;
    public WornNet net;
    public int remade, landingsTried;
    public readonly List<(Vector2 at, VillageCover kind)> cover = new();
    public readonly List<string> faults = new(), remadeFor = new(), leftOut = new();

    public SettlementPlan Settlement() => FjordVillage.Settlement(plan, Key);

    public IEnumerable<FjordBuilding> Homes => plan.buildings.FindAll(VillageMaker.Home);
}

public sealed partial class VillageMaker
{
    public const float ShoreSpray = 1.2f, SpreadMost = 28f, CutMost = 2.46f, FillMost = 2.47f, PadGap = 1.4f, WetClear = 2.5f, StepOut = 1.9f, CoverReach = 40f, HeartReach = 32f, HeartRoom = 2400f, HeartFar = 45f, CottageSteepest = 0.22f, DoorSkip = 2.4f;
    public const int LeastHomes = 8, RemakesMost = 6, LandingsMost = 3, CottagesLeast = 11, CottagesMore = 6;

    readonly ISettlementGround g;
    readonly VillageLanding landing;
    readonly VillageWalk walk;
    readonly HashSet<int> struck;
    readonly FjordVillagePlan plan;
    readonly List<string> leftOut = new();
    readonly List<Spot> spots = new();
    readonly List<Door> doors = new();
    Vector2 heart;

    sealed class Door
    {
        public string name;
        public Vector2 at, step;
        public List<int> route;
        public int spot;
    }

    readonly struct Spot
    {
        public readonly Vector2 at, down;
        public readonly float slope, rise, reach;
        public readonly int cell;

        public Spot(Vector2 at, Vector2 down, float slope, float rise, float reach, int cell)
        {
            this.at = at;
            this.down = down;
            this.slope = slope;
            this.rise = rise;
            this.reach = reach;
            this.cell = cell;
        }
    }

    VillageMaker(ISettlementGround g, VillageLanding landing, HashSet<int> struck)
    {
        this.g = g;
        this.landing = landing;
        this.struck = struck;
        walk = new VillageWalk(g, landing.at);
        plan = new FjordVillagePlan(g);
    }

    public static float Unit(ISettlementGround g, int i, int k, int salt) => Seeded.Unit(g.Seed * 7919 + salt, i, k);

    float Unit(int i, int k, int salt) => Unit(g, i, k, salt);

    public static bool Home(FjordBuilding b) => b.use is FjordUse.Cottage or FjordUse.House;

    public static bool Entered(FjordBuilding b) => b.use is not (FjordUse.BoatShed or FjordUse.Store);

    public static LaidVillage Lay(ISettlementGround g)
    {
        LaidVillage best = null;
        int tried = 0;
        foreach (var landing in VillageLandings.On(g))
        {
            if (tried++ >= LandingsMost) break;
            var laid = At(g, landing);
            laid.landingsTried = tried;
            int homes = laid.plan.buildings.FindAll(Home).Count;
            if (best == null || laid.faults.Count < best.faults.Count || homes > best.plan.buildings.FindAll(Home).Count) best = laid;
            if (homes >= LeastHomes && laid.faults.Count == 0) return laid;
        }
        return best;
    }

    static LaidVillage At(ISettlementGround g, VillageLanding landing)
    {
        var struck = new HashSet<int>();
        var remadeFor = new List<string>();
        for (int round = 0; ; round++)
        {
            var maker = new VillageMaker(g, landing, struck);
            var laid = maker.Whole();
            laid.remade = round;
            laid.remadeFor.AddRange(remadeFor);
            if (laid.faults.Count == 0 || round >= RemakesMost || !maker.Strike(laid)) return laid;
            remadeFor.Add(laid.faults[0]);
        }
    }

    LaidVillage Whole()
    {
        Landing();
        walk.Spread();
        Survey();
        heart = Heart();
        ByTheShore();
        Cottages();
        Houses();
        GutHeap();
        Outhouses();
        Yards();
        Meadows();
        Farmed();
        var net = Ways();
        Clutter();
        var laid = new LaidVillage { plan = plan, landing = landing, heart = heart, walk = walk, net = net };
        laid.leftOut.AddRange(leftOut);
        Check(laid);
        Cover(laid);
        return laid;
    }

    void Survey()
    {
        for (int k = 0; k < walk.reach.Length; k++)
        {
            if ((k % walk.field.across) % 2 != 0 || (k / walk.field.across) % 2 != 0) continue;
            if (walk.reach[k] > VillageWalk.Most || !walk.field.Open(k) || walk.wet[k]) continue;
            var at = walk.field.At(k);
            float rise = g.Height(at.x, at.y) - g.Water;
            if (rise < ShoreSpray) continue;
            const float r = 3f;
            var down = new Vector2(g.Height(at.x - r, at.y) - g.Height(at.x + r, at.y), g.Height(at.x, at.y - r) - g.Height(at.x, at.y + r)) / (2f * r);
            float slope = down.magnitude;
            spots.Add(new Spot(at, slope > 1e-4f ? down / slope : -landing.seaward, slope, rise, walk.reach[k], k));
        }
    }

    const float CottageRise = ShoreSpray + 0.2f;

    static bool TakesACottage(Spot s) => s.slope <= CottageSteepest && s.rise >= CottageRise;

    Vector2 Heart()
    {
        const int cell = 8;
        var room = new Dictionary<(int, int), int>();
        foreach (var s in spots)
        {
            if (!TakesACottage(s)) continue;
            var k = (Mathf.FloorToInt(s.at.x / cell), Mathf.FloorToInt(s.at.y / cell));
            room[k] = room.TryGetValue(k, out int n) ? n + 1 : 1;
        }
        var best = landing.at;
        float top = float.MinValue;
        int around = Mathf.RoundToInt(HeartReach / cell);
        foreach (var s in spots)
        {
            if (!TakesACottage(s)) continue;
            int i = Mathf.FloorToInt(s.at.x / cell), j = Mathf.FloorToInt(s.at.y / cell), n = 0;
            for (int dj = -around; dj <= around; dj++)
                for (int di = -around; di <= around; di++)
                    if (di * di + dj * dj <= around * around && room.TryGetValue((i + di, j + dj), out int c)) n += c;
            float score = 2f * Mathf.Min(1f, n * 4f / HeartRoom) - s.reach / HeartFar - 0.4f * Vector2.Dot(s.down, g.Weather) * Mathf.Clamp01(s.slope / 0.05f);
            if (score <= top) continue;
            top = score;
            best = s.at;
        }
        return best;
    }

    float ToHomes(Vector2 at)
    {
        float nearest = float.MaxValue;
        foreach (var b in plan.buildings)
            if (Home(b)) nearest = Mathf.Min(nearest, Vector2.Distance(b.pad.centre, at));
        return nearest;
    }

    static float Turn(Vector2 way) => Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg;

    static Vector2 Way(float degrees) => new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));

    static Vector2 DoorOn(FjordPad pad, Vector2 faces)
    {
        float a = Vector2.Dot(faces, pad.Along), c = Vector2.Dot(faces, pad.Across);
        return Mathf.Abs(a) * pad.size.y > Mathf.Abs(c) * pad.size.x ? pad.centre + pad.Along * (Mathf.Sign(a) * pad.size.x * 0.5f) : pad.centre + pad.Across * (Mathf.Sign(c) * pad.size.y * 0.5f);
    }

    bool Dry(FjordPad pad, float room, float over = 0.5f)
    {
        var wide = new FjordPad(pad.centre, pad.size + Vector2.one * (2f * room), pad.turn, 0f, 0f, 0f, 0f, 0f, Vector2.zero);
        for (float a = -0.5f; a <= 0.5f; a += 0.125f)
            for (float c = -0.5f; c <= 0.5f; c += 0.125f)
            {
                var p = wide.centre + wide.Along * (a * wide.size.x) + wide.Across * (c * wide.size.y);
                if (g.Height(p.x, p.y) < g.Water + over || g.Wet(p.x, p.y)) return false;
            }
        return true;
    }

    bool Clear(FjordPad pad, float gap)
    {
        foreach (var b in plan.buildings)
            if (FjordVillage.Overlap(b.pad, pad, b.use == FjordUse.BoatShed ? Mathf.Max(gap, 2f) : gap)) return false;
        foreach (var t in plan.terraces)
            if (FjordVillage.Overlap(t, pad, gap)) return false;
        foreach (var w in plan.works)
        {
            var along = w.to - w.from;
            var strip = new FjordPad((w.from + w.to) * 0.5f, new Vector2(along.magnitude, Mathf.Max(0.5f, w.width)), Turn(along), 0f, 0f, 0f, 0f, 0f, Vector2.zero);
            if (FjordVillage.Overlap(strip, pad, 1f)) return false;
        }
        foreach (var p in plan.plots)
            if (Apart(p.edge, pad.Corners) < 0.2f) return false;
        return true;
    }

    static bool Shallow(FjordPad pad) => pad.cut <= CutMost && pad.fill <= FillMost;

    bool Holds(IEnumerable<FjordPad> pads, Door door)
    {
        var before = new List<(int cell, float going)>();
        foreach (var pad in pads) before.AddRange(walk.Close(pad));
        var shut = new HashSet<int>();
        foreach (var (cell, _) in before) shut.Add(cell);
        var routes = new List<(Door door, List<int> route)>();
        bool held = true;
        if (door != null)
        {
            door.route = walk.Route(door.step);
            held = door.route != null;
        }
        foreach (var d in doors)
        {
            if (!held) break;
            if (!d.route.Exists(shut.Contains)) continue;
            var route = walk.Route(d.step);
            held = route != null;
            routes.Add((d, route));
        }
        if (!held)
        {
            walk.Undo(before);
            return false;
        }
        foreach (var (d, route) in routes) d.route = route;
        if (door != null) doors.Add(door);
        return true;
    }

    Door DoorAt(string name, FjordPad pad, Vector2 door, int spot) => new() { name = name, at = door, step = door + (door - pad.centre).normalized * StepOut, spot = spot };

    void Cottages()
    {
        int wanted = CottagesLeast + Mathf.FloorToInt(CottagesMore * Unit(1, 0, 21));
        var alive = spots.FindAll(s => TakesACottage(s) && !struck.Contains(s.cell));
        for (int n = 1; n <= wanted && alive.Count > 0;)
        {
            int best = -1;
            float top = float.MinValue;
            for (int i = 0; i < alive.Count; i++)
            {
                var s = alive[i];
                float homes = ToHomes(s.at), fromHeart = Vector2.Distance(s.at, heart);
                if (homes < float.MaxValue ? homes > SpreadMost : fromHeart > HeartReach * 0.5f) continue;
                float score = -6f * s.slope - 0.6f * Vector2.Dot(s.down, g.Weather) * Mathf.Clamp01(s.slope / 0.05f) - s.reach / 120f - fromHeart / 22f - Mathf.Max(0f, 2.5f - s.rise) * 0.5f + (homes <= 16f ? 0.5f : 0f) + 0.35f * Unit(s.cell, 4, 51);
                if (score <= top) continue;
                top = score;
                best = i;
            }
            if (best < 0) return;
            var spot = alive[best];
            alive.RemoveAt(best);
            var size = new Vector2(5f + 2.5f * Unit(spot.cell, 1, 31), 4.2f + 0.8f * Unit(spot.cell, 2, 31));
            var toLanding = spot.slope > 0.03f ? spot.down : (landing.at - spot.at).normalized;
            float turn = Turn(new Vector2(-toLanding.y, toLanding.x)) + 14f * (Unit(spot.cell, 3, 41) - 0.5f);
            if (Unit(spot.cell, 5, 41) < 0.3f) turn += 90f;
            var pad = FjordVillage.PadOn(g, spot.at, size, turn, FjordVillage.Rule.OnGround);
            if (!Shallow(pad) || !Clear(pad, PadGap) || !Dry(pad, WetClear)) continue;
            string name = $"cottage {n}";
            var door = DoorOn(pad, toLanding);
            if (!Holds(new[] { pad }, DoorAt(name, pad, door, spot.cell))) continue;
            int age = 30 + Mathf.FloorToInt(120f * Unit(spot.cell, 5, 61));
            plan.buildings.Add(new FjordBuilding(name, FjordUse.Cottage, pad, 2.1f + 0.2f * Unit(spot.cell, 7, 61), FjordRoof.Turf, 28f + 4f * Unit(spot.cell, 8, 61), 1, age, (FjordState)Mathf.FloorToInt(3.99f * Unit(spot.cell, 6, 61)), door));
            n++;
            alive.RemoveAll(s => pad.Holds(s.at, PadGap + 1.5f));
        }
    }

    WornNet Ways()
    {
        var from = doors.ConvertAll(d => new WayDoor(d.at, d.step));
        var net = WornNet.Lay(walk.field, from, VillageWalk.Walker);
        for (int i = 0; i < net.stretches.Count; i++)
        {
            var s = net.stretches[i];
            var way = s.carried >= 6 ? FjordWay.Lane : s.carried >= 3 ? FjordWay.Alley : FjordWay.Path;
            plan.lanes.Add(new FjordLane($"{(way == FjordWay.Lane ? "the lane" : way == FjordWay.Alley ? "an alley" : "a worn path")} {i + 1}", way, FjordSurface.TroddenEarth, 2f * s.Half, s.line));
        }
        return net;
    }

    void Check(LaidVillage laid)
    {
        foreach (int d in laid.net.unreached) Fault(laid, $"{doors[d].name}'s door is not reached from the landing", doors[d].at);
        foreach (var b in plan.buildings)
            if (Entered(b) && FjordVillage.DoorReach(plan, b.door) > FjordVillage.WornFrom) Fault(laid, $"{b.name}'s door is on no way", b.door);
        foreach (var pad in plan.Pads)
            if (!Shallow(pad)) Fault(laid, $"the pad at {pad.centre} is cut {pad.cut:0.00} m and filled {pad.fill:0.00} m", pad.centre);
        for (int i = 0; i < laid.net.stretches.Count; i++)
        {
            var s = laid.net.stretches[i];
            float steepest = Steepest(s, g.Height);
            if (steepest > FjordVillage.PathSteepest) Fault(laid, $"{plan.lanes[i].name} is 1 in {1f / steepest:0.0}", s.line[0]);
            foreach (var b in plan.buildings)
                if (FjordVillage.Crosses(plan.lanes[i], b.pad, s.fromDoor ? 1f : 0f)) Fault(laid, $"{plan.lanes[i].name} crosses {b.name}", s.line[0]);
        }
        foreach (var b in plan.buildings)
            if (Home(b) && Nearest(b) > SpreadMost + 2f) Fault(laid, $"{b.name} stands {Nearest(b):0} m from the rest", b.pad.centre);
    }

    readonly List<Vector2> blamed = new();

    void Fault(LaidVillage laid, string what, Vector2 at)
    {
        laid.faults.Add(what);
        blamed.Add(at);
    }

    bool Strike(LaidVillage laid)
    {
        for (int i = 0; i < laid.faults.Count; i++)
        {
            Door nearest = null;
            foreach (var d in doors)
                if (d.spot >= 0 && !struck.Contains(d.spot) && (nearest == null || Vector2.Distance(d.at, blamed[i]) < Vector2.Distance(nearest.at, blamed[i]))) nearest = d;
            if (nearest == null) continue;
            struck.Add(nearest.spot);
            return true;
        }
        return false;
    }

    public float Nearest(FjordBuilding home)
    {
        float nearest = float.MaxValue;
        foreach (var b in plan.buildings)
            if (Home(b) && b.name != home.name) nearest = Mathf.Min(nearest, Vector2.Distance(b.pad.centre, home.pad.centre));
        return nearest;
    }

    public static float Steepest(WornStretch stretch, Func<float, float, float> height)
    {
        float most = 0f;
        foreach (var (from, to, grade) in WornNet.Strides(stretch.line, height))
            if (!stretch.fromDoor || Vector2.Distance(from, stretch.line[0]) > DoorSkip) most = Mathf.Max(most, grade);
        return most;
    }

    void Cover(LaidVillage laid)
    {
        var near = new List<Vector2>();
        foreach (var b in plan.buildings) near.Add(b.pad.centre);
        foreach (var p in plan.plots) near.Add(p.edge[0]);
        for (int k = 0; k < walk.reach.Length; k++)
        {
            if ((k % walk.field.across) % 2 != 0 || (k / walk.field.across) % 2 != 0 || walk.sea[k] || walk.reach[k] <= VillageWalk.Most) continue;
            var at = walk.field.At(k);
            if (!near.Exists(c => (c - at).sqrMagnitude < CoverReach * CoverReach) || plan.buildings.Exists(b => b.pad.Holds(at, 2f))) continue;
            float grade = SettlementSums.Downhill(g, at.x, at.y).magnitude;
            var look = g.Look(at.x, at.y);
            laid.cover.Add((at, walk.wet[k] ? VillageCover.Bog : grade > 1f ? VillageCover.Cliff : grade > FjordVillage.PathSteepest && look.rock > 0.3f ? VillageCover.Scree : VillageCover.Trees));
        }
    }
}
