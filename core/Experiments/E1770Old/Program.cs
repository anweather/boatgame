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
        if (args[0] == "eyes") EyesTold.Said(int.Parse(args[1]), int.Parse(args[2]));
        if (args[0] == "landing") LandingAsked.Said(int.Parse(args[1]), int.Parse(args[2]), float.Parse(args[3]));
        if (args[0] == "shores") ShoresHeld.Said(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]));
        if (args[0] == "home") HomeTried.Sheet(args[1]);
        if (args[0] == "bits") Bits.Said(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]));
        if (args[0] == "near") Tried.Near(int.Parse(args[1]));
        if (args[0] == "try") Tried.Eyes(int.Parse(args[1]), args.Skip(2).Select(int.Parse).ToArray());
        if (args[0] == "leave") Tried.Leaving(int.Parse(args[1]), args.Skip(2).Select(int.Parse).ToArray());
        if (args[0] == "walk") Tried.Walk(int.Parse(args[1]), args[2] == "on", args.Skip(3).Select(int.Parse).ToArray());
        if (args[0] == "homes") HomesAsked.Said(int.Parse(args[1]), int.Parse(args[2]));
        if (args[0] == "count") Counted.Run(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), args[4] == "on");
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
        foreach (var said in args.Where(a => !a.Contains('=')))
        {
            var r = Asked(said);
            var today = IslandMaker.Fitted(r, out _);
            r = today.recipe.Copied();
            r.Years = OldLandKind.YearsOf(r);
            var asked = OldLandKind.Of(r.biome).Asked(r);
            foreach (var d in dials)
            {
                var f = typeof(AgesAsked).GetField(d[0]);
                f.SetValue(asked, Convert.ChangeType(d[1], f.FieldType, System.Globalization.CultureInfo.InvariantCulture));
            }
            var before = Process.GetCurrentProcess().TotalProcessorTime;
            var worn = new OldLand(r, asked, null, out _, out var beds);
            double ms = (Process.GetCurrentProcess().TotalProcessorTime - before).TotalMilliseconds;
            float cell = 4f, reach = Mathf.Ceil(r.radius * 1.5f / cell) * cell;
            var a = Relief.Of(p => today.Natural(p), reach, cell);
            var b = Relief.Of(p => Mathf.Max(today.Natural(p) + worn.By(p), Mathf.Min(today.Natural(p), 0.25f)), reach, cell);
            Console.WriteLine($"{said}: {worn.Wide} cells of {worn.Cell} m, {ms:0} ms, {asked.years} years, peak {a.peak:0} to {b.peak:0}, {beds.all.Count} streams");
            Console.WriteLine(Reading.Head);
            Console.WriteLine(Reading.Of(a).Row("today"));
            Console.WriteLine(Reading.Of(b).Row("worn"));
            Relief.Row(new List<Picture> { a.Hillshade(700), b.Hillshade(700) }).Save(Path.Combine(folder, said.Replace(':', '-') + ".png"));
        }
    }
}
