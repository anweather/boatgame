using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1144: would a low dark shelf cloud along a storm's leading edge, seen from 10, 5 and 2 km, tell a crew which way the storm is coming and that its wind is close? Draws a plain storm with and without it from the raft's deck, asks a reader told nothing which way each moves, counts in the seed's own weather how many storms seen coming at those distances ever arrive, and what a pass that marches the shelf would touch. Run: dotnet run -c Release --project core/Experiments/E1144 -- <folder> [reads arrivals views].
public static class Program
{
    static readonly float[] Distances = { 10000f, 5000f, 2000f };
    static readonly float[] Sizes = { 0.35f, 0.55f, 0.9f };

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string folder = args.Length > 0 ? args[0] : ".";
        var parts = args.Skip(1).ToArray();
        bool Do(string part) => parts.Length == 0 || parts.Contains(part);
        Directory.CreateDirectory(folder);
        if (Do("reads")) Write(folder, "reads.md", Reads());
        if (Do("arrivals")) Write(folder, "arrivals.md", Arrivals());
        if (Do("views")) Write(folder, "views.md", Views(folder));
    }

    static void Write(string folder, string name, IEnumerable<string> lines)
    {
        var all = lines.ToList();
        File.WriteAllText(Path.Combine(folder, name), string.Join("\n", all) + "\n");
        foreach (var l in all) Console.WriteLine(l);
        Console.WriteLine();
    }

    static ShelfTrial.Storm Seen(float size, float distance, float bearing)
    {
        float a = (180f + bearing) * Mathf.Deg2Rad;
        return ShelfTrial.Of(new Vector2(0f, Storms.Radius(size) + distance), new Vector2(Mathf.Sin(a), Mathf.Cos(a)), size);
    }

    static float Turn(float bearing) => Mathf.Abs(Mathf.DeltaAngle(0f, bearing));

    static IEnumerable<string> Reads()
    {
        yield return "A reader told nothing, over 24 ways a storm can be moving (every 15 degrees), from the raft's deck at 320x180. Three readings: today's storm by its shape alone; today's with the lean of its tower; the same with the shelf. \"Coming, caught\": of the 6 ways within 45 degrees of straight at the boat, how often it says coming. \"False\": of the other 18, how often it says coming. \"Side\": of the 20 ways with a side to them (15 degrees or more off straight at or straight away), how often it names the right side / the wrong one.";
        yield return "";
        yield return "| storm | rain's edge off | today, shape: coming caught | false | side | today, with the lean: coming caught | false | side | with the shelf: coming caught | false | side |";
        yield return "|---|---|---|---|---|---|---|---|---|---|---|";
        var bearings = Enumerable.Range(0, 24).Select(i => -172.5f + 15f * i).ToArray();
        foreach (float size in Sizes)
            foreach (float distance in Distances)
            {
                var says = new Reader.Says[3, bearings.Length];
                Parallel.For(0, bearings.Length, i =>
                {
                    var s = Seen(size, distance, bearings[i]);
                    var plain = View.Draw(s, false, 320, 180, 100f);
                    says[0, i] = Reader.Read(plain, distance, s.radius, false);
                    says[1, i] = Reader.Read(plain, distance, s.radius, true);
                    says[2, i] = Reader.Read(View.Draw(s, true, 320, 180, 100f), distance, s.radius, true);
                });
                var cells = new List<string>();
                for (int k = 0; k < 3; k++)
                {
                    int caught = 0, falsely = 0, right = 0, wrong = 0;
                    for (int i = 0; i < bearings.Length; i++)
                    {
                        bool coming = Turn(bearings[i]) < 45f;
                        if (says[k, i] == Reader.Says.Coming && coming) caught++;
                        if (says[k, i] == Reader.Says.Coming && !coming) falsely++;
                        if (Turn(bearings[i]) < 15f || Turn(bearings[i]) > 165f) continue;
                        if (says[k, i] == (bearings[i] > 0f ? Reader.Says.Left : Reader.Says.Right)) right++;
                        if (says[k, i] == (bearings[i] > 0f ? Reader.Says.Right : Reader.Says.Left)) wrong++;
                    }
                    cells.Add($"{caught} of 6 | {falsely} of 18 | {right} / {wrong} of 20");
                }
                yield return $"| {Storms.Kind(size)}, {size} | {distance / 1000f:0} km | {string.Join(" | ", cells)} |";
            }
    }

    static IEnumerable<string> Arrivals()
    {
        var pace = PaceSettings.Default;
        float speedOf(float size) => Storms.Speed(size);
        yield return "How far a storm's disc drifts while it is at full strength (its time overhead times its speed), by size:";
        yield return "";
        yield return "| size | rain across | drifts | minutes at full strength |";
        yield return "|---|---|---|---|";
        foreach (float size in new[] { 0.35f, 0.55f, 0.65f, 0.8f, 0.9f, 1f })
        {
            float over = Storms.Over(size, pace[Storms.StormMinutes] * 60f, 0f);
            yield return $"| {size} ({Storms.Kind(size)}) | {2f * Storms.Radius(size) / 1000f:0.0} km | {over * speedOf(size) / 1000f:0.0} km | {over / 60f:0} |";
        }
        yield return "";
        var seen = new long[3, Distances.Length];
        var came = new long[3, Distances.Length];
        var ends = new object();
        var all = from seed in new[] { 1, 2, 3 } from k in Enumerable.Range(0, 8) select (seed, k);
        Parallel.ForEach(all, new ParallelOptions { MaxDegreeOfParallelism = 4 }, one =>
        {
            var s = new WeatherCells.Systems();
            var around = World.HomeCentre + new Vector2(Mathf.Sin(one.k * Mathf.PI / 4f), Mathf.Cos(one.k * Mathf.PI / 4f)) * 45000f;
            var mine = new long[2, 3, Distances.Length];
            for (double t = 1200.0; t < 1200.0 * 61.0; t += 60.0)
            {
                WeatherCells.Now(one.seed, pace.Weather(t), pace, around, s, 12000f);
                for (int i = 0; i < Storms.Count(s); i++)
                    foreach (var d in new[] { s.sites[i].Own, s.sites[i].other })
                    {
                        if (d.storm < 0.99f || d.size < Storms.ShowerBelow || (d.at - around).magnitude > 12000f) continue;
                        var drift = d.to - d.from;
                        if (drift.sqrMagnitude < 1e6f) continue;
                        float left = Vector2.Dot(d.to - d.at, drift.normalized);
                        int kind = d.size < 1f / 3f ? 0 : d.size < 0.75f ? 1 : 2;
                        for (int k = 0; k < Distances.Length; k++)
                        {
                            mine[0, kind, k]++;
                            if (left + 0.5f * 90f * Storms.Speed(d.size) >= Distances[k]) mine[1, kind, k]++;
                        }
                    }
            }
            lock (ends)
                for (int a = 0; a < 3; a++)
                    for (int k = 0; k < Distances.Length; k++)
                    {
                        seen[a, k] += mine[0, a, k];
                        came[a, k] += mine[1, a, k];
                    }
        });
        yield return "In the seed's own weather (seeds 1 to 3, 20 hours of play each, storms within 12 km of 8 places 45 km from home, looked at once a minute while at full strength; those that stand still in the stormy seas left out): of the times a storm of size 0.3 or more was heading straight at a boat lying this far from its rain, how often its rain ever got there:";
        yield return "";
        yield return "| storm | looks | " + string.Join(" | ", Distances.Select(d => $"{d / 1000f:0} km off")) + " |";
        yield return "|---|---|---|---|---|";
        var names = new[] { "light, 0.3 to 0.33", "middling", "great" };
        for (int a = 0; a < 3; a++)
            yield return $"| {names[a]} | {seen[a, 0]} | " + string.Join(" | ", Enumerable.Range(0, Distances.Length).Select(k => seen[a, k] == 0 ? "none" : $"{100.0 * came[a, k] / seen[a, k]:0}%")) + " |";
    }

    static IEnumerable<string> Views(string folder)
    {
        const int W = 480, H = 270;
        yield return "From the raft's deck, a storm of size 0.55; the degrees above the horizon, and the share of the picture a pass that marches only the shelf's shell touches (with the samples a touched pixel takes at a 60 m step).";
        yield return "";
        yield return "| rain's edge off | the lip | the shelf's underside | its top at the lip | today's cloud base over the rain's edge | pixels touched, coming | samples each |";
        yield return "|---|---|---|---|---|---|---|";
        foreach (var (size, name) in new[] { (0.55f, "middling"), (0.9f, "great") })
        {
            var sheet = new Png(3 * W + 20, 4 * (H + 26));
            for (int row = 0; row < 4; row++)
            {
                bool shelf = row > 0;
                float bearing = row == 2 ? 90f : row == 3 ? 180f : 0f;
                string way = row == 0 ? "TODAY  COMING" : row == 1 ? "SHELF  COMING" : row == 2 ? "SHELF  CROSSING TO THE LEFT" : "SHELF  GOING AWAY";
                for (int k = 0; k < Distances.Length; k++)
                {
                    var v = View.Draw(Seen(size, Distances[k], bearing), shelf, W, H, 60f);
                    v.Into(sheet, k * (W + 10), row * (H + 26) + 22);
                    Font.Write(sheet, k * (W + 10) + 4, row * (H + 26) + 5, $"{way}  {Distances[k] / 1000f:0} KM", 2, 255, 255, 255);
                    if (row != 1 || size > 0.6f) continue;
                    float lip = Distances[k] - ShelfTrial.Lead;
                    string Up(float up, float far) => $"{Mathf.Atan2(up - View.Eye, far) * Mathf.Rad2Deg:0.0}";
                    yield return $"| {Distances[k] / 1000f:0} km | {lip / 1000f:0} km off | {Up(ShelfTrial.Bottom, lip)} | {Up(ShelfTrial.LipTop, lip)} | {Up(ShelfTrial.Base, Distances[k])} | {100f * v.touched:0}% | {v.samples:0} |";
                }
            }
            sheet.Save(Path.Combine(folder, $"sheet-{name}.png"));
        }
    }
}
