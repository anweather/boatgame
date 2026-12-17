// Experiment #1301: would a made island read as real if its age and its weather side cut it? Eight islands of the landforms that wear, made as today and worn at ages 0.1, 0.5 and 0.9 by IslandShape's worn recipe; how cut each side is (the ground's departure from itself smoothed, on slopes facing the weather against the lee), the streams a drained-area network would find and on which side, land, landings and cost; the same measure on Kohala, Mauna Loa, the Ko'olau and Kauai; hillshade sheets and slant views from the weather side and the lee. Run: dotnet run --project core/Experiments/E1301 -c Release -- <folder> [real heights folder].
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Program
{
    public static readonly float[] Ages = { 0.1f, 0.5f, 0.9f };
    public static readonly string[] BiomeIds = { "jungle", "palms", "cone", "pines", "moor", "downs", "bamboo", "thorn" };
    public const int WorldSeed = 1, Cells = 160;
    public const float BlurShare = 0.12f, Facing = 0.4f, StreamFrom = 20000f, StreamWear = 0.3f;

    static readonly StringBuilder log = new();

    static void Say(string line)
    {
        Console.WriteLine(line);
        log.Append(line).Append('\n');
    }

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.Length > 0 ? args[0] : "e1301";
        Directory.CreateDirectory(folder);
        var weather = WorldSites.WeatherFrom(WorldSeed);
        Say($"the weather comes from bearing {IslandShape.Bearing(weather):0} (world {WorldSeed})");
        var islands = Choose();
        var rows = new List<Picture>();
        var slants = new List<Picture>();
        Say("");
        Say("island | age | windward cut | lee cut | windward/lee | stream heads windward/lee/side | heads kept by the rule | land ha | landings | fit | ms");
        var sums = new Dictionary<string, List<float>>();
        foreach (var recipe in islands)
        {
            var pics = new List<Picture>();
            var today = new IslandShape(recipe);
            float reach = recipe.Reach;
            float metres = 2f * reach / Cells;
            pics.Add(Marked(Relief.Of(today.Height, reach, metres).Hillshade(220, 1.5f), weather));
            Report(recipe, "today", today, weather, reach, metres, sums);
            foreach (var age in Ages)
            {
                var shape = new IslandShape(recipe.WornAt(weather, age));
                pics.Add(Marked(Relief.Of(shape.Height, reach, metres).Hillshade(220, 1.5f), weather));
                Report(recipe, $"{age:0.0}", shape, weather, reach, metres, sums);
            }
            rows.Add(Relief.Row(pics));
            if (slants.Count < 4 && recipe.radius >= 200f)
            {
                var old = new IslandShape(recipe.WornAt(weather, 0.9f));
                var near = Relief.Of(old.Height, reach * 1.15f, metres);
                float wb = IslandShape.Bearing(weather);
                slants.Add(Relief.Row(new[] { near.Slant(420, 200, wb, 8f), near.Slant(420, 200, wb + 180f, 8f), Relief.Of(today.Height, reach * 1.15f, metres).Slant(420, 200, wb, 8f) }));
            }
        }
        Say("");
        Say("means over the eight | windward cut | lee cut | windward/lee | heads | heads kept");
        foreach (var k in new[] { "today", "0.1", "0.5", "0.9" })
        {
            var v = sums[k];
            int n = v.Count / 5;
            float M(int j) => Enumerable.Range(0, n).Select(i => v[i * 5 + j]).Average();
            Say($"{k} | {M(0):0.000} | {M(1):0.000} | {M(2):0.00} | {M(3):0.0} | {M(4):0.0}");
        }
        Relief.Column(rows).Save(Path.Combine(folder, "sheet.png"));
        if (slants.Count > 0) Relief.Column(slants).Save(Path.Combine(folder, "slant.png"));
        if (args.Length > 1) Real(args[1], folder);
        File.WriteAllText(Path.Combine(folder, "run.txt"), log.ToString());
    }

    static List<IslandRecipe> Choose()
    {
        var all = new List<IslandRecipe>();
        foreach (var id in BiomeIds)
        {
            var biome = Biomes.All.First(b => b.id == id);
            for (int s = 1; s < 400; s++)
            {
                var r = IslandRecipe.Of(biome, 1301 * 1000 + s, s % 2 == 0 ? IslandScale.Large : IslandScale.Medium);
                if (!IslandShape.Wears(r.form)) continue;
                all.Add(r);
                Say($"{id}: seed {r.seed}, {r.form}, radius {r.radius:0} m, peak {r.peak:0} m, its own age {IslandRecipe.AgeOf(biome, r.seed):0.00} (its biome's {biome.age.x:0.00} to {biome.age.y:0.00})");
                break;
            }
        }
        return all;
    }

    static void Report(IslandRecipe recipe, string age, IslandShape shape, Vector2 weather, float reach, float metres, Dictionary<string, List<float>> sums)
    {
        Relief r = null;
        double ms = Relief.Millis(() => r = Relief.Of(shape.Height, reach, metres), 2);
        var cut = Cut(r, weather, recipe.radius * BlurShare);
        var flood = new Flood(r.h, r.width, r.height, r.metres);
        var streams = new Streams(flood, StreamFrom);
        int wind = 0, lee = 0, side = 0, kept = 0;
        foreach (var b in streams.all)
        {
            var at = flood.At(b.cells[0], r.origin);
            float f = Vector2.Dot(at.normalized, weather);
            if (f > Facing) wind++;
            else if (f < -Facing) lee++;
            else side++;
            if (shape.WornAt(at) >= StreamWear) kept++;
        }
        int land = r.h.Count(v => v > 0f);
        int landings = IslandCheck.Landings(shape).Count;
        bool fit = IslandCheck.Fit(shape);
        Say($"{recipe.biome.id} {recipe.form} | {age} | {cut.x:0.000} | {cut.y:0.000} | {cut.x / Mathf.Max(cut.y, 1e-4f):0.00} | {wind}/{lee}/{side} | {kept} | {land * metres * metres / 10000f:0.0} | {landings} | {(fit ? "yes" : "no")} | {ms:0.0}");
        if (!sums.TryGetValue(age, out var list)) sums[age] = list = new List<float>();
        list.AddRange(new[] { cut.x, cut.y, cut.x / Mathf.Max(cut.y, 1e-4f), streams.all.Count, kept });
    }

    public static Vector2 Cut(Relief r, Vector2 weather, float blur)
    {
        var smooth = r.Blurred(blur).Blurred(blur);
        double w = 0, l = 0;
        int nw = 0, nl = 0;
        float least = r.peak * 0.1f;
        for (int y = 2; y < r.height - 2; y++)
            for (int x = 2; x < r.width - 2; x++)
            {
                if (r[x, y] <= least) continue;
                var g = smooth.Gradient(x, y);
                if (g.magnitude < 0.03f) continue;
                float facing = Vector2.Dot(-g.normalized, weather);
                float d = (r[x, y] - smooth[x, y]) / r.peak;
                if (facing > Facing)
                {
                    w += d * d;
                    nw++;
                }
                else if (facing < -Facing)
                {
                    l += d * d;
                    nl++;
                }
            }
        return new Vector2(nw > 0 ? (float)Math.Sqrt(w / nw) : 0f, nl > 0 ? (float)Math.Sqrt(l / nl) : 0f);
    }

    static void Real(string from, string folder)
    {
        var trade = IslandShape.Compass(60f);
        var places = new (string name, float radius, string what)[]
        {
            ("kohala", 12000f, "Kohala, old (about 0.25 to 0.5 million years), cut on its north-east"),
            ("maunaloa", 30000f, "Mauna Loa, young, still building"),
            ("koolau", 12000f, "the Ko'olau range, old, its windward side cut to the pali"),
            ("kauai", 16000f, "Kauai, oldest, Na Pali and Waimea"),
        };
        Say("");
        Say("real ground (the trade wind from bearing 60) | windward cut | lee cut | windward/lee");
        var pics = new List<Picture>();
        foreach (var p in places)
        {
            if (!File.Exists(Path.Combine(from, p.name + ".txt"))) continue;
            var r = Relief.Real(from, p.name);
            var cut = Cut(r, trade, p.radius * BlurShare);
            Say($"{p.what} | {cut.x:0.000} | {cut.y:0.000} | {cut.x / Mathf.Max(cut.y, 1e-4f):0.00}");
            pics.Add(Marked(r.Hillshade(300, 1f), trade));
        }
        if (pics.Count > 0) Relief.Row(pics).Save(Path.Combine(folder, "real.png"));
    }

    static Picture Marked(Picture pic, Vector2 weather)
    {
        var at = new Vector2(pic.width, pic.height) * 0.5f + new Vector2(weather.x, -weather.y) * pic.width * 0.44f;
        for (int y = -5; y <= 5; y++)
            for (int x = -5; x <= 5; x++)
            {
                if (x * x + y * y > 25) continue;
                int px = (int)at.x + x, py = (int)at.y + y;
                if (px < 0 || py < 0 || px >= pic.width || py >= pic.height) continue;
                pic.Set(px, py, 0.1f, 0.2f, 0.75f);
            }
        return pic;
    }
}
