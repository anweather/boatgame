using System.Collections.Generic;
using UnityEngine;

// The play greens a city keeps among its homes (C87): a run of plots side by side, a pair or one, given up for a green where the homes are farthest from one, its play things and the path to them.
public static class CityGreens
{
    public const int GreenLeast = 3;
    public const float RowAlong = 6f, RowAcross = 1.5f, RowAligned = 0.95f, MajorAway = 80f, PlayGap = 1.2f, PlayKerb = 1.5f, PairShare = 0.75f, SingleLeast = 150f;

    static bool Beside(CityPlot a, CityPlot b, out float along)
    {
        along = Vector2.Dot(b.at - a.at, a.Side);
        if (Vector2.Dot(a.front, b.front) < RowAligned) return false;
        float across = Vector2.Dot(b.at - a.at, a.front) + (b.depth - a.depth) * 0.5f;
        return Mathf.Abs(across) <= RowAcross && Mathf.Abs(along) - (a.width + b.width) * 0.5f <= RowAlong;
    }

    static List<CityPlot> Run(List<CityPlot> homes, CityPlot from, int length)
    {
        var run = new List<CityPlot> { from };
        var at = from;
        while (run.Count < length)
        {
            CityPlot next = null;
            float nearest = float.MaxValue;
            foreach (var q in homes)
            {
                if (run.Contains(q) || !Beside(at, q, out float along) || along <= 0f || along >= nearest) continue;
                nearest = along;
                next = q;
            }
            if (next == null) return null;
            run.Add(next);
            at = next;
        }
        return run;
    }

    internal static void Greens(CityWork w, BuildingType house)
    {
        var plan = w.plan;
        var homes = plan.plots.FindAll(p => p.type == house && !p.byYard && !p.row);
        if (homes.Count < GreenLeast) return;
        int quarters = CityOpen.Quarters(homes.Count);
        float turn = Seeded.Unit(w.seed, CityOpen.GreenFrom) * Mathf.PI * 2f;
        float Angle(CityPlot p)
        {
            var d = p.at - plan.market;
            return Mathf.Repeat(Mathf.Atan2(d.y, d.x) - turn, Mathf.PI * 2f);
        }
        homes.Sort((a, b) => Angle(a).CompareTo(Angle(b)));
        for (int q = 0; q < quarters; q++)
        {
            var mine = homes.GetRange(homes.Count * q / quarters, homes.Count * (q + 1) / quarters - homes.Count * q / quarters);
            mine.RemoveAll(p => !plan.plots.Contains(p));
            if (mine.Count < GreenLeast) continue;
            var mean = Vector2.zero;
            foreach (var p in mine) mean += p.at;
            mean /= mine.Count;
            bool four = Seeded.Unit(w.seed, CityOpen.GreenFrom + 1, q) < 0.5f;
            List<CityPlot> best = null;
            foreach (int length in four ? new[] { CityOpen.GreenMost, GreenLeast } : new[] { GreenLeast, CityOpen.GreenMost })
            {
                float most = float.MaxValue;
                foreach (var p in mine)
                {
                    var run = Run(mine, p, length);
                    if (run == null || !Clear(w, run) || house.forms != null && !HouseForms.Spared(plan, run)) continue;
                    var c = Vector2.zero;
                    foreach (var r in run) c += r.at;
                    c /= run.Count;
                    float score = (c - mean).magnitude + (p.street != null && p.street.rank == RoadRank.Major ? MajorAway : 0f);
                    if (score >= most) continue;
                    most = score;
                    best = run;
                }
                if (best != null) break;
            }
            best ??= Pair(w, mine, house) ?? Short(w, mine, mean) ?? Single(mine, mean);
            if (best == null) continue;
            Lay(w, best);
        }
    }

    static List<CityPlot> Pair(CityWork w, List<CityPlot> homes, BuildingType house)
    {
        float least = GreenLeast * house.width * house.depth * PairShare;
        List<CityPlot> best = null;
        float most = float.MaxValue;
        foreach (var a in homes)
            foreach (var b in homes)
            {
                if (a == b || Vector2.Dot(a.front, b.front) > -RowAligned || Mathf.Abs(Vector2.Dot(b.at - a.at, a.Side)) > RowAcross) continue;
                float apart = Mathf.Abs(Vector2.Dot(b.at - a.at, a.front)) - (a.depth + b.depth) * 0.5f;
                float area = Mathf.Max(a.width, b.width) * (a.depth + b.depth);
                if (apart > RowAcross || area < least || apart >= most || !Clear(w, new List<CityPlot> { a, b })) continue;
                most = apart;
                best = new List<CityPlot> { a, b };
            }
        return best;
    }

    static List<CityPlot> Short(CityWork w, List<CityPlot> homes, Vector2 mean)
    {
        List<CityPlot> best = null;
        foreach (var p in homes)
        {
            var run = Run(homes, p, GreenLeast - 1);
            if (run == null || !Clear(w, run)) continue;
            float area = 0f;
            foreach (var q in run) area += q.width * q.depth;
            if (area < SingleLeast) continue;
            if (best == null || (p.at - mean).sqrMagnitude < (best[0].at - mean).sqrMagnitude) best = run;
        }
        return best;
    }

    static List<CityPlot> Single(List<CityPlot> homes, Vector2 mean)
    {
        CityPlot best = null;
        foreach (var p in homes)
            if (p.width * p.depth >= SingleLeast && (best == null || (p.at - mean).sqrMagnitude < (best.at - mean).sqrMagnitude)) best = p;
        return best == null ? null : new List<CityPlot> { best };
    }

    public static CityArea Rect(List<CityPlot> run)
    {
        var first = run[0];
        var side = first.Side;
        float lo = float.MaxValue, hi = float.MinValue, near = float.MaxValue, far = float.MinValue;
        foreach (var p in run)
        {
            float along = Vector2.Dot(p.at - first.at, side), across = Vector2.Dot(p.at - first.at, first.front);
            float halfAlong = Mathf.Abs(Vector2.Dot(p.Side, side)) > 0.5f ? p.width * 0.5f : p.depth * 0.5f;
            float halfAcross = Mathf.Abs(Vector2.Dot(p.front, first.front)) > 0.5f ? p.depth * 0.5f : p.width * 0.5f;
            lo = Mathf.Min(lo, along - halfAlong);
            hi = Mathf.Max(hi, along + halfAlong);
            near = Mathf.Min(near, across - halfAcross);
            far = Mathf.Max(far, across + halfAcross);
        }
        if (run.Count > 2 || Vector2.Dot(run[run.Count - 1].front, first.front) > 0f)
        {
            float edge = float.MaxValue;
            foreach (var p in run) edge = Mathf.Min(edge, Vector2.Dot(p.at - first.at, first.front) + p.depth * 0.5f);
            float shallow = float.MaxValue;
            foreach (var p in run) shallow = Mathf.Min(shallow, p.depth);
            far = edge;
            near = edge - shallow;
        }
        var at = first.at + side * ((lo + hi) * 0.5f) + first.front * ((near + far) * 0.5f);
        return new CityArea { kind = CityOpen.Green, at = at, front = first.front, width = hi - lo, depth = far - near, plots = run.Count };
    }

    static bool Clear(CityWork w, List<CityPlot> run)
    {
        var plan = w.plan;
        var a = Rect(run);
        var side = new Vector2(a.front.y, -a.front.x);
        for (float y = -a.depth * 0.5f + 0.5f; y <= a.depth * 0.5f - 0.5f; y += CityPlans.Cell)
            for (float x = -a.width * 0.5f + 0.5f; x <= a.width * 0.5f - 0.5f; x += CityPlans.Cell)
            {
                byte state = w.State(a.at + side * x + a.front * y);
                if (state == CityWork.Road || state == CityWork.Kept) return false;
            }
        foreach (var p in plan.plots)
        {
            if (run.Contains(p) || (p.at - a.at).magnitude > (a.width + a.depth + p.width + p.depth) * 0.5f) continue;
            foreach (var q in p.Points(1f))
            {
                var d = q - a.at;
                if (Mathf.Abs(Vector2.Dot(d, side)) < a.width * 0.5f - 0.5f && Mathf.Abs(Vector2.Dot(d, a.front)) < a.depth * 0.5f - 0.5f) return false;
            }
        }
        return true;
    }

    static void Lay(CityWork w, List<CityPlot> run)
    {
        var plan = w.plan;
        var green = Rect(run);
        foreach (var p in run) w.Unplace(p);
        w.MarkPlot(new CityPlot { type = run[0].type, at = green.at, front = green.front, width = green.width, depth = green.depth });
        Play(plan, green);
        plan.areas.Add(green);
    }

    public static void Play(CityPlan plan, CityArea green)
    {
        var things = CityOpen.PlayOf(plan.theme);
        var side = new Vector2(green.front.y, -green.front.x);
        float wide = green.width - 2f * PlayGap, deep = green.depth - PlayKerb - PlayGap;
        var rows = new List<List<KitType>> { new() };
        float x = 0f, rowDeep = 0f, y = 0f;
        var rowY = new List<float> { 0f };
        foreach (var t in things)
        {
            if (t.frontage > wide || t.depth > deep) continue;
            if (x + t.frontage > wide)
            {
                y += rowDeep + PlayGap;
                x = 0f;
                rowDeep = 0f;
                rows.Add(new List<KitType>());
                rowY.Add(y);
            }
            if (y + t.depth > deep)
            {
                rows.RemoveAt(rows.Count - 1);
                break;
            }
            rows[rows.Count - 1].Add(t);
            x += t.frontage + PlayGap;
            rowDeep = Mathf.Max(rowDeep, t.depth);
        }
        for (int i = 0; i < rows.Count; i++)
        {
            float used = -PlayGap;
            foreach (var t in rows[i]) used += t.frontage + PlayGap;
            float at = -used * 0.5f;
            foreach (var t in rows[i])
            {
                var c = green.at + side * (at + t.frontage * 0.5f) + green.front * (green.depth * 0.5f - PlayKerb - rowY[i] - t.depth * 0.5f);
                green.things.Add(new CityThing { kind = t.name, at = c, facing = green.front });
                at += t.frontage + PlayGap;
            }
        }
    }
}
