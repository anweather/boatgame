// Broken rock on every island's cliffs (#1660): `e1660 census`; `e1660 bake <folder> <rock>`; `e1660 look <walls> <out> <seed:key,...> [--eyes 0123] [--light noon,low] [--states ab] [--wide 900] [--fine 0.5] [--rock basalt] [--grey 1]`.
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class E1660Program
{
    static string[] args;

    static string Given(string name, string or) => Array.IndexOf(args, name) is var i && i > 0 ? args[i + 1] : or;

    static float Number(string name, string or) => float.Parse(Given(name, or), CultureInfo.InvariantCulture);

    public static int Main(string[] given)
    {
        args = given;
        switch (args[0])
        {
            case "census": return Census.Run();
            case "bake":
                Baking.Set(args[1], args[2]);
                return 0;
            case "look": return Look();
            case "time": return Timed.Run(args[1], args[2]);
            case "trial": return Timed.Coarse(args[1]);
            default: throw new ArgumentException(args[0]);
        }
    }

    static int Look()
    {
        foreach (string one in args[3].Split(','))
        {
            var clock = Stopwatch.StartNew();
            var isle = new Isle(int.Parse(one.Split(':')[0]), int.Parse(one.Split(':')[1]));
            string rock = Given("--rock", Isle.RockFor(isle.shape.recipe.biome.id));
            var set = Given("--coarse", "0") == "0" ? Baking.Set(args[1], rock) : Timed.CoarseSet(rock, Number("--coarse", "0"), isle.seed);
            double made = clock.Elapsed.TotalSeconds;
            clock.Restart();
            var broken = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.shape.recipe.seed, set, isle.kept, WorldSites.WeatherFrom(isle.seed));
            double plan = clock.Elapsed.TotalSeconds;
            var face = Scene.Face(isle, broken);
            Console.WriteLine($"{isle.Name}: island {made:0.0} s, plan {plan:0.00} s, {isle.n}^2 at {isle.step} m, hole {broken.holes * isle.step * isle.step:0} m2, {isle.trees.Count + isle.palms.Count} trees; face {face.tall:0} m tall at {face.foot}");
            var eyes = Scene.Eyes(broken, face);
            foreach (char state in Given("--states", "ab"))
            {
                clock.Restart();
                var scene = new Scene(isle, state == 'a' ? null : broken, RockKind.Of(rock)) { grey = Given("--grey", "0") == "1", why = Given("--why", "0") == "1", eyes = eyes };
                scene.Lay(face.foot, Number("--fine", "0.5"), Number("--within", "90"));
                Console.WriteLine($"  {state}: laid in {clock.Elapsed.TotalSeconds:0.0} s, {scene.triangles} triangles of rock");
                float bearing = Mathf.Atan2(face.outward.x, face.outward.z) * Mathf.Rad2Deg;
                foreach (string light in Given("--light", "noon").Split(','))
                    foreach (char e in Given("--eyes", "123")) scene.Draw(eyes[e - '0'], light == "low", bearing, Path.Combine(args[2], $"{isle.Name}-{e}-{light}-{state}.png"), int.Parse(Given("--wide", "900")));
                Console.WriteLine($"  drawn, {clock.Elapsed.TotalSeconds:0.0} s");
            }
        }
        return 0;
    }
}
