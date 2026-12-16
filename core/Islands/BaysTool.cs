// Beaches in the bays (I40): `bays <folder>` draws six made islands from above as the maker makes them today and with the recipe's beachesInBays on, beside the shore read off each (red points, blue bays, grey straight, today's beaches' middles yellow), two sheets of three, and names them in pictures.txt; Islands() is experiment #1207's choice of islands, which IslandShoreTests measures.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class BaysTool
{
    public static readonly int[] Worlds = { 1, 2, 3, 4, 5 };
    public const int PerWorld = 24, Tile = 250, Rows = 3;
    public static readonly Landform[] Shown = { Landform.Mesa, Landform.Twins, Landform.Crescent, Landform.Ridge, Landform.Spires, Landform.Rolling };

    public sealed class Island
    {
        public int world;
        public PlacedIsland placed;
        public IslandShape today;
    }

    public static List<Island> Islands()
    {
        var o = new List<Island>();
        foreach (int world in Worlds)
        {
            var kinds = new HashSet<string>();
            foreach (var p in IslandLayout.All(world).OrderBy(x => Seeded.Unit(world, x.key, 1207 + x.k)))
            {
                if (kinds.Count >= PerWorld) break;
                if (p.recipe.Grown || !kinds.Add(p.recipe.form + " " + p.recipe.scale)) continue;
                o.Add(new Island { world = world, placed = p, today = IslandMaker.Fitted(p.recipe, out _) });
            }
        }
        return o;
    }

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "bays";
        Directory.CreateDirectory(folder);
        var all = Islands();
        var shown = new List<Island>();
        foreach (var form in Shown)
        {
            var isl = all.FirstOrDefault(x => x.today.recipe.form == form && x.today.recipe.scale != IslandScale.Islet && x.today.recipe.scale != IslandScale.Huge && x.today.recipe.radius >= IslandShore.SmallestRadius);
            if (isl != null) shown.Add(isl);
        }
        using var list = new StringWriter();
        for (int sheet = 0; sheet * Rows < shown.Count; sheet++)
        {
            var rows = shown.Skip(sheet * Rows).Take(Rows).ToList();
            var pic = new Picture(Tile * 3, Tile * rows.Count);
            for (int row = 0; row < rows.Count; row++)
            {
                var isl = rows[row];
                var bays = new IslandShape(isl.today.recipe.WithBeachesInBays());
                var read = new IslandShore(p => isl.today.Inland(p, out _), isl.today.recipe);
                Draw(pic, 0, row, isl.today, read);
                Draw(pic, 1, row, isl.today, null);
                Draw(pic, 2, row, bays, null);
                var r = isl.today.recipe;
                list.WriteLine($"plan-{sheet + 1}.png row {row + 1}: world {isl.world} square ({isl.placed.i}, {isl.placed.j}), {r.Line()}; {read.loops.Count} shore loop{(read.loops.Count == 1 ? "" : "s")} read, {bays.beachBearings.Length} beach{(bays.beachBearings.Length == 1 ? "" : "es")} in bays, {IslandCheck.Landings(isl.today).Count} landings today and {IslandCheck.Landings(bays).Count} in bays");
            }
            string path = Path.Combine(folder, $"plan-{sheet + 1}.png");
            pic.Save(path);
            Console.WriteLine($"wrote {path}");
        }
        File.WriteAllText(Path.Combine(folder, "pictures.txt"), "Columns: the shore read (red points, blue bays, grey straight; today's beaches' middles yellow), today, with beachesInBays.\n" + list.ToString().Replace("\r\n", "\n"));
        return 0;
    }

    static void Draw(Picture pic, int col, int row, IslandShape m, IslandShore read)
    {
        var r = m.recipe;
        float half = r.OwnLandReach * 1.05f + 40f, px = 2f * half / Tile;
        var h = new float[Tile * Tile];
        var inl = new float[Tile * Tile];
        Vector2 At(int x, int y) => new Vector2(-half + (x + 0.5f) * px, half - (y + 0.5f) * px);
        for (int y = 0; y < Tile; y++)
            for (int x = 0; x < Tile; x++) h[y * Tile + x] = m.Height(At(x, y), out inl[y * Tile + x], out _);
        for (int y = 0; y < Tile; y++)
            for (int x = 0; x < Tile; x++)
            {
                float v = h[y * Tile + x];
                float gx = (h[y * Tile + Mathf.Min(x + 1, Tile - 1)] - h[y * Tile + Mathf.Max(x - 1, 0)]) / (2f * px);
                float gy = (h[Mathf.Max(y - 1, 0) * Tile + x] - h[Mathf.Min(y + 1, Tile - 1) * Tile + x]) / (2f * px);
                float slope = Mathf.Sqrt(gx * gx + gy * gy);
                var n = new Vector3(-gx, -gy, 1f).normalized;
                float shade = Mathf.Clamp01(0.55f + 0.6f * Vector3.Dot(n, new Vector3(-0.5f, 0.5f, 0.7f).normalized) - 0.25f);
                Color c;
                var p = At(x, y);
                if (v < 0f && inl[y * Tile + x] <= 0f)
                {
                    float d = Mathf.Clamp01(-v / 25f);
                    c = m.ReefAt(p, inl[y * Tile + x]) > 0.5f ? new Color(0.82f, 0.62f, 0.55f) : Color.Lerp(new Color(0.55f, 0.85f, 0.85f), new Color(0.08f, 0.2f, 0.42f), Mathf.Sqrt(d));
                    shade = 1f;
                }
                else
                {
                    float beach = m.BeachAt(p);
                    if (slope > IslandShape.CliffSlope) c = new Color(0.42f, 0.36f, 0.33f);
                    else if ((beach > 0.3f && v < 2.6f) || v < 0.9f) c = new Color(0.95f, 0.87f, 0.62f);
                    else
                    {
                        float f = v / Mathf.Max(r.peak, 1f);
                        c = f < 0.35f ? new Color(0.48f, 0.64f, 0.36f) : f < 0.7f ? new Color(0.36f, 0.52f, 0.3f) : new Color(0.56f, 0.52f, 0.44f);
                    }
                }
                if (read != null) c = Color.Lerp(c, Color.white, 0.5f);
                pic.Set(col * Tile + x, row * Tile + y, c.r * shade, c.g * shade, c.b * shade);
            }
        if (read != null)
        {
            for (int l = 0; l < read.loops.Count; l++)
                for (int i = 0; i < read.loops[l].Count; i++)
                {
                    var k = read.PlaceAt(l, i);
                    var c = k == ShorePlace.Point ? new Color(0.85f, 0.1f, 0.1f) : k == ShorePlace.Bay ? new Color(0.1f, 0.25f, 0.95f) : new Color(0.35f, 0.35f, 0.35f);
                    Plot(pic, col, row, read.loops[l][i], half, px, 1, c);
                }
            foreach (var b in m.beachBearings) Plot(pic, col, row, read.ShoreOnBearing(b), half, px, 4, new Color(1f, 0.8f, 0f));
        }
        for (int y = 0; y < Tile; y++) pic.Set(col * Tile, row * Tile + y, 0f, 0f, 0f);
        for (int x = 0; x < Tile; x++) pic.Set(col * Tile + x, row * Tile, 0f, 0f, 0f);
    }

    static void Plot(Picture pic, int col, int row, Vector2 p, float half, float px, int r, Color c)
    {
        int x = (int)((p.x + half) / px), y = (int)((half - p.y) / px);
        if (x < 0 || y < 0 || x >= Tile || y >= Tile) return;
        if (r <= 1) pic.Set(col * Tile + x, row * Tile + y, c.r, c.g, c.b);
        else pic.Dot(col * Tile + x, row * Tile + y, r, c.r, c.g, c.b);
    }
}
