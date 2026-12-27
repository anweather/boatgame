using System.Collections.Generic;
using UnityEngine;

// A city's open places lying level (#1769, brief 489: the chalk city's flags climbed a mound in its market): the market, every square, well and yard where streets meet and every small square at a crossing (All, the greater first) has one height, its top, for every kind of city but one afloat. Found chooses it for the market and the squares: of the heights of the streets that reach it, the middle of its ground and the ground's own most level height, the one that asks least of the ground and of those streets, dearer past DeepWork; one that holds the quay no more than QuayOver over its deck, for a boat to be landed at. A place that overlaps one before it takes that one's height; a small square does where that is within StreetBedLaying.MeetMost of its own, else that of the greatest street through it (Joined). A market of a city that paves only its hall's floor (no Squares in its plan rules), laid on ground that spans over FloorSpan, is levelled over the most level disc of FloorRadius in it alone (Floored: floorAt, floor). The streets come to a place's height: level to HoldPast beyond its edge, so the ground's grid can carry it, then ramped back to their own (StreetBedLaying.Meet). StreetBeds cuts and fills the ground.
public static class LevelPlaces
{
    public const float HoldPast = 6f, JointHoldPast = 1f, DeepWork = 6f, SampleEvery = 2f, PointEvery = 2f, FloorSpan = 12f, FloorRadius = 18f, FloorStep = 3f, FloorOff = 0.05f, QuayOver = 0.5f;

    public static bool Is(CityArea a) => a.radius > 0f && (a.kind == CityYard.Square || CityJoins.IsJoint(a));

    public static bool Small(CityArea a) => a.kind == CityJoins.Joint || a.kind == CityJoins.LaneJoint;

    public static bool Set(CityArea a) => Is(a) && !float.IsNegativeInfinity(a.top);

    public static float Past(CityArea a) => Small(a) ? JointHoldPast : HoldPast;

    public static List<CityArea> All(CityPlan plan)
    {
        var places = plan.areas.FindAll(Is);
        var order = new Dictionary<CityArea, int>();
        for (int k = 0; k < places.Count; k++) order[places[k]] = k;
        int Rank(CityArea a) => a.kind == CityYard.Square ? 0 : Small(a) ? 2 : 1;
        places.Sort((a, b) => Rank(a) != Rank(b) ? Rank(a).CompareTo(Rank(b)) : a.radius != b.radius ? b.radius.CompareTo(a.radius) : order[a].CompareTo(order[b]));
        return places;
    }

    public static void Forget(CityPlan plan)
    {
        if (plan.theme.afloat) return;
        foreach (var a in plan.areas)
            if (Is(a)) (a.top, a.whole, a.floor) = (float.NegativeInfinity, false, 0f);
    }

    public static Vector2 Middle(CityArea a) => a.floor > 0f ? a.floorAt : a.at;

    public static float Round(CityArea a) => a.floor > 0f ? a.floor : a.radius;

    public static float TopAt(CityArea a, Vector2 p) => Set(a) && (p - Middle(a)).magnitude <= Round(a) ? a.top : float.NegativeInfinity;

    public static bool Reaches(CityStreet s, CityArea a)
    {
        if (!s.way.Near(Middle(a))) return false;
        float off = s.way.Nearest(Middle(a), out float y) - Round(a);
        return off <= (Small(a) ? s.way.halfWidth : StreetBedLaying.MeetWithin) || !Small(a) && Set(a) && off <= s.way.halfWidth + StreetBedLaying.MeetWithin && Mathf.Abs(y - a.top) <= StreetBedLaying.MeetMost;
    }

    static bool Shared(CityPlan plan, CityArea a, float own, float within, out float top)
    {
        top = own;
        CityArea greatest = null;
        foreach (var o in plan.areas)
            if (o != a && Set(o) && (Middle(o) - a.at).magnitude < Round(o) + a.radius && Mathf.Abs(o.top - own) <= within && (greatest == null || Small(greatest) && !Small(o) || Small(greatest) == Small(o) && Round(o) > Round(greatest))) greatest = o;
        if (greatest != null) top = greatest.top;
        return greatest != null;
    }

    public static void Floored(System.Func<Vector2, float> height, CityPlan plan, CityArea a, float line)
    {
        if (a.kind != CityYard.Square || plan.Rules.Squares || a.radius <= FloorRadius || Span(height, a.at, a.radius, out _) <= FloorSpan) return;
        float best = float.MaxValue, most = a.radius - FloorRadius;
        for (float z = -most; z <= most + 1e-3f; z += FloorStep)
            for (float x = -most; x <= most + 1e-3f; x += FloorStep)
            {
                var off = new Vector2(x, z);
                if (off.magnitude > most) continue;
                float cost = Span(height, a.at + off, FloorRadius, out float lowest) + off.magnitude * FloorOff + Mathf.Max(0f, line - lowest);
                if (cost >= best) continue;
                best = cost;
                (a.floorAt, a.floor) = (a.at + off, FloorRadius);
            }
    }

    static float Span(System.Func<Vector2, float> height, Vector2 at, float radius, out float lowest)
    {
        lowest = float.MaxValue;
        float highest = float.MinValue;
        for (float z = -radius; z <= radius + 1e-3f; z += SampleEvery)
            for (float x = -radius; x <= radius + 1e-3f; x += SampleEvery)
            {
                if (x * x + z * z > radius * radius) continue;
                float h = height(at + new Vector2(x, z));
                lowest = Mathf.Min(lowest, h);
                highest = Mathf.Max(highest, h);
            }
        return highest - lowest;
    }

    public static float Found(System.Func<Vector2, float> height, CityPlan plan, CityArea a, List<CityStreet> streets, float line)
    {
        if (Shared(plan, a, 0f, float.MaxValue, out float shared)) return shared;
        Floored(height, plan, a, line);
        var middle = Middle(a);
        float round = Round(a);
        var ground = new List<float>();
        for (float z = -round; z <= round + 1e-3f; z += SampleEvery)
            for (float x = -round; x <= round + 1e-3f; x += SampleEvery)
                if (x * x + z * z <= round * round) ground.Add(Mathf.Max(line, height(middle + new Vector2(x, z))));
        ground.Sort();
        var met = new List<float>();
        foreach (var s in streets)
            if (Reaches(s, a)) met.Add(AtItsEdge(s, a));
        var tops = new List<float>(met) { ground[ground.Count / 2], (ground[0] + ground[ground.Count - 1]) * 0.5f };
        float best = line, least = float.MaxValue;
        foreach (float y in tops)
        {
            float cost = Mean(ground, y) + Mean(met, y) + Mathf.Max(0f, Mathf.Max(ground[ground.Count - 1] - y, y - ground[0]) - DeepWork);
            if (cost < least - 1e-4f) (best, least) = (Mathf.Max(y, line), cost);
        }
        return HoldsTheQuay(plan, a) ? Mathf.Max(line, Mathf.Min(best, CityPlans.Freeboard + QuayOver)) : best;
    }

    static bool HoldsTheQuay(CityPlan plan, CityArea a) => (plan.quay - Middle(a)).magnitude <= Round(a) + StreetBedLaying.MeetWithin;

    static float Mean(List<float> heights, float y)
    {
        float sum = 0f;
        foreach (float h in heights) sum += Mathf.Abs(h - y);
        return heights.Count == 0 ? 0f : sum / heights.Count;
    }

    static float AtItsEdge(CityStreet s, CityArea a)
    {
        s.way.Nearest(Middle(a), out float y);
        return y;
    }

    public static bool Joined(CityPlan plan, CityStreet s, StreetBeds beds)
    {
        bool any = false;
        foreach (var a in plan.areas)
        {
            if (!Small(a) || !Is(a) || Set(a) || !Reaches(s, a)) continue;
            s.way.Nearest(a.at, out float own);
            Shared(plan, a, own, StreetBedLaying.MeetMost, out float top);
            a.top = Mathf.Max(top, beds.line);
            a.whole = true;
            beds.Level(a.at, a.radius, a.top, false, true);
            any = true;
        }
        return any;
    }

    public static void Pointed(CityPlan plan, CityStreet s)
    {
        var pts = s.way.points;
        foreach (var a in plan.areas)
        {
            if (!Is(a) || !Reaches(s, a)) continue;
            float reach = Round(a) + Past(a) + PointEvery;
            for (int k = pts.Count - 1; k >= 1; k--)
            {
                Vector2 p = new(pts[k - 1].x, pts[k - 1].z), q = new(pts[k].x, pts[k].z);
                int n = Mathf.CeilToInt((q - p).magnitude / PointEvery - 1e-3f);
                if (n < 2 || CityLines.Segment(Middle(a), p, q) > reach) continue;
                for (int j = n - 1; j >= 1; j--) pts.Insert(k, Vector3.Lerp(pts[k - 1], pts[k], j / (float)(j + 1)));
            }
        }
    }

    public static bool Held(CityPlan plan, CityStreet s, Vector2 p, out float top)
    {
        top = 0f;
        float best = float.MaxValue;
        foreach (var a in plan.areas)
        {
            if (!Set(a)) continue;
            float d = (p - Middle(a)).magnitude - Round(a);
            if (d > Past(a) || d >= best || !Reaches(s, a)) continue;
            best = d;
            top = a.top;
        }
        return best < float.MaxValue;
    }
}
