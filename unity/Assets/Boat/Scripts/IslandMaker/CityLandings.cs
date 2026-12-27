using System.Collections.Generic;
using UnityEngine;

// Where boats land along a city's quays beside the quay itself (C30): on the streets by deep enough water, LandingApart from each other, with their bollards; one a stair's bed cut off moves to the nearest place on the quay.
public static class CityLandings
{
    public const float AtTheWater = 1f;
    public const float LandingApart = 70f, LandingWater = 12f, LandingFromQuayMost = 420f;
    public const int LandingsMost = 8;

    internal static void LandingToTheQuay(CityWork w, CityStair t)
    {
        var plan = w.plan;
        var end = new Vector2(t.top.x, t.top.z);
        for (int k = plan.quayLandings.Count - 1; k >= 0; k--)
        {
            if ((plan.quayLandings[k] - end).magnitude >= StreetBedLaying.LandingOn) continue;
            var own = k < plan.landingBollards.Count ? plan.landingBollards[k] : new List<CityThing>();
            if (!NearestOnTheQuay(w, end, k, out var to))
            {
                foreach (var b in own) plan.furniture.Remove(b);
                plan.quayLandings.RemoveAt(k);
                w.shape.beds.LandingGone(k);
                if (k < plan.landingBollards.Count) plan.landingBollards.RemoveAt(k);
                plan.landingsOff.Add((end, to));
                continue;
            }
            plan.quayLandings[k] = to;
            var laid = LandingBollards(w, to);
            plan.furniture.RemoveRange(plan.furniture.Count - laid.Count, laid.Count);
            var kept = new List<CityThing>();
            for (int i = 0; i < Mathf.Max(own.Count, laid.Count); i++)
            {
                if (i >= laid.Count) plan.furniture.Remove(own[i]);
                else if (i >= own.Count)
                {
                    plan.furniture.Add(laid[i]);
                    kept.Add(laid[i]);
                }
                else
                {
                    w.shape.beds.Moved(own[i]);
                    own[i].at = laid[i].at;
                    own[i].facing = laid[i].facing;
                    kept.Add(own[i]);
                }
            }
            if (k < plan.landingBollards.Count) plan.landingBollards[k] = kept;
            plan.toTheQuay.Add((end, to));
        }
    }

    public static bool NearestOnTheQuay(CityWork w, Vector2 p, int landing, out Vector2 nearest)
    {
        var plan = w.plan;
        nearest = default;
        bool any = false;
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            foreach (var pt in s.way.points)
            {
                var q = new Vector2(pt.x, pt.z);
                if (any && (q - p).sqrMagnitude >= (nearest - p).sqrMagnitude) continue;
                if ((q - plan.quay).magnitude > LandingFromQuayMost || w.H(q) < 0f || w.shape.Height(q) > CityPlans.Freeboard + AtTheWater || !ByWater(w, q)) continue;
                nearest = q;
                any = true;
            }
        }
        if (!any || (nearest - plan.quay).magnitude < LandingApart) return false;
        for (int k = 0; k < plan.quayLandings.Count; k++)
            if (k != landing && (plan.quayLandings[k] - nearest).magnitude < LandingApart) return false;
        return true;
    }

    internal static void QuayLandings(CityWork w)
    {
        var plan = w.plan;
        var by = new List<Vector2>();
        foreach (var s in plan.streets)
        {
            if (s.kind == CityStreetKind.Bridge) continue;
            foreach (var q in s.way.points)
            {
                var p = new Vector2(q.x, q.z);
                if (!w.Inside(p, 1f) || (p - plan.quay).magnitude > LandingFromQuayMost) continue;
                if (w.afloat ? (p - plan.market).magnitude < CitySpots.HulkOuter * plan.radius : w.H(p) < 0f) continue;
                if (ByWater(w, p)) by.Add(p);
            }
        }
        by.Sort((a, b) => (a - plan.quay).sqrMagnitude.CompareTo((b - plan.quay).sqrMagnitude));
        foreach (var p in by)
        {
            if (plan.quayLandings.Count >= LandingsMost) break;
            if ((p - plan.quay).magnitude < LandingApart || plan.quayLandings.Exists(l => (l - p).magnitude < LandingApart)) continue;
            plan.quayLandings.Add(p);
        }
    }

    public static Vector2 Seaward(CityWork w, Vector2 p)
    {
        for (float r = 4f; r <= LandingWater * 2f; r += 4f)
            for (int k = 0; k < 16; k++)
            {
                var d = IslandShape.Compass(k * 22.5f);
                if (w.H(p + d * r) < 0f) return d;
            }
        return w.plan.seaward;
    }

    static bool ByWater(CityWork w, Vector2 p)
    {
        for (int k = 0; k < 8; k++)
        {
            var d = IslandShape.Compass(k * 45f);
            if (w.afloat ? !w.plan.plots.Exists(x => (x.at - (p + d * LandingWater)).magnitude < Mathf.Max(x.width, x.depth) * 0.5f) && w.H(p + d * LandingWater) < 0f : w.H(p + d * LandingWater) < 0f) return true;
        }
        return false;
    }

    internal static List<CityThing> LandingBollards(CityWork w, Vector2 l)
    {
        var to = Seaward(w, l);
        int from = w.plan.furniture.Count;
        CityFurnishing.Beside(w.plan, "bollard", l + to * 3f, to, 1f, 2f, to);
        CityFurnishing.Beside(w.plan, "bollard", l + to * 3f, to, -1f, 2f, to);
        return w.plan.furniture.GetRange(from, w.plan.furniture.Count - from);
    }
}
