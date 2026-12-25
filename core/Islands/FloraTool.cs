// The island flora's pictures (F60, `flora <folder>`): catalog.png, every kind of the plant kit side by side in its variations with a 1.7 m figure, in colour at noon; transect.png, a painted side section of the starting island (world seed 1) from beyond the reef over the beach, the strand, the salt scrub, the village's gardens, the lowland and a hollow's stream bank up the dry slope to the hilltop, its plants standing in their zones and bands, at noon and at golden hour; palette.png, each kind's colours as swatches; and palette.md, the same as hex.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class FloraTool
{
    public const int WorldSeed = 1;
    static readonly Vector3 Ink = new(0.17f, 0.14f, 0.12f), Pencil = new(0.45f, 0.42f, 0.38f), White = new(0.98f, 0.97f, 0.94f);
    static readonly Color Paper = FloraPalette.Hex("#F6F1E6"), FigureInk = FloraPalette.Hex("#2A2420");

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "flora";
        Directory.CreateDirectory(folder);
        Catalog(Path.Combine(folder, "catalog.png"));
        var plan = IslandPlan.MakeKeptHome(WorldSeed);
        var section = FloraSection.Of(plan);
        Transect(plan, section, Path.Combine(folder, "transect.png"));
        Swatches(Path.Combine(folder, "palette.png"));
        File.WriteAllText(Path.Combine(folder, "palette.md"), Words(section));
        Console.WriteLine($"flora: {FloraKinds.All.Length} kinds, {PlantKit.Every().Count()} variations; the section {section.Length:0} m, {section.plants.Count} plants, drawn into {folder}");
        return 0;
    }

    static Vector3 V(Color linear) => new(FloraPalette.Srgb(linear.r), FloraPalette.Srgb(linear.g), FloraPalette.Srgb(linear.b));

    static Color Srgb(Color s) => new(FloraPalette.Linear(s.r), FloraPalette.Linear(s.g), FloraPalette.Linear(s.b), 1f);

    static string Upper(string s) => s.ToUpperInvariant();

    static string ZoneWords(FloraZone z) => z switch
    {
        FloraZone.Deep => "open sea",
        FloraZone.ReefFlat => "reef flat",
        FloraZone.Beach => "beach",
        FloraZone.Strand => "strand",
        FloraZone.SaltScrub => "salt scrub",
        FloraZone.VillageGardens => "village gardens",
        FloraZone.Lowland => "lowland",
        FloraZone.StreamBank => "stream bank",
        FloraZone.DrySlope => "dry slope",
        FloraZone.Hilltop => "hilltop",
        _ => z.ToString(),
    };

    static string VariationWords(PlantVariation v) => v switch
    {
        PlantVariation.WindCombed => "wind-combed",
        _ => v.ToString().ToLowerInvariant(),
    };

    static Color GroundOf(FloraZone z, float coral)
    {
        var g = GroundPalette.Home;
        var sand = Srgb(g.sand);
        switch (z)
        {
            case FloraZone.Deep:
            case FloraZone.ReefFlat: return Color.Lerp(sand, FloraPalette.Hex("#C49AAA"), Mathf.Clamp01(coral));
            case FloraZone.Beach: return sand * 0.82f;
            case FloraZone.Strand: return sand;
            case FloraZone.SaltScrub: return Color.Lerp(sand, Srgb(g.grass), 0.65f);
            case FloraZone.VillageGardens: return Srgb(g.worn);
            case FloraZone.StreamBank: return Srgb(g.lush);
            case FloraZone.DrySlope: return Srgb(g.dry);
            case FloraZone.Hilltop: return Color.Lerp(Srgb(g.grass), Srgb(g.dry), 0.5f);
            default: return Srgb(g.grass);
        }
    }

    static Color ZoneKey(FloraZone z) => z switch
    {
        FloraZone.Deep => FloraPalette.Hex("#2E5C80"),
        FloraZone.ReefFlat => FloraPalette.Hex("#4FA8B8"),
        FloraZone.Beach => FloraPalette.Hex("#CDBE9C"),
        FloraZone.Strand => FloraPalette.Hex("#E8DAB4"),
        FloraZone.SaltScrub => FloraPalette.Hex("#A8C060"),
        FloraZone.VillageGardens => FloraPalette.Hex("#C8885A"),
        FloraZone.Lowland => FloraPalette.Hex("#6E9440"),
        FloraZone.StreamBank => FloraPalette.Hex("#3E7A5A"),
        FloraZone.DrySlope => FloraPalette.Hex("#C8A858"),
        FloraZone.Hilltop => FloraPalette.Hex("#8E8E74"),
        _ => Color.white,
    };

    const int PanelW = 1180, PanelH = 380, Columns = 3, Head = 90, Gap = 20;

    static void Catalog(string path)
    {
        var kinds = FloraKinds.All;
        int rows = (kinds.Length + Columns - 1) / Columns;
        int w = Columns * PanelW + (Columns + 1) * Gap, h = Head + rows * (PanelH + Gap) + Gap;
        var canvas = new FloraCanvas(w, h);
        canvas.Fill(Paper);
        var labels = new List<(int x, int y, string text, int size, Vector3 c)>();
        for (int k = 0; k < kinds.Length; k++)
        {
            int ox = Gap + (k % Columns) * (PanelW + Gap), oy = Head + (k / Columns) * (PanelH + Gap);
            Panel(canvas, kinds[k], ox, oy, labels);
        }
        var picture = canvas.ToPicture();
        ThingsKitTool.Text(picture, Gap, 16, "The island flora kit (F60): every kind in its variations", 4, Ink);
        ThingsKitTool.Text(picture, Gap, 56, $"{kinds.Length} kinds: the home island's {FloraKinds.TodayCount} of today, then the study's {FloraKinds.NewCount} new. Noon light; the dark figure is 1.7 m, each panel at its own scale (px/m under it). Colours: FloraPalette. Wind from the left.", 2, Pencil);
        foreach (var l in labels) ThingsKitTool.Text(picture, l.x, l.y, l.text, l.size, l.c);
        picture.Save(path);
    }

    static void Panel(FloraCanvas canvas, FloraKind kind, int ox, int oy, List<(int, int, string, int, Vector3)> labels)
    {
        var r = PlantKit.Of(kind);
        canvas.Rect(ox, oy, ox + PanelW, oy + PanelH, FloraPalette.Hex("#FBF8F1"));
        var vars = PlantKit.Variations(kind);
        var shapes = vars.Select(v => PlantKit.Make(kind, v)).ToArray();
        int figureW = 50, plotTop = oy + 62, ground = oy + PanelH - 40;
        float slot = (PanelW - figureW - 30) / (float)vars.Length;
        float top = Mathf.Max(0.5f, shapes.Max(FloraPainter.Top) * 1.05f);
        float reach = shapes.Max(FloraPainter.Reach) * 1.1f;
        float scale = Mathf.Min((ground - plotTop) / top, (slot - 16f) / (2f * reach));
        bool wet = r.zone == FloraZone.ReefFlat;
        var groundColour = GroundOf(r.zone, 0f);
        canvas.Rect(ox + 10, ground, ox + PanelW - 10, ground + 10, groundColour);
        canvas.clipTop = plotTop - 8;
        FloraPainter.Figure(canvas, ox + 30, ground, scale, FigureInk);
        canvas.clipTop = 0;
        for (int i = 0; i < shapes.Length; i++)
        {
            float cx = ox + figureW + 20 + slot * (i + 0.5f);
            new FloraPainter(canvas, shapes[i], cx, ground, scale, FloraLight.Noon, 1000 + (int)kind * 10 + i, 0.5f, 0.5f, 0.15f + 0.2f * i).Paint();
            labels.Add(((int)(cx - slot * 0.5f + 8), ground + 16, $"{VariationWords(vars[i])} {shapes[i].height:0.0#} m", 2, Ink));
        }
        if (wet)
        {
            float water = (kind == FloraKind.SeaGrassMeadow ? 0.6f : 1.2f) * scale;
            canvas.Rect(ox + figureW + 20, ground - water, ox + PanelW - 10, ground, FloraPalette.Hex("#4FA8B8"), 0.35f);
        }
        string today = FloraKinds.DrawnToday(kind) ? "today's" : "new";
        labels.Add((ox + 10, oy + 8, $"{FloraKinds.Words(kind)}", 3, Ink));
        labels.Add((ox + 10, oy + 36, $"{today}, {r.heightFrom:0.##}-{r.heightTo:0.##} m, {ZoneWords(r.zone)} {r.bandFrom:0.##}-{r.bandTo:0.##}{(r.onHome ? "" : ", not on home")}. {r.crown} crown, {r.trunk} trunk, {r.leaf} leaf {r.leafLong * 100f:0} cm, {r.habit}. {scale:0} px/m", 1, Pencil));
        labels.Add((ox + 10, oy + 48, Clip(r.where, 190), 1, Pencil));
    }

    static string Clip(string s, int most) => s.Length <= most ? s : s.Substring(0, most - 3) + "...";

    const float SectionScale = 14f, Below = 7f, Topsoil = 0.6f, SoilBand = 0.5f;
    const int SoilBands = 10;
    const int Margin = 40, Band = 150;

    static void Transect(IslandPlan plan, FloraSection section, string path)
    {
        float topM = 4f;
        foreach (var p in section.plants) topM = Mathf.Max(topM, p.ground + FloraPainter.Top(PlantKit.Make(p.kind, p.variation)));
        topM += 2f;
        int stripH = Mathf.CeilToInt((topM + Below) * SectionScale);
        int w = Margin * 2 + Mathf.CeilToInt(section.Length * SectionScale);
        int h = 110 + 2 * (stripH + Band + 40);
        var canvas = new FloraCanvas(w, h);
        canvas.Fill(Paper);
        var labels = new List<(int x, int y, string text, int size, Vector3 c)>();
        int y0 = 110;
        foreach (var lightOf in new[] { FloraLight.Noon, FloraLight.Golden })
        {
            Strip(plan, section, canvas, lightOf, y0, stripH, topM, labels);
            y0 += stripH + Band + 40;
        }
        var picture = canvas.ToPicture();
        ThingsKitTool.Text(picture, Margin, 16, $"The starting island from the reef to the hilltop (F60): world seed {WorldSeed}, a walk of {section.Length:0} m", 4, Ink);
        ThingsKitTool.Text(picture, Margin, 56, "In from beyond the reef to the village's shore, through the village, to the deepest hollow on the way up, then to the summit; heights true to the plan, no stretch. 14 px a metre; the figure is 1.7 m.", 2, Pencil);
        ThingsKitTool.Text(picture, Margin, 78, $"Every plant from the plant kit in its zone and band, chosen by Seeded; colours from FloraPalette. Back row hazed. Hau flowers turn orange-red by evening; the morning glory has closed.", 2, Pencil);
        foreach (var l in labels) ThingsKitTool.Text(picture, l.x, l.y, l.text, l.size, l.c);
        picture.Save(path);
    }

    static void Strip(IslandPlan plan, FloraSection section, FloraCanvas canvas, FloraLight light, int top, int stripH, float topM, List<(int, int, string, int, Vector3)> labels)
    {
        float X(float along) => Margin + along * SectionScale;
        float Y(float m) => top + (topM - m) * SectionScale;
        bool golden = light.evening;
        var skyTop = FloraPalette.Hex(golden ? "#5E7CA8" : "#6FA6D6");
        var skyLow = FloraPalette.Hex(golden ? "#F2B97A" : "#D2E4EE");
        var sea = FloraPalette.Hex(golden ? "#3A6A88" : "#3FA0B8");
        for (int y = top; y < top + stripH; y++)
        {
            float t = Mathf.Clamp01((y - top) / (float)(Y(0f) - top));
            canvas.Rect(Margin, y, X(section.Length), y + 1, Color.Lerp(skyTop, skyLow, t * t));
        }
        if (golden) canvas.Ellipse(Margin + 60, Y(1.5f), 28, 28, 0f, FloraPalette.Hex("#FFE2A8"));
        var tone = golden ? light.Tone(0.75f) : Color.white;
        var earth = Srgb(GroundPalette.Home.earth);
        for (int x = (int)X(0f); x < (int)X(section.Length); x++)
        {
            float along = (x - Margin) / SectionScale;
            var p = section.At(along);
            plan.Shape(p.xz, out float coral, out float rock, out _);
            float gy = Y(section.HeightAt(along));
            var surface = GroundOf(p.zone, coral * (p.height < 0f ? 1f : 0f));
            if (rock > 0.5f && p.height > 0f) surface = Srgb(GroundPalette.Home.rock);
            canvas.Span(x, gy, gy + Topsoil * SectionScale, surface * tone);
            for (int k = 0; k < SoilBands; k++)
            {
                float from = gy + (Topsoil + k * SoilBand) * SectionScale;
                canvas.Span(x, from, Mathf.Min(top + stripH, from + SoilBand * SectionScale), Color.Lerp(earth * tone * 0.85f, Paper, k / (float)SoilBands));
            }
            canvas.Span(x, gy + (Topsoil + SoilBands * SoilBand) * SectionScale, top + stripH, Paper);
        }
        var meadows = section.plants.Where(q => q.ground < 0f).ToList();
        foreach (var q in meadows) PaintPlant(canvas, q, X(q.along), Y(q.ground), light, 0f, skyLow);
        for (int x = (int)X(0f); x < (int)X(section.Length); x++)
        {
            float along = (x - Margin) / SectionScale;
            var p = section.At(along);
            if (p.height >= 0f) continue;
            float depth = -p.height;
            canvas.Span(x, Y(0f), Y(section.HeightAt(along)), sea, Mathf.Clamp01(0.3f + depth * 0.09f));
            canvas.Span(x, Y(0f) - 1f, Y(0f) + 1f, FloraPalette.Hex(golden ? "#F6C890" : "#E8F4F6"), 0.8f);
        }
        foreach (int row in new[] { 0, 1 })
            foreach (var q in section.plants.Where(q => q.ground >= 0f && q.row == row).OrderByDescending(q => PlantKit.Of(q.kind).heightTo))
                PaintPlant(canvas, q, X(q.along), Y(q.ground) + (row == 0 ? -0.15f * SectionScale : 0f), light, row == 0 ? 0.22f : 0f, skyLow);
        var village = section.points.Where(q => q.zone == FloraZone.VillageGardens).ToList();
        var stand = village.Count > 0 ? village[village.Count / 2] : section.points[section.points.Count / 2];
        FloraPainter.Figure(canvas, X(stand.along), Y(stand.height), SectionScale, FigureInk);
        int bandTop = top + stripH + 4;
        int i = 0;
        while (i < section.points.Count)
        {
            int j = i;
            while (j + 1 < section.points.Count && section.points[j + 1].zone == section.points[i].zone) j++;
            var z = section.points[i].zone;
            float a = X(section.points[i].along), b = X(section.points[j].along);
            canvas.Rect(a, bandTop, b, bandTop + 12, ZoneKey(z));
            if (b - a > 40f && top == 110)
            {
                labels.Add(((int)a + 3, bandTop + 18, ZoneWords(z), b - a > 110f ? 2 : 1, Ink));
                var here = section.plants.Where(q => q.along >= section.points[i].along && q.along <= section.points[j].along).Select(q => FloraKinds.Words(q.kind)).Distinct().ToList();
                int line = 0, per = Mathf.Max(8, (int)((b - a - 6) / 6));
                var text = new StringBuilder();
                foreach (var word in here)
                {
                    if (text.Length + word.Length + 2 > per)
                    {
                        labels.Add(((int)a + 3, bandTop + 38 + line * 10, text.ToString(), 1, Pencil));
                        text.Clear();
                        line++;
                    }
                    if (text.Length > 0) text.Append(", ");
                    text.Append(word);
                }
                if (text.Length > 0) labels.Add(((int)a + 3, bandTop + 38 + line * 10, text.ToString(), 1, Pencil));
            }
            else if (b - a > 40f) labels.Add(((int)a + 3, bandTop + 18, ZoneWords(z), b - a > 110f ? 2 : 1, Ink));
            i = j + 1;
        }
        labels.Add((Margin, top - 16, golden ? "golden hour: the sun low over the sea" : "noon", 2, Ink));
        for (int m = 0; m <= (int)section.Length; m += 10)
        {
            canvas.Rect(X(m), top + stripH - 8, X(m) + 1, top + stripH, FloraPalette.Hex("#FFFFFF"));
            if (m % 50 == 0) labels.Add(((int)X(m) + 3, top + stripH - 16, $"{m} m", 1, White));
        }
    }

    static void PaintPlant(FloraCanvas canvas, SectionPlant q, float x, float ground, FloraLight light, float haze, Color hazeColour)
    {
        var shape = PlantKit.Make(q.kind, q.variation);
        int seed = Mathf.RoundToInt(q.along * 10f) * 64 + (int)q.kind;
        new FloraPainter(canvas, shape, x, ground, SectionScale, light, seed, q.tintU, q.tintV, q.pick, haze, hazeColour).Paint();
    }

    const int SwatchSize = 34, NameW = 300;

    static IEnumerable<(string name, Color[] colours)> Groups(FloraColours c)
    {
        yield return ("greens", new[] { c.sunlit, c.mid, c.shade });
        yield return ("under", new[] { c.underside });
        yield return ("new", new[] { c.newLeaf });
        yield return ("dead", new[] { c.deadLeaf });
        yield return ("bark", new[] { c.bark });
        yield return ("flowers", c.flowers.Distinct().ToArray());
        yield return ("fruit", c.fruit.Distinct().ToArray());
        yield return ("forms", c.forms);
        var t = c.tint;
        yield return ("tint", new[] { FloraPalette.Tinted(c.mid, t, 0f, 0f), FloraPalette.Tinted(c.mid, t, 0f, 1f), FloraPalette.Tinted(c.mid, t, 1f, 0f), FloraPalette.Tinted(c.mid, t, 1f, 1f) });
    }

    static void Swatches(string path)
    {
        var kinds = FloraKinds.All;
        int rowH = SwatchSize + 8;
        int w = NameW + 24 * (SwatchSize + 4) + 9 * 14 + 40, h = 90 + kinds.Length * rowH + 20;
        var canvas = new FloraCanvas(w, h);
        canvas.Fill(Paper);
        var labels = new List<(int x, int y, string text, int size, Vector3 c)>();
        int y = 90;
        int[] groupX = new int[9];
        foreach (var k in kinds)
        {
            int x = NameW;
            int g = 0;
            foreach (var (name, colours) in Groups(FloraPalette.Of(k)))
            {
                groupX[g] = Mathf.Max(groupX[g], x);
                g++;
            }
            labels.Add((20, y + 12, FloraKinds.Words(k), 2, Ink));
            y += rowH;
        }
        int[] widths = new int[9];
        foreach (var k in kinds)
        {
            int g = 0;
            foreach (var (name, colours) in Groups(FloraPalette.Of(k))) widths[g] = Mathf.Max(widths[g++], colours.Length);
        }
        int gx = NameW;
        for (int g = 0; g < 9; g++)
        {
            groupX[g] = gx;
            gx += Mathf.Max(1, widths[g]) * (SwatchSize + 4) + 14;
        }
        y = 90;
        foreach (var k in kinds)
        {
            int g = 0;
            foreach (var (name, colours) in Groups(FloraPalette.Of(k)))
            {
                for (int i = 0; i < colours.Length; i++) canvas.Rect(groupX[g] + i * (SwatchSize + 4), y, groupX[g] + i * (SwatchSize + 4) + SwatchSize, y + SwatchSize, colours[i]);
                g++;
            }
            y += rowH;
        }
        var picture = canvas.ToPicture();
        ThingsKitTool.Text(picture, 20, 16, "The island flora palette (F60)", 4, Ink);
        string[] heads = { "greens: sun mid shade", "under", "new", "dead", "bark", "flowers", "fruit", "forms", "tint range" };
        for (int g = 0; g < 9; g++) ThingsKitTool.Text(picture, groupX[g], 66, heads[g], 1, Pencil);
        foreach (var l in labels) ThingsKitTool.Text(picture, l.x, l.y, l.text, l.size, l.c);
        picture.Save(path);
    }

    static string Hexes(IEnumerable<Color> colours) => string.Join(" ", colours.Select(FloraPalette.HexOf));

    static string Words(FloraSection section)
    {
        var text = new StringBuilder();
        text.Append("# The island flora palette and plant kit (F60)\n\n");
        text.Append("Made by `dotnet run --project core/Islands -c Release -- flora <folder>`. Colours are sRGB hex; the game keeps them linear (`FloraPalette`).\n");
        text.Append("Greens are sunlit, mid and shade; the tint is the range a plant's own hue (degrees) and brightness move in.\n\n");
        text.Append("| Kind | Greens | Under | New | Dead | Bark | Flowers | Fruit | Forms | Tint | Height | Zone, band | Habit |\n|---|---|---|---|---|---|---|---|---|---|---|---|---|\n");
        foreach (var k in FloraKinds.All)
        {
            var c = FloraPalette.Of(k);
            var r = PlantKit.Of(k);
            text.Append($"| {FloraKinds.Words(k)}{(FloraKinds.DrawnToday(k) ? " (today)" : "")} | {Hexes(new[] { c.sunlit, c.mid, c.shade })} | {FloraPalette.HexOf(c.underside)} | {FloraPalette.HexOf(c.newLeaf)} | {FloraPalette.HexOf(c.deadLeaf)} | {FloraPalette.HexOf(c.bark)} | {Hexes(c.flowers.Distinct())} | {Hexes(c.fruit.Distinct())} | {Hexes(c.forms)} | ±{c.tint.hueTo:0}°, {c.tint.brightFrom:0.00}-{c.tint.brightTo:0.00} | {r.heightFrom:0.##}-{r.heightTo:0.##} m | {ZoneWords(r.zone)} {r.bandFrom:0.##}-{r.bandTo:0.##}{(r.also.Length > 0 ? "; also " + string.Join(", ", r.also.Select(ZoneWords)) : "")}{(r.onHome ? "" : "; not on home")} | {r.habit} |\n");
        }
        text.Append($"\n## The section (world seed {WorldSeed})\n\n{section.Length:0} m, {section.plants.Count} plants.\n\n| Zone | From (m) | To (m) | Plants |\n|---|---|---|---|\n");
        int i = 0;
        while (i < section.points.Count)
        {
            int j = i;
            while (j + 1 < section.points.Count && section.points[j + 1].zone == section.points[i].zone) j++;
            float a = section.points[i].along, b = section.points[j].along;
            var here = section.plants.Where(q => q.along >= a && q.along <= b).GroupBy(q => q.kind).Select(g => $"{FloraKinds.Words(g.Key)} {g.Count()}");
            text.Append($"| {ZoneWords(section.points[i].zone)} | {a:0} | {b:0} | {string.Join(", ", here)} |\n");
            i = j + 1;
        }
        return text.ToString();
    }
}
