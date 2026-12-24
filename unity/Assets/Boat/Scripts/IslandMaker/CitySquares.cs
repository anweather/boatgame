using System.Collections.Generic;
using UnityEngine;

// A city's squares where its streets meet (C112, the user on Tonos's market: the roads all collide in the middle, "pretty terrible"; lay it as European city maps do): for a city whose plan rules ask for them (CityPlanRules.squareArms, squareRank, squareArm), wherever that many arms of streets of that rank or above meet off the market a square opens (a place of use Sarsen, sized by its arms, never as great as the market), with a standing sarsen at its middle (and, C115, where a cut leaves two streets crossing outside every square, a square at the crossing: Crossed); every street that runs into a square or the market ends on its edge, never through it, the island's own main street from the landing too, its way in the island's ground kept whole and raised with its pieces, and to the shore's line within a square (Raised, C115), and a small square a square covers whole (C119; its middle before), or that stands on no street once the cuts are done, is taken up (Covered) (Cut: two pieces of one street that would lie on one another kept as the longer, Apart, but the island's own way's, whose switchbacks lie by one another as they are), the square joining them as the market does and fronting the plots on its edge (Fronts); and the plots round its edge are its shops and works, a house there trading plots with a shop or works farther off (Front) and, where the plan rules say (edgeTrades, C114), every home still on its edge made the kit's workshop (Trade); a square is no wider than keeps its ground within the rules' squareRise (Fitted, down to what its roads ask) and its ground is levelled at one height, its top (Level: the middle of the most of its ground that lies within squareRise of one height; StreetBeds.Level); and (C119, the user after C115's stills: three squares ran together into one torn paved field at the landing) squares are whole (Square): one that would overlap another is merged into it, one disc holding both meetings with one sarsen and one ring of shops, or where that would be too great laid beside it; one whose ground at its meeting is not flat is moved, its meeting kept inside it, to the flat ground nearest it on the terrace most of its streets reach (ArmsLevel, Disc); and the landing's harbour square, the first laid within CityPlaces.QuayWithin of the quay (where no meeting lays one, one at the street nearest the quay, AtTheQuay), holds the quay on its edge so the quay opens straight into it (no merge that would lose the quay to a building's room, Opens).
public static class CitySquares
{
    public const string Stone = "sarsen", CornerSign = "street corner";
    public const int MostPasses = 4;
    public const float FitStep = 1f, SpreadEvery = 2f, MoveStep = 2f, MeetInside = 3f, HarbourShare = 0.95f, TowardStep = 0.02f, SearchMost = 30f, SearchStep = 1f;
    public const int MostMerges = 8;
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
            if (IsSquare(a) && (front - a.at).magnitude <= a.radius + CityRoads.FrontWithin && plan.streets.Exists(s => s.rank <= most && s.way.Nearest(a.at, out _) <= a.radius + s.way.halfWidth + CityRoads.JoinWithin)) return true;
        return false;
    }

    public static int Front(CityWork w)
    {
        var plan = w.plan;
        var fronting = Fronting(plan);
        var homes = fronting.FindAll(CityPlans.Home);
        var trades = plan.plots.FindAll(p => Trades(p) && !fronting.Contains(p) && !CityWorkshops.RowMate(plan, p));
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

    public static void Swap(CityWork w, CityPlot a, CityPlot b)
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
        var meetings = Find(plan);
        foreach (var m in meetings)
        {
            if (m.atMarket || (m.at - plan.market).magnitude < plan.marketRadius) continue;
            var held = At(plan, m.at);
            float r = Fitted(w, m);
            if (held != null && held.radius + 0.01f >= r) continue;
            var old = held ?? CityPlaces.PlaceAt(plan, m.at);
            var rim = old != null ? EndsOn(plan, old) : null;
            string name = null;
            var at = m.at;
            if (old != null)
            {
                plan.areas.Remove(old);
                plan.places.places--;
                w.meets.Remove(old);
                name = CityPlaces.Renamed(old.name, CityPlaces.WordOf(CityPlaces.Sarsen));
                at = old.at;
            }
            if (Square(w, m, at, name, meetings, rim) != null) laid++;
        }
        if (w.harbour == null && AtTheQuay(w, meetings) != null) laid++;
        return laid;
    }

    static CityArea AtTheQuay(CityWork w, List<CityPlaces.Meeting> meetings)
    {
        var plan = w.plan;
        var near = plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && s.way.points.Count >= 2 && s.way.Nearest(plan.quay, out _) <= CityPlaces.QuayWithin);
        if (near.Count == 0) return null;
        near.Sort((a, b) => a.way.Nearest(plan.quay, out _).CompareTo(b.way.Nearest(plan.quay, out _)));
        var at = plan.quay;
        float least = float.MaxValue;
        foreach (var p in CityStreetSurface.Line(near[0]))
            if ((p - plan.quay).magnitude < least && (p - plan.market).magnitude > plan.marketRadius + Most(plan))
            {
                least = (p - plan.quay).magnitude;
                at = p;
            }
        if (least > CityPlaces.QuayWithin || At(plan, at) != null) return null;
        return Square(w, CityPlaces.MeetingAt(near, at), at, null, meetings);
    }

    public static CityArea Square(CityWork w, CityPlaces.Meeting m, Vector2 at, string name, List<CityPlaces.Meeting> meetings = null, List<Vector2> rim = null)
    {
        var plan = w.plan;
        var keep = new List<Vector2> { m.at };
        if ((at - m.at).sqrMagnitude > 1e-4f) keep.Add(at);
        foreach (var other in meetings ?? new List<CityPlaces.Meeting>())
            if (other != m && !other.atMarket && (other.at - m.at).magnitude <= RadiusFor(plan, m) - MeetInside) keep.Add(other.at);
        bool harbour = w.harbour == null && (m.at - plan.quay).magnitude <= CityPlaces.QuayWithin;
        var edges = harbour ? new List<Vector2> { plan.quay } : new List<Vector2>();
        if (rim != null) edges.AddRange(rim);
        float wanted = RadiusFor(plan, m), least = Mathf.Min(wanted, CityPlaces.RadiusFor(m)), level = ArmsLevel(w, m, wanted);
        for (int guard = 0; guard < MostMerges; guard++)
        {
            float most = harbour ? HarbourMost(plan) : Most(plan);
            least = Mathf.Min(most, Mathf.Max(least, Need(keep, edges)));
            var (c, r) = Disc(w, keep, edges, wanted, least, level);
            var over = plan.areas.Find(a => IsSquare(a) && (a.at - c).magnitude < a.radius + r);
            if (over == null) return Laid(w, m, keep, edges, c, r, name, harbour);
            var both = new List<Vector2>(keep);
            both.AddRange(w.meets.TryGetValue(over, out var theirs) ? theirs : new List<Vector2> { over.at });
            var bothEdges = new List<Vector2>(edges);
            if (w.rims.TryGetValue(over, out var rims)) bothEdges.AddRange(rims);
            bothEdges.AddRange(EndsOn(plan, over));
            bool bothHarbour = harbour || over == w.harbour;
            if (Need(both, bothEdges) > (bothHarbour ? HarbourMost(plan) : Most(plan)) || bothHarbour && !Opens(w, m, both, bothEdges, over))
                return Beside(w, m, keep, edges, c, least, over, name, harbour);
            plan.areas.Remove(over);
            plan.places.places--;
            plan.places.merged++;
            w.meets.Remove(over);
            w.rims.Remove(over);
            if (over == w.harbour) w.harbour = null;
            harbour = bothHarbour;
            name = over.name;
            keep = both;
            edges = bothEdges;
            wanted = Mathf.Min(harbour ? HarbourMost(plan) : Most(plan), Mathf.Max(wanted, over.radius));
            least = Mathf.Min(wanted, Mathf.Max(least, Need(keep)));
        }
        return null;
    }

    static List<Vector2> EndsOn(CityPlan plan, CityArea square)
    {
        var ends = new List<Vector2>();
        foreach (var s in plan.streets)
        {
            if (s.way.points.Count < 2) continue;
            foreach (bool first in new[] { true, false })
            {
                var e = CityStreetEnds.End(s, first);
                if ((e - square.at).magnitude <= square.radius + ApartFromEnds) ends.Add(e);
            }
        }
        return ends;
    }

    static CityArea Beside(CityWork w, CityPlaces.Meeting m, List<Vector2> keep, List<Vector2> edges, Vector2 c, float least, CityArea over, string name, bool harbour)
    {
        float apart = (c - over.at).magnitude - over.radius;
        if (apart >= least && keep.TrueForAll(k => (k - c).magnitude <= apart - MeetInside)) return Laid(w, m, keep, edges, c, apart, name, harbour);
        var mid = Mean(keep);
        var away = mid - over.at;
        if (away.sqrMagnitude < 1e-4f) return null;
        var beside = mid + away.normalized * (least - Need(keep));
        bool clear = (beside - over.at).magnitude >= over.radius + least && keep.TrueForAll(k => (k - beside).magnitude <= least - MeetInside) && !w.plan.areas.Exists(a => IsSquare(a) && a != over && (a.at - beside).magnitude < a.radius + least);
        return clear ? Laid(w, m, keep, edges, beside, least, name, harbour) : null;
    }

    static bool Opens(CityWork w, CityPlaces.Meeting m, List<Vector2> keep, List<Vector2> edges, CityArea over)
    {
        var plan = w.plan;
        float wanted = Mathf.Min(HarbourMost(plan), Mathf.Max(RadiusFor(plan, m), over.radius)), least = Mathf.Min(wanted, Need(keep, edges));
        var (c, r) = Disc(w, keep, edges, wanted, least, ArmsLevel(w, m, wanted));
        return (plan.quay - c).magnitude <= CityPlaces.Room(plan, m, c, r) + 1e-3f;
    }

    public static float HarbourMost(CityPlan plan) => Mathf.Min(CityPlaces.MostRadius, plan.marketRadius * HarbourShare);

    static CityArea Laid(CityWork w, CityPlaces.Meeting m, List<Vector2> keep, List<Vector2> edges, Vector2 c, float r, string name, bool harbour)
    {
        var square = CityPlaces.Put(w, w.plan.places, m, c, r, CityPlaces.Sarsen, name);
        w.meets[square] = keep;
        w.rims[square] = edges;
        if (harbour) w.harbour = square;
        return square;
    }

    static Vector2 Mean(List<Vector2> points)
    {
        var sum = Vector2.zero;
        foreach (var p in points) sum += p;
        return sum / points.Count;
    }

    static float Need(List<Vector2> keep)
    {
        var mid = Mean(keep);
        float most = 0f;
        foreach (var k in keep) most = Mathf.Max(most, (k - mid).magnitude);
        return most + MeetInside;
    }

    static float Need(List<Vector2> keep, List<Vector2> edges) => edges.Count == 0 ? Need(keep) : edges.Count == 1 ? Smallest(keep, edges[0]).radius : Smallest(keep, edges).radius;

    static (Vector2 at, float radius) Smallest(List<Vector2> keep, List<Vector2> edges)
    {
        var all = new List<Vector2>(keep);
        all.AddRange(edges);
        var mid = Mean(all);
        var best = (at: mid, radius: float.MaxValue);
        for (float z = -SearchMost; z <= SearchMost; z += SearchStep)
            for (float x = -SearchMost; x <= SearchMost; x += SearchStep)
            {
                var c = mid + new Vector2(x, z);
                float r = 0f;
                foreach (var e in edges) r = Mathf.Max(r, (e - c).magnitude);
                foreach (var p in keep) r = Mathf.Max(r, (p - c).magnitude + MeetInside);
                if (r < best.radius - 1e-4f) best = (c, r);
            }
        return best;
    }

    static Vector2 Nearest(List<Vector2> keep, Vector2 edge, float r, System.Func<Vector2, float, bool> holds)
    {
        var mid = Mean(keep);
        for (float t = 0f; t <= 1.001f; t += TowardStep)
        {
            var c = Vector2.Lerp(mid, edge, t);
            if (holds(c, r)) return c;
        }
        return Smallest(keep, edge).at;
    }

    static (Vector2 at, float radius) Smallest(List<Vector2> keep, Vector2 edge)
    {
        var mid = Mean(keep);
        var best = (at: mid, radius: float.MaxValue);
        for (float t = 0f; t <= 1.001f; t += TowardStep)
        {
            var c = Vector2.Lerp(mid, edge, t);
            float r = (edge - c).magnitude;
            foreach (var p in keep) r = Mathf.Max(r, (p - c).magnitude + MeetInside);
            if (r < best.radius - 1e-4f) best = (c, r);
        }
        return best;
    }

    public static float ArmsLevel(CityWork w, CityPlaces.Meeting m, float radius)
    {
        var heights = new List<float>();
        foreach (var arm in m.arms)
        {
            var dir = new Vector2(Mathf.Cos(arm.bearing * Mathf.Deg2Rad), Mathf.Sin(arm.bearing * Mathf.Deg2Rad));
            arm.street.way.Nearest(m.at + dir * radius, out float h);
            heights.Add(h);
        }
        if (heights.Count == 0) return w.H(m.at);
        heights.Sort();
        int best = 0, bestCount = 0;
        for (int i = 0; i < heights.Count; i++)
        {
            int n = heights.FindAll(h => Mathf.Abs(h - heights[i]) <= w.plan.Rules.squareRise).Count;
            if (n > bestCount) (best, bestCount) = (i, n);
        }
        return heights[best];
    }

    static (Vector2 at, float radius) Disc(CityWork w, List<Vector2> keep, List<Vector2> edges, float wanted, float least, float level)
    {
        float rise = w.plan.Rules.squareRise;
        var mid = Mean(keep);
        least = Mathf.Max(least, Need(keep, edges));
        wanted = Mathf.Max(wanted, least);
        bool Holds(Vector2 c, float r) => keep.TrueForAll(p => (p - c).magnitude <= r - MeetInside) && edges.TrueForAll(e => (e - c).magnitude <= r + 1e-3f);
        if (edges.Count == 1 && !Holds(mid, wanted)) mid = Nearest(keep, edges[0], wanted, Holds);
        else if (edges.Count > 1 && !Holds(mid, wanted)) mid = Smallest(keep, edges).at;
        if (rise <= 0f) return (mid, wanted);
        for (float r = wanted; r >= least - 1e-3f; r -= FitStep)
            if (Holds(mid, r) && Flat(w.H, mid, r, rise)) return (mid, r);
        foreach (bool onItsTerrace in new[] { true, false })
            for (float r = wanted; r >= least - 1e-3f; r -= MoveStep)
                for (float ring = MoveStep; ring <= r; ring += MoveStep)
                {
                    int around = Mathf.Max(6, Mathf.CeilToInt(2f * Mathf.PI * ring / MoveStep));
                    for (int k = 0; k < around; k++)
                    {
                        float a = k * 2f * Mathf.PI / around;
                        var c = mid + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * ring;
                        if (!Holds(c, r)) continue;
                        if (!Flat(w.H, c, r, rise)) continue;
                        if (onItsTerrace && Mathf.Abs(Level(w.H, c, r, rise) - level) > rise) continue;
                        return (c, r);
                    }
                }
        return (mid, Holds(mid, least) ? least : wanted);
    }

    public static bool Flat(System.Func<Vector2, float> ground, Vector2 at, float radius, float rise)
    {
        float lo = float.MaxValue, hi = float.MinValue;
        for (float z = -radius; z <= radius + 1e-3f; z += SpreadEvery)
            for (float x = -radius; x <= radius + 1e-3f; x += SpreadEvery)
            {
                if (x * x + z * z > radius * radius) continue;
                float h = ground(at + new Vector2(x, z));
                lo = Mathf.Min(lo, h);
                hi = Mathf.Max(hi, h);
                if (hi - lo > rise) return false;
            }
        return true;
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
                    var rim = old != null ? EndsOn(plan, old) : null;
                    string name = null;
                    if (old != null)
                    {
                        plan.areas.Remove(old);
                        plan.places.places--;
                        w.meets.Remove(old);
                        name = CityPlaces.Renamed(old.name, CityPlaces.WordOf(CityPlaces.Sarsen));
                    }
                    if (Square(w, m, at, name, null, rim) != null) laid++;
                }
        return laid;
    }

    public static int Covered(CityPlan plan) => plan.areas.RemoveAll(a => (a.kind == CityJoins.Joint || a.kind == CityJoins.LaneJoint) && (plan.areas.Exists(q => IsSquare(q) && (a.at - q.at).magnitude + a.radius <= q.radius) || !plan.streets.Exists(s => s.way.Nearest(a.at, out _) <= a.radius + s.way.halfWidth)));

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
            if (plan.wall.landGate == from) plan.wall.landGate = Nearest(CityLines.Mid(from));
        }
        if (w.joining.Remove(from)) foreach (var s in to) w.joining.Add(s);
        if (from.name == null || from.borrowed || !CityWords.Signed(from)) return;
        var ends = new[] { CityStreetEnds.End(from, true), CityStreetEnds.End(from, false) };
        plan.signs.RemoveAll(g => g.on == CornerSign && g.words == from.name && System.Array.Exists(ends, e => (g.at - e).sqrMagnitude < 1e-6f));
        foreach (var s in to)
            foreach (bool first in new[] { true, false }) plan.signs.Add(new CitySign { on = CornerSign, at = CityStreetEnds.End(s, first), facing = Vector2.up, words = s.name });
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
