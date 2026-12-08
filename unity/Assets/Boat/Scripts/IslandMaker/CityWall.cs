using System.Collections.Generic;
using UnityEngine;

// A great city's landward edge (C52, the owner: "walls that can go around the land part of the city ... we don't want walls at the waterfront"): a line round the city's built ground from shore to shore, laid after everything else is placed, a sweep of bearings from the market taking the farthest plot, square, green or street among the houses on each and standing off it by the kind's clear room, moved out to a ridge's crest or a cliff within reach (Follow), kept ShoreClear off the sea, a lake or a stream and WaterfrontClear off the waterfront, the quay and the yard, and cut where it would come nearer, enclosing a short street that ends outside (a stub) and opening a gate where a road leaves; each end of a run toward the shore (C55, the owner: "run to the water and end in a coastal tower") carried on down the ground to the high-water line (ToTheShore: the shortest way within ShoreTurnMost of its line that crosses no built ground, waterfront, stream, lake or other run, down a sea cliff of up to RockMost onto the rock at its foot, its last metres turned square onto the water) and ended in its kind's coastal tower (CityWallTower) standing at the water, an end that cannot reach the sea that way left where it is with its reason (CityWall.inland: a cliff, a stream, a higher sea cliff, the waterfront) or joined to a run within JoinReach; its kind is the theme's (WallStyle: the bone city's rib wall, the chalk city's bank and ditch; the rest open until the owner rules), and a town, a city under HousesLeast homes or one with under LengthLeast of landward side has none (CityWall.none says why); and its line kept simple (C56, the owner: houses a road leads out to stay outside, every walled city has a gate inland): laid round the main built ground only (the built cover closed by MainClose and opened by MainReach), the houses BeyondReach beyond it that the first line would wrap left outside (CityWall.outside) with a gate where their road crosses, a land gate and its lane laid where no gate on the land side has a way leading LeadsOutLeast out from the wall (LandGate, LeadsOut; C107: Malok's one gate's lane ran on beside the wall, never 12 m out), and only the two outermost ends toward the sea keeping a coastal tower (Flanks); and (C58, the owner: "carry it to the water", "small turrets") an end stopped by outlying houses carried on beside them to the water past their road's gate (PastTheOutlying: a search on the grid keeping their room, the few at their root it cannot pass taken back in), and each inner end at the water ending in its kind's turret (CityWall.turrets); and (C60, the owner: "a tower on the cliff top") an end left at the foot of a cliff whose top runs out to a sea cliff over RockMost given the full coastal tower on that top, set back from the edge where its drum's ground falls under DrumFallMost (OnTheCliffTop, CityWallTower.cliffTop), the cliff standing for the wall between. C112: once the street beds are cut, a cliff-top tower whose foot a bed's cut face has made unsafe is set back again along its own line (CliffTopsOnTheGroundAsLaid; Lor's, beside Keho Lane), a safe one left where it stands. C128 (the user, 2026-12-05: chalk's gates on its main roads): a gate on no major road, a major road's gate within FoldGates of it, has its street led round outside the wall to that road (ToTheMainRoads, Folded: the street cut back inside to where it meets a major road and outside to where a lane of at most FoldJoin joins it to the major road outside), so arriving overland leads in through a main road's gate; GatesOffTheMainRoads and MainRoadsUngated say what is left. C138 (the user, 2026-12-07: Tonos's roads leave by one gate each): where the street network outside the line reaches it at two crossings or more, one of them on a run, and runs on outside over CityJoins.OutsideMost (longer than C98's corner), so a road goes out of one gate and back in by another, the line is laid again with that network's streets as built ground and the outlying things within LoopTakeClose of it taken back in (OutAndBackIn, TakeIn), kept only where the streets then cross the line fewer times (Crossings); RoadsOutAndBackIn counts what is left.
public enum WallKind
{
    Open,
    Wall,
    Bank,
    Fence,
    Stones,
}

public enum WallFollows
{
    Ground,
    Shore,
    Cliff,
    Ridge,
}

public sealed class WallStyle
{
    public WallKind kind;
    public string name, gate, pier, tower, turret, watchtower;
    public float high, thick, outer, outerDeep, clear, gateHigh, pierWide, postEvery, towerHigh, towerWide, turretHigh, turretWide, watchHigh, watchWide;

    public float Inner => thick * 0.5f;

    public float Outer => thick * 0.5f + outer;
}

public sealed class CityGate
{
    public Vector2 at, along, outward;
    public float width, foot;
    public CityStreet street;
    public readonly List<CityStreet> streets = new();
}

public sealed class CityWallTower
{
    public Vector2 at, facing;
    public float high, wide, foot, ground, fromWater, carried, overSea, fromEdge, fromEnd;
    public IslandGround stands;
    public CityWallRun run;
    public bool atStart, past, cliffTop;
    public int terraces;
}

public sealed class CityWallRun
{
    public bool closed;
    public int loop, shoreStart, shoreEnd;
    public readonly List<Vector2> line = new();
    public readonly List<float> foot = new();
    public readonly List<WallFollows> follows = new();

    public float Length
    {
        get
        {
            float t = 0f;
            for (int k = 1; k < line.Count; k++) t += (line[k] - line[k - 1]).magnitude;
            if (closed && line.Count > 2) t += (line[0] - line[line.Count - 1]).magnitude;
            return t;
        }
    }

    public IEnumerable<(Vector2 a, Vector2 b)> Segments()
    {
        for (int k = 1; k < line.Count; k++) yield return (line[k - 1], line[k]);
        if (closed && line.Count > 2) yield return (line[line.Count - 1], line[0]);
    }

    public bool ToTheShore(int segment) => segment < shoreStart || segment >= line.Count - 1 - shoreEnd;

    public IEnumerable<(Vector2 a, Vector2 b)> Landward()
    {
        int k = 0;
        foreach (var s in Segments())
            if (!ToTheShore(k++)) yield return s;
    }

    public IEnumerable<(Vector2 a, Vector2 b)> Shoreward()
    {
        int k = 0;
        foreach (var s in Segments())
            if (ToTheShore(k++)) yield return s;
    }
}

public sealed class CityWall
{
    public WallStyle style;
    public string none;
    public readonly List<CityWallRun> runs = new();
    public readonly List<List<Vector2>> bounds = new();
    public readonly List<CityGate> gates = new();
    public readonly List<Vector2> piers = new();
    public readonly List<CityWallTower> towers = new();
    public readonly List<CityWallTower> turrets = new();
    public readonly List<CityWallTower> watchtowers = new();
    public readonly List<(Vector2 at, string why)> inland = new();
    public readonly List<CityPlot> outside = new();
    public readonly List<CityArea> outsideAreas = new();
    public readonly List<Vector2> seaEnds = new();
    public readonly List<object> backIn = new();
    public CityStreet landGate;
    public int stubs, ridges, cliffs, cut, loopsIn;

    public bool Stands => runs.Count > 0;

    public float Length
    {
        get
        {
            float t = 0f;
            foreach (var r in runs) t += r.Length;
            return t;
        }
    }

    public float Nearest(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var r in runs)
            foreach (var (a, b) in r.Segments()) best = Mathf.Min(best, CityWalls.Segment(p, a, b));
        return best;
    }

    public bool Inside(Vector2 p)
    {
        foreach (var l in bounds)
        {
            bool odd = false;
            for (int i = 0, j = l.Count - 1; i < l.Count; j = i++)
                if ((l[i].y > p.y) != (l[j].y > p.y) && p.x < (l[j].x - l[i].x) * (p.y - l[i].y) / (l[j].y - l[i].y) + l[i].x) odd = !odd;
            if (odd) return true;
        }
        return false;
    }

    public bool InAGate(Vector2 p, float slack = 0f)
    {
        foreach (var g in gates)
        {
            var d = p - g.at;
            if (Mathf.Abs(Vector2.Dot(d, g.along)) <= g.width * 0.5f + slack && Mathf.Abs(Vector2.Dot(d, g.outward)) <= g.street.way.halfWidth + 20f) return true;
        }
        return false;
    }
}

public static class CityWalls
{
    public const int HousesLeast = 60, SmoothPasses = 10, FollowHalf = 5, GateEvery = 3, RootPasses = 3;
    public const string Coastal = "coastal tower", Turret = "turret";
    public const float Step = 2f, ShoreClear = 10f, StreetPad = 1.5f, AmongHouses = 14f, LeaveReach = 30f, FollowMost = 20f, RidgeRise = 1f, Close = 30f, AreaShare = 0.15f;
    public const float RunLeast = 60f, LengthLeast = 200f, TownShare = 0.75f, PushStep = 0.5f, PushMost = 4f, GateApart = 4f, Hash = 8f, LandwardStep = 5f, LandwardReach = 60f, CrowdStep = 0.5f, CrowdSlack = 0.5f, GateLeg = 4f;
    public const float ShoreReach = 120f, ShoreStep = 0.5f, ShoreTurn = 5f, ShoreTurnMost = 90f, ShoreTurnCost = 1f, ShoreBack = 10f, WaterfrontClear = 15f, CliffAcross = 15f, RockMost = 8f, CliffFoot = 2f, JoinReach = 40f, ApproachBack = 5f, ApproachMost = 20f, ObliqueCost = 12f, ShoreFall = 0.5f;
    public const float PastNear = 60f, PastReach = 150f, PastLongest = 400f, PastFromEnd = 8f, PastRunClear = 1.5f, PastShoreCost = 8f;
    public const int PastTakeMost = 4;
    public const float TurretShare = 1.5f;
    public const float FoldGates = 160f, FoldReach = 80f, FoldJoin = 40f, FoldClear = 4f;
    public const float LoopGatesApart = 20f, LoopTakeClose = 30f;
    public const int LoopPasses = 3;
    public const int SuburbHomes = 4;
    public const float WatchEvery = 150f, WatchClear = 40f, WatchSearch = 30f, WatchFallMost = 2f, WatchStreetClear = 1f, WatchSample = 1f, WatchStraight = 6f, WatchBend = 10f;
    public const float CliffBack = 2f, CliffBackMost = 12f, DrumFallMost = 1f;
    public const float MainClose = 10f, OutsideClear = 1f, FitMost = 6f, CutSlack = 1.5f, MainReach = 30f, MainShare = 0.25f, BeyondReach = 20f, HugSlack = 2f, HugShare = 0.5f, GateFromEnd = 20f, LeadsOutLeast = 20f, GateInReach = 40f, GateOut = 30f, GatePathReach = 150f, GateTurnCost = 200f, GateSteepCost = 500f;
    static readonly float[] LandwardTurns = { 0f, 30f, -30f };

    public static readonly WallStyle Bone = new WallStyle
    {
        kind = WallKind.Wall,
        name = "rib wall",
        gate = "jaw gate",
        pier = "vertebra pier",
        high = BoneWall.RibTop,
        thick = BoneWall.Deep,
        clear = 4f,
        gateHigh = BoneWall.JawRise,
        pierWide = BoneWall.PierWide,
        postEvery = BoneWall.RibEvery,
        tower = BoneWall.TowerName,
        towerHigh = BoneWall.TowerHigh,
        towerWide = BoneWall.TowerWide,
        turret = BoneWall.TurretName,
        turretHigh = BoneWall.TurretHigh,
        turretWide = BoneWall.TurretWide,
        watchtower = BoneWall.WatchtowerName,
        watchHigh = BoneWall.WatchHigh,
        watchWide = BoneWall.WatchWide,
    };

    public static readonly WallStyle Chalk = new WallStyle
    {
        kind = WallKind.Bank,
        name = "bank and ditch",
        gate = "bank gate",
        pier = "flint gate pier",
        high = 2.4f,
        thick = 4f,
        outer = 3f,
        outerDeep = 1.2f,
        clear = 4f,
        gateHigh = 2.8f,
        pierWide = 1.2f,
        tower = Coastal,
        towerHigh = 7.5f,
        towerWide = 4.5f,
        turret = Turret,
        turretHigh = 3.8f,
        turretWide = 4.2f,
    };

    public static readonly WallStyle Open = new WallStyle { kind = WallKind.Open, name = "open" };

    public static WallStyle Of(CityTheme theme) => theme.Rules.wall ?? Open;

    public static bool GatesAtTheWall(CityPlan plan) => plan.wall != null && plan.wall.Stands && plan.wall.gates.Count > 0;

    internal readonly struct Built
    {
        public readonly Vector2 at;
        public readonly float pad;

        public Built(Vector2 at, float pad)
        {
            this.at = at;
            this.pad = pad;
        }
    }

    public static CityWall Lay(IslandShape shape, CityPlan plan, System.Func<List<Vector2>, CityStreet> lane = null)
    {
        var style = Of(plan.theme);
        var wall = new CityWall { style = style };
        if (style.kind == WallKind.Open) wall.none = "its kind is open";
        else if (plan.theme.afloat) wall.none = "it floats";
        else if (plan.radius < CityPlans.Radius * TownShare) wall.none = "a town";
        else if (plan.Houses < HousesLeast) wall.none = $"too small: {plan.Houses} homes, under {HousesLeast}";
        if (wall.none != null) return wall;
        float sea = CityShore.Line(shape, plan);
        var hash = Line(shape, plan, wall, null, sea, out var grid);
        var beyond = Beyond(plan, wall, grid);
        var first = grid;
        bool roadsOut = wall.runs.Count > 0 && plan.streets.Exists(s => !s.island && s.kind != CityStreetKind.Bridge && Out(s));
        bool Out(CityStreet s)
        {
            foreach (var p in Along(s.way, Step))
                if (first.FromMain(p) > BeyondReach) return true;
            return false;
        }
        System.Func<Vector2, bool> outer = null;
        for (int pass = 0; pass < RootPasses && (beyond.Count > 0 || roadsOut); pass++)
        {
            outer = p => first.FromMain(p) > BeyondReach;
            wall.runs.Clear();
            wall.bounds.Clear();
            wall.stubs = wall.ridges = wall.cliffs = wall.cut = 0;
            hash = Line(shape, plan, wall, beyond, sea, out _, outer);
            if (beyond.RemoveWhere(t => Crossed(wall, t)) == 0) break;
        }
        var taken = new List<Built>();
        for (int pass = 0; pass < LoopPasses && wall.runs.Count > 0; pass++)
        {
            bool took = false;
            foreach (var loop in OutAndBackIn(plan, wall, false))
            {
                if (loop.length <= CityJoins.OutsideMost) continue;
                int crossed = Crossings(plan, wall);
                var runs = new List<CityWallRun>(wall.runs);
                var bounds = new List<List<Vector2>>(wall.bounds);
                var counts = (wall.stubs, wall.ridges, wall.cliffs, wall.cut);
                var was = new HashSet<object>(beyond);
                var wasHash = hash;
                var trial = new List<Built>(taken);
                trial.AddRange(loop.points);
                TakeIn(plan, beyond, trial);
                for (int root = 0; root < RootPasses; root++)
                {
                    wall.runs.Clear();
                    wall.bounds.Clear();
                    wall.stubs = wall.ridges = wall.cliffs = wall.cut = 0;
                    hash = Line(shape, plan, wall, beyond, sea, out _, outer, trial);
                    if (beyond.RemoveWhere(t => Crossed(wall, t)) == 0) break;
                }
                if (wall.runs.Count > 0 && Crossings(plan, wall) < crossed)
                {
                    taken = trial;
                    wall.loopsIn++;
                    took = true;
                    continue;
                }
                wall.runs.Clear();
                wall.runs.AddRange(runs);
                wall.bounds.Clear();
                wall.bounds.AddRange(bounds);
                (wall.stubs, wall.ridges, wall.cliffs, wall.cut) = counts;
                beyond.Clear();
                beyond.UnionWith(was);
                hash = wasHash;
            }
            if (!took) break;
        }
        if (wall.loopsIn > 0) plan.gave.Add($"{wall.loopsIn} roads that went out of one gate and back in by another taken inside the wall");
        foreach (var q in plan.plots)
            if (beyond.Contains(q)) wall.outside.Add(q);
        foreach (var q in plan.open)
            if (beyond.Contains(q)) wall.outside.Add(q);
        foreach (var a in plan.areas)
            if (beyond.Contains(a)) wall.outsideAreas.Add(a);
        if (wall.Length < LengthLeast)
        {
            wall.none = wall.runs.Count == 0 ? "no landward side: its built ground meets the water all round" : $"too little landward side: {wall.Length:0} m";
            wall.runs.Clear();
            wall.bounds.Clear();
            wall.outside.Clear();
            wall.outsideAreas.Clear();
            return wall;
        }
        foreach (var run in wall.runs)
            if (!run.closed)
            {
                ToTheShore(shape, plan, wall, run, true, hash, sea);
                ToTheShore(shape, plan, wall, run, false, hash, sea);
            }
        Flanks(shape, plan, wall, sea);
        Gates(shape, plan, wall);
        if (ToTheMainRoads(plan, wall, lane) > 0)
        {
            wall.gates.Clear();
            Gates(shape, plan, wall);
        }
        if (!wall.gates.Exists(g => OnTheLandSide(wall, g.at) && LeadsOut(wall, g)) && LandGate(shape, plan, wall, sea, lane))
        {
            wall.gates.Clear();
            Gates(shape, plan, wall);
        }
        foreach (var g in wall.gates) wall.piers.AddRange(GatePiers(wall, g));
        foreach (var run in wall.runs)
            if (!run.closed)
            {
                if (!wall.towers.Exists(t => t.run == run && t.atStart && !t.cliffTop) && !AtATurret(wall, run.line[0])) wall.piers.Add(run.line[0]);
                if (!wall.towers.Exists(t => t.run == run && !t.atStart && !t.cliffTop) && !AtATurret(wall, run.line[run.line.Count - 1])) wall.piers.Add(run.line[run.line.Count - 1]);
            }
        Watchtowers(shape, plan, wall);
        return wall;
    }

    public static int ToTheMainRoads(CityPlan plan, CityWall wall, System.Func<List<Vector2>, CityStreet> lane)
    {
        if (lane == null || !plan.Rules.Ordered) return 0;
        var majors = plan.streets.FindAll(s => s.rank == RoadRank.Major && s.kind != CityStreetKind.Bridge && s.way.points.Count >= 2);
        int folded = 0;
        foreach (var g in wall.gates.ToArray())
        {
            if (g.streets.Exists(s => s.rank == RoadRank.Major)) continue;
            if (!wall.gates.Exists(o => o != g && o.streets.Exists(s => s.rank == RoadRank.Major) && (o.at - g.at).magnitude <= FoldGates)) continue;
            foreach (var s in g.streets.ToArray())
                if (s != wall.landGate && Folded(plan, wall, s, g, majors, lane)) folded++;
        }
        if (folded > 0) plan.gave.Add($"{folded} streets through a gate on no main road led outside the wall to a main road's gate instead");
        return folded;
    }

    static bool Folded(CityPlan plan, CityWall wall, CityStreet s, CityGate g, List<CityStreet> majors, System.Func<List<Vector2>, CityStreet> lane)
    {
        if (!plan.streets.Contains(s)) return false;
        var pts = s.way.points;
        var line = pts.ConvertAll(q => new Vector2(q.x, q.z));
        int cross = -1;
        for (int k = 1; k < line.Count && cross < 0; k++)
            foreach (var run in wall.runs)
                foreach (var (p, q) in run.Segments())
                    if (cross < 0 && Cross(line[k - 1], line[k], p, q, out var x) && (x - g.at).magnitude <= g.width + Step) cross = k;
        if (cross < 0) return false;
        int inward = wall.Inside(line[cross - 1]) ? -1 : 1;
        int first = inward < 0 ? cross - 1 : cross;
        int inAt = -1;
        float walked = 0f;
        for (int k = first; k >= 0 && k < line.Count && walked <= FoldReach && inAt < 0; k += inward)
        {
            if (k != first) walked += (line[k] - line[k - inward]).magnitude;
            if (!wall.Inside(line[k])) continue;
            foreach (var m in majors)
                if (m.way.Near(line[k]) && m.way.Nearest(line[k], out _) <= m.way.halfWidth + s.way.halfWidth + CityLayouts.JoinWithin) { inAt = k; break; }
        }
        if (inAt < 0) return false;
        int outAt = -1;
        var to = Vector2.zero;
        float best = float.MaxValue;
        walked = 0f;
        int start = inward < 0 ? cross : cross - 1;
        for (int k = start; k >= 0 && k < line.Count && walked <= FoldReach; k -= inward)
        {
            if (k != start) walked += (line[k] - line[k + inward]).magnitude;
            if (wall.Inside(line[k]) || wall.Nearest(line[k]) < FoldClear) continue;
            foreach (var m in majors)
            {
                if (!m.way.NearestWithin(line[k], FoldJoin, out float d, out _, out var at) || d >= best || wall.Inside(at) || wall.Nearest(at) < FoldClear) continue;
                bool over = false;
                foreach (var run in wall.runs)
                    foreach (var (p, q) in run.Segments())
                        if (Cross(line[k], at, p, q, out _)) over = true;
                if (over) continue;
                best = d;
                outAt = k;
                to = at;
            }
        }
        if (outAt < 0) return false;
        int lo = Mathf.Min(inAt, outAt), hi = Mathf.Max(inAt, outAt);
        if ((to - line[outAt]).magnitude > s.way.halfWidth + CityLayouts.JoinWithin && lane(CityWork.Line(line[outAt], to)) == null) return false;
        var pieces = new List<CityStreet>();
        foreach (var (from, end) in new[] { (0, lo), (hi, pts.Count - 1) })
        {
            if (end - from < 1) continue;
            var way = new Way { kind = s.way.kind, halfWidth = s.way.halfWidth, grade = s.way.grade, steps = s.way.steps, laid = s.way.laid, hinterland = s.way.hinterland };
            way.points.AddRange(pts.GetRange(from, end - from + 1));
            way.Seal();
            pieces.Add(new CityStreet { name = s.name, kind = s.kind, rank = s.rank, way = way, cut = s.cut, island = s.island, borrowed = s.borrowed, level = s.level, main = s.main });
        }
        int i = plan.streets.IndexOf(s);
        plan.streets.RemoveAt(i);
        plan.streets.InsertRange(i, pieces);
        foreach (var p in plan.plots)
            if (p.street == s) p.street = Nearest(pieces, p.at);
        foreach (var p in plan.open)
            if (p.street == s) p.street = Nearest(pieces, p.at);
        return true;
    }

    static CityStreet Nearest(List<CityStreet> streets, Vector2 p)
    {
        CityStreet near = null;
        float best = float.MaxValue;
        foreach (var s in streets)
        {
            float d = s.way.Nearest(p, out _);
            if (d < best) { best = d; near = s; }
        }
        return near;
    }

    public static int RoadsOutAndBackIn(CityPlan plan) => plan.wall == null || !plan.wall.Stands ? 0 : OutAndBackIn(plan, plan.wall, true).Count;

    internal static List<(List<Built> points, float length, List<Vector2> crossings)> OutAndBackIn(CityPlan plan, CityWall wall, bool atTheRuns)
    {
        var at = new List<Vector2>();
        var half = new List<float>();
        var end = new List<bool>();
        var crossing = new List<bool>();
        var edges = new List<List<int>>();
        int Node(Vector2 p, float h, bool isEnd)
        {
            at.Add(p);
            half.Add(h);
            end.Add(isEnd);
            crossing.Add(false);
            edges.Add(new List<int>());
            return at.Count - 1;
        }
        void Link(int a, int b)
        {
            edges[a].Add(b);
            edges[b].Add(a);
        }
        var atARun = new List<bool>();
        bool CrossesARun(Vector2 a, Vector2 b)
        {
            foreach (var run in wall.runs)
                foreach (var (p, q) in run.Segments())
                    if (Cross(a, b, p, q, out _)) return true;
            return false;
        }
        void Crossing(int n, Vector2 a, Vector2 b)
        {
            bool run = CrossesARun(a, b);
            if (!run && atTheRuns) return;
            crossing[n] = true;
            while (atARun.Count <= n) atARun.Add(false);
            atARun[n] = run;
        }
        foreach (var s in plan.streets)
        {
            if (s.island || s.kind == CityStreetKind.Bridge || s.way.points.Count < 2) continue;
            var along = new List<Vector2>(Along(s.way, Step));
            int last = -1;
            for (int k = 0; k < along.Count; k++)
            {
                if (wall.Inside(along[k]))
                {
                    if (last >= 0) Crossing(last, along[k - 1], along[k]);
                    last = -1;
                    continue;
                }
                int n = Node(along[k], s.way.halfWidth, k == 0 || k == along.Count - 1);
                if (last >= 0) Link(last, n);
                else if (k > 0) Crossing(n, along[k - 1], along[k]);
                last = n;
            }
        }
        int streetNodes = at.Count;
        var cells = new Dictionary<long, List<int>>();
        for (int i = 0; i < streetNodes; i++)
        {
            long key = Key(at[i], Hash);
            if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<int>();
            l.Add(i);
        }
        for (int i = 0; i < streetNodes; i++)
        {
            if (!end[i]) continue;
            int cx = Mathf.FloorToInt(at[i].x / Hash), cy = Mathf.FloorToInt(at[i].y / Hash);
            for (int dy = -2; dy <= 2; dy++)
                for (int dx = -2; dx <= 2; dx++)
                    if (cells.TryGetValue(((long)(cx + dx) << 32) ^ (uint)(cy + dy), out var l))
                        foreach (int j in l)
                            if (j != i && !edges[i].Contains(j) && (at[j] - at[i]).magnitude <= half[i] + half[j] + CityLayouts.JoinWithin) Link(i, j);
        }
        foreach (var a in plan.areas)
        {
            if (wall.Inside(a.at)) continue;
            int n = Node(a.at, 0f, false);
            var rim = a.radius > 0f ? null : new List<Vector2>(AreaPoints(a));
            for (int i = 0; i < streetNodes; i++)
            {
                if (!end[i]) continue;
                float reach = half[i] + CityLayouts.JoinWithin;
                bool on = a.radius > 0f ? (at[i] - a.at).magnitude <= a.radius + reach : rim.Exists(q => (q - at[i]).magnitude <= reach + Step);
                if (on) Link(n, i);
            }
        }
        var gone = new bool[at.Count];
        var degree = new int[at.Count];
        var leaves = new Queue<int>();
        for (int i = 0; i < at.Count; i++)
        {
            degree[i] = edges[i].Count;
            if (degree[i] <= 1 && !crossing[i]) leaves.Enqueue(i);
        }
        while (leaves.Count > 0)
        {
            int i = leaves.Dequeue();
            if (gone[i]) continue;
            gone[i] = true;
            foreach (int j in edges[i])
                if (!gone[j] && --degree[j] <= 1 && !crossing[j]) leaves.Enqueue(j);
        }
        var loops = new List<(List<Built>, float, List<Vector2>)>();
        var seen = new bool[at.Count];
        for (int i = 0; i < at.Count; i++)
        {
            if (gone[i] || seen[i]) continue;
            var part = new List<int>();
            var queue = new Queue<int>();
            queue.Enqueue(i);
            seen[i] = true;
            while (queue.Count > 0)
            {
                int c = queue.Dequeue();
                part.Add(c);
                foreach (int j in edges[c])
                    if (!gone[j] && !seen[j])
                    {
                        seen[j] = true;
                        queue.Enqueue(j);
                    }
            }
            var crossings = new List<Vector2>();
            foreach (int c in part)
                if (crossing[c] && !crossings.Exists(x => (x - at[c]).magnitude <= LoopGatesApart)) crossings.Add(at[c]);
            if (crossings.Count < 2 || !part.Exists(c => crossing[c] && atARun[c])) continue;
            var points = new List<Built>();
            float length = 0f;
            foreach (int c in part)
            {
                if (c >= streetNodes) continue;
                points.Add(new Built(at[c], half[c] + wall.style.Inner + StreetPad));
                length += Step;
            }
            loops.Add((points, length, crossings));
        }
        return loops;
    }

    static int Crossings(CityPlan plan, CityWall wall)
    {
        var crossings = new List<Vector2>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge || s.way.points.Count < 2) continue;
            bool was = false;
            int k = 0;
            foreach (var p in Along(s.way, Step))
            {
                bool inside = wall.Inside(p);
                if (k++ > 0 && inside != was && !crossings.Exists(x => (x - p).magnitude <= LoopGatesApart)) crossings.Add(p);
                was = inside;
            }
        }
        return crossings.Count;
    }

    static void TakeIn(CityPlan plan, HashSet<object> beyond, List<Built> taken)
    {
        if (beyond.Count == 0) return;
        var near = new List<Vector2>();
        foreach (var t in taken) near.Add(t.at);
        var things = Things(plan).FindAll(x => beyond.Contains(x.thing));
        for (bool grew = true; grew;)
        {
            grew = false;
            foreach (var (thing, points) in things)
            {
                if (!beyond.Contains(thing)) continue;
                bool close = false;
                foreach (var p in points)
                {
                    foreach (var q in near)
                        if ((p - q).sqrMagnitude < LoopTakeClose * LoopTakeClose)
                        {
                            close = true;
                            break;
                        }
                    if (close) break;
                }
                if (!close) continue;
                beyond.Remove(thing);
                near.AddRange(points);
                grew = true;
            }
        }
    }

    public static List<CityGate> GatesOffTheMainRoads(CityPlan plan) => plan.wall == null || !plan.wall.Stands ? new List<CityGate>() : plan.wall.gates.FindAll(g => !g.streets.Exists(s => s.rank == RoadRank.Major));

    public static List<(CityStreet street, Vector2 at)> MainRoadsUngated(CityPlan plan)
    {
        var ungated = new List<(CityStreet, Vector2)>();
        if (plan.wall == null || !plan.wall.Stands) return ungated;
        foreach (var s in plan.streets)
        {
            if (s.rank != RoadRank.Major || s.kind == CityStreetKind.Bridge) continue;
            var pts = s.way.points;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                foreach (var run in plan.wall.runs)
                    foreach (var (p, q) in run.Segments())
                        if (Cross(a, b, p, q, out var x) && !plan.wall.gates.Exists(g => g.streets.Contains(s) && Mathf.Abs(Vector2.Dot(x - g.at, g.along)) <= g.width * 0.5f + 0.5f)) ungated.Add((s, x));
            }
        }
        return ungated;
    }

    public static bool LeadsOut(CityWall wall, CityGate g)
    {
        foreach (var s in g.streets)
            foreach (var p in Along(s.way, 2f))
                if (!wall.Inside(p) && wall.Nearest(p) >= LeadsOutLeast) return true;
        return false;
    }

    static float LowestRound(IslandShape shape, Vector2 p, float half)
    {
        float foot = shape.Height(p);
        for (int q = 0; q < 16; q++) foot = Mathf.Min(foot, shape.Height(p + IslandShape.Compass(q * 22.5f) * half));
        return foot;
    }

    public static void OnTheGroundAsLaid(IslandShape shape, CityWall wall)
    {
        if (wall?.style.watchtower == null) return;
        foreach (var t in wall.watchtowers)
        {
            t.foot = Mathf.Min(t.foot, LowestRound(shape, t.at, wall.style.watchWide * 0.5f));
            t.ground = shape.Height(t.at);
        }
    }

    public static int CliffTopsOnTheGroundAsLaid(IslandShape shape, CityPlan plan)
    {
        var wall = plan.wall;
        if (wall == null) return 0;
        float sea = CityShore.Line(shape, plan);
        int moved = 0;
        foreach (var t in wall.towers)
        {
            if (!t.cliffTop) continue;
            float half = t.wide * 0.5f;
            if (SafeFoot(shape, plan, t.at, half, null, sea) && shape.Height(t.at) - LowestRound(shape, t.at, half) < DrumFallMost) continue;
            var end = t.atStart ? t.run.line[0] : t.run.line[t.run.line.Count - 1];
            var none = new Dictionary<long, List<Built>>();
            float best = float.MaxValue, back = -1f, edge = 0f;
            var way = t.facing;
            for (float turn = 0f; turn <= ShoreTurnMost; turn += ShoreTurn)
                foreach (float sign in turn == 0f ? new[] { 1f } : new[] { 1f, -1f })
                {
                    var w = (Vector2)(Quaternion.Euler(0f, 0f, turn * sign) * (Vector3)t.facing);
                    float e = SeaCliffEdge(shape, plan, wall, t.run, end, w, none, sea);
                    if (e < 0f) continue;
                    float b = CliffSetBack(shape, plan, wall.style, end, w, e, null, sea);
                    if (b < 0f) continue;
                    float cost = (e - b) * (1f + ShoreTurnCost * (1f - Mathf.Cos(turn * Mathf.Deg2Rad)));
                    if (cost >= best) continue;
                    best = cost;
                    back = b;
                    edge = e;
                    way = w;
                }
            if (back < 0f) continue;
            var at = end + way * (edge - back);
            t.facing = way;
            float foot = shape.Height(at);
            for (int k = 0; k < 16; k++) foot = Mathf.Min(foot, shape.Height(at + IslandShape.Compass(k * 22.5f) * half));
            t.at = at;
            t.foot = foot;
            t.ground = shape.Height(at);
            t.fromWater = FromWater(shape, at, sea);
            t.stands = shape.GroundAt(at);
            t.overSea = t.ground - sea;
            t.fromEdge = back - half;
            t.fromEnd = (at - end).magnitude;
            moved++;
        }
        return moved;
    }

    static void Watchtowers(IslandShape shape, CityPlan plan, CityWall wall)
    {
        var style = wall.style;
        if (style.watchtower == null) return;
        float half = style.watchWide * 0.5f;
        foreach (var run in wall.runs)
        {
            var at = new List<Vector2>();
            var along = new List<float>();
            var dir = new List<Vector2>();
            var landward = new List<bool>();
            int seg = 0;
            float t0 = 0f;
            foreach (var (a, b) in run.Segments())
            {
                float len = (b - a).magnitude;
                bool land = !run.ToTheShore(seg++);
                if (len < 1e-4f) continue;
                int n = Mathf.Max(1, Mathf.CeilToInt(len / WatchSample));
                for (int k = 0; k < n; k++)
                {
                    at.Add(Vector2.Lerp(a, b, (k + 0.5f) / n));
                    along.Add(t0 + len * (k + 0.5f) / n);
                    dir.Add((b - a) / len);
                    landward.Add(land);
                }
                t0 += len;
            }
            float length = t0;
            bool Strong(int i)
            {
                var p = at[i];
                if (!run.closed && (along[i] < WatchClear + half || along[i] > length - WatchClear - half)) return true;
                foreach (var g in wall.gates)
                    if ((p - g.at).magnitude < g.width * 0.5f + style.pierWide + WatchClear + half) return true;
                foreach (var t in wall.towers)
                    if ((p - t.at).magnitude < t.wide * 0.5f + WatchClear + half) return true;
                foreach (var t in wall.turrets)
                    if ((p - t.at).magnitude < t.wide * 0.5f + WatchClear + half) return true;
                return false;
            }
            bool Clear(int i)
            {
                if (!landward[i]) return false;
                if (CityClear.OnAWay(plan, at[i], half + WatchStreetClear)) return false;
                for (int j = i - 1; j >= 0 && along[i] - along[j] <= WatchStraight; j--)
                    if (Vector2.Angle(dir[i], dir[j]) > WatchBend || !landward[j]) return false;
                for (int j = i + 1; j < at.Count && along[j] - along[i] <= WatchStraight; j++)
                    if (Vector2.Angle(dir[i], dir[j]) > WatchBend || !landward[j]) return false;
                if (along[i] < WatchStraight && !run.closed || along[i] > length - WatchStraight && !run.closed) return false;
                float lo = float.MaxValue, hi = float.MinValue;
                for (int k = 0; k < 8; k++)
                {
                    float h = shape.Height(at[i] + IslandShape.Compass(k * 45f) * (half * 1.41f));
                    lo = Mathf.Min(lo, h);
                    hi = Mathf.Max(hi, h);
                }
                return hi - lo <= WatchFallMost;
            }
            var strong = new bool[at.Count];
            for (int i = 0; i < at.Count; i++) strong[i] = Strong(i);
            for (int a = 0; a < at.Count;)
            {
                if (strong[a]) { a++; continue; }
                int b = a;
                while (b < at.Count && !strong[b]) b++;
                float from = along[a], to = along[b - 1], free = to - from;
                int count = Mathf.Max(0, Mathf.RoundToInt((free + (WatchClear + half) * 2f) / WatchEvery) - 1);
                for (int k = 1; k <= count; k++)
                {
                    float want = from + free * k / (count + 1);
                    int best = -1;
                    float bestOff = float.MaxValue;
                    for (int i = a; i < b; i++)
                    {
                        float off = Mathf.Abs(along[i] - want);
                        if (off <= WatchSearch && off < bestOff && Clear(i) && !wall.watchtowers.Exists(w => (w.at - at[i]).magnitude < WatchEvery * 0.5f))
                        {
                            bestOff = off;
                            best = i;
                        }
                    }
                    if (best < 0) continue;
                    var p = at[best];
                    float foot = LowestRound(shape, p, half);
                    var n = new Vector2(dir[best].y, -dir[best].x);
                    bool outIn = wall.Inside(p + n * 3f), inIn = wall.Inside(p - n * 3f);
                    if (outIn != inIn ? outIn : Vector2.Dot(n, p - plan.market) < 0f) n = -n;
                    wall.watchtowers.Add(new CityWallTower
                    {
                        at = p,
                        facing = n,
                        high = style.watchHigh,
                        wide = style.watchWide,
                        foot = foot,
                        ground = shape.Height(p),
                        stands = shape.GroundAt(p),
                        run = run,
                        fromEnd = run.closed ? -1f : Mathf.Min(along[best], length - along[best]),
                    });
                }
                a = b;
            }
        }
    }

    static Dictionary<long, List<Built>> Line(IslandShape shape, CityPlan plan, CityWall wall, HashSet<object> beyond, float sea, out WallGrid grid, System.Func<Vector2, bool> outer = null, List<Built> taken = null)
    {
        var style = wall.style;
        var built = BuiltGround(plan, style, beyond, outer, out var loose, out var outlying, out var away);
        if (taken != null) built.AddRange(taken);
        grid = new WallGrid(built, loose, Close + 40f);
        float room = style.Inner + style.clear;
        grid.Fill(built, away, room, OutsideRoom(style) + Step);
        built.AddRange(Stubs(grid, plan, loose, outlying, out wall.stubs));
        grid.Fill(built, away, room, OutsideRoom(style) + Step);
        var hash = HashOf(built);
        var against = HashOf(away);
        var outsidePlots = new List<CityPlot>();
        if (beyond != null)
        {
            foreach (var q in plan.plots)
                if (beyond.Contains(q)) outsidePlots.Add(q);
            foreach (var q in plan.open)
                if (beyond.Contains(q)) outsidePlots.Add(q);
        }
        float outsideRoom = OutsideRoom(style);
        bool Fits(Vector2 p)
        {
            if (TooNear(hash, p) || TooNear(against, p)) return false;
            foreach (var q in outsidePlots)
                if ((q.at - p).sqrMagnitude < 2500f && FromPlot(q, p) < outsideRoom) return false;
            return true;
        }
        var loops = grid.Outlines();
        float largest = 0f;
        foreach (var l in loops) largest = Mathf.Max(largest, Area(l));
        foreach (var loop in loops)
        {
            if (Area(loop) < largest * AreaShare) continue;
            var line = Resample(Smooth(loop), Step);
            var normals = Normals(line);
            var off = Follow(shape, line, normals, out var follows);
            var samples = new List<(Vector2 p, bool ok, WallFollows follow)>();
            for (int i = 0; i < line.Count; i++)
            {
                var n = normals[i];
                float o = off[i];
                while (o > 0f && TooNear(against, line[i] + n * o)) o = Mathf.Max(0f, o - PushStep);
                var p = line[i] + n * o;
                float pushed = 0f;
                while (TooNear(hash, p) && pushed < PushMost)
                {
                    pushed += PushStep;
                    p += n * PushStep;
                }
                if (!Fits(p))
                    for (float r = PushStep; r <= FitMost; r += PushStep)
                    {
                        bool found = false;
                        for (int k = 0; k < 32 && !found; k++)
                        {
                            var q = p + IslandShape.Compass(k * 11.25f) * r;
                            if (Fits(q) && (samples.Count == 0 || (q - samples[samples.Count - 1].p).magnitude <= Step * 1.5f))
                            {
                                p = q;
                                found = true;
                            }
                        }
                        if (found) break;
                    }
                bool near = TooNear(hash, p);
                if (near) wall.cut++;
                if (follows[i] == WallFollows.Ridge) wall.ridges++;
                else if (follows[i] == WallFollows.Cliff) wall.cliffs++;
                samples.Add((p, !near && Dry(shape, p, sea) && Landward(shape, p, n, sea) && !NearTheWaterfront(plan, p), follows[i]));
            }
            var bound = new List<Vector2>();
            foreach (var x in samples) bound.Add(x.p);
            wall.bounds.Add(bound);
            Runs(shape, wall, samples, wall.bounds.Count - 1);
        }
        foreach (var x in away)
        {
            long key = Key(x.at, Hash);
            if (!hash.TryGetValue(key, out var l)) hash[key] = l = new List<Built>();
            l.Add(x);
        }
        return hash;
    }

    public static float OutsideRoom(WallStyle style) => style.Outer + OutsideClear;

    static bool Crossed(CityWall wall, object thing)
    {
        float edge = wall.style.Outer + OutsideClear * 0.5f;
        if (thing is CityPlot q)
        {
            foreach (var run in wall.runs)
                foreach (var (a, b) in run.Segments())
                    for (float t = 0f; t < 1f; t += 0.25f)
                    {
                        var p = Vector2.Lerp(a, b, t);
                        if ((p - q.at).sqrMagnitude < 2500f && FromPlot(q, p) < edge) return true;
                    }
            return false;
        }
        foreach (var p in AreaPoints((CityArea)thing))
            if (wall.Nearest(p) < edge) return true;
        return false;
    }

    static List<(object thing, List<Vector2> points)> Things(CityPlan plan)
    {
        var things = new List<(object, List<Vector2>)>();
        foreach (var q in plan.plots) things.Add((q, new List<Vector2>(q.Points(Step))));
        foreach (var q in plan.open) things.Add((q, new List<Vector2>(q.Points(Step))));
        foreach (var a in plan.areas) things.Add((a, new List<Vector2>(AreaPoints(a))));
        return things;
    }

    static float Apart(List<Vector2> a, List<Vector2> b)
    {
        float best = float.MaxValue;
        foreach (var p in a)
            foreach (var q in b) best = Mathf.Min(best, (p - q).sqrMagnitude);
        return Mathf.Sqrt(best);
    }

    static HashSet<object> Beyond(CityPlan plan, CityWall wall, WallGrid grid)
    {
        var beyond = new HashSet<object>();
        if (wall.runs.Count == 0) return beyond;
        grid.Main(MainReach);
        var things = Things(plan);
        var from = new float[things.Count];
        var candidates = new List<int>();
        for (int i = 0; i < things.Count; i++)
        {
            from[i] = float.MaxValue;
            foreach (var p in things[i].points) from[i] = Mathf.Min(from[i], grid.FromMain(p));
            if (from[i] > BeyondReach) candidates.Add(i);
        }
        if (candidates.Count == 0) return beyond;
        float gap = (wall.style.Inner + wall.style.clear) * 2f + StreetPad;
        var parent = new int[candidates.Count];
        for (int i = 0; i < parent.Length; i++) parent[i] = i;
        int Find(int i)
        {
            while (parent[i] != i) i = parent[i] = parent[parent[i]];
            return i;
        }
        for (int i = 0; i < candidates.Count; i++)
            for (int j = i + 1; j < candidates.Count; j++)
                if (Apart(things[candidates[i]].points, things[candidates[j]].points) < Close) parent[Find(i)] = Find(j);
        float hug = wall.style.Inner + wall.style.clear + PushMost + HugSlack;
        var groups = new Dictionary<int, (int all, int hugged)>();
        for (int i = 0; i < candidates.Count; i++)
        {
            float nearest = float.MaxValue;
            foreach (var p in things[candidates[i]].points) nearest = Mathf.Min(nearest, wall.Nearest(p));
            int root = Find(i);
            groups.TryGetValue(root, out var g);
            groups[root] = (g.all + 1, g.hugged + (nearest <= hug ? 1 : 0));
        }
        var taken = new List<int>();
        for (int i = 0; i < candidates.Count; i++)
        {
            var g = groups[Find(i)];
            if (g.hugged >= g.all * HugShare) taken.Add(candidates[i]);
        }
        var isTaken = new bool[things.Count];
        foreach (int i in taken) isTaken[i] = true;
        for (bool grew = true; grew;)
        {
            grew = false;
            for (int i = 0; i < things.Count; i++)
            {
                if (isTaken[i] || from[i] <= 0f) continue;
                foreach (int j in taken)
                    if (Apart(things[i].points, things[j].points) < gap)
                    {
                        isTaken[i] = true;
                        taken.Add(i);
                        grew = true;
                        break;
                    }
            }
        }
        float apart = wall.style.Inner + wall.style.clear + OutsideRoom(wall.style) + CutSlack;
        var roads = new List<(Vector2 at, float reach)>();
        foreach (var s in plan.streets)
            if (!s.island && s.kind != CityStreetKind.Bridge)
                foreach (var p in Along(s.way, Step))
                    if (grid.FromMain(p) <= BeyondReach) roads.Add((p, s.way.halfWidth + StreetPad + apart));
        for (bool back = true; back;)
        {
            back = false;
            for (int i = 0; i < things.Count; i++)
            {
                if (!isTaken[i]) continue;
                foreach (var (at, reach) in roads)
                {
                    if ((things[i].points[0] - at).sqrMagnitude > 10000f) continue;
                    foreach (var p in things[i].points)
                        if ((p - at).sqrMagnitude < reach * reach)
                        {
                            isTaken[i] = false;
                            break;
                        }
                    if (!isTaken[i]) break;
                }
                if (!isTaken[i])
                {
                    back = true;
                    continue;
                }
                for (int j = 0; j < things.Count; j++)
                    if (!isTaken[j] && (things[i].points[0] - things[j].points[0]).sqrMagnitude < 10000f && Apart(things[i].points, things[j].points) < apart)
                    {
                        isTaken[i] = false;
                        back = true;
                        break;
                    }
            }
        }
        for (int i = 0; i < things.Count; i++)
            if (isTaken[i]) beyond.Add(things[i].thing);
        return beyond;
    }

    static void Flanks(IslandShape shape, CityPlan plan, CityWall wall, float sea)
    {
        if (wall.towers.Count <= 2) return;
        var inland = plan.seaward.sqrMagnitude > 1e-6f ? -plan.seaward.normalized : (plan.market - plan.quay).normalized;
        CityWallTower lo = null, hi = null;
        float least = float.MaxValue, most = float.MinValue;
        foreach (var t in wall.towers)
        {
            float a = Vector2.SignedAngle(inland, t.at - plan.market);
            if (a < least)
            {
                least = a;
                lo = t;
            }
            if (a > most)
            {
                most = a;
                hi = t;
            }
        }
        foreach (var t in wall.towers)
            if (t != lo && t != hi)
            {
                wall.seaEnds.Add(t.at);
                var shared = wall.turrets.Find(u => (u.at - t.at).magnitude < wall.style.turretWide * TurretShare);
                var at = shared != null ? (shared.at + t.at) * 0.5f : t.at;
                float foot = shape.Height(at);
                for (int k = 0; k < 16; k++) foot = Mathf.Min(foot, shape.Height(at + IslandShape.Compass(k * 22.5f) * wall.style.turretWide * 0.5f));
                if (shared != null)
                {
                    shared.at = at;
                    shared.facing = (shared.facing + t.facing).normalized;
                    shared.foot = foot;
                    shared.ground = shape.Height(at);
                    shared.fromWater = FromWater(shape, at, sea);
                    shared.carried = Mathf.Max(shared.carried, t.carried);
                    shared.stands = shape.GroundAt(at);
                    continue;
                }
                wall.turrets.Add(new CityWallTower
                {
                    at = at,
                    facing = t.facing,
                    high = wall.style.turretHigh,
                    wide = wall.style.turretWide,
                    foot = foot,
                    ground = t.ground,
                    fromWater = t.fromWater,
                    carried = t.carried,
                    stands = t.stands,
                    run = t.run,
                    atStart = t.atStart,
                    past = t.past,
                });
            }
        wall.towers.RemoveAll(t => t != lo && t != hi);
    }

    public static bool AtATurret(CityWall wall, Vector2 end) => wall.turrets.Exists(t => (t.at - end).magnitude < t.wide * TurretShare);

    public static bool OnTheLandSide(CityWall wall, Vector2 p)
    {
        float best = float.MaxValue;
        bool land = false;
        foreach (var run in wall.runs)
        {
            int k = 0;
            foreach (var (a, b) in run.Segments())
            {
                float d = Segment(p, a, b);
                if (d < best)
                {
                    best = d;
                    land = !run.ToTheShore(k);
                }
                k++;
            }
        }
        return land;
    }

    public static bool LandGate(IslandShape shape, CityPlan plan, CityWall wall, float sea, System.Func<List<Vector2>, CityStreet> lane)
    {
        if (lane == null) return false;
        var inner = new List<(Vector2 at, CityStreet street)>();
        var lines = new Dictionary<CityStreet, List<Vector2>>();
        var paths = new List<Vector2>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            foreach (var p in Along(s.way, Step))
                if (s.island) paths.Add(p);
                else if (wall.Inside(p)) inner.Add((p, s));
        }
        float room = plan.Rules.laneHalf + StreetPad;
        bool Walkable(Vector2 a, Vector2 b, CityWallRun self, int at)
        {
            float len = (b - a).magnitude;
            for (float t = 0f; t <= len; t += 1f)
            {
                var p = Vector2.Lerp(a, b, len > 0f ? t / len : 0f);
                if (Wet(shape, p, sea) || shape.GroundAt(p) == IslandGround.River || shape.GroundAt(p) == IslandGround.Cliff || NearTheWaterfront(plan, p)) return false;
                foreach (var q in plan.plots)
                    if ((q.at - p).sqrMagnitude < 900f && FromPlot(q, p) < room) return false;
                foreach (var q in plan.open)
                    if ((q.at - p).sqrMagnitude < 900f && FromPlot(q, p) < room) return false;
            }
            foreach (var run in wall.runs)
            {
                int k = 0;
                foreach (var (p, q) in run.Segments())
                {
                    if (!(run == self && Mathf.Abs(k - at) <= 2) && Cross(a, b, p, q, out _)) return false;
                    k++;
                }
            }
            return true;
        }
        var choices = new List<(float cost, List<Vector2> line)>();
        foreach (var run in wall.runs)
        {
            int n = run.line.Count, edge = Mathf.RoundToInt(GateFromEnd / Step);
            int first = run.closed ? 0 : run.shoreStart + edge, last = run.closed ? n - 1 : n - 1 - run.shoreEnd - edge;
            for (int i = first; i <= last; i += GateEvery)
            {
                var p = run.line[i];
                var d = run.line[Mathf.Min(n - 1, i + 1)] - run.line[Mathf.Max(0, i - 1)];
                if (d.sqrMagnitude < 1e-6f) continue;
                d = d.normalized;
                var outward = new Vector2(d.y, -d.x);
                if (wall.Inside(p + outward * (wall.style.Outer + 2f))) outward = -outward;
                var inside = p - outward * (wall.style.Inner + room + 1f);
                var outside = p + outward * (wall.style.Outer + room + 1f);
                if (wall.Inside(outside) || !wall.Inside(inside)) continue;
                Vector2 from = default, leg = default;
                float fromLen = GateInReach;
                foreach (var (q, street) in inner)
                {
                    float l = (q - inside).magnitude;
                    if (l >= fromLen) continue;
                    if (!lines.TryGetValue(street, out var streetLine)) lines[street] = streetLine = CityStreetSurface.Line(street);
                    var (onTheStreet, square) = SquareOff(streetLine, street.way.halfWidth, q, inside);
                    if (Walkable(onTheStreet, square, run, i) && Walkable(square, inside, run, i))
                    {
                        fromLen = l;
                        from = onTheStreet;
                        leg = square;
                    }
                }
                if (fromLen >= GateInReach) continue;
                var to = outside + outward * GateOut;
                float toLen = GateOut;
                bool joins = false;
                foreach (var q in paths)
                {
                    float l = (q - outside).magnitude;
                    if (l < GatePathReach && !wall.Inside(q) && Vector2.Dot(q - outside, outward) > 0f && (!joins || l < toLen) && Walkable(outside, q, run, i))
                    {
                        to = q;
                        toLen = l;
                        joins = true;
                    }
                }
                if (!joins && !Walkable(outside, to, run, i)) continue;
                if (!Walkable(inside, outside, run, i)) continue;
                float toward = p.sqrMagnitude > 1e-6f ? Vector2.Dot(outward, -p.normalized) : 0f;
                float steep = 0f;
                var line = new List<Vector2> { from, leg, inside, outside, to };
                for (int k = 1; k < line.Count; k++)
                {
                    float len = (line[k] - line[k - 1]).magnitude;
                    for (float t = 0f; t + 1f <= len; t += 2f)
                    {
                        var a = Vector2.Lerp(line[k - 1], line[k], t / len);
                        var b = Vector2.Lerp(line[k - 1], line[k], Mathf.Min(len, t + 2f) / len);
                        steep = Mathf.Max(steep, Mathf.Abs(shape.Height(b) - shape.Height(a)) / Mathf.Max(0.1f, (b - a).magnitude));
                    }
                }
                float cost = fromLen + toLen + GateTurnCost * (1f - toward) + GateSteepCost * steep;
                choices.Add((cost, line));
            }
        }
        choices.Sort((x, y) => x.cost.CompareTo(y.cost));
        foreach (var (cost, line) in choices)
        {
            var s = lane(line);
            if (s == null) continue;
            wall.landGate = s;
            return true;
        }
        return false;
    }

    static (Vector2 edge, Vector2 square) SquareOff(List<Vector2> line, float half, Vector2 on, Vector2 toward)
    {
        CityStreetSurface.Nearest(line, on, out int seg, out var foot);
        var along = line.Count > 1 ? (line[seg + 1] - line[seg]).normalized : Vector2.right;
        var normal = new Vector2(-along.y, along.x);
        if (Vector2.Dot(toward - foot, normal) < 0f) normal = -normal;
        var edge = foot + normal * half;
        return (edge, edge + normal * GateLeg);
    }

    static void ToTheShore(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, bool atStart, Dictionary<long, List<Built>> hash, float sea)
    {
        int n = run.line.Count, back = Mathf.Min(n - 1, Mathf.RoundToInt(ShoreBack / Step));
        var end = atStart ? run.line[0] : run.line[n - 1];
        var from = atStart ? run.line[back] : run.line[n - 1 - back];
        var on = (end - from).normalized;
        var found = new List<(float cost, float reach, Vector2 way, int steps)>();
        string why = "no water within reach";
        void Search(bool terraces)
        {
            for (float turn = 0f; turn <= ShoreTurnMost; turn += ShoreTurn)
                foreach (float sign in turn == 0f ? new[] { 1f } : new[] { 1f, -1f })
                {
                    var way = (Vector2)(Quaternion.Euler(0f, 0f, turn * sign) * (Vector3)on);
                    float reach = Down(shape, plan, wall, run, end, way, hash, sea, out string stop, out int steps, terraces);
                    if (reach < 0f)
                    {
                        if (!terraces && (turn == 0f || stop.StartsWith("a sea cliff"))) why = stop;
                        continue;
                    }
                    float cost = reach * (1f + ShoreTurnCost * (1f - Mathf.Cos(turn * Mathf.Deg2Rad))) + Oblique(shape, end, way, reach, sea) * ObliqueCost;
                    found.Add((cost, reach, way, steps));
                }
        }
        List<Vector2> Laid((float cost, float reach, Vector2 way, int steps) c, out Vector2 facing)
        {
            facing = c.way;
            float approach = ApproachBack;
            while (approach < ApproachMost && approach < c.reach - Step && FromWater(shape, end + c.way * (c.reach - approach), sea, ApproachBack + ShoreStep) < ApproachBack) approach += ShoreStep;
            var bend = end + c.way * (c.reach - approach);
            float toWater = NearestWater(shape, bend, sea, out var head, ApproachBack * 2f);
            var straight = bend + head * Mathf.Max(0f, toWater - ShoreStep);
            if (c.reach > approach + Step && toWater < ApproachBack * 2f && Clear(shape, plan, bend, straight, hash, sea))
            {
                facing = head;
                return new List<Vector2> { end, bend, straight };
            }
            return new List<Vector2> { end, end + c.way * c.reach };
        }
        List<Vector2> laid = null;
        Vector2 bestWay = default;
        int bestSteps = 0;
        bool Choose()
        {
            found.Sort((a, b) => a.cost.CompareTo(b.cost));
            foreach (var c in found)
            {
                var line = Laid(c, out var facing);
                if (AlongTheShore(shape, line, sea)) continue;
                laid = line;
                bestWay = facing;
                bestSteps = c.steps;
                return true;
            }
            if (found.Count > 0) why = "every way runs along the shore";
            found.Clear();
            return false;
        }
        Search(false);
        bool outlying = false;
        if (!Choose() && !(outlying = NearOutlying(wall, end)) && !JoinsRun(shape, plan, wall, run, end, hash, sea))
        {
            Search(true);
            Choose();
        }
        if (laid == null)
        {
            if (outlying && PastTheOutlying(shape, plan, wall, run, end, hash, sea, out var past, out var ringed, out var ring))
            {
                foreach (var t in ringed)
                {
                    if (t is CityPlot q) wall.outside.Remove(q);
                    else wall.outsideAreas.Remove((CityArea)t);
                    wall.backIn.Add(t);
                }
                if (ringed.Count > 0) wall.bounds.Add(ring);
                float carried = 0f;
                var prev = end;
                foreach (var q in past)
                {
                    Carry(shape, run, atStart, prev, q);
                    carried += (q - prev).magnitude;
                    prev = q;
                }
                NearestWater(shape, prev, sea, out var facing, ApproachBack * 2f);
                if (facing.sqrMagnitude < 1e-6f) facing = (prev - past[Mathf.Max(0, past.Count - 2)]).normalized;
                AddTower(shape, wall, run, atStart, prev, facing, carried, sea, true);
                return;
            }
            if (Join(shape, plan, wall, run, atStart, end, hash, sea)) why = "joins another run";
            else OnTheCliffTop(shape, plan, wall, run, atStart, end, on, hash, sea);
            wall.inland.Add((end, why));
            return;
        }
        float length = 0f;
        for (int k = 1; k < laid.Count; k++)
        {
            Carry(shape, run, atStart, laid[k - 1], laid[k]);
            length += (laid[k] - laid[k - 1]).magnitude;
        }
        AddTower(shape, wall, run, atStart, laid[laid.Count - 1], bestWay, length, sea, false);
        wall.towers[wall.towers.Count - 1].terraces = bestSteps;
    }

    public static bool AlongTheShore(IslandShape shape, List<Vector2> line, float sea)
    {
        for (int k = 1; k < line.Count; k++)
        {
            var a = line[k - 1];
            float len = (line[k] - a).magnitude;
            var d = (line[k] - a) / Mathf.Max(len, 1e-3f);
            for (float t = 0f; t < len; t += 1f)
            {
                var p = a + d * t;
                if (FromWater(shape, p, sea, ShoreClear + 1f) >= ShoreClear) continue;
                if (Mathf.Abs(FromWater(shape, p - d * 0.5f, sea, ShoreClear + 1f) - FromWater(shape, p + d * 0.5f, sea, ShoreClear + 1f)) < ShoreFall) return true;
            }
        }
        return false;
    }

    static void AddTower(IslandShape shape, CityWall wall, CityWallRun run, bool atStart, Vector2 at, Vector2 facing, float carried, float sea, bool past)
    {
        var style = wall.style;
        float foot = shape.Height(at);
        for (int k = 0; k < 16; k++) foot = Mathf.Min(foot, shape.Height(at + IslandShape.Compass(k * 22.5f) * style.towerWide * 0.5f));
        wall.towers.Add(new CityWallTower
        {
            at = at,
            facing = facing,
            high = style.towerHigh,
            wide = style.towerWide,
            foot = foot,
            ground = shape.Height(at),
            fromWater = FromWater(shape, at, sea),
            carried = carried,
            stands = shape.GroundAt(at),
            run = run,
            atStart = atStart,
            past = past,
        });
    }

    static bool OnTheCliffTop(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, bool atStart, Vector2 end, Vector2 on, Dictionary<long, List<Built>> hash, float sea)
    {
        float best = float.MaxValue, bestBack = 0f, bestEdge = 0f;
        Vector2 bestWay = default;
        for (float turn = 0f; turn <= ShoreTurnMost; turn += ShoreTurn)
            foreach (float sign in turn == 0f ? new[] { 1f } : new[] { 1f, -1f })
            {
                var way = (Vector2)(Quaternion.Euler(0f, 0f, turn * sign) * (Vector3)on);
                float edge = SeaCliffEdge(shape, plan, wall, run, end, way, hash, sea);
                if (edge < 0f) continue;
                float back = CliffSetBack(shape, plan, wall.style, end, way, edge, hash, sea);
                if (back < 0f) continue;
                float cost = (edge - back) * (1f + ShoreTurnCost * (1f - Mathf.Cos(turn * Mathf.Deg2Rad)));
                if (cost < best)
                {
                    best = cost;
                    bestBack = back;
                    bestEdge = edge;
                    bestWay = way;
                }
            }
        if (best == float.MaxValue) return false;
        var at = end + bestWay * (bestEdge - bestBack);
        AddTower(shape, wall, run, atStart, at, bestWay, 0f, sea, false);
        var tower = wall.towers[wall.towers.Count - 1];
        tower.cliffTop = true;
        tower.overSea = tower.ground - sea;
        tower.fromEdge = bestBack - tower.wide * 0.5f;
        tower.fromEnd = (at - end).magnitude;
        return true;
    }

    static float SeaCliffEdge(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, Vector2 end, Vector2 way, Dictionary<long, List<Built>> hash, float sea)
    {
        float rise = -1f;
        for (float t = ShoreStep; t <= ShoreReach; t += ShoreStep)
        {
            var p = end + way * t;
            float h = shape.Height(p, out _, out bool lake);
            if (lake) return -1f;
            if (h < sea)
            {
                if (rise < 0f || t - rise > CliffAcross) return -1f;
                float top = shape.Height(end + way * Mathf.Max(0f, rise - ShoreStep));
                return top - sea > RockMost ? rise : -1f;
            }
            var ground = shape.GroundAt(p);
            if (ground == IslandGround.River || TooNear(hash, p) || NearTheWaterfront(plan, p)) return -1f;
            if (wall != null && Crosses(wall, run, end + way * (t - ShoreStep), p)) return -1f;
            if (ground == IslandGround.Cliff)
            {
                if (rise < 0f) rise = t;
            }
            else rise = -1f;
        }
        return -1f;
    }

    static float CliffSetBack(IslandShape shape, CityPlan plan, WallStyle style, Vector2 end, Vector2 way, float edge, Dictionary<long, List<Built>> hash, float sea)
    {
        float half = style.towerWide * 0.5f;
        for (float back = half + CliffBack; back <= half + CliffBackMost && back < edge; back += ShoreStep)
        {
            var at = end + way * (edge - back);
            if (SafeFoot(shape, plan, at, half, hash, sea) && shape.Height(at) - LowestRound(shape, at, half) < DrumFallMost) return back;
        }
        return -1f;
    }

    internal static bool SafeFoot(IslandShape shape, CityPlan plan, Vector2 at, float half, Dictionary<long, List<Built>> hash, float sea)
    {
        if (Wet(shape, at, sea) || shape.GroundAt(at) == IslandGround.Cliff || (hash != null && TooNear(hash, at))) return false;
        for (int k = 0; k < 16; k++)
        {
            var p = at + IslandShape.Compass(k * 22.5f) * (half + CliffBack);
            var ground = shape.GroundAt(p);
            if (Wet(shape, p, sea) || ground == IslandGround.Cliff || ground == IslandGround.River || ground == IslandGround.Road) return false;
        }
        foreach (var s in plan.streets)
            foreach (var q in Along(s.way, Step))
                if ((q - at).sqrMagnitude < Sq(s.way.halfWidth + StreetPad + half)) return false;
        foreach (var q in plan.plots)
            if ((q.at - at).sqrMagnitude < 2500f && FromPlot(q, at) < half + CliffBack) return false;
        foreach (var q in plan.open)
            if ((q.at - at).sqrMagnitude < 2500f && FromPlot(q, at) < half + CliffBack) return false;
        return true;
    }

    static float Sq(float x) => x * x;

    static bool NearOutlying(CityWall wall, Vector2 end)
    {
        foreach (var q in wall.outside)
            if ((q.at - end).sqrMagnitude < PastNear * PastNear) return true;
        return false;
    }

    static bool PastTheOutlying(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun self, Vector2 end, Dictionary<long, List<Built>> hash, float sea, out List<Vector2> way, out List<object> ringed, out List<Vector2> ring)
    {
        var taken = new List<object>();
        way = null;
        ringed = null;
        ring = null;
        for (int pass = 0; pass <= RootPasses; pass++)
        {
            if (!PastOnce(shape, plan, wall, self, end, hash, sea, taken, out way, out ringed, out ring)) return false;
            bool more = false;
            foreach (var t in ringed)
                if (!taken.Contains(t))
                {
                    taken.Add(t);
                    more = true;
                }
            if (!more) return true;
            if (taken.Count > PastTakeMost) return false;
        }
        return false;
    }

    static bool PastOnce(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun self, Vector2 end, Dictionary<long, List<Built>> hash, float sea, List<object> taken, out List<Vector2> way, out List<object> ringed, out List<Vector2> ring)
    {
        way = null;
        ringed = new List<object>();
        ring = null;
        var keep = new List<Built>();
        foreach (var t in taken)
            foreach (var p in t is CityPlot q ? q.Points(Step) : AreaPoints((CityArea)t)) keep.Add(new Built(p, wall.style.Inner + wall.style.clear));
        var kept = HashOf(keep);
        var front = new List<Built>();
        foreach (var e in plan.waterfront)
        {
            foreach (var q in e.line) front.Add(new Built(q, WaterfrontClear));
            foreach (var q in e.edge) front.Add(new Built(q, WaterfrontClear));
        }
        front.Add(new Built(plan.quay, WaterfrontClear));
        var fronts = HashOf(front);
        var lines = new List<Built>();
        foreach (var r in wall.runs)
            foreach (var (a, b) in r.Segments())
            {
                float len = (b - a).magnitude;
                for (float t = 0f; t <= len; t += 1f)
                {
                    var p = Vector2.Lerp(a, b, len > 0f ? t / len : 0f);
                    if (r != self || (p - end).sqrMagnitude > PastFromEnd * PastFromEnd) lines.Add(new Built(p, PastRunClear));
                }
            }
        var runs = HashOf(lines);
        int Ground(Vector2 p)
        {
            float h = shape.Height(p, out _, out bool lake);
            if (lake) return 1;
            if (h < sea) return 2;
            var g = shape.GroundAt(p);
            if (g == IslandGround.River || g == IslandGround.Cliff) return 1;
            if (TooNear(hash, p) || TooNear(kept, p) || TooNear(fronts, p) || TooNear(runs, p)) return 1;
            if (plan.shipyard != null && FromPlot(plan.shipyard, p) < WaterfrontClear) return 1;
            return 0;
        }
        int n = Mathf.CeilToInt(PastReach * 2f / Step) + 1, centre = n / 2;
        var origin = end - Vector2.one * (centre * Step);
        Vector2 At(int c) => origin + new Vector2(c % n, c / n) * Step;
        var kind = new int[n * n];
        for (int c = 0; c < kind.Length; c++) kind[c] = Ground(At(c));
        var water = new float[n * n];
        for (int c = 0; c < water.Length; c++) water[c] = kind[c] == 2 ? 0f : float.MaxValue;
        for (int pass = 0; pass < 2; pass++)
            for (int k = 0; k < n * n; k++)
            {
                int c = pass == 0 ? k : n * n - 1 - k, i = c % n, j = c / n, d = pass == 0 ? -1 : 1;
                foreach (var (di, dj, len) in new[] { (d, 0, 1f), (0, d, 1f), (d, d, 1.4142f), (-d, d, 1.4142f) })
                {
                    int a = i + di, b = j + dj;
                    if (a < 0 || b < 0 || a >= n || b >= n || water[b * n + a] == float.MaxValue) continue;
                    water[c] = Mathf.Min(water[c], water[b * n + a] + len * Step);
                }
            }
        var cost = new float[n * n];
        var from = new int[n * n];
        for (int c = 0; c < cost.Length; c++)
        {
            cost[c] = float.MaxValue;
            from[c] = -1;
        }
        int start = centre * n + centre, goal = -1;
        cost[start] = 0f;
        var open = new List<(float cost, int cell)> { (0f, start) };
        while (open.Count > 0)
        {
            var (here, c) = Pop(open);
            if (here > cost[c]) continue;
            if (kind[c] == 2)
            {
                goal = c;
                break;
            }
            if (here > PastLongest) break;
            int i = c % n, j = c / n;
            for (int dj = -1; dj <= 1; dj++)
                for (int di = -1; di <= 1; di++)
                {
                    if (di == 0 && dj == 0) continue;
                    int a = i + di, b = j + dj;
                    if (a < 0 || b < 0 || a >= n || b >= n) continue;
                    int o = b * n + a;
                    if (kind[o] == 1) continue;
                    float step = Step * (di != 0 && dj != 0 ? 1.4142f : 1f) * (water[o] < ShoreClear ? PastShoreCost : 1f);
                    if (here + step < cost[o])
                    {
                        cost[o] = here + step;
                        from[o] = c;
                        Push(open, (cost[o], o));
                    }
                }
        }
        if (goal < 0) return false;
        var cells = new List<Vector2>();
        for (int c = from[goal]; c >= 0 && c != start; c = from[c]) cells.Add(At(c));
        cells.Reverse();
        if (cells.Count == 0) return false;
        bool Free(Vector2 a, Vector2 b)
        {
            float len = (b - a).magnitude;
            for (float t = 0f; t <= len; t += ShoreStep)
                if (Ground(Vector2.Lerp(a, b, len > 0f ? t / len : 0f)) != 0) return false;
            return true;
        }
        var pulled = new List<Vector2>();
        var at = end;
        int next = 0;
        while (next < cells.Count)
        {
            int far = next;
            for (int k = cells.Count - 1; k > next; k--)
                if (Free(at, cells[k]))
                {
                    far = k;
                    break;
                }
            at = cells[far];
            pulled.Add(at);
            next = far + 1;
        }
        int bendAt = pulled.FindIndex(p => FromWater(shape, p, sea, ApproachBack * 2f) < ApproachBack * 2f);
        if (bendAt >= 0)
        {
            var bend = pulled[bendAt];
            float toWater = NearestWater(shape, bend, sea, out var head, ApproachBack * 2f);
            var straight = bend + head * Mathf.Max(0f, toWater - ShoreStep);
            if (Free(bend, straight))
            {
                pulled.RemoveRange(bendAt + 1, pulled.Count - bendAt - 1);
                if ((straight - bend).magnitude > ShoreStep) pulled.Add(straight);
            }
        }
        var last = pulled[pulled.Count - 1];
        var dir = (last - (pulled.Count > 1 ? pulled[pulled.Count - 2] : end)).normalized;
        while (!Wet(shape, last + dir * ShoreStep, sea) && FromWater(shape, last, sea, 3f) >= ShoreStep && Ground(last + dir * ShoreStep) == 0) last += dir * ShoreStep;
        pulled[pulled.Count - 1] = last;
        ring = new List<Vector2> { end };
        ring.AddRange(pulled);
        foreach (var q in wall.outside)
            if (InRing(ring, q.at)) ringed.Add(q);
        foreach (var a in wall.outsideAreas)
            if (InRing(ring, a.at)) ringed.Add(a);
        way = pulled;
        return true;
    }

    static bool InRing(List<Vector2> l, Vector2 p)
    {
        bool odd = false;
        for (int i = 0, j = l.Count - 1; i < l.Count; j = i++)
            if ((l[i].y > p.y) != (l[j].y > p.y) && p.x < (l[j].x - l[i].x) * (p.y - l[i].y) / (l[j].y - l[i].y) + l[i].x) odd = !odd;
        return odd;
    }

    static void Push(List<(float cost, int cell)> heap, (float cost, int cell) x)
    {
        heap.Add(x);
        int i = heap.Count - 1;
        while (i > 0)
        {
            int up = (i - 1) / 2;
            if (heap[up].cost <= heap[i].cost) break;
            (heap[up], heap[i]) = (heap[i], heap[up]);
            i = up;
        }
    }

    static (float cost, int cell) Pop(List<(float cost, int cell)> heap)
    {
        var top = heap[0];
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);
        int i = 0;
        while (true)
        {
            int l = i * 2 + 1, r = l + 1, least = i;
            if (l < heap.Count && heap[l].cost < heap[least].cost) least = l;
            if (r < heap.Count && heap[r].cost < heap[least].cost) least = r;
            if (least == i) break;
            (heap[least], heap[i]) = (heap[i], heap[least]);
            i = least;
        }
        return top;
    }

    static void Carry(IslandShape shape, CityWallRun run, bool atStart, Vector2 end, Vector2 to)
    {
        var added = new List<Vector2>();
        float reach = (to - end).magnitude;
        var way = (to - end) / Mathf.Max(reach, 1e-4f);
        for (float t = Step; t < reach - Step * 0.5f; t += Step) added.Add(end + way * t);
        added.Add(to);
        foreach (var p in added)
        {
            int k = atStart ? 0 : run.line.Count;
            run.line.Insert(k, p);
            run.foot.Insert(k, shape.Height(p));
            run.follows.Insert(k, WallFollows.Shore);
        }
        if (atStart) run.shoreStart += added.Count;
        else run.shoreEnd += added.Count;
    }

    static bool Clear(IslandShape shape, CityPlan plan, Vector2 a, Vector2 b, Dictionary<long, List<Built>> hash, float sea)
    {
        float len = (b - a).magnitude;
        for (float t = 0f; t <= len; t += ShoreStep)
        {
            var p = Vector2.Lerp(a, b, len > 0f ? t / len : 0f);
            if (TooNear(hash, p) || NearTheWaterfront(plan, p) || Wet(shape, p, sea) || shape.GroundAt(p) == IslandGround.River) return false;
        }
        return true;
    }

    public static float Oblique(IslandShape shape, Vector2 end, Vector2 way, float reach, float sea)
    {
        float back = Mathf.Min(ApproachBack, reach);
        return back - Mathf.Min(back, FromWater(shape, end + way * (reach - back), sea, back + ShoreStep));
    }

    static bool JoinsRun(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, Vector2 end, Dictionary<long, List<Built>> hash, float sea) => JoinTo(shape, plan, wall, run, end, hash, sea, out _);

    static bool Join(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, bool atStart, Vector2 end, Dictionary<long, List<Built>> hash, float sea)
    {
        if (!JoinTo(shape, plan, wall, run, end, hash, sea, out var to)) return false;
        Carry(shape, run, atStart, end, to);
        return true;
    }

    static bool JoinTo(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, Vector2 end, Dictionary<long, List<Built>> hash, float sea, out Vector2 to)
    {
        float nearest = JoinReach;
        to = default;
        foreach (var r in wall.runs)
        {
            if (r == run) continue;
            foreach (var (a, b) in r.Segments())
            {
                var ab = b - a;
                float u = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(end - a, ab) / ab.sqrMagnitude) : 0f;
                var q = a + ab * u;
                float d = (q - end).magnitude;
                if (d < nearest)
                {
                    nearest = d;
                    to = q;
                }
            }
        }
        if (nearest >= JoinReach) return false;
        var way = (to - end) / Mathf.Max(nearest, 1e-4f);
        for (float t = ShoreStep; t < nearest - Step; t += ShoreStep)
            if (TooNear(hash, end + way * t) || !Dry(shape, end + way * t, sea) || NearTheWaterfront(plan, end + way * t)) return false;
        return true;
    }

    static float Down(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, Vector2 end, Vector2 way, Dictionary<long, List<Built>> hash, float sea, out string stop) => Down(shape, plan, wall, run, end, way, hash, sea, out stop, out _, false);

    static float Down(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, Vector2 end, Vector2 way, Dictionary<long, List<Built>> hash, float sea, out string stop, out int steps, bool terraces)
    {
        stop = "";
        steps = 0;
        float cliffTop = -1f, cliffHigh = 0f, above = shape.Height(end);
        for (float t = ShoreStep; t <= ShoreReach; t += ShoreStep)
        {
            var p = end + way * t;
            float h = shape.Height(p, out _, out bool lake);
            if (lake)
            {
                stop = "a lake";
                return -1f;
            }
            if (h < sea)
            {
                if (cliffTop >= 0f && cliffHigh - sea > RockMost)
                {
                    stop = $"a sea cliff {cliffHigh - sea:0} m high";
                    return -1f;
                }
                float dry = t - ShoreStep;
                if (dry < Step)
                {
                    stop = "the waterfront";
                    return -1f;
                }
                return dry;
            }
            var ground = shape.GroundAt(p);
            if (ground == IslandGround.River)
            {
                stop = "a stream";
                return -1f;
            }
            if (TooNear(hash, p))
            {
                stop = "the built ground";
                return -1f;
            }
            if (NearTheWaterfront(plan, p))
            {
                stop = "the waterfront";
                return -1f;
            }
            if (t > ShoreStep && Crosses(wall, run, end + way * (t - ShoreStep), p))
            {
                stop = "another run";
                return -1f;
            }
            if (ground == IslandGround.Cliff)
            {
                float top = cliffTop < 0f ? t : cliffTop;
                if (t - top > CliffAcross)
                {
                    stop = "a cliff";
                    return -1f;
                }
                if (cliffTop < 0f)
                {
                    cliffTop = t;
                    cliffHigh = h;
                }
                cliffHigh = Mathf.Max(cliffHigh, h);
                continue;
            }
            if (cliffTop >= 0f && h > sea + CliffFoot)
            {
                if (!terraces || h >= above - CliffFoot || cliffHigh - h > RockMost)
                {
                    stop = "a cliff";
                    return -1f;
                }
                steps++;
                cliffTop = -1f;
            }
            if (cliffTop < 0f) above = h;
        }
        stop = "no water within reach";
        return -1f;
    }

    static bool Crosses(CityWall wall, CityWallRun self, Vector2 a, Vector2 b)
    {
        foreach (var r in wall.runs)
        {
            if (r == self) continue;
            foreach (var (p, q) in r.Segments())
                if (Cross(a, b, p, q, out _)) return true;
        }
        return false;
    }

    public static bool NearTheWaterfront(CityPlan plan, Vector2 p)
    {
        foreach (var e in plan.waterfront)
        {
            foreach (var q in e.line)
                if ((q - p).sqrMagnitude < WaterfrontClear * WaterfrontClear) return true;
            foreach (var q in e.edge)
                if ((q - p).sqrMagnitude < WaterfrontClear * WaterfrontClear) return true;
        }
        if ((plan.quay - p).sqrMagnitude < WaterfrontClear * WaterfrontClear) return true;
        if (plan.shipyard != null && FromPlot(plan.shipyard, p) < WaterfrontClear) return true;
        return false;
    }

    public static int Suburbs(CityWall wall, CityPlan plan)
    {
        if (!wall.Stands) return 0;
        var lying = new List<CityPlot>();
        foreach (var q in plan.plots)
            if (!wall.outside.Contains(q) && !wall.Inside(q.at) && !NearTheLine(wall, q)) lying.Add(q);
        var group = new int[lying.Count];
        for (int i = 0; i < group.Length; i++) group[i] = i;
        int Root(int i) => group[i] == i ? i : group[i] = Root(group[i]);
        for (int i = 0; i < lying.Count; i++)
            for (int j = i + 1; j < lying.Count; j++)
                if ((lying[i].at - lying[j].at).magnitude <= Close) group[Root(i)] = Root(j);
        var homes = new Dictionary<int, int>();
        for (int i = 0; i < lying.Count; i++)
            if (lying[i].type.role == BuildingRole.House || lying[i].type.role == BuildingRole.PoorHouse)
                homes[Root(i)] = (homes.TryGetValue(Root(i), out int n) ? n : 0) + 1;
        var kept = new List<CityPlot>();
        for (int i = 0; i < lying.Count; i++)
            if (homes.TryGetValue(Root(i), out int n) && n >= SuburbHomes) kept.Add(lying[i]);
        foreach (var q in kept) wall.outside.Add(q);
        foreach (var a in plan.areas)
            if (!wall.outsideAreas.Contains(a) && !wall.Inside(a.at) && kept.Exists(q => (q.at - a.at).magnitude <= Close + Mathf.Max(a.width, a.depth))) wall.outsideAreas.Add(a);
        return kept.Count;
    }

    static bool NearTheLine(CityWall wall, CityPlot plot) => wall.Nearest(plot.at) <= Mathf.Max(plot.width, plot.depth) + wall.style.Inner + wall.style.clear + BeyondReach;

    public static bool Crowds(CityWall wall, CityPlot plot)
    {
        if (!wall.Stands || wall.outside.Contains(plot)) return false;
        if (!wall.Inside(plot.at)) return true;
        float room = wall.style.Inner + wall.style.clear - CrowdSlack, reach = Mathf.Max(plot.width, plot.depth) + room + 2f;
        foreach (var run in wall.runs)
            foreach (var (a, b) in run.Segments())
            {
                float length = (b - a).magnitude;
                int steps = Mathf.Max(1, Mathf.CeilToInt(length / CrowdStep));
                for (int k = 0; k <= steps; k++)
                {
                    var p = Vector2.Lerp(a, b, k / (float)steps);
                    if ((p - plot.at).magnitude <= reach && FromPlot(plot, p) < room) return true;
                }
            }
        return false;
    }

    public static float FromPlot(CityPlot plot, Vector2 p)
    {
        var f = plot.front.sqrMagnitude > 1e-6f ? plot.front.normalized : Vector2.up;
        var side = new Vector2(f.y, -f.x);
        var d = p - plot.at;
        float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, side)) - plot.width * 0.5f), y = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, f)) - plot.depth * 0.5f);
        return Mathf.Sqrt(x * x + y * y);
    }

    public static float FromWater(IslandShape shape, Vector2 p, float sea, float most = ShoreReach) => NearestWater(shape, p, sea, out _, most);

    public static float NearestWater(IslandShape shape, Vector2 p, float sea, out Vector2 way, float most = ShoreReach)
    {
        way = Vector2.zero;
        if (Wet(shape, p, sea)) return 0f;
        for (float r = ShoreStep * 0.5f; r <= most; r += ShoreStep * 0.5f)
        {
            int bearings = Mathf.Clamp(Mathf.CeilToInt(r * 8f), 16, 256);
            for (int k = 0; k < bearings; k++)
            {
                var d = IslandShape.Compass(k * 360f / bearings);
                if (Wet(shape, p + d * r, sea))
                {
                    way = d;
                    return r;
                }
            }
        }
        return float.MaxValue;
    }

    static void Runs(IslandShape shape, CityWall wall, List<(Vector2 p, bool ok, WallFollows follow)> samples, int loop)
    {
        int start = samples.FindIndex(s => !s.ok);
        if (start < 0)
        {
            var whole = new CityWallRun { closed = true, loop = loop };
            foreach (var s in samples) Add(shape, whole, s.p, s.follow);
            wall.runs.Add(whole);
            return;
        }
        CityWallRun run = null;
        for (int i = 1; i <= samples.Count; i++)
        {
            var s = samples[(start + i) % samples.Count];
            if (!s.ok)
            {
                if (run != null && run.Length >= RunLeast) wall.runs.Add(run);
                run = null;
                continue;
            }
            run ??= new CityWallRun { loop = loop };
            Add(shape, run, s.p, s.follow);
        }
        if (run != null && run.Length >= RunLeast) wall.runs.Add(run);
    }

    static void Add(IslandShape shape, CityWallRun run, Vector2 p, WallFollows follow)
    {
        run.line.Add(p);
        run.foot.Add(shape.Height(p));
        run.follows.Add(follow);
    }

    static float Area(List<Vector2> loop)
    {
        float a = 0f;
        for (int i = 0; i < loop.Count; i++)
        {
            var p = loop[i];
            var q = loop[(i + 1) % loop.Count];
            a += p.x * q.y - q.x * p.y;
        }
        return a * 0.5f;
    }

    static List<Vector2> Smooth(List<Vector2> loop)
    {
        var a = new List<Vector2>(loop);
        var b = new List<Vector2>(loop);
        int n = a.Count;
        for (int pass = 0; pass < SmoothPasses; pass++)
        {
            for (int i = 0; i < n; i++) b[i] = a[(i + n - 1) % n] * 0.25f + a[i] * 0.5f + a[(i + 1) % n] * 0.25f;
            (a, b) = (b, a);
        }
        return a;
    }

    static List<Vector2> Resample(List<Vector2> loop, float step)
    {
        var o = new List<Vector2>();
        float carry = 0f;
        for (int i = 0; i < loop.Count; i++)
        {
            var p = loop[i];
            var q = loop[(i + 1) % loop.Count];
            float len = (q - p).magnitude;
            float t = carry;
            while (t < len)
            {
                o.Add(Vector2.Lerp(p, q, t / len));
                t += step;
            }
            carry = t - len;
        }
        return o;
    }

    static List<Vector2> Normals(List<Vector2> line)
    {
        var o = new List<Vector2>();
        int n = line.Count;
        for (int i = 0; i < n; i++)
        {
            var d = line[(i + 2) % n] - line[(i + n - 2) % n];
            d = d.sqrMagnitude > 1e-6f ? d.normalized : Vector2.right;
            o.Add(new Vector2(d.y, -d.x));
        }
        return o;
    }

    static float[] Follow(IslandShape shape, List<Vector2> line, List<Vector2> normals, out WallFollows[] follows)
    {
        int n = line.Count;
        var off = new float[n];
        follows = new WallFollows[n];
        for (int i = 0; i < n; i++)
        {
            follows[i] = WallFollows.Ground;
            var p0 = line[i];
            var dir = normals[i];
            float from = shape.Natural(p0), top = from, at = 0f;
            bool fell = false;
            for (float t = Step; t <= FollowMost; t += Step)
            {
                var p = p0 + dir * t;
                if (shape.GroundAt(p) == IslandGround.Cliff)
                {
                    off[i] = t - Step;
                    follows[i] = WallFollows.Cliff;
                    break;
                }
                float h = shape.Natural(p);
                if (h > top)
                {
                    top = h;
                    at = t;
                    fell = false;
                }
                else if (h < top - 0.3f) fell = true;
            }
            if (follows[i] == WallFollows.Ground && fell && top - from >= RidgeRise)
            {
                off[i] = at;
                follows[i] = WallFollows.Ridge;
            }
        }
        var median = new float[n];
        var window = new List<float>();
        for (int i = 0; i < n; i++)
        {
            window.Clear();
            for (int k = -FollowHalf; k <= FollowHalf; k++) window.Add(off[(i + k + n) % n]);
            window.Sort();
            median[i] = window[FollowHalf];
        }
        var smooth = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = 0f;
            for (int k = -FollowHalf; k <= FollowHalf; k++) t += median[(i + k + n) % n];
            smooth[i] = t / (FollowHalf * 2 + 1);
            if (smooth[i] < Step * 0.5f) follows[i] = WallFollows.Ground;
        }
        return smooth;
    }

    static List<Built> BuiltGround(CityPlan plan, WallStyle style, HashSet<object> beyond, System.Func<Vector2, bool> outer, out List<(CityStreet street, Vector2 at, bool end)> loose, out System.Func<Vector2, bool> outlying, out List<Built> away)
    {
        float pad = style.Inner + style.clear;
        var built = new List<Built>();
        away = new List<Built>();
        var houses = new Dictionary<long, List<Vector2>>();
        var far = new Dictionary<long, List<Vector2>>();
        void Mark(Dictionary<long, List<Vector2>> into, Vector2 p)
        {
            long key = Key(p, Hash);
            if (!into.TryGetValue(key, out var l)) into[key] = l = new List<Vector2>();
            l.Add(p);
        }
        foreach (var (thing, points) in Things(plan))
            foreach (var p in points)
            {
                if (beyond != null && beyond.Contains(thing))
                {
                    Mark(far, p);
                    away.Add(new Built(p, OutsideRoom(style)));
                    continue;
                }
                built.Add(new Built(p, pad));
                Mark(houses, p);
            }
        outlying = p => Among(far, p);
        bool AmongThem(Vector2 p) => Among(houses, p);
        loose = new List<(CityStreet, Vector2, bool)>();
        foreach (var s in plan.streets)
        {
            var along = new List<Vector2>(Along(s.way, Step));
            for (int k = 0; k < along.Count; k++)
            {
                var p = along[k];
                if (!outlying(p) && (AmongThem(p) || !s.island && (outer == null || !outer(p)) && (s.rank != RoadRank.Major || (p - plan.market).magnitude <= plan.radius))) built.Add(new Built(p, s.way.halfWidth + style.Inner + StreetPad));
                else loose.Add((s, p, k == 0 || k == along.Count - 1));
            }
        }
        return built;
    }

    static bool Among(Dictionary<long, List<Vector2>> houses, Vector2 p)
    {
        int cx = Mathf.FloorToInt(p.x / Hash), cy = Mathf.FloorToInt(p.y / Hash), reach = Mathf.CeilToInt(AmongHouses / Hash);
        for (int dy = -reach; dy <= reach; dy++)
            for (int dx = -reach; dx <= reach; dx++)
                if (houses.TryGetValue(((long)(cx + dx) << 32) ^ (uint)(cy + dy), out var l))
                    foreach (var q in l)
                        if ((q - p).sqrMagnitude < AmongHouses * AmongHouses) return true;
        return false;
    }

    static IEnumerable<Vector2> AreaPoints(CityArea a)
    {
        if (a.radius > 0f)
        {
            for (int k = 0; k < 36; k++) yield return a.at + IslandShape.Compass(k * 10f) * a.radius;
            yield break;
        }
        var front = a.front.sqrMagnitude > 1e-6f ? a.front.normalized : Vector2.up;
        var side = new Vector2(front.y, -front.x);
        int nx = Mathf.Max(1, Mathf.CeilToInt(a.width / Step)), ny = Mathf.Max(1, Mathf.CeilToInt(a.depth / Step));
        for (int j = 0; j <= ny; j++)
            for (int i = 0; i <= nx; i++) yield return a.at + side * (a.width * (i / (float)nx - 0.5f)) + front * (a.depth * (j / (float)ny - 0.5f));
    }

    public static IEnumerable<Vector2> Along(Way way, float step)
    {
        var pts = way.points;
        if (pts.Count == 0) yield break;
        yield return new Vector2(pts[0].x, pts[0].z);
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / step));
            for (int i = 1; i <= n; i++) yield return Vector2.Lerp(a, b, i / (float)n);
        }
    }

    static Dictionary<long, List<Built>> HashOf(List<Built> built)
    {
        var hash = new Dictionary<long, List<Built>>();
        foreach (var x in built)
        {
            long key = Key(x.at, Hash);
            if (!hash.TryGetValue(key, out var l)) hash[key] = l = new List<Built>();
            l.Add(x);
        }
        return hash;
    }

    static bool TooNear(Dictionary<long, List<Built>> hash, Vector2 p)
    {
        int cx = Mathf.FloorToInt(p.x / Hash), cy = Mathf.FloorToInt(p.y / Hash);
        for (int dy = -2; dy <= 2; dy++)
            for (int dx = -2; dx <= 2; dx++)
                if (hash.TryGetValue(((long)(cx + dx) << 32) ^ (uint)(cy + dy), out var l))
                    foreach (var x in l)
                        if ((x.at - p).sqrMagnitude < x.pad * x.pad) return true;
        return false;
    }

    public static bool Wet(IslandShape shape, Vector2 p, float sea)
    {
        float h = shape.Height(p, out _, out bool lake);
        return h < sea || lake;
    }

    public static bool Dry(IslandShape shape, Vector2 p, float sea)
    {
        if (Wet(shape, p, sea) || shape.GroundAt(p) == IslandGround.River) return false;
        for (int k = 0; k < 16; k++)
            if (Wet(shape, p + IslandShape.Compass(k * 22.5f) * ShoreClear, sea)) return false;
        for (int k = 0; k < 8; k++)
            if (Wet(shape, p + IslandShape.Compass(k * 45f + 22.5f) * ShoreClear * 0.5f, sea)) return false;
        return true;
    }

    public static bool Landward(IslandShape shape, Vector2 p, Vector2 outward, float sea)
    {
        foreach (float turn in LandwardTurns)
        {
            var d = (Vector2)(Quaternion.Euler(0f, 0f, turn) * (Vector3)outward);
            for (float t = LandwardStep; t <= LandwardReach; t += LandwardStep)
                if (Wet(shape, p + d * t, sea)) return false;
        }
        return true;
    }

    static List<Built> Stubs(WallGrid grid, CityPlan plan, List<(CityStreet street, Vector2 at, bool end)> loose, System.Func<Vector2, bool> outlying, out int enclosed)
    {
        var outside = new List<(CityStreet street, Vector2 at, bool end)>();
        var kept = new List<Built>();
        foreach (var l in loose)
            if (grid.Inside(l.at)) kept.Add(new Built(l.at, l.street.way.halfWidth + StreetPad));
            else outside.Add(l);
        var parent = new int[outside.Count];
        for (int i = 0; i < parent.Length; i++) parent[i] = i;
        int Find(int i)
        {
            while (parent[i] != i) i = parent[i] = parent[parent[i]];
            return i;
        }
        var cells = new Dictionary<long, List<int>>();
        for (int i = 0; i < outside.Count; i++)
        {
            long key = Key(outside[i].at, Step * 2f);
            if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<int>();
            l.Add(i);
        }
        for (int i = 0; i < outside.Count; i++)
        {
            var p = outside[i].at;
            int cx = Mathf.FloorToInt(p.x / (Step * 2f)), cy = Mathf.FloorToInt(p.y / (Step * 2f));
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    if (cells.TryGetValue(((long)(cx + dx) << 32) ^ (uint)(cy + dy), out var l))
                        foreach (int j in l)
                            if ((outside[j].at - p).sqrMagnitude <= Step * Step * 1.6f) parent[Find(i)] = Find(j);
        }
        var leaves = new Dictionary<int, bool>();
        for (int i = 0; i < outside.Count; i++)
        {
            var p = outside[i].at;
            bool far = outside[i].end && grid.FromBuilt(p) > LeaveReach || outlying(p);
            int root = Find(i);
            leaves[root] = (leaves.TryGetValue(root, out bool l) && l) || far;
        }
        enclosed = 0;
        foreach (var kv in leaves)
            if (!kv.Value) enclosed++;
        for (int i = 0; i < outside.Count; i++)
            if (!leaves[Find(i)]) kept.Add(new Built(outside[i].at, outside[i].street.way.halfWidth + StreetPad));
        return kept;
    }

    static Vector2[] GatePiers(CityWall wall, CityGate g) => new[] { g.at + g.along * (g.width * 0.5f + wall.style.pierWide * 0.5f), g.at - g.along * (g.width * 0.5f + wall.style.pierWide * 0.5f) };

    public static void Regate(IslandShape shape, CityPlan plan, CityWall wall)
    {
        foreach (var g in wall.gates)
            foreach (var p in GatePiers(wall, g)) wall.piers.Remove(p);
        wall.gates.Clear();
        Gates(shape, plan, wall);
        foreach (var g in wall.gates) wall.piers.AddRange(GatePiers(wall, g));
    }

    static void Gates(IslandShape shape, CityPlan plan, CityWall wall)
    {
        var crossings = new List<(Vector2 at, Vector2 along, CityStreet street, float half)>();
        foreach (var s in plan.streets)
        {
            var pts = s.way.points;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                foreach (var run in wall.runs)
                    foreach (var (p, q) in run.Segments())
                        if (Cross(a, b, p, q, out var x))
                        {
                            var along = (q - p).normalized;
                            var dir = (b - a).normalized;
                            float sin = Mathf.Max(0.3f, Mathf.Abs(along.x * dir.y - along.y * dir.x));
                            crossings.Add((x, along, s, s.way.halfWidth / sin));
                        }
            }
        }
        crossings.Sort((x, y) => y.street.way.halfWidth.CompareTo(x.street.way.halfWidth));
        foreach (var x in crossings)
        {
            CityGate into = null;
            foreach (var g in wall.gates)
                if (Mathf.Abs(Vector2.Dot(x.at - g.at, g.along)) <= g.width * 0.5f + x.half + wall.style.pierWide * 2f + GateApart && Mathf.Abs(Vector2.Dot(x.at - g.at, g.outward)) < 6f) into = g;
            if (into == null)
            {
                var outward = new Vector2(x.along.y, -x.along.x);
                if (Vector2.Dot(outward, x.at - plan.market) < 0f) outward = -outward;
                var g = new CityGate { at = x.at, along = x.along, outward = outward, width = x.half * 2f, street = x.street };
                g.streets.Add(x.street);
                wall.gates.Add(g);
                continue;
            }
            float lo = Mathf.Min(-into.width * 0.5f, Vector2.Dot(x.at - into.at, into.along) - x.half);
            float hi = Mathf.Max(into.width * 0.5f, Vector2.Dot(x.at - into.at, into.along) + x.half);
            into.at += into.along * ((lo + hi) * 0.5f);
            into.width = hi - lo;
            if (!into.streets.Contains(x.street)) into.streets.Add(x.street);
        }
        foreach (var g in wall.gates)
        {
            g.at = OnTheLine(wall, g.at);
            g.foot = shape.Height(g.at);
        }
    }

    static Vector2 OnTheLine(CityWall wall, Vector2 p)
    {
        float best = float.MaxValue;
        var on = p;
        foreach (var run in wall.runs)
            foreach (var (a, b) in run.Segments())
            {
                var ab = b - a;
                float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
                var q = a + ab * t;
                float d = (q - p).sqrMagnitude;
                if (d < best)
                {
                    best = d;
                    on = q;
                }
            }
        return on;
    }

    public static bool Cross(Vector2 a, Vector2 b, Vector2 p, Vector2 q, out Vector2 at)
    {
        at = default;
        var r = b - a;
        var s = q - p;
        float den = r.x * s.y - r.y * s.x;
        if (Mathf.Abs(den) < 1e-6f) return false;
        float t = ((p.x - a.x) * s.y - (p.y - a.y) * s.x) / den;
        float u = ((p.x - a.x) * r.y - (p.y - a.y) * r.x) / den;
        if (t < 0f || t > 1f || u < 0f || u > 1f) return false;
        at = a + r * t;
        return true;
    }

    public static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
        return (a + ab * t - p).magnitude;
    }

    sealed class WallGrid
    {
        readonly Vector2 origin;
        readonly int nx, ny;
        readonly bool[] inside;
        bool[] closed;
        float[] near, main;

        public WallGrid(List<Built> built, List<(CityStreet street, Vector2 at, bool end)> loose, float margin)
        {
            var lo = new Vector2(float.MaxValue, float.MaxValue);
            var hi = new Vector2(float.MinValue, float.MinValue);
            foreach (var b in built)
            {
                lo = Vector2.Min(lo, b.at);
                hi = Vector2.Max(hi, b.at);
            }
            foreach (var l in loose)
            {
                lo = Vector2.Min(lo, l.at);
                hi = Vector2.Max(hi, l.at);
            }
            origin = lo - Vector2.one * margin;
            nx = Mathf.CeilToInt((hi.x - lo.x + margin * 2f) / Step) + 1;
            ny = Mathf.CeilToInt((hi.y - lo.y + margin * 2f) / Step) + 1;
            inside = new bool[nx * ny];
        }

        bool In(int i, int j) => i >= 0 && j >= 0 && i < nx && j < ny && inside[j * nx + i];

        public float FromBuilt(Vector2 p)
        {
            int i = Mathf.FloorToInt((p.x - origin.x) / Step), j = Mathf.FloorToInt((p.y - origin.y) / Step);
            return i >= 0 && j >= 0 && i < nx && j < ny ? near[j * nx + i] : float.MaxValue;
        }

        public float FromMain(Vector2 p)
        {
            int i = Mathf.FloorToInt((p.x - origin.x) / Step), j = Mathf.FloorToInt((p.y - origin.y) / Step);
            return main != null && i >= 0 && j >= 0 && i < nx && j < ny ? main[j * nx + i] : float.MaxValue;
        }

        public void Main(float reach)
        {
            var outer = new bool[nx * ny];
            for (int k = 0; k < outer.Length; k++) outer[k] = !closed[k];
            var fromOut = Distance(outer);
            var core = new bool[nx * ny];
            for (int k = 0; k < core.Length; k++) core[k] = fromOut[k] > reach;
            var fromCore = Distance(core);
            var opened = new bool[nx * ny];
            for (int k = 0; k < opened.Length; k++) opened[k] = closed[k] && fromCore[k] <= reach;
            var part = new int[nx * ny];
            var sizes = new List<int> { 0 };
            var queue = new Queue<int>();
            for (int k = 0; k < opened.Length; k++)
            {
                if (!opened[k] || part[k] != 0) continue;
                int label = sizes.Count, size = 0;
                part[k] = label;
                queue.Enqueue(k);
                while (queue.Count > 0)
                {
                    int c = queue.Dequeue(), i = c % nx, j = c / nx;
                    size++;
                    foreach (int o in new[] { i > 0 ? c - 1 : -1, i < nx - 1 ? c + 1 : -1, j > 0 ? c - nx : -1, j < ny - 1 ? c + nx : -1 })
                        if (o >= 0 && opened[o] && part[o] == 0)
                        {
                            part[o] = label;
                            queue.Enqueue(o);
                        }
                }
                sizes.Add(size);
            }
            int largest = 0;
            foreach (int z in sizes) largest = Mathf.Max(largest, z);
            for (int k = 0; k < opened.Length; k++) opened[k] = opened[k] && sizes[part[k]] >= largest * MainShare;
            main = Distance(opened);
        }

        public bool Inside(Vector2 p) => In(Mathf.FloorToInt((p.x - origin.x) / Step), Mathf.FloorToInt((p.y - origin.y) / Step));

        bool[] Cover(List<Built> built)
        {
            var seed = new bool[nx * ny];
            foreach (var b in built)
            {
                float fx = (b.at.x - origin.x) / Step - 0.5f, fy = (b.at.y - origin.y) / Step - 0.5f, r = b.pad / Step;
                for (int j = Mathf.Max(0, Mathf.FloorToInt(fy - r)); j <= Mathf.Min(ny - 1, Mathf.CeilToInt(fy + r)); j++)
                    for (int i = Mathf.Max(0, Mathf.FloorToInt(fx - r)); i <= Mathf.Min(nx - 1, Mathf.CeilToInt(fx + r)); i++)
                        if ((i - fx) * (i - fx) + (j - fy) * (j - fy) <= r * r) seed[j * nx + i] = true;
            }
            return seed;
        }

        bool[] Cells(List<Built> built)
        {
            var at = new bool[nx * ny];
            foreach (var b in built)
            {
                int i = Mathf.FloorToInt((b.at.x - origin.x) / Step), j = Mathf.FloorToInt((b.at.y - origin.y) / Step);
                if (i >= 0 && j >= 0 && i < nx && j < ny) at[j * nx + i] = true;
            }
            return at;
        }

        public void Fill(List<Built> built, List<Built> away, float room, float awayRoom)
        {
            var mine = Cover(built);
            var kept = Cover(away);
            near = Distance(mine);
            var seed = new bool[nx * ny];
            for (int k = 0; k < seed.Length; k++) seed[k] = mine[k] || kept[k];
            var all = away.Count > 0 ? Distance(seed) : near;
            var beyond = new bool[nx * ny];
            for (int k = 0; k < beyond.Length; k++) beyond[k] = all[k] > Close;
            var far = Distance(beyond);
            for (int k = 0; k < inside.Length; k++) inside[k] = seed[k] || far[k] > Close;
            var grown = new bool[nx * ny];
            for (int k = 0; k < grown.Length; k++) grown[k] = !(all[k] <= MainClose);
            var shrink = Distance(grown);
            closed = new bool[nx * ny];
            for (int k = 0; k < closed.Length; k++) closed[k] = shrink[k] > MainClose;
            if (away.Count > 0)
            {
                var fromMine = Distance(Cells(built));
                var fromAway = Distance(Cells(away));
                for (int k = 0; k < inside.Length; k++)
                {
                    kept[k] = kept[k] && !mine[k];
                    if (kept[k] || !mine[k] && fromMine[k] - room > fromAway[k] - awayRoom) inside[k] = false;
                }
            }
            var reached = new bool[nx * ny];
            var queue = new Queue<int>();
            void Reach(int i, int j)
            {
                if (i < 0 || j < 0 || i >= nx || j >= ny) return;
                int k = j * nx + i;
                if (reached[k] || inside[k]) return;
                reached[k] = true;
                queue.Enqueue(k);
            }
            for (int i = 0; i < nx; i++)
            {
                Reach(i, 0);
                Reach(i, ny - 1);
            }
            for (int j = 0; j < ny; j++)
            {
                Reach(0, j);
                Reach(nx - 1, j);
            }
            for (int k = 0; k < kept.Length; k++)
                if (kept[k]) Reach(k % nx, k / nx);
            while (queue.Count > 0)
            {
                int k = queue.Dequeue(), i = k % nx, j = k / nx;
                Reach(i + 1, j);
                Reach(i - 1, j);
                Reach(i, j + 1);
                Reach(i, j - 1);
            }
            for (int k = 0; k < inside.Length; k++) inside[k] = !reached[k];
        }

        float[] Distance(bool[] seed)
        {
            float a = Step, b = Step * 1.4142f;
            var d = new float[nx * ny];
            for (int k = 0; k < d.Length; k++) d[k] = seed[k] ? 0f : float.MaxValue * 0.25f;
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                {
                    int k = j * nx + i;
                    float v = d[k];
                    if (i > 0) v = Mathf.Min(v, d[k - 1] + a);
                    if (j > 0)
                    {
                        v = Mathf.Min(v, d[k - nx] + a);
                        if (i > 0) v = Mathf.Min(v, d[k - nx - 1] + b);
                        if (i < nx - 1) v = Mathf.Min(v, d[k - nx + 1] + b);
                    }
                    d[k] = v;
                }
            for (int j = ny - 1; j >= 0; j--)
                for (int i = nx - 1; i >= 0; i--)
                {
                    int k = j * nx + i;
                    float v = d[k];
                    if (i < nx - 1) v = Mathf.Min(v, d[k + 1] + a);
                    if (j < ny - 1)
                    {
                        v = Mathf.Min(v, d[k + nx] + a);
                        if (i < nx - 1) v = Mathf.Min(v, d[k + nx + 1] + b);
                        if (i > 0) v = Mathf.Min(v, d[k + nx - 1] + b);
                    }
                    d[k] = v;
                }
            return d;
        }

        public List<List<Vector2>> Outlines()
        {
            int w = nx + 1;
            var next = new Dictionary<int, List<int>>();
            void Edge(int i0, int j0, int i1, int j1)
            {
                int from = j0 * w + i0;
                if (!next.TryGetValue(from, out var l)) next[from] = l = new List<int>();
                l.Add(j1 * w + i1);
            }
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                {
                    if (!In(i, j)) continue;
                    if (!In(i, j - 1)) Edge(i, j, i + 1, j);
                    if (!In(i + 1, j)) Edge(i + 1, j, i + 1, j + 1);
                    if (!In(i, j + 1)) Edge(i + 1, j + 1, i, j + 1);
                    if (!In(i - 1, j)) Edge(i, j + 1, i, j);
                }
            var loops = new List<List<Vector2>>();
            var starts = new List<int>(next.Keys);
            starts.Sort();
            foreach (int s in starts)
                while (next.TryGetValue(s, out var l) && l.Count > 0)
                {
                    var loop = new List<Vector2>();
                    int at = s;
                    while (next.TryGetValue(at, out var outs) && outs.Count > 0)
                    {
                        loop.Add(origin + new Vector2(at % w, at / w) * Step);
                        int to = outs[outs.Count - 1];
                        outs.RemoveAt(outs.Count - 1);
                        at = to;
                        if (at == s) break;
                    }
                    if (loop.Count > 8) loops.Add(loop);
                }
            return loops;
        }
    }

    static long Key(Vector2 p, float cell) => ((long)Mathf.FloorToInt(p.x / cell) << 32) ^ (uint)Mathf.FloorToInt(p.y / cell);
}
