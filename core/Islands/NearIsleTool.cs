// The near isle's and its village's pictures and numbers (#1571): near-isle <folder> [seed] writes the isle from above (hillshade.png: its hillshade, the reef and its gap, the kept ground, the landing), the village's plan, its ground and every household close up (as home-village's), the isle from a raft 1 km off its beach with its palms and huts (from-the-sea.png), and all of them on one sheet for the user (sheet.png).
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

public static class NearIsleTool
{
    const float Eye = 2f, Off = 1000f, View = 26f;
    static readonly Color Leaf = new(0.2f, 0.42f, 0.16f), Trunk = new(0.4f, 0.32f, 0.22f), Straw = new(0.72f, 0.6f, 0.36f), Wall = new(0.55f, 0.43f, 0.27f), White = Color.white;

    public static int Run(string[] args)
    {
        string folder = args.Length > 1 ? args[1] : "near-isle";
        int seed = args.Length > 2 ? int.Parse(args[2]) : 1;
        Directory.CreateDirectory(folder);
        var isle = NearIsle.Isle;
        var plan = isle.Village(seed);
        var palms = Palms(isle, plan, seed);
        int land = 0;
        float highest = 0f;
        for (float x = -NearIsle.Half; x <= NearIsle.Half; x += 2f)
            for (float z = -NearIsle.Half; z <= NearIsle.Half; z += 2f)
            {
                float h = isle.Height(new Vector2(x, z));
                if (h > 0f) land++;
                highest = Mathf.Max(highest, h);
            }
        Console.WriteLine($"{isle.shape.recipe.Line()}; land {land * 4 / 10000f:0.0} ha, highest {highest:0.0} m; middle at ({IslandPlan.NearIsleCentre.x:0}, {IslandPlan.NearIsleCentre.y:0})");
        foreach (var l in IslandCheck.Landings(isle.shape)) Console.WriteLine($"landing at {l.bearing:0} degrees over {l.arc:0}, ashore {l.shore}, {(isle.site.ToSite(l.shore) - plan.Piece(HomePieceKind.Landing).at).magnitude:0.0} m from the village's landing");
        foreach (var f in plan.Faults()) Console.WriteLine("fault: " + f);
        var village = HomeVillageTool.Pictures(plan, folder, "THE NEAR VILLAGE", -48f, -38f, 48f, 58f);
        var above = Above(isle, plan, palms);
        above.Save(Path.Combine(folder, "hillshade.png"));
        var sea = FromTheSea(isle, plan, palms, 1600, 420);
        sea.Save(Path.Combine(folder, "from-the-sea.png"));
        Sheet(above, village[0], sea, village[1]).Save(Path.Combine(folder, "sheet.png"));
        Console.WriteLine($"{palms.Count} palms; wrote hillshade.png, from-the-sea.png and sheet.png");
        return 0;
    }

    static readonly string[] Words =
    {
        "A SECOND VILLAGE, 7.4 KM FROM HOME, NORTH-NORTH-WEST, IN EVERY WORLD. ABOUT NINE MINUTES BY RAFT WITH TIME SPED UP.",
        "FIVE HOMES, TWELVE PEOPLE: SALTERS, FLAX GROWERS, A ROPE-MAKER, REEF GLEANERS, AND ONE WHO KEEPS THE STALL AND THE ASK BOARD.",
        "THE FIRST OF EACH THEY BUY: A COCONUT AT 4 (HOME PAYS 1 OR 2), A SALTED FISH AT 36 (HOME 5 TO 13), A PARROTFISH AT 12 (HOME 2 TO 7).",
        "THEY SELL SALT AT 1 (HOME PAYS 4, AND 20 ONCE IT RUNS SHORT) AND FLAX AT 1 (HOME 1 TO 4). THEIR CHEST PAYS ONLY 70 TO 120 COINS A CALL.",
    };

    static Picture Sheet(Picture above, Picture plan, Picture sea, Picture homes)
    {
        const int margin = 10, line = 24;
        int top = Words.Length * line + 2 * margin, row = Mathf.Max(above.height, plan.height);
        var sheet = new Picture(Mathf.Max(above.width + plan.width, Mathf.Max(sea.width, homes.width)) + 3 * margin, top + row + sea.height + homes.height + 3 * margin);
        for (int k = 0; k < Words.Length; k++) ThingsInteriorTool.Text(sheet, margin, margin + k * line, Words[k], 3, White);
        void Lay(Picture p, int x, int y)
        {
            for (int j = 0; j < p.height; j++) Array.Copy(p.rgb, j * p.width * 3, sheet.rgb, ((y + j) * sheet.width + x) * 3, p.width * 3);
        }
        Lay(above, margin, top);
        Lay(plan, above.width + 2 * margin, top);
        Lay(sea, margin, top + row + margin);
        Lay(homes, margin, top + row + sea.height + 2 * margin);
        return sheet;
    }

    static List<GrownPalm> Palms(NearIsle isle, HomeVillagePlan plan, int seed)
    {
        var palms = new List<GrownPalm>();
        foreach (var tile in IslandGrowth.For(isle.shape, new IslandSites(), seed, WorldSites.WeatherFrom(seed)).Every())
            foreach (var p in tile.palms)
            {
                var s = isle.site.ToSite(p.Foot);
                bool clear = s.magnitude > HomeVillage.FireClear + 3f && plan.Bare(s) < 0.05f && Mathf.Abs(s.x) > 5f;
                foreach (var h in plan.huts) clear &= h.Outside(s) > 3f;
                foreach (var piece in plan.pieces) clear &= piece.Outside(s) > 2.5f;
                if (clear) palms.Add(p);
            }
        return palms;
    }

    static Color Ground(NearIsle isle, Vector2 p, float h)
    {
        if (h < 0f)
        {
            var sea = Color.Lerp(new Color(0.36f, 0.74f, 0.76f), new Color(0.05f, 0.22f, 0.42f), Mathf.Clamp01(-h / 16f));
            return isle.shape.ReefAt(p, isle.shape.Inland(p, out _)) > 0.9f ? new Color(0.5f, 0.78f, 0.68f) : sea;
        }
        const float d = 1f;
        var n = new Vector3(isle.Height(p - Vector2.right * d) - isle.Height(p + Vector2.right * d), 2f * d, isle.Height(p - Vector2.up * d) - isle.Height(p + Vector2.up * d)).normalized;
        float light = 0.35f + 0.75f * Mathf.Clamp01(Vector3.Dot(n, new Vector3(-0.5f, 0.7f, 0.5f).normalized));
        var land = isle.shape.GroundAt(p) switch
        {
            IslandGround.Beach => new Color(0.93f, 0.87f, 0.68f),
            IslandGround.Cliff => new Color(0.5f, 0.48f, 0.43f),
            IslandGround.High => new Color(0.55f, 0.55f, 0.35f),
            _ => new Color(0.42f, 0.58f, 0.28f),
        };
        return land * light;
    }

    static Picture Above(NearIsle isle, HomeVillagePlan plan, List<GrownPalm> palms)
    {
        const float pixel = 0.8f;
        int n = (int)(2f * NearIsle.Half / pixel);
        var pic = new Picture(n, n + 40);
        Parallel.For(0, n, y =>
        {
            for (int x = 0; x < n; x++)
            {
                var p = new Vector2(-NearIsle.Half + (x + 0.5f) * pixel, NearIsle.Half - (y + 0.5f) * pixel);
                var c = Ground(isle, p, isle.Height(p));
                if (Mathf.Abs(isle.site.Outside(isle.site.ToSite(p))) < 0.6f) c = new Color(1f, 0.55f, 0.1f);
                var s = isle.site.ToSite(p);
                foreach (var h in plan.huts)
                    if (h.Outside(s) <= 0f) c = Straw * 0.8f;
                pic.Set(x, y + 40, c.r, c.g, c.b);
            }
        });
        (int x, int y) Px(Vector2 p) => ((int)((p.x + NearIsle.Half) / pixel), 40 + (int)((NearIsle.Half - p.y) / pixel));
        foreach (var palm in palms)
        {
            var (x, y) = Px(palm.Foot);
            pic.Dot(x, y, 2, 0.12f, 0.32f, 0.1f);
        }
        foreach (var way in plan.ways)
            foreach (var q in way.line)
            {
                var (x, y) = Px(isle.site.ToIsland(q));
                pic.Dot(x, y, 0, 0.45f, 0.33f, 0.22f);
            }
        var home = IslandShape.Compass(NearIsle.HomeBearing);
        for (float t = isle.Landing().shore.magnitude; t < NearIsle.Half * 1.05f; t += 4f)
        {
            var (x, y) = Px(home * t);
            pic.Dot(x, y, 1, 1f, 0.2f, 0.7f);
        }
        ThingsInteriorTool.Text(pic, 10, 12, "THE NEAR ISLE, NORTH UP, 660 M ACROSS. ORANGE: VILLAGE GROUND. PINK: THE WAY IN FROM HOME", 2, White);
        return pic;
    }

    static Picture FromTheSea(NearIsle isle, HomeVillagePlan plan, List<GrownPalm> palms, int w, int h)
    {
        var pic = new Picture(w, h);
        var depth = new float[w * h];
        Array.Fill(depth, float.MaxValue);
        var way = IslandShape.Compass(NearIsle.HomeBearing);
        var eye = way * (isle.Landing().shore.magnitude + Off);
        var ahead = -way;
        var right = new Vector2(ahead.y, -ahead.x);
        float focal = w * 0.5f / Mathf.Tan(View * 0.5f * Mathf.Deg2Rad), level = h * 0.72f;
        void Put(int x, int y, float t, Color c)
        {
            if (x < 0 || y < 0 || x >= w || y >= h || t >= depth[y * w + x]) return;
            depth[y * w + x] = t;
            pic.Set(x, y, c.r, c.g, c.b);
        }
        (float x, float y, float t) See(Vector2 p, float up)
        {
            var d = p - eye;
            float t = Vector2.Dot(d, ahead);
            return (w * 0.5f + Vector2.Dot(d, right) / t * focal, level - (up - Eye) / t * focal, t);
        }
        Parallel.For(0, w, x =>
        {
            for (int y = 0; y < h; y++)
            {
                float down = (y - level) / focal;
                var sky = Color.Lerp(new Color(0.78f, 0.88f, 0.95f), new Color(0.35f, 0.6f, 0.85f), Mathf.Clamp01(-down * 6f));
                var sea = Color.Lerp(new Color(0.16f, 0.42f, 0.56f), new Color(0.05f, 0.22f, 0.36f), Mathf.Clamp01(down * 12f));
                var c = down < 0f ? sky : sea;
                pic.Set(x, y, c.r, c.g, c.b);
            }
            float across = (x + 0.5f - w * 0.5f) / focal;
            int top = h;
            for (float t = Off * 0.7f; t < Off + 420f; t += 0.5f)
            {
                var p = eye + (ahead + right * across) * t;
                float up = isle.Height(p);
                if (up < 0f) up = 0f;
                int y = Mathf.RoundToInt(level - (up - Eye) / t * focal);
                if (y >= top) continue;
                var c = up <= 0f ? new Color(0.3f, 0.62f, 0.66f) : Ground(isle, p, up);
                for (int k = Mathf.Min(top, h) - 1; k >= y; k--) Put(x, k, t, c);
                top = y;
            }
        });
        foreach (var hut in plan.huts)
        {
            float reach = Mathf.Max(hut.wide, hut.deep) * 0.5f + 0.7f, low = hut.floor;
            for (float a = -reach; a <= reach; a += 0.08f)
                for (float b = -reach; b <= reach; b += 0.08f)
                {
                    float out_ = hut.Outside(hut.World(new Vector2(a, b)));
                    if (out_ > 0.6f) continue;
                    var at = isle.site.ToIsland(hut.World(new Vector2(a, b)));
                    float inward = hut.Round ? 1f - new Vector2(a, b).magnitude / (hut.Radius + 0.6f) : Mathf.Clamp01((0.6f - out_) / (Mathf.Min(hut.wide, hut.deep) * 0.5f + 0.6f));
                    var (rx, ry, rt) = See(at, low + Mathf.Lerp(hut.eaves, hut.peak, inward));
                    Put((int)rx, (int)ry, rt - 0.5f, Straw * (0.75f + 0.25f * inward));
                    if (Mathf.Abs(out_) > 0.1f) continue;
                    for (float up = 0f; up <= hut.wall; up += 0.15f)
                    {
                        var (wx, wy, wt) = See(at, low + up);
                        Put((int)wx, (int)wy, wt - 0.2f, Wall);
                    }
                }
        }
        foreach (var palm in palms)
        {
            var lean = IslandShape.Compass(palm.leanTurn * Mathf.Rad2Deg) * Mathf.Min(0.3f * palm.height, palm.lean * palm.height * 0.3f);
            for (float s = 0f; s <= 1f; s += 0.02f)
            {
                var (x, y, t) = See(palm.Foot + lean * (s * s), palm.foot.y + palm.height * s);
                Put((int)x, (int)y, t - 0.3f, Trunk);
            }
            var crown = palm.Foot + lean;
            for (int leaf = 0; leaf < 11; leaf++)
                for (float s = 0f; s <= 1f; s += 0.05f)
                {
                    var (x, y, t) = See(crown + IslandShape.Compass(leaf * 32.7f) * (s * 2.6f), palm.foot.y + palm.height + 0.9f * s - 1.9f * s * s);
                    Put((int)x, (int)y, t - 0.6f, Leaf * (0.75f + 0.05f * (leaf % 5)));
                    Put((int)x, (int)y + 1, t - 0.6f, Leaf * 0.7f);
                }
        }
        ThingsInteriorTool.Text(pic, 10, 10, "THE NEAR ISLE FROM A RAFT 1 KM OFF ITS BEACH, COMING FROM HOME (PLAIN SHAPES FROM THE CORE, NOT THE GAME'S LOOK)", 2, new Color(0.05f, 0.1f, 0.2f));
        return pic;
    }
}
