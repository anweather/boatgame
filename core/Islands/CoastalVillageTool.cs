// The coastal hamlet's plan (C145) seen from above without the Editor: the ground's hillshade under its ways, plots and their bounds, pads with their scars, banks and retaining walls, buildings coloured by use with their ridges, works and clutter, the whole at half a metre a pixel into <png> and the hamlet's middle at a quarter metre into <png>-near.png; prints every pad's earthwork and every way's steepest grade; with --json <file> it writes the plan for the eye-height block render; village-coastal <png> [--json <file>].
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class CoastalVillageTool
{
    public static readonly (float fromX, float toX, float fromZ, float toZ, float step) Whole = (180f, 420f, 95f, 405f, 0.5f), Near = (196f, 336f, 130f, 300f, 0.25f);

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "village-coastal.png";
        string json = null;
        for (int a = 2; a < args.Length - 1; a++)
            if (args[a] == "--json") json = args[a + 1];
        var plan = TestGroundVillages.Coastal;
        Say(plan);
        Draw(plan, into, Whole);
        Draw(plan, Path.ChangeExtension(into, null) + "-near.png", Near);
        if (json != null) File.WriteAllText(json, Json(plan));
        return 0;
    }

    static void Say(CoastalVillagePlan plan)
    {
        var c = CultureInfo.InvariantCulture;
        Console.WriteLine($"{plan.buildings.Count} buildings, {plan.ways.Count} ways, {plan.plots.Count} plots, {plan.works.Count} works, {plan.clutter.Count} clutter points");
        foreach (var w in plan.ways)
            Console.WriteLine(string.Format(c, "way {0,-16} {1,-6} {2,6:0.0} m, {3:0.0} wide, {4:0.0} to {5:0.0} m up, steepest {6:0.00} (most {7:0.00})", w.name, w.kind, w.length, w.half * 2f, w.heights[0], w.heights[^1], w.steepest, CoastalVillage.Steepest(w.kind)));
        foreach (var b in plan.buildings)
        {
            var p = b.pad;
            string edges = string.Join(", ", p.edges.Select(e => string.Format(c, "{0} {1:0.0} m over {2:0.0} m", e.kind, e.height, Vector2.Distance(e.from, e.to))));
            Console.WriteLine(string.Format(c, "{0,-16} {1,-10} at {2:0.0},{3:0.0} {4:0.0}x{5:0.0} floor {6:0.00}, ground {7:0.00} to {8:0.00}, cut {9:0.00}, fill {10:0.00}; {11}", b.name, b.use, b.at.x, b.at.y, b.width, b.depth, b.Floor, p.lowest, p.highest, p.cut, p.fill, edges));
        }
        foreach (var w in plan.works.Where(w => w.kind == CoastalWorkKind.Boat))
            Console.WriteLine($"{w.name,-16} on {string.Join(", ", w.points.Select(p => CoastalGround.Surface(p.x, p.y)))}");
        foreach (var p in plan.plots.Where(p => p.pad != null))
            Console.WriteLine(string.Format(c, "{0,-24} terrace {1:0.00}, cut {2:0.00}, fill {3:0.00}; {4}", p.name, p.pad.level, p.pad.cut, p.pad.fill, string.Join(", ", p.pad.edges.Select(e => string.Format(c, "{0} {1:0.0}", e.kind, e.height)))));
    }

    static Color UseColour(CoastalUse use) => use switch
    {
        CoastalUse.Cottage => new Color(0.95f, 0.9f, 0.75f),
        CoastalUse.Alehouse => new Color(0.95f, 0.6f, 0.2f),
        CoastalUse.NetLoft => new Color(0.55f, 0.75f, 0.95f),
        CoastalUse.FishCellar => new Color(0.3f, 0.55f, 0.95f),
        CoastalUse.BoatHouse => new Color(0.4f, 0.8f, 0.8f),
        CoastalUse.House => new Color(0.95f, 0.3f, 0.55f),
        CoastalUse.Stable => new Color(0.75f, 0.45f, 0.6f),
        _ => new Color(0.7f, 0.7f, 0.7f),
    };

    static Color BoundColour(CoastalBound b) => b switch
    {
        CoastalBound.DryStoneWall => new Color(0.82f, 0.82f, 0.78f),
        CoastalBound.MortaredWall => new Color(1f, 1f, 1f),
        CoastalBound.HedgeBank => new Color(0.15f, 0.45f, 0.12f),
        CoastalBound.Wattle => new Color(0.55f, 0.38f, 0.2f),
        CoastalBound.Rails => new Color(0.6f, 0.5f, 0.35f),
        CoastalBound.Gate => new Color(0.95f, 0.85f, 0.2f),
        _ => new Color(0f, 0f, 0f, 0f),
    };

    static Color GroundColour(CoastalSurface s) => s switch
    {
        CoastalSurface.Grass => new Color(0.42f, 0.5f, 0.27f),
        CoastalSurface.DuneGrass => new Color(0.6f, 0.6f, 0.38f),
        CoastalSurface.Earth => new Color(0.5f, 0.42f, 0.3f),
        CoastalSurface.Rock => new Color(0.42f, 0.4f, 0.38f),
        CoastalSurface.Scree => new Color(0.55f, 0.53f, 0.5f),
        CoastalSurface.Sand => new Color(0.82f, 0.76f, 0.58f),
        CoastalSurface.Shingle => new Color(0.6f, 0.58f, 0.55f),
        CoastalSurface.Mud => new Color(0.4f, 0.35f, 0.28f),
        _ => new Color(0.2f, 0.35f, 0.45f),
    };

    sealed class Sheet
    {
        public readonly Picture picture;
        public readonly int w, h;
        public readonly float FromX, FromZ, Step;

        public Sheet((float fromX, float toX, float fromZ, float toZ, float step) frame)
        {
            FromX = frame.fromX;
            FromZ = frame.fromZ;
            Step = frame.step;
            w = (int)((frame.toX - FromX) / Step);
            h = (int)((frame.toZ - FromZ) / Step);
            picture = new Picture(w, h);
        }

        public (int, int) Px(Vector2 p) => ((int)((p.x - FromX) / Step), h - 1 - (int)((p.y - FromZ) / Step));

        public void Line(Vector2 a, Vector2 b, float wide, Color c, float alpha = 1f)
        {
            float len = Vector2.Distance(a, b);
            int n = Mathf.Max(1, Mathf.CeilToInt(len / (Step * 0.5f)));
            float r = Mathf.Max(wide * 0.5f, Step * 0.5f);
            for (int k = 0; k <= n; k++)
            {
                var p = Vector2.Lerp(a, b, k / (float)n);
                for (float dz = -r; dz <= r; dz += Step * 0.5f)
                    for (float dx = -r; dx <= r; dx += Step * 0.5f)
                        if (dx * dx + dz * dz <= r * r) Blend(p + new Vector2(dx, dz), c, alpha);
            }
        }

        public void Blend(Vector2 p, Color c, float alpha)
        {
            var (x, y) = Px(p);
            if (x < 0 || y < 0 || x >= w || y >= h) return;
            int k = (y * w + x) * 3;
            float r = picture.rgb[k] / 255f, g = picture.rgb[k + 1] / 255f, b = picture.rgb[k + 2] / 255f;
            picture.Set(x, y, r + (c.r - r) * alpha, g + (c.g - g) * alpha, b + (c.b - b) * alpha);
        }

        public void Fill(Vector2[] poly, Color c, float alpha)
        {
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                {
                    var p = new Vector2(FromX + (i + 0.5f) * Step, FromZ + (h - 1 - j + 0.5f) * Step);
                    if (CoastalVillage.Inside(poly, p)) Blend(p, c, alpha);
                }
        }

        public void Ring(Vector2[] poly, float wide, Color c)
        {
            for (int i = 0; i < poly.Length; i++) Line(poly[i], poly[(i + 1) % poly.Length], wide, c);
        }
    }

    static void Draw(CoastalVillagePlan plan, string into, (float fromX, float toX, float fromZ, float toZ, float step) frame)
    {
        var s = new Sheet(frame);
        float FromX = s.FromX, FromZ = s.FromZ, Step = s.Step;
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        Parallel.For(0, s.h, j =>
        {
            for (int i = 0; i < s.w; i++)
            {
                float x = FromX + (i + 0.5f) * Step, z = FromZ + (s.h - 1 - j + 0.5f) * Step;
                var p = CoastalGround.At(x, z);
                float hx = CoastalGround.Height(x + Step, z) - p.height, hz = CoastalGround.Height(x, z + Step) - p.height;
                var n = new Vector3(-hx / Step, 1f, -hz / Step).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(n, light)) * 0.75f + 0.3f;
                var c = p.water > p.height ? GroundColour(CoastalSurface.Water) : GroundColour(CoastalGround.Surface(x, z));
                float contour = Mathf.Abs(p.height - Mathf.Round(p.height)) < 0.05f && p.water <= p.height ? 0.8f : 1f;
                s.picture.Set(i, j, c.r * lit * contour, c.g * lit * contour, c.b * lit * contour);
            }
        });
        foreach (var plot in plan.plots)
        {
            var tone = plot.use == CoastalPlotUse.Garden ? new Color(0.35f, 0.6f, 0.2f) : plot.use == CoastalPlotUse.Court ? new Color(0.55f, 0.5f, 0.45f) : new Color(0.5f, 0.7f, 0.4f);
            s.Fill(plot.corners, tone, 0.35f);
        }
        foreach (var w in plan.ways)
        {
            var c = w.kind switch
            {
                CoastalWayKind.Lane => new Color(0.72f, 0.62f, 0.45f),
                CoastalWayKind.Track => new Color(0.62f, 0.58f, 0.4f),
                CoastalWayKind.Steps => new Color(0.85f, 0.85f, 0.85f),
                CoastalWayKind.Hard => new Color(0.75f, 0.75f, 0.72f),
                _ => new Color(0.7f, 0.6f, 0.45f),
            };
            for (int i = 0; i < w.points.Length - 1; i++) s.Line(w.points[i], w.points[i + 1], w.half * 2f, c, 0.85f);
        }
        foreach (var work in plan.works)
        {
            switch (work.kind)
            {
                case CoastalWorkKind.Slipway: s.Line(work.points[0], work.points[1], work.width, new Color(0.55f, 0.55f, 0.58f)); break;
                case CoastalWorkKind.Footbridge: s.Line(work.points[0], work.points[1], work.width, new Color(0.45f, 0.3f, 0.15f)); break;
                case CoastalWorkKind.Boat: s.Line(work.points[0], work.points[1], work.width, new Color(0.3f, 0.18f, 0.1f)); s.Line(work.points[1], work.points[1] - work.facing * 0.8f, work.width * 0.5f, new Color(0.9f, 0.9f, 0.9f)); break;
                case CoastalWorkKind.NetRack: s.Line(work.points[0], work.points[1], 0.5f, new Color(0.15f, 0.2f, 0.4f)); break;
                case CoastalWorkKind.Capstan: s.Line(work.points[0], work.points[0] + new Vector2(0.01f, 0f), work.width, new Color(0.25f, 0.15f, 0.08f)); break;
                default: s.Line(work.points[0], work.points[0] + new Vector2(0.01f, 0f), work.width, new Color(0.3f, 0.5f, 0.3f)); break;
            }
        }
        foreach (var pad in plan.Pads())
        {
            s.Ring(pad.corners, 0.25f, new Color(0.25f, 0.2f, 0.15f));
            foreach (var e in pad.edges)
            {
                var c = e.kind switch { CoastalEarthKind.Scar => new Color(0.95f, 0.55f, 0.1f), CoastalEarthKind.RetainingWall => new Color(0.9f, 0.1f, 0.1f), _ => new Color(0.95f, 0.6f, 0.75f) };
                s.Line(e.from, e.to, 0.4f + 0.3f * Mathf.Min(e.height, 3f), c);
            }
        }
        foreach (var b in plan.buildings)
        {
            var c = UseColour(b.use);
            s.Fill(b.Footprint, c, 1f);
            s.Ring(b.Footprint, 0.3f, new Color(0.1f, 0.08f, 0.06f));
            var half = b.Along * (b.width * 0.5f - (b.roof == CoastalRoofForm.Hipped ? b.depth * 0.5f : 0f));
            if (b.roof == CoastalRoofForm.LeanTo) s.Line(b.at + b.Back * (b.depth * 0.5f) - b.Along * (b.width * 0.5f), b.at + b.Back * (b.depth * 0.5f) + b.Along * (b.width * 0.5f), 0.3f, new Color(0.2f, 0.1f, 0.05f));
            else s.Line(b.at - half, b.at + half, 0.3f, new Color(0.2f, 0.1f, 0.05f));
            s.Line(b.Door, b.Door + b.front * 0.8f, 0.8f, new Color(0.1f, 0.1f, 0.1f));
        }
        foreach (var plot in plan.plots)
            for (int i = 0; i < plot.corners.Length; i++)
                if (plot.bounds[i] != CoastalBound.Open) s.Line(plot.corners[i], plot.corners[(i + 1) % plot.corners.Length], plot.bounds[i] == CoastalBound.Gate ? 0.5f : 0.35f, BoundColour(plot.bounds[i]));
        foreach (var k in plan.clutter) s.Line(k.at, k.at + new Vector2(0.01f, 0f), 0.6f, new Color(0.85f, 0.15f, 0.85f));
        s.picture.Save(into);
        Console.WriteLine($"{into}: {s.w} x {s.h}, {Step} m a pixel");
    }

    static string Json(CoastalVillagePlan plan)
    {
        var c = CultureInfo.InvariantCulture;
        string V(Vector2 v) => string.Format(c, "[{0:0.###},{1:0.###}]", v.x, v.y);
        string Vs(Vector2[] vs) => "[" + string.Join(",", vs.Select(V)) + "]";
        string F(float f) => f.ToString("0.###", c);
        var sb = new StringBuilder("{\n\"buildings\":[\n");
        sb.Append(string.Join(",\n", plan.buildings.Select(b =>
            $"{{\"name\":\"{b.name}\",\"use\":\"{b.use}\",\"at\":{V(b.at)},\"front\":{V(b.front)},\"width\":{F(b.width)},\"depth\":{F(b.depth)},\"eaves\":{F(b.eaves)},\"pitch\":{F(b.pitch)},\"roof\":\"{b.roof}\",\"cover\":\"{b.cover}\",\"state\":\"{b.state}\",\"floor\":{F(b.Floor)},\"level\":{F(b.pad.level)},\"pad\":{Vs(b.pad.corners)}}}")));
        sb.Append("\n],\n\"terraces\":[\n");
        sb.Append(string.Join(",\n", plan.plots.Where(p => p.pad != null).Select(p => $"{{\"name\":\"{p.name}\",\"level\":{F(p.pad.level)},\"pad\":{Vs(p.pad.corners)}}}")));
        sb.Append("\n],\n\"ways\":[\n");
        sb.Append(string.Join(",\n", plan.ways.Select(w => $"{{\"name\":\"{w.name}\",\"kind\":\"{w.kind}\",\"surface\":\"{w.surface}\",\"half\":{F(w.half)},\"points\":{Vs(w.points)}}}")));
        sb.Append("\n],\n\"plots\":[\n");
        sb.Append(string.Join(",\n", plan.plots.Select(p => $"{{\"name\":\"{p.name}\",\"use\":\"{p.use}\",\"corners\":{Vs(p.corners)},\"bounds\":[{string.Join(",", p.bounds.Select(b => $"\"{b}\""))}],\"high\":[{string.Join(",", p.high.Select(F))}]}}")));
        sb.Append("\n],\n\"works\":[\n");
        sb.Append(string.Join(",\n", plan.works.Select(w => $"{{\"name\":\"{w.name}\",\"kind\":\"{w.kind}\",\"points\":{Vs(w.points)},\"width\":{F(w.width)}}}")));
        sb.Append("\n],\n\"clutter\":[\n");
        sb.Append(string.Join(",\n", plan.clutter.Select(k => $"{{\"kind\":\"{k.kind}\",\"at\":{V(k.at)},\"count\":{k.count}}}")));
        sb.Append("\n]\n}\n");
        return sb.ToString();
    }
}
