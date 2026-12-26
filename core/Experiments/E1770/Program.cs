// Experiment #1770: erosion, one rule with two clocks. The long ages on two islands, a storm along a stream, measured beside Moorea and Kauai, with pictures. dotnet run --project core/Experiments/E1770 -c Release -- <what> <folder> ...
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
        string what = args[0], folder = args[1];
        Directory.CreateDirectory(folder);
        if (what == "look") Look(folder, args);
    }

    public static double Spent() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    public static Relief Grid(AgesAsked a, int[] ground)
    {
        var r = new Relief(a.wide, a.wide, a.cell / 256f) { origin = Asked.At(a, 0) };
        for (int c = 0; c < ground.Length; c++) r.h[c] = ground[c] / 65536f;
        r.Peaked();
        return r;
    }

    static void Look(string folder, string[] args)
    {
        foreach (string isle in new[] { "dome", "valley" })
        {
            if (args.Length > 2 && args[2] != isle) continue;
            var a = isle == "dome" ? Asked.OfDome(4f, 60f) : Asked.OfValley(6f, 60f);
            for (int k = 3; k < args.Length; k++)
            {
                var kv = args[k].Split('=');
                typeof(AgesAsked).GetField(kv[0]).SetValue(a, int.Parse(kv[1]));
            }
            double before = Spent();
            var ages = new LongAges(a);
            Console.WriteLine($"{isle}: {a.wide} wide, {Spent() - before:0} ms");
            var was = Grid(a, a.ground);
            before = Spent();
            var beds = new StreamBeds(ages, 12000.0);
            var laid = beds.Whole();
            Console.WriteLine($"{beds.all.Count} streams, {Spent() - before:0} ms; the longest {beds.all.Max(b => b.many) * 2} m");
            var now = Grid(a, laid);
            Console.WriteLine($"peak {was.peak:0} to {now.peak:0}");
            Console.WriteLine(Reading.Head);
            Console.WriteLine(Reading.Of(was).Row("today"));
            Console.WriteLine(Reading.Of(now).Row("worn"));
            Relief.Row(new List<Picture> { was.Hillshade(800), now.Hillshade(800) }).Save(Path.Combine(folder, isle + ".png"));
        }
    }
}
