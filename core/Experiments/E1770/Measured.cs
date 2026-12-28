// The worn islands measured (#1770): beside Moorea and Kauai as #1543 did, how far a small nudge of the start moves the ground, what the shore ring and the landings keep, and what each step takes.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Measured
{
    public static void Run(string folder, string real)
    {
        Console.WriteLine(Reading.Head);
        foreach (string name in new[] { "moorea", "kauai" }) Console.WriteLine(Reading.Of(Relief.Real(real, name)).Row(name));
        foreach (string isle in new[] { "dome", "valley" })
        {
            Func<AgesAsked> ask = () => isle == "dome" ? Asked.OfDome(4f, 60f) : Asked.OfValley(6f, 60f);
            var a = ask();
            Console.WriteLine(Reading.Of(Program.Grid(a, a.ground)).Row(isle + ", today"));
            var kept = new List<Picture> { Program.Grid(a, a.ground).Hillshade(620) };
            foreach (int years in new[] { 10000, 25000, 50000 })
            {
                a.years = years;
                var of = new StreamBeds(new LongAges(a), 12000.0).Whole();
                Console.WriteLine(Reading.Of(Program.Grid(a, of)).Row($"{isle}, {years} years"));
                kept.Add(Program.Grid(a, of).Hillshade(620));
            }
            Relief.Row(kept).Save(Path.Combine(folder, isle + "-years.png"));
            a = ask();
            double before = Program.Spent();
            var ages = new LongAges(a);
            double aged = Program.Spent() - before;
            var beds = new StreamBeds(ages, 12000.0);
            var island = beds.Whole();
            Console.WriteLine($"{isle}: {a.wide} cells wide; the ages {aged:0} ms, the beds {Program.Spent() - before - aged:0} ms; peak {a.ground.Max() / 65536.0:0} to {island.Max() / 65536.0:0} m; {beds.all.Count} streams, {beds.all.Count(s => s.into >= 0)} of them join another; the longest {beds.all.Max(s => s.many) * 2} m");
            Nudge(ask, a, island, "every other cell by a 65th of a millimetre", c => c % 2 == 0 ? 1 : 0);
            Nudge(ask, a, island, "one cell in a hundred by a centimetre", c => Seeded.Grain(5, c, 1) < 0.01f ? 655 : 0);
            if (isle == "dome") Shore(a, beds, island);
        }
    }

    static void Nudge(Func<AgesAsked> ask, AgesAsked a, int[] island, string how, Func<int, int> by)
    {
        var b = ask();
        for (int c = 0; c < b.ground.Length; c++) if (b.ground[c] > 65536) b.ground[c] += by(c);
        var other = new StreamBeds(new LongAges(b), 12000.0).Whole();
        var off = Enumerable.Range(0, island.Length).Where(c => a.ground[c] > 0).Select(c => Math.Abs(other[c] - (double)island[c]) / 65536.0).OrderBy(d => d).ToArray();
        Console.WriteLine($"  nudged, {how}: half the land moves under {off[off.Length / 2] * 100:0.00} cm, 99 in 100 under {off[off.Length * 99 / 100] * 100:0.0} cm, 999 in 1000 under {off[off.Length * 999 / 1000]:0.00} m, the most {off[off.Length - 1]:0.0} m");
    }

    static void Shore(AgesAsked a, StreamBeds beds, int[] island)
    {
        var shape = Asked.DomeShape();
        float half = a.wide / 2 * a.cell / 256f;
        Func<Vector2, float> now = p =>
        {
            float was = shape.Natural(p);
            double x = (p.x + half) * 256.0, y = (p.y + half) * 256.0;
            return was + (float)((beds.On(island, x, y) - beds.On(a.ground, x, y)) / 65536.0);
        };
        IslandGround Of(Func<Vector2, float> ground, Vector2 p)
        {
            float h = ground(p), inland = shape.Inland(p, out _);
            if (h < 0f && inland <= 0f) return shape.ReefAt(p, inland) > 0.5f ? IslandGround.Reef : h > -4f ? IslandGround.Shallows : IslandGround.Deep;
            float gx = ground(p + new Vector2(2f, 0f)) - ground(p - new Vector2(2f, 0f)), gz = ground(p + new Vector2(0f, 2f)) - ground(p - new Vector2(0f, 2f));
            return shape.LandAt(p, h, Mathf.Sqrt(gx * gx + gz * gz) / 4f, shape.BeachAt(p));
        }
        var before = IslandCheck.Landings(shape.Natural, p => Of(shape.Natural, p), shape.recipe.Reach);
        var after = IslandCheck.Landings(now, p => Of(now, p), shape.recipe.Reach);
        int ring = 0, moved = 0;
        for (int c = 0; c < island.Length; c++)
        {
            float inland = shape.Inland(Asked.At(a, c), out _);
            if (inland <= 0f || inland > 12f) continue;
            ring++;
            if (Math.Abs(island[c] - a.ground[c]) > 6554) moved++;
        }
        Console.WriteLine($"  landings {before.Count} before, {after.Count} after; of the 12 m next to the sea {100.0 * moved / ring:0.0}% moved by more than 10 cm");
    }
}
