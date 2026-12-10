// The forest hamlet's plan seen from above without Unity (C145): the forest ground's hillshade with a contour each metre under its yards, plots by their bounds, lanes, pads (red where a scar is cut, blue where a wall holds the fill), buildings coloured by use, works, stumps, clutter and the trees the plan leaves standing; each pad's earthwork and each lane's steepest grade printed; with a folder, the ground and the plan as raw numbers for tools/measure/city/village_eye.py; village-forest <png> [folder].
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class ForestVillageTool
{
    public const float From = 140f, To = 280f, Low = 95f, High = 222f, Scale = 5f, DumpFrom = 60f, DumpTo = 340f, DumpLow = 40f, DumpHigh = 290f;

    static ForestGround g;
    static Picture picture;
    static int w, h;

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "village-forest.png";
        string folder = args.Length > 2 ? args[2] : null;
        var timer = Stopwatch.StartNew();
        g = ((ForestGround)TestGrounds.Of(ForestGround.Key));
        var trees = Standing();
        Draw(trees);
        picture.Save(into);
        Report();
        if (folder != null) Raw(folder, trees);
        Console.WriteLine($"{into}: {w} x {h}, done in {timer.Elapsed.TotalSeconds:0.00} s");
        return 0;
    }

    public static List<TestTree> Standing()
    {
        var kept = new List<TestTree>();
        foreach (var t in g.Scatter().trees)
        {
            if (t.foot.x < DumpFrom || t.foot.x > DumpTo || t.foot.z < DumpLow || t.foot.z > DumpHigh) continue;
            if (ForestVillage.Clears(t.foot.x, t.foot.z)) continue;
            kept.Add(t);
        }
        return kept;
    }

    static (int, int) Px(Vector2 p) => ((int)((p.x - From) * Scale), (int)((High - p.y) * Scale));

    static Vector2 World(int i, int j) => new(From + (i + 0.5f) / Scale, High - (j + 0.5f) / Scale);

    static void Blend(int i, int j, Color c, float a)
    {
        if (i < 0 || j < 0 || i >= w || j >= h) return;
        int k = (j * w + i) * 3;
        picture.Set(i, j, Mathf.Lerp(picture.rgb[k] / 255f, c.r, a), Mathf.Lerp(picture.rgb[k + 1] / 255f, c.g, a), Mathf.Lerp(picture.rgb[k + 2] / 255f, c.b, a));
    }

    static void Fill(Vector2[] poly, Color c, float a)
    {
        float x0 = float.MaxValue, z0 = float.MaxValue, x1 = float.MinValue, z1 = float.MinValue;
        foreach (var p in poly)
        {
            x0 = Mathf.Min(x0, p.x);
            x1 = Mathf.Max(x1, p.x);
            z0 = Mathf.Min(z0, p.y);
            z1 = Mathf.Max(z1, p.y);
        }
        var (i0, j0) = Px(new Vector2(x0, z1));
        var (i1, j1) = Px(new Vector2(x1, z0));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
                if (ForestVillage.Inside(poly, World(i, j))) Blend(i, j, c, a);
    }

    static void Line(Vector2 a, Vector2 b, float wide, Color c, float alpha = 1f)
    {
        float r = Mathf.Max(0.5f, wide * Scale * 0.5f);
        int steps = Mathf.CeilToInt(Vector2.Distance(a, b) * Scale * 2f) + 1;
        var done = new HashSet<long>();
        for (int s = 0; s <= steps; s++)
        {
            var p = Vector2.Lerp(a, b, s / (float)steps);
            var (ci, cj) = Px(p);
            int ri = Mathf.CeilToInt(r);
            for (int dj = -ri; dj <= ri; dj++)
                for (int di = -ri; di <= ri; di++)
                    if (di * di + dj * dj <= r * r && done.Add(((long)(cj + dj) << 32) | (uint)(ci + di))) Blend(ci + di, cj + dj, c, alpha);
        }
    }

    static void Ring(Vector2[] poly, float wide, Color c, float alpha = 1f)
    {
        for (int k = 0; k < poly.Length; k++) Line(poly[k], poly[(k + 1) % poly.Length], wide, c, alpha);
    }

    static void Disc(Vector2 at, float radius, Color c, float alpha = 1f)
    {
        var (ci, cj) = Px(at);
        int r = Mathf.Max(1, Mathf.RoundToInt(radius * Scale));
        for (int dj = -r; dj <= r; dj++)
            for (int di = -r; di <= r; di++)
                if (di * di + dj * dj <= r * r) Blend(ci + di, cj + dj, c, alpha);
    }

    static readonly Color Water = new(0.22f, 0.36f, 0.55f);

    public static Color UseColour(ForestVillage.Use u) => u switch
    {
        ForestVillage.Use.Cottage => new Color(0.93f, 0.78f, 0.35f),
        ForestVillage.Use.Hovel => new Color(0.8f, 0.6f, 0.3f),
        ForestVillage.Use.Lodge => new Color(0.98f, 0.95f, 0.75f),
        ForestVillage.Use.BurnersHut => new Color(0.55f, 0.35f, 0.25f),
        ForestVillage.Use.CharcoalStore => new Color(0.3f, 0.28f, 0.3f),
        ForestVillage.Use.SawpitShed => new Color(0.85f, 0.55f, 0.3f),
        ForestVillage.Use.Woodshed or ForestVillage.Use.CartShed or ForestVillage.Use.Barn => new Color(0.75f, 0.6f, 0.45f),
        _ => new Color(0.8f, 0.5f, 0.55f),
    };

    static Color BoundColour(ForestVillage.Bound b) => b switch
    {
        ForestVillage.Bound.Wattle => new Color(0.82f, 0.68f, 0.42f),
        ForestVillage.Bound.DeadHedge => new Color(0.45f, 0.36f, 0.28f),
        ForestVillage.Bound.Hedge => new Color(0.12f, 0.4f, 0.12f),
        ForestVillage.Bound.Pales => new Color(0.95f, 0.93f, 0.88f),
        ForestVillage.Bound.Gate => new Color(1f, 0.9f, 0.1f),
        _ => new Color(0f, 0f, 0f),
    };

    static Color LaneColour(ForestVillage.LaneKind k) => k switch
    {
        ForestVillage.LaneKind.Track => new Color(0.72f, 0.6f, 0.42f),
        ForestVillage.LaneKind.Ride => new Color(0.58f, 0.44f, 0.3f),
        ForestVillage.LaneKind.Path => new Color(0.78f, 0.7f, 0.55f),
        _ => new Color(0.66f, 0.6f, 0.5f),
    };

    static void Draw(List<TestTree> trees)
    {
        w = (int)((To - From) * Scale);
        h = (int)((High - Low) * Scale);
        picture = new Picture(w, h);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, h, j =>
        {
            for (int i = 0; i < w; i++)
            {
                var p = World(i, j);
                float y = g.Height(p.x, p.y);
                float dx = (g.Height(p.x + 0.5f, p.y) - g.Height(p.x - 0.5f, p.y)), dz = (g.Height(p.x, p.y + 0.5f) - g.Height(p.x, p.y - 0.5f));
                var normal = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(normal, light)) * 0.75f + 0.25f;
                float wooded = g.Wooded(p.x, p.y);
                var c = Color.Lerp(new Color(0.6f, 0.66f, 0.42f), new Color(0.32f, 0.38f, 0.22f), wooded);
                if (y < ForestGround.WaterLevel) c = Water;
                float step = 1f / Scale;
                bool contour = Mathf.Floor(y) != Mathf.Floor(g.Height(p.x + step, p.y)) || Mathf.Floor(y) != Mathf.Floor(g.Height(p.x, p.y - step));
                if (contour && y > ForestGround.WaterLevel) c *= 0.8f;
                picture.Set(i, j, c.r * lit, c.g * lit, c.b * lit);
            }
        });
        foreach (var y in ForestVillage.Yards)
        {
            var c = y.surface switch
            {
                ForestVillage.Surface.Chips => new Color(0.85f, 0.72f, 0.5f),
                ForestVillage.Surface.Ash => new Color(0.2f, 0.19f, 0.18f),
                ForestVillage.Surface.Garden => new Color(0.42f, 0.3f, 0.2f),
                ForestVillage.Surface.Grass => new Color(0.5f, 0.6f, 0.3f),
                _ => new Color(0.62f, 0.52f, 0.38f),
            };
            Fill(y.edge, c, 0.45f);
        }
        foreach (var wk in ForestVillage.Works)
            switch (wk.kind)
            {
                case ForestVillage.WorkKind.Terrace:
                    Fill(wk.print.Corners(), new Color(0.42f, 0.3f, 0.2f), 0.55f);
                    break;
                case ForestVillage.WorkKind.StumpField:
                    Fill(ForestVillage.FieldEdge, new Color(0.55f, 0.55f, 0.3f), 0.35f);
                    break;
                case ForestVillage.WorkKind.OldHearth:
                    Disc(wk.print.at, wk.print.wide * 0.5f, new Color(0.15f, 0.14f, 0.13f), 0.55f);
                    break;
            }
        foreach (var l in ForestVillage.Lanes)
            for (int k = 1; k < l.line.Length; k++) Line(l.line[k - 1], l.line[k], l.width, LaneColour(l.kind), 0.9f);
        foreach (var plot in ForestVillage.Plots)
            for (int k = 0; k < plot.edge.Length; k++)
                if (plot.bounds[k] != ForestVillage.Bound.Open) Line(plot.edge[k], plot.edge[(k + 1) % plot.edge.Length], 0.5f, BoundColour(plot.bounds[k]));
        foreach (var pad in TestGroundVillages.ForestPads)
        {
            var c = pad.Below == ForestVillage.Earth.Wall ? new Color(0.2f, 0.4f, 1f) : pad.Above == ForestVillage.Earth.Scar ? new Color(0.95f, 0.2f, 0.15f) : new Color(1f, 1f, 1f);
            Ring(pad.print.Corners(ForestVillage.Apron), 0.25f, c, 0.9f);
        }
        foreach (var wk in ForestVillage.Works)
            switch (wk.kind)
            {
                case ForestVillage.WorkKind.Sawpit:
                    Fill(wk.print.Corners(), new Color(0.2f, 0.12f, 0.06f), 1f);
                    break;
                case ForestVillage.WorkKind.LogStack:
                case ForestVillage.WorkKind.Cordwood:
                    Fill(wk.print.Corners(), new Color(0.6f, 0.42f, 0.25f), 0.95f);
                    break;
                case ForestVillage.WorkKind.Clamp:
                    Disc(wk.print.at, wk.print.wide * 0.5f, new Color(0.08f, 0.07f, 0.07f), 0.95f);
                    break;
                case ForestVillage.WorkKind.KeptTree:
                    Disc(wk.print.at, wk.print.wide * 0.5f, new Color(0.1f, 0.3f, 0.08f), 0.7f);
                    break;
                case ForestVillage.WorkKind.Ramp:
                case ForestVillage.WorkKind.Ford:
                    Fill(wk.print.Corners(), new Color(0.6f, 0.58f, 0.5f), 0.8f);
                    break;
                case ForestVillage.WorkKind.Bridge:
                case ForestVillage.WorkKind.Dipping:
                    Fill(wk.print.Corners(), new Color(0.55f, 0.38f, 0.22f), 1f);
                    break;
            }
        foreach (var b in ForestVillage.Buildings)
        {
            var c = UseColour(b.use);
            if (b.roof == ForestVillage.Roof.Cone) Disc(b.print.at, b.print.wide * 0.5f, c);
            else
            {
                Fill(b.print.Corners(), c, b.walls == ForestVillage.Walls.Open ? 0.6f : 1f);
                Ring(b.print.Corners(), 0.2f, c * 0.5f);
                Line(b.print.at, b.print.Local(0f, b.print.deep * 0.5f), 0.3f, c * 0.45f);
            }
        }
        foreach (var s in ForestVillage.Stumps) Disc(s.at, Mathf.Max(0.25f, s.girth * 0.5f), new Color(0.5f, 0.32f, 0.18f));
        foreach (var t in ForestVillage.Things) Disc(t.at, 0.35f, new Color(0.85f, 0.2f, 0.75f));
        foreach (var t in trees)
        {
            if (t.foot.x < From || t.foot.x > To || t.foot.z < Low || t.foot.z > High) continue;
            if (t.kind is TestTreeKind.Log or TestTreeKind.Mat) continue;
            float r = t.kind == TestTreeKind.Shrub ? 0.4f : Mathf.Clamp(t.crown, 0.6f, 3.5f);
            Disc(new Vector2(t.foot.x, t.foot.z), r * 0.35f, new Color(0.06f, 0.16f, 0.05f), 0.8f);
        }
        for (float x = Mathf.Ceil(From / 20f) * 20f; x < To; x += 20f)
        {
            var (i, _) = Px(new Vector2(x, 0f));
            picture.Number(i + 2, 2, (int)x, 2);
        }
        for (float z = Mathf.Ceil(Low / 20f) * 20f; z < High; z += 20f)
        {
            var (_, j) = Px(new Vector2(0f, z));
            picture.Number(2, j + 2, (int)z, 2);
        }
    }

    public static float Steepest(ForestVillage.Lane l)
    {
        float most = 0f;
        for (int k = 1; k < l.line.Length; k++)
        {
            var a = l.line[k - 1];
            var b = l.line[k];
            float len = Vector2.Distance(a, b);
            for (float s = 0f; s + 2f <= len; s += 1f)
            {
                var p = Vector2.Lerp(a, b, s / len);
                var q = Vector2.Lerp(a, b, (s + 2f) / len);
                most = Mathf.Max(most, Mathf.Abs(g.Height(q.x, q.y) - g.Height(p.x, p.y)) / 2f);
            }
        }
        return most;
    }

    static void Report()
    {
        var inv = CultureInfo.InvariantCulture;
        Console.WriteLine("pads: name, floor (the earth level and a sill), ground lowest to highest, cut (scar, its side), fill (batter or wall)");
        foreach (var p in TestGroundVillages.ForestPads)
            Console.WriteLine(string.Format(inv, "  {0,-28} floor {1,5:0.00}  ground {2,5:0.00} to {3,5:0.00}  cut {4:0.00} {5} ({6})  fill {7:0.00} {8}", p.name, p.Floor, p.lowest, p.highest, p.Cut, p.Above, p.uphill, p.Fill, p.Below));
        Console.WriteLine("lanes: name, kind, width, length, steepest over 2 m");
        foreach (var l in ForestVillage.Lanes)
            Console.WriteLine(string.Format(inv, "  {0,-22} {1,-8} {2:0.0} m  {3,5:0} m  {4:0.00}", l.name, l.kind, l.width, l.Length, Steepest(l)));
        Console.WriteLine($"{ForestVillage.Buildings.Length} buildings, {ForestVillage.Plots.Length} plots, {ForestVillage.Works.Length} works, {ForestVillage.Things.Length} things, {ForestVillage.Stumps.Count} stumps");
    }

    static void Raw(string folder, List<TestTree> trees)
    {
        Directory.CreateDirectory(folder);
        int nx = (int)(DumpTo - DumpFrom) + 1, nz = (int)(DumpHigh - DumpLow) + 1;
        var hs = new float[nx * nz];
        var ws = new float[nx * nz];
        Parallel.For(0, nz, j =>
        {
            for (int i = 0; i < nx; i++)
            {
                hs[j * nx + i] = g.Height(DumpFrom + i, DumpLow + j);
                ws[j * nx + i] = g.Wooded(DumpFrom + i, DumpLow + j);
            }
        });
        Write(Path.Combine(folder, "heights.f32"), hs);
        Write(Path.Combine(folder, "wooded.f32"), ws);
        var inv = CultureInfo.InvariantCulture;
        var s = new StringBuilder();
        s.Append(string.Format(inv, "{{\"window\":[{0},{1},{2},{3},1],\"water\":{4},", DumpFrom, DumpLow, nx, nz, ForestGround.WaterLevel));
        s.Append("\"buildings\":[");
        for (int k = 0; k < ForestVillage.Buildings.Length; k++)
        {
            var b = ForestVillage.Buildings[k];
            var pad = ForestVillage.PadOf(TestGroundVillages.ForestPads, b.name);
            s.Append(string.Format(inv, "{0}{{\"name\":\"{1}\",\"use\":\"{2}\",\"x\":{3},\"z\":{4},\"facing\":{5},\"wide\":{6},\"deep\":{7},\"floor\":{8},\"eaves\":{9},\"ridge\":{10},\"roof\":\"{11}\",\"cover\":\"{12}\",\"walls\":\"{13}\",\"cut\":{14},\"fill\":{15}}}",
                k > 0 ? "," : "", b.name, b.use, b.print.at.x, b.print.at.y, b.print.facing, b.print.wide, b.print.deep, pad.Floor, b.eaves, b.Ridge, b.roof, b.cover, b.walls, pad.Cut, pad.Fill));
        }
        s.Append("],\"works\":[");
        for (int k = 0; k < ForestVillage.Works.Length; k++)
        {
            var wk = ForestVillage.Works[k];
            var pad = ForestVillage.PadOf(TestGroundVillages.ForestPads, wk.name);
            float floor = pad != null ? pad.level : g.Height(wk.print.at.x, wk.print.at.y);
            s.Append(string.Format(inv, "{0}{{\"name\":\"{1}\",\"kind\":\"{2}\",\"x\":{3},\"z\":{4},\"facing\":{5},\"wide\":{6},\"deep\":{7},\"high\":{8},\"floor\":{9}}}",
                k > 0 ? "," : "", wk.name, wk.kind, wk.print.at.x, wk.print.at.y, wk.print.facing, wk.print.wide, wk.print.deep, wk.high, floor));
        }
        s.Append("],\"plots\":[");
        for (int k = 0; k < ForestVillage.Plots.Length; k++)
        {
            var p = ForestVillage.Plots[k];
            s.Append(k > 0 ? "," : "").Append("{\"edge\":[");
            for (int e = 0; e < p.edge.Length; e++) s.Append(string.Format(inv, "{0}[{1},{2}]", e > 0 ? "," : "", p.edge[e].x, p.edge[e].y));
            s.Append("],\"bounds\":[");
            for (int e = 0; e < p.bounds.Length; e++) s.Append(e > 0 ? "," : "").Append('"').Append(p.bounds[e]).Append('"');
            s.Append("]}");
        }
        s.Append("],\"lanes\":[");
        for (int k = 0; k < ForestVillage.Lanes.Length; k++)
        {
            var l = ForestVillage.Lanes[k];
            s.Append(string.Format(inv, "{0}{{\"kind\":\"{1}\",\"width\":{2},\"line\":[", k > 0 ? "," : "", l.kind, l.width));
            for (int e = 0; e < l.line.Length; e++) s.Append(string.Format(inv, "{0}[{1},{2}]", e > 0 ? "," : "", l.line[e].x, l.line[e].y));
            s.Append("]}");
        }
        s.Append("],\"yards\":[");
        for (int k = 0; k < ForestVillage.Yards.Length; k++)
        {
            var y = ForestVillage.Yards[k];
            s.Append(string.Format(inv, "{0}{{\"surface\":\"{1}\",\"edge\":[", k > 0 ? "," : "", y.surface));
            for (int e = 0; e < y.edge.Length; e++) s.Append(string.Format(inv, "{0}[{1},{2}]", e > 0 ? "," : "", y.edge[e].x, y.edge[e].y));
            s.Append("]}");
        }
        s.Append("],\"field\":[");
        for (int e = 0; e < ForestVillage.FieldEdge.Length; e++) s.Append(string.Format(inv, "{0}[{1},{2}]", e > 0 ? "," : "", ForestVillage.FieldEdge[e].x, ForestVillage.FieldEdge[e].y));
        s.Append("],\"things\":[");
        for (int k = 0; k < ForestVillage.Things.Length; k++)
        {
            var t = ForestVillage.Things[k];
            s.Append(string.Format(inv, "{0}{{\"kind\":\"{1}\",\"x\":{2},\"z\":{3},\"facing\":{4}}}", k > 0 ? "," : "", t.kind, t.at.x, t.at.y, t.facing));
        }
        s.Append("],\"stumps\":[");
        for (int k = 0; k < ForestVillage.Stumps.Count; k++)
        {
            var t = ForestVillage.Stumps[k];
            s.Append(string.Format(inv, "{0}[{1},{2},{3},{4}]", k > 0 ? "," : "", t.at.x, t.at.y, t.girth, t.high));
        }
        s.Append("],\"trees\":[");
        for (int k = 0; k < trees.Count; k++)
        {
            var t = trees[k];
            s.Append(string.Format(inv, "{0}[{1:0.00},{2:0.00},{3:0.00},{4:0.00},{5:0.00},\"{6}\",{7:0.00}]", k > 0 ? "," : "", t.foot.x, t.foot.y, t.foot.z, t.height, t.crown, t.kind, t.clear));
        }
        s.Append("]}");
        File.WriteAllText(Path.Combine(folder, "plan.json"), s.ToString());
    }

    static void Write(string path, float[] values)
    {
        var bytes = new byte[values.Length * 4];
        Buffer.BlockCopy(values, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(path, bytes);
    }
}
