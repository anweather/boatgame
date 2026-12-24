// The island tool's `level [seed:which ...] [--png <folder>] [--at x,y]` (C85): lays each city twice, once as it is and once with its street beds taken off again (StreetBedLaying.Undo, the plan before C85), and prints for each its streets as play lays them on the ground as drawn (CityStreetLevel): the most side-to-side tilt of any street, the points where the ground stands above a street's surface, where a street stands more than CityStreetLevel.Floats over its ground and of those its edges on no other street (where play draws its side down to the ground), before and after, by street, with the deepest cut and fill, the streets moved to meet, the plots set down or taken off a bed's cut face (C89) and the ribs ended at a terrace's edge with a stair (C88); with --png, round the point that tilted most before (or --at, from the market), a view from above 120 m across (the ground shaded by its height with a line every metre, the streets by their tilt, green level to red at 8 degrees or more, the ground above a street magenta, an edge over its ground cyan), before on the left and after on the right, and a section across that street there at ten pixels a metre (the ground as drawn brown, the street's surface grey, the ground above it magenta), before above and after below.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class LevelTool
{
    public const float CloseMetres = 120f, PixelMetres = 0.25f, SectionHalf = 30f, SectionPixel = 0.1f;

    public sealed class Laid
    {
        public IslandShape shape;
        public CityPlan plan;
        public MadeGround drawn;
        public CityStreetLevel level;

        public float Ground(Vector2 p) => Mathf.Max(drawn.Shape(p, out _, out _, out _), shape.banks.Masonry(p));
    }

    public static Laid Lay(int seed, string which, bool before)
    {
        var (_, shape, sites, _) = CityTool.Settled(seed, which);
        var plan = sites.city;
        if (plan == null) return null;
        if (before) StreetBedLaying.Undo(shape, plan);
        var grid = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        grid.GridPoints(out float step);
        var laid = new Laid { shape = shape, plan = plan, drawn = new MadeGround(shape, grid.half, step) };
        laid.level = new CityStreetLevel(plan, laid.Ground, !before);
        return laid;
    }

    public static int Run(string[] args)
    {
        var chosen = new List<(int, string)>();
        string folder = null;
        Vector2? centre = null;
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png") { folder = args[++k]; continue; }
            if (args[k] == "--at") { var xy = args[++k].Split(','); centre = new Vector2(float.Parse(xy[0], System.Globalization.CultureInfo.InvariantCulture), float.Parse(xy[1], System.Globalization.CultureInfo.InvariantCulture)); continue; }
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (chosen.Count == 0) chosen.AddRange(AboveTool.BoneCities);
        Console.WriteLine("| city | seed | the most tilt before (deg) | after | ground above a street before (points) | after | the most above before (m) | after | floating over 0.3 m before | after | an edge over 0.3 m above its ground, on no other street, before (points) | after | points read |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        var rows = new List<string>();
        foreach (var (seed, which) in chosen)
        {
            var was = Lay(seed, which, true);
            var now = Lay(seed, which, false);
            if (was == null) { Console.WriteLine($"seed {seed} has no {which} city"); continue; }
            var wb = was.level.Worst();
            var nb = now.level.Worst();
            Console.WriteLine($"| {now.plan.name} | {seed} | {wb.by:0.0} | {nb.by:0.0} | {was.level.above.Count} | {now.level.above.Count} | {Most(was.level.above):0.00} | {Most(now.level.above):0.00} | {was.level.floating.Count} | {now.level.floating.Count} | {was.level.sides.Count} | {now.level.sides.Count} | {now.level.samples} |");
            rows.Add(Say(seed, was, now));
            if (folder != null && centre == null) Draw(folder, $"{now.plan.theme.id}-seed{seed}", was, now, wb);
            if (folder != null && centre != null) Draw(folder, $"{now.plan.theme.id}-seed{seed}-at{centre.Value.x:0}_{centre.Value.y:0}", was, now, Nearest(was, now.plan.market + centre.Value));
        }
        foreach (var r in rows) Console.WriteLine(r);
        return 0;
    }

    static CityStreetLevel.Spot Nearest(Laid l, Vector2 p) => l.level.tilts.OrderBy(t => (t.at - p).sqrMagnitude).First();

    static float Steepest(CityStreet s, Vector2? near = null)
    {
        float most = 0f;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            if (near.HasValue && Mathf.Min((a - near.Value).magnitude, (b - near.Value).magnitude) > 8f) continue;
            most = Mathf.Max(most, Mathf.Abs(pts[k].y - pts[k - 1].y) / Mathf.Max(0.05f, (b - a).magnitude));
        }
        return most;
    }

    static float Most(List<CityStreetLevel.Spot> spots) => spots.Count == 0 ? 0f : spots.Max(s => s.by);

    static string Name(CityStreet s) => s.name ?? $"({s.kind}, {s.rank})";

    static string Where(CityPlan plan, Vector2 p) => $"{p.x - plan.market.x:0},{p.y - plan.market.y:0}";

    static void Hooks(StringWriter w, CityPlan plan)
    {
        int atGates = 0, endsBack = 0, paths = 0, majorsBack = 0, majorsOut = 0;
        var said = new List<string>();
        foreach (var s in plan.streets)
        {
            var p = s.way.points;
            if (s.island)
            {
                for (int i = 1; i + 1 < p.Count; i++)
                    if ((i == 1 || i + 2 == p.Count) && Vector2.Angle(new Vector2(p[i].x - p[i - 1].x, p[i].z - p[i - 1].z), new Vector2(p[i + 1].x - p[i].x, p[i + 1].z - p[i].z)) > EndTurn) paths++;
                continue;
            }
            for (int i = 1; i + 1 < p.Count; i++)
            {
                var a = new Vector2(p[i].x - p[i - 1].x, p[i].z - p[i - 1].z);
                var b = new Vector2(p[i + 1].x - p[i].x, p[i + 1].z - p[i].z);
                if (a.sqrMagnitude < 1e-4f || b.sqrMagnitude < 1e-4f) continue;
                float turn = Vector2.Angle(a, b);
                var at = new Vector2(p[i].x, p[i].z);
                bool nearGate = plan.wall != null && plan.wall.gates.Any(g => (g.at - at).magnitude <= GateWithin);
                if (turn > GateTurn && nearGate) { atGates++; if (said.Count < 6) said.Add($"{Name(s)} {turn:0} deg at {Where(plan, at)} by a gate"); }
                if (turn > EndTurn && (i == 1 || i + 2 == p.Count)) { endsBack++; if (said.Count < 6) said.Add($"{Name(s)} its end {turn:0} deg back at {Where(plan, at)}"); }
            }
        }
        var corners = CityCornersInside.CornersOutside(plan);
        if (plan.wall != null)
            foreach (var s in plan.streets)
                if (!s.island && s.rank == RoadRank.Major)
                    foreach (var (at, turn) in Folds(s))
                        if (plan.wall.gates.Any(g => (g.at - at).magnitude <= MajorGateWithin)) { bool outside = OutsideTheWall(plan, at); majorsBack++; if (outside) majorsOut++; said.Add($"{Name(s)} (major) folds {turn:0} deg back over {FoldSpan:0} m either side at {Where(plan, at)}, within {MajorGateWithin:0} m of a gate, {(outside ? "outside the wall" : "inside it")}"); }
        w.WriteLine($"  streets turning back over {GateTurn:0} deg within {GateWithin:0} m of a gate: {atGates}; ends doubling back over {EndTurn:0} deg (a first or last piece): {endsBack}; the island's own paths' ends doubling back (not the city's streets): {paths}; major roads folding back over {GateTurn:0} deg within {MajorGateWithin:0} m of a gate: {majorsBack}, of them outside the wall {majorsOut}; roads out of one gate and back in by another, their corner outside the wall: {corners.Count} (cut inside by the plan: {plan.joins?.cornersIn ?? 0})");
        foreach (var c in corners) w.WriteLine($"  outside the wall: {Name(c.first)}{(c.second != null ? " into " + Name(c.second) : "")} its corner at {Where(plan, c.at)}");
        foreach (var x in said) w.WriteLine($"  turned: {x}");
    }

    public const float GateTurn = 90f, GateWithin = 40f, EndTurn = 120f, MajorGateWithin = 100f, FoldSpan = 15f, FoldStep = 1f;

    static bool OutsideTheWall(CityPlan plan, Vector2 p)
    {
        int crossings = 0;
        foreach (var run in plan.wall.runs)
            foreach (var (a, b) in run.Segments())
            {
                var r = p - plan.market;
                var q = b - a;
                float d = r.x * q.y - r.y * q.x;
                if (Mathf.Abs(d) < 1e-6f) continue;
                var ap = a - plan.market;
                float t = (ap.x * q.y - ap.y * q.x) / d, u = (ap.x * r.y - ap.y * r.x) / d;
                if (t >= 0f && t <= 1f && u >= 0f && u <= 1f) crossings++;
            }
        return crossings % 2 == 1;
    }

    public static List<(Vector2 at, float turn)> Folds(CityStreet s)
    {
        var line = new List<Vector2>();
        foreach (var q in s.way.points) line.Add(new Vector2(q.x, q.z));
        var even = new List<Vector2>();
        for (int i = 0; i + 1 < line.Count; i++)
        {
            float len = (line[i + 1] - line[i]).magnitude;
            for (float t = 0f; t < len; t += FoldStep) even.Add(Vector2.Lerp(line[i], line[i + 1], t / len));
        }
        if (line.Count > 0) even.Add(line[^1]);
        int k = Mathf.RoundToInt(FoldSpan / FoldStep);
        var found = new List<(Vector2, float)>();
        float best = 0f;
        Vector2 bestAt = default;
        for (int i = k; i + k < even.Count; i++)
        {
            float turn = Vector2.Angle(even[i] - even[i - k], even[i + k] - even[i]);
            if (turn > GateTurn) { if (turn > best) { best = turn; bestAt = even[i]; } }
            else if (best > 0f) { found.Add((bestAt, best)); best = 0f; }
        }
        if (best > 0f) found.Add((bestAt, best));
        return found;
    }

    static void Wet(StringWriter w, Laid l, CityPlan plan)
    {
        float line = (plan.reach > float.NegativeInfinity ? plan.reach : 0f) + WetOver;
        var pts = new List<Vector2>();
        var laid = new List<float>();
        var byStreet = new List<(CityStreet street, float ground, float surface, Vector2 at, float lowestGround, float lowestSurface)>();
        float groundWet = 0f, surfaceWet = 0f;
        foreach (var s in plan.streets)
        {
            CityStreetLevel.Line(s, pts, laid);
            float g = 0f, f = 0f, lowG = float.PositiveInfinity, lowF = float.PositiveInfinity;
            Vector2 at = Vector2.zero;
            for (int i = 0; i + 1 < pts.Count; i++)
            {
                float len = (pts[i + 1] - pts[i]).magnitude;
                float g0 = l.Ground(pts[i]), g1 = l.Ground(pts[i + 1]);
                float s0 = s.level ? laid[i] : g0, s1 = s.level ? laid[i + 1] : g1;
                if (g0 <= line || g1 <= line) { g += len; if (Mathf.Min(g0, g1) < lowG) { lowG = Mathf.Min(g0, g1); at = pts[i]; lowF = Mathf.Min(s0, s1); } }
                if (s0 <= line || s1 <= line) f += len;
            }
            groundWet += g;
            surfaceWet += f;
            if (g > 0f) byStreet.Add((s, g, f, at, lowG, lowF));
        }
        w.WriteLine($"  under the sea's line as play's CITY laid counts it (the ground as drawn under a street's middle no more than {line:0.00} m): {groundWet:0} m; of it the street's own surface under that line {surfaceWet:0} m");
        foreach (var x in byStreet.OrderByDescending(x => x.ground).Take(6)) w.WriteLine($"  under the line: {Name(x.street)} {x.ground:0} m (its surface {x.surface:0} m), the ground lowest {x.lowestGround:0.00} m at {Where(plan, x.at)} with the street at {x.lowestSurface:0.00} m{(x.street.level ? ", set level" : "")}");
    }

    public const float WetOver = 0.25f;

    static string Say(int seed, Laid was, Laid now)
    {
        var plan = now.plan;
        var w = new StringWriter();
        w.WriteLine($"## {plan.name} (seed {seed}; places from its market at {plan.market.x:0}, {plan.market.y:0})");
        w.WriteLine($"beds: {now.shape.beds.Count} streets set level across, {now.plan.streets.Count(s => s.level)} of {now.plan.streets.Count}; ends brought to the street they meet: {now.shape.beds.All.Count(b => b.path.Where((q, k) => Mathf.Abs(q.y - b.before[k].y) > 1e-4f).Any())}, the most moved {now.shape.beds.All.SelectMany(b => b.path.Select((q, k) => Mathf.Abs(q.y - b.before[k].y))).DefaultIfEmpty(0f).Max():0.00} m");
        w.WriteLine($"plots: {plan.setDown} set down to their street's height where a bed's cut left them on a cliff, {plan.offTheBeds} taken off; ribs ended at a terrace's edge with a stair down: {plan.stairs.Count} ({string.Join(", ", plan.stairs.Select(t => $"{t.street.name} {t.top.y:0.0} to {t.foot.y:0.0} m at {Where(plan, new Vector2(t.top.x, t.top.z))}{(t.carriedFrom is Vector3 f ? $", carried {(new Vector2(t.top.x - f.x, t.top.z - f.z)).magnitude:0.0} m along its terrace" : "")}"))}); cut back with no stair, none fitting: {plan.cutBack.Count} ({string.Join(", ", plan.cutBack.Select(t => $"{t.street.name} {t.top.y:0.0} to {t.foot.y:0.0} m"))}); quay landings moved off a cut end to the quay: {plan.toTheQuay.Count} ({string.Join(", ", plan.toTheQuay.Select(m => $"{(m.to - m.from).magnitude:0} m"))}), taken off, the nearest point of the quay within 70 m of the quay or another landing: {plan.landingsOff.Count}");
        float cut = 0f, fill = 0f;
        foreach (var b in now.shape.beds.All)
        {
            var line = new List<Vector2>();
            var laid = new List<float>();
            CityStreetLevel.Line(b.street, line, laid);
            for (int i = 0; i < line.Count; i++)
            {
                var side = CityStreetLevel.Side(line, i);
                foreach (float o in new[] { -b.half, b.half })
                {
                    float g = was.Ground(line[i] + side * o);
                    cut = Mathf.Max(cut, g - laid[i]);
                    fill = Mathf.Max(fill, laid[i] - g);
                }
            }
        }
        w.WriteLine($"the deepest cut at a street's edge {cut:0.00} m, the highest fill {fill:0.00} m (against the ground as drawn before)");
        foreach (var (tag, l) in new[] { ("before", was), ("after", now) })
        {
            var t = l.level.tilts.Select(x => x.by).OrderBy(x => x).ToList();
            float metres(float over) => t.Count(x => x > over) * CityStreetLevel.Step;
            w.WriteLine($"{tag}: tilt side to side, the middle {Pct(t, 0.5f):0.0} deg, the 95th in a hundred {Pct(t, 0.95f):0.0}, the most {Pct(t, 1f):0.0}; street over 2 deg {metres(2f):0} m, over 5 deg {metres(5f):0} m; ground above a street {l.level.above.Count} points of {l.level.samples} (the most {Most(l.level.above):0.00} m), a street over 0.3 m above its ground {l.level.floating.Count} (the most {Most(l.level.floating):0.00} m)");
            foreach (var kv in l.level.worst.OrderByDescending(kv => kv.Value.by).Take(5)) w.WriteLine($"  tilt {kv.Value.by:0.0} deg: {Name(kv.Key)} {kv.Key.Length:0} m at {Where(plan, kv.Value.at)}");
            foreach (var g in l.level.above.GroupBy(a => a.street).OrderByDescending(g => g.Count()).Take(8)) w.WriteLine($"  ground above: {Name(g.Key)} {g.Count()} points, the most {g.Max(a => a.by):0.00} m at {Where(plan, g.OrderByDescending(a => a.by).First().at)}; its steepest piece 1 in {1f / Mathf.Max(1e-3f, Steepest(g.Key)):0.0}{(StreetBedLaying.Held(plan, g.Key) ? ", held (the waterfront's or the island's)" : "")}");
            Wet(w, l, plan);
            if (l == now) Hooks(w, plan);
            int cliff = l.level.above.Count(a => Steepest(a.street, a.at) > StreetBeds.CarriedSlope);
            w.WriteLine($"  ground above on a stretch of street steeper than 1 in 1 (within 8 m): {cliff} points of {l.level.above.Count}; streets with such a stretch {plan.streets.Count(x => x.level && Steepest(x) > StreetBeds.CarriedSlope)}");
            w.WriteLine($"  edges over 0.3 m above their ground on no other street: {l.level.sides.Count} points (about {l.level.sides.Count * CityStreetLevel.SampleEvery:0} m), the most {Most(l.level.sides):0.00} m; over 1 m {l.level.sides.Count(x => x.by > 1f)}");
            foreach (var g in l.level.sides.GroupBy(a => a.street).OrderByDescending(g => g.Count()).Take(5)) w.WriteLine($"  edge over its ground: {Name(g.Key)} {g.Count()} points, the most {g.Max(a => a.by):0.00} m at {Where(plan, g.OrderByDescending(a => a.by).First().at)}");
            if (l == now)
            {
                int sea = 0, meet = 0, other = 0, small = 0;
                foreach (var f in l.level.floating)
                {
                    if (f.by < 0.5f) small++;
                    float cell = l.drawn.cell;
                    bool wet = false;
                    for (int dx = -1; dx <= 1 && !wet; dx++) for (int dy = -1; dy <= 1 && !wet; dy++) if (l.Ground(f.at + new Vector2(dx, dy) * cell) <= 0.3f) wet = true;
                    if (wet) { sea++; continue; }
                    bool near = l.plan.streets.Any(o => o != f.street && o.level && o.way.Near(f.at) && o.way.Nearest(f.at, out _) <= o.way.halfWidth + cell * 1.5f);
                    if (near) meet++; else other++;
                }
                w.WriteLine($"  floating by cause: within a cell of the sea {sea}, within a cell and a half of another street {meet}, else {other}; under 0.5 m {small}");
            }
            foreach (var g in l.level.floating.GroupBy(a => a.street).OrderByDescending(g => g.Count()).Take(5)) w.WriteLine($"  floating: {Name(g.Key)} {g.Count()} points, the most {g.Max(a => a.by):0.00} m at {Where(plan, g.OrderByDescending(a => a.by).First().at)}");
        }
        return w.ToString();
    }

    static float Pct(List<float> sorted, float q) => sorted.Count == 0 ? 0f : sorted[Mathf.Clamp(Mathf.CeilToInt(q * sorted.Count) - 1, 0, sorted.Count - 1)];

    static void Draw(string folder, string name, Laid was, Laid now, CityStreetLevel.Spot at)
    {
        Directory.CreateDirectory(folder);
        int n = Mathf.RoundToInt(CloseMetres / PixelMetres);
        var pic = new Picture(n * 2 + 8, n);
        Above(pic, 0, was, at.at, n);
        Above(pic, n + 8, now, at.at, n);
        pic.Save(Path.Combine(folder, $"{name}-above-before-after.png"));
        int wide = Mathf.RoundToInt(SectionHalf * 2f / SectionPixel);
        var sec = new Picture(wide, wide + 8);
        int k = was.plan.streets.IndexOf(at.street);
        Section(sec, 0, was, was.plan.streets[k], at.at, wide / 2);
        Section(sec, wide / 2 + 8, now, now.plan.streets[k], at.at, wide / 2);
        sec.Save(Path.Combine(folder, $"{name}-section-before-after.png"));
    }

    static void Above(Picture pic, int x0, Laid l, Vector2 middle, int n)
    {
        var corner = middle - Vector2.one * (CloseMetres * 0.5f);
        Vector2 World(int px, int py) => corner + new Vector2((px + 0.5f) * PixelMetres, (n - py - 0.5f) * PixelMetres);
        float sea = 0f;
        for (int py = 0; py < n; py++)
            for (int px = 0; px < n; px++)
            {
                var p = World(px, py);
                float h = l.Ground(p);
                if (h < sea) { pic.Set(x0 + px, py, 0.2f, 0.4f, 0.65f); continue; }
                float t = Mathf.Clamp01(h / 30f), shade = 0.85f + 0.15f * Mathf.Clamp(l.Ground(p + new Vector2(-1f, 1f)) - h, -1f, 1f);
                bool contour = Mathf.Floor(h) != Mathf.Floor(l.Ground(p + new Vector2(PixelMetres, 0f))) || Mathf.Floor(h) != Mathf.Floor(l.Ground(p + new Vector2(0f, PixelMetres)));
                if (contour) shade *= 0.7f;
                pic.Set(x0 + px, py, (0.42f + 0.2f * t) * shade, (0.55f + 0.1f * t) * shade, (0.3f + 0.15f * t) * shade);
            }
        (int, int) Pixel(Vector2 p) => (Mathf.FloorToInt((p.x - corner.x) / PixelMetres), n - 1 - Mathf.FloorToInt((p.y - corner.y) / PixelMetres));
        var tilt = new Dictionary<CityStreet, List<CityStreetLevel.Spot>>();
        foreach (var t in l.level.tilts)
        {
            if (!tilt.TryGetValue(t.street, out var list)) tilt[t.street] = list = new List<CityStreetLevel.Spot>();
            list.Add(t);
        }
        foreach (var s in l.plan.streets)
        {
            var line = new List<Vector2>();
            var laid = new List<float>();
            CityStreetLevel.Line(s, line, laid);
            if (line.Count < 2 || !tilt.TryGetValue(s, out var spots)) continue;
            float half = Mathf.Max(0.6f, s.way.halfWidth);
            for (int i = 0; i + 1 < line.Count; i++)
            {
                if ((line[i] - middle).magnitude > CloseMetres) continue;
                float deg = spots.Where(q => (q.at - line[i]).sqrMagnitude < 1e-4f || (q.at - line[i + 1]).sqrMagnitude < 1e-4f).Select(q => q.by).DefaultIfEmpty(0f).Max();
                float r = Mathf.Clamp01(deg / 4f), g = Mathf.Clamp01(2f - deg / 4f);
                var side = CityStreetLevel.Side(line, i);
                int along = Mathf.CeilToInt((line[i + 1] - line[i]).magnitude / (PixelMetres * 0.5f));
                int across = Mathf.CeilToInt(half * 2f / (PixelMetres * 0.5f));
                for (int a = 0; a <= along; a++)
                    for (int b = 0; b <= across; b++)
                    {
                        var p = Vector2.Lerp(line[i], line[i + 1], a / (float)Mathf.Max(1, along)) + side * (-half + half * 2f * b / across);
                        var (px, py) = Pixel(p);
                        if (px < 0 || px >= n) continue;
                        pic.Set(x0 + px, py, 0.25f + 0.7f * r, 0.25f + 0.6f * g, 0.25f);
                    }
            }
        }
        foreach (var a in l.level.above)
        {
            var (px, py) = Pixel(a.at);
            if (px < 0 || px >= n || py < 0 || py >= n) continue;
            pic.Dot(x0 + px, py, 1, 1f, 0.1f, 0.9f);
        }
        foreach (var a in l.level.sides)
        {
            var (px, py) = Pixel(a.at);
            if (px < 0 || px >= n || py < 0 || py >= n) continue;
            pic.Dot(x0 + px, py, 1, 0.1f, 0.9f, 1f);
        }
    }

    static void Section(Picture pic, int y0, Laid l, CityStreet s, Vector2 at, int tall)
    {
        var line = new List<Vector2>();
        var laid = new List<float>();
        CityStreetLevel.Line(s, line, laid);
        int i = 0;
        for (int k = 1; k < line.Count; k++)
            if ((line[k] - at).sqrMagnitude < (line[i] - at).sqrMagnitude) i = k;
        var side = CityStreetLevel.Side(line, i);
        float half = Mathf.Max(0.6f, s.way.halfWidth);
        int across = Mathf.Max(1, Mathf.CeilToInt(half * 2f / CityStreetLevel.AcrossEvery));
        var corners = new float[across + 1];
        for (int c = 0; c <= across; c++) corners[c] = (s.level ? laid[i] : l.Ground(line[i] + side * (-half + half * 2f * c / across))) + CityStreetLevel.Above;
        float mid = laid[i];
        int wide = pic.width;
        int Y(float h) => y0 + tall / 2 - Mathf.RoundToInt((h - mid) / SectionPixel);
        for (int x = 0; x < wide; x++)
        {
            float o = -SectionHalf + (x + 0.5f) * SectionPixel;
            float g = l.Ground(at + side * o);
            int gy = Y(g);
            for (int y = y0; y < y0 + tall; y++) pic.Set(x, y, y >= gy ? 0.55f : 0.78f, y >= gy ? 0.42f : 0.86f, y >= gy ? 0.28f : 0.95f);
            for (int y = y0; y < y0 + tall; y += 10) if (x % 4 == 0) pic.Set(x, y, 0.6f, 0.6f, 0.6f);
            if (Mathf.Abs(o) > half) continue;
            float f = (o + half) / (half * 2f) * across;
            int c = Mathf.Clamp(Mathf.FloorToInt(f), 0, across - 1);
            float surface = Mathf.Lerp(corners[c], corners[c + 1], f - c);
            int sy = Y(surface);
            for (int d = -2; d <= 2; d++) if (sy + d >= y0 && sy + d < y0 + tall) pic.Set(x, sy + d, 0.3f, 0.3f, 0.32f);
            if (g > surface + 1e-3f) for (int y = gy; y <= sy; y++) if (y >= y0 && y < y0 + tall) pic.Set(x, y, 1f, 0.1f, 0.9f);
        }
    }
}
