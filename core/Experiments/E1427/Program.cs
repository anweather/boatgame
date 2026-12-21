// Experiment #1427: would the valley's grass catch by the hour and the weather (dew-wet and slow at dawn and in fog, driest in the late afternoon, soaked by rain and dry an hour after)? The grass's water through a day from the game's own air by the hour (DrynessTrial), clear, with a foggy morning and with an hour's rain at noon; the grass's dry, plain and lush shares it gives; and the same fire on the broad meadow for two minutes at each wetness, at 06:00 after fog and at 16:00 on a dry day, measured and pictured.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Chem;
using UnityEngine;

static class Program
{
    const int Ticks = 720, Seen = 200;
    static readonly (int x, int y) BroadMeadow = (474, 1258);
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    static string Find(string rel)
    {
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, rel))) dir = dir.Parent;
        return dir?.FullName ?? throw new DirectoryNotFoundException(rel);
    }

    sealed class Fire
    {
        public int offset, burnt, dry, plain, lush, stalled;
        public bool[,] seen;
        public string[,] grass;
    }

    static Fire Burn(string rules, ValleyCells valley, int offset, Vector2 wind)
    {
        var v = new ValleyChemistry(ValleyChemistry.ReadRules(rules), valley);
        var here = new[] { v.MetresOf(BroadMeadow.x, BroadMeadow.y) };
        v.Wind = wind;
        v.Step(here);
        foreach (var (cx, cy) in v.world.ActiveChunks.ToList())
            for (int i = 0; i < Chunks.Area; i++)
            {
                int x = (cx << Chunks.Shift) + (i & Chunks.Mask), y = (cy << Chunks.Shift) + (i >> Chunks.Shift);
                var c = v.world.At(x, y);
                if (ValleyCells.IsGrass(c.T)) c.T = DrynessTrial.GrassAt(valley, valley.ground.LookOf(x, y), x, y, offset);
            }
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++) v.world.Apply(BroadMeadow.x + dx, BroadMeadow.y + dy, "fire");
        for (int t = 1; t < Ticks; t++) v.Step(here);
        if (v.Rng != ValleyChemistry.Seed) throw new InvalidOperationException("the dice' stream was drawn from");
        var f = new Fire { offset = offset, seen = new bool[2 * Seen + 1, 2 * Seen + 1], grass = new string[2 * Seen + 1, 2 * Seen + 1] };
        var made = new Cell();
        for (int dy = -Seen; dy <= Seen; dy++)
            for (int dx = -Seen; dx <= Seen; dx++)
            {
                int x = BroadMeadow.x + dx, y = BroadMeadow.y + dy;
                valley.Make(x, y, made);
                string g = ValleyCells.IsGrass(made.T) ? DrynessTrial.GrassAt(valley, valley.ground.LookOf(x, y), x, y, offset) : made.T;
                f.grass[dx + Seen, dy + Seen] = g;
                if (Math.Abs(dx) <= 60 && Math.Abs(dy) <= 60)
                {
                    if (g == ValleyCells.DryGrass) f.dry++;
                    else if (g == ValleyCells.Grass) f.plain++;
                    else if (g == ValleyCells.LushGrass) f.lush++;
                }
                var c = v.world.At(x, y);
                bool burnt = c.Fire > 0 || c.T != g;
                f.seen[dx + Seen, dy + Seen] = burnt;
                if (burnt) f.burnt++;
            }
        for (int dy = -Seen + 1; dy < Seen; dy++)
            for (int dx = -Seen + 1; dx < Seen; dx++)
            {
                if (f.seen[dx + Seen, dy + Seen] || !ValleyCells.IsGrass(f.grass[dx + Seen, dy + Seen])) continue;
                int round = (f.seen[dx + Seen - 1, dy + Seen] ? 1 : 0) + (f.seen[dx + Seen + 1, dy + Seen] ? 1 : 0) + (f.seen[dx + Seen, dy + Seen - 1] ? 1 : 0) + (f.seen[dx + Seen, dy + Seen + 1] ? 1 : 0);
                if (round >= 2) f.stalled++;
            }
        return f;
    }

    static string Pct(int a, int all) => string.Format(Inv, "{0:0}%", 100.0 * a / Math.Max(1, all));

    static void Main(string[] args)
    {
        string root = Find("unity/Assets/StreamingAssets/Chemistry");
        string rules = Path.Combine(root, "unity/Assets/StreamingAssets/Chemistry");
        string outDir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(outDir);
        var valley = ValleyCells.Read(Path.Combine(root, "unity/Assets/StreamingAssets/ValleyIsle"));
        var clear = new DrynessTrial.Weather { name = "clear" };
        var foggy = new DrynessTrial.Weather { name = "fog 03:00 to 08:00", fog = h => h >= 3f && h < 8f };
        var rainy = new DrynessTrial.Weather { name = "rain 12:00 to 13:00", rain = h => h >= 12f && h < 13f };
        var days = new[] { clear, foggy, rainy }.Select(w => (w, m: DrynessTrial.Day(w))).ToList();
        float mean = days[0].m.Average();
        var o = new StringBuilder();
        var sweep = new StringBuilder();
        sweep.AppendLine("## How strong: PerPoint against the afternoon's burn over the dawn's (aim 2 to 3 times)");
        sweep.AppendLine();
        sweep.AppendLine("| PerPoint | 06:00 after fog, offset | 16:00 clear, offset | still: 16:00 / 06:00 cells | ratio | 4 m/s east: cells | ratio |");
        sweep.AppendLine("|---|---|---|---|---|---|---|");
        int best = 0;
        double bestMiss = double.MaxValue;
        foreach (int per in new[] { 150, 200, 250, 300, 400, 500, 700, 1000 })
        {
            DrynessTrial.PerPoint = per;
            int dw = DrynessTrial.Offset(days[1].m[6 * 60], mean), af = DrynessTrial.Offset(days[0].m[16 * 60], mean);
            var four = new Fire[4];
            Parallel.For(0, 4, i => four[i] = Burn(rules, valley, i % 2 == 0 ? dw : af, i < 2 ? Vector2.zero : new Vector2(4f, 0f)));
            double still = four[1].burnt / (double)Math.Max(1, four[0].burnt), windy = four[3].burnt / (double)Math.Max(1, four[2].burnt);
            sweep.AppendLine(string.Format(Inv, "| {0} | {1:+0;-0} | {2:+0;-0} | {3} / {4} | {5:0.0} | {6} / {7} | {8:0.0} |", per, dw, af, four[1].burnt, four[0].burnt, still, four[3].burnt, four[2].burnt, windy));
            double miss = Math.Abs(Math.Log(still / 2.5)) + Math.Abs(Math.Log(windy / 2.0));
            if (miss < bestMiss) { bestMiss = miss; best = per; }
            Console.Error.WriteLine("per point " + per);
        }
        DrynessTrial.PerPoint = best;
        sweep.AppendLine();
        sweep.AppendLine(string.Format(Inv, "Taken: PerPoint {0} (the nearest to 2.5 times still and 2 times in a light wind).", best));
        o.AppendLine(string.Format(Inv, "The valley's air (Warmth.Air at the valley, island ground): {0:0.0} degrees at 05:00, {1:0.0} at 14:00; dew point {2:0.0} (the night's coldest), so dew forms toward dawn. Fine dead grass, a 1-hour fuel: the clear day's mean water {3:0.0}%, PerPoint {4} wetness (65536ths) a point above or below it.", DrynessTrial.AirAt(5f), DrynessTrial.AirAt(14f), DrynessTrial.DewPoint, mean, DrynessTrial.PerPoint));
        o.AppendLine();
        o.AppendLine("| hour | " + string.Join(" | ", days.Select(d => d.w.name + ": water, offset")) + " | humidity, clear |");
        o.AppendLine("|---|" + string.Join("", days.Select(d => "---|")) + "---|");
        for (int h = 0; h < 24; h += 2)
            o.AppendLine(string.Format(Inv, "| {0:00}:00 | {1} | {2:0}% |", h, string.Join(" | ", days.Select(d => string.Format(Inv, "{0:0.0}%, {1:+0;-0;0}", d.m[h * 60], DrynessTrial.Offset(d.m[h * 60], mean)))), DrynessTrial.Humidity(h, clear)));
        int dawn = DrynessTrial.Offset(days[1].m[6 * 60], mean), afternoon = DrynessTrial.Offset(days[0].m[16 * 60], mean);
        int rainAfter = DrynessTrial.Offset(days[2].m[14 * 60], mean), rainLater = DrynessTrial.Offset(days[2].m[15 * 60], mean);
        o.AppendLine();
        o.AppendLine(string.Format(Inv, "06:00 after fog: offset {0:+0;-0}. 16:00 clear: {1:+0;-0}. After the noon rain: {2:+0;-0} at 14:00, {3:+0;-0} at 15:00.", dawn, afternoon, rainAfter, rainLater));
        var offsets = new List<int> { dawn, afternoon, 0 };
        for (int k = -16000; k <= 16000; k += 4000) offsets.Add(k);
        offsets = offsets.Distinct().OrderBy(x => x).ToList();
        foreach (var (wind, wname) in new[] { (Vector2.zero, "still"), (new Vector2(4f, 0f), "4 m/s east") })
        {
            var fires = new Fire[offsets.Count];
            Parallel.For(0, offsets.Count, new ParallelOptions { MaxDegreeOfParallelism = 4 }, i => fires[i] = Burn(rules, valley, offsets[i], wind));
            int today = fires.First(f => f.offset == 0).burnt;
            o.AppendLine();
            o.AppendLine($"## Two minutes of fire on the broad meadow, {wname}");
            o.AppendLine();
            o.AppendLine("| offset | when | the meadow's grass: dry / plain / lush | cells burnt | against today | unburnt grass hemmed in by the burn |");
            o.AppendLine("|---|---|---|---|---|---|");
            foreach (var f in fires)
            {
                int all = f.dry + f.plain + f.lush;
                string when = f.offset == dawn ? "06:00 after fog" : f.offset == afternoon ? "16:00 clear" : f.offset == 0 ? "today (the clear day's mean)" : "";
                o.AppendLine(string.Format(Inv, "| {0:+0;-0;0} | {1} | {2} / {3} / {4} | {5} | {6:0.00} | {7} |", f.offset, when, Pct(f.dry, all), Pct(f.plain, all), Pct(f.lush, all), f.burnt, f.burnt / (double)today, f.stalled));
            }
            var d = fires.First(f => f.offset == dawn);
            var a = fires.First(f => f.offset == afternoon);
            o.AppendLine();
            o.AppendLine(string.Format(Inv, "16:00 burns {0:0.0} times the area of 06:00 after fog ({1} cells against {2}).", a.burnt / (double)Math.Max(1, d.burnt), a.burnt, d.burnt));
            if (wind == Vector2.zero)
                Pictures.Meadows(Path.Combine(outDir, "meadow-dawn-and-afternoon.png"), new[] { ("06:00 AFTER FOG", d.grass, d.seen), ("TODAY", fires.First(f => f.offset == 0).grass, fires.First(f => f.offset == 0).seen), ("16:00 CLEAR DAY", a.grass, a.seen) });
            Console.Error.WriteLine(wname);
        }
        Pictures.Days(Path.Combine(outDir, "grass-water-by-hour.png"), days.Select(d => (d.w.name, d.m)).ToList(), mean);
        o.AppendLine();
        o.Append(sweep);
        File.WriteAllText(Path.Combine(outDir, "numbers.md"), o.ToString());
        Console.Write(o.ToString());
    }
}
