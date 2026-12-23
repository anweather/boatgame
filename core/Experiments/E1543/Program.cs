// Experiment #1543 (T162): would a made island's high ground read as worn real land if it were rained on coarse to fine? Today's ground, #1117's ridges, the ridges weighted to the weather side, the rain, and the rain on the ridges. dotnet run --project core/Experiments/E1543 -c Release -- <folder> <real heights folder>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    static readonly int[] Three = { 537198688, 537591808, 536674192 };
    static readonly string[] Names = { "pines-ridge", "jungle-dome", "cone-caldera" };
    static readonly string[] Ways = { "today", "ridges", "ridges, weather side", "rain", "rain on ridges", "ridges as built (-worn-islands)" };

    public static Func<Vector2, float> Way(int way, IslandShape shape, Vector2 weather)
    {
        if (way == 0) return shape.Natural;
        if (way == 5)
        {
            WornIslands.On = true;
            var worn = new IslandShape(shape.recipe);
            WornIslands.On = false;
            worn.Natural(Vector2.zero);
            return worn.Natural;
        }
        if (way == 3) return new RainTrial(shape, shape.Natural).Natural;
        var tree = new RidgeTree(shape, shape.recipe.OwnLandReach + 20f, 6f);
        Func<Vector2, float, float> lift = (p, h) => h * (0.4f + 0.6f * tree.At(p));
        if (way == 2)
            lift = (p, h) =>
            {
                float facing = p.sqrMagnitude < 1f ? 0.5f : IslandShape.Edge(-0.5f, 0.6f, Vector2.Dot(p.normalized, weather));
                float s = 0.75f * Mathf.Lerp(0.3f, 1f, facing);
                return h * (1f - s + s * tree.At(p));
            };
        var trial = new RaisedTrial(shape, false) { lift = lift };
        return way == 4 ? new RainTrial(shape, trial.Natural).Natural : trial.Natural;
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1543", real = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(folder);
        Console.WriteLine(Reading.Head);
        if (real != null)
            foreach (var name in new[] { "moorea", "kauai" }) Console.WriteLine(Reading.Of(Relief.Real(real, name)).Row(name));
        var weather = WorldSites.WeatherFrom(1).normalized;
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1));
        if (args.Length > 2 && args[2] == "one")
        {
            WornIslands.On = true;
            for (int seed = 1; seed <= 20; seed++)
                foreach (var p in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)))
                    if (p.recipe.seed == int.Parse(args[3])) Settled.Ways(p.recipe);
            return;
        }
        if (args.Length > 2 && args[2] == "views")
        {
            float from = IslandShape.Bearing(weather), yaw = Mathf.Repeat(from + 180f, 360f);
            for (int k = 0; k < Three.Length; k++)
            {
                var p = placed.First(x => x.key == Three[k]);
                var shape = IslandMaker.Fitted(p.recipe, out _);
                float shore = shape.recipe.Reach;
                while (shape.Inland(weather * shore, out _) < 0f) shore -= 2f;
                foreach (float off in new[] { 2000f, shore + 500f })
                {
                    var at = p.centre + weather * off;
                    float room = placed.Where(x => x != p).Min(x => World.Distance(x.centre, at) - x.recipe.LandReach);
                    Console.WriteLine($"{Names[k]} {off:0} m off its middle, {off - shore:0} m off its shore: xyz:{at.x:0},3,{at.y:0} yaw {yaw:0}; the nearest other island {room:0} m off");
                }
            }
            return;
        }
        if (args.Length > 2 && args[2] == "cost")
        {
            Costs.Run(int.Parse(args[3]));
            return;
        }
        if (args.Length > 2 && args[2] == "settled")
        {
            Settled.Run(int.Parse(args[3]), int.Parse(args[4]), int.Parse(args[5]), args[6] == "settle", args.Length > 7);
            return;
        }
        if (args.Length > 2 && args[2] == "many")
        {
            Many.Run(int.Parse(args[3]), int.Parse(args[4]), args.Length > 5);
            return;
        }
        if (args.Length > 2)
        {
            Tune.Run(folder, Three.Select((key, k) => (Names[k], IslandMaker.Fitted(placed.First(p => p.key == key).recipe, out _))).ToList(), weather, args.Skip(2).ToArray());
            return;
        }
        for (int k = 0; k < Three.Length; k++)
        {
            var recipe = placed.First(p => p.key == Three[k]).recipe;
            var shape = IslandMaker.Fitted(recipe, out _);
            recipe = shape.recipe;
            float reach = recipe.OwnLandReach + 20f;
            Console.WriteLine($"| **{Names[k]}**: {recipe.Line()}, seed {recipe.seed} | | | | | | | |");
            var above = new List<Picture>();
            var sea = new List<Picture>();
            var ridge = new List<Picture>();
            var said = new List<string>();
            for (int way = 0; way < Ways.Length; way++)
            {
                double before = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;
                var ground = Way(way, shape, weather);
                double took = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds - before;
                var fine = Relief.Of(ground, reach, 3f);
                var reading = Reading.Of(fine);
                Console.WriteLine(reading.Row(Ways[way]));
                var eight = Relief.Of(ground, reach, 8f);
                var flood = new Flood(eight.h, eight.width, eight.height, 8f);
                string From(float km2) { var s = new Streams(flood, km2); return $"{s.all.Count} ({s.all.Count(x => x.joins)})"; }
                said.Add($"{Names[k]}, {Ways[way]}: made in {took:0} ms; peak {fine.peak:0} m; streams from 0.02 km2 {From(20000f)}, from 0.005 km2 {From(5000f)}; landings {IslandCheck.Landings(ground, p => GroundOf(shape, ground, p), recipe.Reach).Count}");
                above.Add(fine.Hillshade(460));
                sea.Add(FromTheSea(ground, shape, weather, 900, 260));
                int best = 0;
                for (int c = 0; c < fine.h.Length; c++) if (fine.h[c] > fine.h[best]) best = c;
                var top = fine.At(best % fine.width, best / fine.width);
                float along = Longest(ground, top);
                ridge.Add(Eye.See(ground, top, Mathf.Max(fine.h[best], ground(top)) + 4f, along, -14f, 75f, 760, 300, reach * 2f, 1f));
            }
            foreach (var s in said) Console.WriteLine("<!-- " + s + " -->");
            Relief.Row(above).Save(Path.Combine(folder, Names[k] + "-above.png"));
            Relief.Column(sea).Save(Path.Combine(folder, Names[k] + "-sea.png"));
            Relief.Column(ridge).Save(Path.Combine(folder, Names[k] + "-ridge.png"));
        }
    }

    public static Picture FromTheSea(Func<Vector2, float> ground, IslandShape shape, Vector2 weather, int w, int h) => Eye.See(ground, weather * 2000f, 3f, IslandShape.Bearing(-weather), shape.recipe.radius < 200f ? 1.6f : 2.2f, shape.recipe.radius < 200f ? 18f : 27f, w, h, 2000f + shape.recipe.OwnLandReach + 20f, 2f);

    static float Longest(Func<Vector2, float> ground, Vector2 from)
    {
        float best = 0f, longest = 0f;
        for (int b = 0; b < 360; b += 10)
        {
            float d = 0f;
            while (d < 3000f && ground(from + IslandShape.Compass(b) * d) > 2f) d += 10f;
            if (d > longest) { longest = d; best = b; }
        }
        return best;
    }

    public static IslandGround GroundOf(IslandShape shape, Func<Vector2, float> ground, Vector2 p)
    {
        float h = ground(p), inland = shape.Inland(p, out _);
        if (h < 0f && inland <= 0f) return shape.ReefAt(p, inland) > 0.5f ? IslandGround.Reef : h > -4f ? IslandGround.Shallows : IslandGround.Deep;
        float gx = ground(p + new Vector2(2f, 0f)) - ground(p - new Vector2(2f, 0f)), gz = ground(p + new Vector2(0f, 2f)) - ground(p - new Vector2(0f, 2f));
        return shape.LandAt(p, h, Mathf.Sqrt(gx * gx + gz * gz) / 4f, shape.BeachAt(p));
    }
}
