// The graded quarter experiment's entry (#1319): e1319 <folder> lays the valley's fishing quarter as the game does and graded by where each house stands, prints the houses by row and how the front by the landing stands out from a boat, and draws plan.png and the eye-height views before and after into the folder.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class E1319Program
{
    public const int ViewWide = 720, ViewHigh = 360;
    static readonly Vector2 Landing = new(254f, 190f);

    public static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1319";
        Directory.CreateDirectory(folder);
        var g = SettlementGrounds.Valley;
        var game = FishingQuarter.Lay(g);
        var before = FishingQuarterTrial.Lay(g, false, out var gradesBefore);
        var after = FishingQuarterTrial.Lay(g, true, out var gradesAfter);
        bool same = game.houses.Count == before.houses.Count && game.houses.Zip(before.houses).All(p => p.First.seed == p.Second.seed && p.First.pad.centre == p.Second.pad.centre && p.First.wide == p.Second.wide && p.First.boards == p.Second.boards && p.First.chimney == p.Second.chimney);
        Console.WriteLine($"the trial ungraded lays the game's quarter house for house: {same} ({game.houses.Count} houses)");
        var boat = Boat(g);
        Console.WriteLine($"the boat: {boat.x:0},{boat.y:0}, {Vector2.Distance(boat, Landing):0} m from the landing, water {WaterAt(g, boat.x, boat.y):0.0} over ground {g.Height(boat.x, boat.y):0.0}");
        Table("before (the game's draws)", before, gradesBefore, g, boat);
        Table("after (graded by where each house stands)", after, gradesAfter, g, boat);
        Plan(g, before, gradesBefore).pic.Save(Path.Combine(folder, "plan-before.png"));
        E1319Sheet.Beside(Plan(g, before, gradesBefore).pic, Plan(g, after, gradesAfter).pic).Save(Path.Combine(folder, "plan.png"));
        var views = new List<(string name, Vector3 eye, Vector3 at, float fov)>
        {
            ("boat", new Vector3(boat.x, g.Water + 1.5f, boat.y), new Vector3(Landing.x, g.Water + 4f, Landing.y + 25f), 50f),
            ("across", new Vector3(240f, 0f, 158f), new Vector3(240f, 4f, 214f), 70f),
            ("landing", new Vector3(253f, 0f, 194f), new Vector3(230f, 2.5f, 205f), 75f),
            ("road-west", new Vector3(182f, 0f, 203f), new Vector3(214f, 1.5f, 196f), 70f),
            ("road-east", new Vector3(300f, 0f, 207f), new Vector3(268f, 1.5f, 197f), 70f),
            ("lane-up", new Vector3(212f, 0f, 204f), new Vector3(218f, 4f, 236f), 70f),
        };
        var rows = new List<E1319Sheet>();
        foreach (var v in views)
        {
            var eye = v.eye;
            if (v.name != "boat") eye.y = Worked(g, before).Height(eye.x, eye.z) + 1.7f;
            var at = v.at;
            if (v.name != "boat") at.y += Worked(g, before).Height(at.x, at.z);
            var a = View(g, before, gradesBefore, eye, at, v.fov);
            var b = View(g, after, gradesAfter, eye, at, v.fov);
            rows.Add(E1319Sheet.Beside(a, b));
            Console.WriteLine($"view {v.name}: eye {eye.x:0},{eye.z:0} at {eye.y:0.0} m");
        }
        E1319Sheet.Above(rows.Take(3).ToArray()).Save(Path.Combine(folder, "views-water.png"));
        E1319Sheet.Above(rows.Skip(3).ToArray()).Save(Path.Combine(folder, "views-street.png"));
        return 0;
    }

    static Vector2 Boat(ISettlementGround g)
    {
        var river = g.Marks.LineOf(FishingQuarter.River);
        Vector2 best = river[0];
        float bestOff = float.MaxValue;
        for (int i = 1; i < river.Length; i++)
            for (float t = 0f; t <= 1f; t += 0.02f)
            {
                var p = Vector2.Lerp(river[i - 1], river[i], t);
                float off = Mathf.Abs(Vector2.Distance(p, Landing) - 150f);
                if (off < bestOff && g.Height(p.x, p.y) < WaterAt(g, p.x, p.y) - 0.5f)
                {
                    bestOff = off;
                    best = p;
                }
            }
        return best;
    }

    static float WaterAt(ISettlementGround g, float x, float z) => Mathf.Max(g.Water, g.WaterAt(x, z));

    static readonly Dictionary<QuarterPlan, GroundWorks> worked = new();

    static GroundWorks Worked(ISettlementGround g, QuarterPlan plan)
    {
        if (!worked.TryGetValue(plan, out var w)) worked[plan] = w = new GroundWorks(g.Height, (x, z) => GroundWorks.Stands(false), plan.pads);
        return w;
    }

    static Vector2 Centre(QuarterHouse h) => h.pad.World(new Vector2(0f, -h.pad.deep * 0.5f + FishingQuarter.Apron + h.deep * 0.5f));

    static float Ridge(QuarterHouse h) => h.eaves + h.rise;

    static void Table(string title, QuarterPlan plan, List<QuarterGrade> grades, ISettlementGround g, Vector2 boat)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        Console.WriteLine("  where                          houses  wide m  floor m2  ridge m  boards  chimney  2 floors  sign");
        var landingAt = Landing;
        void Row(string name, Func<int, bool> pick)
        {
            var idx = Enumerable.Range(0, plan.houses.Count).Where(pick).ToList();
            if (idx.Count == 0) return;
            var hs = idx.Select(i => plan.houses[i]).ToList();
            Console.WriteLine($"  {name,-30} {idx.Count,6}  {hs.Average(h => h.wide),6:0.0}  {hs.Average(h => h.wide * h.deep),8:0.0}  {hs.Average(Ridge),7:0.0}  {100f * hs.Count(h => h.boards) / hs.Count,5:0}%  {100f * hs.Count(h => h.chimney) / hs.Count,6:0}%  {idx.Count(i => grades[i].floors == 2),8}  {idx.Count(i => grades[i].sign != QuarterSign.None),4}");
        }
        Row("front row within 40 m of landing", i => plan.houses[i].row == 0 && Vector2.Distance(Centre(plan.houses[i]), landingAt) < 40f);
        Row("front row further along", i => plan.houses[i].row == 0 && Vector2.Distance(Centre(plan.houses[i]), landingAt) >= 40f);
        Row("second row", i => plan.houses[i].row == 1);
        Row("hill rows (third and up)", i => plan.houses[i].row >= 2);
        Row("all", i => true);
        var seen = plan.houses.Select(h =>
        {
            var c = Centre(h);
            float d = Vector2.Distance(c, boat);
            return (h, size: h.wide * (Ridge(h) * 0.75f) / (d * d), near: h.row == 0 && Vector2.Distance(c, landingAt) < 40f);
        }).OrderByDescending(x => x.size).ToList();
        int top = 10;
        Console.WriteLine($"  from the boat, of the {top} houses that look biggest (face over distance squared): {seen.Take(top).Count(x => x.near)} on the front by the landing, {seen.Take(top).Count(x => x.h.row == 0)} in the front row, {seen.Take(top).Count(x => x.h.row >= 2)} in the hill rows");
        var front = seen.Where(x => x.near).Select(x => x.size).DefaultIfEmpty(0f).Average();
        var hill = seen.Where(x => x.h.row >= 2).Select(x => x.size).DefaultIfEmpty(0f).Average();
        Console.WriteLine($"  a front house by the landing looks {front / hill:0.00} times a hill-row house's size from the boat");
        float tallFront = plan.houses.Where(h => h.row == 0 && Vector2.Distance(Centre(h), landingAt) < 40f).Select(Ridge).DefaultIfEmpty(0f).Average();
        float tallHill = plan.houses.Where(h => h.row >= 2).Select(Ridge).Average();
        Console.WriteLine($"  ridge over its own floor: the front by the landing {tallFront:0.0} m, the hill rows {tallHill:0.0} m ({tallFront / tallHill:0.00} times)");
    }

    static Color Walls(QuarterHouse h) => h.boards ? new Color(0.46f, 0.34f, 0.22f) : new Color(0.66f, 0.63f, 0.57f);

    static readonly Color Roof = new(0.55f, 0.46f, 0.3f);

    static Color SignColour(QuarterSign s) => s switch
    {
        QuarterSign.Fish => new Color(0.75f, 0.85f, 0.95f),
        QuarterSign.Float => new Color(0.9f, 0.2f, 0.15f),
        QuarterSign.Barrel => new Color(0.55f, 0.35f, 0.15f),
        _ => Color.white,
    };

    sealed class PlanPic
    {
        public E1319Sheet pic;
        public Vector2 min;
        public float step;
        public Vector2 To(Vector2 p) => new((p.x - min.x) / step, pic.height - (p.y - min.y) / step);
    }

    static PlanPic Plan(ISettlementGround g, QuarterPlan plan, List<QuarterGrade> grades)
    {
        var min = new Vector2(125f, 150f);
        var max = new Vector2(350f, 275f);
        float step = 0.25f;
        var p = new PlanPic { min = min, step = step, pic = new E1319Sheet(Mathf.RoundToInt((max.x - min.x) / step), Mathf.RoundToInt((max.y - min.y) / step)) };
        var w = Worked(g, plan);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        System.Threading.Tasks.Parallel.For(0, p.pic.height, j =>
        {
            for (int i = 0; i < p.pic.width; i++)
            {
                float x = min.x + (i + 0.5f) * step, z = max.y - (j + 0.5f) * step;
                float y = w.Height(x, z);
                float dx = w.Height(x + 0.5f, z) - w.Height(x - 0.5f, z), dz = w.Height(x, z + 0.5f) - w.Height(x, z - 0.5f);
                var n = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(n, light)) * 0.6f + 0.4f;
                var c = new Color(0.5f, 0.6f, 0.36f);
                if (WaterAt(g, x, z) > y) c = new Color(0.25f, 0.38f, 0.48f);
                bool contour = Mathf.Floor(y) != Mathf.Floor(w.Height(x + 1f, z)) || Mathf.Floor(y) != Mathf.Floor(w.Height(x, z + 1f));
                float k = contour ? 0.85f : 1f;
                p.pic.Set(i, j, new Color(c.r * lit * k, c.g * lit * k, c.b * lit * k));
            }
        });
        var road = new Color(0.78f, 0.7f, 0.55f);
        for (int i = 1; i < plan.road.Count; i++)
        {
            var a = p.To(plan.road[i - 1]);
            var b = p.To(plan.road[i]);
            p.pic.Line(a.x, a.y, b.x, b.y, FishingQuarter.RoadWide * 0.5f / step, road);
        }
        foreach (var lane in plan.lanes)
            for (int i = 1; i < lane.Length; i++)
            {
                var a = p.To(lane[i - 1]);
                var b = p.To(lane[i]);
                p.pic.Line(a.x, a.y, b.x, b.y, 0.6f / step, new Color(0.72f, 0.64f, 0.5f));
            }
        for (int k = 0; k < plan.houses.Count; k++)
        {
            var h = plan.houses[k];
            var gr = grades[k];
            var c = Centre(h);
            var front = -h.pad.Along;
            var side = new Vector2(front.y, -front.x);
            var corners = new[] { c + front * (h.deep * 0.5f) - side * (h.wide * 0.5f), c + front * (h.deep * 0.5f) + side * (h.wide * 0.5f), c - front * (h.deep * 0.5f) + side * (h.wide * 0.5f), c - front * (h.deep * 0.5f) - side * (h.wide * 0.5f) };
            if (gr.floors == 2)
                p.pic.Polygon(new[] { c + front * (h.deep * 0.5f + 0.5f) - side * (h.wide * 0.5f + 0.5f), c + front * (h.deep * 0.5f + 0.5f) + side * (h.wide * 0.5f + 0.5f), c - front * (h.deep * 0.5f + 0.5f) + side * (h.wide * 0.5f + 0.5f), c - front * (h.deep * 0.5f + 0.5f) - side * (h.wide * 0.5f + 0.5f) }.Select(p.To).ToArray(), Color.white);
            p.pic.Polygon(corners.Select(p.To).ToArray(), Walls(h));
            var r0 = p.To(c - side * (h.wide * 0.5f));
            var r1 = p.To(c + side * (h.wide * 0.5f));
            p.pic.Line(r0.x, r0.y, r1.x, r1.y, 0.5f, Roof);
            if (h.chimney)
            {
                var ch = p.To(c + side * (h.wide * 0.5f - 0.5f));
                p.pic.Dot(ch.x, ch.y, 0.45f / step, Color.black);
            }
            if (gr.sign != QuarterSign.None)
            {
                var s = p.To(h.Door + front * 0.9f);
                p.pic.Dot(s.x, s.y, 0.9f / step, Color.black);
                p.pic.Dot(s.x, s.y, 0.7f / step, SignColour(gr.sign));
            }
        }
        var l0 = p.To(plan.landing.from);
        var l1 = p.To(plan.landing.to);
        p.pic.Line(l0.x, l0.y, l1.x, l1.y, 1.2f / step, new Color(0.35f, 0.22f, 0.1f));
        var gp = p.To(plan.green);
        p.pic.Dot(gp.x, gp.y, 2f / step, new Color(0.3f, 0.75f, 0.3f));
        return p;
    }

    static E1319Sheet View(ISettlementGround g, QuarterPlan plan, List<QuarterGrade> grades, Vector3 eye, Vector3 at, float fov)
    {
        var w = Worked(g, plan);
        var v = new E1319Eye(eye, at, ViewWide, ViewHigh, fov);
        var onWay = Ways(plan);
        Color Look(float x, float z)
        {
            int i = Mathf.FloorToInt((x - WaysFrom.x) / WayCell), j = Mathf.FloorToInt((z - WaysFrom.y) / WayCell);
            bool way = i >= 0 && j >= 0 && i < WaysAcross && j < WaysAcross && onWay[j * WaysAcross + i];
            return way ? new Color(0.7f, 0.62f, 0.48f) : new Color(0.42f, 0.55f, 0.28f);
        }
        v.Ground(w.Height, (x, z) => WaterAt(g, x, z), Look, 260f);
        for (int k = 0; k < plan.houses.Count; k++)
        {
            var h = plan.houses[k];
            var gr = grades[k];
            var c = Centre(h);
            var front = -h.pad.Along;
            var side = new Vector2(front.y, -front.x);
            v.House(c, front, h.wide, h.deep, h.pad.floor, h.eaves, h.rise, Walls(h), Roof);
            if (h.chimney) v.Box(c + side * (h.wide * 0.5f - 0.45f), front, 0.6f, 0.6f, h.pad.floor + h.eaves, h.pad.floor + h.eaves + h.rise + 0.7f, new Color(0.5f, 0.48f, 0.44f));
            if (gr.sign != QuarterSign.None)
            {
                var wall = c + front * (h.deep * 0.5f) + Vector2.Dot(h.Door - c, side) * side;
                v.Box(wall + front * 0.5f, front, 0.08f, 1f, h.pad.floor + 2.9f, h.pad.floor + 3f, new Color(0.15f, 0.12f, 0.1f));
                v.Box(wall + front * 0.85f, front, 0.8f, 0.12f, h.pad.floor + 2.25f, h.pad.floor + 2.9f, SignColour(gr.sign));
            }
        }
        return v.sheet;
    }

    static readonly Vector2 WaysFrom = new(100f, 120f);
    const float WayCell = 0.5f;
    const int WaysAcross = 600;
    static readonly Dictionary<QuarterPlan, bool[]> waysOf = new();

    static bool[] Ways(QuarterPlan plan)
    {
        if (waysOf.TryGetValue(plan, out var cells)) return cells;
        cells = new bool[WaysAcross * WaysAcross];
        foreach (var (line, half) in FishingQuarter.Climbs(plan))
            for (int k = 1; k < line.Length; k++)
            {
                var a = line[k - 1];
                var b = line[k];
                int i0 = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - half - WaysFrom.x) / WayCell), i1 = Mathf.CeilToInt((Mathf.Max(a.x, b.x) + half - WaysFrom.x) / WayCell);
                int j0 = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - half - WaysFrom.y) / WayCell), j1 = Mathf.CeilToInt((Mathf.Max(a.y, b.y) + half - WaysFrom.y) / WayCell);
                for (int j = Mathf.Max(0, j0); j <= Mathf.Min(WaysAcross - 1, j1); j++)
                    for (int i = Mathf.Max(0, i0); i <= Mathf.Min(WaysAcross - 1, i1); i++)
                        if (Segment(WaysFrom + new Vector2(i + 0.5f, j + 0.5f) * WayCell, a, b) < half) cells[j * WaysAcross + i] = true;
            }
        return waysOf[plan] = cells;
    }

    static float Segment(Vector2 p, Vector2 a, Vector2 b)
    {
        var ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
        return Vector2.Distance(p, a + ab * t);
    }
}
