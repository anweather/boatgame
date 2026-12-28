using System.Collections.Generic;
using UnityEngine;

// How a street ends (C30): at the market, a square or another street, or by its kind at the town's edge or the water; an end that does neither is joined by a lane, and a street with no end joined is taken up or cut to DeadEndMost.
public static class CityStreetEnds
{
    public const float JoinReach = 90f, DeadEndMost = 120f;

    internal static void JoinEnds(CityWork w)
    {
        var plan = w.plan;
        var all = new List<CityStreet>(plan.streets);
        foreach (var s in all)
        {
            if (s.rank == RoadRank.Major || s.kind == CityStreetKind.Bridge) continue;
            foreach (bool first in new[] { true, false })
            {
                var e = End(s, first);
                if (Joined(plan, s, e) || EndsByDesign(w, s, e)) continue;
                Vector2? best = null;
                float most = JoinReach;
                foreach (var o in plan.streets)
                {
                    if (o == s || o.kind == CityStreetKind.Bridge) continue;
                    foreach (var p in o.way.points)
                    {
                        var q = new Vector2(p.x, p.z);
                        float d = (q - e).magnitude;
                        if (d < most)
                        {
                            most = d;
                            best = q;
                        }
                    }
                }
                if (best.HasValue && most > 1f) w.Street(CityWork.Line(e, best.Value), CityStreetKind.Lane, RoadRank.Lane, null, p => w.Inside(p, 1.5f));
            }
        }
        foreach (var s in all)
        {
            if (s.rank == RoadRank.Major || s.kind == CityStreetKind.Bridge || s.Length <= DeadEndMost) continue;
            bool a = Joined(plan, s, End(s, true)) || EndsByDesign(w, s, End(s, true)), b = Joined(plan, s, End(s, false)) || EndsByDesign(w, s, End(s, false));
            if (a && b) continue;
            if (!a && !b)
            {
                plan.streets.Remove(s);
                continue;
            }
            var pts = s.way.points;
            if (!a) pts.Reverse();
            float run = 0f;
            int keep = pts.Count;
            for (int k = 1; k < pts.Count; k++)
            {
                run += new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
                if (run > DeadEndMost)
                {
                    keep = k;
                    break;
                }
            }
            pts.RemoveRange(keep, pts.Count - keep);
            s.way.Seal();
        }
    }

    internal static void DeadEndsHeld(CityWork w)
    {
        var plan = w.plan;
        foreach (var s in plan.streets)
        {
            if (s.rank == RoadRank.Major || s.kind == CityStreetKind.Bridge || s.Length <= DeadEndMost) continue;
            bool a = Joined(plan, s, End(s, true)) || EndsByDesign(w, s, End(s, true)), b = Joined(plan, s, End(s, false)) || EndsByDesign(w, s, End(s, false));
            if (a == b) continue;
            var pts = s.way.points;
            if (!a) pts.Reverse();
            float run = 0f;
            for (int k = 1; k < pts.Count; k++)
            {
                float step = new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
                if (run + step > DeadEndMost)
                {
                    pts[k] = Vector3.Lerp(pts[k - 1], pts[k], (DeadEndMost - run) / step);
                    pts.RemoveRange(k + 1, pts.Count - k - 1);
                    break;
                }
                run += step;
            }
            if (!a) pts.Reverse();
            s.way.Seal();
        }
    }

    public static Vector2 End(CityStreet s, bool first)
    {
        var p = first ? s.way.points[0] : s.way.points[s.way.points.Count - 1];
        return new Vector2(p.x, p.z);
    }

    public static bool Joined(CityPlan plan, CityStreet s, Vector2 e)
    {
        if ((e - plan.market).magnitude < plan.marketRadius + CityRoads.JoinWithin + plan.Rules.HalfOf(s.rank)) return true;
        if (CitySquares.OnADisc(plan, e, CityRoads.JoinWithin + plan.Rules.HalfOf(s.rank))) return true;
        if (SquareStairs.EndsAtOne(plan, s, e)) return true;
        foreach (var o in plan.streets)
        {
            if (o == s) continue;
            if (o.way.Nearest(e, out _) <= o.way.halfWidth + s.way.halfWidth + CityRoads.JoinWithin) return true;
        }
        return false;
    }

    public static bool EndsByDesign(CityWork w, CityStreet s, Vector2 e)
    {
        if ((End(s, true) - End(s, false)).magnitude < 1f) return true;
        if (s.kind == CityStreetKind.Rib || s.kind == CityStreetKind.Girth || s.kind == CityStreetKind.Gallery || s.kind == CityStreetKind.Terrace || s.kind == CityStreetKind.Walkway || s.kind == CityStreetKind.Dike) return true;
        return !w.Inside(e, 0.97f) || w.shape.Height(e) < CityPlans.PlotLowest + 0.4f;
    }
}
