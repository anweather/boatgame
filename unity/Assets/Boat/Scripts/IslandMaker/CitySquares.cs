using System.Collections.Generic;
using UnityEngine;

// A city's squares where its streets meet (C112, the user on Tonos's market: the roads all collide in the middle, "pretty terrible"; lay it as European city maps do): for a city whose plan rules ask for them (CityPlanRules.squareArms, squareRank, squareArm), wherever that many arms of streets of that rank or above meet off the market a square opens (a place of use Sarsen, sized by its arms, never as great as the market), with a standing sarsen at its middle; every street that runs into a square or the market ends on its edge, never through it (Cut), the square joining them as the market does; and the plots round its edge are its shops and works, a house there trading plots with a shop or works farther off (Front).
public static class CitySquares
{
    public const string Stone = "sarsen";
    public const int MostPasses = 4;
    public const float GreatestShare = 0.8f, WellOut = 0.4f, LeastPiece = 2f, FrontReach = 6f, SwapWithin = 400f;

    public static bool IsSquare(CityArea a) => CityPlaces.IsPlace(a) && a.use == CityPlaces.Sarsen;

    public static List<CityStreet> Streets(CityPlan plan) => plan.streets.FindAll(s => s.rank <= plan.Rules.squareRank && s.kind != CityStreetKind.Bridge && s.way.points.Count > 1);

    public static List<CityPlaces.Meeting> Find(CityPlan plan) => plan.Rules.Squares ? CityPlaces.Find(plan, Streets(plan)).FindAll(m => m.arms.Count >= plan.Rules.squareArms) : new List<CityPlaces.Meeting>();

    public static float Most(CityPlan plan) => Mathf.Min(CityPlaces.MostRadius, plan.marketRadius * GreatestShare);

    public static float RadiusFor(CityPlan plan, CityPlaces.Meeting m) => Mathf.Min(Mathf.Max(CityPlaces.RadiusFor(m), m.arms.Count * plan.Rules.squareArm), Most(plan));

    public static CityArea At(CityPlan plan, Vector2 p) => plan.areas.Find(a => IsSquare(a) && (a.at - p).magnitude <= a.radius);

    public static List<(Vector2 at, float radius)> Discs(CityPlan plan)
    {
        var discs = new List<(Vector2, float)>();
        if (!plan.Rules.Squares) return discs;
        discs.Add((plan.market, plan.marketRadius));
        foreach (var a in plan.areas)
            if (IsSquare(a)) discs.Add((a.at, a.radius));
        return discs;
    }

    public static bool OnADisc(CityPlan plan, Vector2 p, float reach)
    {
        foreach (var (at, r) in Discs(plan))
            if ((p - at).magnitude <= r + reach) return true;
        return false;
    }

    public static bool Trades(CityPlot p) => p.type.workshop;

    public static List<CityPlot> Fronting(CityPlan plan)
    {
        var found = new List<CityPlot>();
        foreach (var a in plan.areas)
            if (IsSquare(a))
                foreach (var p in plan.plots)
                    if (!found.Contains(p) && (CityPlans.Home(p) || Trades(p)) && CityPlaces.RectOff(p.at, p.front, p.width, p.depth, a.at) <= a.radius + FrontReach) found.Add(p);
        return found;
    }

    public static int Front(CityWork w)
    {
        var plan = w.plan;
        var fronting = Fronting(plan);
        var homes = fronting.FindAll(CityPlans.Home);
        var trades = plan.plots.FindAll(p => Trades(p) && !fronting.Contains(p));
        int swapped = 0;
        foreach (var home in homes)
        {
            int pick = -1;
            for (int k = 0; k < trades.Count; k++)
                if ((trades[k].at - home.at).magnitude <= SwapWithin && Fits(trades[k].type, home) && Fits(home.type, trades[k]) && (pick < 0 || (trades[k].at - home.at).sqrMagnitude < (trades[pick].at - home.at).sqrMagnitude)) pick = k;
            if (pick < 0) continue;
            var trade = trades[pick];
            trades.RemoveAt(pick);
            Swap(w, home, trade);
            swapped++;
        }
        if (swapped > 0) plan.gave.Add($"{swapped} shops and works traded plots with houses so they front the squares");
        return swapped;
    }

    static bool Fits(BuildingType type, CityPlot p) => type.width <= p.width + 0.01f && type.depth <= p.depth + 0.01f;

    static void Swap(CityWork w, CityPlot a, CityPlot b)
    {
        w.Unplace(a);
        w.Unplace(b);
        (a.at, b.at) = (b.at, a.at);
        (a.front, b.front) = (b.front, a.front);
        (a.width, b.width) = (b.width, a.width);
        (a.depth, b.depth) = (b.depth, a.depth);
        (a.floor, b.floor) = (b.floor, a.floor);
        (a.street, b.street) = (b.street, a.street);
        (a.side, b.side) = (b.side, a.side);
        (a.quarter, b.quarter) = (b.quarter, a.quarter);
        (a.byYard, b.byYard) = (b.byYard, a.byYard);
        w.MarkPlot(a);
        w.MarkPlot(b);
        w.plan.plots.Add(a);
        w.plan.plots.Add(b);
    }

    public static void Reserve(CityWork w)
    {
        var plan = w.plan;
        foreach (var m in Find(plan))
            if (!m.atMarket) w.MarkCircle(m.at, RadiusFor(plan, m), CityWork.Kept);
    }

    public static int Lay(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Squares) return 0;
        plan.places ??= new CityPlaces.Said();
        int laid = 0;
        foreach (var m in Find(plan))
        {
            if (m.atMarket || (m.at - plan.market).magnitude < plan.marketRadius) continue;
            var held = At(plan, m.at);
            float r = RadiusFor(plan, m);
            if (held != null && held.radius + 0.01f >= r) continue;
            var old = held ?? CityPlaces.PlaceAt(plan, m.at);
            string name = null;
            var at = m.at;
            if (old != null)
            {
                plan.areas.Remove(old);
                plan.places.places--;
                name = CityPlaces.Renamed(old.name, CityPlaces.WordOf(CityPlaces.Sarsen));
                at = old.at;
            }
            CityPlaces.Put(w, plan.places, m, at, r, CityPlaces.Sarsen, name);
            laid++;
        }
        return laid;
    }

    public static int Cut(CityWork w)
    {
        var plan = w.plan;
        var discs = Discs(plan);
        if (discs.Count == 0) return 0;
        int cut = 0;
        for (int i = 0; i < plan.streets.Count; i++)
        {
            var s = plan.streets[i];
            if (s.kind == CityStreetKind.Bridge || s.island || s.way.points.Count < 2) continue;
            var pieces = Outside(s.way.points, discs);
            if (pieces == null) continue;
            plan.streets.RemoveAt(i);
            var made = new List<CityStreet>();
            foreach (var piece in pieces)
            {
                var way = new Way { kind = s.way.kind, halfWidth = s.way.halfWidth, grade = s.way.grade, steps = s.way.steps, laid = s.way.laid, hinterland = s.way.hinterland };
                way.points.AddRange(piece);
                way.Seal();
                made.Add(new CityStreet { name = s.name, kind = s.kind, rank = s.rank, way = way, cut = s.cut, island = s.island, borrowed = s.borrowed, level = s.level });
            }
            plan.streets.InsertRange(i, made);
            Moved(w, s, made);
            i += made.Count - 1;
            cut++;
        }
        return cut;
    }

    static void Moved(CityWork w, CityStreet from, List<CityStreet> to)
    {
        var plan = w.plan;
        CityStreet Nearest(Vector2 p)
        {
            CityStreet best = null;
            float least = float.MaxValue;
            foreach (var s in to)
            {
                float d = s.way.Nearest(p, out _);
                if (d < least)
                {
                    least = d;
                    best = s;
                }
            }
            return best;
        }
        foreach (var p in plan.plots)
            if (p.street == from) p.street = Nearest(p.at);
        foreach (var p in plan.open)
            if (p.street == from) p.street = Nearest(p.at);
        foreach (var e in plan.waterfront)
            if (e.street == from) e.street = Nearest(e.line.Count > 0 ? e.line[0] : plan.quay);
        if (w.joining.Remove(from)) foreach (var s in to) w.joining.Add(s);
    }

    static List<List<Vector3>> Outside(List<Vector3> points, List<(Vector2 at, float radius)> discs)
    {
        bool In(Vector2 p)
        {
            foreach (var (at, r) in discs)
                if ((p - at).sqrMagnitude < r * r) return true;
            return false;
        }
        var pieces = new List<List<Vector3>>();
        var piece = new List<Vector3>();
        bool touched = false;
        void Close()
        {
            if (piece.Count >= 2 && Flat(piece) >= LeastPiece) pieces.Add(piece);
            piece = new List<Vector3>();
        }
        for (int k = 1; k < points.Count; k++)
        {
            var a = points[k - 1];
            var b = points[k];
            var a2 = new Vector2(a.x, a.z);
            var b2 = new Vector2(b.x, b.z);
            var ts = new List<float> { 0f, 1f };
            foreach (var (at, r) in discs)
                foreach (float t in Crossings(a2, b2, at, r)) ts.Add(t);
            ts.Sort();
            for (int j = 1; j < ts.Count; j++)
            {
                float t0 = ts[j - 1], t1 = ts[j];
                if (t1 - t0 < 1e-5f) continue;
                if (In(Vector2.Lerp(a2, b2, (t0 + t1) * 0.5f)))
                {
                    touched = true;
                    Close();
                    continue;
                }
                var p0 = Vector3.Lerp(a, b, t0);
                if (piece.Count == 0 || (piece[piece.Count - 1] - p0).sqrMagnitude > 1e-8f) piece.Add(p0);
                piece.Add(Vector3.Lerp(a, b, t1));
            }
        }
        Close();
        return touched ? pieces : null;
    }

    static float Flat(List<Vector3> line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Count; k++) sum += new Vector2(line[k].x - line[k - 1].x, line[k].z - line[k - 1].z).magnitude;
        return sum;
    }

    static IEnumerable<float> Crossings(Vector2 a, Vector2 b, Vector2 c, float r)
    {
        var d = b - a;
        var f = a - c;
        float qa = Vector2.Dot(d, d), qb = 2f * Vector2.Dot(f, d), qc = Vector2.Dot(f, f) - r * r;
        if (qa < 1e-8f) yield break;
        float disc = qb * qb - 4f * qa * qc;
        if (disc <= 0f) yield break;
        float root = Mathf.Sqrt(disc);
        float t0 = (-qb - root) / (2f * qa), t1 = (-qb + root) / (2f * qa);
        if (t0 > 0f && t0 < 1f) yield return t0;
        if (t1 > 0f && t1 < 1f) yield return t1;
    }
}
