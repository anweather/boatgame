using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1652: where and on which nights the sea shines by the real rule (Thickness, Bays), the same water stained by day: how often home's reef, the crossing to the nearest island and the bays are dark, sparkling or bright over many nights, how often a crew sailing an evening meets it, whether a storm puts a bay out, and seed 1's map on three nights. Run: dotnet run -c Release --project core/Experiments/E1652 -- <folder> [nights].
public static class Program
{
    const float Around = 40000f, Sparkle = 0.06f, Bright = 0.5f, MoonHides = 0.6f;

    static PaceSettings pace = PaceSettings.Default;
    static readonly ConcurrentDictionary<(int, long), WeatherCells.Systems> systems = new();

    static WeatherCells.Systems Weather(int seed, long step) => systems.GetOrAdd((seed, step), _ =>
    {
        var s = new WeatherCells.Systems();
        WeatherCells.Now(seed, pace.Weather(step * Thickness.Step(pace)), pace, World.HomeCentre, s, Around + 20000f);
        return s;
    });

    static double Evening(int night, float hour) => (night + (hour - pace.startHour) / 24.0) * pace.DaySeconds;

    static float Moon(double world, float hour)
    {
        float month = (float)(pace.Days(world, 0f) / 8.0 % 1.0);
        var sun = Sky.SunDirection(hour, Warmth.Latitude(World.HomeCentre.y));
        var moon = Sky.SunDirection(hour - 12f - month * 24f, Warmth.Latitude(World.HomeCentre.y) + 14f * Mathf.Sin(month * 2f * Mathf.PI * 1.07f + 1f));
        return 0.5f * (1f - Vector3.Dot(moon, sun)) * Mathf.Clamp01(moon.y * 4f);
    }

    static float Here(int seed, Vector2 place, double world, List<Bays.Bay> bays)
    {
        var past = Thickness.Looked(seed, place, Thickness.StepOf(world, pace), k => Weather(seed, k));
        float shut = 0f;
        bool mangrove = false;
        foreach (var b in bays)
            if ((b.middle - place).magnitude < Mathf.Sqrt(b.area) * 0.6f && b.shut > shut) (shut, mangrove) = (b.shut, b.mangrove);
        return Thickness.Of(place.y, past, shut, mangrove);
    }

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        PlanFacesFilled.Fill();
        string folder = args.Length > 0 ? args[0] : ".";
        int nights = args.Length > 1 ? int.Parse(args[1]) : 48;
        Directory.CreateDirectory(folder);
        using var file = new StreamWriter(Path.Combine(folder, "numbers.md")) { NewLine = "\n", AutoFlush = true };
        void Say(string l)
        {
            file.WriteLine(l);
            Console.WriteLine(l);
        }
        foreach (int seed in (args.Length > 2 ? args[2].Split(',').Select(int.Parse).ToArray() : new[] { 1, 6, 13 }))
        {
            IslandPlan.FocusSeed = seed;
            systems.Clear();
            var near = IslandLayout.All(seed).Where(p => (p.centre - World.HomeCentre).magnitude < Around).OrderBy(p => (p.centre - World.HomeCentre).magnitude).ToArray();
            var bays = BaysKept(seed, near, folder);
            Pasts(seed, nights, Say);
            foreach (var p in near)
                if (p.recipe.biome.id == "mangrove") bays.Add(new Bays.Bay { middle = p.centre, area = 90f * 90f, mouth = 16f, shut = 1f, mangrove = true, biome = "Mangrove maze" });
            Night(seed, near, bays, nights, Say);
            if (seed == 1) Map(seed, near, bays, nights, folder, Say);
        }
    }

    static List<Bays.Bay> BaysKept(int seed, PlacedIsland[] near, string folder)
    {
        string kept = Path.Combine(folder, $"bays-{seed}.txt");
        if (!File.Exists(kept))
        {
            var each = new List<Bays.Bay>[near.Length];
            Parallel.For(0, near.Length, k => each[k] = Bays.Of(near[k]));
            File.WriteAllLines(kept, each.SelectMany(b => b).Select(b => string.Join("|", b.middle.x.ToString("R"), b.middle.y.ToString("R"), b.area.ToString("R"), b.mouth.ToString("R"), b.mangrove ? "1" : "0", b.biome)));
        }
        return File.ReadAllLines(kept).Select(l => l.Split('|')).Select(t => new Bays.Bay { middle = new Vector2(float.Parse(t[0]), float.Parse(t[1])), area = float.Parse(t[2]), mouth = float.Parse(t[3]), mangrove = t[4] == "1", biome = t[5], shut = Thickness.Shut(float.Parse(t[2]), float.Parse(t[3])) }).ToList();
    }

    static void Pasts(int seed, int nights, Action<string> say)
    {
        var all = new Thickness.Past[nights * 9];
        Parallel.For(0, all.Length, k => all[k] = Thickness.Looked(seed, World.HomeCentre + new Vector2(k % 9 % 3 - 1, k % 9 / 3 - 1) * 12000f, Thickness.StepOf(Evening(k / 9 + 5, 21f), pace), n => Weather(seed, n)));
        string Tenths(IEnumerable<float> v)
        {
            var o = v.OrderBy(x => x).ToArray();
            return string.Join(", ", new[] { 0f, 0.1f, 0.25f, 0.5f, 0.75f, 0.9f, 1f }.Select(q => o[(int)(q * (o.Length - 1))].ToString("0.00")));
        }
        var winds = new float[nights * 9 * Thickness.StepsADay];
        Parallel.For(0, winds.Length, k => winds[k] = WeatherCells.Strength(WeatherCells.Wind(seed, World.HomeCentre + new Vector2(k % 9 % 3 - 1, k % 9 / 3 - 1) * 12000f, Weather(seed, k / 9 + 5 * Thickness.StepsADay)).magnitude));
        say($"The wind's strength there at every eighth of a day: {Tenths(winds)}.");
        say($"Seed {seed}, nine places 12 km apart round home, {nights} nights: how still the last days were (least, a tenth, a quarter, the middle, three quarters, nine tenths, most): {Tenths(all.Select(p => p.still))}; what the storms left: {Tenths(all.Select(p => p.left))}.");
        say("");
    }

    static float Km(Vector2 a) => (a - World.HomeCentre).magnitude / 1000f;

    static void Night(int seed, PlacedIsland[] near, List<Bays.Bay> bays, int nights, Action<string> say)
    {
        var shutBays = bays.Where(b => Warm(b) > 0.5f && b.shut * (b.mangrove ? 1f : Thickness.BayMost) > 0.55f).OrderBy(b => Km(b.middle)).ToArray();
        var mangroves = shutBays.Where(b => b.mangrove).ToArray();
        say($"## Seed {seed}");
        say("");
        say($"{near.Length} islands within {Around / 1000f:0} km of home, {near.Count(p => p.recipe.biome.id == "mangrove")} of them mangrove; {bays.Count} bays and lagoons, {shutBays.Length} shut enough and warm enough to be bright, {mangroves.Length} of those on mangrove islands. The nearest: "
            + string.Join("; ", shutBays.Take(3).Select(b => $"{b.biome}, {Km(b.middle):0.0} km off, {Mathf.Sqrt(b.area):0} m across, its mouth {b.mouth:0} m")) + (mangroves.Length > 0 ? $". The nearest mangrove bay is {Km(mangroves[0].middle):0.0} km off." : "."));
        say("");
        say($"| at 21:00 over {nights} nights | dark | a faint sparkle | sparkling (over 0.25) | bright (over 0.5) | of the bright, the moon hides | bright nights whose day before was stained |");
        say("|---|---|---|---|---|---|---|");
        var island = near.Length > 0 ? near[0].centre : World.HomeCentre;
        var home = World.HomeCentre + new Vector2(190f, 0f);
        var places = new List<(string, Vector2)> { ("home's reef", home), ($"half way to the nearest island ({Km(island):0.0} km)", (home + island) * 0.5f) };
        if (shutBays.Length > 0) places.Add(($"the nearest shut bay ({shutBays[0].biome}, {Km(shutBays[0].middle):0.0} km)", shutBays[0].middle));
        if (mangroves.Length > 0) places.Add(($"the nearest mangrove bay ({Km(mangroves[0].middle):0.0} km)", mangroves[0].middle));
        foreach (var (name, place) in places)
        {
            var v = new float[nights];
            var day = new float[nights];
            Parallel.For(0, nights, n =>
            {
                v[n] = Here(seed, place, Evening(n + 5, 21f), bays);
                day[n] = Here(seed, place, Evening(n + 5, 15f), bays);
            });
            int bright = v.Count(x => x > Bright);
            say($"| {name} | {Share(v.Count(x => x < Sparkle), nights)} | {Share(v.Count(x => x >= Sparkle && x <= 0.25f), nights)} | {Share(v.Count(x => x > 0.25f && x <= Bright), nights)} | {Share(bright, nights)} | {Enumerable.Range(0, nights).Count(n => v[n] > Bright && Moon(Evening(n + 5, 21f), 21f) > MoonHides)} of {bright} | {Enumerable.Range(0, nights).Count(n => v[n] > Bright && day[n] > SeaGlow.StainFrom)} of {bright} |");
        }
        say("");
        Crews(seed, near, bays, nights, say);
        if (shutBays.Length > 0) Storm(seed, (mangroves.Length > 0 ? mangroves : shutBays)[0], bays, nights, say);
    }

    static float Warm(Bays.Bay b) => Thickness.Warm(b.middle.y);

    static string Share(int k, int n) => $"{100f * k / n:0}%";

    static void Crews(int seed, PlacedIsland[] near, List<Bays.Bay> bays, int nights, Action<string> say)
    {
        var to = near.Where(p => Km(p.centre) < 16f && Thickness.Warm(p.centre.y) > 0.5f).ToArray();
        if (to.Length == 0) return;
        var most = new float[nights * to.Length];
        var hidden = new bool[most.Length];
        Parallel.For(0, most.Length, k =>
        {
            int n = k / to.Length;
            var island = to[k % to.Length];
            float best = 0f;
            for (int s = 0; s <= 6; s++) best = Mathf.Max(best, Here(seed, Vector2.Lerp(World.HomeCentre + (island.centre - World.HomeCentre).normalized * 200f, island.centre, s / 6f * 0.9f), Evening(n + 5, 19.5f + s * 0.5f), bays));
            foreach (var b in bays)
                if ((b.middle - island.centre).magnitude < island.recipe.Reach) best = Mathf.Max(best, Here(seed, b.middle, Evening(n + 5, 23f), bays));
            most[k] = best;
            hidden[k] = Moon(Evening(n + 5, 22f), 22f) > MoonHides;
        });
        int all = most.Length, bright = most.Count(x => x > Bright), seen = Enumerable.Range(0, all).Count(k => most[k] > Bright && !hidden[k]), sparkling = most.Count(x => x > 0.25f), any = Enumerable.Range(0, all).Count(k => most[k] >= Sparkle && !hidden[k]);
        say($"A crew's evening (from home to each of the {to.Length} islands within 16 km, lying in its bay at the end, each of {nights} nights): some sparkle under no strong moon on {Share(any, all)} of evenings, water over 0.25 on {Share(sparkling, all)}, a bright sea on {Share(bright, all)} and not under a strong moon on {Share(seen, all)}{(seen > 0 ? $": about one evening in {(float)all / seen:0}" : "")}.");
        say("");
    }

    static void Storm(int seed, Bays.Bay bay, List<Bays.Bay> bays, int nights, Action<string> say)
    {
        int steps = (nights + 5) * Thickness.StepsADay;
        var v = new float[steps];
        var storm = new float[steps];
        Parallel.For(5 * Thickness.StepsADay, steps, k =>
        {
            v[k] = Here(seed, bay.middle, k * Thickness.Step(pace), bays);
            storm[k] = WeatherCells.StormAt(bay.middle, Weather(seed, k));
        });
        int hits = 0;
        var back = new List<float>();
        for (int k = 5 * Thickness.StepsADay; k < steps; k++)
        {
            if (storm[k] < Thickness.PutOutWhole || (k > 0 && storm[k - 1] >= Thickness.PutOutWhole)) continue;
            hits++;
            for (int m = k; m < steps; m++)
                if (v[m] > Bright)
                {
                    back.Add((m - k) / (float)Thickness.StepsADay);
                    break;
                }
        }
        say($"Great storms over the {(bay.mangrove ? "mangrove " : "")}bay {Km(bay.middle):0.0} km off in {nights} days: {hits}. " + (back.Count > 0 ? $"It is dark after each and bright again after {back.Average():0.0} days on average ({back.Min():0.0} to {back.Max():0.0})." : hits > 0 ? "It was not bright again within the days looked at." : ""));
        say("");
    }

    static void Map(int seed, PlacedIsland[] near, List<Bays.Bay> bays, int nights, string folder, Action<string> say)
    {
        const int side = 400;
        const float cell = 2f * 30000f / side;
        var total = new float[nights];
        Parallel.For(0, nights, n =>
        {
            for (int k = 0; k < 64; k++) total[n] += Here(seed, World.HomeCentre + new Vector2(k % 8 - 3.5f, k / 8 - 3.5f) * 6500f, Evening(n + 5, 21f), bays) / 64f;
        });
        var order = Enumerable.Range(0, nights).OrderBy(n => total[n]).ToArray();
        int[] picked = { order[nights / 20], order[nights / 2], order[nights - 1 - nights / 20] };
        string[] names = { "A POOR NIGHT", "A MIDDLING NIGHT", "A FINE NIGHT" };
        var png = new Png(3 * (side + 10), 2 * (side + 24));
        for (int m = 0; m < 3; m++)
        {
            double world = Evening(picked[m] + 5, 21f);
            say($"Map {m + 1}, {names[m].ToLowerInvariant()}: night {picked[m] + 5}, 21:00, the open sea's mean {total[picked[m]]:0.00}, the moon {Moon(world, 21f):0.00}.");
            var light = new float[side * side];
            Parallel.For(0, side * side / 16, q =>
            {
                int i = q % (side / 4) * 4, j = q / (side / 4) * 4;
                var place = World.HomeCentre + new Vector2(i + 2 - side / 2, j + 2 - side / 2) * cell;
                float t = Here(seed, place, world, new List<Bays.Bay>());
                for (int a = 0; a < 16; a++) light[(j + a / 4) * side + i + a % 4] = t;
            });
            for (int row = 0; row < 2; row++)
            {
                int x0 = m * (side + 10), y0 = row * (side + 24) + 20;
                Font.Write(png, x0 + 4, y0 - 16, row == 0 ? $"{names[m]} {picked[m] + 5} AT 21:00" : "THE DAY OF IT: THE STAIN", 2, 230, 230, 230);
                for (int k = 0; k < side * side; k++) Paint(png, x0 + k % side, y0 + side - 1 - k / side, light[k], row == 1);
                foreach (var b in bays)
                {
                    var at = (b.middle - World.HomeCentre) / cell;
                    float t = Here(seed, b.middle, world, bays);
                    int r = t > Bright ? 5 : 3;
                    if (Mathf.Abs(at.x) > side / 2 - 8 || Mathf.Abs(at.y) > side / 2 - 8) continue;
                    for (int dy = -r; dy <= r; dy++)
                        for (int dx = -r; dx <= r; dx++)
                            if (dx * dx + dy * dy <= r * r) Paint(png, x0 + side / 2 + (int)at.x + dx, y0 + side - 1 - side / 2 - (int)at.y + dy, t, row == 1);
                }
                foreach (var p in near)
                {
                    var at = (p.centre - World.HomeCentre) / cell;
                    if (Mathf.Abs(at.x) > side / 2 - 2 || Mathf.Abs(at.y) > side / 2 - 2) continue;
                    for (int d = 0; d < 4; d++) png.Set(x0 + side / 2 + (int)at.x + d % 2, y0 + side - 1 - side / 2 - (int)at.y + d / 2, 120, 110, 80);
                }
                for (int d = -6; d <= 6; d++)
                {
                    png.Set(x0 + side / 2 + d, y0 + side - 1 - side / 2, 255, 220, 120);
                    png.Set(x0 + side / 2, y0 + side - 1 - side / 2 + d, 255, 220, 120);
                }
            }
        }
        png.Save(Path.Combine(folder, "map-seed1.png"));
        say("");
    }

    static void Paint(Png png, int x, int y, float t, bool day)
    {
        var dark = day ? new Vector3(18f, 62f, 92f) : new Vector3(5f, 8f, 16f);
        var full = day ? new Vector3(128f, 58f, 34f) : new Vector3(70f, 205f, 255f);
        var c = Vector3.Lerp(dark, full, day ? SeaGlow.Stain(t) : Mathf.Pow(t, 1.1f));
        png.Set(x, y, (byte)c.x, (byte)c.y, (byte)c.z);
    }
}
