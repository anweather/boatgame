// The whales one world's passages meet and the whales' roads about home, worked out once and kept as text, for a road is bent by the islands' own plans and takes minutes to find.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class WhalesMet
{
    public const float Seen = 1500f, About = 14000f;

    readonly Dictionary<(string crew, int number), List<(int sample, long group, float off)>> met = new();
    readonly List<Vector2> road = new();

    static string N(double x) => x.ToString("0.#", CultureInfo.InvariantCulture);

    static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    public static void Write(string sailed, string into, int world)
    {
        Directory.CreateDirectory(into);
        var roads = new WhaleRoads(world, GameDay.Seconds);
        var lines = new HashSet<string>();
        var home = World.HomeCentre;
        for (int r = 0; r < World.SquaresNorthSouth - 1; r++)
            if (Mathf.Abs(World.South + (r + 1) * World.Square - home.y) < About) Road(r, (home.x - World.West) / World.Square);
        for (int c = 0; c < World.SquaresAround; c++)
            if (Mathf.Abs(World.Toward(home.x, World.West + c * World.Square)) < About) Road(World.SquaresNorthSouth - 1 + c, (home.y - World.South) / World.Square - 1f);
        void Road(int r, float middle)
        {
            for (float e = middle - 2f; e <= middle + 2f; e += 0.01f) lines.Add($"road {N(World.Wrap(roads.At(r, e)).x)} {N(World.Wrap(roads.At(r, e)).y)}");
        }
        var groups = new List<WhaleGroup>();
        foreach (var p in Sailings.Read(sailed).Where(p => p.world == world))
            for (int k = 0; k < p.way.Count; k++)
            {
                roads.Near(p.way[k].at, Seen, p.way[k].world, groups);
                foreach (var g in groups) lines.Add($"met {p.crew} {p.number} {k} {g.Key} {N(World.Distance(roads.PlaceAt(g.road, g.place, p.way[k].world), p.way[k].at))}");
            }
        File.WriteAllLines(Path.Combine(into, $"{world}.txt"), lines);
        Console.WriteLine($"world {world}: {lines.Count} lines");
    }

    public static WhalesMet Read(string folder, int world)
    {
        var all = new WhalesMet();
        foreach (var w in File.ReadLines(Path.Combine(folder, $"{world}.txt")).Select(l => l.Split(' ')))
            if (w[0] == "road") all.road.Add(new Vector2(F(w[1]), F(w[2])));
            else
            {
                var key = (w[1], int.Parse(w[2]));
                if (!all.met.TryGetValue(key, out var some)) all.met[key] = some = new();
                some.Add((int.Parse(w[3]), long.Parse(w[4]), F(w[5])));
            }
        return all;
    }

    public float OffARoad(Vector2 at) => road.Min(r => World.Distance(r, at));

    public IEnumerable<(int sample, long group, float off)> On(PassageSailed p) => met.TryGetValue((p.crew, p.number), out var some) ? some : Enumerable.Empty<(int, long, float)>();
}
