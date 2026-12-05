using System.Collections.Generic;
using UnityEngine;

// A city's squares where its streets meet (C112, the user on Tonos's market: the roads all collide in the middle, "pretty terrible"; lay it as European city maps do): for a city whose plan rules ask for them (CityPlanRules.squareArms, squareRank, squareArm), wherever that many arms of streets of that rank or above meet off the market a square opens (a place of use Sarsen, sized by its arms, never as great as the market), with a standing sarsen at its middle (and, C115, where a cut leaves two streets crossing outside every square, a square at the crossing: Crossed); every street that runs into a square or the market ends on its edge, never through it, the island's own main street from the landing too, its way in the island's ground kept whole and raised with its pieces, and to the shore's line within a square (Raised, C115), and a small square whose middle a square covers, or that stands on no street once the cuts are done, is taken up (Covered) (Cut: two pieces of one street that would lie on one another kept as the longer, Apart, but the island's own way's, whose switchbacks lie by one another as they are), the square joining them as the market does and fronting the plots on its edge (Fronts); and the plots round its edge are its shops and works, a house there trading plots with a shop or works farther off (Front) and, where the plan rules say (edgeTrades, C114), every home still on its edge made the kit's workshop (Trade); a square is no wider than keeps its ground within the rules' squareRise (Fitted, down to what its roads ask) and its ground is levelled at one height, its top (Level: the middle of the most of its ground that lies within squareRise of one height; StreetBeds.Level).
public static class CitySquares
{
    public const string Stone = "sarsen", CornerSign = "street corner";
    public const int MostPasses = 4;
    public const float FitStep = 1f, SpreadEvery = 2f;
    public const float GreatestShare = 0.8f, WellOut = 0.4f, ApartFromEnds = 3f, LeastPiece = 2f, FrontReach = 6f, SwapWithin = 400f;

    public static bool IsSquare(CityArea a) => CityPlaces.IsPlace(a) && a.use == CityPlaces.Sarsen;

    public static List<CityStreet> Streets(CityPlan plan) => plan.streets.FindAll(s => s.rank <= plan.Rules.squareRank && s.kind != CityStreetKind.Bridge && s.way.points.Count > 1);

    public static List<CityPlaces.Meeting> Find(CityPlan plan) => plan.Rules.Squares ? CityPlaces.Find(plan, Streets(plan)).FindAll(m => m.arms.Count >= plan.Rules.squareArms) : new List<CityPlaces.Meeting>();

    public static float Most(CityPlan plan) => Mathf.Min(CityPlaces.MostRadius, plan.marketRadius * GreatestShare);

    public static float RadiusFor(CityPlan plan, CityPlaces.Meeting m) => Mathf.Min(Mathf.Max(CityPlaces.RadiusFor(m), m.arms.Count * plan.Rules.squareArm), Most(plan));

    public static float Fitted(CityWork w, CityPlaces.Meeting m)
    {
        float r = RadiusFor(w.plan, m), least = Mathf.Min(r, CityPlaces.RadiusFor(m)), rise = w.plan.Rules.squareRise;
        if (rise <= 0f) return r;
        while (r - FitStep >= least && Spread(w.H, m.at, r) > rise) r -= FitStep;
        return r;
    }

    public static float Spread(System.Func<Vector2, float> ground, Vector2 at, float radius)
    {
        float lo = float.MaxValue, hi = float.MinValue;
        for (float z = -radius; z <= radius + 1e-3f; z += SpreadEvery)
            for (float x = -radius; x <= radius + 1e-3f; x += SpreadEvery)
            {
                if (x * x + z * z > radius * radius) continue;
                float h = ground(at + new Vector2(x, z));
                lo = Mathf.Min(lo, h);
                hi = Mathf.Max(hi, h);
            }
        return hi - lo;
    }

    public static float Level(System.Func<Vector2, float> ground, Vector2 at, float radius, float rise)
    {
        var heights = new List<float>();
        for (float z = -radius; z <= radius + 1e-3f; z += SpreadEvery)
            for (float x = -radius; x <= radius + 1e-3f; x += SpreadEvery)
                if (x * x + z * z <= radius * radius) heights.Add(ground(at + new Vector2(x, z)));
        heights.Sort();
        int from = 0, bestFrom = 0, bestTo = 0;
        for (int to = 0; to < heights.Count; to++)
        {
            while (heights[to] - heights[from] > 2f * rise) from++;
            if (to - from > bestTo - bestFrom) (bestFrom, bestTo) = (from, to);
        }
        return heights[(bestFrom + bestTo) / 2];
    }

    public static int Trade(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.edgeTrades) return 0;
        var type = System.Array.Find(plan.theme.buildings, b => b.workshop);
        if (type == null) return 0;
        int traded = 0;
        foreach (var p in Fronting(plan))
        {
            if (!CityPlans.Home(p) || !Fits(type, p)) continue;
            p.type = type;
            p.zone = type.zone;
            p.standing = Standing.Middle;
            p.form = -1;
            p.mirrored = false;
            p.fallback = false;
            p.byYard = false;
            traded++;
        }
        if (traded > 0) plan.gave.Add($"{traded} homes on the squares' edges made workshops");
        return traded;
    }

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

    public static bool Fronts(CityPlan plan, Vector2 front, RoadRank most)
    {
        foreach (var a in plan.areas)
            if (IsSquare(a) && (front - a.at).magnitude <= a.radius + CityLayouts.FrontWithin && plan.streets.Exists(s => s.rank <= most && s.way.Nearest(a.at, out _) <= a.radius + s.way.halfWidth + CityLayouts.JoinWithin)) return true;
        return false;
    }

    public static int Front(CityWork w)
    {
        var plan = w.plan;
        var fronting = Fronting(plan);
        var homes = fronting.FindAll(CityPlans.Home);
        var trades = plan.plots.FindAll(p => Trades(p) && !fronting.Contains(p) && !CityLayouts.RowMate(plan, p));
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
        (a.row, b.row) = (b.row, a.row);
        w.MarkPlot(a);
        w.MarkPlot(b);
        w.plan.plots.Add(a);
        w.plan.plots.Add(b);
    }

    public static void Reserve(CityWork w)
    {
        var plan = w.plan;
        foreach (var m in Find(plan))
            if (!m.atMarket) w.MarkCircle(m.at, Fitted(w, m), CityWork.Kept);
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
            float r = Fitted(w, m);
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

    public static int Crossed(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Squares) return 0;
        plan.places ??= new CityPlaces.Said();
        var streets = Streets(plan);
        var lines = streets.ConvertAll(CityStreetSurface.Line);
        int laid = 0;
        for (int i = 0; i < lines.Count; i++)
            for (int j = i + 1; j < lines.Count; j++)
                foreach (var (at, _) in CityStreetSurface.Crossings(lines[i], lines[j]))
                {
                    if (OnADisc(plan, at, 0f)) continue;
                    var m = CityPlaces.MeetingAt(streets, at);
                    var old = CityPlaces.PlaceAt(plan, at);
                    string name = null;
                    if (old != null)
                    {
                        plan.areas.Remove(old);
                        plan.places.places--;
                        name = CityPlaces.Renamed(old.name, CityPlaces.WordOf(CityPlaces.Sarsen));
                    }
                    CityPlaces.Put(w, plan.places, m, at, Fitted(w, m), CityPlaces.Sarsen, name);
                    laid++;
                }
        return laid;
    }

    public static int Covered(CityPlan plan) => plan.areas.RemoveAll(a => (a.kind == CityJoins.Joint || a.kind == CityJoins.LaneJoint) && (plan.areas.Exists(q => IsSquare(q) && (a.at - q.at).magnitude < q.radius) || !plan.streets.Exists(s => s.way.Nearest(a.at, out _) <= a.radius + s.way.halfWidth)));

    public static int Cut(CityWork w)
    {
        var plan = w.plan;
        var discs = Discs(plan);
        if (discs.Count == 0) return 0;
        int cut = 0;
        for (int i = 0; i < plan.streets.Count; i++)
        {
            var s = plan.streets[i];
            if (s.kind == CityStreetKind.Bridge || s.way.points.Count < 2 || plan.waterfront.Exists(e => e.street == s)) continue;
            var pieces = Outside(s.way.points, discs);
            if (pieces == null) continue;
            if (!s.island) Apart(pieces, s.way.halfWidth);
            plan.streets.RemoveAt(i);
            var made = new List<CityStreet>();
            foreach (var piece in pieces)
            {
                var way = new Way { kind = s.way.kind, halfWidth = s.way.halfWidth, grade = s.way.grade, steps = s.way.steps, laid = s.way.laid, hinterland = s.way.hinterland };
                way.points.AddRange(piece);
                way.Seal();
                made.Add(new CityStreet { name = s.name, kind = s.kind, rank = s.rank, way = way, cut = s.cut, island = s.island, borrowed = s.borrowed, level = s.level });
            }
            if (s.island)
                foreach (var m in made) w.islandWays[m.way] = w.islandWays.TryGetValue(s.way, out var whole) ? whole : s.way;
            plan.streets.InsertRange(i, made);
            Moved(w, s, made);
            i += made.Count - 1;
            cut++;
        }
        return cut;
    }

    public static int Raised(CityWork w)
    {
        int raised = 0;
        float line = CityShore.Line(w.shape, w.plan);
        foreach (var (piece, whole) in w.islandWays)
        {
            var before = new List<Vector3>(whole.points);
            bool moved = false;
            for (int k = 0; k < whole.points.Count; k++)
            {
                var p = whole.points[k];
                if (p.y < line && OnADisc(w.plan, new Vector2(p.x, p.z), 0f))
                {
                    whole.points[k] = p = new Vector3(p.x, line, p.z);
                    moved = true;
                }
                foreach (var q in piece.points)
                    if ((q.x - p.x) * (q.x - p.x) + (q.z - p.z) * (q.z - p.z) < 1e-6f && q.y > p.y)
                    {
                        whole.points[k] = new Vector3(p.x, q.y, p.z);
                        moved = true;
                    }
            }
            if (!moved) continue;
            w.shape.beds.Hold(whole, before);
            raised++;
        }
        return raised;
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
        foreach (var t in plan.stairs)
            if (t.street == from) t.street = Nearest(new Vector2(t.foot.x, t.foot.z));
        foreach (var t in plan.cutBack)
            if (t.street == from) t.street = Nearest(new Vector2(t.foot.x, t.foot.z));
        if (plan.wall != null)
        {
            foreach (var g in plan.wall.gates)
            {
                if (g.street == from) g.street = Nearest(g.at);
                int at = g.streets.IndexOf(from);
                if (at >= 0) g.streets[at] = Nearest(g.at);
            }
            if (plan.wall.landGate == from) plan.wall.landGate = Nearest(CityLayouts.Mid(from));
        }
        if (w.joining.Remove(from)) foreach (var s in to) w.joining.Add(s);
        if (from.name == null || from.borrowed || !CityLayouts.Signed(from)) return;
        var ends = new[] { CityLayouts.End(from, true), CityLayouts.End(from, false) };
        plan.signs.RemoveAll(g => g.on == CornerSign && g.words == from.name && System.Array.Exists(ends, e => (g.at - e).sqrMagnitude < 1e-6f));
        foreach (var s in to)
            foreach (bool first in new[] { true, false }) plan.signs.Add(new CitySign { on = CornerSign, at = CityLayouts.End(s, first), facing = Vector2.up, words = s.name });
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

    static void Apart(List<List<Vector3>> pieces, float half)
    {
        for (int i = pieces.Count - 1; i >= 0; i--)
            for (int j = 0; j < pieces.Count; j++)
            {
                if (j == i || Flat(pieces[i]) > Flat(pieces[j])) continue;
                if (!OnOneAnother(pieces[i], pieces[j], half)) continue;
                pieces.RemoveAt(i);
                break;
            }
    }

    static bool OnOneAnother(List<Vector3> piece, List<Vector3> other, float half)
    {
        var line = other.ConvertAll(p => new Vector2(p.x, p.z));
        var first = new Vector2(piece[0].x, piece[0].z);
        var last = new Vector2(piece[piece.Count - 1].x, piece[piece.Count - 1].z);
        foreach (var p in piece)
        {
            var q = new Vector2(p.x, p.z);
            if ((q - first).magnitude < ApartFromEnds || (q - last).magnitude < ApartFromEnds) continue;
            if (CityStreetSurface.Nearest(line, q, out _, out _) < 2f * half) return true;
        }
        return false;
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
