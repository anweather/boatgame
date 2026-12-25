// The mountain hamlet's plan drawn over the mountain ground's hillshade without the Editor (C145): pads (cut blue, fill red), lanes, plots and what bounds them, buildings coloured by use with their ridges, yards, works and clutter, four pixels a metre; it prints each pad's floor, cut and fill, its scars and retaining walls, and each lane's steepest grade; village-mountain <png> [folder], where the folder takes the plan as plan.json and the ground round it a metre a point for the eye-height view.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class MountainVillageTool
{
    const float Scale = 4f;

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "village-mountain.png";
        string folder = args.Length > 2 ? args[2] : null;
        int w = (int)((MountainVillage.East - MountainVillage.West) * Scale), h = (int)((MountainVillage.North - MountainVillage.South) * Scale);
        var pic = new Picture(w, h);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, h, j =>
        {
            for (int i = 0; i < w; i++)
            {
                var p = Ground(i, j, h);
                float y = MountainGround.Height(p.x, p.y);
                float dx = (MountainGround.Height(p.x + 0.5f, p.y) - y) / 0.5f, dz = (MountainGround.Height(p.x, p.y + 0.5f) - y) / 0.5f;
                float lit = Mathf.Max(0f, Vector3.Dot(new Vector3(-dx, 1f, -dz).normalized, light)) * 0.8f + 0.2f;
                var c = Cover(MountainGround.Cover(p.x, p.y));
                bool line = Mathf.Abs(y / 2f - Mathf.Round(y / 2f)) < 0.06f;
                float k = line ? 0.82f : 1f;
                pic.Set(i, j, c.r * lit * k, c.g * lit * k, c.b * lit * k);
            }
        });
        foreach (var y in MountainVillage.Yards) Fill(pic, y.boundary, new Color(0.62f, 0.52f, 0.38f), 0.55f);
        foreach (var pad in TestGroundVillages.MountainPads)
        {
            var tint = pad.kind == MountainPadKind.Terrace ? new Color(0.75f, 0.85f, 0.45f) : pad.kind == MountainPadKind.QuarryFloor ? new Color(0.55f, 0.55f, 0.6f) : new Color(0.85f, 0.8f, 0.6f);
            Fill(pic, pad.rect.Corners, tint, 0.35f);
            foreach (var (a, b, _) in pad.Scars()) Line(pic, a, b, 1.2f, new Color(0.2f, 0.35f, 0.9f));
            foreach (var (a, b, _) in pad.Retaining()) Line(pic, a, b, 1.2f, new Color(0.9f, 0.2f, 0.15f));
        }
        foreach (var work in MountainVillage.Works) DrawWork(pic, work);
        foreach (var lane in MountainVillage.Lanes)
        {
            var c = lane.way switch
            {
                MountainWay.Track => new Color(0.86f, 0.74f, 0.52f),
                MountainWay.MuleTrack => new Color(0.95f, 0.6f, 0.2f),
                MountainWay.Footbridge => new Color(0.5f, 0.3f, 0.15f),
                MountainWay.Steps => new Color(0.75f, 0.75f, 0.8f),
                _ => new Color(0.92f, 0.88f, 0.7f),
            };
            for (int i = 1; i < lane.points.Length; i++) Line(pic, lane.points[i - 1], lane.points[i], lane.width * 0.5f, c);
        }
        foreach (var plot in MountainVillage.Plots)
            for (int i = 0; i < plot.boundary.Length; i++)
            {
                var e = plot.edges[i];
                if (e == MountainEdge.Open || e == MountainEdge.Stream) continue;
                Line(pic, plot.boundary[i], plot.boundary[(i + 1) % plot.boundary.Length], 0.35f, EdgeColour(e), e == MountainEdge.PostAndRail || e == MountainEdge.Wattle);
            }
        foreach (var b in MountainVillage.Buildings)
        {
            Fill(pic, b.footprint.Corners, UseColour(b.use), 1f);
            var c = b.footprint.Corners;
            for (int k = 0; k < 4; k++) Line(pic, c[k], c[(k + 1) % 4], 0.2f, new Color(0.1f, 0.1f, 0.1f));
            var ridge = b.footprint.Along * (b.footprint.length * 0.5f);
            if (b.roof == MountainRoof.Gable) Line(pic, b.footprint.centre - ridge, b.footprint.centre + ridge, 0.2f, new Color(0.15f, 0.12f, 0.1f));
        }
        foreach (var t in MountainVillage.Clutter) Dot(pic, t.at, 0.6f, new Color(0.95f, 0.95f, 0.2f));
        pic.Save(into);
        Console.WriteLine($"{into}: {w} x {h}, x {MountainVillage.West}..{MountainVillage.East}, z {MountainVillage.South}..{MountainVillage.North}");
        Report();
        if (folder != null) Export(folder);
        return 0;
    }

    static void Report()
    {
        var inv = CultureInfo.InvariantCulture;
        Console.WriteLine("pads: name, kind, floor, ground lowest..highest, cut, fill, scars, retaining walls");
        foreach (var pad in TestGroundVillages.MountainPads)
        {
            var scars = new StringBuilder();
            foreach (var (a, b, high) in pad.Scars()) scars.Append(string.Format(inv, " ({0:0},{1:0})-({2:0},{3:0}) {4:0.0} m", a.x, a.y, b.x, b.y, high));
            var walls = new StringBuilder();
            foreach (var (a, b, high) in pad.Retaining()) walls.Append(string.Format(inv, " ({0:0},{1:0})-({2:0},{3:0}) {4:0.0} m", a.x, a.y, b.x, b.y, high));
            Console.WriteLine(string.Format(inv, "  {0}, {1}, {2:0.00}, {3:0.0}..{4:0.0}, cut {5:0.0}, fill {6:0.0}; scars{7}; walls{8}", pad.name, pad.kind, pad.Floor, pad.Lowest, pad.Highest, pad.Cut, pad.Fill, scars, walls));
        }
        Console.WriteLine("lanes: name, way, length, steepest over 8 m");
        foreach (var lane in MountainVillage.Lanes)
        {
            var (grade, at) = MountainVillage.Steepest(SettlementGrounds.Mountain, lane);
            Console.WriteLine(string.Format(inv, "  {0}, {1}, {2:0} m, {3:0.00} at ({4:0},{5:0})", lane.name, lane.way, lane.Length, grade, at.x, at.y));
            if (lane.way == MountainWay.MuleTrack)
                for (int i = 1; i < lane.points.Length; i++)
                {
                    Vector2 a = lane.points[i - 1], b = lane.points[i];
                    float rise = MountainVillage.Smoothed(SettlementGrounds.Mountain, b) - MountainVillage.Smoothed(SettlementGrounds.Mountain, a);
                    Console.WriteLine(string.Format(inv, "    leg {0}: {1:0} m, {2:0.0} m up, {3:0.00}", i, Vector2.Distance(a, b), rise, rise / Vector2.Distance(a, b)));
                }
        }
        int poor = 0, better = 0;
        foreach (var p in MountainVillage.Plots)
        {
            if (p.standing == MountainStanding.Poor) poor++;
            if (p.standing == MountainStanding.Better) better++;
        }
        Console.WriteLine($"buildings {MountainVillage.Buildings.Length}, plots {MountainVillage.Plots.Length} ({better} better, {poor} poor), clutter {MountainVillage.Clutter.Length}");
    }

    static void Export(string folder)
    {
        Directory.CreateDirectory(folder);
        var inv = CultureInfo.InvariantCulture;
        string V(Vector2 p) => string.Format(inv, "[{0:0.00},{1:0.00}]", p.x, p.y);
        string Vs(IEnumerable<Vector2> ps) => "[" + string.Join(",", Map(ps, V)) + "]";
        var s = new StringBuilder("{\n\"pads\":[\n");
        var rows = new List<string>();
        foreach (var p in TestGroundVillages.MountainPads) rows.Add(string.Format(inv, "{{\"name\":\"{0}\",\"kind\":\"{1}\",\"floor\":{2:0.00},\"corners\":{3}}}", p.name, p.kind, p.Floor, Vs(p.rect.Corners)));
        s.Append(string.Join(",\n", rows)).Append("],\n\"buildings\":[\n");
        rows.Clear();
        foreach (var b in MountainVillage.Buildings)
        {
            var pad = MountainVillage.Pad(TestGroundVillages.MountainPads, b.pad);
            rows.Add(string.Format(inv, "{{\"name\":\"{0}\",\"use\":\"{1}\",\"floor\":{2:0.00},\"eaves\":{3:0.00},\"rise\":{4:0.00},\"roof\":\"{5}\",\"covering\":\"{6}\",\"walling\":\"{7}\",\"state\":\"{8}\",\"corners\":{9},\"along\":{10}}}",
                b.name, b.use, pad.Floor, b.eaves, b.Rise, b.roof, b.covering, b.walling, b.state, Vs(b.footprint.Corners), V(b.footprint.Along)));
        }
        s.Append(string.Join(",\n", rows)).Append("],\n\"lanes\":[\n");
        rows.Clear();
        foreach (var l in MountainVillage.Lanes) rows.Add(string.Format(inv, "{{\"name\":\"{0}\",\"way\":\"{1}\",\"width\":{2:0.00},\"points\":{3}}}", l.name, l.way, l.width, Vs(l.points)));
        s.Append(string.Join(",\n", rows)).Append("],\n\"plots\":[\n");
        rows.Clear();
        foreach (var p in MountainVillage.Plots) rows.Add(string.Format(inv, "{{\"name\":\"{0}\",\"points\":{1},\"edges\":[{2}]}}", p.name, Vs(p.boundary), string.Join(",", Map(p.edges, e => $"\"{e}\""))));
        s.Append(string.Join(",\n", rows)).Append("],\n\"works\":[\n");
        rows.Clear();
        foreach (var k in MountainVillage.Works) rows.Add(string.Format(inv, "{{\"name\":\"{0}\",\"kind\":\"{1}\",\"size\":{2:0.00},\"points\":{3}}}", k.name, k.kind, k.size, Vs(k.points)));
        s.Append(string.Join(",\n", rows)).Append("],\n\"clutter\":[\n");
        rows.Clear();
        foreach (var c in MountainVillage.Clutter) rows.Add(string.Format(inv, "{{\"kind\":\"{0}\",\"at\":{1},\"turn\":{2:0}}}", c.kind, V(c.at), c.turn));
        s.Append(string.Join(",\n", rows)).Append("]\n}\n");
        File.WriteAllText(Path.Combine(folder, "plan.json"), s.ToString());
        int gw = (int)(MountainVillage.East - MountainVillage.West) + 1, gh = (int)(MountainVillage.North - MountainVillage.South) + 1;
        var ground = new float[gw * gh];
        for (int j = 0; j < gh; j++)
            for (int i = 0; i < gw; i++) ground[j * gw + i] = MountainGround.Height(MountainVillage.West + i, MountainVillage.South + j);
        var cover = new byte[ground.Length];
        for (int j = 0; j < gh; j++)
            for (int i = 0; i < gw; i++) cover[j * gw + i] = (byte)MountainGround.Cover(MountainVillage.West + i, MountainVillage.South + j);
        File.WriteAllBytes(Path.Combine(folder, "cover.u8"), cover);
        var bytes = new byte[ground.Length * 4];
        Buffer.BlockCopy(ground, 0, bytes, 0, bytes.Length);
        File.WriteAllBytes(Path.Combine(folder, "ground.f32"), bytes);
        File.WriteAllText(Path.Combine(folder, "ground.txt"), $"{gw} {gh} {MountainVillage.West} {MountainVillage.South}\n");
        Console.WriteLine($"{folder}: plan.json, ground.f32 ({gw} x {gh})");
    }

    static IEnumerable<string> Map<T>(IEnumerable<T> items, Func<T, string> f)
    {
        foreach (var t in items) yield return f(t);
    }

    static Vector2 Ground(float i, float j, int h) => new(MountainVillage.West + (i + 0.5f) / Scale, MountainVillage.South + (h - j - 0.5f) / Scale);

    static Vector2 Pixel(Vector2 p, int h) => new((p.x - MountainVillage.West) * Scale, h - (p.y - MountainVillage.South) * Scale);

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
                if (MountainVillage.Inside(poly, Ground(i, j, pic.height))) Blend(pic, i, j, c, a);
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
                if (MountainVillage.ToSegment(p, pa, pb) > r) continue;
                if (dashed && ((int)(Vector2.Distance(p, pa) / (2f * Scale)) & 1) == 1) continue;
                Blend(pic, i, j, c, 1f);
            }
    }

    static void Dot(Picture pic, Vector2 at, float r, Color c) => Line(pic, at, at, r, c);

    static void DrawWork(Picture pic, MountainWork work)
    {
        switch (work.kind)
        {
            case MountainWorkKind.SpoilHeap:
                Fill(pic, work.points, new Color(0.35f, 0.36f, 0.4f), 0.85f);
                break;
            case MountainWorkKind.QuarryFace:
                for (int i = 1; i < work.points.Length; i++) Line(pic, work.points[i - 1], work.points[i], 0.8f, new Color(0.25f, 0.25f, 0.3f));
                break;
            case MountainWorkKind.Wheel:
                Line(pic, work.points[0], work.points[1], 0.6f, new Color(0.35f, 0.2f, 0.1f));
                break;
            case MountainWorkKind.Spring:
                Dot(pic, work.points[0], 1f, new Color(0.2f, 0.5f, 0.95f));
                break;
            default:
                for (int i = 1; i < work.points.Length; i++) Line(pic, work.points[i - 1], work.points[i], Mathf.Max(0.3f, work.size * 0.5f), new Color(0.2f, 0.45f, 0.8f));
                break;
        }
    }

    static Color Cover(MountainCover c) => c switch
    {
        MountainCover.Grass => new Color(0.52f, 0.62f, 0.36f),
        MountainCover.Moss => new Color(0.42f, 0.54f, 0.32f),
        MountainCover.Earth => new Color(0.52f, 0.44f, 0.34f),
        MountainCover.Rock => new Color(0.58f, 0.57f, 0.55f),
        MountainCover.Scree => new Color(0.68f, 0.66f, 0.62f),
        MountainCover.Shingle => new Color(0.64f, 0.62f, 0.57f),
        MountainCover.Snow => new Color(0.95f, 0.96f, 0.98f),
        MountainCover.Mud => new Color(0.4f, 0.34f, 0.27f),
        _ => new Color(0.25f, 0.38f, 0.55f),
    };

    static Color EdgeColour(MountainEdge e) => e switch
    {
        MountainEdge.DryStoneWall => new Color(0.92f, 0.92f, 0.9f),
        MountainEdge.RetainingWall => new Color(0.9f, 0.2f, 0.15f),
        MountainEdge.Hedge => new Color(0.1f, 0.35f, 0.12f),
        MountainEdge.PostAndRail => new Color(0.45f, 0.28f, 0.12f),
        _ => new Color(0.6f, 0.45f, 0.2f),
    };

    static Color UseColour(MountainUse u) => u switch
    {
        MountainUse.House => new Color(0.85f, 0.35f, 0.3f),
        MountainUse.MillerHouse => new Color(0.95f, 0.55f, 0.75f),
        MountainUse.Cottage => new Color(0.6f, 0.3f, 0.6f),
        MountainUse.BankBarn or MountainUse.FieldBarn or MountainUse.Byre => new Color(0.6f, 0.4f, 0.2f),
        MountainUse.Mill => new Color(0.2f, 0.4f, 0.85f),
        MountainUse.Bakehouse or MountainUse.Chapel => new Color(0.95f, 0.8f, 0.2f),
        _ => new Color(0.45f, 0.45f, 0.45f),
    };
}
