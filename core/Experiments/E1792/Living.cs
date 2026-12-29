// The living land of an island (#1807) written for living.py to paint, with its reasons in a table: e1792 living <folder> <seed>.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Living
{
    static double Spent() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    public static LivingLand Of(int seed, out double took)
    {
        var read = new LandRead(new FreshLand(Program.Island(seed), GroundLayers.WeatherFrom(seed), CityRecipes.Kept("chalk")));
        double began = Spent();
        var living = new LivingLand(read);
        took = Spent() - began;
        return living;
    }

    public static void Write(string folder, int seed)
    {
        Of(seed, out _);
        var living = Of(seed, out double took);
        Write(folder, seed, living);
        Said(seed, living, took);
    }

    public static void Write(string folder, int seed, LivingLand living)
    {
        var read = living.read;
        var h = living.Land;
        Maps.Field(folder + "/worn.f32", h);
        foreach (var (name, field) in new[] { ("wet", living.wet), ("soil", living.soil), ("sun", living.sun), ("salt", living.salt), ("herds", living.herds) }) Maps.Field($"{folder}/{name}.f32", field);
        File.WriteAllBytes(folder + "/grows.u8", living.grows.Select(g => (byte)g).ToArray());
        var o = new StringBuilder($"{{\"seed\":{seed},\"wide\":{h.wide},\"cell\":{Maps.N(h.cell)},\"from\":{Maps.P(h.from)},\"wind\":{Maps.P(read.land.weatherFrom * 100f)},\"quay\":{Maps.P(read.harbour.shore)}");
        o.Append(",\"streams\":[" + string.Join(",", read.land.streams.all.Select(s => $"{{\"half\":{Maps.N(FreshLand.Half(s, s.many - 1))},\"line\":[{string.Join(",", Enumerable.Range(0, s.many).Where(k => k % 3 == 0 || k == s.many - 1).Select(k => Maps.P(read.land.Station(s, k))))}]}}")) + "]");
        o.Append(",\"trees\":[" + string.Join(",", living.trees.Select(t => $"{{\"at\":{Maps.P(t.at)},\"crown\":{Maps.N(t.crown)},\"why\":\"{t.why}\"}}")) + "]");
        o.Append(",\"places\":[" + string.Join(",", living.beasts.places.Select(p => $"{{\"haunt\":\"{p.haunt}\",\"at\":{Maps.P(p.at)},\"why\":\"{p.why}\"}}")) + "]");
        o.Append(",\"tracks\":[" + string.Join(",", living.beasts.tracks.Select(t => $"{{\"trod\":{t.trod},\"line\":[{string.Join(",", t.line.Select(Maps.P))}]}}")) + "]}");
        File.WriteAllText(folder + "/living.json", o.ToString());
    }

    static void Said(int seed, LivingLand living, double took)
    {
        var read = living.read;
        int dry = living.grows.Count(g => g != Grows.Nothing);
        Console.WriteLine($"living, seed {seed}: {took:0.00} s of planning; {string.Join(", ", living.grows.Where(g => g != Grows.Nothing).GroupBy(g => g).OrderByDescending(g => g.Count()).Select(g => $"{g.Key} {100f * g.Count() / dry:0}%"))}");
        foreach (var t in living.trees) Console.WriteLine($"  tree {t.at.x:0},{t.at.y:0} {t.size:0.00}: {t.why}; {(t.at - read.harbour.shore).magnitude:0} m from the quay");
        foreach (var g in living.beasts.places.GroupBy(p => p.haunt)) Console.WriteLine($"  {g.Key} {g.Count()}: {string.Join(" ", g.Select(p => $"{p.at.x:0},{p.at.y:0}"))}");
        Console.WriteLine($"  {living.beasts.tracks.Count} tracks, {living.beasts.tracks.Sum(t => Length(t.line)):0} m, the steepest {living.beasts.tracks.Select(t => living.beasts.Steepest(t.line)).DefaultIfEmpty().Max():0.00}");
    }

    public static float Length(List<Vector2> line) => Enumerable.Range(1, Math.Max(0, line.Count - 1)).Sum(k => (line[k] - line[k - 1]).magnitude);
}
