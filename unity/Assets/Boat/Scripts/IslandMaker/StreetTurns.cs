using System.Collections.Generic;
using UnityEngine;

// What is done with a street that would climb more than Steepest, 1 in 1 (#1783, brief 495: "turn it along the hill, or end it at a stair"): where two heights it must meet stand too near one another for that, its line between them is led aside along the hill and back (Turned), one turn or two, whichever is shortest and clear of every house, street and square; and an end that hangs over or lies under the street it runs into is brought to it over its last metres (Ends), which are laid in steps (City/Look/StreetSteps).
public static class StreetTurns
{
    public const float Steepest = 0.95f, Asks = 0.85f, EndsAt = 0.8f, Widest = 14f, Clear = 0.4f, NearItsEnd = 3f, LooksEvery = 0.8f, EndOff = 0.05f, EndWithin = 0.5f, WellInside = 1.5f;
    public const int Most = 6;

    public static void Turned(CityPlan plan, CityStreet s, System.Func<Vector3, float> atAnEnd, System.Func<Vector3, float> between)
    {
        var pts = s.way.points;
        for (int turn = 0; turn < Most; turn++)
        {
            int last = -1;
            float height = 0f, run = 0f;
            bool any = false;
            for (int k = 0; k < pts.Count && !any; k++)
            {
                if (k > 0) run += Flat(pts[k] - pts[k - 1]).magnitude;
                float y = k == 0 || k == pts.Count - 1 ? atAnEnd(pts[k]) : between(pts[k]);
                if (float.IsNaN(y)) continue;
                float rise = Mathf.Abs(y - height);
                if (last >= 0 && rise > Steepest * run && Aside(plan, s, last, k, rise / Asks) is { } line)
                {
                    pts.RemoveRange(last + 1, k - last - 1);
                    for (int i = line.Count - 1; i >= 0; i--) pts.Insert(last + 1, line[i]);
                    StreetGrades.Pointed(pts);
                    s.way.Seal();
                    any = true;
                }
                (last, height, run) = (k, y, 0f);
            }
            if (!any) return;
        }
    }

    static List<Vector3> Aside(CityPlan plan, CityStreet s, int from, int to, float length)
    {
        var pts = s.way.points;
        Vector2 a = new(pts[from].x, pts[from].z), b = new(pts[to].x, pts[to].z);
        float straight = (b - a).magnitude;
        var on = straight > 0.1f ? (b - a) / straight : Vector2.right;
        var aside = new Vector2(on.y, -on.x);
        var known = s.aside.Find(k => (k.from - a).sqrMagnitude < 1e-4f && (k.to - b).sqrMagnitude < 1e-4f).line;
        var best = known;
        for (int turns = 1; known == null && turns <= 3; turns++)
        {
            float wide = Mathf.Sqrt(Mathf.Max(0f, length * length - straight * straight)) / (2f * turns);
            if (turns > 1) wide = Mathf.Sqrt(Mathf.Max(0f, length * length - straight * straight)) / (2f * (turns - 1) + 2f);
            if (wide > Widest) continue;
            foreach (float hand in new[] { 1f, -1f })
            {
                var line = new List<Vector2>();
                for (int t = 0; t < turns; t++) line.Add(Vector2.Lerp(a, b, (t + 0.5f) / turns) + aside * (wide * hand * (t % 2 == 0 ? 1f : -1f)));
                if (best == null && IsClear(plan, s, a, line, b)) best = line;
            }
        }
        if (known == null && best != null) s.aside.Add((a, b, best));
        return best?.ConvertAll(p => new Vector3(p.x, (pts[from].y + pts[to].y) * 0.5f, p.y));
    }

    static bool IsClear(CityPlan plan, CityStreet s, Vector2 a, List<Vector2> line, Vector2 b)
    {
        var all = new List<Vector2>(line) { b };
        var last = a;
        float half = s.way.halfWidth;
        foreach (var to in all)
        {
            int n = Mathf.CeilToInt((to - last).magnitude / LooksEvery);
            for (int i = 1; i <= n; i++)
            {
                var p = Vector2.Lerp(last, to, i / (float)n);
                if (OnAPlot(plan, p, half + Clear)) return false;
                if ((p - a).magnitude >= half + NearItsEnd && (p - b).magnitude >= half + NearItsEnd && ByAnother(plan, s, p, half + Clear)) return false;
            }
            last = to;
        }
        return true;
    }

    static bool ByAnother(CityPlan plan, CityStreet s, Vector2 p, float clear)
    {
        foreach (var o in plan.streets)
            if (o != s && o.way.Near(p) && o.way.Nearest(p, out _) < o.way.halfWidth + clear) return true;
        foreach (var q in plan.areas)
            if (LevelPlaces.Is(q) && LevelPlaces.Off(q, p) < clear) return true;
        return false;
    }

    static bool OnAPlot(CityPlan plan, Vector2 p, float clear)
    {
        foreach (var o in plan.plots)
        {
            var d = p - o.Building;
            if (d.sqrMagnitude > 1600f) continue;
            var f = o.front.sqrMagnitude > 1e-6f ? o.front.normalized : Vector2.up;
            if (Mathf.Abs(Vector2.Dot(d, f)) < o.BuildingDepth * 0.5f + clear && Mathf.Abs(d.x * f.y - d.y * f.x) < o.BuildingWidth * 0.5f + clear) return true;
        }
        return false;
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    public static void Ends(CityPlan plan, CityStreet s, List<CityStreet> all, System.Func<CityPlan, Vector3, bool> letGo)
    {
        if (s.island) return;
        var pts = s.way.points;
        var kept = StreetBedLaying.Kept(plan, s);
        foreach (bool first in new[] { true, false })
        {
            int end = first ? 0 : pts.Count - 1, on = first ? 1 : -1;
            var at = Flat(pts[end]);
            if (StreetBedLaying.StairAt(plan, s, pts[end])) continue;
            CityStreet into = null;
            float best = EndWithin, y = 0f;
            bool placed = LevelPlaces.Held(plan, s, at, out float top) && !plan.areas.Exists(a => a.shelf != null && a.shelf.Off(at) is > -WellInside and < SquareShelf.Least);
            foreach (var o in all)
            {
                if (o == s || !o.way.Near(at)) continue;
                float off = o.way.Nearest(at, out float theirs) - o.way.halfWidth;
                if (off >= best) continue;
                (best, into, y) = (off, o, theirs);
            }
            if (placed) (into, y) = (s, top);
            if (into == null || Mathf.Abs(y - pts[end].y) <= EndOff || into.rank > s.rank && AtItsEnd(into, at)) continue;
            float gone = 0f;
            for (int k = end; k >= 0 && k < pts.Count; k += on)
            {
                if (k != end) gone += Flat(pts[k] - pts[k - on]).magnitude;
                float to = Mathf.Clamp(pts[k].y, y - gone * EndsAt, y + gone * EndsAt);
                if (Mathf.Abs(to - pts[k].y) < 0.01f || k != end && (kept[k] && !letGo(plan, pts[k]) || LevelPlaces.Held(plan, s, Flat(pts[k]), out _))) break;
                pts[k] = new Vector3(pts[k].x, to, pts[k].z);
            }
        }
    }

    static bool AtItsEnd(CityStreet s, Vector2 at) => Mathf.Min((Flat(s.way.points[0]) - at).magnitude, (Flat(s.way.points[^1]) - at).magnitude) < s.way.halfWidth + StreetBedLaying.MeetWithin;
}
