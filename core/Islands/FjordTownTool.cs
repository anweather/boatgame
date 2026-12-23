// The fjord town's plan drawn without the Editor (C152): its plan sheet from above on the fjord ground's hillshade, every building tinted by its use, plots by their kind, ways, walls and fences and the openings through them, with the fjord village drawn grey beside it; its section from the fjord over the wharf, the holm and the shore cottages up the terrace steps and the cotters' scree, the ground as it lies and as worked; and the plan's counts printed; fjord-town <plan png> [section png].
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[PlaceTool("fjord-town")]
public static class FjordTownTool
{
    public const float FromX = 255f, FromZ = 295f, ToX = 565f, ToZ = 895f, Step = 0.5f, Cut = 0.2f, Low = -16f, High = 72f;

    public static readonly Vector2[] SectionLine = { new(446f, 440f), new(392f, 596f), new(330f, 641f), new(222f, 641f) };

    public static int Run(string[] args)
    {
        string into = args.Length > 1 ? args[1] : "fjord-town.png";
        var plan = FjordTownDrawn.Plan;
        Print(plan);
        Draw(plan, into);
        if (args.Length > 2) Section(plan, args[2]);
        return 0;
    }

    static void Print(FjordTownPlan plan)
    {
        float x0 = plan.buildings.Min(b => b.pad.centre.x), x1 = plan.buildings.Max(b => b.pad.centre.x), z0 = plan.buildings.Where(b => b.quarter != FjordTownQuarter.Mill).Min(b => b.pad.centre.y), z1 = plan.buildings.Max(b => b.pad.centre.y);
        Console.WriteLine($"{plan.buildings.Count} buildings, {plan.Households} households, {plan.People} people; {plan.ways.Count} ways, {plan.plots.Count} plots, {plan.walls.Count} free walls, {plan.openings.Count} openings, {plan.works.Count} works, {plan.earth.Count} earthworks");
        Console.WriteLine($"the town spans x {x0:0}..{x1:0}, z {z0:0}..{z1:0} (the mill apart on the fan)");
        foreach (var q in Enum.GetValues(typeof(FjordTownQuarter)).Cast<FjordTownQuarter>())
        {
            var here = plan.buildings.Where(b => b.quarter == q).ToList();
            Console.WriteLine($"  {q,-8} {here.Count,3} buildings, {here.Sum(b => b.households),3} households, {here.Sum(b => b.people),4} people");
        }
        foreach (var g in plan.buildings.GroupBy(b => b.use).OrderBy(g => g.Key)) Console.WriteLine($"  {g.Key,-14} {g.Count(),3}");
        foreach (var b in plan.buildings)
            Console.WriteLine($"{b.name,-34} {b.use,-13} {b.quarter,-7} at {b.pad.centre.x:0.0},{b.pad.centre.y:0.0} {b.pad.size.x:0.0}x{b.pad.size.y:0.0} turn {b.pad.turn:0} floor {b.pad.floor:0.00} cut {b.pad.cut:0.00} fill {b.pad.fill:0.00} {b.floors}fl eaves {b.eaves:0.0} {b.roof} {b.paint} {b.households}hh {b.people}p {b.trade}");
        foreach (var w in plan.ways)
        {
            float g = FjordTown.Steepest(plan.ground, w, out var at);
            Console.WriteLine($"{w.name,-40} {w.kind,-8} {w.width:0.0} m, {w.Length:0} m, steepest 1 in {1f / Mathf.Max(g, 1e-4f):0.0} at {at.x:0},{at.y:0}, lowest {w.line.Min(p => FjordGround.Height(p.x, p.y)):0.00}");
        }
        foreach (var w in plan.walls) Console.WriteLine($"{w.name,-28} {w.kind} {w.high:0.0} m high");
        foreach (var o in plan.openings) Console.WriteLine($"  {o.kind,-6} in {o.of} for {o.by} at {o.at.x:0.0},{o.at.y:0.0}");
        foreach (var e in plan.earth) Console.WriteLine($"{e.name,-34} {e.kind,-8} floor {e.floor:0.00} cut {e.cut:0.00} fill {e.fill:0.00}");
        foreach (var (way, bound, at) in FjordTown.Breaches(plan)) Console.WriteLine($"  BREACH: {way} crosses {bound} at {at.x:0.0},{at.y:0.0}");
    }

    public static Color UseColour(FjordTownUse use) => use switch
    {
        FjordTownUse.WharfStore => new Color(0.95f, 0.45f, 0.1f),
        FjordTownUse.WharfHouse or FjordTownUse.FireHouse => new Color(0.85f, 0.65f, 0.25f),
        FjordTownUse.TownHouse => new Color(0.85f, 0.25f, 0.25f),
        FjordTownUse.MerchantHouse or FjordTownUse.Inn or FjordTownUse.CustomsHouse or FjordTownUse.Bakery => new Color(1f, 0.9f, 0.2f),
        FjordTownUse.Church or FjordTownUse.Rectory or FjordTownUse.School => new Color(1f, 1f, 1f),
        FjordTownUse.Loft or FjordTownUse.Barn or FjordTownUse.Byre or FjordTownUse.Woodshed => new Color(0.6f, 0.45f, 0.75f),
        FjordTownUse.Boathouse => new Color(0.3f, 0.5f, 0.95f),
        FjordTownUse.Cottage => new Color(0.9f, 0.45f, 0.55f),
        FjordTownUse.FarmHouse => new Color(0.95f, 0.6f, 0.6f),
        FjordTownUse.Smithy or FjordTownUse.Smokehouse or FjordTownUse.TarHouse => new Color(0.3f, 0.2f, 0.15f),
        _ => new Color(0.2f, 0.85f, 0.85f),
    };

    static Color PlotColour(FjordTownPlotKind kind) => kind switch
    {
        FjordTownPlotKind.Field => new Color(0.6f, 0.8f, 0.35f),
        FjordTownPlotKind.Terrace => new Color(0.5f, 0.42f, 0.25f),
        FjordTownPlotKind.Churchyard => new Color(0.4f, 0.6f, 0.35f),
        FjordTownPlotKind.Square => new Color(0.75f, 0.72f, 0.66f),
        FjordTownPlotKind.Garden => new Color(0.45f, 0.6f, 0.3f),
        _ => new Color(0.7f, 0.6f, 0.45f),
    };

    static Color BoundColour(FjordTownBoundKind b) => b switch
    {
        FjordTownBoundKind.DryStoneWall => new Color(0.85f, 0.85f, 0.82f),
        FjordTownBoundKind.RetainingWall => new Color(1f, 1f, 1f),
        FjordTownBoundKind.PicketFence => new Color(1f, 0.97f, 0.85f),
        FjordTownBoundKind.RoundpoleFence => new Color(0.55f, 0.38f, 0.2f),
        _ => new Color(0f, 0f, 0f),
    };

    static Color OpeningColour(FjordTownOpeningKind k) => k switch
    {
        FjordTownOpeningKind.Gate => new Color(0.1f, 0.9f, 0.2f),
        FjordTownOpeningKind.Stile => new Color(0.1f, 0.7f, 1f),
        FjordTownOpeningKind.Steps => new Color(1f, 0.2f, 0.9f),
        _ => new Color(1f, 1f, 0f),
    };

    static Color WayColour(FjordTownWayKind k) => k switch
    {
        FjordTownWayKind.Quay => new Color(0.4f, 0.28f, 0.16f),
        FjordTownWayKind.Street => new Color(0.62f, 0.6f, 0.56f),
        FjordTownWayKind.Bridge => new Color(0.35f, 0.22f, 0.12f),
        FjordTownWayKind.Steps => new Color(0.9f, 0.88f, 0.82f),
        FjordTownWayKind.Track => new Color(0.7f, 0.75f, 0.5f),
        FjordTownWayKind.Passage => new Color(0.3f, 0.2f, 0.12f),
        _ => new Color(0.75f, 0.62f, 0.45f),
    };

    internal sealed class Sheet
    {
        public readonly Picture pic;
        public readonly float fromX, fromZ, step;
        public readonly int w, h;

        public Sheet(float fromX, float fromZ, float toX, float toZ, float step)
        {
            this.fromX = fromX;
            this.fromZ = fromZ;
            this.step = step;
            w = Mathf.RoundToInt((toX - fromX) / step);
            h = Mathf.RoundToInt((toZ - fromZ) / step);
            pic = new Picture(w, h);
        }

        public void Blend(Vector2 p, Color c, float a)
        {
            int i = Mathf.FloorToInt((p.x - fromX) / step), j = h - 1 - Mathf.FloorToInt((p.y - fromZ) / step);
            if (i < 0 || j < 0 || i >= w || j >= h) return;
            int k = (j * w + i) * 3;
            pic.Set(i, j, Mathf.Lerp(pic.rgb[k] / 255f, c.r, a), Mathf.Lerp(pic.rgb[k + 1] / 255f, c.g, a), Mathf.Lerp(pic.rgb[k + 2] / 255f, c.b, a));
        }

        public void Fill(Vector2[] poly, Color c, float a)
        {
            float x0 = poly.Min(p => p.x), x1 = poly.Max(p => p.x), z0 = poly.Min(p => p.y), z1 = poly.Max(p => p.y);
            for (float z = z0; z <= z1; z += step * 0.5f)
                for (float x = x0; x <= x1; x += step * 0.5f)
                    if (FjordVillage.Inside(poly, new Vector2(x, z))) Blend(new Vector2(x, z), c, a);
        }

        public void Line(Vector2 a, Vector2 b, float width, Color c, float alpha)
        {
            float len = Vector2.Distance(a, b);
            var d = len > 0f ? (b - a) / len : Vector2.right;
            var n = new Vector2(-d.y, d.x);
            for (float s = 0f; s <= len; s += step * 0.4f)
                for (float t = -width * 0.5f; t <= width * 0.5f; t += step * 0.4f) Blend(a + d * s + n * t, c, alpha);
        }

        public void Dot(Vector2 p, float r, Color c)
        {
            for (float z = -r; z <= r; z += step * 0.4f)
                for (float x = -r; x <= r; x += step * 0.4f)
                    if (x * x + z * z <= r * r) Blend(p + new Vector2(x, z), c, 1f);
        }
    }

    static void Draw(FjordTownPlan plan, string into)
    {
        var sheet = new Sheet(FromX, FromZ, ToX, ToZ, Step);
        var light = new Vector3(-0.6f, 0.7f, 0.4f).normalized;
        for (int j = 0; j < sheet.h; j++)
            for (int i = 0; i < sheet.w; i++)
            {
                float x = FromX + (i + 0.5f) * Step, z = FromZ + (j + 0.5f) * Step;
                float y = FjordGround.Height(x, z);
                float dx = FjordGround.Height(x + 0.5f, z) - FjordGround.Height(x - 0.5f, z), dz = FjordGround.Height(x, z + 0.5f) - FjordGround.Height(x, z - 0.5f);
                var n = new Vector3(-dx, 1f, -dz).normalized;
                float lit = Mathf.Max(0f, Vector3.Dot(n, light)) * 0.7f + 0.3f;
                var c = FjordGroundTool.Tint(FjordGround.Cover(x, z));
                if (y < FjordGround.Water) c = Color.Lerp(new Color(0.35f, 0.5f, 0.55f), new Color(0.1f, 0.2f, 0.3f), Mathf.Clamp01(-y / 8f));
                bool five = Mathf.Floor(y / 5f) != Mathf.Floor(FjordGround.Height(x + Step, z) / 5f) || Mathf.Floor(y / 5f) != Mathf.Floor(FjordGround.Height(x, z + Step) / 5f);
                float k = five && y > 0f ? 0.6f : 1f;
                sheet.pic.Set(i, sheet.h - 1 - j, c.r * lit * k * 0.85f, c.g * lit * k * 0.85f, c.b * lit * k * 0.85f);
            }
        var village = TestGroundVillages.Fjord;
        foreach (var l in village.lanes)
            for (int i = 1; i < l.line.Length; i++) sheet.Line(l.line[i - 1], l.line[i], l.width, new Color(0.6f, 0.6f, 0.6f), 0.5f);
        foreach (var b in village.buildings) sheet.Fill(b.pad.Corners, new Color(0.55f, 0.55f, 0.55f), 0.85f);
        foreach (var p in village.plots)
            for (int i = 0; i < p.edge.Length; i++)
                if (p.bounds[i] != FjordBound.None) sheet.Line(p.edge[i], p.edge[(i + 1) % p.edge.Length], 0.5f, new Color(0.7f, 0.7f, 0.7f), 0.7f);
        foreach (var p in plan.plots) sheet.Fill(p.edge, PlotColour(p.kind), p.kind == FjordTownPlotKind.Square ? 0.7f : 0.35f);
        foreach (var e in plan.earth.Where(e => e.kind == FjordTownEarthKind.Quay)) sheet.Fill(e.edge, new Color(0.4f, 0.28f, 0.16f), 0.9f);
        foreach (var w in plan.works)
        {
            var c = w.kind switch
            {
                FjordTownWorkKind.FishRack => new Color(0.95f, 0.95f, 0.95f),
                FjordTownWorkKind.HayRack => new Color(0.9f, 0.85f, 0.3f),
                FjordTownWorkKind.Crane => new Color(0.1f, 0.1f, 0.1f),
                FjordTownWorkKind.MillRace => new Color(0.2f, 0.5f, 1f),
                FjordTownWorkKind.Landing or FjordTownWorkKind.Slipway => new Color(0.45f, 0.3f, 0.18f),
                _ => new Color(0.3f, 0.3f, 0.3f),
            };
            sheet.Line(w.from, w.to, Mathf.Max(w.width, 0.8f), c, 1f);
        }
        foreach (var w in plan.ways.Where(w => w.kind != FjordTownWayKind.Quay))
            for (int i = 1; i < w.line.Length; i++) sheet.Line(w.line[i - 1], w.line[i], w.width, WayColour(w.kind), 0.9f);
        foreach (var e in plan.earth.Where(e => e.kind is FjordTownEarthKind.Cut or FjordTownEarthKind.Fill))
        {
            var big = new FjordPad(Centre(e.edge), Size(e.edge) + new Vector2(1.4f, 1.4f), Turn(e.edge), 0f, 0f, 0f, 0f, 0f, Vector2.zero);
            var cs = big.Corners;
            for (int i = 0; i < 4; i++) sheet.Line(cs[i], cs[(i + 1) % 4], 0.35f, new Color(1f, 0.2f, 0.6f), 1f);
        }
        foreach (var b in plan.buildings)
        {
            sheet.Fill(b.pad.Corners, UseColour(b.use), 1f);
            var ridge = b.pad.Along * (b.pad.size.x * 0.5f);
            sheet.Line(b.pad.centre - ridge, b.pad.centre + ridge, 0.3f, new Color(0.1f, 0.1f, 0.1f), 0.8f);
            sheet.Dot(b.door, 0.5f, new Color(1f, 1f, 1f));
        }
        foreach (var b in plan.Bounds) sheet.Line(b.a, b.b, b.kind == FjordTownBoundKind.RetainingWall ? 0.7f : 0.45f, BoundColour(b.kind), 1f);
        foreach (var o in plan.openings) sheet.Dot(o.at, Mathf.Max(0.6f, o.width * 0.5f), OpeningColour(o.kind));
        for (int i = 1; i < SectionLine.Length; i++) sheet.Line(SectionLine[i - 1], SectionLine[i], 0.4f, new Color(1f, 0f, 0f), 0.6f);
        sheet.pic.Save(into);
        Console.WriteLine($"{into}: {sheet.w} x {sheet.h}, {Step} m a pixel, x {FromX}..{ToX}, z {FromZ}..{ToZ}");
    }

    static Vector2 Centre(Vector2[] c) => (c[0] + c[1] + c[2] + c[3]) * 0.25f;

    static Vector2 Size(Vector2[] c) => new(Vector2.Distance(c[0], c[1]), Vector2.Distance(c[1], c[2]));

    static float Turn(Vector2[] c) => Mathf.Atan2(c[1].y - c[0].y, c[1].x - c[0].x) * Mathf.Rad2Deg;

    public static float Along(Vector2[] line, Vector2 p, out float off)
    {
        float best = float.MaxValue, at = 0f, run = 0f;
        off = float.MaxValue;
        for (int i = 1; i < line.Length; i++)
        {
            var a = line[i - 1];
            var d = line[i] - a;
            float l = d.magnitude;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(1e-6f, l * l));
            float k = Vector2.Distance(p, a + d * t);
            if (k < best)
            {
                best = k;
                at = run + t * l;
            }
            run += l;
        }
        off = best;
        return at;
    }

    static Vector2 At(Vector2[] line, float s)
    {
        for (int i = 1; i < line.Length; i++)
        {
            float l = Vector2.Distance(line[i - 1], line[i]);
            if (s <= l || i == line.Length - 1) return Vector2.Lerp(line[i - 1], line[i], Mathf.Clamp01(s / l));
            s -= l;
        }
        return line[line.Length - 1];
    }

    static void Section(FjordTownPlan plan, string into)
    {
        float length = 0f;
        for (int i = 1; i < SectionLine.Length; i++) length += Vector2.Distance(SectionLine[i - 1], SectionLine[i]);
        int w = Mathf.CeilToInt(length / Cut), h = Mathf.CeilToInt((High - Low) / Cut);
        var pic = new Picture(w, h);
        int Row(float y) => h - 1 - Mathf.Clamp(Mathf.FloorToInt((y - Low) / Cut), 0, h - 1);
        void Paint(int i, float y0, float y1, Color c)
        {
            if (i < 0 || i >= w) return;
            for (int j = Row(Mathf.Max(y0, y1)); j <= Row(Mathf.Min(y0, y1)); j++) pic.Set(i, j, c.r, c.g, c.b);
        }
        var terraces = plan.plots.Where(p => p.kind == FjordTownPlotKind.Terrace).ToList();
        var pads = plan.buildings.Select(b => b.pad).ToList();
        for (int i = 0; i < w; i++)
        {
            Paint(i, Low, High, new Color(0.86f, 0.9f, 0.95f));
            var p = At(SectionLine, (i + 0.5f) * Cut);
            float ground = FjordGround.Height(p.x, p.y);
            float worked = ground;
            foreach (var t in terraces)
                if (t.Holds(p)) worked = t.floor;
            foreach (var pad in pads)
                if (pad.Holds(p)) worked = pad.floor - FjordVillage.FootingHigh;
            if (ground < FjordGround.Water) Paint(i, ground, FjordGround.Water, new Color(0.3f, 0.45f, 0.6f));
            Paint(i, Low, Mathf.Min(ground, worked), new Color(0.45f, 0.38f, 0.3f));
            if (worked > ground) Paint(i, ground, worked, new Color(0.65f, 0.55f, 0.4f));
            if (worked < ground) Paint(i, worked, ground, new Color(0.92f, 0.8f, 0.75f));
            Paint(i, ground - 0.1f, ground + 0.1f, new Color(0.15f, 0.12f, 0.1f));
        }
        foreach (var b in plan.buildings)
        {
            float mid = Along(SectionLine, b.pad.centre, out float off);
            if (off > 8f) continue;
            var c = b.pad.Corners;
            float a0 = c.Min(q => Along(SectionLine, q, out _)), a1 = c.Max(q => Along(SectionLine, q, out _));
            var colour = UseColour(b.use);
            for (int i = Mathf.FloorToInt(a0 / Cut); i <= Mathf.CeilToInt(a1 / Cut); i++)
            {
                float s = i * Cut;
                float t = Mathf.Abs(s - mid) / Mathf.Max(0.5f, (a1 - a0) * 0.5f);
                float top = b.pad.floor + b.eaves + (b.Ridge - b.eaves) * Mathf.Clamp01(1f - t);
                Paint(i, b.pad.floor, b.pad.floor + b.eaves, colour);
                Paint(i, b.pad.floor + b.eaves, top, new Color(0.25f, 0.25f, 0.28f));
            }
        }
        foreach (var wall in plan.walls)
            foreach (var at in Crossings(SectionLine, wall.line))
            {
                int i = Mathf.RoundToInt(Along(SectionLine, at, out _) / Cut);
                for (int k = -2; k <= 2; k++) Paint(i + k, wall.top - wall.high, wall.top, new Color(0.95f, 0.95f, 0.95f));
            }
        for (float y = 0f; y <= High; y += 10f)
            for (int i = 0; i < w; i += 2) pic.Set(i, Row(y), 0.5f, 0.5f, 0.55f);
        pic.Save(into);
        Console.WriteLine($"{into}: {w} x {h}, {Cut} m a pixel, {length:0} m along, heights {Low}..{High} m");
    }

    static IEnumerable<Vector2> Crossings(Vector2[] a, Vector2[] b)
    {
        for (int i = 1; i < b.Length; i++)
            foreach (var at in FjordTown.Crossings(a, b[i - 1], b[i])) yield return at;
    }
}
