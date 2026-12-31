// The passages of a played crew as text, one line a passage and one a moment, so that they are played once and counted often.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class PassageSailed
{
    public int world, number;
    public string crew, thing;
    public double played;
    public long isle;
    public Vector2 from, to, thingAt;
    public readonly List<Passage.Moment> way = new();

    public bool Homeward => World.Distance(to, IslandPlan.Home(world).DockHead) < 1f;
}

public static class Sailings
{
    public const float Hours = 3f;

    static string N(double x) => x.ToString("0.###", CultureInfo.InvariantCulture);

    static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    public static void Write(string folder, int world, string crew)
    {
        Walk.Hour = Hours * 3600f;
        var w = new Walk(world, crew[0] - '0', crew.Contains('s'), crew.Contains('d'), crew.Contains('m'));
        w.Plays();
        var lines = new List<string>();
        foreach (var s in w.sailings)
        {
            lines.Add($"passage {N(s.played)} {s.isle} {N(s.from.x)} {N(s.from.y)} {N(s.to.x)} {N(s.to.y)} {(s.thing == null ? "0 0 -" : $"{N(s.thing.at.x)} {N(s.thing.at.y)} {HalfWay.Things[s.thing.thing]}")}");
            foreach (var m in s.way) lines.Add($"{N(m.at.x)} {N(m.at.y)} {N(m.wind.x)} {N(m.wind.y)} {N(m.world)} {N(m.plain)} {N(m.hurried)} {N(m.level)} {N(m.off)} {N(m.speed)} {N(m.hour)} {(int)m.signs}");
        }
        Directory.CreateDirectory(folder);
        File.WriteAllLines(Path.Combine(folder, $"{world}-{crew}.txt"), lines);
        Console.WriteLine($"world {world} {crew}: {w.sailings.Count} passages in {w.played / 60.0:0} minutes");
    }

    public static List<PassageSailed> Read(string folder)
    {
        var all = new List<PassageSailed>();
        foreach (var file in Directory.GetFiles(folder, "*.txt").OrderBy(f => f, StringComparer.Ordinal))
        {
            var name = Path.GetFileNameWithoutExtension(file).Split('-');
            int number = 0;
            foreach (var line in File.ReadLines(file))
            {
                var w = line.Split(' ');
                if (w[0] == "passage")
                {
                    all.Add(new PassageSailed { world = int.Parse(name[0]), crew = name[1], number = ++number, played = F(w[1]), isle = long.Parse(w[2]), from = new(F(w[3]), F(w[4])), to = new(F(w[5]), F(w[6])), thingAt = new(F(w[7]), F(w[8])), thing = w[9] == "-" ? null : string.Join(" ", w.Skip(9)) });
                    continue;
                }
                all[^1].way.Add(new Passage.Moment { at = new(F(w[0]), F(w[1])), wind = new(F(w[2]), F(w[3])), world = double.Parse(w[4], CultureInfo.InvariantCulture), plain = F(w[5]), hurried = F(w[6]), level = F(w[7]), off = F(w[8]), speed = F(w[9]), hour = F(w[10]), signs = (Hurry.Why)int.Parse(w[11]) });
            }
        }
        return all;
    }
}
