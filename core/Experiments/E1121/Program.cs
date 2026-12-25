// The experiment E1121's entry (`[seed] [city] [folder]`): skewed four-sided footprints along a bending lane, measured (the share of a lane fronted and its widest gap, each house's skew, the roofs' joins) on the city's town core and on bent test lanes, and pictured from eye height and from 30 m above, before and after.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public const float Eye = 1.7f, Above = 30f, Pitch = 7f, Deep = 10f, Shown = 3f, Trim = 0.5f, Turned = 0.5f;
    public const int SeenLeast = 40;
    public static readonly float[] Sweep = { 0f, 2.5f, 5f, 7.5f, 10f, 12.5f, 15f };
    static readonly Color Paving = new Color(0.5f, 0.47f, 0.43f), Ground = new Color(0.55f, 0.6f, 0.48f);

    public static int Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        int seed = args.Length > 0 ? int.Parse(args[0]) : 6;
        string which = args.Length > 1 ? args[1] : "chalk";
        string folder = args.Length > 2 ? args[2] : ".";
        Directory.CreateDirectory(folder);
        var plan = Settle(seed, which);
        if (plan == null) { Console.WriteLine($"seed {seed} has no {which} city"); return 1; }
        RealLanes(seed, plan);
        Showcase(seed, plan, folder);
        TestLanes(seed, plan, folder, RidgeTrial.GableToStreet, "test-lanes-gable.png");
        TestLanes(seed, plan, folder, RidgeTrial.EavesToStreet, "test-lanes-eaves.png");
        OneHouse();
        return 0;
    }

    static CityPlan Settle(int seed, string which)
    {
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        var ws = WorldSites.Make(seed, placed);
        int key = ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == which);
        var p = placed.FirstOrDefault(x => x.key == key);
        if (p == null) return null;
        return IslandsKeptInTheCore.Settled(seed, p, SiteGrant.City, ws.OrderOf(p)).sites.city;
    }

    sealed class Row
    {
        public string name;
        public List<Vector2> points;
        public float half;
        public Func<float, float> y = _ => 0f;
        public List<FootprintTrial> before = new(), after = new(), others = new();
        public List<List<FootprintTrial>> sidesBefore = new(), sidesAfter = new();
        public int joins;
    }

    static void RealLanes(int seed, CityPlan plan)
    {
        float reach = plan.Rules.rowCore;
        Console.WriteLine($"# {plan.name} ({plan.theme.id}, seed {seed}): the core's lanes with four or more houses of its rows standing along them");
        Console.WriteLine("| lane | length | the line's turn: all, where houses stand | houses | neighbours (front corners within 3 m) | their fronts turned most | game: fronted, widest gap | copy on rectangles | joined as skewed | widened plan gap closed |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|");
        int pairs = 0, turned = 0;
        float measured = 0f, game = 0f, copy = 0f, skewed = 0f;
        foreach (var s in CityRows.CoreStreets(plan, reach).Where(s => s.rank == RoadRank.Lane))
        {
            var pts = FrontedTrial.Points(s);
            float length = RowTrial.Length(pts);
            var mine = plan.plots.Where(p => p.row && p.street == s && Inside(pts, p.Building, length)).ToList();
            if (mine.Count < 4 || length < 15f) continue;
            var row = new Row { name = s.name, points = pts, half = s.way.halfWidth };
            float turn = 0f, turnBy = 0f, walked = 0f;
            float from = mine.Min(p => RowTrial.Along(pts, p.Building)) - Pitch * 0.5f, to = mine.Max(p => RowTrial.Along(pts, p.Building)) + Pitch * 0.5f;
            for (int k = 1; k + 1 < pts.Count; k++)
            {
                walked += (pts[k] - pts[k - 1]).magnitude;
                float t = Vector2.SignedAngle(pts[k] - pts[k - 1], pts[k + 1] - pts[k]);
                turn += t;
                if (walked >= from && walked <= to) turnBy += t;
            }
            var bySide = new Dictionary<int, List<FootprintTrial>> { [1] = new(), [-1] = new() };
            for (int i = 0; i < plan.plots.Count; i++)
            {
                var p = plan.plots[i];
                var c = RowTrial.At(pts, RowTrial.Along(pts, p.Building), out var dir);
                var f = Of(p, i + 1, dir, seed);
                if (!mine.Contains(p)) { row.others.Add(f); continue; }
                var off = p.Building - c;
                bySide[dir.x * off.y - dir.y * off.x >= 0f ? 1 : -1].Add(f);
            }
            int near = 0;
            float most = 0f, gb = 0f, ga = 0f;
            foreach (var side in bySide.Values)
            {
                var ordered = RowTrial.Ordered(pts, side);
                for (int i = 0; i + 1 < ordered.Count; i++)
                    if ((ordered[i].frontB - ordered[i + 1].frontA).magnitude <= RowTrial.JoinMost)
                    {
                        near++;
                        float a = Mathf.Abs(Vector2.SignedAngle(ordered[i].Front, ordered[i + 1].Front));
                        most = Mathf.Max(most, a);
                        if (a > 1f) turned++;
                    }
                var joined = RowTrial.Joined(ordered, out int joins);
                row.joins += joins;
                row.before.AddRange(ordered);
                row.after.AddRange(joined);
                gb += RowTrial.BetweenNeighbours(ordered).gap;
                ga += RowTrial.BetweenNeighbours(joined).gap;
            }
            pairs += near;
            var g = CityRows.Fronted(plan, s, reach);
            var c1 = FrontedTrial.Fronted(plan, s, reach, row.others.Concat(row.before).ToList());
            var c2 = FrontedTrial.Fronted(plan, s, reach, row.others.Concat(row.after).ToList());
            measured += g.measured;
            game += g.fronted;
            copy += c1.fronted;
            skewed += c2.fronted;
            Console.WriteLine($"| {s.name} (middle {CityRows.Middle(s).x - plan.market.x:0},{CityRows.Middle(s).y - plan.market.y:0}) | {length:0} m | {turn:0}, {turnBy:0} deg | {mine.Count} | {near} | {most:0.0} deg | {g.Share * 100f:0.0}%, {g.widestGap:0} m | {c1.Share * 100f:0.0}%, {c1.widestGap:0} m | {c2.Share * 100f:0.0}%, {c2.widestGap:0} m | {gb:0.0} -> {ga:0.0} m2 |");
        }
        Console.WriteLine($"in all: {measured:0} m of sides fronted {game / Math.Max(1f, measured) * 100f:0.0}% (game), {copy / Math.Max(1f, measured) * 100f:0.0}% (copy), {skewed / Math.Max(1f, measured) * 100f:0.0}% joined as skewed; {pairs} neighbouring pairs, {turned} of them with fronts turned more than 1 deg from each other");
    }

    static bool Inside(List<Vector2> pts, Vector2 p, float length)
    {
        float t = RowTrial.Along(pts, p);
        return t > 0.5f && t < length - 0.5f;
    }

    static FootprintTrial Of(CityPlot p, int id, Vector2 along, int seed)
    {
        var frontMiddle = p.Building + p.front * p.BuildingDepth * 0.5f;
        return FootprintTrial.Rectangle(frontMiddle, p.front, p.BuildingWidth, p.BuildingDepth, p.floor, RowTrial.Eaves(seed, id), RidgeTrial.GableToStreet, RowTrial.WallOf(seed, id), id, along);
    }

    static Row Laid(int seed, CityPlan plan, string name, List<Vector2> lane, float from, float to, RidgeTrial ridge)
    {
        float half = plan.Rules.laneHalf, front = half + CityPlans.StreetClear + CityPlans.PlotGap;
        var row = new Row { name = name, points = lane, half = half };
        foreach (int side in new[] { 1, -1 })
        {
            var asRows = RowTrial.LaidRow(lane, from, to, Pitch, front, Deep, side, ridge, seed, side > 0 ? 100 : 200, true);
            var atPitch = RowTrial.LaidRow(lane, from, to, Pitch, front, Deep, side, ridge, seed, side > 0 ? 100 : 200, false);
            var joined = RowTrial.Joined(atPitch, out int joins);
            row.joins += joins;
            row.before.AddRange(asRows);
            row.after.AddRange(joined);
            row.others.AddRange(atPitch);
            row.sidesBefore.Add(asRows);
            row.sidesAfter.Add(joined);
        }
        return row;
    }

    static void Showcase(int seed, CityPlan plan, string folder)
    {
        var lane = RowTrial.Curved((12f, 0f), (35f, 50f), (28f, -80f), (12f, 0f));
        float len = RowTrial.Length(lane), end = 6f + Pitch * Mathf.Floor((len - 12f) / Pitch);
        var row = Laid(seed, plan, "an S-bent test lane", lane, 6f, end, RidgeTrial.GableToStreet);
        float line = CityRows.Line(plan);
        var part = RowTrial.Part(lane, 6f + Trim, end - Trim);
        var fb = FrontedTrial.Fronted(part, row.half, line, row.before);
        var fr = FrontedTrial.Fronted(part, row.half, line, row.others);
        var fa = FrontedTrial.Fronted(part, row.half, line, row.after);
        Console.WriteLine();
        Console.WriteLine($"# The pictured lane: {row.name}, {len:0} m, bending 50 deg one way over 35 m (radius 40 m) and 80 deg back over 28 m (radius 20 m), houses of {Pitch:0} by {Deep:0} m with their gables to the lane");
        Console.WriteLine($"rectangles as TownCore.Rows lays them (an overlapping house slid on): {row.before.Count} houses, fronted {fb.Share * 100f:0.0}%, widest gap {fb.widestGap:0} m");
        Console.WriteLine($"rectangles every {Pitch:0} m, overlaps kept: {row.others.Count} houses, fronted {fr.Share * 100f:0.0}%, widest gap {fr.widestGap:0} m");
        Console.WriteLine($"skewed, the same houses joined: fronted {fa.Share * 100f:0.0}%, widest gap {fa.widestGap:0} m, {row.joins} shared walls");
        var skews = row.after.Select(h => h.Skew).OrderBy(x => x).ToList();
        Console.WriteLine($"skew of its houses' walls: median {skews[skews.Count / 2]:0.0} deg, most {skews[skews.Count - 1]:0.0} deg; houses: {string.Join(", ", row.after.Select(h => $"{h.SkewA:0.0}/{h.SkewB:0.0}"))}");
        Roofs(row.sidesAfter, row.sidesBefore, row.sidesAfter.Select(s => s.Select(h => h.Squared()).ToList()).ToList());
        StreetPictures(row, folder);
        MostSkewed(row.after.OrderByDescending(h => h.Skew).First(), folder);
    }

    static void Roofs(List<List<FootprintTrial>> sides, List<List<FootprintTrial>> before, List<List<FootprintTrial>> squared)
    {
        int pairs = 0, level = 0, within = 0, ridgesMeet = 0;
        float mostWarp = 0f, mostFold = 0f;
        foreach (var side in sides)
        {
            foreach (var h in side) { mostWarp = Mathf.Max(mostWarp, h.Warp); mostFold = Mathf.Max(mostFold, h.Fold); }
            for (int i = 0; i + 1 < side.Count; i++)
            {
                var h = side[i];
                var o = side[i + 1];
                if ((h.frontB - o.frontA).magnitude > 1e-3f) continue;
                pairs++;
                float dh = Mathf.Abs(h.floor + h.eaves - o.floor - o.eaves);
                if (dh < 0.01f) level++;
                if (dh < SettlementPlan.EavesMatchMost) within++;
                if (Mathf.Abs(h.floor + h.Top - o.floor - o.Top) < 0.01f) ridgesMeet++;
            }
        }
        float gapB = 0f, overB = 0f, gapA = 0f, overA = 0f, gapS = 0f, overS = 0f;
        foreach (var s in before) { var (o, g) = RowTrial.BetweenNeighbours(s); overB += o; gapB += g; }
        foreach (var s in sides) { var (o, g) = RowTrial.BetweenNeighbours(s); overA += o; gapA += g; }
        foreach (var s in squared) { var (o, g) = RowTrial.BetweenNeighbours(s); overS += o; gapS += g; }
        Console.WriteLine($"in plan between neighbours: as Rows lays them {gapB:0.0} m2 of wedge gaps and {overB:0.0} m2 overlapping; the same houses squared on their own fronts {gapS:0.0} m2 gaps and {overS:0.0} m2 overlapping; skewed {gapA:0.0} m2 and {overA:0.0} m2");
        Console.WriteLine($"roofs: {pairs} pairs share a wall, the eaves of both on that wall's line; eaves level in {level}, {within - level} more within JoinEaves' {SettlementPlan.EavesMatchMost} m, the rest a storey apart; ridges at one height in {ridgesMeet}; each slope's warp from flat at most {mostWarp:0.00} m (a fold of {mostFold:0.0} deg between its two triangles)");
    }

    static void DrawLane(E1121Raster r, List<Vector2> pts, float half, Func<float, float> y)
    {
        float walked = 0f;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = pts[k - 1];
            var b = pts[k];
            float len = (b - a).magnitude;
            var d = (b - a) / Mathf.Max(1e-4f, len);
            var n = new Vector2(-d.y, d.x) * half;
            float ya = y(walked) - 0.02f, yb = y(walked + len) - 0.02f;
            r.Quad(V(a - n, ya), V(b - n, yb), V(b + n, yb), V(a + n, ya), Paving, 2);
            walked += len;
        }
    }

    static Vector3 V(Vector2 p, float y) => new Vector3(p.x, y, p.y);

    static void DrawGround(E1121Raster r, Vector2 middle, float y)
    {
        float s = 300f;
        r.Quad(V(middle + new Vector2(-s, -s), y), V(middle + new Vector2(s, -s), y), V(middle + new Vector2(s, s), y), V(middle + new Vector2(-s, s), y), Ground, 1);
    }

    static void DrawHouses(E1121Raster r, IEnumerable<FootprintTrial> houses, bool openings = true)
    {
        foreach (var h in houses)
            foreach (var t in h.Mesh(openings)) r.Flat(t.a, t.b, t.c, t.colour, 10 + t.id * 8 + (int)t.face);
    }

    static E1121Raster Street(int w, int h, Row row, IEnumerable<FootprintTrial> houses, float from, float to, float fov)
    {
        var e = RowTrial.At(row.points, from, out _);
        var a = RowTrial.At(row.points, to, out _);
        var r = new E1121Raster(w, h, 2);
        r.Look(V(e, row.y(from) + Eye), V(a, row.y(to) + Eye + 1.2f), fov);
        DrawGround(r, e, row.y(from) - 0.06f);
        DrawLane(r, row.points, row.half, row.y);
        DrawHouses(r, houses);
        return r;
    }

    static E1121Raster FromAbove(int w, int h, Row row, IEnumerable<FootprintTrial> houses, Vector2 middle, float across)
    {
        var r = new E1121Raster(w, h, 2);
        r.Look(V(middle, Above), V(middle + new Vector2(0f, 0.001f), 0f), 2f * Mathf.Atan(across * 0.5f / Above) * Mathf.Rad2Deg);
        DrawGround(r, middle, -0.06f);
        DrawLane(r, row.points, row.half, row.y);
        DrawHouses(r, houses, false);
        return r;
    }

    static void StreetPictures(Row row, string folder)
    {
        int w = 560, h = 340;
        float len = RowTrial.Length(row.points);
        var sheet = new E1121Png(w * 2 + 6, h * 2 + 6);
        Fill(sheet, 0, 0, sheet.width, sheet.height);
        var views = new[] { (len * 0.3f, len * 0.6f), (len * 0.78f, len * 0.5f) };
        for (int v = 0; v < 2; v++)
            for (int k = 0; k < 2; k++)
                Street(w, h, row, k == 0 ? row.before : row.after, views[v].Item1, views[v].Item2, 62f).Into(sheet, v * (w + 6), k * (h + 6), 1);
        sheet.Save(Path.Combine(folder, "lane-eye-height.png"));
        int s = 440;
        var top = new E1121Png(s * 2 + 6, s);
        Fill(top, 0, 0, top.width, top.height);
        var mid = (row.points.Aggregate(Vector2.zero, (x, p) => x + p)) / row.points.Count;
        float across = row.points.Max(p => Mathf.Max(Mathf.Abs(p.x - mid.x), Mathf.Abs(p.y - mid.y))) * 2f + 24f;
        for (int k = 0; k < 2; k++)
        {
            var houses = k == 0 ? row.before : row.after;
            var r = FromAbove(s, s, row, houses, mid, across);
            r.Into(top, k * (s + 6), 0, 1);
            if (k == 1)
                foreach (var hse in houses)
                {
                    var c = (hse.frontA + hse.frontB + hse.backA + hse.backB) * 0.25f;
                    var q = r.Project(V(c, hse.floor + hse.Top));
                    top.Number(k * (s + 6) + (int)q.x - 3, (int)q.y - 4, Mathf.RoundToInt(hse.Skew), 2);
                }
        }
        top.Save(Path.Combine(folder, "lane-from-above.png"));
        for (int v = 0; v < 2; v++)
        {
            var (walls, most, roofs) = Seen(Street(w, h, row, row.after, views[v].Item1, views[v].Item2, 62f), row.after);
            Console.WriteLine($"eye-height view {v + 1}, skewed: its turned side walls show on {walls * 100f:0.0}% of the picture (the most turned one seen {most:0.0} deg), its warped roof slopes on {roofs * 100f:0.0}%");
        }
    }

    static (float walls, float most, float roofs) Seen(E1121Raster r, List<FootprintTrial> houses)
    {
        var byId = houses.ToDictionary(x => x.id);
        var wallPixels = new Dictionary<(int, FaceTrial), int>();
        int roofs = 0;
        for (int y = 0; y < r.height; y++)
            for (int x = 0; x < r.width; x++)
            {
                int o = r.OwnerAt(x, y) - 10;
                if (o < 0 || !byId.TryGetValue(o / 8, out var house)) continue;
                var face = (FaceTrial)(o % 8);
                if (house.SkewOf(face) > Turned) wallPixels[(house.id, face)] = wallPixels.TryGetValue((house.id, face), out int n) ? n + 1 : 1;
                if (face == FaceTrial.Roof && house.Fold > Turned) roofs++;
            }
        float most = 0f;
        foreach (var ((id, face), n) in wallPixels)
            if (n >= SeenLeast) most = Mathf.Max(most, byId[id].SkewOf(face));
        float all = r.width * r.height;
        return (wallPixels.Values.Sum() / all, most, roofs / all);
    }

    static void Fill(E1121Png p, int x0, int y0, int w, int h)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++) p.Set(x, y, 1f, 1f, 1f);
    }

    static void MostSkewed(FootprintTrial most, string folder)
    {
        int w = 380, h = 300;
        var sheet = new E1121Png(w * 2 + 6, h * 2 + 6);
        Fill(sheet, 0, 0, sheet.width, sheet.height);
        var fm = (most.frontA + most.frontB) * 0.5f;
        var along = (most.frontB - most.frontA).normalized;
        var views = new[] { (V(fm + most.Front * 11f, most.floor + Eye), V(fm, most.floor + most.eaves * 0.8f)), (V(fm + most.Front * Shown + along * 12f, most.floor + Eye), V(fm, most.floor + most.eaves * 0.8f)) };
        for (int v = 0; v < 2; v++)
            for (int k = 0; k < 2; k++)
            {
                var r = new E1121Raster(w, h, 2);
                r.Look(views[v].Item1, views[v].Item2, 58f);
                DrawGround(r, fm, most.floor - 0.06f);
                DrawHouses(r, new[] { k == 0 ? most.Squared() : most });
                r.Into(sheet, k * (w + 6), v * (h + 6), 1);
            }
        sheet.Save(Path.Combine(folder, "most-skewed-house.png"));
        Console.WriteLine($"the most skewed house ({most.SkewA:0.0} and {most.SkewB:0.0} deg) alone: its side eave lines lie {EaveAngles(most, views[0].Item1, views[0].Item2):0.0} deg off the squared house's in the picture from 11 m in front, {EaveAngles(most, views[1].Item1, views[1].Item2):0.0} deg from the lane 12 m along");
    }

    static float EaveAngles(FootprintTrial house, Vector3 eye, Vector3 at)
    {
        var r = new E1121Raster(400, 300, 1);
        r.Look(eye, at, 58f);
        var sq = house.Squared();
        float most = 0f;
        float y = house.floor + house.eaves;
        foreach (var (p, q, qs) in new[] { (house.frontA, house.backA, sq.backA), (house.frontB, house.backB, sq.backB) })
        {
            var a = r.Project(V(q, y)) - r.Project(V(p, y));
            var b = r.Project(V(qs, y)) - r.Project(V(p, y));
            most = Mathf.Max(most, Vector2.Angle(a, b));
        }
        return most;
    }

    static void TestLanes(int seed, CityPlan plan, string folder, RidgeTrial ridge, string file)
    {
        float line = CityRows.Line(plan);
        int cw = 230, ch = 150, houses = 5;
        var sheet = new E1121Png(Sweep.Length * (cw + 4), 4 * (ch + 4));
        Fill(sheet, 0, 0, sheet.width, sheet.height);
        Console.WriteLine();
        Console.WriteLine($"# Bent test lanes, {(ridge == RidgeTrial.GableToStreet ? "gables" : "eaves")} to the lane: {houses} houses of {Pitch:0} by {Deep:0} m a side along a bend of constant radius; the copy of CityRows.Fronted (building line {line:0.0} m)");
        Console.WriteLine("| skew a wall | radius | as Rows lays rectangles: houses, fronted, widest gap | rectangles every 7 m, overlaps kept | skewed | plan wedge gap / overlap, as Rows lays | every 7 m | skewed | eye height: turned side walls seen (most turned), warped roofs seen | slope warp, fold | the most skewed house's gable pitches |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|");
        for (int c = 0; c < Sweep.Length; c++)
        {
            float skew = Sweep[c];
            var lane = RowTrial.Bent(skew, Pitch, houses, 8f);
            var row = Laid(seed, plan, $"bent {skew}", lane, 8f, 8f + Pitch * houses, ridge);
            var part = RowTrial.Part(lane, 8f + Trim, 8f + Pitch * houses - Trim);
            var fb = FrontedTrial.Fronted(part, row.half, line, row.before);
            var fr = FrontedTrial.Fronted(part, row.half, line, row.others);
            var fa = FrontedTrial.Fronted(part, row.half, line, row.after);
            float gb = 0f, ob = 0f, gp = 0f, op = 0f, ga = 0f, oa = 0f;
            foreach (var s in row.sidesBefore) { var (o, g) = RowTrial.BetweenNeighbours(s); ob += o; gb += g; }
            foreach (var s in row.sidesAfter) { var (o, g) = RowTrial.BetweenNeighbours(s); oa += o; ga += g; }
            foreach (int side in new[] { 1, -1 })
            {
                var (o, g) = RowTrial.BetweenNeighbours(row.others.Where(x => (x.id >= 200) == (side < 0)).ToList());
                op += o;
                gp += g;
            }
            float from = 3f, to = 8f + Pitch * 2.5f;
            for (int k = 0; k < 2; k++) Street(cw, ch, row, k == 0 ? row.before : row.after, from, to, 64f).Into(sheet, c * (cw + 4), k * (ch + 4), 1);
            var mid = RowTrial.At(lane, 8f + Pitch * houses * 0.5f, out _);
            for (int k = 0; k < 2; k++) FromAbove(cw, ch, row, k == 0 ? row.before : row.after, mid, 48f).Into(sheet, c * (cw + 4), (2 + k) * (ch + 4), 1);
            sheet.Number(c * (cw + 4) + 6, 6, Mathf.RoundToInt(skew * 10f), 3);
            var (walls, most, roofs) = Seen(Street(cw * 2, ch * 2, row, row.after, from, to, 64f), row.after);
            float warp = row.after.Max(x => x.Warp), fold = row.after.Max(x => x.Fold);
            var (pa, pb) = row.after.OrderByDescending(x => x.Skew).First().GablePitches();
            float radius = skew > 0f ? Pitch / (2f * skew * Mathf.Deg2Rad) : float.PositiveInfinity;
            Console.WriteLine($"| {skew:0.0} deg | {(skew > 0f ? radius.ToString("0") + " m" : "straight")} | {row.before.Count}, {fb.Share * 100f:0}%, {fb.widestGap:0} m | {row.others.Count}, {fr.Share * 100f:0}%, {fr.widestGap:0} m | {row.after.Count}, {fa.Share * 100f:0}%, {fa.widestGap:0} m | {gb:0} / {ob:0} m2 | {gp:0} / {op:0} m2 | {ga:0} / {oa:0} m2 | {walls * 100f:0.0}% ({most:0.0} deg), {roofs * 100f:0.0}% | {warp:0.00} m, {fold:0.0} deg | {pa:0} / {pb:0} deg |");
        }
        sheet.Save(Path.Combine(folder, file));
    }

    static void OneHouse()
    {
        Console.WriteLine();
        Console.WriteLine("# One house alone, 7 by 10 m, both side walls fanned out: how far its side eave lines lie off a square house's in the picture, from 11 m in front and from a lane 3 m out from its front, 12 m and 25 m along");
        Console.WriteLine("| walls turned | from the front | from the lane, 12 m along | 25 m along |");
        Console.WriteLine("|---|---|---|---|");
        foreach (float skew in new[] { 2.5f, 5f, 7.5f, 10f, 15f, 20f, 30f })
        {
            var sq = FootprintTrial.Rectangle(Vector2.zero, Vector2.up, Pitch, Deep, 0f, KitBuildings.Storey + 0.9f, RidgeTrial.GableToStreet, new Color(0.7f, 0.7f, 0.7f), 1, Vector2.right);
            float t = Mathf.Tan(skew * Mathf.Deg2Rad) * Deep;
            var fan = sq.With(sq.frontA, sq.frontB, sq.backB + Vector2.right * t, sq.backA - Vector2.right * t);
            var at = V(Vector2.zero, 3f);
            Console.WriteLine($"| {skew:0.0} deg | {EaveAngles(fan, V(new Vector2(0f, 11f), Eye), at):0.0} deg | {EaveAngles(fan, V(new Vector2(12f, Shown), Eye), at):0.0} deg | {EaveAngles(fan, V(new Vector2(25f, Shown), Eye), at):0.0} deg |");
        }
    }
}
