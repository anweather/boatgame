// The island tool's `hinterland [seed:which ...] [--png <folder>]` and `neck <png> ...` (C95): each great city before its island was grown (the island as IslandLayout places it) and after (as WorldSites.Make leaves it, CityIslands), its built extent, its island's land and the share, and the hinterland planned on each (Hinterland: its land uses by area, its villages, farmsteads and fishing hamlets and the roads to them); by default seed 1's five and the four bone cities of the city tests; --png draws each island from above before and after at one scale, its land uses in colour; each island's neck (IslandNeck) before and after; `neck` measures it on pictures this tool drew (land is what is not drawn as sea).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class HinterlandTool
{
    public const float Metre = 4f, NeckStep = 8f;

    public static readonly (int seed, string which)[] Chosen = { (1, "1"), (1, "2"), (1, "3"), (1, "4"), (1, "5"), (3, "bone"), (9, "bone"), (13, "bone"), (15, "bone") };

    public static int Run(string[] args)
    {
        string png = null;
        var rest = new List<string>();
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png" && k + 1 < args.Length) png = args[++k];
            else rest.Add(args[k]);
        }
        var chosen = rest.Count > 0 ? rest.Select(x => (int.Parse(x.Split(':')[0]), x.Split(':')[1])).ToArray() : Chosen;
        Console.WriteLine("| city | seed | kind | biome | island before | island after | city ha before | land ha before | share before | city ha after | land ha after | share after |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|---|---|---|---|");
        var lines = new List<string>();
        foreach (var (seed, which) in chosen)
        {
            var placed = IslandLayout.All(seed, Horizon.Avoid(seed));
            var ws = WorldSites.Make(seed, placed);
            int key = int.TryParse(which, out int n) ? ws.cityKeys[n - 1] : ws.cityKeys.First(k => ws.ThemeOf(k).id == which);
            var after = placed.First(x => x.key == key);
            var before = IslandLayout.All(seed, Horizon.Avoid(seed)).First(x => x.key == key);
            var order = ws.OrderOf(after);
            var (s0, p0) = IslandsKeptInTheCore.Settled(seed, before, SiteGrant.City, order);
            var (s1, p1) = IslandsKeptInTheCore.Settled(seed, after, SiteGrant.City, order);
            var e0 = CityExtent.Of(s0, p0.city);
            var e1 = CityExtent.Of(s1, p1.city);
            string name = ws.NameOf(key);
            Console.WriteLine($"| {name} | {seed} | {order.theme.id} | {after.recipe.biome.id} | {Island(before.recipe)} | {Island(after.recipe)} | {Ha(e0.city)} | {Ha(e0.land)} | {e0.Share:0.00} | {Ha(e1.city)} | {Ha(e1.land)} | {e1.Share:0.00} |");
            var h0 = Hinterland.Plan(s0, p0);
            var h1 = Hinterland.Plan(s1, p1);
            lines.Add($"{name} before: {Uses(h0)}");
            lines.Add($"{name} after: {Uses(h1)}");
            lines.Add($"{name}: {h1.shares.why}");
            lines.Add($"{name}: {Kept(s0, s1, p0.city)}");
            lines.Add($"{name}: the neck before {IslandNeck.Of(s0, NeckStep)}; after {IslandNeck.Of(s1, NeckStep)}");
            lines.Add($"{name}: its quay's end {World.Distance(after.centre + p0.city.quayEnd, World.HomeCentre) / 1000f:0.00} km from home before, {World.Distance(after.centre + p1.city.quayEnd, World.HomeCentre) / 1000f:0.00} km after; moved {(p1.city.quayEnd - p0.city.quayEnd).magnitude:0} m; the island's land reaches {before.recipe.LandReach:0} m before, {after.recipe.LandReach:0} m after");
            if (png != null)
            {
                Directory.CreateDirectory(png);
                float half = Mathf.Max(s0.recipe.Reach, s1.recipe.Reach);
                Draw(s0, p0.city, h0, half, Path.Combine(png, $"{name.ToLowerInvariant()}-before.png"));
                Draw(s1, p1.city, h1, half, Path.Combine(png, $"{name.ToLowerInvariant()}-after.png"));
            }
        }
        Console.WriteLine();
        foreach (var l in lines) Console.WriteLine(l);
        return 0;
    }

    public static int Neck(string[] args)
    {
        for (int k = 1; k < args.Length; k++)
        {
            var (w, h, rgb) = Read(args[k]);
            var cells = new List<Vector2>();
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = (y * w + x) * 3;
                    if (rgb[i + 2] - rgb[i] <= SeaBlueOverRed) cells.Add(new Vector2(x * Metre, -y * Metre));
                }
            var n = IslandNeck.Of(cells, Metre);
            Console.WriteLine($"{Path.GetFileName(args[k])}: land {n.land / 10000f:0.0} ha, {n}");
        }
        return 0;
    }

    public const int SeaBlueOverRed = 50;

    static (int w, int h, byte[] rgb) Read(string path)
    {
        var bytes = File.ReadAllBytes(path);
        int at = 8, w = 0, h = 0;
        var data = new MemoryStream();
        while (at < bytes.Length)
        {
            int len = (bytes[at] << 24) | (bytes[at + 1] << 16) | (bytes[at + 2] << 8) | bytes[at + 3];
            string type = System.Text.Encoding.ASCII.GetString(bytes, at + 4, 4);
            if (type == "IHDR")
            {
                w = (bytes[at + 8] << 24) | (bytes[at + 9] << 16) | (bytes[at + 10] << 8) | bytes[at + 11];
                h = (bytes[at + 12] << 24) | (bytes[at + 13] << 16) | (bytes[at + 14] << 8) | bytes[at + 15];
            }
            if (type == "IDAT") data.Write(bytes, at + 8, len);
            at += 12 + len;
        }
        data.Position = 0;
        var raw = new MemoryStream();
        using (var z = new System.IO.Compression.ZLibStream(data, System.IO.Compression.CompressionMode.Decompress)) z.CopyTo(raw);
        var r = raw.ToArray();
        var rgb = new byte[w * h * 3];
        for (int y = 0; y < h; y++)
        {
            if (r[y * (w * 3 + 1)] != 0) throw new InvalidDataException($"{path}: a row filtered, not drawn by this tool");
            Array.Copy(r, y * (w * 3 + 1) + 1, rgb, y * w * 3, w * 3);
        }
        return (w, h, rgb);
    }

    public static string Kept(IslandShape before, IslandShape after, CityPlan plan)
    {
        int cells = 0, moved = 0;
        float most = 0f;
        foreach (var c in CityExtent.Cells(before, plan))
        {
            var p = CityExtent.Centre(c);
            float d = Mathf.Abs(after.Height(p) - before.Height(p));
            cells++;
            if (d > 0f) moved++;
            most = Mathf.Max(most, d);
        }
        return $"the city's ground: {moved} of {cells} cells moved (at most {most:0.00} m); the grown land {(after.recipe.Grown ? $"{after.recipe.GrownLand().form}, {after.recipe.grownRadius:0} m in radius, its middle {after.recipe.GrownAt.magnitude:0} m from the island's, held down {-after.recipe.keepFrom:0} m out along the harbour's facing" : "none")}";
    }

    static string Island(IslandRecipe r) => r.Grown ? $"{r.scale} {r.radius:0} m and grown {r.grownRadius:0} m" : $"{r.scale} {r.radius:0} m";

    static string Ha(float m2) => $"{m2 / 10000f:0.0}";

    static string Uses(Hinterland h) =>
        $"hinterland {Ha(h.Hinter)} ha of {Ha(h.land)}: " + string.Join(", ", h.areas.Where(a => a.Key != HinterlandUse.City).OrderBy(a => a.Key).Select(a => $"{a.Key} {Ha(a.Value)}"))
        + $"; villages {h.Count(HinterlandPlaceKind.Village)}, farmsteads {h.Count(HinterlandPlaceKind.Farmstead)}, fishing hamlets {h.Count(HinterlandPlaceKind.Hamlet)}; roads {h.places.Count(x => x.road != null)} of {h.places.Count} ({h.places.Where(x => x.road != null).Sum(x => x.road.Length) / 1000f:0.0} km)";

    public static Color ColourOf(HinterlandUse use) => use switch
    {
        HinterlandUse.City => new Color(0.55f, 0.55f, 0.58f),
        HinterlandUse.Gardens => new Color(0.62f, 0.78f, 0.36f),
        HinterlandUse.Farmland => new Color(0.86f, 0.74f, 0.32f),
        HinterlandUse.Pasture => new Color(0.42f, 0.66f, 0.30f),
        HinterlandUse.Woods => new Color(0.13f, 0.38f, 0.16f),
        HinterlandUse.Quarry => new Color(0.80f, 0.72f, 0.62f),
        HinterlandUse.Mine => new Color(0.48f, 0.22f, 0.16f),
        HinterlandUse.Pans => new Color(0.96f, 0.96f, 0.94f),
        HinterlandUse.Wrack => new Color(0.40f, 0.36f, 0.16f),
        HinterlandUse.CapFields => new Color(0.62f, 0.36f, 0.66f),
        HinterlandUse.BirdCliffs => new Color(0.86f, 0.86f, 0.80f),
        _ => new Color(0.56f, 0.52f, 0.44f),
    };

    static void Draw(IslandShape shape, CityPlan plan, Hinterland h, float half, string path)
    {
        int size = Mathf.CeilToInt(2f * half / Metre);
        var pic = new Picture(size, size);
        Vector2 World(int x, int y) => new Vector2(-half + x * Metre, half - y * Metre);
        (int x, int y) Pixel(Vector2 p) => (Mathf.RoundToInt((p.x + half) / Metre), Mathf.RoundToInt((half - p.y) / Metre));
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var p = World(x, y);
                float ht = shape.Height(p);
                if (ht <= 0f)
                {
                    float d = Mathf.Clamp01(-ht / 30f);
                    pic.Set(x, y, Mathf.Lerp(0.45f, 0.08f, d), Mathf.Lerp(0.70f, 0.22f, d), Mathf.Lerp(0.82f, 0.42f, d));
                    continue;
                }
                var c = ColourOf(h.UseAt(p));
                if (h.UseAt(p) == HinterlandUse.Wild) c = Color.Lerp(c, shape.recipe.biome.Look(shape.GroundAt(p, Metre)).colour, 0.5f);
                float shade = Mathf.Clamp(1f + (shape.Height(p + new Vector2(-Metre, Metre)) - ht) * 0.12f, 0.6f, 1.3f);
                pic.Set(x, y, c.r * shade, c.g * shade, c.b * shade);
            }
        void Mark(Vector2 p, int r, Color c)
        {
            var (x, y) = Pixel(p);
            pic.Dot(x, y, r, c.r, c.g, c.b);
        }
        foreach (var s in plan.streets)
            if (s.way != null)
                foreach (var q in s.way.points) Mark(new Vector2(q.x, q.z), 0, new Color(0.2f, 0.2f, 0.22f));
        foreach (var p in plan.plots) Mark(p.at, 1, new Color(0.35f, 0.32f, 0.3f));
        foreach (var place in h.places)
            if (place.road != null)
                for (int k = 0; k + 1 < place.road.points.Count; k++)
                {
                    var a = new Vector2(place.road.points[k].x, place.road.points[k].z);
                    var b = new Vector2(place.road.points[k + 1].x, place.road.points[k + 1].z);
                    int m = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Metre));
                    for (int t = 0; t <= m; t++) Mark(Vector2.Lerp(a, b, t / (float)m), place.kind == HinterlandPlaceKind.Village ? 1 : 0, new Color(0.62f, 0.36f, 0.12f));
                }
        foreach (var g in HinterlandMaker.Gates(plan)) Mark(g, 4, new Color(1f, 0.85f, 0.1f));
        foreach (var place in h.places)
            Mark(place.at, place.kind == HinterlandPlaceKind.Village ? 7 : place.kind == HinterlandPlaceKind.Hamlet ? 5 : 4, place.kind == HinterlandPlaceKind.Village ? new Color(0.85f, 0.1f, 0.1f) : place.kind == HinterlandPlaceKind.Hamlet ? new Color(0.1f, 0.25f, 0.85f) : new Color(1f, 0.5f, 0.05f));
        pic.Save(path);
    }
}
