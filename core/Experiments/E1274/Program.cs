// Experiment #1274: can the islands be told apart from the sea? `draw <folder> <seed> <key>` draws one as the raft's deck sees it. dotnet run --project core/Experiments/E1274 -c Release -- <what> <folder> ...
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static readonly float[] Asked = { 1000f, 2500f, 5000f, 10000f, 20000f };

    public static int Main(string[] args)
    {
        PlanFacesFilled.Fill();
        string what = args[0], folder = args[1];
        Directory.CreateDirectory(folder);
        Isle.Kept = Path.Combine(folder, "kept");
        Isle.StandIns = Environment.GetEnvironmentVariable("STAND_IN") == "1";
        switch (what)
        {
            case "quiz": Quiz.Write(folder); break;
            case "sheet": Marks.Sheet(folder, args[2]); break;
            case "marks": Marks.Tally(int.Parse(args[2]), int.Parse(args[3])); break;
            case "draw": Drawn(folder, int.Parse(args[2]), args.Skip(3).Select(int.Parse).ToList()); break;
            case "numbers":
            {
                bool marked = args[3] == "after";
                Keep(folder, $"numbers-{args[3]}", Numbers.Say(Sampled(int.Parse(args[2]), marked), marked ? "with a mark each" : "as they are"));
                break;
            }
            case "ways":
            {
                bool marked = args[2] == "after";
                var worlds = Enumerable.Range(1, 5).AsParallel().AsOrdered().Select(World1.Of).ToList();
                Keep(folder, $"ways-{args[2]}", Numbers.OnTheWays(worlds, (w, p) => Made(w.Isle(p), marked)));
                break;
            }
            case "pairs": Pairs(folder, Sampled(60), args.Length > 2 ? int.Parse(args[2]) : 3); break;
            case "score": Scored(args[2], Sampled(60)); break;
            case "approach": Keep(folder, "approach", Approach.Say(folder, int.Parse(args[2]), int.Parse(args[3]))); break;
            case "sights": Sights.Sheet(folder, int.Parse(args[2])); break;
            case "white": White.Sheet(folder, int.Parse(args[2])); break;
            case "own-cost": Keep(folder, "own-cost", OwnShape.Cost(args.Length > 2 ? int.Parse(args[2]) : 6)); break;
            case "own-wanted": Keep(folder, "own-wanted", OwnShape.Wanted()); break;
            case "own-cities": Keep(folder, "own-cities", OwnShape.Cities()); break;
            case "list":
                foreach (var isle in World1.Of(int.Parse(args[2])).Sample(60)) Console.WriteLine($"{isle.id} {isle.placed.recipe.Line()} {isle.placed.sea}");
                break;
        }
        return 0;
    }

    static void Keep(string folder, string name, string said)
    {
        File.WriteAllText(Path.Combine(folder, name + (Isle.StandIns ? "-stand-in" : "") + ".md"), said);
        Console.WriteLine(said);
    }

    static Isle Made(Isle i, bool marked)
    {
        if (marked) i.MakeMarked();
        else i.Make();
        return i;
    }

    static List<Isle> Sampled(int each, bool marked = false)
    {
        var isles = Enumerable.Range(1, 5).AsParallel().AsOrdered().SelectMany(s => World1.Of(s).Sample(each)).ToList();
        Work.Each(isles, i => Made(i, marked));
        return isles;
    }

    static void Scored(string file, List<Isle> isles)
    {
        foreach (var line in File.ReadAllLines(file))
        {
            var w = line.Split(' ');
            Outline Of(string id) => Outline.Of(isles.First(i => i.id == id).coarse, 5000f, 0f);
            Console.WriteLine($"{w[0]} {Outline.Alike(Of(w[2]), Of(w[3])):0.00} {Outline.AlikeByWhatStandsOut(Of(w[2]), Of(w[3])):0.00}");
        }
    }

    static void Pairs(string folder, List<Isle> isles, int draw)
    {
        const float From = 5000f;
        var noon = Lit.Noon();
        var seen = isles.Where(i => Outline.Of(i.coarse, From, 0f).top >= Tells.Least).ToList();
        var outlines = seen.Select(i => Outline.Of(i.coarse, From, 0f)).ToList();
        var all = new List<(float v, int a, int b)>();
        for (int k = 0; k < 4000; k++)
        {
            int a = (int)(Seeded.Unit(draw, k, 1) * seen.Count), b = (int)(Seeded.Unit(draw, k, 2) * seen.Count);
            if (a != b) all.Add((Outline.Alike(outlines[a], outlines[b]), a, b));
        }
        all.Sort((x, y) => x.v.CompareTo(y.v));
        const int W = 420, H = 90;
        var sheet = new Picture((W * 2 + 20) * 2, (H + 6) * 10);
        var said = new List<string>();
        for (int k = 0; k < 20; k++)
        {
            float want = Mathf.Lerp(0.2f, 0.97f, Seeded.Unit(draw + 2, k));
            var p = all.OrderBy(x => Mathf.Abs(x.v - want)).First();
            all.Remove(p);
            int x0 = (k / 10) * (W * 2 + 20), y0 = k % 10 * (H + 6);
            Look.Paste(sheet, Look.Draw(seen[p.a].coarse, From, 0f, noon, W, H, 2, 0.85f), x0, y0);
            Look.Paste(sheet, Look.Draw(seen[p.b].coarse, From, 0f, noon, W, H, 2, 0.85f), x0 + W + 4, y0);
            sheet.Number(x0 + 4, y0 + 4, k + 1, 3);
            said.Add($"{k + 1}: {p.v:0.00} {seen[p.a].id} {seen[p.b].id}");
        }
        sheet.Save(Path.Combine(folder, $"twenty-pairs-{draw}.png"));
        File.WriteAllLines(Path.Combine(folder, $"twenty-pairs-{draw}.txt"), said);
    }

    static void Drawn(string folder, int seed, List<int> keys)
    {
        var w = World1.Of(seed);
        var lits = new[] { Lit.Noon(), Lit.Low() };
        var isles = keys.Count > 0 ? w.placed.Where(p => keys.Contains(p.key)).Select(w.Isle).ToList() : w.Sample(4);
        foreach (var isle in isles)
        {
            isle.Make();
            const int W = 960, H = 200;
            var sheet = new Picture(W * 2 + 8, (H + 8) * Asked.Length);
            for (int r = 0; r < Asked.Length; r++)
            {
                float d = Asked[Asked.Length - 1 - r];
                for (int c = 0; c < 2; c++) Look.Paste(sheet, Look.Draw(isle.At(d), d, 180f, lits[c], W, H, 1, 0.8f), c * (W + 8), r * (H + 8));
            }
            string file = Path.Combine(folder, $"{seed}-{isle.placed.key}.png");
            sheet.Save(file);
            Console.WriteLine($"{isle.Line()}, {isle.shape.recipe.biome.name}: {isle.coarse.points} points, {isle.coarse.triangles} triangles; {file}");
        }
    }
}
