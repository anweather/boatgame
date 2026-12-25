// The field village's plan seen from above without the Editor (C145): the field ground's hillshade under the village's lanes, plots and their bounds, yards, works, pads (cut red, retained blue), buildings by use, trees and clutter, half a metre a pixel; with a second path, the plan and the ground under it as JSON for an eye-height block render; village-field <png> [json].
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class FieldVillageTool
{
    public const float FromX = 110f, FromZ = 26f, Wide = 280f, Deep = 300f, PerMetre = 2f;

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "field-village.png";
        var ground = (FieldGround)TestGrounds.Of(FieldGround.Key);
        var plan = TestGroundVillages.Field;
        int w = (int)(Wide * PerMetre), h = (int)(Deep * PerMetre);
        var rgb = new Color[w * h];
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, h, j =>
        {
            for (int i = 0; i < w; i++)
            {
                float x = FromX + (i + 0.5f) / PerMetre, z = FromZ + Deep - (j + 0.5f) / PerMetre;
                float y = ground.Height(x, z);
                float dx = (ground.Height(x + 0.5f, z) - ground.Height(x - 0.5f, z)) / 1f, dz = (ground.Height(x, z + 0.5f) - ground.Height(x, z - 0.5f)) / 1f;
                var n = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(n, light)) * 0.8f + 0.25f;
                var c = ground.Palette.Of(TestGrounds.LookAt(ground, x, z));
                c = Color.Lerp(c, new Color(0.5f, 0.5f, 0.5f), 0.35f) * lit * 1.2f;
                if (Mathf.Repeat(y, 1f) < 0.04f) c *= 0.75f;
                rgb[j * w + i] = c;
            }
        });
        void Fill(Vector2[] poly, Color c, float a)
        {
            Vector2 lo = poly[0], hi = poly[0];
            foreach (var p in poly)
            {
                lo = Vector2.Min(lo, p);
                hi = Vector2.Max(hi, p);
            }
            for (int j = Py(hi.y); j <= Py(lo.y); j++)
                for (int i = Px(lo.x); i <= Px(hi.x); i++)
                {
                    if (i < 0 || j < 0 || i >= w || j >= h) continue;
                    var p = new Vector2(FromX + (i + 0.5f) / PerMetre, FromZ + Deep - (j + 0.5f) / PerMetre);
                    if (FieldVillage.Inside(poly, p)) rgb[j * w + i] = Color.Lerp(rgb[j * w + i], c, a);
                }
        }
        void Line(Vector2[] line, float width, Color c, bool closed = false)
        {
            int n = closed ? line.Length : line.Length - 1;
            for (int k = 0; k < n; k++)
            {
                var a = line[k];
                var b = line[(k + 1) % line.Length];
                float len = Vector2.Distance(a, b);
                for (float t = 0f; t <= len; t += 0.25f)
                {
                    var p = Vector2.Lerp(a, b, len < 1e-3f ? 0f : t / len);
                    float r = width * 0.5f * PerMetre;
                    int ri = Mathf.Max(0, Mathf.CeilToInt(r));
                    for (int dj = -ri; dj <= ri; dj++)
                        for (int di = -ri; di <= ri; di++)
                        {
                            if (di * di + dj * dj > r * r + 0.3f) continue;
                            int i = Px(p.x) + di, j = Py(p.y) + dj;
                            if (i >= 0 && j >= 0 && i < w && j < h) rgb[j * w + i] = c;
                        }
                }
            }
        }
        void Dot(Vector2 at, float radius, Color c, float a)
        {
            int r = Mathf.Max(1, Mathf.RoundToInt(radius * PerMetre));
            for (int dj = -r; dj <= r; dj++)
                for (int di = -r; di <= r; di++)
                {
                    if (di * di + dj * dj > r * r) continue;
                    int i = Px(at.x) + di, j = Py(at.y) + dj;
                    if (i >= 0 && j >= 0 && i < w && j < h) rgb[j * w + i] = Color.Lerp(rgb[j * w + i], c, a);
                }
        }
        foreach (var y in plan.yards) Fill(y.corners, YardColour(y.kind), 0.35f);
        foreach (var wk in plan.works)
        {
            var water = new Color(0.25f, 0.42f, 0.55f);
            if (wk.closed) Fill(wk.shape, wk.kind == FieldVillage.WorkKind.Forge ? new Color(0.2f, 0.1f, 0.05f) : water, 0.9f);
            else Line(wk.shape, wk.width, water);
        }
        foreach (var l in plan.lanes)
        {
            var c = l.kind switch
            {
                FieldVillage.LaneKind.Lane => new Color(0.62f, 0.55f, 0.42f),
                FieldVillage.LaneKind.Track => new Color(0.55f, 0.47f, 0.35f),
                FieldVillage.LaneKind.Drive => new Color(0.72f, 0.68f, 0.6f),
                _ => new Color(0.5f, 0.4f, 0.3f),
            };
            Line(l.line, l.width, c);
        }
        foreach (var p in plan.plots)
            foreach (var s in p.sides)
                if (s.kind != FieldVillage.Bound.None) Line(s.line, s.kind is FieldVillage.Bound.Wall or FieldVillage.Bound.DryWall or FieldVillage.Bound.Hedge ? 1f : 0.5f, BoundColour(s.kind));
        foreach (var p in plan.plots)
            foreach (var g in p.gates) Dot(g.at, g.width * 0.5f, new Color(1f, 0.85f, 0.2f), 1f);
        foreach (var b in plan.buildings)
        {
            var pad = b.pad;
            if (pad.Scar || pad.Retained) Line(pad.footprint, 0.5f, pad.Scar && pad.Retained ? new Color(0.8f, 0.2f, 0.8f) : pad.Scar ? new Color(0.85f, 0.15f, 0.1f) : new Color(0.15f, 0.3f, 0.9f), true);
            Fill(b.Footprint(), UseColour(b.use), 1f);
            Line(new[] { b.Local(-b.along * 0.5f, 0f), b.Local(b.along * 0.5f, 0f) }, 0.4f, UseColour(b.use) * 0.6f);
            Dot(b.Door, 0.5f, Color.white, 1f);
        }
        foreach (var y in plan.yards)
            if (y.pad != null && (y.pad.Scar || y.pad.Retained)) Line(y.pad.footprint, 0.4f, y.pad.Scar ? new Color(0.85f, 0.15f, 0.1f) : new Color(0.15f, 0.3f, 0.9f), true);
        foreach (var f in plan.frontages) Line(f.Bank, 0.6f, new Color(0.95f, 0.5f, 0.1f));
        foreach (var t in plan.trees) Dot(t.at, t.wood == FieldVillage.Wood.Apple ? 2f : 3.5f, new Color(0.1f, 0.25f, 0.08f), 0.75f);
        foreach (var c in plan.clutter) Dot(c.at, 0.5f, new Color(0.1f, 0.08f, 0.06f), 1f);
        var picture = new Picture(w, h);
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) picture.Set(i, j, rgb[j * w + i].r, rgb[j * w + i].g, rgb[j * w + i].b);
        picture.Save(into);
        Console.WriteLine($"{into}: {w} x {h}");
        Report(plan);
        if (args.Length > 2) Json(plan, ground, args[2]);
        return 0;
    }

    static int Px(float x) => Mathf.FloorToInt((x - FromX) * PerMetre);

    static int Py(float z) => Mathf.FloorToInt((FromZ + Deep - z) * PerMetre);

    public static Color UseColour(FieldVillage.Use u) => u switch
    {
        FieldVillage.Use.Farmhouse => new Color(0.85f, 0.75f, 0.35f),
        FieldVillage.Use.Cottage => new Color(0.92f, 0.55f, 0.3f),
        FieldVillage.Use.Barn or FieldVillage.Use.Granary => new Color(0.55f, 0.35f, 0.2f),
        FieldVillage.Use.Byre or FieldVillage.Use.Stable or FieldVillage.Use.Pigsty or FieldVillage.Use.Henhouse => new Color(0.65f, 0.5f, 0.4f),
        FieldVillage.Use.Cartshed or FieldVillage.Use.Woodshed or FieldVillage.Use.Privy or FieldVillage.Use.Shelter => new Color(0.45f, 0.42f, 0.38f),
        FieldVillage.Use.Smithy => new Color(0.2f, 0.2f, 0.22f),
        FieldVillage.Use.Mill or FieldVillage.Use.MillHouse => new Color(0.4f, 0.55f, 0.75f),
        _ => new Color(0.9f, 0.88f, 0.85f),
    };

    static Color YardColour(FieldVillage.YardKind k) => k switch
    {
        FieldVillage.YardKind.Farmyard or FieldVillage.YardKind.MillYard or FieldVillage.YardKind.Apron => new Color(0.45f, 0.38f, 0.28f),
        FieldVillage.YardKind.Garden => new Color(0.35f, 0.55f, 0.2f),
        FieldVillage.YardKind.Orchard => new Color(0.3f, 0.5f, 0.25f),
        FieldVillage.YardKind.Stackyard => new Color(0.75f, 0.65f, 0.35f),
        FieldVillage.YardKind.Court => new Color(0.75f, 0.72f, 0.65f),
        _ => new Color(0.4f, 0.55f, 0.3f),
    };

    static Color BoundColour(FieldVillage.Bound b) => b switch
    {
        FieldVillage.Bound.Picket => new Color(0.97f, 0.97f, 0.92f),
        FieldVillage.Bound.Hedge => new Color(0.08f, 0.22f, 0.06f),
        FieldVillage.Bound.DryWall or FieldVillage.Bound.Wall => new Color(0.6f, 0.6f, 0.58f),
        FieldVillage.Bound.Hurdle => new Color(0.5f, 0.35f, 0.2f),
        _ => new Color(0.75f, 0.6f, 0.45f),
    };

    static void Report(FieldVillage.Plan plan)
    {
        Console.WriteLine($"{plan.buildings.Count} buildings, {plan.plots.Count} plots, {plan.lanes.Count} lanes and paths, {plan.yards.Count} yards, {plan.works.Count} works, {plan.trees.Count} trees, {plan.clutter.Count} clutter");
        foreach (var b in plan.buildings)
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-26} {1,-10} at {2,5:0},{3,5:0} {4,4:0.0}x{5,4:0.0} floor {6,5:0.00} cut {7,4:0.00} fill {8,4:0.00}{9}{10}", b.name, b.use, b.at.x, b.at.y, b.along, b.across, b.pad.floor, b.pad.Cut, b.pad.Fill, b.pad.Scar ? " scar" : "", b.pad.Retained ? " wall" : ""));
        foreach (var p in plan.plots)
            Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-26} {1,-8} along {2} {3,6:0.0} to {4,6:0.0}, {5,5:0} m2, gates {6}", p.name, p.holder, p.lane.name, p.s0, p.s1, FieldVillage.Area(p.corners), p.gates.Count));
        foreach (var y in plan.yards)
            if (y.pad != null) Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-26} {1,-10} floor {2,5:0.00} cut {3,4:0.00} fill {4,4:0.00}", y.plot.name, y.kind, y.pad.floor, y.pad.Cut, y.pad.Fill));
    }

    static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    static string Pts(IEnumerable<Vector2> ps) => "[" + string.Join(",", ps.Select(p => $"[{F(p.x)},{F(p.y)}]")) + "]";

    static void Json(FieldVillage.Plan plan, FieldGround ground, string path)
    {
        var s = new StringBuilder();
        s.Append("{\"from\":[").Append(F(FromX - 60f)).Append(',').Append(F(FromZ - 60f)).Append("],\"step\":1,\"n\":").Append((int)(Deep + 140f)).Append(",\"heights\":[");
        int n = (int)(Deep + 140f);
        var hs = new float[n * n];
        var cs = new Color[n * n];
        Parallel.For(0, n, j =>
        {
            for (int i = 0; i < n; i++)
            {
                float x = FromX - 60f + i, z = FromZ - 60f + j;
                hs[j * n + i] = ground.Height(x, z);
                cs[j * n + i] = ground.Palette.Of(TestGrounds.LookAt(ground, x, z));
            }
        });
        s.Append(string.Join(",", hs.Select(F))).Append("],\"colours\":[");
        s.Append(string.Join(",", cs.Select(c => $"[{F(c.r)},{F(c.g)},{F(c.b)}]"))).Append("],\"buildings\":[");
        s.Append(string.Join(",", plan.buildings.Select(b => $"{{\"name\":\"{b.name}\",\"use\":\"{b.use}\",\"foot\":{Pts(b.Footprint())},\"ridge\":[{F(b.ridge.x)},{F(b.ridge.y)}],\"face\":[{F(b.face.x)},{F(b.face.y)}],\"along\":{F(b.along)},\"across\":{F(b.across)},\"at\":[{F(b.at.x)},{F(b.at.y)}],\"floor\":{F(b.pad.floor)},\"eaves\":{F(b.eaves)},\"top\":{F(b.Ridge)},\"pitch\":{F(b.pitch)},\"sag\":{F(b.sag)},\"roof\":\"{b.roof}\",\"cover\":\"{b.cover}\",\"wall\":\"{b.wall}\",\"open\":{(b.open ? "true" : "false")},\"pad\":{Pts(b.pad.footprint)}}}")));
        s.Append("],\"yards\":[");
        s.Append(string.Join(",", plan.yards.Select(y => $"{{\"kind\":\"{y.kind}\",\"corners\":{Pts(y.corners)},\"floor\":{(y.pad == null ? "null" : F(y.pad.floor))}}}")));
        s.Append("],\"lanes\":[");
        s.Append(string.Join(",", plan.lanes.Select(l => $"{{\"kind\":\"{l.kind}\",\"width\":{F(l.width)},\"line\":{Pts(l.line)}}}")));
        s.Append("],\"bounds\":[");
        s.Append(string.Join(",", plan.plots.SelectMany(p => p.sides).Where(d => d.kind != FieldVillage.Bound.None).Select(d => $"{{\"kind\":\"{d.kind}\",\"line\":{Pts(d.line)}}}")));
        s.Append("],\"gates\":[");
        s.Append(string.Join(",", plan.plots.SelectMany(p => p.gates).Select(g => $"[{F(g.at.x)},{F(g.at.y)},{F(g.width)}]")));
        s.Append("],\"works\":[");
        s.Append(string.Join(",", plan.works.Select(wk => $"{{\"kind\":\"{wk.kind}\",\"shape\":{Pts(wk.shape)},\"level\":{F(wk.level)},\"width\":{F(wk.width)},\"closed\":{(wk.closed ? "true" : "false")}}}")));
        s.Append("],\"trees\":[");
        s.Append(string.Join(",", plan.trees.Select(t => $"[{F(t.at.x)},{F(t.at.y)},{F(t.height)},\"{t.wood}\"]")));
        var scatter = ground.Scatter();
        s.Append("],\"ground_trees\":[");
        s.Append(string.Join(",", scatter.trees.Where(t => t.foot.x > FromX - 60f && t.foot.x < FromX + Wide + 60f && t.foot.z > FromZ - 60f && t.foot.z < FromZ + Deep + 60f).Select(t => $"[{F(t.foot.x)},{F(t.foot.z)},{F(t.height)},{F(t.crown)},{(int)t.kind}]")));
        s.Append("],\"frontages\":[");
        s.Append(string.Join(",", plan.frontages.Select(f => Pts(f.Bank))));
        s.Append("],\"clearings\":[");
        s.Append(string.Join(",", plan.Clearings.Select(Pts)));
        s.Append("],\"clutter\":[");
        s.Append(string.Join(",", plan.clutter.Select(c => $"[{F(c.at.x)},{F(c.at.y)},\"{c.kind}\",{F(c.turn)}]")));
        s.Append("]}");
        File.WriteAllText(path, s.ToString());
        Console.WriteLine($"{path}: the plan and {n} x {n} heights");
    }
}
