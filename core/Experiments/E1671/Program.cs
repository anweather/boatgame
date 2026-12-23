// Experiment #1671: is a town known by its lights? dotnet run --project core/Experiments/E1671 -c Release -- <what> <folder> ...
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static int Main(string[] args)
    {
        PlanFacesFilled.Fill();
        string what = args[0], folder = args[1];
        Directory.CreateDirectory(folder);
        foreach (var spec in string.Join(' ', args.Skip(2)).Split(" + "))
            Do(what, folder, new[] { what, folder }.Concat(spec.Split(' ')).ToArray());
        return 0;
    }

    static void Do(string what, string folder, string[] args)
    {
        switch (what)
        {
            case "numbers":
            {
                string said = Alike.Numbers(all ??= Towns.Of(12, 2), int.Parse(args[2]));
                File.WriteAllText(Path.Combine(folder, $"numbers-{args[2]}.md"), said);
                Console.WriteLine(said);
                break;
            }
            case "home": Home(folder); break;
            case "quiz": Quiz.Write(folder, all ??= Towns.Of(12, 2), args[2]); break;
            case "blind": Blind(folder, args[2] == "own", float.Parse(args[3]), int.Parse(args[4]), int.Parse(args[5])); break;
            case "survey": Survey(int.Parse(args[2]), int.Parse(args[3])); break;
            case "sheet": Sheet(folder, args[2] == "own", float.Parse(args[3]), args.Length > 4 ? int.Parse(args[4]) : 1, args.Length > 5 ? float.Parse(args[5]) : 21f, args.Length > 6 && args[6] == "haze", args.Length > 7 ? float.Parse(args[7]) : 0f); break;
        }
    }

    static System.Collections.Generic.List<Town> all;

    static void Sheet(string folder, bool own, float km, int zoom, float hour, bool haze, float rough)
    {
        var towns = all ??= Towns.Of(12, 2);
        const int W = 760, H = 170;
        var sheet = new Picture(W * 2 + 6, (H + 6) * 9);
        var sea = new Waves(rough);
        var kinds = CityKinds.All.Select(k => k.id).ToList();
        foreach (var kind in towns.GroupBy(t => t.kind))
            foreach (var (t, col) in kind.Select((t, i) => (t, i)))
            {
                var s = Night.Of(t, own, km * 1000f, 0f, hour, haze ? Night.Hazy : Night.Clear);
                Night.Paste(sheet, Night.Draw(s, sea, 3f, W, H, zoom, 0.82f), col * (W + 6), kinds.IndexOf(t.kind) * (H + 6));
            }
        string name = Path.Combine(folder, FormattableString.Invariant($"{(own ? "own" : "now")}-{km}km-x{zoom}-h{hour}{(haze ? "-haze" : "")}{(rough > 0f ? "-rough" : "")}.png"));
        sheet.Save(name);
        Console.WriteLine(name + ": " + string.Join(", ", kinds));
    }

    static void Blind(string folder, bool own, float km, int zoom, int draw)
    {
        const int W = 760, H = 150;
        var towns = (all ??= Towns.Of(12, 2)).GroupBy(t => t.kind).Select(g => g.ElementAt(draw % 2)).OrderBy(t => Seeded.Unit(draw, t.kind.Sum(c => c), 1671)).ToList();
        var sheet = new Picture(W, (H + 6) * towns.Count);
        for (int k = 0; k < towns.Count; k++)
        {
            Night.Paste(sheet, Night.Draw(Night.Of(towns[k], own, km * 1000f, 15f, 21f, Night.Clear), new Waves(0f), 3f, W, H, zoom, 0.72f), 0, k * (H + 6));
            sheet.Number(8, k * (H + 6) + 8, k + 1, 4);
        }
        sheet.Save(Path.Combine(folder, $"blind-{draw}.png"));
        File.WriteAllLines(Path.Combine(folder, $"blind-{draw}.key.txt"), towns.Select((t, k) => $"{k + 1} {t.kind}"));
    }

    static void Home(string folder)
    {
        var t = Towns.HomeVillage();
        var lights = t.Skyline(true);
        Console.WriteLine(FormattableString.Invariant($"home light {lights.lights[0].y:0.0} m over the sea, {lights.lights.Count - 1} gourds, {lights.lights.Skip(1).Max(l => l.y):0.0} m at most; sea {Vector2.Distance(t.plan.quay, t.plan.centre):0} m off"));
        var sheet = new Picture(760, 176 * Alike.From.Length);
        for (int k = 0; k < Alike.From.Length; k++)
        {
            var s = Night.Of(t, true, Alike.From[k], 0f, 21f, Night.Clear);
            Console.WriteLine($"{Alike.From[k]}: {s.dots.Count} lights seen");
            Night.Paste(sheet, Night.Draw(s, new Waves(0f), 3f, 760, 170, k < 2 ? 3 : k < 3 ? 2 : 1, 0.82f), 0, k * 176);
        }
        sheet.Save(Path.Combine(folder, "home.png"));
    }

    static void Survey(int seeds, int each)
    {
        foreach (var t in Towns.Of(seeds, each))
        {
            var s = CitySkyline.Of(t.plan, p => t.shape.Height(p), 0f, true, t.Night(false));
            var c = t.plan;
            float lowest = s.lights.Min(l => l.y), highest = s.lights.Max(l => l.y);
            Console.WriteLine($"## {t.Name}: {s.lights.Count - s.windows} lamps, {s.windows} windows, heights {lowest:0} to {highest:0}, skyline {s.highest:0}, tris {s.Triangles}, radius {c.radius:0}, great {c.great?.type.name} floor {c.great?.floor:0}, quay {c.quay} centre {c.centre} seaward {c.seaward}");
            Console.WriteLine("  streets " + string.Join(", ", c.streets.GroupBy(x => (x.kind, x.rank)).Select(g => $"{g.Key.kind}/{g.Key.rank} {g.Count()} ({g.Sum(x => x.Length):0} m, y {g.SelectMany(x => x.way.points).Min(p => p.y):0}-{g.SelectMany(x => x.way.points).Max(p => p.y):0})")));
            Console.WriteLine("  things " + string.Join(", ", c.FurnitureByKind().Select(k => $"{k.Key} {k.Value}")));
            Console.WriteLine("  plots " + string.Join(", ", c.CountByType().Select(k => $"{k.Key} {k.Value}")) + "; smoky " + c.plots.Count(p => p.type.smoky));
        }
    }
}
