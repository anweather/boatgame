// The eight views a fresh city is judged by (#1792), fixed before it was drawn and found the same way in either plan, so the two ways can be set beside each other: f1 from a boat 300 m out, f2 on the landing, f3 the market, f4 the narrowest lane, f5 where families live, f6 the first sight of the great house, f7 out over it all from the highest street, f8 a street along the slope with its wall.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class FreshEyes
{
    public const float Up = 1.65f;

    public static bool Is(string name) => name.Length == 2 && name[0] == 'f' && name[1] is >= '1' and <= '8';

    public static (Vector3, Vector3) Of(string name, CityPlan plan, Func<Vector2, float> ground)
    {
        Vector3 At(Vector2 p, float up) => new(p.x, Mathf.Max(0f, ground(p)) + up, p.y);
        var walked = plan.streets.Where(s => s.kind != CityStreetKind.Bridge && s.Length > 24f).ToList();
        Vector2 Flat(Vector3 p) => new(p.x, p.z);
        int Homes(CityStreet s, Vector2 at, float within) => plan.plots.Count(p => CityPlans.Home(p) && (p.at - at).magnitude < within);
        (Vector3, Vector3) Along(CityStreet s, int k, bool on, float down = 0.4f)
        {
            var pts = s.way.points;
            int step = Mathf.Max(1, Mathf.RoundToInt(14f / Mathf.Max(0.5f, s.Length / (pts.Count - 1)))), to = Mathf.Clamp(k + (on ? step : -step), 0, pts.Count - 1);
            return (new Vector3(pts[k].x, pts[k].y + Up, pts[k].z), new Vector3(pts[to].x, pts[to].y + Up - down, pts[to].z));
        }
        (CityStreet s, int k, bool on) Best(Func<CityStreet, bool> may, Func<CityStreet, Vector2, Vector2, float> score)
        {
            (CityStreet, int, bool) best = (walked[0], 0, true);
            float most = float.MinValue;
            foreach (var s in walked.Where(may))
                for (int k = 0; k < s.way.points.Count; k++)
                    foreach (bool on in new[] { true, false })
                    {
                        int far = k + (on ? 4 : -4);
                        if (far < 0 || far >= s.way.points.Count) continue;
                        var stood = Flat(s.way.points[k]);
                        if (plan.plots.Exists(p => new SquareOblong(p.at, p.front, p.width, p.depth).Off(stood) < 1.2f)) continue;
                        float v = score(s, Flat(s.way.points[k]), (Flat(s.way.points[far]) - Flat(s.way.points[k])).normalized);
                        if (v > most) (most, best) = (v, (s, k, on));
                    }
            return best;
        }
        float Ahead(Vector2 at, Vector2 way) => plan.plots.Count(p => (p.at - at).magnitude < 34f && Vector2.Dot((p.at - at).normalized, way) > 0.5f);
        int Beside(Vector2 at, Vector2 way, float hand) => plan.plots.Count(p => (p.at - at).magnitude < 26f && Vector2.Dot(p.at - at, way) > 2f && Vector2.Dot(p.at - at, new Vector2(way.y, -way.x)) * hand > 0f);
        float Held(Vector2 at, Vector2 way) => Mathf.Min(Beside(at, way, 1f), Beside(at, way, -1f)) * 1.5f - plan.areas.Count(a => a.kind == CityOpen.Green && (a.at - at).magnitude < 30f) * 6f;
        (CityStreet s, int k, bool on) Families() => Best(s => !StreetUpkeep.Lane(s) && !s.main, (s, at, way) => Ahead(at, way) + Homes(s, at, 30f) * 0.2f + Held(at, way));
        var great = plan.great?.at ?? plan.market;
        switch (name[1])
        {
            case '1':
                var boat = plan.quay + plan.seaward * 300f;
                return (new Vector3(boat.x, 2.4f, boat.y), At(plan.market, 6f));
            case '2': return (At(plan.quay + plan.seaward * 6f, 0f) + Vector3.up * 3.2f, At(plan.quay - plan.seaward * 24f, 2.4f));
            case '3':
                var from = plan.market + (plan.quay - plan.market).normalized * (plan.marketRadius * 0.45f);
                return (At(from, Up), At(plan.market - (plan.quay - plan.market).normalized * 12f, 1.8f));
            case '4':
                var l = Best(s => StreetUpkeep.Lane(s), (s, at, way) => Ahead(at, way) - s.way.halfWidth * 2f);
                return Along(l.s, l.k, l.on);
            case '5':
                var h = Families();
                return Along(h.s, h.k, h.on);
            case '6':
                var g = Best(_ => true, (s, at, way) => (great - at).magnitude is var d && d > 45f && d < 240f && (Seen(ground, At(at, Up), At(great, 6f)) || d > 60f && Seen(ground, At(at, Up), At(great, 13f))) ? Vector2.Dot(way, (great - at).normalized) * 3f + (s.main ? 2f : 0f) - Mathf.Abs(d - 70f) * 0.02f - (Seen(ground, At(at, Up), At(great, 6f)) ? 0f : 3f) : -9f);
                return (Along(g.s, g.k, g.on).Item1, At(great, 3f));
            case '7':
                var o = Best(_ => true, (s, at, way) => ground(at) * 0.4f + Vector2.Dot(way, (plan.quay - at).normalized) * 2f - Mathf.Max(0f, (at - plan.market).magnitude - 220f) * 0.1f);
                return (Along(o.s, o.k, o.on).Item1 + Vector3.up * 1.5f, At(Vector2.Lerp(plan.market, plan.quay, 0.4f), 0f));
            default:
                var other = Flat(Families() is var f ? f.s.way.points[f.k] : default);
                var w = Best(s => !StreetUpkeep.Lane(s), (s, at, way) => ((at - other).magnitude < 60f ? -20f : 0f) + Held(at, way) * 0.6f + Mathf.Min(3f, Mathf.Abs(ground(at + new Vector2(way.y, -way.x) * 17f) - ground(at - new Vector2(way.y, -way.x) * 17f))) + Ahead(at, way) * 0.3f);
                return Along(w.s, w.k, w.on);
        }
    }

    static bool Seen(Func<Vector2, float> ground, Vector3 eye, Vector3 at)
    {
        for (float t = 0.05f; t < 0.85f; t += 0.05f)
        {
            var p = Vector3.Lerp(eye, at, t);
            if (ground(new Vector2(p.x, p.z)) > p.y) return false;
        }
        return true;
    }
}
