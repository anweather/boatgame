// The island tool's `planexport <seed> <city> <folder>` (C131): a great city's island for the paper map (C132): its ground before the city is laid and as laid today as 16-bit height grids, and a ground colour image, where they lie (island.json), the city as the core lays it today (plan.json) and the rules a layout is checked by, taken from the core's own numbers (rules.json).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.Json;
using UnityEngine;

public static class PlanExport
{
    public const float Cell = 2f, Margin = 150f, HeightLowest = -20f, HeightStep = 0.01f;
    public const string Layout = "layout.json", Heights = "heights.png", HeightsToday = "heights-today.png", Ground = "ground.png", IslandFile = "island.json", PlanFile = "plan.json", RulesFile = "rules.json";

    public sealed class Grid
    {
        public float x0, z0, cell;
        public int width, height;

        public Vector2 At(int i, int j) => new Vector2(x0 + i * cell, z0 - j * cell);
    }

    public static int Run(string[] args)
    {
        if (args.Length < 4)
        {
            Console.WriteLine("islands planexport <seed> <city theme or number> <folder>");
            return 1;
        }
        int seed = int.Parse(args[1], CultureInfo.InvariantCulture);
        Write(seed, args[2], args[3]);
        return 0;
    }

    public static PlacedIsland Island(int seed, string which, out WorldSites ws)
    {
        var placed = IslandLayout.All(seed, new[] { IslandPlan.Home(seed), IslandPlan.Wreck(seed), IslandPlan.Forest(seed) }.Select(p => new Vector3(p.centre.x, p.centre.y, p.half)).ToList());
        ws = WorldSites.Make(seed, placed);
        var w = ws;
        int key = int.TryParse(which, out int n) ? ws.cityKeys[n - 1] : ws.cityKeys.First(k => w.ThemeOf(k).id == which);
        return placed.First(x => x.key == key);
    }

    public static IslandShape Bare(PlacedIsland island) => IslandMaker.Fitted(island.recipe, out _);

    public static Grid GridOf(CityPlan plan)
    {
        var all = plan.streets.SelectMany(s => s.way.points.Select(q => new Vector2(q.x, q.z))).Concat(plan.plots.Select(p => p.at)).Concat(new[] { plan.quay, plan.anchorage, plan.market });
        if (plan.wall != null) all = all.Concat(plan.wall.runs.SelectMany(r => r.line));
        var min = new Vector2(float.MaxValue, float.MaxValue);
        var max = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in all)
        {
            min = Vector2.Min(min, p);
            max = Vector2.Max(max, p);
        }
        float x0 = Mathf.Floor((min.x - Margin) / Cell) * Cell, z0 = Mathf.Ceil((max.y + Margin) / Cell) * Cell;
        int width = Mathf.CeilToInt((max.x + Margin - x0) / Cell) + 1, height = Mathf.CeilToInt((z0 - min.y + Margin) / Cell) + 1;
        return new Grid { x0 = x0, z0 = z0, cell = Cell, width = width, height = height };
    }

    public static ushort Encode(float h) => (ushort)Mathf.Clamp(Mathf.RoundToInt((h - HeightLowest) / HeightStep), 0, 65535);

    public static float Decode(ushort v) => HeightLowest + v * HeightStep;

    public static void Write(int seed, string which, string folder)
    {
        Directory.CreateDirectory(folder);
        var island = Island(seed, which, out var ws);
        var bare = Bare(island);
        var (laid, sites) = IslandsKeptInTheCore.Settled(seed, island, SiteGrant.City, ws.OrderOf(island));
        var plan = sites.city;
        var grid = GridOf(plan);
        var heights = new ushort[grid.width * grid.height];
        var today = new ushort[grid.width * grid.height];
        var ground = new Picture(grid.width, grid.height);
        for (int j = 0; j < grid.height; j++)
            for (int i = 0; i < grid.width; i++)
            {
                var p = grid.At(i, j);
                float h = bare.Height(p);
                heights[j * grid.width + i] = Encode(h);
                today[j * grid.width + i] = Encode(laid.Height(p));
                var c = Colour(bare, p, h);
                ground.Set(i, j, c.r, c.g, c.b);
            }
        SaveGrey16(Path.Combine(folder, Heights), grid.width, grid.height, heights);
        SaveGrey16(Path.Combine(folder, HeightsToday), grid.width, grid.height, today);
        ground.Save(Path.Combine(folder, Ground));
        File.WriteAllText(Path.Combine(folder, IslandFile), IslandJson(seed, which, bare, grid, plan, LayoutQuay(folder)));
        File.WriteAllText(Path.Combine(folder, PlanFile), PlanJson(seed, plan));
        File.WriteAllText(Path.Combine(folder, RulesFile), RulesJson(plan));
        Console.WriteLine($"{plan.name} ({plan.theme.id}, seed {seed}): {grid.width} x {grid.height} cells of {grid.cell:0} m, {plan.streets.Count} streets, {plan.plots.Count} plots, to {folder}");
    }

    static Color Colour(IslandShape bare, Vector2 p, float h)
    {
        if (h <= 0f)
        {
            float d = Mathf.Clamp01(-h / 12f);
            return new Color(0.36f - 0.22f * d, 0.6f - 0.3f * d, 0.7f - 0.22f * d);
        }
        return bare.recipe.biome.Look(bare.GroundAt(p)).colour;
    }

    public static void SaveGrey16(string path, int width, int height, ushort[] values)
    {
        using var file = File.Create(path);
        file.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var head = new MemoryStream();
        Picture.Big(head, width);
        Picture.Big(head, height);
        head.Write(new byte[] { 16, 0, 0, 0, 0 });
        Picture.Chunk(file, "IHDR", head.ToArray());
        var raw = new MemoryStream();
        using (var z = new ZLibStream(raw, CompressionLevel.Optimal, true))
        {
            var row = new byte[width * 2 + 1];
            for (int y = 0; y < height; y++)
            {
                row[0] = 0;
                for (int x = 0; x < width; x++)
                {
                    ushort v = values[y * width + x];
                    row[1 + x * 2] = (byte)(v >> 8);
                    row[2 + x * 2] = (byte)v;
                }
                z.Write(row, 0, row.Length);
            }
        }
        Picture.Chunk(file, "IDAT", raw.ToArray());
        Picture.Chunk(file, "IEND", new byte[0]);
    }

    public static ushort[] ReadGrey16(string path, out int width, out int height)
    {
        var bytes = File.ReadAllBytes(path);
        int at = 8;
        width = height = 0;
        var data = new MemoryStream();
        while (at < bytes.Length)
        {
            int length = (bytes[at] << 24) | (bytes[at + 1] << 16) | (bytes[at + 2] << 8) | bytes[at + 3];
            string type = Encoding.ASCII.GetString(bytes, at + 4, 4);
            if (type == "IHDR")
            {
                width = (bytes[at + 8] << 24) | (bytes[at + 9] << 16) | (bytes[at + 10] << 8) | bytes[at + 11];
                height = (bytes[at + 12] << 24) | (bytes[at + 13] << 16) | (bytes[at + 14] << 8) | bytes[at + 15];
                if (bytes[at + 16] != 16 || bytes[at + 17] != 0) throw new InvalidDataException($"{path}: not a 16-bit grey PNG");
            }
            if (type == "IDAT") data.Write(bytes, at + 8, length);
            at += length + 12;
        }
        data.Position = 0;
        var raw = new MemoryStream();
        using (var z = new ZLibStream(data, CompressionMode.Decompress)) z.CopyTo(raw);
        var r = raw.ToArray();
        int stride = width * 2 + 1;
        var values = new ushort[width * height];
        for (int y = 0; y < height; y++)
        {
            if (r[y * stride] != 0) throw new InvalidDataException($"{path}: row {y} is filtered");
            for (int x = 0; x < width; x++) values[y * width + x] = (ushort)((r[y * stride + 1 + x * 2] << 8) | r[y * stride + 2 + x * 2]);
        }
        return values;
    }

    static string F(float v) => Mathf.Abs(v) < 0.005f ? "0" : v.ToString("0.##", CultureInfo.InvariantCulture);

    static string Q(string s) => s == null ? "null" : "\"" + s.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

    static string P(Vector2 p) => $"[{F(p.x)},{F(p.y)}]";

    static string Line(IEnumerable<Vector2> points) => "[" + string.Join(",", points.Select(P)) + "]";

    static string Word(object e) => e.ToString().ToLowerInvariant();

    public static Vector2? LayoutQuay(string folder)
    {
        var file = Path.Combine(folder, Layout);
        if (!File.Exists(file)) return null;
        using var doc = JsonDocument.Parse(File.ReadAllText(file));
        if (!doc.RootElement.TryGetProperty("squares", out var squares)) return null;
        foreach (var q in squares.EnumerateArray())
            if (q.TryGetProperty("kind", out var kind) && kind.GetString() == "quay")
            {
                var at = q.GetProperty("at");
                return new Vector2(at[0].GetSingle(), at[1].GetSingle());
            }
        return null;
    }

    static string IslandJson(int seed, string which, IslandShape bare, Grid grid, CityPlan plan, Vector2? layoutQuay)
    {
        var sb = new StringBuilder("{\n");
        sb.Append($"  \"format\": \"boatgame-city-island\",\n  \"version\": 1,\n  \"seed\": {seed},\n  \"city\": {Q(plan.theme.id)},\n  \"name\": {Q(plan.name)},\n  \"which\": {Q(which)},\n");
        sb.Append($"  \"island\": {Q(bare.recipe.Line())},\n  \"ground\": \"the island before its city is laid (IslandMaker.Fitted): x east, z north, metres; the grid's row 0 is its north edge\",\n");
        sb.Append($"  \"grid\": {{ \"x0\": {F(grid.x0)}, \"z0\": {F(grid.z0)}, \"cell\": {F(grid.cell)}, \"width\": {grid.width}, \"height\": {grid.height} }},\n");
        sb.Append($"  \"heights\": {{ \"file\": {Q(Heights)}, \"today\": {Q(HeightsToday)}, \"lowest\": {F(HeightLowest)}, \"step\": {HeightStep.ToString("0.###", CultureInfo.InvariantCulture)} }},\n  \"todayGround\": \"heights-today.png: the same cells as the game lays the island with today's city (its streets cut in, its terraces and raised shore), the ground today's plan is judged on\",\n");
        sb.Append($"  \"groundImage\": {Q(Ground)},\n  \"seaLevel\": 0,\n");
        sb.Append($"  \"quay\": {P(layoutQuay ?? plan.quay)},\n  \"quayFrom\": {Q(layoutQuay.HasValue ? Layout : PlanFile)},\n  \"planQuay\": {P(plan.quay)},\n  \"quayEnd\": {P(plan.quayEnd)},\n  \"seaward\": {P(plan.seaward)},\n  \"anchorage\": {P(plan.anchorage)},\n");
        sb.Append($"  \"landings\": {Line(plan.quayLandings)},\n  \"wind\": {P(plan.wind)},\n  \"market\": {P(plan.market)},\n  \"cityRadius\": {F(plan.radius)}\n}}\n");
        return sb.ToString();
    }

    static string PlotJson(CityPlot p) => p == null ? "null" : $"{{ \"type\": {Q(p.type.name)}, \"role\": {Q(Word(p.type.role))}, \"name\": {Q(p.name)}, \"at\": {P(p.at)}, \"front\": {P(p.front)}, \"width\": {F(p.width)}, \"depth\": {F(p.depth)}, \"quarter\": {Q(p.quarter)}, \"standing\": {Q(Word(p.standing))} }}";

    static string PlanJson(int seed, CityPlan plan)
    {
        var sb = new StringBuilder("{\n");
        sb.Append($"  \"format\": \"boatgame-city-plan\",\n  \"version\": 1,\n  \"seed\": {seed},\n  \"city\": {Q(plan.theme.id)},\n  \"name\": {Q(plan.name)},\n  \"layout\": {Q(plan.theme.layout.ToString())},\n");
        sb.Append($"  \"market\": {P(plan.market)},\n  \"marketRadius\": {F(plan.marketRadius)},\n  \"quay\": {P(plan.quay)},\n");
        sb.Append($"  \"great\": {PlotJson(plan.great)},\n  \"shipyard\": {PlotJson(plan.shipyard)},\n");
        sb.Append("  \"streets\": [\n" + string.Join(",\n", plan.streets.Where(s => s.way.points.Count > 1).Select(s =>
            $"    {{ \"name\": {Q(s.name)}, \"kind\": {Q(Word(s.kind))}, \"rank\": {Q(Word(s.rank))}, \"halfWidth\": {F(s.way.halfWidth)}, \"grade\": {F(s.way.grade)}, \"steps\": {s.way.steps}, \"island\": {(s.island ? "true" : "false")}, \"points\": [{string.Join(",", s.way.points.Select(q => $"[{F(q.x)},{F(q.z)},{F(q.y)}]"))}] }}")) + "\n  ],\n");
        sb.Append("  \"areas\": [\n" + string.Join(",\n", plan.areas.Select(a =>
            $"    {{ \"kind\": {Q(a.kind)}, \"name\": {Q(a.name)}, \"use\": {Q(a.use)}, \"at\": {P(a.at)}, \"radius\": {F(a.radius)}, \"width\": {F(a.width)}, \"depth\": {F(a.depth)}, \"quarter\": {Q(a.quarter)} }}")) + "\n  ],\n");
        sb.Append("  \"quarters\": [" + string.Join(", ", plan.quarters.Select(q => $"{{ \"name\": {Q(q.name)}, \"kind\": {Q(q.kind)}, \"at\": {P(q.at)} }}")) + "],\n");
        sb.Append("  \"plots\": [\n" + string.Join(",\n", plan.plots.Select(p => "    " + PlotJson(p))) + "\n  ],\n");
        sb.Append("  \"stairs\": [" + string.Join(", ", plan.stairs.Select(t => $"{{ \"top\": [{F(t.top.x)},{F(t.top.z)},{F(t.top.y)}], \"foot\": [{F(t.foot.x)},{F(t.foot.z)},{F(t.foot.y)}] }}")) + "],\n");
        var wall = plan.wall;
        sb.Append("  \"wall\": " + (wall == null || !wall.Stands ? "null" : "{\n    \"runs\": [" + string.Join(", ", wall.runs.Select(r => Line(r.line))) + "],\n    \"gates\": [" + string.Join(", ", wall.gates.Select(g => $"{{ \"at\": {P(g.at)}, \"outward\": {P(g.outward)}, \"width\": {F(g.width)} }}")) + "],\n    \"towers\": [" + string.Join(", ", wall.towers.Concat(wall.turrets).Select(t => P(t.at))) + "]\n  }") + ",\n");
        sb.Append("  \"waterfront\": [" + string.Join(", ", plan.waterfront.Where(e => e.line.Count > 1).Select(e => $"{{ \"kind\": {Q(Word(e.kind))}, \"line\": {Line(e.line)} }}")) + "]\n}\n");
        return sb.ToString();
    }

    public static string RulesJson(CityPlan plan)
    {
        var r = plan.Rules;
        float pitch = TerraceStairFit.Riser / TerraceStairFit.Tread;
        var sb = new StringBuilder("{\n");
        sb.Append($"  \"format\": \"boatgame-city-rules\",\n  \"version\": 1,\n  \"city\": {Q(plan.theme.id)},\n  \"layout\": {Q(r.layout.ToString())},\n");
        sb.Append($"  \"kinds\": {{\n");
        sb.Append($"    \"main\": {{ \"rank\": \"major\", \"width\": {F(r.HalfOf(RoadRank.Major) * 2f)}, \"grade\": {F(CityLayouts.GradeOf(RoadRank.Major))} }},\n");
        sb.Append($"    \"street\": {{ \"rank\": \"minor\", \"width\": {F(r.HalfOf(RoadRank.Minor) * 2f)}, \"grade\": {F(CityLayouts.GradeOf(RoadRank.Minor))} }},\n");
        sb.Append($"    \"lane\": {{ \"rank\": \"lane\", \"width\": {F(r.HalfOf(RoadRank.Lane) * 2f)}, \"grade\": {F(CityLayouts.GradeOf(RoadRank.Lane))} }}\n  }},\n");
        sb.Append($"  \"walkable\": {F(HillPath.Walkable)},\n  \"streetSteepest\": {F(CityLayouts.GradeOf(RoadRank.Lane))},\n  \"cliff\": {F(CityPlans.CliffSlope)},\n  \"cut\": {F(WayFinder.MostCut)},\n  \"fill\": {F(WayFinder.MostFill)},\n");
        sb.Append($"  \"stair\": {{ \"riser\": {F(TerraceStairFit.Riser)}, \"tread\": {F(TerraceStairFit.Tread)}, \"pitch\": {pitch.ToString("0.####", CultureInfo.InvariantCulture)}, \"wide\": {F(TerraceStairFit.Wide)}, \"mostSteps\": {TerraceStairFit.MostSteps}, \"flightRise\": {F(TerraceStairFit.MostSteps * TerraceStairFit.Riser)}, \"footOffMost\": {F(TerraceStairFit.FootOffMost)} }},\n");
        sb.Append($"  \"squares\": {{ \"market\": {F(plan.marketRadius)}, \"placeMost\": {F(CityMeetings.MostRadius)}, \"jointMost\": {F(CityJoins.JointMost)}, \"gateYard\": {F(CityPlaces.GateYard)} }},\n");
        sb.Append($"  \"terrace\": {F(r.terrace)},\n  \"streetLowest\": {F(CityPlans.StreetLowest)},\n  \"plot\": {{ \"front\": {F(CityHousing.PlotFront)}, \"deep\": {F(CityPatterns.PlotDeep)} }}\n}}\n");
        return sb.ToString();
    }
}
