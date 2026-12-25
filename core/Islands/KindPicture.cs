// The island tool's `kind <city> "<type>" [--furniture] [--doors] [--variants a,b,c,d] [--afar 100] <folder>` (T112): a city kind's recipe pictured with no Unity, its four variations (the four tools/measure/city/kit.mjs lays) side by side from the street, a corner and afar and each close, on a pad beside a 1.8 m post, by KitRaster; one sheet PNG, the separate pictures, and each variation's facts as markdown and JSON; with --doors, its door leaves instead (DoorPicture, C62).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using UnityEngine;

public static class KindPicture
{
    public const int Variations = 4;
    public const float RowGap = 3f, PostHigh = 1.8f, PostThick = 0.15f, EyeHigh = 1.7f, Fov = 60f, ScreenRows = 1080f;
    public const int PanelWide = 640, PanelHigh = 400, CloseWide = 480, Margin = 8, AfarMagnify = 2;
    public static readonly Color PadColour = new Color(0.47f, 0.45f, 0.41f), PostColour = new Color(0.78f, 0.16f, 0.12f), Rule = new Color(0.2f, 0.2f, 0.2f);
    static readonly Vector3 CornerWay = new Vector3(-0.62f, 0.38f, -0.72f).normalized, StreetWay = new Vector3(0f, 0.06f, -1f).normalized, AfarWay = new Vector3(-0.62f, 0f, -0.72f).normalized;

    public sealed class Facts
    {
        public int n, seed, variant;
        public string what = "";
        public float plotFrontage, plotDepth, width, depth, height;
        public List<DoorFact> doors = new();
        public SortedDictionary<string, int> partsByLook = new(), solidsByLook = new();
        public int triangles, trianglesReckoned, insideTriangles;
        public string shape = "";

        public string Key() => $"{width:0.00}|{depth:0.00}|{height:0.00}|{string.Join(";", doors.Select(d => d.Key()))}|{string.Join(";", partsByLook.Select(p => p.Key + p.Value))}|{triangles}|{shape}";
    }

    public sealed class DoorFact
    {
        public float x, z, y, wide, high;
        public string Key() => $"{x:0.00},{z:0.00},{y:0.00},{wide:0.00},{high:0.00}";
    }

    public static int Run(string[] args)
    {
        var watch = Stopwatch.StartNew();
        var rest = args.Skip(1).ToList();
        bool furniture = Take(rest, "--furniture");
        bool doors = Take(rest, "--doors");
        string variants = Value(rest, "--variants");
        string afarText = Value(rest, "--afar");
        if (rest.Count < 3)
        {
            Console.Error.WriteLine("kind <city> \"<type>\" [--furniture] [--doors] [--variants a,b,c,d] [--afar 100] <folder>");
            return 1;
        }
        string cityName = rest[0], kindName = rest[1], folder = rest[2];
        var city = KitBuildings.City(cityName);
        if (city == null)
        {
            Console.Error.WriteLine($"no city {cityName}: one of {string.Join(", ", KitBuildings.All.Select(c => c.id))}");
            return 1;
        }
        var chosen = variants?.Split(',').Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();
        var recipes = furniture ? One(city, kindName) : Laid(city, kindName, chosen);
        if (recipes.Count == 0)
        {
            var names = furniture ? city.furniture.Select(f => f.name) : city.types.Select(t => t.name);
            Console.Error.WriteLine($"no {(furniture ? "piece" : "type")} {kindName} in {city.id}: one of {string.Join(", ", names)}");
            return 1;
        }
        if (doors) return DoorPicture.Run(city, kindName, recipes, folder);
        float afar = afarText != null ? float.Parse(afarText, CultureInfo.InvariantCulture) : 100f;
        Directory.CreateDirectory(folder);
        string stem = Path.Combine(folder, $"{city.id}-{Safe(kindName)}");
        var facts = recipes.Select((r, i) => FactsOf(r, i + 1)).ToList();
        var sheet = Sheet(recipes, afar, stem);
        sheet.Save(stem + ".png");
        float seconds = (float)watch.Elapsed.TotalSeconds;
        string md = Table(city, kindName, furniture, facts, afar, seconds);
        File.WriteAllText(stem + ".md", md);
        File.WriteAllText(stem + ".json", JsonSerializer.Serialize(new { city = city.id, kind = kindName, furniture, afar, seconds = Math.Round(seconds, 2), variations = facts }, new JsonSerializerOptions { WriteIndented = true, IncludeFields = true }));
        Console.WriteLine(md);
        Console.WriteLine(Path.GetFullPath(stem + ".png"));
        return 0;
    }

    static bool Take(List<string> a, string flag) => a.Remove(flag);

    static string Value(List<string> a, string flag)
    {
        int i = a.IndexOf(flag);
        if (i < 0 || i + 1 >= a.Count) return null;
        string v = a[i + 1];
        a.RemoveRange(i, 2);
        return v;
    }

    public static string Safe(string n) => string.Join("-", n.ToLowerInvariant().Split(n.Where(ch => !char.IsLetterOrDigit(ch)).Distinct().ToArray(), StringSplitOptions.RemoveEmptyEntries));

    public static List<KitRecipe> Laid(KitCity city, string type, int[] variants = null)
    {
        var list = new List<KitRecipe>();
        var t = Array.Find(city.types, k => k.name == type) ?? KitBuildings.HinterlandKind(city.id, type);
        if (t == null) return list;
        for (int v = 0; v < Variations; v++)
            list.Add(KitBuildings.Make(city, t, 1 + v, variants != null && v < variants.Length ? variants[v] : v));
        return list;
    }

    public static List<KitRecipe> One(KitCity city, string piece)
    {
        if (city.id == "bone" && (piece == BoneWall.TowerName || piece == BoneWall.TurretName || piece == BoneWall.WatchtowerName))
            return Enumerable.Range(1, Variations).Select(seed => BoneWall.Make(piece, 0f, seed)).ToList();
        if (city.Piece(piece) is { varied: true }) return Enumerable.Range(0, Variations).Select(seed => KitBuildings.Furniture(city.id, piece, seed)).ToList();
        var r = KitBuildings.Furniture(city.id, piece) ?? (city.id == "bone" ? BoneWall.Make(piece) : null);
        return r == null ? new List<KitRecipe>() : new List<KitRecipe> { r };
    }

    public static Facts FactsOf(KitRecipe r, int n)
    {
        var f = new Facts { n = n, seed = r.seed, variant = r.variant.Index, what = r.role == BuildingRole.Furniture ? "furniture" : r.variant.ToString(), plotFrontage = r.frontage, plotDepth = r.depth };
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = -lo;
        var parts = new Dictionary<string, HashSet<int>>();
        foreach (var s in r.near)
        {
            s.Bounds(out var a, out var b);
            lo = Vector3.Min(lo, a);
            hi = Vector3.Max(hi, b);
            if (!parts.TryGetValue(s.look, out var set)) parts[s.look] = set = new HashSet<int>();
            set.Add(s.part);
            f.solidsByLook[s.look] = f.solidsByLook.TryGetValue(s.look, out int c) ? c + 1 : 1;
        }
        foreach (var p in parts) f.partsByLook[p.Key] = p.Value.Count;
        if (r.near.Count > 0)
        {
            f.width = Round(hi.x - lo.x);
            f.depth = Round(hi.z - lo.z);
            f.height = Round(hi.y);
        }
        foreach (var d in r.doors) f.doors.Add(new DoorFact { x = Round(d.at.x), z = Round(d.at.z), y = Round(d.at.y), wide = Round(d.wide), high = Round(d.high) });
        var mesh = KitMesh.Of(r);
        f.triangles = mesh.Triangles;
        f.trianglesReckoned = r.NearTriangles;
        f.insideTriangles = r.InsideTriangles;
        f.shape = Fingerprint(mesh);
        return f;
    }

    static float Round(float v) => Mathf.Round(v * 100f) / 100f;

    public static string Fingerprint(KitMesh mesh)
    {
        ulong hash = 14695981039346656037UL;
        void Mix(long v)
        {
            for (int i = 0; i < 8; i++)
            {
                hash ^= (ulong)((v >> (i * 8)) & 0xFF);
                hash *= 1099511628211UL;
            }
        }
        foreach (var skin in mesh.skins.OrderBy(k => k.look, StringComparer.Ordinal))
        {
            foreach (char ch in skin.look) Mix(ch);
            foreach (var v in skin.vertices)
            {
                Mix((long)Mathf.Round(v.x * 100f));
                Mix((long)Mathf.Round(v.y * 100f));
                Mix((long)Mathf.Round(v.z * 100f));
            }
        }
        return hash.ToString("x16");
    }

    public sealed class Row
    {
        public readonly KitMesh mesh = new();
        public readonly List<(float x, KitRecipe r)> laid = new();
        public float wide, deep, high;
    }

    public static Row Lay(IReadOnlyList<KitRecipe> recipes)
    {
        var row = new Row();
        float x = 0f;
        foreach (var r in recipes)
        {
            row.mesh.Add(r, new Vector3(x, 0f, 0f), Quaternion.identity);
            row.laid.Add((x, r));
            x += r.frontage + RowGap;
            row.deep = Mathf.Max(row.deep, r.depth);
            r.Footprint(out _, out var hi);
            row.high = Mathf.Max(row.high, hi.y);
        }
        row.wide = x - RowGap;
        return row;
    }

    static void Ground(KitRaster k, float x0, float x1, float deep)
    {
        k.Box(new Vector3(x0 - 3f, -0.2f, -4f), new Vector3(x1 + 3f, 0f, deep + 3f), PadColour, 2);
    }

    static void Post(KitRaster k, float x)
    {
        k.Box(new Vector3(x - 1f - PostThick, 0f, -0.8f - PostThick), new Vector3(x - 1f, PostHigh, -0.8f), PostColour, 3);
    }

    public static KitRaster View(KitMesh mesh, float x0, float x1, float deep, float high, IEnumerable<float> posts, Vector3 way, int wide, int tall)
    {
        var lo = new Vector3(x0 - 1.2f, 0f, -0.9f);
        var hi = new Vector3(x1, Mathf.Max(high, PostHigh), deep);
        var mid = (lo + hi) * 0.5f;
        var eye = mid + way * Fit(lo, hi, mid, way, wide, tall);
        var k = new KitRaster(wide, tall);
        k.Look(eye, mid, Fov);
        Ground(k, x0, x1, deep);
        foreach (var p in posts) Post(k, p);
        k.Draw(mesh, KitMesh.ColourOf, 1);
        return k;
    }

    public const float Fill = 0.9f;

    public static float Fit(Vector3 lo, Vector3 hi, Vector3 mid, Vector3 way, int wide, int tall)
    {
        var forward = -way;
        var right = Vector3.Cross(Vector3.up, forward).normalized;
        var up = Vector3.Cross(forward, right);
        float tanV = Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad) * Fill, tanH = tanV * wide / tall;
        float dist = 0f;
        for (int i = 0; i < 8; i++)
        {
            var c = new Vector3((i & 1) == 0 ? lo.x : hi.x, (i & 2) == 0 ? lo.y : hi.y, (i & 4) == 0 ? lo.z : hi.z) - mid;
            float along = Vector3.Dot(c, forward);
            dist = Mathf.Max(dist, Mathf.Abs(Vector3.Dot(c, right)) / tanH - along, Mathf.Abs(Vector3.Dot(c, up)) / tanV - along);
        }
        return dist;
    }

    public static KitRaster Afar(KitMesh mesh, float x0, float x1, float deep, float high, IEnumerable<float> posts, float metres, int wide, int tall)
    {
        var k = new KitRaster(wide, tall);
        var mid = new Vector3((x0 + x1) * 0.5f, high * 0.4f, deep * 0.5f);
        var eye = mid + AfarWay * metres;
        eye.y = EyeHigh;
        k.LookWithFocal(eye, mid, ScreenRows * 0.5f / Mathf.Tan(Fov * 0.5f * Mathf.Deg2Rad));
        Ground(k, x0, x1, deep);
        foreach (var p in posts) Post(k, p);
        k.Draw(mesh, KitMesh.ColourOf, 1);
        return k;
    }

    public static KitRaster Close(KitRecipe r, int wide, int tall)
    {
        r.Footprint(out _, out var hi);
        return View(KitMesh.Of(r), 0f, r.frontage, r.depth, hi.y, new[] { 0f }, CornerWay, wide, tall);
    }

    static Picture Sheet(IReadOnlyList<KitRecipe> recipes, float afar, string stem)
    {
        var row = Lay(recipes);
        var posts = row.laid.Select(l => l.x).ToList();
        var street = View(row.mesh, 0f, row.wide, row.deep, row.high, posts, StreetWay, PanelWide, PanelHigh);
        var corner = View(row.mesh, 0f, row.wide, row.deep, row.high, posts, CornerWay, PanelWide, PanelHigh);
        var far = Afar(row.mesh, 0f, row.wide, row.deep, row.high, posts, afar, PanelWide / AfarMagnify, PanelHigh / AfarMagnify);
        street.Picture().Save(stem + "-street.png");
        corner.Picture().Save(stem + "-corner.png");
        var farPic = new Picture(PanelWide, PanelHigh);
        far.Into(farPic, 0, 0, AfarMagnify);
        farPic.Save(stem + "-afar.png");
        int closes = recipes.Count;
        int sheetWide = PanelWide * 3 + Margin * 4;
        int closeWide = Mathf.Min(CloseWide * 2, (sheetWide - Margin * (closes + 1)) / closes);
        int sheetHigh = PanelHigh * 2 + Margin * 3;
        var sheet = new Picture(sheetWide, sheetHigh);
        for (int y = 0; y < sheetHigh; y++)
            for (int x = 0; x < sheetWide; x++) sheet.Set(x, y, Rule.r, Rule.g, Rule.b);
        street.Into(sheet, Margin, Margin, 1);
        corner.Into(sheet, Margin * 2 + PanelWide, Margin, 1);
        far.Into(sheet, Margin * 3 + PanelWide * 2, Margin, AfarMagnify);
        for (int i = 0; i < closes; i++)
        {
            var c = Close(recipes[i], closeWide, PanelHigh);
            c.Picture().Save($"{stem}-{i + 1}.png");
            int ox = Margin + i * (closeWide + Margin), oy = Margin * 2 + PanelHigh;
            c.Into(sheet, ox, oy, 1);
            sheet.Number(ox + 6, oy + 6, i + 1, 4);
        }
        return sheet;
    }

    static string F(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public static string Table(KitCity city, string kind, bool furniture, List<Facts> facts, float afar, float seconds)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"# {city.id}: {kind}");
        sb.AppendLine();
        sb.AppendLine($"Written by `dotnet run --project core/Islands -c Release -- kind {city.id} \"{kind}\"{(furniture ? " --furniture" : "")} <folder>` in {seconds.ToString("0.00", CultureInfo.InvariantCulture)} s (the run, its build apart). " +
            (furniture ? "The piece alone." : $"The four variations kit.mjs lays (seed 1 + n, variation index n), left to right.") +
            $" The sheet: from the street, from a corner, from {F(afar)} m at a 1080-row screen's {Fov:0} degrees (each pixel drawn {AfarMagnify} x {AfarMagnify}); below, each close. The red post is {F(PostHigh)} m.");
        sb.AppendLine();
        sb.AppendLine("| # | Seed | Variation | Plot (m) | Built w x d, high (m) | Door: middle x, z; wide x high (m) | Triangles (reckoned, inside) | Shape |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|");
        foreach (var f in facts)
        {
            string doors = f.doors.Count == 0 ? "none" : string.Join("; ", f.doors.Select(d => $"{F(d.x)}, {F(d.z)}; {F(d.wide)} x {F(d.high)}"));
            sb.AppendLine($"| {f.n} | {f.seed} | {f.variant}: {f.what} | {F(f.plotFrontage)} x {F(f.plotDepth)} | {F(f.width)} x {F(f.depth)}, {F(f.height)} | {doors} | {f.triangles} ({f.trianglesReckoned}, {f.insideTriangles}) | `{f.shape[..8]}` |");
        }
        sb.AppendLine();
        var looks = facts.SelectMany(f => f.partsByLook.Keys).Distinct().OrderBy(l => l, StringComparer.Ordinal).ToList();
        sb.AppendLine("Parts (solids) by look:");
        sb.AppendLine();
        sb.AppendLine("| Look | Colour | " + string.Join(" | ", facts.Select(f => $"#{f.n}")) + " |");
        sb.AppendLine("|---|---|" + string.Concat(facts.Select(_ => "---|")));
        foreach (var l in looks)
        {
            var c = KitMesh.ColourOf(l);
            string hex = "#" + string.Concat(new[] { c.r, c.g, c.b }.Select(v => ((int)Mathf.Clamp(v * 255f, 0f, 255f)).ToString("x2")));
            sb.AppendLine($"| {l} | {hex} | " + string.Join(" | ", facts.Select(f => f.partsByLook.TryGetValue(l, out int p) ? $"{p} ({f.solidsByLook[l]})" : "")) + " |");
        }
        int distinct = facts.Select(f => f.Key()).Distinct().Count();
        sb.AppendLine();
        sb.AppendLine(facts.Count == 1 ? "One piece." : distinct == 1 ? $"All {facts.Count} are one shape." : $"{distinct} shapes of {facts.Count}.");
        return sb.ToString();
    }
}
