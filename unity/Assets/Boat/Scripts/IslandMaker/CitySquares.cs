using System.Collections.Generic;
using UnityEngine;

// A city's squares where its streets meet (C112, the user on Tonos's market: the roads all collide in the middle, "pretty terrible"; lay it as European city maps do): for a city whose plan rules ask for them (CityPlanRules.squareArms, squareRank, squareArm), wherever that many arms of streets of that rank or above meet off the market a square opens (a place of use Sarsen, sized by its arms, never as great as the market), with a standing sarsen at its middle (and, C115, where a cut leaves two streets crossing outside every square, a square at the crossing: Crossed); every street that runs into a square or the market ends on its edge, never through it, the island's own main street from the landing too, its way in the island's ground kept whole and raised with its pieces, and to the shore's line within a square (Raised, C115), and a small square a square covers whole (C119; its middle before), or that stands on no street once the cuts are done, is taken up (Covered) (Cut: two pieces of one street that would lie on one another kept as the longer, Apart, but the island's own way's, whose switchbacks lie by one another as they are), the square joining them as the market does and fronting the plots on its edge (Fronts); and the plots round its edge are its shops and works, a house there trading plots with a shop or works farther off (Front) and, where the plan rules say (edgeTrades, C114), every home still on its edge made the kit's workshop (Trade); a square is no wider than keeps its ground within the rules' squareRise (Fitted, down to what its roads ask) and its ground is levelled at one height, its top (Level: the middle of the most of its ground that lies within squareRise of one height; StreetBeds.Level); and (C119, the user after C115's stills: three squares ran together into one torn paved field at the landing) squares are whole (Square): one that would overlap another is merged into it, one disc holding both meetings with one sarsen and one ring of shops, or where that would be too great laid beside it; one whose ground at its meeting is not flat is moved, its meeting kept inside it, to the flat ground nearest it on the terrace most of its streets reach (ArmsLevel, Disc); and the landing's harbour square, the first laid within CityPlaces.QuayWithin of the quay (where no meeting lays one, one at the street nearest the quay, AtTheQuay), holds the quay on its edge so the quay opens straight into it (no merge that would lose the quay to a building's room, Opens).
public static class CitySquares
{
    public const string Stone = "sarsen";
    public const int MostPasses = 4;
    public const float MeetInside = 3f, HarbourShare = 0.95f;
    public const int MostMerges = 8;
    public const float GreatestShare = 0.8f, WellOut = 0.4f, ApartFromEnds = 3f;

    public static bool IsSquare(CityArea a) => CityPlaces.IsPlace(a) && a.use == CityPlaces.Sarsen;

    public static List<CityStreet> Streets(CityPlan plan) => plan.streets.FindAll(s => s.rank <= plan.Rules.squareRank && s.kind != CityStreetKind.Bridge && s.way.points.Count > 1);

    public static List<CityMeetings.Meeting> Find(CityPlan plan) => plan.Rules.Squares ? CityMeetings.Find(plan, Streets(plan)).FindAll(m => m.arms.Count >= plan.Rules.squareArms) : new List<CityMeetings.Meeting>();

    public static float Most(CityPlan plan) => Mathf.Min(CityMeetings.MostRadius, plan.marketRadius * GreatestShare);

    public static float RadiusFor(CityPlan plan, CityMeetings.Meeting m) => Mathf.Min(Mathf.Max(CityMeetings.RadiusFor(m), m.arms.Count * plan.Rules.squareArm), Most(plan));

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

    public static bool Fronts(CityPlan plan, Vector2 front, RoadRank most)
    {
        foreach (var a in plan.areas)
            if (IsSquare(a) && (front - a.at).magnitude <= a.radius + CityRoads.FrontWithin && plan.streets.Exists(s => s.rank <= most && s.way.Nearest(a.at, out _) <= a.radius + s.way.halfWidth + CityRoads.JoinWithin)) return true;
        return false;
    }

    public static void Reserve(CityWork w)
    {
        var plan = w.plan;
        foreach (var m in Find(plan))
            if (!m.atMarket) w.MarkCircle(m.at, CitySquareFit.Fitted(w, m), CityWork.Kept);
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
            float r = CitySquareFit.Fitted(w, m);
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

    static CityArea AtTheQuay(CityWork w, List<CityMeetings.Meeting> meetings)
    {
        var plan = w.plan;
        var near = plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && s.way.points.Count >= 2 && s.way.Nearest(plan.quay, out _) <= CityPlaces.QuayWithin);
        if (near.Count == 0) return null;
        near.Sort((a, b) => a.way.Nearest(plan.quay, out _).CompareTo(b.way.Nearest(plan.quay, out _)));
        var at = plan.quay;
        float least = float.MaxValue;
        foreach (var p in CityStreetCrossings.Line(near[0]))
            if ((p - plan.quay).magnitude < least && (p - plan.market).magnitude > plan.marketRadius + Most(plan))
            {
                least = (p - plan.quay).magnitude;
                at = p;
            }
        if (least > CityPlaces.QuayWithin || At(plan, at) != null) return null;
        return Square(w, CityMeetings.MeetingAt(near, at), at, null, meetings);
    }

    public static CityArea Square(CityWork w, CityMeetings.Meeting m, Vector2 at, string name, List<CityMeetings.Meeting> meetings = null, List<Vector2> rim = null)
    {
        var plan = w.plan;
        var keep = new List<Vector2> { m.at };
        if ((at - m.at).sqrMagnitude > 1e-4f) keep.Add(at);
        foreach (var other in meetings ?? new List<CityMeetings.Meeting>())
            if (other != m && !other.atMarket && (other.at - m.at).magnitude <= RadiusFor(plan, m) - MeetInside) keep.Add(other.at);
        bool harbour = w.harbour == null && (m.at - plan.quay).magnitude <= CityPlaces.QuayWithin;
        var edges = harbour ? new List<Vector2> { plan.quay } : new List<Vector2>();
        if (rim != null) edges.AddRange(rim);
        float wanted = RadiusFor(plan, m), least = Mathf.Min(wanted, CityMeetings.RadiusFor(m)), level = CitySquareFit.ArmsLevel(w, m, wanted);
        for (int guard = 0; guard < MostMerges; guard++)
        {
            float most = harbour ? HarbourMost(plan) : Most(plan);
            least = Mathf.Min(most, Mathf.Max(least, CitySquareFit.Need(keep, edges)));
            var (c, r) = CitySquareFit.Disc(w, keep, edges, wanted, least, level);
            var over = plan.areas.Find(a => IsSquare(a) && (a.at - c).magnitude < a.radius + r);
            if (over == null) return Laid(w, m, keep, edges, c, r, name, harbour);
            var both = new List<Vector2>(keep);
            both.AddRange(w.meets.TryGetValue(over, out var theirs) ? theirs : new List<Vector2> { over.at });
            var bothEdges = new List<Vector2>(edges);
            if (w.rims.TryGetValue(over, out var rims)) bothEdges.AddRange(rims);
            bothEdges.AddRange(EndsOn(plan, over));
            bool bothHarbour = harbour || over == w.harbour;
            if (CitySquareFit.Need(both, bothEdges) > (bothHarbour ? HarbourMost(plan) : Most(plan)) || bothHarbour && !Opens(w, m, both, bothEdges, over))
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
            least = Mathf.Min(wanted, Mathf.Max(least, CitySquareFit.Need(keep)));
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

    static CityArea Beside(CityWork w, CityMeetings.Meeting m, List<Vector2> keep, List<Vector2> edges, Vector2 c, float least, CityArea over, string name, bool harbour)
    {
        float apart = (c - over.at).magnitude - over.radius;
        if (apart >= least && keep.TrueForAll(k => (k - c).magnitude <= apart - MeetInside)) return Laid(w, m, keep, edges, c, apart, name, harbour);
        var mid = CitySquareFit.Mean(keep);
        var away = mid - over.at;
        if (away.sqrMagnitude < 1e-4f) return null;
        var beside = mid + away.normalized * (least - CitySquareFit.Need(keep));
        bool clear = (beside - over.at).magnitude >= over.radius + least && keep.TrueForAll(k => (k - beside).magnitude <= least - MeetInside) && !w.plan.areas.Exists(a => IsSquare(a) && a != over && (a.at - beside).magnitude < a.radius + least);
        return clear ? Laid(w, m, keep, edges, beside, least, name, harbour) : null;
    }

    static bool Opens(CityWork w, CityMeetings.Meeting m, List<Vector2> keep, List<Vector2> edges, CityArea over)
    {
        var plan = w.plan;
        float wanted = Mathf.Min(HarbourMost(plan), Mathf.Max(RadiusFor(plan, m), over.radius)), least = Mathf.Min(wanted, CitySquareFit.Need(keep, edges));
        var (c, r) = CitySquareFit.Disc(w, keep, edges, wanted, least, CitySquareFit.ArmsLevel(w, m, wanted));
        return (plan.quay - c).magnitude <= CityPlaces.Room(plan, m, c, r) + 1e-3f;
    }

    public static float HarbourMost(CityPlan plan) => Mathf.Min(CityMeetings.MostRadius, plan.marketRadius * HarbourShare);

    static CityArea Laid(CityWork w, CityMeetings.Meeting m, List<Vector2> keep, List<Vector2> edges, Vector2 c, float r, string name, bool harbour)
    {
        var square = CityPlaces.Put(w, w.plan.places, m, c, r, CityPlaces.Sarsen, name);
        w.meets[square] = keep;
        w.rims[square] = edges;
        if (harbour) w.harbour = square;
        return square;
    }

    public static int Crossed(CityWork w)
    {
        var plan = w.plan;
        if (!plan.Rules.Squares) return 0;
        plan.places ??= new CityPlaces.Said();
        var streets = Streets(plan);
        var lines = streets.ConvertAll(CityStreetCrossings.Line);
        int laid = 0;
        for (int i = 0; i < lines.Count; i++)
            for (int j = i + 1; j < lines.Count; j++)
                foreach (var (at, _) in CityStreetCrossings.Crossings(lines[i], lines[j]))
                {
                    if (OnADisc(plan, at, 0f)) continue;
                    var m = CityMeetings.MeetingAt(streets, at);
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
}
