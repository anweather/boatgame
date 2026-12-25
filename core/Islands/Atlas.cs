// The world atlas (D32): every island of a world rendered once from above, its deep water clear, packed into a few picture sheets, with one line of data an island (where it is, its biome and size, its sites, ways, cave mouths and landings) and a first line for the world (its size, the great cities, the sea lanes and their traders' timetables), for the HTML chart in tools/atlas/.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class Atlas
{
    public const int Sheet = 2048, MostPixels = 256, LeastPixels = 24;
    public const float FinestMetres = 2f, ClearBelow = -7f, WayEvery = 100f;

    sealed class Made
    {
        public Vector2Int square;
        public Vector2 centre;
        public float reach;
        public int size;
        public byte[] rgba;
        public string json;
        public int sheet, sx, sy;
        public string name;
        public float summit;
        public readonly List<(string name, Vector3 top, float seen)> sights = new();
    }

    static string F(float v) => Mathf.RoundToInt(v).ToString(CultureInfo.InvariantCulture);

    static string Q(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";

    static string shots;
    const float ShotShare = 0.06f;

    public static void Write(int seed, string folder, bool seascapes = true)
    {
        Directory.CreateDirectory(folder);
        foreach (var old in Directory.GetFiles(folder, "view-*.png")) File.Delete(old);
        shots = folder;
        var placed = new List<PlacedIsland>();
        if (seascapes) placed = IslandLayout.All(seed, Horizon.Avoid(seed));
        else
            for (int j = -World.SquaresNorthSouth / 2; j < World.SquaresNorthSouth / 2; j++)
                for (int i = -World.SquaresAround / 2; i < World.SquaresAround / 2; i++)
                {
                    var p = IslandPlan.For(seed, i, j);
                    if (p != null && !(i == 0 && j == 0)) placed.Add(new PlacedIsland { key = IslandRecipe.Key(i, j) * 16, i = i, j = j, centre = p.centre, sea = Seascape.Scattered, recipe = IslandRecipe.Roll(seed, i, j) });
                }
        var ws = WorldSites.Make(seed, placed);
        ws.LayWays(Horizon.Avoid(seed));
        var made = new Made[placed.Count];
        int done = 0;
        Parallel.For(0, placed.Count, k =>
        {
            made[k] = Island(seed, placed[k], ws);
            int n = System.Threading.Interlocked.Increment(ref done);
            if (n % 100 == 0) Console.WriteLine($"{n} of {placed.Count} islands");
        });
        var extra = new List<Made>
        {
            Hand(IslandPlan.Home(seed), new Vector2Int(0, 0), "home", "Home"),
            Hand(IslandPlan.Wreck(seed), new Vector2Int(int.MinValue, 0), "wreck", "The wreck cay"),
            Hand(IslandPlan.Forest(seed), new Vector2Int(int.MinValue, 1), "forest", "The forest island"),
        };
        Far(made);
        var all = made.Concat(extra).ToList();
        int sheets = Pack(all);
        for (int s = 0; s < sheets; s++) SaveSheet(all.Where(m => m.sheet == s).ToList(), Path.Combine(folder, $"atlas-{s}.png"));
        var lines = new List<string> { WorldLine(seed, ws, sheets, seascapes) };
        foreach (var m in all) lines.Add(m.json.Replace("\"SHEET\":0", $"\"sheet\":{m.sheet},\"sx\":{m.sx},\"sy\":{m.sy},\"sw\":{m.size}"));
        File.WriteAllText(Path.Combine(folder, "world.json"), "[\n" + string.Join(",\n", lines) + "\n]\n");
        var page = Page();
        if (page != null) File.Copy(page, Path.Combine(folder, "index.html"), true);
        long bytes = new DirectoryInfo(folder).GetFiles().Sum(f => f.Length);
        Console.WriteLine($"wrote {all.Count} islands on {sheets} sheets and world.json to {folder}: {bytes / 1e6:0.0} MB");
    }

    const float FarLeast = 1500f, FarMost = 45000f;
    const int MostFar = 6;

    static void Far(Made[] made)
    {
        Parallel.For(0, made.Length, k =>
        {
            var a = made[k];
            var seen = new List<(float, string)>();
            foreach (var b in made)
            {
                if (b == a || (b.centre - a.centre).magnitude > FarMost) continue;
                foreach (var s in b.sights)
                {
                    var at = new Vector2(s.top.x, s.top.z);
                    float d = (at - a.centre).magnitude;
                    if (d > s.seen || !Views.AcrossTheSea(a.summit, s.top.y, d, Horizon.WorldRadius)) continue;
                    seen.Add((d, $"{s.name} on the {b.name.ToLowerInvariant()} island, {d / 1000f:0.0} km {Compass(at - a.centre)}"));
                }
            }
            seen.Sort((x, y) => x.Item1.CompareTo(y.Item1));
            string far = "\"far\":[" + string.Join(",", seen.Take(MostFar).Select(x => Q(x.Item2))) + "],";
            a.json = a.json.Replace("\"views\":[", far + "\"views\":[");
        });
    }

    static string Compass(Vector2 d)
    {
        string[] names = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };
        return names[Mathf.RoundToInt(IslandShape.Bearing(d) / 45f) % 8];
    }

    static string Page()
    {
        for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir != null; dir = dir.Parent)
        {
            var path = Path.Combine(dir.FullName, "tools", "atlas", "index.html");
            if (File.Exists(path)) return path;
        }
        return null;
    }

    static string WorldLine(int seed, WorldSites ws, int sheets, bool seascapes)
    {
        var sb = new StringBuilder();
        var seas = new StringBuilder();
        for (int j = World.SquaresNorthSouth / 2 - 1; j >= -World.SquaresNorthSouth / 2; j--)
            for (int i = -World.SquaresAround / 2; i < World.SquaresAround / 2; i++)
                seas.Append(!seascapes ? 'S' : IslandLayout.SeaOf(seed, i, j) == Seascape.Open ? 'O' : IslandLayout.SeaOf(seed, i, j) == Seascape.Archipelago ? 'A' : 'S');
        sb.Append($"{{\"seas\":\"{seas}\",\"layout\":\"{(seascapes ? "seascapes" : "squares")}\",");
        sb.Append($"\"world\":{seed},\"west\":{F(World.West)},\"east\":{F(World.East)},\"south\":{F(World.South)},\"north\":{F(World.North)},\"square\":{F(IslandRecipe.Square)},\"sheets\":{sheets},");
        sb.Append("\"cities\":[" + string.Join(",", ws.cityKeys.Select(c => $"[{F(ws.CentreOf(c).x)},{F(ws.CentreOf(c).y)}]")) + "],");
        sb.Append("\"lanes\":[" + string.Join(",", ws.lanes.Select(l =>
        {
            string way = string.Join(",", l.way.Points(WayEvery).Select(p => $"[{F(p.x)},{F(p.y)}]"));
            string S(double seconds) => seconds.ToString("0.00", CultureInfo.InvariantCulture);
            return $"{{\"a\":[{F(l.a.x)},{F(l.a.y)}],\"b\":[{F(l.b.x)},{F(l.b.y)}],\"km\":{F(l.km)},\"way\":[{way}],\"wayKm\":{F(l.way.length / 1000f)},\"traders\":{l.traders},\"every\":{S(SeaLane.LeavesEvery)},\"first\":{S(l.firstLeaves)},\"port\":{S(l.Port)},\"sail\":{S(l.Sailing)}}}";
        })) + "]}");
        return sb.ToString();
    }

    static int PixelsFor(float reach) => Mathf.Clamp(Mathf.CeilToInt(2f * reach / FinestMetres), LeastPixels, MostPixels);

    static Made Island(int seed, PlacedIsland placed, WorldSites ws)
    {
        var at = new Vector2Int(placed.i, placed.j);
        var centre = placed.centre;
        var grant = ws.GrantOf(placed);
        var (shape, plan) = IslandsKeptInTheCore.Settled(seed, placed, grant, ws.OrderOf(placed));
        float reach = shape.recipe.Reach;
        int n = PixelsFor(reach);
        float mpp = 2f * reach / n;
        var biome = shape.recipe.biome;
        var h = new float[(n + 1) * (n + 1)];
        for (int y = 0; y <= n; y++)
            for (int x = 0; x <= n; x++) h[y * (n + 1) + x] = shape.Height(new Vector2(-reach + (x + 0.5f) * mpp, reach - (y + 0.5f) * mpp));
        var rgba = new byte[n * n * 4];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float z = h[y * (n + 1) + x];
                if (z < ClearBelow) continue;
                var p = new Vector2(-reach + (x + 0.5f) * mpp, reach - (y + 0.5f) * mpp);
                var g = shape.GroundAt(p, Mathf.Max(1f, mpp));
                Color c;
                float a = 1f;
                if (g == IslandGround.Deep || g == IslandGround.Shallows)
                {
                    float t = Mathf.Clamp01(-z / -ClearBelow);
                    c = Color.Lerp(Biomes.ShallowWater.colour, Biomes.DeepWater.colour, Mathf.Sqrt(t));
                    a = 1f - t * t;
                }
                else
                {
                    c = biome.Look(g).colour;
                    if (g == IslandGround.Field && shape.FieldAt(p, out int crop, out bool hedge)) c = hedge ? (biome.hedge ?? Biomes.Hedgerow).colour : biome.Crops[crop % biome.Crops.Length].colour;
                    if (g != IslandGround.Lake && g != IslandGround.Reef)
                    {
                        float dx = h[y * (n + 1) + x + 1] - z, dz = h[(y + 1) * (n + 1) + x] - z;
                        float light = Mathf.Clamp(1f + (-dx + dz) / mpp * 0.45f, 0.55f, 1.35f);
                        c = new Color(c.r * light, c.g * light, c.b * light, 1f);
                    }
                }
                Put(rgba, n, x, y, c, a);
            }
        var sb = new StringBuilder();
        var r = shape.recipe;
        sb.Append($"{{\"i\":{at.x},\"j\":{at.y},\"x\":{F(centre.x)},\"z\":{F(centre.y)},\"r\":{F(reach)},\"SHEET\":0,\"sea\":{Q(placed.sea.ToString())},");
        sb.Append($"\"col\":{Q(Hex(r.biome.Look(IslandGround.Low).colour))},\"beach\":{Q(Hex(r.biome.beach.colour))},");
        sb.Append($"\"name\":{Q(r.biome.name)},\"bid\":{Q(r.biome.id)},\"scale\":{Q(r.scale.ToString())},\"form\":{Q(r.form.ToString())},\"peak\":{F(r.peak)},\"ha\":{(r.EstimatedLand / 1e4f).ToString("0.0", CultureInfo.InvariantCulture)},");
        sb.Append($"\"reef\":{Q(r.reef.ToString())},\"profile\":{Q(plan.profile.ToString())},\"grant\":{Q(grant.ToString())},\"points\":{plan.Points},\"oddity\":{Q(r.biome.oddity)},");
        sb.Append($"\"goods\":[{string.Join(",", r.biome.goods.Select(Q))}],\"fish\":[{string.Join(",", r.biome.fish.Select(Q))}],\"hunts\":[{string.Join(",", r.biome.hunts.Select(Q))}],\"signs\":[{string.Join(",", r.biome.signs.Select(Q))}],");
        sb.Append($"\"draw\":{Q(plan.draw?.type.name)},\"why\":{Q(plan.draw?.type.gives)},");
        sb.Append("\"sites\":[" + string.Join(",", plan.sites.OrderByDescending(s => s.type.tier).Select(s =>
            $"{{\"t\":{Q(s.type.tier.ToString())},\"n\":{Q(s.type.name)},\"x\":{F(centre.x + s.at.x)},\"z\":{F(centre.y + s.at.y)},\"rad\":{F(s.type.radius)},\"rooms\":{s.rooms},\"word\":{Q(s.type.roomWord)},\"levels\":{s.levels},\"gives\":{Q(s.type.gives)},\"parts\":[{string.Join(",", s.parts.Select(Q))}],\"mouths\":[{string.Join(",", s.mouths.Select(m => $"[{F(centre.x + m.at.x)},{F(centre.y + m.at.y)}]"))}]}}")) + "],");
        sb.Append("\"ways\":[" + string.Join(",", shape.ways.Select(w =>
        {
            var pts = new List<string>();
            for (int k = 0; k < w.points.Count; k += 2) pts.Add($"{F(centre.x + w.points[k].x)},{F(centre.y + w.points[k].z)}");
            var last = w.points[w.points.Count - 1];
            pts.Add($"{F(centre.x + last.x)},{F(centre.y + last.z)}");
            return $"{{\"k\":{Q(w.kind.ToString())},\"steps\":{w.steps},\"p\":[{string.Join(",", pts)}]}}";
        })) + "],");
        sb.Append("\"views\":[" + string.Join(",", plan.views.sights.Select(v =>
        {
            var at = v.type.place == SightPlace.Sky ? v.at : new Vector2(v.top.x, v.top.z);
            string from = v.vantage == null ? "" : $",\"v\":[{F(centre.x + v.vantage.At.x)},{F(centre.y + v.vantage.At.y)}]";
            return $"{{\"n\":{Q(v.type.name)},\"x\":{F(centre.x + at.x)},\"z\":{F(centre.y + at.y)},\"a\":{Q(v.approach.ToString())},\"line\":{Q(v.Line())},\"sky\":{(v.type.place == SightPlace.Sky ? "true" : "false")}{from}}}";
        })) + "],");
        var chosen = new List<Sight>();
        if (shape.gorge != null) chosen.AddRange(plan.views.sights.Where(v => v.type.id == "falls" || v.type.id == "gorgecave"));
        else if (r.scale >= IslandScale.Medium && Seeded.Unit(seed, placed.key, 77) < ShotShare)
        {
            var lead = plan.views.sights.FirstOrDefault(v => !v.type.teaser);
            if (lead != null) chosen.Add(lead);
            var far = plan.views.sights.FirstOrDefault(v => v != lead && !v.reached && !v.type.teaser);
            if (far != null) chosen.Add(far);
        }
        var files = new List<string>();
        for (int k = 0; k < chosen.Count; k++)
        {
            string file = $"view-{placed.key}-{k}.png";
            Spectacle.Draw(shape, chosen[k], Path.Combine(shots, file));
            files.Add($"{{\"f\":{Q(file)},\"cap\":{Q(chosen[k].Line())}}}");
        }
        if (files.Count > 0) sb.Append("\"shots\":[" + string.Join(",", files) + "],");
        if (shape.gorge != null)
        {
            var g = shape.gorge;
            var lip = Gorge.Lip(g);
            sb.Append($"\"gorge\":{{\"a\":[{F(centre.x + g.bridgeA.x)},{F(centre.y + g.bridgeA.y)}],\"b\":[{F(centre.x + g.bridgeB.x)},{F(centre.y + g.bridgeB.y)}],\"falls\":[{F(centre.x + lip.x)},{F(centre.y + lip.z)}],\"drop\":{F(g.fallDrop)},\"above\":{F(lip.y - Gorge.Eye(g).y)},\"below\":{F(Gorge.Eye(g).y - Gorge.Pool(g).y)}}},");
        }
        var anchor = ShipAccess.Best(shape);
        if (anchor != null) sb.Append($"\"ship\":{{\"at\":[{F(centre.x + anchor.at.x)},{F(centre.y + anchor.at.y)}],\"to\":[{F(centre.x + anchor.landing.x)},{F(centre.y + anchor.landing.y)}],\"row\":{F(anchor.row)},\"depth\":{F(anchor.depth)},\"quay\":{(anchor.quay ? "true" : "false")},\"close\":{(anchor.close ? "true" : "false")}}},");
        sb.Append("\"landings\":[" + string.Join(",", IslandCheck.Landings(shape).Select(l => $"[{F(centre.x + l.shore.x)},{F(centre.y + l.shore.y)}]")) + "]}");
        var result = new Made { square = at, centre = centre, reach = reach, size = n, rgba = rgba, json = sb.ToString(), name = r.biome.name, summit = r.peak + Views.Eye };
        foreach (var v in plan.views.sights)
            if (v.type.place != SightPlace.Sky && Views.SeenMetres(v.type) >= FarLeast) result.sights.Add((v.type.name, new Vector3(centre.x + v.top.x, v.top.y, centre.y + v.top.z), Views.SeenMetres(v.type)));
        return result;
    }

    static Made Hand(IslandPlan plan, Vector2Int at, string id, string name)
    {
        float reach = plan.half;
        int n = PixelsFor(reach);
        float mpp = 2f * reach / n;
        var rgba = new byte[n * n * 4];
        var sand = new Color(0.86f, 0.80f, 0.62f, 1f);
        var grass = new Color(0.22f, 0.44f, 0.16f, 1f);
        var rock = new Color(0.45f, 0.43f, 0.38f, 1f);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                var p = plan.centre + new Vector2(-reach + (x + 0.5f) * mpp, reach - (y + 0.5f) * mpp);
                float z = plan.Height(p);
                if (z < ClearBelow) continue;
                if (z < 0f)
                {
                    float t = Mathf.Clamp01(-z / -ClearBelow);
                    Put(rgba, n, x, y, Color.Lerp(Biomes.ShallowWater.colour, Biomes.DeepWater.colour, Mathf.Sqrt(t)), 1f - t * t);
                    continue;
                }
                float zx = plan.Height(p + new Vector2(mpp, 0f)), zz = plan.Height(p + new Vector2(0f, mpp));
                float slope = Mathf.Sqrt((zx - z) * (zx - z) + (zz - z) * (zz - z)) / mpp;
                var c = z < 1.6f ? sand : slope > 0.7f ? rock : grass;
                float light = Mathf.Clamp(1f + (-(zx - z) - (zz - z)) / mpp * 0.45f, 0.55f, 1.35f);
                Put(rgba, n, x, y, new Color(c.r * light, c.g * light, c.b * light, 1f), 1f);
            }
        string json = $"{{\"i\":null,\"j\":null,\"x\":{F(plan.centre.x)},\"z\":{F(plan.centre.y)},\"r\":{F(reach)},\"SHEET\":0,\"col\":\"#3f7a2c\",\"beach\":\"#dbcc9e\",\"name\":{Q(name)},\"bid\":{Q(id)},\"scale\":\"\",\"form\":\"\",\"peak\":{F(plan.peak)},\"ha\":0,\"reef\":\"\",\"profile\":\"Hand-made\",\"grant\":\"None\",\"points\":0,\"oddity\":{Q(id == "home" ? "the village, where every voyage starts" : id == "wreck" ? "where the game begins, wrecked" : "tall forest, timber and resin, the song's first verse")},\"goods\":[],\"fish\":[],\"hunts\":[],\"signs\":[],\"draw\":{Q(id == "home" ? "the village" : id == "wreck" ? "the wreck" : "the old shrine by the waterfall")},\"why\":\"\",\"sites\":[],\"ways\":[],\"landings\":[],\"special\":{Q(id)}}}";
        return new Made { square = at, centre = plan.centre, reach = reach, size = n, rgba = rgba, json = json };
    }

    static string Hex(Color c) => "#" + B(c.r).ToString("x2") + B(c.g).ToString("x2") + B(c.b).ToString("x2");

    static void Put(byte[] rgba, int n, int x, int y, Color c, float a)
    {
        int k = (y * n + x) * 4;
        rgba[k] = B(c.r);
        rgba[k + 1] = B(c.g);
        rgba[k + 2] = B(c.b);
        rgba[k + 3] = B(a);
    }

    static byte B(float v) => (byte)(v <= 0f ? 0 : v >= 1f ? 255 : (int)(v * 255f + 0.5f));

    static int Pack(List<Made> all)
    {
        int sheet = 0, x = 0, y = 0, row = 0;
        foreach (var m in all.OrderByDescending(m => m.size))
        {
            if (x + m.size > Sheet)
            {
                x = 0;
                y += row;
                row = 0;
            }
            if (y + m.size > Sheet)
            {
                sheet++;
                x = 0;
                y = 0;
                row = 0;
            }
            m.sheet = sheet;
            m.sx = x;
            m.sy = y;
            x += m.size + 1;
            row = Math.Max(row, m.size + 1);
        }
        return sheet + 1;
    }

    static void SaveSheet(List<Made> on, string path)
    {
        int w = Sheet, h = 0;
        foreach (var m in on) h = Math.Max(h, m.sy + m.size);
        var px = new byte[w * h * 4];
        foreach (var m in on)
            for (int y = 0; y < m.size; y++) Array.Copy(m.rgba, y * m.size * 4, px, ((m.sy + y) * w + m.sx) * 4, m.size * 4);
        using var file = File.Create(path);
        file.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var head = new MemoryStream();
        Picture.Big(head, w);
        Picture.Big(head, h);
        head.Write(new byte[] { 8, 6, 0, 0, 0 });
        Picture.Chunk(file, "IHDR", head.ToArray());
        var raw = new MemoryStream();
        using (var z = new ZLibStream(raw, CompressionLevel.SmallestSize, true))
            for (int y = 0; y < h; y++)
            {
                z.WriteByte(0);
                z.Write(px, y * w * 4, w * 4);
            }
        Picture.Chunk(file, "IDAT", raw.ToArray());
        Picture.Chunk(file, "IEND", new byte[0]);
    }
}
