// The tundra herders' and sealers' village drawn over the tundra ground's hillshade without the Editor (C145): pads (cut blue, fill red), lanes, plots and what bounds them, buildings coloured by use with their ridges, yards, works and clutter, four pixels a metre, height lines every half metre; it prints each pad's floor, cut and fill, its scars and retaining walls, and each lane's steepest grade; village-tundra <png> [folder], where the folder takes the plan as plan.json and the ground round it a metre a point for the eye-height view.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class TundraVillageTool
{
    const float Scale = 4f;

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "village-tundra.png";
        string folder = args.Length > 2 ? args[2] : null;
        int w = (int)((TundraVillage.East - TundraVillage.West) * Scale), h = (int)((TundraVillage.North - TundraVillage.South) * Scale);
        var pic = new Picture(w, h);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, h, j =>
        {
            for (int i = 0; i < w; i++)
            {
                var p = Ground(i, j, h);
                float y = TundraGround.Height(p.x, p.y);
                float dx = (TundraGround.Height(p.x + 0.5f, p.y) - y) / 0.5f, dz = (TundraGround.Height(p.x, p.y + 0.5f) - y) / 0.5f;
                float lit = Mathf.Max(0f, Vector3.Dot(new Vector3(-dx, 1f, -dz).normalized, light)) * 0.8f + 0.2f;
                var c = Cover(TundraGround.Cover(p.x, p.y));
                bool line = Mathf.Abs(y / 0.5f - Mathf.Round(y / 0.5f)) < 0.05f;
                float k = line ? 0.82f : 1f;
                pic.Set(i, j, c.r * lit * k, c.g * lit * k, c.b * lit * k);
            }
        });
        foreach (var y in TundraVillage.Yards) Fill(pic, y.boundary, new Color(0.62f, 0.52f, 0.38f), 0.45f);
        foreach (var pad in TestGroundVillages.TundraPads)
        {
            Fill(pic, pad.rect.Corners, new Color(0.85f, 0.8f, 0.6f), 0.35f);
            foreach (var (a, b, _) in pad.Scars()) Line(pic, a, b, 0.3f, new Color(0.2f, 0.35f, 0.9f));
            foreach (var (a, b, _) in pad.Retaining()) Line(pic, a, b, 0.3f, new Color(0.9f, 0.2f, 0.15f));
        }
        foreach (var work in TundraVillage.Works) DrawWork(pic, work);
        foreach (var lane in TundraVillage.Lanes)
        {
            var c = lane.way switch
            {
                TundraWay.Track => new Color(0.86f, 0.74f, 0.52f),
                TundraWay.Shore => new Color(0.75f, 0.72f, 0.66f),
                TundraWay.Steps => new Color(0.75f, 0.75f, 0.8f),
                _ => new Color(0.92f, 0.88f, 0.7f),
            };
            for (int i = 1; i < lane.points.Length; i++) Line(pic, lane.points[i - 1], lane.points[i], lane.width * 0.5f, c);
        }
        foreach (var plot in TundraVillage.Plots)
            for (int i = 0; i < plot.boundary.Length; i++)
            {
                var e = plot.edges[i];
                if (e == TundraEdge.Open || e == TundraEdge.Water) continue;
                Line(pic, plot.boundary[i], plot.boundary[(i + 1) % plot.boundary.Length], 0.35f, EdgeColour(e), e == TundraEdge.Driftwood);
            }
        foreach (var b in TundraVillage.Buildings)
        {
            Fill(pic, b.footprint.Corners, UseColour(b.use), 1f);
            var c = b.footprint.Corners;
            for (int k = 0; k < 4; k++) Line(pic, c[k], c[(k + 1) % 4], 0.12f, new Color(0.1f, 0.1f, 0.1f));
            var ridge = b.footprint.Along * (b.footprint.length * 0.5f);
            if (b.roof == TundraRoof.Gable) Line(pic, b.footprint.centre - ridge, b.footprint.centre + ridge, 0.12f, new Color(0.15f, 0.12f, 0.1f));
        }
        foreach (var t in TundraVillage.Clutter) Dot(pic, t.at, 0.35f, new Color(0.95f, 0.95f, 0.2f));
        pic.Save(into);
        Console.WriteLine($"{into}: {w} x {h}, x {TundraVillage.West}..{TundraVillage.East}, z {TundraVillage.South}..{TundraVillage.North}");
        Report();
        if (folder != null) Export(folder);
        return 0;
    }

    static void Report()
    {
        var inv = CultureInfo.InvariantCulture;
        Console.WriteLine("pads: name, kind, floor, ground lowest..highest, floor sunk under the lowest ground, deepest cut, scars (the faces left by the cut, with their height), retaining walls");
        foreach (var pad in TestGroundVillages.TundraPads)
        {
            var scars = new StringBuilder();
            foreach (var (a, b, high) in pad.Scars()) scars.Append(string.Format(inv, " ({0:0},{1:0})-({2:0},{3:0}) {4:0.0} m", a.x, a.y, b.x, b.y, high));
            var walls = new StringBuilder();
            foreach (var (a, b, high) in pad.Retaining()) walls.Append(string.Format(inv, " ({0:0},{1:0})-({2:0},{3:0}) {4:0.0} m", a.x, a.y, b.x, b.y, high));
            if (pad.kind == TundraPadKind.Posts) Console.WriteLine(string.Format(inv, "  {0}, on posts, {1:0.00}, {2:0.0}..{3:0.0}, posts up to {4:0.0} m, no earthwork", pad.name, pad.Floor, pad.Lowest, pad.Highest, pad.Floor - pad.Lowest));
            else Console.WriteLine(string.Format(inv, "  {0}, {1}, {2:0.00}, {3:0.0}..{4:0.0}, sunk {5:0.00}, cut {6:0.0}; scars{7}; walls{8}", pad.name, pad.kind, pad.Floor, pad.Lowest, pad.Highest, pad.sunk, pad.Cut, scars, walls));
        }
        Console.WriteLine("lanes: name, way, length, steepest over 8 m");
        foreach (var lane in TundraVillage.Lanes)
        {
            var (grade, at) = TundraVillage.Steepest(SettlementGrounds.Tundra, lane);
            Console.WriteLine(string.Format(inv, "  {0}, {1}, {2:0} m, {3:0.00} at ({4:0},{5:0})", lane.name, lane.way, lane.Length, grade, at.x, at.y));
        }
        int poor = 0, better = 0;
        foreach (var p in TundraVillage.Plots)
        {
            if (p.standing == TundraStanding.Poor) poor++;
            if (p.standing == TundraStanding.Better) better++;
        }
        Console.WriteLine($"buildings {TundraVillage.Buildings.Length}, plots {TundraVillage.Plots.Length} ({better} better, {poor} poor), clutter {TundraVillage.Clutter.Length}");
    }

    static void Export(string folder)
    {
        Directory.CreateDirectory(folder);
        var inv = CultureInfo.InvariantCulture;
        string V(Vector2 p) => string.Format(inv, "[{0:0.00},{1:0.00}]", p.x, p.y);
        string Vs(IEnumerable<Vector2> ps) => "[" + string.Join(",", Map(ps, V)) + "]";
        var s = new StringBuilder("{\n\"pads\":[\n");
        var rows = new List<string>();
        foreach (var p in TestGroundVillages.TundraPads) rows.Add(string.Format(inv, "{{\"name\":\"{0}\",\"kind\":\"{1}\",\"floor\":{2:0.00},\"corners\":{3}}}", p.name, p.kind, p.Floor, Vs(p.rect.Corners)));
        s.Append(string.Join(",\n", rows)).Append("],\n\"buildings\":[\n");
        rows.Clear();
        foreach (var b in TundraVillage.Buildings)
        {
            var pad = TundraVillage.Pad(TestGroundVillages.TundraPads, b.pad);
            rows.Add(string.Format(inv, "{{\"name\":\"{0}\",\"use\":\"{1}\",\"floor\":{2:0.00},\"eaves\":{3:0.00},\"rise\":{4:0.00},\"roof\":\"{5}\",\"covering\":\"{6}\",\"walling\":\"{7}\",\"state\":\"{8}\",\"corners\":{9},\"along\":{10}}}",
                b.name, b.use, pad.Floor, b.eaves, b.Rise, b.roof, b.covering, b.walling, b.state, Vs(b.footprint.Corners), V(b.footprint.Along)));
        }
        s.Append(string.Join(",\n", rows)).Append("],\n\"lanes\":[\n");
        rows.Clear();
        foreach (var l in TundraVillage.Lanes) rows.Add(string.Format(inv, "{{\"name\":\"{0}\",\"way\":\"{1}\",\"width\":{2:0.00},\"points\":{3}}}", l.name, l.way, l.width, Vs(l.points)));
        s.Append(string.Join(",\n", rows)).Append("],\n\"plots\":[\n");
        rows.Clear();
        foreach (var p in TundraVillage.Plots) rows.Add(string.Format(inv, "{{\"name\":\"{0}\",\"points\":{1},\"edges\":[{2}]}}", p.name, Vs(p.boundary), string.Join(",", Map(p.edges, e => $"\"{e}\""))));
        s.Append(string.Join(",\n", rows)).Append("],\n\"works\":[\n");
        rows.Clear();
        foreach (var k in TundraVillage.Works) rows.Add(string.Format(inv, "{{\"name\":\"{0}\",\"kind\":\"{1}\",\"size\":{2:0.00},\"points\":{3}}}", k.name, k.kind, k.size, Vs(k.points)));
        s.Append(string.Join(",\n", rows)).Append("],\n\"clutter\":[\n");
        rows.Clear();
        foreach (var c in TundraVillage.Clutter) rows.Add(string.Format(inv, "{{\"kind\":\"{0}\",\"at\":{1},\"turn\":{2:0}}}", c.kind, V(c.at), c.turn));
        s.Append(string.Join(",\n", rows)).Append("]\n}\n");
        File.WriteAllText(Path.Combine(folder, "plan.json"), s.ToString());
        int gw = (int)(TundraVillage.East - TundraVillage.West) + 1, gh = (int)(TundraVillage.North - TundraVillage.South) + 1;
        var ground = new float[gw * gh];
        for (int j = 0; j < gh; j++)
            for (int i = 0; i < gw; i++) ground[j * gw + i] = TundraGround.Height(TundraVillage.West + i, TundraVillage.South + j);
        var cover = new byte[ground.Length];
        for (int j = 0; j < gh; j++)
            for (int i = 0; i < gw; i++) cover[j * gw + i] = (byte)TundraGround.Cover(TundraVillage.West + i, TundraVillage.South + j);
        File.WriteAllBytes(Path.Combine(folder, "cover.u8"), cover);
        var bytes = new byte[ground.Length * 4];
        Buffer.BlockCopy(ground, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "ground.f32"), bytes);
        File.WriteAllText(Path.Combine(folder, "ground.txt"), $"{gw} {gh} {TundraVillage.West} {TundraVillage.South}\n");
        Console.WriteLine($"{folder}: plan.json, ground.f32 ({gw} x {gh})");
    }

    static IEnumerable<string> Map<T>(IEnumerable<T> items, Func<T, string> f)
    {
        foreach (var t in items) yield return f(t);
    }

    static Vector2 Ground(float i, float j, int h) => new(TundraVillage.West + (i + 0.5f) / Scale, TundraVillage.South + (h - j - 0.5f) / Scale);

    static Vector2 Pixel(Vector2 p, int h) => new((p.x - TundraVillage.West) * Scale, h - (p.y - TundraVillage.South) * Scale);

    static void Blend(Picture pic, int i, int j, Color c, float a)
    {
        if (i < 0 || j < 0 || i >= pic.width || j >= pic.height) return;
        int k = (j * pic.width + i) * 3;
        pic.Set(i, j, Mathf.Lerp(pic.rgb[k] / 255f, c.r, a), Mathf.Lerp(pic.rgb[k + 1] / 255f, c.g, a), Mathf.Lerp(pic.rgb[k + 2] / 255f, c.b, a));
    }

    static void Fill(Picture pic, Vector2[] poly, Color c, float a)
    {
        float x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue;
        foreach (var p in poly)
        {
            x0 = Mathf.Min(x0, p.x);
            x1 = Mathf.Max(x1, p.x);
            y0 = Mathf.Min(y0, p.y);
            y1 = Mathf.Max(y1, p.y);
        }
        var lo = Pixel(new Vector2(x0, y1), pic.height);
        var hi = Pixel(new Vector2(x1, y0), pic.height);
        for (int j = (int)lo.y; j <= (int)hi.y; j++)
            for (int i = (int)lo.x; i <= (int)hi.x; i++)
                if (TundraVillage.Inside(poly, Ground(i, j, pic.height))) Blend(pic, i, j, c, a);
    }

    static void Line(Picture pic, Vector2 a, Vector2 b, float half, Color c, bool dashed = false)
    {
        var pa = Pixel(a, pic.height);
        var pb = Pixel(b, pic.height);
        float r = Mathf.Max(0.8f, half * Scale);
        int i0 = (int)(Mathf.Min(pa.x, pb.x) - r - 1), i1 = (int)(Mathf.Max(pa.x, pb.x) + r + 1);
        int j0 = (int)(Mathf.Min(pa.y, pb.y) - r - 1), j1 = (int)(Mathf.Max(pa.y, pb.y) + r + 1);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var p = new Vector2(i + 0.5f, j + 0.5f);
                if (TundraVillage.ToSegment(p, pa, pb) > r) continue;
                if (dashed && ((int)(Vector2.Distance(p, pa) / (2f * Scale)) & 1) == 1) continue;
                Blend(pic, i, j, c, 1f);
            }
    }

    static void Dot(Picture pic, Vector2 at, float r, Color c) => Line(pic, at, at, r, c);

    static void DrawWork(Picture pic, TundraWork work)
    {
        switch (work.kind)
        {
            case TundraWorkKind.Corral:
                for (int i = 0; i < work.points.Length; i++) Line(pic, work.points[i], work.points[(i + 1) % work.points.Length], 0.4f, new Color(0.55f, 0.55f, 0.58f));
                break;
            case TundraWorkKind.Midden:
            case TundraWorkKind.PeatBank:
                Fill(pic, work.points, work.kind == TundraWorkKind.Midden ? new Color(0.3f, 0.25f, 0.18f) : new Color(0.25f, 0.17f, 0.1f), 0.85f);
                break;
            case TundraWorkKind.Spring:
                Dot(pic, work.points[0], 0.8f, new Color(0.2f, 0.5f, 0.95f));
                break;
            case TundraWorkKind.PeatStack:
            case TundraWorkKind.MeatCache:
            case TundraWorkKind.Hearth:
                Dot(pic, work.points[0], Mathf.Max(0.5f, work.size * 0.5f), new Color(0.3f, 0.2f, 0.12f));
                break;
            case TundraWorkKind.Landing:
                Line(pic, work.points[0], work.points[1], work.size * 0.5f, new Color(0.7f, 0.68f, 0.62f));
                break;
            default:
                for (int i = 1; i < work.points.Length; i++) Line(pic, work.points[i - 1], work.points[i], 0.25f, new Color(0.5f, 0.3f, 0.12f));
                break;
        }
    }

    static Color Cover(TundraCover c) => c switch
    {
        TundraCover.Moss => new Color(0.42f, 0.47f, 0.25f),
        TundraCover.Lichen => new Color(0.66f, 0.64f, 0.5f),
        TundraCover.Sedge => new Color(0.5f, 0.55f, 0.3f),
        TundraCover.Shingle => new Color(0.6f, 0.58f, 0.54f),
        TundraCover.Sand => new Color(0.7f, 0.65f, 0.52f),
        TundraCover.Earth => new Color(0.45f, 0.36f, 0.27f),
        TundraCover.Mud => new Color(0.3f, 0.25f, 0.2f),
        TundraCover.Snow => new Color(0.93f, 0.95f, 0.98f),
        _ => new Color(0.2f, 0.3f, 0.4f),
    };

    static Color EdgeColour(TundraEdge e) => e switch
    {
        TundraEdge.StoneWall => new Color(0.92f, 0.92f, 0.9f),
        TundraEdge.TurfDyke => new Color(0.2f, 0.32f, 0.12f),
        _ => new Color(0.6f, 0.45f, 0.2f),
    };

    static Color UseColour(TundraUse u) => u switch
    {
        TundraUse.House => new Color(0.85f, 0.35f, 0.3f),
        TundraUse.Cottage => new Color(0.6f, 0.3f, 0.6f),
        TundraUse.Store => new Color(0.6f, 0.4f, 0.2f),
        TundraUse.FishShed => new Color(0.2f, 0.45f, 0.85f),
        TundraUse.Smokehouse => new Color(0.35f, 0.35f, 0.35f),
        _ => new Color(0.95f, 0.8f, 0.2f),
    };
}
