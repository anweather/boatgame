using System.Collections.Generic;
using UnityEngine;

// A city's house forms and how a street mixes them (C47, the owner's choice for the bone city's rib house): each form says the plot it needs (width along the street, depth back from it); along a street each house plot is laid for a form and a hand (mirrored or not) from the seed, wide as its form needs, no two of one form and hand side by side and no form more than a third of the houses laid along the street (a place none of the eight fits is passed); a cross lane through the rows may move up to three such houses and lay them on a near street; a theme whose house gives no forms lays its plots as before.
public sealed class HouseForm
{
    public readonly string name;
    public readonly float width, depth, lean;

    public HouseForm(string name, float width, float depth, float lean = 0f)
    {
        this.name = name;
        this.width = width;
        this.depth = depth;
        this.lean = lean;
    }
}

public static class HouseForms
{
    public const int Hands = 2, OrderFrom = 4701, LeanFrom = 5041;
    public const float SideOnLean = 0.08f;

    public static readonly HouseForm[] Bone =
    {
        new HouseForm("low end-on", 5f, 9f),
        new HouseForm("loft", 5f, 9f),
        new HouseForm("side-on", 9f, 5f, SideOnLean),
        new HouseForm("double", 7.6f, 9f),
    };

    public static int Laid(HouseForm[] forms) => forms.Length * Hands;

    public static int Order(int seed, int key, int k, int laid)
    {
        int steps = 0;
        for (int s = 1; s < laid; s++)
            if (Coprime(s, laid)) steps++;
        int pick = Mathf.FloorToInt(Seeded.Unit(seed, key, OrderFrom) * steps) % Mathf.Max(1, steps), step = 1;
        for (int s = 1, n = 0; s < laid; s++)
            if (Coprime(s, laid) && n++ == pick) step = s;
        int from = Mathf.FloorToInt(Seeded.Unit(seed, key, OrderFrom + 1) * laid) % laid;
        return (from + step * k) % laid;
    }

    public static int[] Picks(HouseForm[] forms, int seed, int key)
    {
        int laid = Laid(forms);
        var picks = new int[laid];
        for (int k = 0; k < laid; k++) picks[k] = Order(seed, key, k, laid);
        float u = Seeded.Unit(seed, key, LeanFrom), sum = 0f;
        for (int f = 0; f < forms.Length; f++)
        {
            sum += forms[f].lean;
            if (u >= sum) continue;
            var leaned = new List<int>();
            foreach (int p in picks)
                if (p / Hands == f) leaned.Add(p);
            foreach (int p in picks)
                if (p / Hands != f) leaned.Add(p);
            return leaned.ToArray();
        }
        return picks;
    }

    static bool Coprime(int a, int b)
    {
        while (b != 0) (a, b) = (b, a % b);
        return a == 1;
    }

    public static int MostOfOne(int houses) => Mathf.Max(1, Mathf.CeilToInt(houses / 3f));

    public static int Key(Vector2 at) => Mathf.RoundToInt(at.x * 2f) * 73856093 ^ Mathf.RoundToInt(at.y * 2f) * 19349663;

    public static bool SideBySide(CityPlot a, CityPlot b)
    {
        if (Vector2.Dot(a.front, b.front) < 0.9f) return false;
        var off = b.at - a.at;
        float across = Vector2.Dot(off, a.front) + (b.depth - a.depth) * 0.5f;
        float along = Mathf.Abs(Vector2.Dot(off, a.Side));
        return Mathf.Abs(across) <= Beside && along - (a.width + b.width) * 0.5f <= CityPlans.PlotGap + Beside;
    }

    public const float Beside = 1.5f;

    static bool LikeOneBeside(List<CityPlot> plots, CityPlot plot)
    {
        foreach (var q in plots)
            if (q.form == plot.form && q.mirrored == plot.mirrored && q.type.forms == plot.type.forms && SideBySide(plot, q)) return true;
        return false;
    }

    public static int FrontAlong(CityWork w, CityStreet s, int side, BuildingType type, float depth, int most, float from, float to = float.MaxValue)
    {
        var forms = type.forms;
        int laid = Laid(forms);
        var pts = s.way.points;
        float half = s.way.halfWidth + CityPlans.StreetClear + CityPlans.PlotGap, length = Mathf.Min(s.way.Length, to), narrowest = float.MaxValue;
        foreach (var f in forms) narrowest = Mathf.Min(narrowest, f.width);
        if (!w.formed.TryGetValue(s, out var mine)) w.formed[s] = mine = new List<CityPlot>();
        Vector2 At(float t, out Vector2 dir)
        {
            float walked = 0f;
            dir = Vector2.up;
            for (int k = 1; k < pts.Count; k++)
            {
                var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
                var b = new Vector2(pts[k].x, pts[k].z);
                float len = (b - a).magnitude;
                if (len < 1e-3f) continue;
                dir = (b - a) / len;
                if (walked + len >= t) return a + dir * (t - walked);
                walked += len;
            }
            return new Vector2(pts[pts.Count - 1].x, pts[pts.Count - 1].z);
        }
        int placed = 0;
        float edge = from;
        for (int guard = 0; guard < 4096 && placed < most && edge + narrowest <= length; guard++)
        {
            mine.RemoveAll(p => !w.Placed(p));
            var counts = new int[forms.Length];
            foreach (var p in mine) counts[p.form]++;
            var start = At(edge, out _);
            int key = Key(start);
            CityPlot put = null;
            float deepestRefused = 0f;
            var picks = Picks(forms, w.seed, key);
            for (int k = 0; k < laid && put == null; k++)
            {
                int pick = picks[k], form = pick / Hands;
                bool mirrored = pick % Hands == 1;
                var f = forms[form];
                if (edge + f.width > length || counts[form] + 1 > MostOfOne(mine.Count + 1)) continue;
                var c = At(edge + f.width * 0.5f, out var dir);
                var normal = new Vector2(-dir.y, dir.x) * side;
                bool mixRefused = false;
                foreach (float d in new[] { depth, Mathf.Min(depth, Mathf.Max(f.depth + CityPlans.PlotGap, depth * 0.6f)) })
                {
                    if (d < f.depth) continue;
                    var plot = new CityPlot { type = type, at = c + normal * (half + d * 0.5f), front = -normal, width = f.width, depth = d, form = form, mirrored = mirrored };
                    if (LikeOneBeside(w.plan.plots, plot))
                    {
                        mixRefused = true;
                        continue;
                    }
                    put = w.Put(type, plot.at, plot.front, plot.width, plot.depth);
                    if (put == null) continue;
                    put.form = form;
                    put.mirrored = mirrored;
                    put.street = s;
                    put.side = side;
                    put.fallback = f.depth < deepestRefused;
                    break;
                }
                if (put == null && !mixRefused) deepestRefused = Mathf.Max(deepestRefused, f.depth);
            }
            if (put == null)
            {
                edge += narrowest * 0.5f;
                continue;
            }
            if (put.fallback)
            {
                CityOpen.Keep(w, put);
                edge += put.width + CityPlans.PlotGap;
                continue;
            }
            mine.Add(put);
            placed++;
            edge += put.width + CityPlans.PlotGap;
        }
        return placed;
    }

    public static List<CityPlot> Elsewhere(CityWork w, CityStreet near, BuildingType house, int want)
    {
        var laid = new List<CityPlot>();
        var at = CityLayouts.Mid(near);
        var order = w.plan.streets.FindAll(s => s != near && s.kind != CityStreetKind.Bridge && w.serves(s));
        order.Sort((a, b) => (CityLayouts.Mid(a) - at).sqrMagnitude.CompareTo((CityLayouts.Mid(b) - at).sqrMagnitude));
        for (int k = 0; k < Mathf.Min(order.Count, ElsewhereStreets) && laid.Count < want; k++)
            foreach (int side in new[] { 1, -1 })
            {
                if (laid.Count >= want) break;
                int before = w.plan.plots.Count;
                w.FrontAlong(order[k], side, _ => house, w.narrow, w.shallow, want - laid.Count);
                for (int i = before; i < w.plan.plots.Count; i++) laid.Add(w.plan.plots[i]);
            }
        return laid;
    }

    public const int ElsewhereStreets = 40, RungMostHouses = 3;

    public static bool Spared(CityPlan plan, List<CityPlot> away)
    {
        foreach (var x in away)
        {
            if (x.street == null) continue;
            var counts = new Dictionary<int, int>();
            int n = 0;
            foreach (var p in plan.plots)
            {
                if (p.street != x.street || p.form < 0 || away.Contains(p)) continue;
                n++;
                counts[p.form] = counts.TryGetValue(p.form, out int c) ? c + 1 : 1;
            }
            foreach (int c in counts.Values)
                if (c > MostOfOne(n)) return false;
        }
        return true;
    }

    public static int Balance(CityWork w)
    {
        var plan = w.plan;
        var forms = plan.theme.Of(BuildingRole.House)?.forms;
        if (forms == null) return 0;
        var byStreet = new Dictionary<CityStreet, List<CityPlot>>();
        foreach (var p in plan.plots)
        {
            if (p.form < 0 || p.street == null) continue;
            if (!byStreet.TryGetValue(p.street, out var list)) byStreet[p.street] = list = new List<CityPlot>();
            list.Add(p);
        }
        int changed = 0;
        foreach (var list in byStreet.Values)
        {
            int most = MostOfOne(list.Count);
            var counts = new int[forms.Length];
            foreach (var p in list) counts[p.form]++;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var p = list[i];
                if (counts[p.form] <= most) continue;
                for (int g = 0, done = 0; g < forms.Length && done == 0; g++)
                {
                    if (g == p.form || counts[g] + 1 > most || forms[g].width > p.width + 1e-4f || forms[g].depth > p.depth + 1e-4f) continue;
                    foreach (bool mirrored in new[] { p.mirrored, !p.mirrored })
                    {
                        var trial = new CityPlot { type = p.type, at = p.at, front = p.front, width = forms[g].width, depth = p.depth, form = g, mirrored = mirrored };
                        if (plan.plots.Exists(q => q != p && q.form == g && q.mirrored == mirrored && SideBySide(trial, q))) continue;
                        counts[p.form]--;
                        counts[g]++;
                        p.form = g;
                        p.mirrored = mirrored;
                        p.width = forms[g].width;
                        changed++;
                        done = 1;
                        break;
                    }
                }
            }
        }
        return changed;
    }
}
