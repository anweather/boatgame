// The island tool's `kind <city> "<type>" --doors <folder>` (C62): a kind's door leaves pictured in their doorways with no Unity, the four variations kit.mjs lays one a row: from the street shut (its latch cord out: unlocked), shut and barred (locked, nobody in), open, and open from inside its room looking out (a store only barred, from the street and its corner); each leaf's recipe alone (its stuff, from its street face and its back) on a strip below; one sheet PNG and each variation's leaves (stuff, jamb, swing, how far it opens) as markdown.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class DoorPicture
{
    public const int Wide = 360, High = 300, Margin = 8, LeafWide = 220;
    public const float EyeHigh = 1.5f, Before = 3f, AimHigh = 1f, Fov = 60f, InsideBack = 0.25f, Inside = 2.6f;
    static readonly string[] Columns = { "shut, unlocked", "shut, barred", "open", "open, from inside" };
    static readonly string[] StoreColumns = { "barred", "barred, from its corner" };

    public static int Run(KitCity city, string kind, List<KitRecipe> recipes, string folder)
    {
        Directory.CreateDirectory(folder);
        var t = Array.Find(city.types, k => k.name == kind);
        if (t != null && KitBlueprints.Has(kind))
            recipes = Enumerable.Range(0, KitBlueprints.Count).Select(b =>
            {
                var p = KitBlueprints.PlotFor(kind, b, t.frontage, t.depth);
                return KitBlueprints.Make(city.id, kind, p.x, p.y, 1 + b, b);
            }).ToList();
        string stem = Path.Combine(folder, $"{city.id}-{KindPicture.Safe(kind)}-doors");
        bool store = recipes.All(r => r.Leaves.Count > 0 && r.Leaves.All(l => l.store));
        var columns = store ? StoreColumns : Columns;
        if (recipes.Any(r => r.Leaves.Count == 0))
        {
            Console.Error.WriteLine($"{kind}: no door leaf hung (open, or in the open)");
            return 1;
        }
        var stuffs = recipes.SelectMany(r => r.Leaves).Select(l => l.leaf).GroupBy(l => l.type).Select(g => g.First()).ToList();
        int sheetWide = Margin + columns.Length * (Wide + Margin), sheetHigh = Margin + recipes.Count * (High + Margin) + High + Margin;
        var sheet = new Picture(sheetWide, sheetHigh);
        for (int y = 0; y < sheetHigh; y++)
            for (int x = 0; x < sheetWide; x++) sheet.Set(x, y, 0.2f, 0.2f, 0.2f);
        for (int i = 0; i < recipes.Count; i++)
        {
            var r = recipes[i];
            for (int c = 0; c < columns.Length; c++)
            {
                var k = Cell(r, store, c);
                int ox = Margin + c * (Wide + Margin), oy = Margin + i * (High + Margin);
                k.Into(sheet, ox, oy, 1);
                if (c == 0) sheet.Number(ox + 6, oy + 6, i + 1, 4);
            }
        }
        int sx = Margin, sy = Margin + recipes.Count * (High + Margin);
        foreach (var leaf in stuffs)
            foreach (bool back in new[] { false, true })
            {
                if (sx + LeafWide > sheetWide) break;
                LeafAlone(leaf, back).Into(sheet, sx, sy, 1);
                sx += LeafWide + Margin;
            }
        sheet.Save(stem + ".png");
        var md = new StringBuilder();
        md.AppendLine($"# {city.id}: {kind}, its doors");
        md.AppendLine();
        md.AppendLine($"Written by `dotnet run --project core/Islands -c Release -- kind {city.id} \"{kind}\" --doors <folder>`: the four variations kit.mjs lays (seed 1 + n, variation index n; a common type's four blueprints, each on the least plot it fits), a row each, numbered; the columns {string.Join(", ", columns)}; below, each leaf's recipe alone from its street face and from its back.");
        md.AppendLine();
        md.AppendLine("| # | Variation | Leaves: stuff, jamb, swing, wide x high (m), opens (degrees) |");
        md.AppendLine("|---|---|---|");
        for (int i = 0; i < recipes.Count; i++)
        {
            var r = recipes[i];
            md.AppendLine($"| {i + 1} | {r.variant} | {string.Join("; ", r.Leaves.Select(Said))} |");
        }
        File.WriteAllText(stem + ".md", md.ToString());
        Console.WriteLine(md.ToString());
        Console.WriteLine(Path.GetFullPath(stem + ".png"));
        return 0;
    }

    static string F(float v) => v.ToString("0.##", CultureInfo.InvariantCulture);

    public static string Said(KitLeaf l) => $"{l.leaf.type}, {(l.side > 0 ? "left" : "right")} jamb, {(l.store ? "kept shut" : l.swing > 0 ? "swings in" : "swings out")}, {F(l.wide)} x {F(l.high)}, {F(l.opens)}";

    public static void Doorway(KitRecipe r, out float x, out float face, out KitRoom? room)
    {
        var l = r.Leaves[0];
        x = l.hinge.x + l.side * l.wide * 0.5f;
        face = l.swing > 0 ? l.face : l.hinge.z;
        room = null;
        if (r.thresholds.Count > 0)
        {
            float best = float.MaxValue;
            foreach (var t in r.thresholds)
            {
                float d = Mathf.Abs((t.lo.x + t.hi.x) * 0.5f - l.hinge.x);
                if (d < best)
                {
                    best = d;
                    x = (t.lo.x + t.hi.x) * 0.5f;
                }
            }
            float near = float.MaxValue;
            foreach (var q in r.rooms.Where(q => q.walled))
            {
                float d = Mathf.Abs(q.lo.z - face) + Mathf.Abs((q.lo.x + q.hi.x) * 0.5f - x);
                if (d < near)
                {
                    near = d;
                    room = q;
                }
            }
        }
    }

    static KitRaster Cell(KitRecipe r, bool store, int column)
    {
        Doorway(r, out float x, out float face, out var room);
        var drawn = store ? KitLeaf.Drawn.Barred : column == 0 ? KitLeaf.Drawn.Shut : column == 1 ? KitLeaf.Drawn.Barred : KitLeaf.Drawn.Open;
        var mesh = new KitMesh { leaves = drawn };
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        var k = new KitRaster(Wide, High);
        Vector3 eye, at;
        if (store && column == 1)
        {
            eye = new Vector3(x - Before * 0.8f, EyeHigh + 0.4f, face - Before * 0.8f);
            at = new Vector3(x, AimHigh, face);
        }
        else if (!store && column == 3 && room != null)
        {
            var q = room.Value;
            float back = Mathf.Min(q.hi.z - InsideBack, face + Inside);
            eye = new Vector3(Mathf.Clamp(x, q.lo.x, q.hi.x), EyeHigh, back);
            at = new Vector3(x, AimHigh, face);
        }
        else
        {
            eye = new Vector3(x, EyeHigh, face - Before);
            at = new Vector3(x, AimHigh, face + 0.3f);
        }
        k.Look(eye, at, Fov);
        k.Box(new Vector3(-3f, -0.2f, -4f), new Vector3(r.frontage + 3f, 0f, r.depth + 3f), KindPicture.PadColour, 2);
        k.Draw(mesh, KitMesh.ColourOf, 1);
        return k;
    }

    static KitRaster LeafAlone(KitRecipe leaf, bool back)
    {
        var mesh = KitMesh.Of(leaf);
        leaf.Footprint(out var lo, out var hi);
        var mid = (lo + hi) * 0.5f;
        var k = new KitRaster(LeafWide, High);
        var eye = mid + new Vector3(0.35f, 0.15f, back ? 3f : -3f);
        k.Look(eye, mid, 45f);
        k.Draw(mesh, KitMesh.ColourOf, 1);
        return k;
    }
}
