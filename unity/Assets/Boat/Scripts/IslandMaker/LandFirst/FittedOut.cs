using System.Collections.Generic;
using UnityEngine;

// What a city planned land first still wants before anybody lives in it (#1794), laid on its ground as it lies: the slip and the yard where the ship is ordered, with a lane to it and water out; the quay's wall on both sides of the pier; yards and gardens in the gaps between houses; the names on its signs; how far the sea reaches; how many places it has.
public static class FittedOut
{
    public const float LaneGrade = 0.3f, LaneSteepest = 0.45f, LaneLowest = 0.15f, LaneDry = 0.9f, LaneMost = 260f, PierClear = 9f, YardWithin = 340f, ShoreEvery = 4f, ShoreRound = 16f, YardAtStreet = 4f, MudLowest = -1.3f, MudBeside = 0.2f, HardLeast = 1f, HardMost = 6f, HardEvery = 0.25f, HardLonger = 1.5f, QuayHalf = 24f, QuayEvery = 3f, QuayWide = 5f, QuayTop = 1.35f, QuayPast = 1.2f, QuayBack = 9f, QuayOut = 15f;
    public const float GapEvery = 2f, GapWithin = 18f, GapShare = 0.35f;
    static readonly float[] YardTurns = { 0f, 20f, -20f, 40f, -40f }, YardAfloat = { 0.45f, 0.3f, 0.15f, 0f };
    static readonly Vector2[] Round = { Vector2.up, Vector2.right, Vector2.down, Vector2.left, new(0.7f, 0.7f), new(0.7f, -0.7f), new(-0.7f, 0.7f), new(-0.7f, -0.7f) };
    static readonly (float wide, float deep)[] Gaps = { (12f, 12f), (9f, 10f), (6f, 8f) };

    public static void Finish(IslandShape shape, CityPlan plan, int seed)
    {
        var w = new CityWork(shape, plan, seed);
        Marked(w);
        if (plan.theme.shipyard) Yard(w);
        if (!CityShore.Boards(plan) && !plan.boarded && !plan.lashed) Quay(w);
        Gardens(w);
        CityWords.Sign(w);
        if (plan.wall != null && plan.wall.Stands) CityWords.GateSigns(w);
        shape.worn.round = StreamRound.Of(shape.worn, plan);
        shape.worn.bank = BankAndDitch.Of(shape, plan);
        plan.reach = CityShore.Reach(shape, plan);
        plan.places = new CityPlaces.Said { places = plan.areas.FindAll(a => a.kind == CityPlaces.Kind || a.kind == CityYard.Square).Count };
    }

    static void Marked(CityWork w)
    {
        var plan = w.plan;
        foreach (var s in plan.streets)
            for (int k = 1; k < s.way.points.Count; k++)
                w.Mark(Flat(s.way.points[k - 1]), Flat(s.way.points[k]), s.way.halfWidth + CityPlans.StreetClear, CityWork.Road);
        foreach (var a in plan.areas) w.MarkCircle(a.at, Mathf.Max(a.radius, Mathf.Max(a.width, a.depth) * 0.5f), CityWork.Kept);
        foreach (var p in plan.plots) w.MarkPlot(p);
        w.Mark(plan.quay, plan.anchorage, PierClear, CityWork.Kept);
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static void Yard(CityWork w)
    {
        var plan = w.plan;
        var type = plan.theme.Of(BuildingRole.Shipyard);
        var yard = plan.shipyard is { } afloat && afloat.type.floating ? afloat : OnTheShore(w, type);
        if (yard == null)
        {
            plan.absent.Add($"{type.name}: no shore by the city takes a slip");
            return;
        }
        plan.shipyard = yard;
        yard.zone = type.zone;
        yard.quarter = "works";
        CityYard.KeepRun(w, yard);
        plan.slip = CityYard.Lay(w.shape, plan);
    }

    static CityPlot OnTheShore(CityWork w, BuildingType type)
    {
        var quay = w.plan.quay;
        float wide = type.width + CityPlans.PlotGap, deep = type.depth + CityPlans.PlotGap;
        foreach (var hard in w.plan.hards)
            for (float past = HardLeast; past <= HardMost; past += HardEvery)
                if (Tried(w, type, hard.mid - hard.front * ((hard.deep - deep - HardLonger) * 0.5f + past), hard.front, wide, deep + HardLonger) is { } raised) return raised;
        var spots = new List<(float far, Vector2 at, Vector2 seaward)>();
        for (float x = -YardWithin; x <= YardWithin; x += ShoreEvery)
            for (float y = -YardWithin; y <= YardWithin; y += ShoreEvery)
            {
                var p = quay + new Vector2(x, y);
                if (w.H(p) < Lowest(w) || x * x + y * y > YardWithin * YardWithin || !Seaward(w, p, out var to)) continue;
                spots.Add((new Vector2(x, y).magnitude, p, to));
            }
        spots.Sort((a, b) => a.far != b.far ? a.far.CompareTo(b.far) : a.at.x != b.at.x ? a.at.x.CompareTo(b.at.x) : a.at.y.CompareTo(b.at.y));
        foreach (var (_, shore, seaward) in spots)
            if (Turned(w, type, shore, seaward, wide, deep) is { } yard) return yard;
        return null;
    }

    static CityPlot Turned(CityWork w, BuildingType type, Vector2 shore, Vector2 seaward, float wide, float deep)
    {
        foreach (float turn in YardTurns)
            foreach (float afloat in YardAfloat)
            {
                float a = turn * Mathf.Deg2Rad;
                var to = new Vector2(seaward.x * Mathf.Cos(a) - seaward.y * Mathf.Sin(a), seaward.x * Mathf.Sin(a) + seaward.y * Mathf.Cos(a));
                if (Tried(w, type, shore + to * (deep * (afloat - 0.5f)), -to, wide, deep) is { } yard) return yard;
            }
        return null;
    }

    static CityPlot Tried(CityWork w, BuildingType type, Vector2 at, Vector2 front, float wide, float deep)
    {
        var put = w.Put(type, at, front, wide, deep);
        if (put == null) return null;
        if ((w.plan.boarded ? SlipsOverMud(w, put) : CityYard.Slips(w, put)) && Lane(w, put)) return put;
        w.Unplace(put);
        return null;
    }

    static float Lowest(CityWork w) => w.plan.boarded ? MudLowest : 0f;

    static bool SlipsOverMud(CityWork w, CityPlot p)
    {
        float run = CityYard.Run(CityPlans.Freeboard, p.depth), half = p.BuildingWidth * 0.5f;
        for (float t = p.depth + CityPlans.Cell * 1.5f; t <= run + CityYard.Beyond; t += CityPlans.Cell)
            foreach (float s in new[] { -1f, 0f, 1f })
                if (w.State(CityYard.Head(p) - p.front * t + p.Side * (s * half)) != CityWork.Free) return false;
        return w.H(CityYard.Head(p) - p.front * (run + CityYard.Beyond)) < MudLowest;
    }

    static bool Seaward(CityWork w, Vector2 p, out Vector2 to)
    {
        to = Vector2.zero;
        bool wet = false;
        foreach (var d in Round)
        {
            wet |= w.H(p + d * ShoreEvery, out bool near) < Lowest(w) && !near;
            if (w.H(p + d * ShoreRound, out bool lake) < Lowest(w) && !lake) to += d;
        }
        if (!wet || to.sqrMagnitude < 1f) return false;
        to = to.normalized;
        return true;
    }

    static bool Lane(CityWork w, CityPlot yard)
    {
        var head = CityYard.Head(yard);
        yard.street = w.plan.streets.Find(s => s.kind != CityStreetKind.Bridge && s.way.Nearest(head, out float y) < s.way.halfWidth + YardAtStreet && (w.plan.boarded || Mathf.Abs(y - w.H(head)) < 1f));
        if (yard.street != null) return true;
        var from = head + yard.front * (w.Rules.HalfOf(RoadRank.Minor) + 1f);
        float clear = w.Rules.HalfOf(RoadRank.Minor) + CityPlans.Cell * 0.5f;
        bool Pass(Vector2 p)
        {
            if (w.H(p, out bool lake) < (w.plan.boarded ? MudLowest : LaneLowest) || lake) return false;
            if (w.State(p) == CityWork.Plot || !w.Even(p, Round, LaneGrade * CityPlans.Cell * 2f)) return false;
            foreach (var d in Round)
                if (w.State(p + d * clear) == CityWork.Plot) return false;
            return true;
        }
        var route = w.Route(new List<Vector2> { from }, p => w.State(p) == CityWork.Road, Pass, Mathf.CeilToInt(LaneMost * LaneMost / (CityPlans.Cell * CityPlans.Cell)));
        if (route == null || route.Count < 2) return false;
        CityStreet on = null;
        float best = float.MaxValue;
        foreach (var s in w.plan.streets)
            if (s.kind != CityStreetKind.Bridge && s.way.Nearest(route[^1], out _) is var d && d < best) (best, on) = (d, s);
        if (on == null) return false;
        route.Add(On(on.way, route[^1]));
        var line = Eased(w, route);
        var laid = w.Lay(line, CityStreetKind.Street, RoadRank.Minor, w.Name(1794, "Slip"));
        if (laid == null) return false;
        if (!w.plan.boarded && Steepest(laid.way) > LaneSteepest)
        {
            w.Take(laid);
            return false;
        }
        if (w.plan.boarded) OnBoards(w, laid.way);
        else Dry(laid.way);
        if (!w.plan.boarded) Bed(w.shape, laid);
        yard.street = laid;
        return true;
    }

    static void OnBoards(CityWork w, Way way)
    {
        float deck = way.points[^1].y;
        w.plan.streets.FindAll(s => s.way != way && s.kind != CityStreetKind.Bridge).ForEach(s => deck = s.way.Nearest(Flat(way.points[^1]), out float y) < s.way.halfWidth + 1f ? y : deck);
        for (int k = 0; k < way.points.Count; k++) way.points[k] = new Vector3(way.points[k].x, Mathf.Max(w.H(Flat(way.points[k])) + MudBeside, Mathf.Lerp(CityPlans.Freeboard, deck, k * 0.25f)), way.points[k].z);
        way.Seal();
    }

    static void Dry(Way way)
    {
        for (int k = 0; k < way.points.Count - 1; k++)
            if (way.points[k].y < LaneDry) way.points[k] = new Vector3(way.points[k].x, LaneDry, way.points[k].z);
        way.Seal();
    }

    static Vector2 On(Way way, Vector2 p)
    {
        var best = Flat(way.points[0]);
        for (int k = 1; k < way.points.Count; k++)
        {
            Vector2 a = Flat(way.points[k - 1]), ab = Flat(way.points[k]) - a;
            var q = a + ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            if ((q - p).sqrMagnitude < (best - p).sqrMagnitude) best = q;
        }
        return best;
    }

    static List<Vector2> Eased(CityWork w, List<Vector2> route)
    {
        for (int pass = 0; pass < 6; pass++)
            for (int k = 1; k < route.Count - 1; k++)
            {
                var q = (route[k - 1] + route[k] * 2f + route[k + 1]) * 0.25f;
                if (w.State(q) != CityWork.Plot) route[k] = q;
            }
        var line = new List<Vector2>();
        for (int k = 1; k < route.Count; k++)
        {
            var part = CityWork.Line(route[k - 1], route[k]);
            if (k > 1) part.RemoveAt(0);
            line.AddRange(part);
        }
        return line;
    }

    static float Steepest(Way way)
    {
        float most = 0f;
        for (int k = 1; k < way.points.Count; k++)
            most = Mathf.Max(most, Mathf.Abs(way.points[k].y - way.points[k - 1].y) / Mathf.Max(0.1f, (Flat(way.points[k]) - Flat(way.points[k - 1])).magnitude));
        return most;
    }

    static void Bed(IslandShape shape, CityStreet s)
    {
        var bed = new StreetBed { half = s.way.halfWidth, street = s, under = shape.beds.byTheMetre ? StreetBeds.UnderFlags : StreetBeds.DrawnUnder };
        bed.path.AddRange(s.way.points);
        bed.before.AddRange(bed.path);
        bed.stands = new float[bed.path.Count];
        shape.beds.Add(bed);
    }

    static void Quay(CityWork w)
    {
        var plan = w.plan;
        var along = new Vector2(plan.seaward.y, -plan.seaward.x);
        foreach (int side in new[] { -1, 1 })
        {
            var e = new CityEdge { kind = CityEdgeKind.Quay, top = QuayTop, half = QuayWide * 0.5f };
            for (float t = CityPlans.QuayDepth * 0.5f; t <= QuayHalf; t += QuayEvery)
            {
                if (!Waterline(w, plan.quay + along * (side * t), plan.seaward, out var shore)) break;
                var edge = shore + plan.seaward * QuayPast;
                if (w.State(edge - plan.seaward * QuayWide) == CityWork.Plot || w.H(edge - plan.seaward * QuayWide) > QuayTop + 1f) break;
                e.edge.Add(edge);
                e.line.Add(edge - plan.seaward * (e.half + CityShore.FillPad));
                e.alongs.Add(t - CityPlans.QuayDepth * 0.5f);
                e.heights.Add(QuayTop);
            }
            if (e.edge.Count < 3) continue;
            e.to = e.alongs[^1];
            for (int k = 1; k < e.edge.Count; k += 2)
                if (w.H(e.edge[k] + plan.seaward) < -CityPlans.BerthDepth) e.moorings.Add(e.edge[k] - plan.seaward * 0.6f);
            plan.waterfront.Add(e);
        }
    }

    static bool Waterline(CityWork w, Vector2 at, Vector2 seaward, out Vector2 shore)
    {
        shore = at;
        float before = w.H(at - seaward * QuayBack);
        if (before < 0f) return false;
        for (float t = -QuayBack; t <= QuayOut; t += 0.5f)
        {
            if (w.H(at + seaward * t) >= 0f) continue;
            shore = at + seaward * t;
            return true;
        }
        return false;
    }

    static void Gardens(CityWork w)
    {
        var plan = w.plan;
        if (CityOpen.UsesOf(plan.theme).Length == 0) return;
        var house = plan.theme.Of(BuildingRole.House);
        int most = Mathf.RoundToInt(plan.Houses * GapShare);
        foreach (var s in plan.streets.ToArray())
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            foreach (int side in new[] { -1, 1 })
                for (float t = GapEvery; t < s.Length && plan.open.Count < most; t += GapEvery)
                {
                    var p = CityLines.Along(s.way, t, out var dir);
                    var off = CityLines.Perp(dir) * side;
                    if (Gap(w, house, s, side, p, off) is { } gap) t += gap.width * 0.5f;
                }
        }
    }

    static CityPlot Gap(CityWork w, BuildingType house, CityStreet s, int side, Vector2 on, Vector2 off)
    {
        var plan = w.plan;
        if (plan.plots.FindAll(p => (p.at - on).magnitude < GapWithin + p.width * 0.5f && Vector2.Dot(p.at - on, off) > 0f).Count < 1) return null;
        foreach (var (wide, deep) in Gaps)
        {
            var at = on + off * (s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap + deep * 0.5f);
            var put = w.Put(house, at, -off, wide, deep);
            if (put == null) continue;
            if (plan.furniture.Exists(f => (f.at - at).magnitude < Mathf.Max(wide, deep) * 0.6f && Mathf.Abs(Vector2.Dot(f.at - at, off)) < deep * 0.5f && Mathf.Abs(Vector2.Dot(f.at - at, put.Side)) < wide * 0.5f))
            {
                w.Unplace(put);
                continue;
            }
            (put.street, put.side) = (s, side);
            CityOpen.Open(w, put);
            return put;
        }
        return null;
    }
}
