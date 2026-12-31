// Every made island shaped by thousands of years of water (#1770, -old-land), looked at from above and counted: `sheet <folder> <biome:form:seed:radius:peak ...>` hillshades today beside worn, with any dial of the kind as name=value.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args[0] == "sheet") Sheet(args[1], args.Skip(2).ToArray());
        if (args[0] == "list")
            for (int w = int.Parse(args[1]); w <= int.Parse(args[2]); w++)
                foreach (var p in IslandLayout.All(w, IslandWorld.Current.HandMade(w)))
                    if (OldLandKind.YearsOf(p.recipe) > 0) Console.WriteLine($"{w}:{p.key} {p.recipe.biome.id} {p.recipe.form} {p.recipe.radius:0} {p.recipe.peak:0} wet {p.recipe.wetness:0.00}");
        if (args[0] == "eyes") EyesTold.Said(int.Parse(args[1]), int.Parse(args[2]));
        if (args[0] == "walk") Walks.Said(int.Parse(args[1]), int.Parse(args[2]), args[3] == "on", args.Length > 4 ? int.Parse(args[4]) : 9);
        if (args[0] == "landing") LandingAsked.Said(int.Parse(args[1]), int.Parse(args[2]), float.Parse(args[3]));
        if (args[0] == "shores") ShoresHeld.Said(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]));
        if (args[0] == "steep") Steep.Said(args[1], int.Parse(args[2]), int.Parse(args[3]));
        if (args[0] == "drawn") Drawn.Said(int.Parse(args[1]), args[2] == "on", args.Skip(3).Select(int.Parse).ToArray());
        if (args[0] == "weigh") RockWeighed.Said(int.Parse(args[1]), args[2] == "on", args.Skip(3).Select(int.Parse).ToArray());
        if (args[0] == "afar") RockWeighed.Afar(int.Parse(args[1]), int.Parse(args[2]), args.Skip(3).Select(a => float.Parse(a)).ToArray());
        if (args[0] == "whole") RockWeighed.Whole(int.Parse(args[1]), int.Parse(args[2]));
        if (args[0] == "stages") Raised.Said(int.Parse(args[1]), args[2] == "on", int.Parse(args[3]), args.Skip(4).Select(int.Parse).ToArray());
        if (args[0] == "asked") Drawn.Asked(int.Parse(args[1]), int.Parse(args[2]));
        if (args[0] == "home") HomeTried.Sheet(args[1]);
        if (args[0] == "bits") Bits.Said(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), args.Length > 4);
        if (args[0] == "cost") Bits.Cost(args.Skip(1).ToArray());
        if (args[0] == "near") Tried.Near(int.Parse(args[1]));
        if (args[0] == "try") Tried.Eyes(int.Parse(args[1]), args.Skip(2).Select(int.Parse).ToArray());
        if (args[0] == "leave") Tried.Leaving(int.Parse(args[1]), args.Skip(2).Select(int.Parse).ToArray());
        if (args[0] == "gowalk") Tried.Walk(int.Parse(args[1]), args[2] == "on", args.Skip(3).Select(int.Parse).ToArray());
        if (args[0] == "watered") Watered.Said(int.Parse(args[1]), int.Parse(args[2]), args.Length > 3 && args[3] == "great", args.Skip(3).Where(a => a != "great").Select(int.Parse).ToArray());
        if (args[0] == "bank") BankEyes.Said(int.Parse(args[1]), int.Parse(args[2]));
        if (args[0] == "homes") HomesAsked.Said(int.Parse(args[1]), int.Parse(args[2]));
        if (args[0] == "count") Counted.Run(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), args[4] == "on", args.Length > 5);
    }

    static IslandRecipe Asked(string said)
    {
        var w = said.Split(':');
        if (w.Length == 2) return IslandLayout.All(int.Parse(w[0]), IslandWorld.Current.HandMade(int.Parse(w[0]))).Find(p => p.key == int.Parse(w[1])).recipe;
        var r = IslandRecipe.Of(Biomes.Find(w[0]), int.Parse(w[2]), IslandScale.Large);
        r.form = Enum.Parse<Landform>(w[1]);
        r.radius = float.Parse(w[3]);
        r.peak = float.Parse(w[4]);
        r.stretch = Mathf.Min(r.stretch, 1.4f);
        return r;
    }

    static void Sheet(string folder, string[] args)
    {
        Directory.CreateDirectory(folder);
        var dials = args.Where(a => a.Contains('=')).Select(a => a.Split('=')).ToList();
        System.Threading.Tasks.Parallel.ForEach(args.Where(a => !a.Contains('=')), new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 4 }, said =>
        {
            var r = Asked(said);
            var today = IslandMaker.Fitted(r, out _);
            r = today.recipe.Copied();
            r.Aged();
            if (Environment.GetEnvironmentVariable("COAST") is { } coast) r.coast = float.Parse(coast, System.Globalization.CultureInfo.InvariantCulture);
            YoungLand.Know(r);
            var young = new IslandShape(r.Young());
            var asked = OldLandKind.Of(r.biome).Asked(r);
            foreach (var d in dials)
            {
                var f = typeof(AgesAsked).GetField(d[0]);
                f.SetValue(asked, Convert.ChangeType(d[1], f.FieldType, System.Globalization.CultureInfo.InvariantCulture));
            }
            var before = Process.GetCurrentProcess().TotalProcessorTime;
            var worn = new OldLand(r, asked, r.First, out _, out var beds);
            double ms = (Process.GetCurrentProcess().TotalProcessorTime - before).TotalMilliseconds;
            float cell = 4f, reach = Mathf.Ceil(Mathf.Max(r.OwnLandReach, today.recipe.OwnLandReach) * 0.92f / cell) * cell;
            var a = Relief.Of(p => today.Natural(p), reach, cell);
            var made = r.form == Landform.Valleys ? new IslandShape(r) : null;
            var b = Relief.Of(p => made != null ? made.Natural(p) : Mathf.Max(young.Natural(p) + worn.By(p), Mathf.Min(young.Natural(p), 0.25f)), reach, cell);
            Console.WriteLine($"{said}: {worn.Wide} cells of {worn.Cell} m, {ms:0} ms, {asked.years} years, peak {a.peak:0} to {b.peak:0}, {beds.all.Count} streams, lakes {string.Join(", ", worn.lakes.ConvertAll(l => $"{l.why} {l.area:0} m2 at {l.surface:0}"))}");
            var mouths = beds.all.FindAll(q => q.into < 0 && q.water[q.many - 1] > 25000.0);
            double Share(ShorePlace place) => mouths.Sum(q => young.Told.PlaceAt(IslandShape.Bearing(worn.At(q.x[q.many - 1], q.y[q.many - 1]))) == place ? q.water[q.many - 1] : 0.0) / Math.Max(1.0, mouths.Sum(q => q.water[q.many - 1]));
            Console.WriteLine($"{said} MOUTHS {mouths.Count}, of their water in bays {Share(ShorePlace.Bay):0.00}, straight {Share(ShorePlace.Straight):0.00}, at points {Share(ShorePlace.Point):0.00}");
            string Flat(Func<Vector2, float> h)
            {
                int n = 0, all = 0;
                for (float y = -reach; y < reach; y += 8f)
                    for (float x = -reach; x < reach; x += 8f)
                    {
                        var q = new Vector2(x, y);
                        if (h(q) < 1.5f) continue;
                        all++;
                        float dx = h(q + Vector2.right * 3f) - h(q - Vector2.right * 3f), dy = h(q + Vector2.up * 3f) - h(q - Vector2.up * 3f);
                        if (dx * dx + dy * dy < 1.44f) n++;
                    }
                return $"{n * 0.0064:0} of {all * 0.0064:0} ha flat";
            }
            Console.WriteLine($"{said} FLAT today {Flat(today.Natural)}, new {Flat(p => made != null ? made.Natural(p) : young.Natural(p) + worn.By(p))}");
            Console.WriteLine(Reading.Head);
            Console.WriteLine(Reading.Of(a).Row("today"));
            Console.WriteLine(Reading.Of(b).Row("worn"));
            Relief.Row(new List<Picture> { a.Hillshade(700), b.Hillshade(700) }).Save(Path.Combine(folder, said.Replace(':', '-') + ".png"));
        });
    }
}
