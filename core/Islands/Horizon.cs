// The horizon census: from points spread over the sea, how many islands a crew could see, by eye height and air. An island counts when its top stands over the curve of the world from the eye (the new game's radius), its contrast through the air is over a fifth (the clear day's 60 km reach, the damp day's 18 km) and it is wide enough to notice (over 0.1 degree, about three pixels at 1440p).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Horizon
{
    public static float WorldRadius = WorldShapes.NewGameKm * 1000f;
    public const float Noticed = 0.2f, Widest = 0.0017f, Trees = 16f;

    public struct Spot
    {
        public Vector2 at;
        public float top, width;
    }

    public static List<Spot> Today(int seed)
    {
        var spots = new List<Spot>();
        for (int j = -World.SquaresNorthSouth / 2; j < World.SquaresNorthSouth / 2; j++)
            for (int i = -World.SquaresAround / 2; i < World.SquaresAround / 2; i++)
            {
                var p = IslandPlan.For(seed, i, j);
                if (p == null) continue;
                var r = IslandRecipe.Roll(seed, i, j);
                spots.Add(new Spot { at = p.centre, top = r.peak + (r.biome.growth.Length > 0 ? Trees : 0f), width = 2f * r.radius * Mathf.Sqrt(r.stretch) });
            }
        return spots;
    }

    public static int Seen(List<Spot> spots, Vector2 eye, float eyeHeight, float reach)
    {
        int n = 0;
        float horizon = Mathf.Sqrt(2f * WorldRadius * eyeHeight);
        float hazeLimit = reach * Mathf.Log(1f / Noticed);
        foreach (var s in spots)
        {
            float d = World.Distance(eye, s.at) - s.width * 0.5f;
            if (d < 300f) continue;
            if (d > horizon + Mathf.Sqrt(2f * WorldRadius * s.top)) continue;
            if (d > hazeLimit) continue;
            if (s.width / d < Widest) continue;
            n++;
        }
        return n;
    }

    public static void Report(int seed)
    {
        Report("today's layout (6 km squares, 62% hold one)", Today(seed), seed);
        Console.WriteLine();
        foreach (var km in new[] { WorldShapes.NewGameKm, 600f })
        {
            WorldRadius = km * 1000f;
            Seascapes(seed);
            Console.WriteLine();
        }
    }

    static void Seascapes(int seed)
    {
        var placed = IslandLayout.All(seed, Avoid(seed));
        Report("seascapes (open ocean, scattered seas, archipelagos)", Spots(placed), seed);
        foreach (var sea in new[] { Seascape.Open, Seascape.Scattered, Seascape.Archipelago })
            Console.WriteLine($"{sea}: {placed.Count(p => p.sea == sea)} islands");
        Console.WriteLine();
        Console.WriteLine("Seen from the deck in clear air, by the seascape the boat is in:");
        var spots = Spots(placed);
        foreach (var sea in new[] { Seascape.Open, Seascape.Scattered, Seascape.Archipelago })
        {
            var counts = new List<int>();
            for (int k = 0; k < 4000 && counts.Count < 600; k++)
            {
                var e = new Vector2(World.West + Seeded.Unit(seed, k, 73) * World.Around, World.South + Seeded.Unit(seed, k, 74) * World.NorthSouth);
                int i = Mathf.FloorToInt(e.x / IslandRecipe.Square + 0.5f), j = Mathf.FloorToInt(e.y / IslandRecipe.Square + 0.5f);
                if (IslandLayout.SeaOf(seed, i, j) != sea || spots.Any(s => World.Distance(e, s.at) < s.width * 0.6f + 200f)) continue;
                counts.Add(Seen(spots, e, 2.5f, Air.ClearReach));
            }
            counts.Sort();
            Console.WriteLine($"  {sea}: none in sight {100f * counts.Count(c => c == 0) / counts.Count:0}% of the time, median {counts[counts.Count / 2]}, most {counts[^1]}");
        }
    }

    public static void Dials(int seed)
    {
        var placed = IslandLayout.All(seed, Avoid(seed));
        Console.WriteLine("# Emptying the horizon without moving it: dials on the seascapes, from the deck in the given air");
        Console.WriteLine("| world | dial | open ocean: none in sight | scattered: median | archipelago: median | islands |");
        Console.WriteLine("|---|---|---|---|---|---|");
        foreach (var (km, name, peaks, reach, keepScattered) in new (float, string, float, float, float)[]
        {
            (2000f, "as built", 1f, Air.ClearReach, 1f),
            (2000f, "everyday haze 25 km", 1f, 25000f, 1f),
            (2000f, "everyday haze 15 km", 1f, 15000f, 1f),
            (2000f, "lower islands (peaks x0.6)", 0.6f, Air.ClearReach, 1f),
            (2000f, "sparser scattered seas (half)", 1f, Air.ClearReach, 0.5f),
            (2000f, "haze 15 km, peaks x0.6, scattered half", 0.6f, 15000f, 0.5f),
            (1000f, "as built", 1f, Air.ClearReach, 1f),
            (1000f, "haze 15 km, peaks x0.6, scattered half", 0.6f, 15000f, 0.5f),
            (600f, "as built", 1f, Air.ClearReach, 1f),
        })
        {
            WorldRadius = km * 1000f;
            var kept = placed.Where(p => p.sea != Seascape.Scattered || Seeded.Unit(seed, p.key, 77) < keepScattered).ToList();
            var spots = Spots(kept).Select(s => new Spot { at = s.at, top = s.top * peaks, width = s.width }).ToList();
            var line = new List<string>();
            foreach (var sea in new[] { Seascape.Open, Seascape.Scattered, Seascape.Archipelago })
            {
                var counts = new List<int>();
                for (int k = 0; k < 6000 && counts.Count < 500; k++)
                {
                    var e = new Vector2(World.West + Seeded.Unit(seed, k, 73) * World.Around, World.South + Seeded.Unit(seed, k, 74) * World.NorthSouth);
                    int i = Mathf.FloorToInt(e.x / IslandRecipe.Square + 0.5f), j = Mathf.FloorToInt(e.y / IslandRecipe.Square + 0.5f);
                    if (IslandLayout.SeaOf(seed, i, j) != sea || spots.Any(s => World.Distance(e, s.at) < s.width * 0.6f + 200f)) continue;
                    counts.Add(Seen(spots, e, 2.5f, reach));
                }
                counts.Sort();
                line.Add(sea == Seascape.Open ? $"{100f * counts.Count(c => c == 0) / counts.Count:0}%" : $"{counts[counts.Count / 2]}");
            }
            Console.WriteLine($"| {km:0} km | {name} | {line[0]} | {line[1]} | {line[2]} | {kept.Count} |");
        }
        WorldRadius = WorldShapes.NewGameKm * 1000f;
    }

    public static List<Vector3> Avoid(int seed)
    {
        var list = new List<Vector3>();
        foreach (var p in new[] { IslandPlan.Home(seed), IslandPlan.Wreck(seed), IslandPlan.Forest(seed) }) list.Add(new Vector3(p.centre.x, p.centre.y, p.half));
        return list;
    }

    public static List<Spot> Spots(List<PlacedIsland> placed)
    {
        var spots = new List<Spot>();
        foreach (var p in placed) spots.Add(new Spot { at = p.centre, top = p.recipe.peak + (p.recipe.biome.growth.Length > 0 ? Trees : 0f), width = 2f * p.recipe.radius * Mathf.Sqrt(p.recipe.stretch) });
        return spots;
    }

    public static void Report(string name, List<Spot> spots, int seed)
    {
        Console.WriteLine($"# What a crew sees: {name}, {spots.Count} islands, world radius {WorldRadius / 1000f:0} km");
        Console.WriteLine("| from | air | none in sight | 1 to 3 | 4 to 8 | 9 or more | median | most |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|");
        var eyes = new List<Vector2>();
        for (int k = 0; k < 3000; k++)
            eyes.Add(new Vector2(World.West + Seeded.Unit(seed, k, 71) * World.Around, World.South + Seeded.Unit(seed, k, 72) * World.NorthSouth));
        eyes = eyes.Where(e => spots.All(s => World.Distance(e, s.at) > s.width * 0.6f + 200f)).ToList();
        foreach (var (eyeName, eye) in new[] { ("the deck (2.5 m)", 2.5f), ("the crow's nest (15 m)", 15f), ("a 60 m hilltop", 60f) })
            foreach (var (airName, reach) in new[] { ("clear", Air.ClearReach), ("damp", Air.DampReach) })
            {
                var counts = eyes.Select(e => Seen(spots, e, eye, reach)).OrderBy(c => c).ToList();
                string P(Func<int, bool> f) => $"{100f * counts.Count(f) / counts.Count:0}%";
                Console.WriteLine($"| {eyeName} | {airName} | {P(c => c == 0)} | {P(c => c >= 1 && c <= 3)} | {P(c => c >= 4 && c <= 8)} | {P(c => c >= 9)} | {counts[counts.Count / 2]} | {counts[^1]} |");
            }
        float horizon = Mathf.Sqrt(2f * WorldRadius * 2.5f) / 1000f;
        Console.WriteLine($"(the deck's own horizon is {horizon:0.0} km; a 40 m island top clears it to {horizon + Mathf.Sqrt(2f * WorldRadius * 40f) / 1000f:0.0} km, a 200 m peak to {horizon + Mathf.Sqrt(2f * WorldRadius * 200f) / 1000f:0.0} km)");
    }
}
