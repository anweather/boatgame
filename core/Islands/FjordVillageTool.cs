// The fjord village's plan drawn over its ground's hillshade (C145): pads, lanes, plots by their bounds, buildings by their use, works and clutter, with every pad's floor, cut and fill and every way's steepest stretch printed; with a second path, the plan as JSON for an eye-height block render; village-fjord <png> [json].
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class FjordVillageTool
{
    public const float FromX = 398f, FromZ = 522f, ToX = 562f, ToZ = 716f, Step = 0.4f;

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "village-fjord.png";
        var plan = TestGroundVillages.Fjord;
        Print(plan);
        Draw(plan, into);
        if (args.Length > 2) File.WriteAllText(args[2], Json(plan));
        return 0;
    }

    public static float Steepest(FjordLane lane, out Vector2 where)
    {
        float worst = 0f;
        where = lane.line[0];
        for (int i = 1; i < lane.line.Length; i++)
        {
            var a = lane.line[i - 1];
            var b = lane.line[i];
            int n = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) / 2f));
            for (int k = 0; k < n; k++)
            {
                var p = Vector2.Lerp(a, b, k / (float)n);
                var q = Vector2.Lerp(a, b, (k + 1) / (float)n);
                float g = Mathf.Abs(FjordGround.Height(q.x, q.y) - FjordGround.Height(p.x, p.y)) / Mathf.Max(0.01f, Vector2.Distance(p, q));
                if (g > worst)
                {
                    worst = g;
                    where = p;
                }
            }
        }
        return worst;
    }

    static void Print(FjordVillagePlan plan)
    {
        Console.WriteLine($"{plan.buildings.Count} buildings, {plan.terraces.Count} terraces, {plan.lanes.Count} ways, {plan.plots.Count} plots, {plan.yards.Count} yards, {plan.works.Count} works, {plan.clutter.Count} clutter points");
        foreach (var b in plan.buildings)
            Console.WriteLine($"{b.name,-26} {b.use,-10} at {b.pad.centre.x:0.0},{b.pad.centre.y:0.0} {b.pad.size.x:0.0}x{b.pad.size.y:0.0} turn {b.pad.turn:0} floor {b.pad.floor:0.00} ground {b.pad.low:0.00}..{b.pad.high:0.00} cut {b.pad.cut:0.00} fill {b.pad.fill:0.00} eaves {b.eaves:0.0} {b.roof} {b.pitch:0} {b.state} {b.age}y");
        foreach (var b in plan.buildings)
        {
            float reach = FjordVillage.DoorReach(plan, b.door);
            if (reach > 3f) Console.WriteLine($"  {b.name}'s door at {b.door.x:0.0},{b.door.y:0.0} is {reach:0.0} m from a way or yard");
        }
        for (int i = 0; i < plan.buildings.Count; i++)
            for (int k = i + 1; k < plan.buildings.Count; k++)
                if (FjordVillage.Overlap(plan.buildings[i].pad, plan.buildings[k].pad)) Console.WriteLine($"  {plan.buildings[i].name} overlaps {plan.buildings[k].name}");
        foreach (var t in plan.terraces)
            foreach (var b in plan.buildings)
                if (FjordVillage.Overlap(t, b.pad, -0.3f)) Console.WriteLine($"  the terrace at {t.centre.x:0},{t.centre.y:0} overlaps {b.name}");
        foreach (var l in plan.lanes)
            foreach (var b in plan.buildings)
                if (FjordVillage.Crosses(l, b.pad, 0.8f)) Console.WriteLine($"  {l.name} crosses {b.name}");
        foreach (var t in plan.terraces)
            Console.WriteLine($"terrace at {t.centre.x:0.0},{t.centre.y:0.0} floor {t.floor:0.00} ground {t.low:0.00}..{t.high:0.00} cut {t.cut:0.00} fill {t.fill:0.00}");
        foreach (var l in plan.lanes)
        {
            float g = Steepest(l, out var at);
            Console.WriteLine($"{l.name,-20} {l.way,-6} {l.width:0.0} m wide, {l.Length:0} m, steepest 1 in {1f / Mathf.Max(g, 1e-4f):0.0} at {at.x:0},{at.y:0}");
        }
        foreach (var p in plan.plots) Console.WriteLine($"{p.name,-28} {p.Area:0} m2, {string.Join(",", p.bounds.Distinct())}");
    }

    static Color UseColour(FjordUse use) => use switch
    {
        FjordUse.Cottage => new Color(0.85f, 0.35f, 0.25f),
        FjordUse.House => new Color(0.95f, 0.85f, 0.3f),
        FjordUse.BoatShed => new Color(0.35f, 0.55f, 0.95f),
        FjordUse.FishStore => new Color(0.25f, 0.85f, 0.9f),
        FjordUse.Smokehouse => new Color(0.5f, 0.3f, 0.2f),
        FjordUse.Byre or FjordUse.HayBarn => new Color(0.6f, 0.45f, 0.75f),
        _ => new Color(0.9f, 0.6f, 0.2f),
    };

    static Color BoundColour(FjordBound b) => b switch
    {
        FjordBound.DryStoneWall => new Color(0.82f, 0.82f, 0.8f),
        FjordBound.RetainingWall => new Color(1f, 1f, 1f),
        FjordBound.WattleFence => new Color(0.55f, 0.38f, 0.2f),
        FjordBound.PalingFence => new Color(0.95f, 0.9f, 0.75f),
        FjordBound.Hedge => new Color(0.15f, 0.4f, 0.12f),
        _ => new Color(0f, 0f, 0f, 0f),
    };

    static void Draw(FjordVillagePlan plan, string into)
    {
        int w = Mathf.RoundToInt((ToX - FromX) / Step), h = Mathf.RoundToInt((ToZ - FromZ) / Step);
        var pic = new Picture(w, h);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float x = FromX + (i + 0.5f) * Step, z = FromZ + (j + 0.5f) * Step;
                float y = FjordGround.Height(x, z);
                float dx = (FjordGround.Height(x + 0.5f, z) - FjordGround.Height(x - 0.5f, z)), dz = (FjordGround.Height(x, z + 0.5f) - FjordGround.Height(x, z - 0.5f));
                var n = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(n, light)) * 0.7f + 0.3f;
                var c = FjordGroundTool.Tint(FjordGround.Cover(x, z));
                if (y < FjordGround.Water) c = Color.Lerp(new Color(0.35f, 0.5f, 0.55f), new Color(0.1f, 0.2f, 0.3f), Mathf.Clamp01(-y / 5f));
                float yr = FjordGround.Height(x + Step, z), yu = FjordGround.Height(x, z + Step);
                bool contour = Mathf.Floor(y) != Mathf.Floor(yr) || Mathf.Floor(y) != Mathf.Floor(yu);
                bool five = Mathf.Floor(y / 5f) != Mathf.Floor(yr / 5f) || Mathf.Floor(y / 5f) != Mathf.Floor(yu / 5f);
                float k = five ? 0.55f : contour ? 0.8f : 1f;
                pic.Set(i, h - 1 - j, c.r * lit * k * 0.85f, c.g * lit * k * 0.85f, c.b * lit * k * 0.85f);
            }
        foreach (var p in plan.plots) Fill(pic, p.edge, p.use == FjordUse.HayBarn ? new Color(0.55f, 0.75f, 0.35f) : new Color(0.75f, 0.65f, 0.45f), 0.25f);
        foreach (var y in plan.yards) Fill(pic, y.edge, y.surface == FjordSurface.Shingle ? new Color(0.7f, 0.7f, 0.68f) : new Color(0.55f, 0.42f, 0.3f), 0.55f);
        foreach (var l in plan.lanes)
            for (int i = 1; i < l.line.Length; i++) Line(pic, l.line[i - 1], l.line[i], l.width, l.way == FjordWay.Track ? new Color(0.7f, 0.75f, 0.5f) : new Color(0.72f, 0.6f, 0.45f), 0.9f);
        foreach (var wk in plan.works)
        {
            var c = wk.kind switch
            {
                FjordWorkKind.Slipway => new Color(0.45f, 0.3f, 0.18f),
                FjordWorkKind.FishRack => new Color(0.95f, 0.95f, 0.95f),
                FjordWorkKind.NetRack => new Color(0.2f, 0.2f, 0.2f),
                FjordWorkKind.HayRack => new Color(0.85f, 0.8f, 0.3f),
                FjordWorkKind.Midden => new Color(0.4f, 0.35f, 0.2f),
                _ => new Color(0.6f, 0.55f, 0.45f),
            };
            Line(pic, wk.from, wk.to, Mathf.Max(wk.width, 0.8f), c, 1f);
        }
        foreach (var pad in plan.Pads)
        {
            var c = pad.Scarred || pad.Walled ? new Color(1f, 0.2f, 0.6f) : new Color(0.9f, 0.9f, 0.9f);
            var big = new FjordPad(pad.centre, pad.size + new Vector2(1.2f, 1.2f), pad.turn, pad.floor, 0f, 0f, 0f, 0f, Vector2.zero);
            Outline(pic, big.Corners, c);
        }
        foreach (var b in plan.buildings)
        {
            Fill(pic, b.pad.Corners, UseColour(b.use), 1f);
            var ridge = b.pad.Along * (b.pad.size.x * 0.5f);
            Line(pic, b.pad.centre - ridge, b.pad.centre + ridge, 0.3f, new Color(0.1f, 0.1f, 0.1f), 0.8f);
            Dot(pic, b.door, 0.6f, new Color(1f, 1f, 1f));
        }
        foreach (var p in plan.plots)
            for (int i = 0; i < p.edge.Length; i++)
            {
                var c = BoundColour(p.bounds[i]);
                if (c.a > 0f) Line(pic, p.edge[i], p.edge[(i + 1) % p.edge.Length], 0.5f, c, 1f);
            }
        foreach (var c in plan.clutter) Dot(pic, c.at, 0.5f, new Color(1f, 0.55f, 0f));
        pic.Save(into);
        Console.WriteLine($"{into}: {w} x {h}, {Step} m a pixel, x {FromX}..{ToX}, z {FromZ}..{ToZ}");
    }

    static (int, int) Px(Vector2 p) => (Mathf.FloorToInt((p.x - FromX) / Step), Mathf.RoundToInt((ToZ - FromZ) / Step) - 1 - Mathf.FloorToInt((p.y - FromZ) / Step));

    static void Blend(Picture pic, int i, int j, Color c, float a)
    {
        if (i < 0 || j < 0 || i >= pic.width || j >= pic.height) return;
        int k = (j * pic.width + i) * 3;
        pic.Set(i, j, Mathf.Lerp(pic.rgb[k] / 255f, c.r, a), Mathf.Lerp(pic.rgb[k + 1] / 255f, c.g, a), Mathf.Lerp(pic.rgb[k + 2] / 255f, c.b, a));
    }

    static void Fill(Picture pic, Vector2[] poly, Color c, float a)
    {
        float x0 = poly.Min(p => p.x), x1 = poly.Max(p => p.x), z0 = poly.Min(p => p.y), z1 = poly.Max(p => p.y);
        for (float z = z0; z <= z1; z += Step * 0.5f)
            for (float x = x0; x <= x1; x += Step * 0.5f)
                if (FjordVillage.Inside(poly, new Vector2(x, z)))
                {
                    var (i, j) = Px(new Vector2(x, z));
                    Blend(pic, i, j, c, a);
                }
    }

    static void Outline(Picture pic, Vector2[] poly, Color c)
    {
        for (int i = 0; i < poly.Length; i++) Line(pic, poly[i], poly[(i + 1) % poly.Length], 0.3f, c, 1f);
    }

    static void Line(Picture pic, Vector2 a, Vector2 b, float width, Color c, float alpha)
    {
        float len = Vector2.Distance(a, b);
        var d = len > 0f ? (b - a) / len : Vector2.right;
        var n = new Vector2(-d.y, d.x);
        for (float s = 0f; s <= len; s += Step * 0.5f)
            for (float t = -width * 0.5f; t <= width * 0.5f; t += Step * 0.5f)
            {
                var (i, j) = Px(a + d * s + n * t);
                Blend(pic, i, j, c, alpha);
            }
    }

    static void Dot(Picture pic, Vector2 p, float r, Color c)
    {
        for (float z = -r; z <= r; z += Step * 0.5f)
            for (float x = -r; x <= r; x += Step * 0.5f)
                if (x * x + z * z <= r * r)
                {
                    var (i, j) = Px(p + new Vector2(x, z));
                    Blend(pic, i, j, c, 1f);
                }
    }

    static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

    static string Pts(Vector2[] ps) => "[" + string.Join(",", ps.Select(p => $"[{F(p.x)},{F(p.y)}]")) + "]";

    static string Json(FjordVillagePlan plan)
    {
        var s = new StringBuilder("{\"buildings\":[");
        s.Append(string.Join(",", plan.buildings.Select(b => $"{{\"name\":\"{b.name}\",\"use\":\"{b.use}\",\"corners\":{Pts(b.pad.Corners)},\"along\":[{F(b.pad.Along.x)},{F(b.pad.Along.y)}],\"size\":[{F(b.pad.size.x)},{F(b.pad.size.y)}],\"floor\":{F(b.pad.floor)},\"eaves\":{F(b.eaves)},\"pitch\":{F(b.pitch)},\"roof\":\"{b.roof}\",\"state\":\"{b.state}\"}}")));
        s.Append("],\"terraces\":[");
        s.Append(string.Join(",", plan.Pads.Select(p => $"{{\"corners\":{Pts(p.Corners)},\"floor\":{F(p.floor)}}}")));
        s.Append("],\"lanes\":[");
        s.Append(string.Join(",", plan.lanes.Select(l => $"{{\"name\":\"{l.name}\",\"way\":\"{l.way}\",\"width\":{F(l.width)},\"line\":{Pts(l.line)}}}")));
        s.Append("],\"plots\":[");
        s.Append(string.Join(",", plan.plots.Select(p => $"{{\"name\":\"{p.name}\",\"edge\":{Pts(p.edge)},\"bounds\":[{string.Join(",", p.bounds.Select(b => $"\"{b}\""))}]}}")));
        s.Append("],\"works\":[");
        s.Append(string.Join(",", plan.works.Select(w => $"{{\"kind\":\"{w.kind}\",\"from\":[{F(w.from.x)},{F(w.from.y)}],\"to\":[{F(w.to.x)},{F(w.to.y)}],\"width\":{F(w.width)},\"high\":{F(w.high)}}}")));
        s.Append("],\"clutter\":[");
        s.Append(string.Join(",", plan.clutter.Select(c => $"{{\"kind\":\"{c.kind}\",\"at\":[{F(c.at.x)},{F(c.at.y)}]}}")));
        s.Append("]}");
        return s.ToString();
    }
}
