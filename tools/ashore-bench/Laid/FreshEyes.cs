// The eight views a fresh city is judged by (#1792), fixed before it was drawn and found the same way in either plan, so the two ways can be set beside each other: f1 from a boat 300 m out, f2 on the landing, f3 the market, f4 the narrowest lane, f5 where families live, f6 the first sight of the great house, f7 out over it all from the highest street, f8 a street along the slope with its wall, f9 from a boat 100 m out, f0 down over the rail of the highest gallery (in a city with a second level: f9 along a bridge, f0 out from the great building's gallery); and fw and fs a corner with its well and one with its shrine, fa to fe the dead ends in turn from the market out.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class FreshEyes
{
    public const float Up = 1.65f;

    public static bool Is(string name) => name.Length == 2 && name[0] == 'f' && name[1] is >= '0' and <= '9' or 'w' or 's' or >= 'a' and <= 'e';

    public static bool IsOfATown(string name) => name.Length == 3 && name[0] is >= '1' and <= '9' && Is(name.Substring(1));

    static (Vector3, Vector3) AtItsReason(FreshTown town, Func<Vector2, float, Vector3> at)
    {
        var plan = town.laid.Plan;
        Vector2 thing = town.site.thing, to = (plan.market - thing).normalized;
        bool Clear(Vector2 from) => !plan.plots.Any(p => Enumerable.Range(0, 12).Any(k => new SquareOblong(p.at, p.front, p.width, p.depth).Off(Vector2.Lerp(from, thing, k / 12f)) < 1.2f));
        var stood = Enumerable.Range(0, 200).Select(k => (off: 34f - k / 25 * 3f, turn: (k % 25 - 12) * 0.13f)).Select(o => thing + new Vector2(to.x * Mathf.Cos(o.turn) - to.y * Mathf.Sin(o.turn), to.x * Mathf.Sin(o.turn) + to.y * Mathf.Cos(o.turn)) * o.off).Where(Clear).OrderBy(p => (p - thing - to * 30f).sqrMagnitude).DefaultIfEmpty(thing + to * 12f).First();
        return (at(stood, Up + 0.5f), at(thing + (thing - stood).normalized * 6f, 1.2f));
    }

    static Vector2 In(FreshTown town)
    {
        var market = town.laid.level.courts[1];
        return town.laid.level.ways.Where(w => w.main).SelectMany(w => Enumerable.Range(0, w.line.Count).Select(w.Flat)).Where(p => market.Off(p) > 0.5f).OrderBy(market.Off).First();
    }

    public static (Vector3, Vector3) OfATown(string name, FreshTown town, Func<Vector2, float> ground)
    {
        var plan = town.laid.Plan;
        Vector3 At(Vector2 p, float up) => new(p.x, Mathf.Max(0f, ground(p)) + up, p.y);
        var road = town.laid.level.ways.Where(w => w.outward).OrderBy(w => (w.Flat(w.line.Count - 1) - town.site.joins).magnitude).First();
        var from = Enumerable.Range(0, road.line.Count).Select(road.Flat).OrderBy(p => Mathf.Abs((p - plan.market).magnitude - 95f)).First();
        var side = new Vector2(town.site.toTheCity.y, -town.site.toTheCity.x);
        var above = plan.market + town.site.toTheCity * 95f + side * 35f;
        return name[2] switch
        {
            '1' => (At(from, Up), At(plan.market, 3f)),
            '2' => AtItsReason(town, At),
            '3' => (At(In(town), Up), At(plan.market, 1.4f)),
            '9' => (new Vector3(above.x, ground(plan.market) + 48f, above.y), At(plan.market, 0f)),
            _ => Of(name.Substring(1), plan, ground),
        };
    }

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
        (Vector3, Vector3) By(string kind)
        {
            var things = plan.furniture.Where(f => f.kind == kind && (f.at - great).magnitude > 40f && (f.at - plan.market).magnitude > 30f && plan.areas.Any(a => CityPlaces.IsPlace(a) && a.radius < 6f && (a.at - f.at).magnitude < a.radius)).ToList();
            float most = float.MinValue;
            (Vector3, Vector3) best = default;
            foreach (var t in things)
                foreach (var s in walked)
                    foreach (var p in s.way.points)
                    {
                        float far = (Flat(p) - t.at).magnitude;
                        if (far is < 8f or > 16f || Mathf.Abs(ground(t.at) - p.y) > 1.6f || plan.plots.Exists(o => new SquareOblong(o.at, o.front, o.width, o.depth) is var box && (box.Off(Flat(p)) < 1f || box.Off(Vector2.Lerp(Flat(p), t.at, 0.35f)) < 0.4f || box.Off(Vector2.Lerp(Flat(p), t.at, 0.7f)) < 0.4f))) continue;
                        float v = Homes(s, t.at, 26f) - Mathf.Abs(far - 10f) * 0.5f;
                        if (v > most) (most, best) = (v, (p + Vector3.up * Up, At(t.at, 0.9f)));
                    }
            return best;
        }
        if (plan.above is { } above && name[1] is '9' or '0') return Above(name[1], plan);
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
            case '9':
                return (new Vector3(plan.quay.x + plan.seaward.x * 100f, 2.4f, plan.quay.y + plan.seaward.y * 100f), At(plan.quay, 0f) is var foot ? new Vector3(foot.x, 26f, foot.z) : default);
            case '0':
                var rail = Best(s => s.name.Contains("Gallery"), (s, at, way) => ground(at) * 0.3f + Homes(s, at, 20f) - (at - plan.quay).magnitude * 0.04f);
                var on = Flat(rail.s.way.points[rail.k]);
                var out0 = Enumerable.Range(0, 24).Select(k => new Vector2(Mathf.Cos(k * Mathf.PI / 12f), Mathf.Sin(k * Mathf.PI / 12f))).OrderBy(o => ground(on + o * 9f)).First();
                float half = rail.s.way.halfWidth + 0.05f;
                var stood = on + out0 * half;
                return (new Vector3(stood.x, rail.s.way.points[rail.k].y + Up, stood.y), new Vector3(stood.x + out0.x * 9f, rail.s.way.points[rail.k].y - 14f, stood.y + out0.y * 9f));
            case 'w': return By("well-head");
            case 's': return By(CitySquares.Stone);
            case >= 'a' and <= 'e':
                var (s0, first) = FreshMeasured.DeadEnds(plan, walked).OrderBy(e => (Flat(e.first ? e.of.way.points[0] : e.of.way.points[^1]) - plan.market).magnitude).ElementAt(name[1] - 'a');
                var pts0 = s0.way.points;
                int end = first ? 0 : pts0.Count - 1, back = end;
                for (float gone = 0f; gone < 15f && (first ? back < pts0.Count - 1 : back > 0); back += first ? 1 : -1) gone = (Flat(pts0[back]) - Flat(pts0[end])).magnitude;
                return (pts0[back] + Vector3.up * Up, pts0[end] + Vector3.up * 1.1f);
            default:
                var other = Flat(Families() is var f ? f.s.way.points[f.k] : default);
                var w = Best(s => !StreetUpkeep.Lane(s), (s, at, way) => ((at - other).magnitude < 60f ? -20f : 0f) + Held(at, way) * 0.6f + Mathf.Min(3f, Mathf.Abs(ground(at + new Vector2(way.y, -way.x) * 17f) - ground(at - new Vector2(way.y, -way.x) * 17f))) + Ahead(at, way) * 0.3f);
                return Along(w.s, w.k, w.on);
        }
    }

    static (Vector3, Vector3) Above(char which, CityPlan plan)
    {
        var c = plan.above;
        var quay = plan.quay;
        if (which == '0')
        {
            var (hers, wide) = c.Stem(CityAbove.Queen, CityAbove.Gallery);
            var way = new Vector3(quay.x - hers.x, 0f, quay.y - hers.z).normalized;
            var rail = hers + way * (wide + CityAbove.GalleryWide - 0.45f) + Vector3.up * Up;
            return (rail, new Vector3(quay.x, 4f, quay.y));
        }
        var deck = c.Decks().Where(k => k != CityAbove.Queen && c.Ways(k).Length > 1).OrderByDescending(k => c.RoomsOf(k).Count() + c.Ways(k).Length * 2f - (new Vector2(c.Deck(k).at.x, c.Deck(k).at.z) - plan.market).magnitude * 0.03f).First();
        var span = c.spans.Where(s => s.from == deck || s.to == deck).OrderByDescending(s => c.RoomsOf(s.from == deck ? s.to : s.from).Count()).First();
        Vector3 a = span.from == deck ? span.a : span.b, b = span.from == deck ? span.b : span.a, along = (b - a).normalized;
        return (span.At(span.from == deck ? 0.12f : 0.88f) + Vector3.up * Up + Vector3.Cross(Vector3.up, along) * 0.25f, b + Vector3.up * 1.2f);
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
