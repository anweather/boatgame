// Experiment 1148 (wood-edges): five wooded made islands of world seed 1 (three wild, two cities' islands with their farmland) laid by the game's growth and by its trial copy with each wood graded at its inland edges, compared by the canopy's height against its distance to the edge, the undergrowth by the edge, the trail and its view, the ground reads the laying takes (its time from the shell, by the lay modes), and drawn from the sea, in section across an edge and from above.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public const int WorldSeed = 1, Layings = 5;
    public const float Close = 500f;
    public const float SectionBack = 80f, SectionAhead = 160f, SectionBand = 10f, SectionPixel = 0.1f, PlanPixel = 1f;
    static readonly float[] Bins = { 0f, 4f, 8f, 16f, 24f, 32f, 1e9f };

    sealed class Isle
    {
        public string name;
        public IslandShape shape;
        public IslandSites sites;
        public MadeGround ground;
        public float land;
    }

    public sealed class Plant
    {
        public Vector2 at;
        public float foot, height;
        public ForestTrees.Kind kind;
        public GrowthRole role;
        public bool palm;
    }

    sealed class Laid
    {
        public List<Plant> plants = new();
        public GrowthTrail trail;
        public int tiles;
    }

    public static int Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "wood-edges";
        float reach = args.Length > 1 ? float.Parse(args[1], System.Globalization.CultureInfo.InvariantCulture) : 32f;
        var edgeOf = args.Length > 2 && args[2] == "flat" ? EdgeOf.FlatOpen : args.Length > 2 && args[2] == "wide" ? EdgeOf.WideOpen : EdgeOf.AnyOpen;
        string mode = args.Length > 3 ? args[3] : "draw";
        bool draw = mode == "draw";
        Directory.CreateDirectory(folder);
        IslandsKeptInTheCore.Use();
        var weather = GroundLayers.WeatherFrom(WorldSeed);
        Console.WriteLine($"world seed {WorldSeed}, weather from ({weather.x:0.00}, {weather.y:0.00}); the edge's reach D = {reach} m, a tree at the edge {IslandGrowthTrial.EdgeShortest} of its height, undergrowth up to {IslandGrowthTrial.EdgeUnderMore} more within D/2; the edge is {(edgeOf == EdgeOf.AnyOpen ? "any ground inland the wood does not stand on (grass, field, way, clearing, cliff, rock, high ground)" : edgeOf == EdgeOf.FlatOpen ? "flat open land only (grass, field, way, clearing)" : "flat open land at least 3 cells (12 m) across, so a path or a lane through the wood is no edge")}");
        if (mode.StartsWith("lay-")) return LayOnly(mode, weather, reach, edgeOf);
        foreach (var isle in Isles())
        {
            Console.WriteLine();
            Console.WriteLine($"== {isle.name}: biome {isle.shape.recipe.biome.id}, canopy {isle.shape.recipe.biome.canopy} m, reach {isle.ground.reach:0} m");
            var real = LayReal(isle, weather);
            var off = LayTrial(isle, weather, false, reach, edgeOf, out var plain);
            int readsOff = plain.reads;
            var on = LayTrial(isle, weather, true, reach, edgeOf, out var graded);
            Console.WriteLine($"  the trial with the flag off lays the game's plan: {Same(real, off)} ({real.plants.Count} plants)");
            Heights(off, on, graded, reach);
            Undergrowth(off, on, graded, reach);
            Trail(off, on);
            Console.WriteLine($"  the ground read at a point (Read: height, slope, rock, ground) laying all {real.tiles} tiles and the trail: flag off {readsOff}, on {graded.reads} ({(graded.reads / (float)Math.Max(readsOff, 1) - 1f) * 100f:+0;-0}%)");
            Skylines(isle, off, on, out float bearing);
            if (!draw) continue;
            string stem = Path.Combine(folder, isle.name);
            float whole = isle.land * 1.42f;
            FromTheSea(isle, off, on, bearing, -whole, 2f * whole, Mathf.Max(0.25f, 2f * whole / 2400f), stem + "-from-sea.png");
            FromTheSea(isle, off, on, bearing, Window(isle, off, on, bearing) - Close * 0.5f, Close, Close / 2400f, stem + "-from-sea-close.png");
            var (from, way, ok) = SectionLine(graded, off);
            if (ok) Section(isle, graded, off, on, from, way, stem + "-section.png");
            Plan(isle, off, on, from, way, ok, stem + "-plan.png");
        }
        return 0;
    }

    static IEnumerable<Isle> Isles()
    {
        var avoid = IslandWorld.Current.HandMade(WorldSeed);
        var placed = IslandLayout.All(WorldSeed, avoid);
        var ws = WorldSites.Make(WorldSeed, placed);
        foreach (var (biome, key) in new[] { ("jungle", 537722720), ("pines", 537591856), ("fungus", 538902464) })
        {
            var p = placed.FirstOrDefault(x => x.key == key) ?? placed.First(x => x.recipe.biome.id == biome && ws.GrantOf(x) != SiteGrant.City);
            var (shape, sites) = IslandsKeptInTheCore.Settled(WorldSeed, p, ws);
            yield return Made(biome, shape, sites);
        }
        foreach (var (theme, name) in new[] { ("bone", "rik"), ("cone", "niras") })
        {
            var city = placed.First(x => x.key == ws.cityKeys.First(k => ws.ThemeOf(k).id == theme));
            var (cs, csites) = IslandsKeptInTheCore.Settled(WorldSeed, city, SiteGrant.City, ws.OrderOf(city));
            yield return Made(name, cs, csites);
        }
    }

    static Isle Made(string name, IslandShape shape, IslandSites sites)
    {
        var ground = IslandGrowth.GroundOf(shape);
        ground.Warm();
        float land = 0f;
        for (float y = -ground.reach; y < ground.reach; y += 8f)
            for (float x = -ground.reach; x < ground.reach; x += 8f)
                if (ground.Shape(new Vector2(x, y), out _, out _, out _) > 0f) land = Mathf.Max(land, Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)));
        return new Isle { name = name, shape = shape, sites = sites, ground = ground, land = land + 24f };
    }

    static Laid LayReal(Isle isle, Vector2 weather)
    {
        var g = IslandGrowth.For(isle.shape, isle.sites, WorldSeed, weather, isle.ground);
        var tiles = g.Every();
        var l = new Laid { tiles = tiles.Count, trail = g.trail };
        Collect(l, tiles, g.growths);
        return l;
    }

    static Laid LayTrial(Isle isle, Vector2 weather, bool graded, float reach, EdgeOf edgeOf, out IslandGrowthTrial g)
    {
        g = IslandGrowthTrial.For(isle.shape, isle.sites, WorldSeed, weather, isle.ground, graded, reach, edgeOf);
        var tiles = g.Every();
        var l = new Laid { tiles = tiles.Count, trail = g.trail };
        Collect(l, tiles, g.growths);
        return l;
    }

    static void Collect(Laid l, List<GrowthTile> tiles, List<Growth> growths)
    {
        foreach (var t in tiles)
        {
            for (int k = 0; k < t.trees.Count; k++)
            {
                var tr = t.trees[k];
                var gr = growths[t.treeGrowth[k]];
                l.plants.Add(new Plant { at = tr.Local, foot = tr.foot.y, height = tr.height, kind = tr.kind, role = gr.role });
            }
            for (int k = 0; k < t.palms.Count; k++)
            {
                var pa = t.palms[k];
                l.plants.Add(new Plant { at = pa.Foot, foot = pa.foot.y, height = pa.height, kind = ForestTrees.Kind.Timber, role = growths[t.palmGrowth[k]].role, palm = true });
            }
        }
    }

    static bool Same(Laid a, Laid b)
    {
        if (a.plants.Count != b.plants.Count) return false;
        for (int k = 0; k < a.plants.Count; k++)
            if (a.plants[k].at != b.plants[k].at || a.plants[k].height != b.plants[k].height || a.plants[k].role != b.plants[k].role) return false;
        return true;
    }

    static bool Tall(Plant p) => !p.palm && (p.role == GrowthRole.Canopy || p.role == GrowthRole.Lone);

    static void Heights(Laid off, Laid on, IslandGrowthTrial g, float reach)
    {
        Console.WriteLine($"  canopy and lone trees by distance to the inland edge (the trial's measure, {IslandGrowthTrial.EdgeCell} m cells):");
        Console.WriteLine("    from the edge   before: trees  mean h   after: trees  mean h   after/before");
        var before = Binned(off, g);
        var after = Binned(on, g);
        for (int b = 0; b < Bins.Length - 1; b++)
        {
            string range = Bins[b + 1] > 1e8f ? $"{Bins[b],3:0}+ m    " : $"{Bins[b],3:0} to {Bins[b + 1],2:0} m";
            float mb = before[b].Count > 0 ? before[b].Average() : 0f, ma = after[b].Count > 0 ? after[b].Average() : 0f;
            Console.WriteLine($"    {range}       {before[b].Count,5}  {mb,6:0.0}          {after[b].Count,5}  {ma,6:0.0}   {(mb > 0 ? ma / mb : 0f),5:0.00}");
        }
        float Wall(List<float>[] bins) => bins[0].Concat(bins[1]).DefaultIfEmpty(0f).Average() / Math.Max(bins.Skip(5).SelectMany(x => x).DefaultIfEmpty(1f).Average(), 1e-3f);
        Console.WriteLine($"  the wall: mean height within 8 m of the edge over the mean at its heart (D or more): before {Wall(before):0.00}, after {Wall(after):0.00}");
        int nb = off.plants.Count(Tall), na = on.plants.Count(Tall);
        Console.WriteLine($"  canopy and lone trees: before {nb}, after {na}; mean height before {off.plants.Where(Tall).Select(p => p.height).DefaultIfEmpty(0f).Average():0.0} m, after {on.plants.Where(Tall).Select(p => p.height).DefaultIfEmpty(0f).Average():0.0} m");
    }

    static List<float>[] Binned(Laid l, IslandGrowthTrial g)
    {
        var bins = new List<float>[Bins.Length - 1];
        for (int b = 0; b < bins.Length; b++) bins[b] = new List<float>();
        foreach (var p in l.plants.Where(Tall))
        {
            float d = g.EdgeDistanceAt(p.at);
            if (d >= g.edgeReach) d = 1e8f;
            for (int b = 0; b < bins.Length; b++)
                if (d >= Bins[b] && d < Bins[b + 1])
                {
                    bins[b].Add(p.height);
                    break;
                }
        }
        return bins;
    }

    static void Undergrowth(Laid off, Laid on, IslandGrowthTrial g, float reach)
    {
        int Near(Laid l) => l.plants.Count(p => p.role == GrowthRole.Under && g.EdgeDistanceAt(p.at) < reach * 0.5f && !g.OpenInlandAt(p.at));
        int All(Laid l) => l.plants.Count(p => p.role == GrowthRole.Under);
        Console.WriteLine($"  undergrowth inside the wood within D/2 of its edge: before {Near(off)}, after {Near(on)}; all undergrowth before {All(off)}, after {All(on)}");
    }

    static void Trail(Laid off, Laid on)
    {
        var a = off.trail;
        var b = on.trail;
        bool same = a.points.Count == b.points.Count && a.points.Zip(b.points).All(z => z.First == z.Second) && a.view == b.view && a.landing == b.landing;
        Console.WriteLine($"  the trail and its view: the same line {same}, {a.points.Count} points, {a.length:0} m, sea in sight on {a.seaBearings} and {b.seaBearings} bearings of {IslandGrowth.SeaBearings}");
        int InClear(Laid l, GrowthTrail t) => l.plants.Count(p => p.role != GrowthRole.Grass && (t.From(p.at) < IslandGrowth.TrailClear || (p.at - t.view).magnitude < IslandGrowth.ViewClearing || (p.at - t.landing).magnitude < IslandGrowth.LandingClear));
        Console.WriteLine($"  plants standing in the trail's clearing, the view's or the landing's: before {InClear(off, a)}, after {InClear(on, b)}");
    }

    static int LayOnly(string mode, Vector2 weather, float reach, EdgeOf edgeOf)
    {
        var isles = Isles().ToList();
        long plants = 0;
        for (int k = 0; k < Layings; k++)
            foreach (var isle in isles)
                plants += mode switch
                {
                    "lay-game" => LayReal(isle, weather).plants.Count,
                    "lay-graded" => LayTrial(isle, weather, true, reach, edgeOf, out _).plants.Count,
                    _ => 0,
                };
        Console.WriteLine($"{mode}: {isles.Count} islands laid {Layings} times, {plants} plants");
        return 0;
    }

    static float[] Skyline(Isle isle, Laid l, float bearing, float cell, out float from)
    {
        var dir = new Vector2(Mathf.Sin(bearing), Mathf.Cos(bearing));
        var across = new Vector2(dir.y, -dir.x);
        float reach = isle.ground.reach;
        from = -reach;
        int n = Mathf.CeilToInt(2f * reach / cell);
        var top = new float[n];
        foreach (var p in l.plants)
        {
            if (p.role == GrowthRole.Grass) continue;
            int u = Mathf.FloorToInt((Vector2.Dot(p.at, across) + reach) / cell);
            if (u >= 0 && u < n) top[u] = Mathf.Max(top[u], p.foot + p.height);
        }
        return top;
    }

    static void Skylines(Isle isle, Laid off, Laid on, out float best)
    {
        best = 0f;
        float most = -1f;
        var line = new List<string>();
        for (int b = 0; b < 8; b++)
        {
            float bearing = b * Mathf.PI / 4f;
            var sb = Skyline(isle, off, bearing, 4f, out _);
            var sa = Skyline(isle, on, bearing, 4f, out _);
            float sum = 0f;
            int n = 0;
            for (int k = 0; k < sb.Length; k++)
                if (sb[k] > 0f)
                {
                    sum += Mathf.Abs(sb[k] - sa[k]);
                    n++;
                }
            float mean = n > 0 ? sum / n : 0f;
            line.Add($"{b * 45}: {mean:0.0}");
            if (mean > most)
            {
                most = mean;
                best = bearing;
            }
        }
        Console.WriteLine($"  the skyline from the sea (the highest top in each 4 m column), its mean change in m, by the bearing looked from: {string.Join(", ", line)}");
    }

    static Color Sky => new Color(0.78f, 0.85f, 0.92f);
    static Color Sea => new Color(0.25f, 0.42f, 0.52f);

    static Color TreeColour(Plant p)
    {
        switch (p.role)
        {
            case GrowthRole.Under: return new Color(0.32f, 0.45f, 0.20f);
            case GrowthRole.Ground:
            case GrowthRole.Shore:
            case GrowthRole.Hedge: return new Color(0.40f, 0.50f, 0.25f);
        }
        if (p.palm) return new Color(0.30f, 0.45f, 0.18f);
        return p.kind switch
        {
            ForestTrees.Kind.Pine or ForestTrees.Kind.Spruce => new Color(0.13f, 0.27f, 0.17f),
            ForestTrees.Kind.Aspen => new Color(0.30f, 0.45f, 0.20f),
            ForestTrees.Kind.Resin => new Color(0.55f, 0.32f, 0.28f),
            _ => new Color(0.18f, 0.34f, 0.15f),
        };
    }

    static Color Hazed(Color c, float far) => Color.Lerp(c, Sky, Mathf.Clamp01(far) * 0.65f);

    static void Put(E1148Png png, int x, int y, Color c) => png.Set(x, y, c.r, c.g, c.b);

    static void Crown(E1148Png png, float x, float yFoot, float h, float scale, Plant p, Color c)
    {
        float H = h / scale;
        if (H < 1f) H = 1f;
        float top = yFoot - H;
        bool cone = !p.palm && (p.kind == ForestTrees.Kind.Pine || p.kind == ForestTrees.Kind.Spruce);
        float crownFrom = p.palm ? 0.85f : cone ? 0.25f : p.kind == ForestTrees.Kind.Resin ? 0.75f : 0.45f;
        float half = p.palm ? 0.25f * H : cone ? 0.2f * H : p.kind == ForestTrees.Kind.Aspen ? 0.17f * H : p.kind == ForestTrees.Kind.Resin ? 0.45f * H : 0.3f * H;
        var trunk = c * 0.6f;
        trunk.a = 1f;
        int tw = Mathf.Max(0, Mathf.RoundToInt(H * 0.02f));
        for (int y = Mathf.FloorToInt(yFoot - H * crownFrom); y <= Mathf.CeilToInt(yFoot); y++)
            for (int dx = -tw; dx <= tw; dx++) Put(png, Mathf.RoundToInt(x) + dx, y, trunk);
        float cy0 = top, cy1 = yFoot - H * crownFrom;
        for (int y = Mathf.FloorToInt(cy0); y <= Mathf.CeilToInt(cy1); y++)
        {
            float t = Mathf.Clamp01((y - cy0) / Mathf.Max(cy1 - cy0, 1f));
            float w = cone ? half * t : half * Mathf.Sqrt(Mathf.Max(0f, 1f - (2f * t - 1f) * (2f * t - 1f)));
            if (p.kind == ForestTrees.Kind.Resin && !p.palm) w = half * Mathf.Sqrt(Mathf.Max(0f, 1f - (1f - t) * (1f - t)));
            for (int xx = Mathf.FloorToInt(x - w); xx <= Mathf.CeilToInt(x + w); xx++) Put(png, xx, y, c);
        }
    }

    static float Window(Isle isle, Laid off, Laid on, float bearing)
    {
        var sb = Skyline(isle, off, bearing, 4f, out float from);
        var sa = Skyline(isle, on, bearing, 4f, out _);
        int n = Mathf.RoundToInt(Close / 4f), best = 0;
        float most = -1f;
        for (int k = 0; k + n <= sb.Length; k++)
        {
            float sum = 0f;
            for (int i = k; i < k + n; i++) sum += Mathf.Abs(sb[i] - sa[i]);
            if (sum > most)
            {
                most = sum;
                best = k;
            }
        }
        return from + (best + n * 0.5f) * 4f;
    }

    static void FromTheSea(Isle isle, Laid off, Laid on, float bearing, float u0, float width, float scale, string path)
    {
        var dir = new Vector2(Mathf.Sin(bearing), Mathf.Cos(bearing));
        var across = new Vector2(dir.y, -dir.x);
        float highest = 0f;
        foreach (var p in off.plants) highest = Mathf.Max(highest, p.foot + p.height);
        int w = Mathf.CeilToInt(width / scale), panel = Mathf.CeilToInt((highest + 8f) / scale) + 20;
        var png = new E1148Png(w, panel * 2 + 6);
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < w; x++) Put(png, x, y, Sky);
        for (int x = 0; x < w; x++)
            for (int y = panel; y < panel + 6; y++) Put(png, x, y, Color.white);
        Draw(isle, off, png, 0, panel, scale, dir, across, u0);
        Draw(isle, on, png, panel + 6, panel, scale, dir, across, u0);
        png.Save(path);
        Console.WriteLine($"  drawn from the sea, looking from bearing {bearing * Mathf.Rad2Deg:0}, {width:0} m across from {u0:0} m, {scale:0.00} m a pixel (before above, after below): {path}");
    }

    static void Draw(Isle isle, Laid l, E1148Png png, int y0, int panel, float scale, Vector2 dir, Vector2 across, float u0)
    {
        float reach = isle.land * 1.42f;
        int sea = y0 + panel - 10;
        var land = isle.shape.recipe.biome.low.colour;
        var plants = l.plants.Where(p => p.role != GrowthRole.Grass && p.role != GrowthRole.Ground && p.role != GrowthRole.Shore).OrderBy(p => -Vector2.Dot(p.at, dir)).ToList();
        int next = 0;
        const float slice = 4f;
        for (float v = reach; v >= -reach; v -= slice)
        {
            float far = (v + reach) / (2f * reach);
            var c = Hazed(Color.Lerp(land, new Color(0.42f, 0.36f, 0.28f), 0.5f) * 0.8f, far);
            for (int x = 0; x < png.width; x++)
            {
                var q = across * (u0 + x * scale) + dir * v;
                float h = isle.ground.Shape(q, out _, out _, out _);
                if (h <= 0f) continue;
                int top = sea - Mathf.RoundToInt(h / scale);
                for (int y = Mathf.Max(top, y0); y <= sea; y++) Put(png, x, y, c);
            }
            while (next < plants.Count && Vector2.Dot(plants[next].at, dir) >= v - slice)
            {
                var p = plants[next++];
                float d = Vector2.Dot(p.at, dir);
                float x = (Vector2.Dot(p.at, across) - u0) / scale;
                Crown(png, x, sea - p.foot / scale, p.height, scale, p, Hazed(TreeColour(p), (d + reach) / (2f * reach)));
            }
        }
        for (int y = sea; y < y0 + panel; y++)
            for (int x = 0; x < png.width; x++) Put(png, x, y, Sea);
    }

    static (Vector2 from, Vector2 way, bool ok) SectionLine(IslandGrowthTrial g, Laid off)
    {
        var trees = off.plants.Where(Tall).ToList();
        float reach = g.reach;
        float best = 0f;
        Vector2 at = Vector2.zero, way = Vector2.up;
        for (float y = -reach + 8f; y < reach; y += 16f)
            for (float x = -reach + 8f; x < reach; x += 16f)
            {
                var p = new Vector2(x, y);
                if (g.Height(p) < 2f || !g.OpenInlandAt(p)) continue;
                for (int b = 0; b < 16; b++)
                {
                    float a = b * Mathf.PI / 8f;
                    var d = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                    var side = new Vector2(d.y, -d.x);
                    int ahead = 0, back = 0;
                    foreach (var t in trees)
                    {
                        var o = t.at - p;
                        float along = Vector2.Dot(o, d), off2 = Mathf.Abs(Vector2.Dot(o, side));
                        if (off2 > 12f) continue;
                        if (along > 0f && along < 100f) ahead++;
                        else if (along < 0f && along > -SectionBack) back++;
                    }
                    if (back > 2) continue;
                    if (ahead > best)
                    {
                        best = ahead;
                        at = p;
                        way = d;
                    }
                }
            }
        return (at - way * SectionBack, way, best > 0);
    }

    static void Section(Isle isle, IslandGrowthTrial g, Laid off, Laid on, Vector2 from, Vector2 way, string path)
    {
        float length = SectionBack + SectionAhead;
        var side = new Vector2(way.y, -way.x);
        int w = Mathf.CeilToInt(length / SectionPixel);
        float low = float.MaxValue, high = float.MinValue;
        for (float s = 0f; s <= length; s += 1f)
        {
            float h = g.Height(from + way * s);
            low = Mathf.Min(low, h);
            high = Mathf.Max(high, h);
        }
        float tallest = off.plants.Where(Tall).Select(p => p.height).DefaultIfEmpty(10f).Max();
        float bottom = Mathf.Max(low, -1f) - 3f, top = high + tallest + 4f;
        int panel = Mathf.CeilToInt((top - bottom) / SectionPixel), strip = 12;
        var png = new E1148Png(w, (panel + strip) * 2 + 6);
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < w; x++) Put(png, x, y, Sky);
        int Y(float h, int y0) => y0 + Mathf.RoundToInt((top - h) / SectionPixel);
        var forest = new bool[w];
        for (int x = 0; x < w; x++) forest[x] = !g.OpenInlandAt(from + way * (x * SectionPixel)) && g.Height(from + way * (x * SectionPixel)) >= 0.9f;
        void Panel(Laid l, int y0)
        {
            var band = l.plants.Where(p => p.role != GrowthRole.Grass && Mathf.Abs(Vector2.Dot(p.at - from, side)) < SectionBand).OrderByDescending(p => Vector2.Dot(p.at - from, side)).ToList();
            foreach (var p in band)
            {
                float s = Vector2.Dot(p.at - from, way);
                if (s < -5f || s > length + 5f) continue;
                float depth = (Vector2.Dot(p.at - from, side) + SectionBand) / (2f * SectionBand);
                Crown(png, s / SectionPixel, Y(p.foot, y0), p.height, SectionPixel, p, Hazed(TreeColour(p), depth * 0.6f));
            }
            var land = new Color(0.42f, 0.36f, 0.28f);
            for (int x = 0; x < w; x++)
            {
                float h = g.Height(from + way * (x * SectionPixel));
                for (int y = Y(h, y0); y < y0 + panel; y++) Put(png, x, y, h < 0f && y >= Y(0f, y0) ? Sea : land);
                var c = forest[x] ? new Color(0.15f, 0.35f, 0.15f) : new Color(0.85f, 0.75f, 0.45f);
                for (int y = y0 + panel; y < y0 + panel + strip; y++) Put(png, x, y, c);
            }
            for (int m = 0; m <= length; m += 10)
                for (int y = y0 + panel; y < y0 + panel + (m % 50 == 0 ? strip : strip / 2); y++) Put(png, Mathf.RoundToInt(m / SectionPixel), y, Color.black);
        }
        Panel(off, 0);
        for (int x = 0; x < w; x++)
            for (int y = panel + strip; y < panel + strip + 6; y++) Put(png, x, y, Color.white);
        Panel(on, panel + strip + 6);
        png.Save(path);
        Console.WriteLine($"  a section {length:0} m long and {SectionBand * 2:0} m wide from ({from.x:0}, {from.y:0}) toward bearing {Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg:0}, 1:1, ticks every 10 m, the bar under it green in the wood and tan on open ground: {path}");
    }

    static void Plan(Isle isle, Laid off, Laid on, Vector2 from, Vector2 way, bool ok, string path)
    {
        float reach = isle.land;
        int n = Mathf.CeilToInt(2f * reach / PlanPixel);
        var png = new E1148Png(n * 2 + 6, n);
        float tallest = off.plants.Where(Tall).Select(p => p.height).DefaultIfEmpty(10f).Max();
        void Panel(Laid l, int x0)
        {
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var q = new Vector2(-reach + (x + 0.5f) * PlanPixel, reach - (y + 0.5f) * PlanPixel);
                    var c = isle.ground.Shape(q, out _, out _, out _) < 0f ? Sea : isle.shape.recipe.biome.Look(MadeGround.GroundOf(isle.ground.GroundAt(q))).colour * 0.9f;
                    Put(png, x0 + x, y, c);
                }
            foreach (var p in l.plants.Where(Tall).OrderBy(p => p.height))
            {
                float t = Mathf.Clamp01(p.height / tallest);
                var c = Color.Lerp(new Color(1f, 0.95f, 0.3f), new Color(0.05f, 0.2f, 0.05f), t);
                int r = Mathf.Max(1, Mathf.RoundToInt(p.height * 0.12f / PlanPixel));
                png.Dot(x0 + Mathf.RoundToInt((p.at.x + reach) / PlanPixel), Mathf.RoundToInt((reach - p.at.y) / PlanPixel), r, c.r, c.g, c.b);
            }
            if (ok)
                for (float s = 0f; s <= SectionBack + SectionAhead; s += 0.5f)
                {
                    var q = from + way * s;
                    Put(png, x0 + Mathf.RoundToInt((q.x + reach) / PlanPixel), Mathf.RoundToInt((reach - q.y) / PlanPixel), new Color(0.9f, 0.1f, 0.1f));
                }
        }
        Panel(off, 0);
        for (int y = 0; y < n; y++)
            for (int x = n; x < n + 6; x++) Put(png, x, y, Color.white);
        Panel(on, n + 6);
        png.Save(path);
        Console.WriteLine($"  from above, {PlanPixel} m a pixel, north up, before left and after right, each canopy tree a dot from pale yellow (short) to dark green (the tallest, {tallest:0} m), the section's line red: {path}");
    }
}
