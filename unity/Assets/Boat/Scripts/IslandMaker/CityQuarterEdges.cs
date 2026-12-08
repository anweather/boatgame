using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The edges between a great city's quarters (C126, chalk's, by its plan rules' CityQuarterLook edge; the user's town design by the five, "edge"; C121's eye-height read: crossing from one quarter to the next nothing said so): where two quarters meet (the line where both quarters' middles are nearest, CityPlans.QuarterAt's own divide), among the houses (within Among of a building) and off every street, square, doorway, mooring, building, the wall and the furniture, on dry ground that is no cliff, a line of the edge's kit pieces a Piece long: the higher-ranked quarter's edge (the quay's and the works' flint yard wall, the market's chalk step, the poor quarter's and the hill's quickset hedge), and the plan rules' edgeStep where the ground steps StepRise or more across the line (a terrace step); where it stands more than StepMost across, the terrace's bank is the edge already and no piece is laid. Each run of pieces of one kind is a CityQuarterEdge; each piece a CityThing in the furniture, which play draws by its kind. Read says, for each street crossing a divide, whether an edge stands beside it.
public sealed class CityQuarterEdge
{
    public string piece, from, to;
    public bool step, mouth;
    public readonly List<Vector2> line = new();

    public float Length => line.Count * CityQuarterEdges.Piece;
}

public static class CityQuarterEdges
{
    public const float Step = 1f, Piece = 2f, RadiusShare = 1.25f, Among = 20f, StreetRoom = 0.6f, Across = 2f, StepRise = 1f, StepMost = 2.5f, Above = 0.6f, CrossReach = 8f, MouthSlide = 6f, MouthOff = 1f;
    public const int LeastPieces = 2;

    public static int Lay(CityWork w)
    {
        var plan = w.plan;
        if (plan.theme == null || !plan.Rules.Edged || w.afloat) return 0;
        var shape = w.shape;
        float line = CityShore.Line(shape, plan);
        var built = plan.plots.Where(CityClear.Drawn).ToList();
        int laid = 0;
        float bank = 0f;
        var qs = plan.quarters;
        for (int i = 0; i < qs.Count; i++)
            for (int j = i + 1; j < qs.Count; j++)
            {
                var a = qs[i];
                var b = qs[j];
                var piece = plan.Rules.EdgeBetween(a.kind, b.kind);
                if (piece == null) continue;
                var mid = (a.at + b.at) * 0.5f;
                var n = (b.at - a.at).normalized;
                var along = new Vector2(-n.y, n.x);
                float reach = plan.radius * RadiusShare;
                var run = new List<(Vector2 at, string piece, Vector2 facing)>();
                (Vector2 at, bool ok, bool step, Vector2 down) last = default;
                bool has = false;
                for (float t = -reach; t <= reach + 1e-3f; t += Step)
                {
                    var p = mid + along * t;
                    var s = Sample(plan, shape, line, built, a, b, p, n, ref bank);
                    if (has && last.ok && s.ok && Free(plan, (last.at + p) * 0.5f))
                    {
                        if (run.Count == 0 || (run[^1].at - (last.at + p) * 0.5f).magnitude >= Piece - 1e-3f)
                        {
                            bool step = (last.step || s.step) && plan.Rules.edgeStep != null;
                            var down = last.step ? last.down : s.down;
                            run.Add(((last.at + p) * 0.5f, step ? plan.Rules.edgeStep : piece, step ? down : n));
                        }
                    }
                    else
                    {
                        laid += Close(plan, a, b, run);
                        run.Clear();
                    }
                    last = (p, s.ok, s.step, s.down);
                    has = true;
                }
                laid += Close(plan, a, b, run);
            }
        laid += Mouths(w, line, built);
        plan.edged = laid;
        plan.edgeBank = bank;
        if (laid > 0) plan.gave.Add($"{laid} pieces of edge between the quarters in {plan.quarterEdges.Count} runs");
        return laid;
    }

    static (bool ok, bool step, Vector2 down) Sample(CityPlan plan, IslandShape shape, float line, List<CityPlot> built, CityQuarter a, CityQuarter b, Vector2 p, Vector2 n, ref float bank)
    {
        float da = (p - a.at).sqrMagnitude;
        foreach (var q in plan.quarters)
            if (q != a && q != b && (p - q.at).sqrMagnitude < da - 1e-3f) return (false, false, default);
        if (!built.Exists(o => (o.Building - p).magnitude <= Among + (o.BuildingWidth + o.BuildingDepth) * 0.5f)) return (false, false, default);
        if (!Free(plan, p)) return (false, false, default);
        float lo = shape.Height(p - n * Across), hi = shape.Height(p + n * Across), rise = Mathf.Abs(hi - lo);
        if (shape.GroundAt(p) == IslandGround.Cliff || rise > StepMost)
        {
            bank += Step;
            return (false, false, default);
        }
        if (shape.Height(p) < line + Above) return (false, false, default);
        return (true, rise >= StepRise, hi < lo ? n : -n);
    }

    static int Mouths(CityWork w, float line, List<CityPlot> built)
    {
        var plan = w.plan;
        int laid = 0;
        foreach (var c in Crossings(plan))
        {
            if (c.Edged || c.street.way.points.Count < 2) continue;
            var d = Direction(c.street, c.at);
            var m = new Vector2(-d.y, d.x);
            float half = c.street.way.halfWidth + StreetRoom + MouthOff;
            foreach (float slide in Slides())
            {
                var at = c.at + d * slide;
                var sides = new List<List<Vector2>>();
                foreach (int side in new[] { 1, -1 })
                {
                    var stub = new List<Vector2>();
                    for (int k = 0; k < LeastPieces; k++) stub.Add(at + m * side * (half + Piece * (k + 0.5f)));
                    if (stub.TrueForAll(p => Stands(plan, w.shape, line, built, p))) sides.Add(stub);
                }
                if (sides.Count == 0) continue;
                foreach (var stub in sides)
                {
                    var edge = new CityQuarterEdge { piece = c.piece, from = c.from.name, to = c.to.name, mouth = true };
                    foreach (var p in stub)
                    {
                        edge.line.Add(p);
                        plan.furniture.Add(new CityThing { kind = c.piece, at = p, facing = d });
                        laid++;
                    }
                    plan.quarterEdges.Add(edge);
                }
                break;
            }
        }
        return laid;
    }

    static IEnumerable<float> Slides()
    {
        yield return 0f;
        for (float s = 1f; s <= MouthSlide + 1e-3f; s += 1f)
        {
            yield return s;
            yield return -s;
        }
    }

    static Vector2 Direction(CityStreet s, Vector2 at)
    {
        var pts = s.way.points;
        float best = float.MaxValue;
        var dir = Vector2.right;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            if ((b - a).sqrMagnitude < 1e-6f) continue;
            float t = Mathf.Clamp01(Vector2.Dot(at - a, b - a) / (b - a).sqrMagnitude);
            float dist = (a + (b - a) * t - at).magnitude;
            if (dist < best)
            {
                best = dist;
                dir = (b - a).normalized;
            }
        }
        return dir;
    }

    static bool Stands(CityPlan plan, IslandShape shape, float line, List<CityPlot> built, Vector2 p) => Free(plan, p) && shape.GroundAt(p) != IslandGround.Cliff && shape.Height(p) >= line + Above && built.Exists(o => (o.Building - p).magnitude <= Among + (o.BuildingWidth + o.BuildingDepth) * 0.5f);

    static bool Free(CityPlan plan, Vector2 p) => !CityClear.InTheSquare(plan, p) && !CityClear.OnAWay(plan, p, StreetRoom) && !CityClear.AtADoor(plan, p) && !CityClear.AtAMooring(plan, p) && !CityClear.InABuilding(plan, p) && !CityClear.AtTheWall(plan, p) && CityClear.ClearOfOthers(plan, p);

    static int Close(CityPlan plan, CityQuarter a, CityQuarter b, List<(Vector2 at, string piece, Vector2 facing)> run)
    {
        int laid = 0;
        int k = 0;
        while (k < run.Count)
        {
            int e = k;
            while (e + 1 < run.Count && run[e + 1].piece == run[k].piece) e++;
            if (e - k + 1 >= LeastPieces)
            {
                var edge = new CityQuarterEdge { piece = run[k].piece, from = a.name, to = b.name, step = run[k].piece == plan.Rules.edgeStep && run[k].piece != plan.Rules.EdgeBetween(a.kind, b.kind) };
                for (int m = k; m <= e; m++)
                {
                    edge.line.Add(run[m].at);
                    plan.furniture.Add(new CityThing { kind = run[m].piece, at = run[m].at, facing = run[m].facing });
                    laid++;
                }
                plan.quarterEdges.Add(edge);
            }
            k = e + 1;
        }
        return laid;
    }

    public static bool IsPiece(CityPlan plan, string kind) => kind == plan.Rules.edgeStep || plan.Rules.quarters.Any(q => q.edge == kind);

    public sealed class Crossing
    {
        public CityStreet street;
        public CityQuarter from, to;
        public Vector2 at;
        public string piece;
        public float nearest;
        public bool Edged => nearest <= CrossReach;
    }

    public static List<Crossing> Crossings(CityPlan plan)
    {
        var all = new List<Crossing>();
        if (plan.theme == null || !plan.Rules.Edged) return all;
        var pieces = plan.furniture.Where(f => IsPiece(plan, f.kind)).ToList();
        foreach (var s in plan.streets)
        {
            if (s.way.points.Count < 2 || s.kind == CityStreetKind.Bridge) continue;
            var pts = s.way.points;
            for (int k = 1; k < pts.Count; k++)
            {
                var p0 = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var p1 = new Vector2(pts[k].x, pts[k].z);
                var q0 = CityPlans.QuarterAt(plan, p0);
                var q1 = CityPlans.QuarterAt(plan, p1);
                if (q0 == null || q1 == null || q0 == q1) continue;
                var piece = plan.Rules.EdgeBetween(q0.kind, q1.kind);
                if (piece == null) continue;
                var n = (q1.at - q0.at).normalized;
                var mid = (q0.at + q1.at) * 0.5f;
                float d0 = Vector2.Dot(p0 - mid, n), d1 = Vector2.Dot(p1 - mid, n);
                var at = Mathf.Abs(d1 - d0) < 1e-5f ? (p0 + p1) * 0.5f : Vector2.Lerp(p0, p1, Mathf.Clamp01(-d0 / (d1 - d0)));
                if (CityClear.InTheSquare(plan, at)) continue;
                if ((at - plan.market).magnitude > plan.radius) continue;
                float nearest = float.MaxValue;
                foreach (var f in pieces) nearest = Mathf.Min(nearest, (f.at - at).magnitude - s.way.halfWidth);
                all.Add(new Crossing { street = s, from = q0, to = q1, at = at, piece = piece, nearest = nearest });
            }
        }
        return all;
    }
}
