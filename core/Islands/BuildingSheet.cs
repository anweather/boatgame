// The island tool's sheets of the great cities' buildings (C31): `buildings <city|all> [folder]` draws each of a city's building types from its kit recipe, from the street and from above (its middle-distance block beside it, its inside from above where it has one), a street of its houses no two alike, and its furniture with where one sits or lies, into buildings-<city>.svg (with `all`, also recipes.md: every theme's types, the recipe each is raised from, its parts, triangles and likest other type, and each city's reckoned cost); and prints each type's parts, triangles and footprint and the city's reckoned cost (KitCityCost).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class BuildingSheet
{
    const float Scale = 9f, Gap = 28f, SheetWide = 2000f, TextLine = 13f;

    public static int Run(string[] args)
    {
        string which = args.Length > 1 ? args[1] : "all";
        string folder = args.Length > 2 ? args[2] : ".";
        Directory.CreateDirectory(folder);
        var cities = which == "all" ? KitBuildings.All : new[] { KitBuildings.City(which) };
        if (cities[0] == null)
        {
            Console.Error.WriteLine($"no city {which}: one of {string.Join(", ", KitBuildings.All.Select(c => c.id))}");
            return 1;
        }
        foreach (var c in cities)
        {
            string path = Path.Combine(folder, $"buildings-{c.id}.svg");
            File.WriteAllText(path, Svg(c));
            Console.WriteLine(Table(c));
            Console.WriteLine(Path.GetFullPath(path));
        }
        if (which == "all")
        {
            string kinds = Path.Combine(folder, "furniture-by-kind.svg");
            File.WriteAllText(kinds, ByKind());
            Console.WriteLine(Path.GetFullPath(kinds));
            string recipes = Path.Combine(folder, "recipes.md");
            File.WriteAllText(recipes, Recipes());
            Console.WriteLine(Path.GetFullPath(recipes));
        }
        Console.WriteLine(KitCityCost.Table());
        return 0;
    }

    public static string Recipes()
    {
        var sb = new StringBuilder();
        sb.AppendLine("# Every city's building types and the recipes they are raised from");
        sb.AppendLine();
        sb.AppendLine($"Written by `dotnet run --project core/Islands -c Release -- buildings all <folder>`. A type is raised from a recipe of its own name, or merged into another type of its city that is the same building. Likest: the type of its city's kit most alike in shape (`KitLikeness`, bound {KitLikeness.TypeBound:0.00}).");
        foreach (var theme in CityThemes.All)
        {
            var kit = CityThemes.KitOf(theme);
            var made = kit.types.Select(t => KitBuildings.Make(kit, t, 1)).ToList();
            sb.AppendLine();
            sb.AppendLine($"## {theme.name} (kit `{kit.id}`)");
            sb.AppendLine();
            sb.AppendLine("| Type | Role | Plot (m) | Recipe | Parts | Triangles near | As a block | Likest | What it is |");
            sb.AppendLine("|---|---|---|---|---|---|---|---|---|");
            foreach (var b in theme.buildings)
            {
                var t = kit.Type(b.kit ?? "");
                if (t == null || t.name != b.kit)
                {
                    sb.AppendLine($"| {b.name} | {b.role} | {b.width:0} x {b.depth:0} | {b.kit ?? "none"} (no recipe of that name) | | | | | |");
                    continue;
                }
                var r = KitBuildings.Make(kit.id, t.name, b.width, b.depth, 1);
                var own = KitBuildings.Make(kit, t, 1);
                string likest = "";
                float most = -1f;
                foreach (var o in made)
                {
                    if (o.type == t.name) continue;
                    float l = KitLikeness.Between(own, o);
                    if (l > most) (most, likest) = (l, $"{o.type} {l:0.00}");
                }
                var into = CityThemes.SameAs(theme, b);
                string recipe = b.kit == b.name ? "its own" : into != null ? $"merged into {into.name}" : b.kit;
                sb.AppendLine($"| {b.name} | {b.role} | {b.width:0} x {b.depth:0} | {recipe} | {r.Parts} | {r.NearTriangles} | {r.BlockTriangles} | {likest} | {t.tells} |");
            }
            var extra = kit.types.Where(t => !theme.buildings.Any(b => b.kit == t.name)).Select(t => $"{t.name} ({t.role})");
            sb.AppendLine();
            sb.AppendLine($"The kit's other types, not a theme type: {string.Join(", ", extra)}.");
            var k = KitCityCost.For(kit);
            sb.AppendLine();
            sb.AppendLine($"The whole city reckoned (`KitCityCost`): {k.houses} houses; walking in the market {k.nearTris:N0} triangles (bar {KitCityCost.NearTrisBar:N0}) in {k.nearDraws} draws (bar {KitCityCost.NearDrawsBar}); all as blocks {k.middleTris:N0} (bar {KitCityCost.MiddleTrisBar:N0}); far {k.farTris:N0} (bar {KitCityCost.FarTrisBar:N0}); {(k.Holds ? "holds" : "does not hold")}.");
        }
        return sb.ToString();
    }

    public static string Table(KitCity c)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"{c.title} ({c.biome}): signs' lettering: {c.lettering}");
        sb.AppendLine("| Type | Role | Plot (m) | Parts | Triangles near (outside + inside) | As a block | Footprint (m) | What it is |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|");
        foreach (var t in c.types)
        {
            var r = KitBuildings.Make(c, t, 1);
            r.Footprint(out var lo, out var hi);
            sb.AppendLine($"| {t.name} | {t.role}{(t.open ? ", open" : "")} | {t.frontage:0} x {t.depth:0} | {r.Parts} | {r.NearTriangles} ({r.OutsideTriangles} + {r.InsideTriangles}) | {r.BlockTriangles} | {hi.x - lo.x:0.0} x {hi.z - lo.z:0.0}, {hi.y:0.0} high | {t.tells} |");
        }
        sb.AppendLine();
        sb.AppendLine("| Furniture | Kind | Size (m) | Parts | Triangles | Sit or lie | What it is |");
        sb.AppendLine("|---|---|---|---|---|---|---|");
        foreach (var f in c.furniture)
        {
            var r = KitBuildings.Furniture(c.id, f.name);
            string rest = r.rests.Count == 0 ? "" : string.Join("; ", r.rests.Select(x => $"{(x.lying ? "lie" : "sit")} {x.takes} ({x.pose.ToString().ToLowerInvariant()}, {x.at.y:0.00} m), facing {x.facing:0}"));
            string kind = KitFurnitureFade.Own(c).Contains(f) ? $"{f.Kind} (its own)" : f.Kind;
            sb.AppendLine($"| {f.name} | {kind} | {f.frontage:0.0} x {f.depth:0.0} | {r.Parts} | {r.NearTriangles} | {rest} | {f.tells}{(f.stands.Length > 0 ? " Stands " + f.stands + ". A visitor can " + f.use + "." : "")} |");
        }
        return sb.ToString();
    }

    sealed class Svg2
    {
        public readonly StringBuilder body = new();
        public float y = 60f;
        public void Text(float x, float yy, string s, float size = 11f, string weight = "normal") =>
            body.Append($"<text x=\"{F(x)}\" y=\"{F(yy)}\" font-size=\"{F(size)}\" font-weight=\"{weight}\">{Esc(s)}</text>\n");
        public void Poly(IEnumerable<Vector2> p, string fill, string stroke = "#2a2a2a", float width = 0.6f, float opacity = 1f) =>
            body.Append($"<polygon points=\"{string.Join(" ", p.Select(v => F(v.x) + "," + F(v.y)))}\" fill=\"{fill}\" stroke=\"{stroke}\" stroke-width=\"{F(width)}\" fill-opacity=\"{F(opacity)}\"/>\n");
        public void Rect(float x, float yy, float w, float h, string fill, string stroke) =>
            body.Append($"<rect x=\"{F(x)}\" y=\"{F(yy)}\" width=\"{F(w)}\" height=\"{F(h)}\" fill=\"{fill}\" stroke=\"{stroke}\" stroke-width=\"0.8\"/>\n");
        public void Line(float x0, float y0, float x1, float y1, string stroke, float w = 1f) =>
            body.Append($"<line x1=\"{F(x0)}\" y1=\"{F(y0)}\" x2=\"{F(x1)}\" y2=\"{F(y1)}\" stroke=\"{stroke}\" stroke-width=\"{F(w)}\"/>\n");
        public void Circle(float x, float yy, float r, string fill) =>
            body.Append($"<circle cx=\"{F(x)}\" cy=\"{F(yy)}\" r=\"{F(r)}\" fill=\"{fill}\"/>\n");
    }

    static string F(float v) => v.ToString("0.#", CultureInfo.InvariantCulture);

    static string Esc(string s) => s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    public static Color ColourOf(string look)
    {
        switch (look)
        {
            case CityLooks.Opening: return new Color(0.09f, 0.08f, 0.08f);
            case CityLooks.Rope: return new Color(0.62f, 0.5f, 0.33f);
            case CityLooks.Cloth: return new Color(0.86f, 0.83f, 0.74f);
            case CityLooks.SailLook: return new Color(0.88f, 0.84f, 0.72f);
            case CityLooks.WornPlank: return new Color(0.6f, 0.55f, 0.46f);
            case CityLooks.Tarred: return new Color(0.3f, 0.18f, 0.13f);
            case CityLooks.FreshPlank: return new Color(0.74f, 0.6f, 0.42f);
            case CityLooks.Stone: return new Color(0.62f, 0.6f, 0.56f);
        }
        var l = CityLooks.Of(look);
        return l != null ? l.Colour : new Color(1f, 0f, 1f);
    }

    static string Hex(Color c, float shade = 1f) =>
        "#" + string.Concat(new[] { c.r, c.g, c.b }.Select(v => ((int)Mathf.Clamp(v * shade * 255f, 0f, 255f)).ToString("x2")));

    static List<Vector2> Hull(List<Vector2> p)
    {
        p = p.Distinct().OrderBy(v => v.x).ThenBy(v => v.y).ToList();
        if (p.Count < 3) return p;
        float Cross(Vector2 o, Vector2 a, Vector2 b) => (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);
        var h = new List<Vector2>();
        foreach (var v in p)
        {
            while (h.Count >= 2 && Cross(h[h.Count - 2], h[h.Count - 1], v) <= 0f) h.RemoveAt(h.Count - 1);
            h.Add(v);
        }
        int lower = h.Count + 1;
        for (int i = p.Count - 2; i >= 0; i--)
        {
            var v = p[i];
            while (h.Count >= lower && Cross(h[h.Count - 2], h[h.Count - 1], v) <= 0f) h.RemoveAt(h.Count - 1);
            h.Add(v);
        }
        h.RemoveAt(h.Count - 1);
        return h;
    }

    const string Grey = "#dcdcdc", GreyLine = "#4a4a4a";

    static void Front(Svg2 s, IEnumerable<KitSolid> solids, float ox, float oy, float scale, float age = -1f, bool grey = false)
    {
        foreach (var k in solids.OrderByDescending(k => Depth(k)))
        {
            var pts = Hull(k.Points().Select(p => new Vector2(ox + p.x * scale, oy - p.y * scale)).ToList());
            if (grey)
            {
                s.Poly(pts, Grey, GreyLine, 0.8f);
                continue;
            }
            float shade = k.shape == SolidShape.Box && k.turn.w < 0.999f && Mathf.Abs(k.turn.z) > 0.01f ? 0.88f : 1f;
            if (age >= 0f && (k.look.EndsWith("straw") || k.look.EndsWith("thatch") || k.look.EndsWith("kelp") || k.look.EndsWith("nipa") || k.look.EndsWith("tussock"))) shade *= 1f - 0.09f * age;
            s.Poly(pts, Hex(ColourOf(k.look), shade));
        }
    }

    static float Depth(KitSolid k)
    {
        k.Bounds(out var lo, out _);
        return lo.z;
    }

    static void Plan(Svg2 s, IEnumerable<KitSolid> solids, float ox, float oy, float scale, bool grey = false)
    {
        foreach (var k in solids.OrderBy(k => { k.Bounds(out _, out var hi); return hi.y; }))
        {
            var pts = Hull(k.Points().Select(p => new Vector2(ox + p.x * scale, oy + p.z * scale)).ToList());
            if (grey) s.Poly(pts, Grey, GreyLine, 0.8f);
            else s.Poly(pts, Hex(ColourOf(k.look), 0.95f));
        }
    }

    static float Height(KitRecipe r)
    {
        r.Footprint(out _, out var hi);
        return Mathf.Max(hi.y, 1f);
    }

    static string Svg(KitCity c)
    {
        var s = new Svg2();
        s.Text(24f, 32f, $"{c.title}: its building types and furniture as building kit recipes (C31, its furniture C33)", 20f, "bold");
        s.Text(24f, 50f, $"biome {c.biome}; each type from the street (above) and from above (below, the street at the top); its middle-distance block to the right; an open building's inside from above beside it. 1 m = {Scale} px. Signs: {c.lettering}.", 11f);
        float x = 24f, rowTop = 70f, rowHigh = 0f;
        void Cell(float w, float h, Action<float, float> draw)
        {
            if (x + w > SheetWide - 24f)
            {
                x = 24f;
                rowTop += rowHigh + Gap;
                rowHigh = 0f;
            }
            draw(x, rowTop);
            x += w + Gap;
            rowHigh = Mathf.Max(rowHigh, h);
        }
        foreach (var t in c.types)
        {
            var r = KitBuildings.Make(c, t, 1);
            float high = Height(r);
            float scale = Mathf.Min(Scale, 380f / Mathf.Max(r.depth, r.frontage));
            float fw = r.frontage * scale, ph = r.depth * scale, fh = high * scale;
            float extra = r.inside.Count > 0 ? fw + 16f : 0f;
            float w = Mathf.Max(fw * 2f + 16f + extra, 250f), h = fh + ph + 24f + TextLine * 6f;
            Cell(w, h, (cx, cy) =>
            {
                float ground = cy + fh + 6f;
                s.Line(cx - 4f, ground, cx + fw + 4f, ground, "#6b5b3a", 1.2f);
                Front(s, r.near, cx, ground, scale);
                Front(s, r.block, cx + fw + 16f, ground, scale);
                float py = ground + 12f;
                s.Rect(cx, py, fw, ph, "none", "#999");
                Plan(s, r.near, cx, py, scale);
                s.Rect(cx + fw + 16f, py, fw, ph, "none", "#999");
                Plan(s, r.block, cx + fw + 16f, py, scale);
                if (r.inside.Count > 0)
                {
                    float ix = cx + fw * 2f + 32f;
                    s.Rect(ix, py, fw, ph, "none", "#999");
                    Plan(s, r.near.Where(k => { k.Bounds(out var lo, out _); return lo.y < r.floor + 2.5f; }), ix, py, scale);
                    Plan(s, r.inside, ix, py, scale);
                    foreach (var rest in r.rests) s.Circle(ix + rest.at.x * scale, py + rest.at.z * scale, 2.5f, rest.lying ? "#2255cc" : "#cc3322");
                    s.Text(ix, py - 2f, "inside (red: a seat, blue: a bed)", 9f);
                }
                foreach (var d in r.doors) s.Poly(new[] { new Vector2(cx + d.at.x * scale - 4f, py - 6f), new Vector2(cx + d.at.x * scale + 4f, py - 6f), new Vector2(cx + d.at.x * scale, py - 1f) }, "#cc3322", "none");
                float ty = py + ph + 14f;
                r.Footprint(out var lo, out var hi);
                s.Text(cx, ty, $"{t.name} ({t.role}{(t.open ? ", open" : "")})", 12f, "bold");
                s.Text(cx, ty + TextLine, $"plot {r.frontage:0} x {r.depth:0} m; {r.Parts} parts; {r.NearTriangles} triangles near ({r.InsideTriangles} inside); {r.BlockTriangles} as a block", 10f);
                s.Text(cx, ty + TextLine * 2f, $"footprint {hi.x - lo.x:0.0} x {hi.z - lo.z:0.0} m, {hi.y:0.0} m high{(r.sign.Length > 0 ? "; sign: " + r.sign : "")}", 10f);
                foreach (var (line, k) in Wrap(t.tells, (int)(w / 5.6f)).Select((l, k) => (l, k)).Take(3)) s.Text(cx, ty + TextLine * (3f + k), line, 10f);
            });
        }
        var house = c.types.First(t => t.role == BuildingRole.House);
        var plots = Enumerable.Range(0, 8).Select(i => new Vector2(house.frontage + (i % 3 == 1 ? 1f : 0f), house.depth)).ToList();
        var street = KitBuildings.Street(c.id, house.name, plots, 5);
        float sw = plots.Sum(p => p.x) * Scale;
        float sh = street.Max(Height) * Scale;
        Cell(sw + 40f, sh + 40f + TextLine * 4f, (cx, cy) =>
        {
            float ground = cy + sh + 6f, ox = cx;
            s.Line(cx, ground, cx + sw, ground, "#6b5b3a", 1.2f);
            foreach (var r in street)
            {
                Front(s, r.near, ox, ground, Scale, r.variant.age);
                ox += r.frontage * Scale;
            }
            s.Text(cx, ground + 16f, $"a street of eight houses from one seed: no two the same ({string.Join("; ", street.Take(2).Select(r => r.variant.ToString()))} ...)", 10f);
        });
        foreach (bool grey in new[] { false, true })
        {
            x = 24f;
            rowTop += rowHigh + Gap * 2f;
            rowHigh = 0f;
            s.Text(24f, rowTop - 8f, grey
                ? "the same furniture in plain grey outline, its looks taken away, to judge its shape alone"
                : "furniture, from the front and from above (red: where one sits, blue: where one lies; the stroke the way one faces); its kind, and * for a piece no other city has", 13f, "bold");
            foreach (var f in c.furniture)
                Piece(s, c, f, grey, Cell);
        }
        float total = rowTop + rowHigh + 40f;
        var head = $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(SheetWide)}\" height=\"{F(total)}\" viewBox=\"0 0 {F(SheetWide)} {F(total)}\" font-family=\"sans-serif\">\n<rect width=\"100%\" height=\"100%\" fill=\"#f4f1ea\"/>\n";
        return head + s.body + "</svg>\n";
    }

    const float PieceScale = 50f;

    static void Piece(Svg2 s, KitCity c, KitType f, bool grey, Action<float, float, Action<float, float>> cell)
    {
        var r = KitBuildings.Furniture(c.id, f.name);
        const float fs = PieceScale;
        float high = Height(r);
        float fw = Mathf.Max(r.frontage * fs, 60f);
        bool own = KitFurnitureFade.Own(c).Contains(f);
        cell(Mathf.Max(fw, 150f), high * fs + r.depth * fs + 30f + TextLine * (grey ? 2f : 4f), (cx, cy) =>
        {
            float ground = cy + high * fs + 4f;
            s.Line(cx, ground, cx + r.frontage * fs, ground, "#6b5b3a");
            Front(s, r.near, cx, ground, fs, -1f, grey);
            float py = ground + 8f;
            Plan(s, r.near, cx, py, fs, grey);
            foreach (var rest in r.rests)
            {
                var p = new Vector2(cx + rest.at.x * fs, py + rest.at.z * fs);
                s.Circle(p.x, p.y, 4f, rest.lying ? "#2255cc" : "#cc3322");
                var way = rest.Way;
                s.Line(p.x, p.y, p.x + way.x * 14f, p.y + way.z * 14f, rest.lying ? "#2255cc" : "#cc3322", 1.6f);
            }
            float ty = py + r.depth * fs + 14f;
            s.Text(cx, ty, $"{f.name}{(own ? " *" : "")}", 11f, "bold");
            s.Text(cx, ty + TextLine, $"{f.Kind}; {r.Parts} parts, {r.NearTriangles} triangles{(r.rests.Count > 0 ? "; " + string.Join(", ", r.rests.Select(x => x.pose.ToString().ToLowerInvariant()).Distinct()) : "")}", 9.5f);
            if (grey) return;
            foreach (var (line, k) in Wrap(f.tells, 30).Select((l, k) => (l, k)).Take(2)) s.Text(cx, ty + TextLine * (2f + k), line, 9.5f);
        });
    }

    public static string ByKind()
    {
        var s = new Svg2();
        s.Text(24f, 32f, "the nine cities' furniture by kind, in plain grey outline (C33): each row one kind, each city's piece from the front and from above", 18f, "bold");
        float rowTop = 70f;
        foreach (var kind in FurnitureKind.Common)
        {
            float x = 24f, rowHigh = 0f;
            s.Text(24f, rowTop - 6f, kind, 13f, "bold");
            foreach (var c in KitBuildings.All)
                foreach (var f in c.furniture.Where(f => f.Kind == kind))
                {
                    var r = KitBuildings.Furniture(c.id, f.name);
                    const float fs = 40f;
                    float high = Height(r), w = Mathf.Max(r.frontage * fs, 90f) + Gap;
                    if (x + w > SheetWide * 1.4f) { x = 24f; rowTop += rowHigh + Gap; rowHigh = 0f; }
                    float ground = rowTop + high * fs + 4f;
                    Front(s, r.near, x, ground, fs, -1f, true);
                    Plan(s, r.near, x, ground + 8f, fs, true);
                    s.Text(x, ground + 8f + r.depth * fs + 12f, $"{c.id}: {f.name}", 9.5f);
                    rowHigh = Mathf.Max(rowHigh, high * fs + r.depth * fs + 30f);
                    x += w;
                }
            rowTop += rowHigh + Gap * 2f;
        }
        float total = rowTop + 20f, wide = SheetWide * 1.4f + 200f;
        return $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{F(wide)}\" height=\"{F(total)}\" viewBox=\"0 0 {F(wide)} {F(total)}\" font-family=\"sans-serif\">\n<rect width=\"100%\" height=\"100%\" fill=\"#f4f1ea\"/>\n" + s.body + "</svg>\n";
    }

    static IEnumerable<string> Wrap(string text, int width)
    {
        var line = new StringBuilder();
        foreach (var word in text.Split(' '))
        {
            if (line.Length + word.Length + 1 > width && line.Length > 0)
            {
                yield return line.ToString();
                line.Clear();
            }
            if (line.Length > 0) line.Append(' ');
            line.Append(word);
        }
        if (line.Length > 0) yield return line.ToString();
    }
}
