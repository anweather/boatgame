// Broken rock on every island's cliffs (#1660): `e1660 census`; `e1660 pops <walls> <seed:key>` (what is seen to change with the fineness); `e1660 bake <folder> <rock>`; `e1660 held <walls> <seed:key,...>`; `e1660 coast <walls> <rock> [depths.pgm]`; `e1660 whose <seed:key> [walls]`; `e1660 look <walls> <out> <seed:key,...> [--eyes 0123] [--light noon,low] [--states ab] [--wide 900] [--fine 0.5] [--rock basalt] [--grey 1]`.
using System;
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
            case "held": return Held.Run(args[1], args[2]);
            case "coast": return Coast.Run(args[1], args[2], args.Length > 3 ? args[3] : null);
            case "pops":
                var isle = new BrokenCliffsIsle(args[2]);
                Pops.Run(new IslandCliffs(new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(args[1], isle.Rock), isle.kept)), new[] { new[] { 420f, 600f, 900f }, new[] { 130f, 180f, 260f }, new[] { 34f, 45f, 60f } });
                return 0;
            case "whose": return Held.Whose(args[1], args.Length > 2 ? args[2] : null);
            default: throw new ArgumentException(args[0]);
        }
    }

    static int Look()
    {
        foreach (string one in args[3].Split(','))
        {
            var isle = new BrokenCliffsIsle(one);
            string rock = Given("--rock", isle.Rock);
            var set = Given("--coarse", "0") == "0" ? Baking.Set(args[1], rock) : BrokenCliffsTool.CoarseSet(rock, Number("--coarse", "0"), isle.seed);
            var broken = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, set, isle.kept, WorldSites.WeatherFrom(isle.seed));
            var face = CliffFaces.Tallest(isle, broken);
            Console.WriteLine($"{isle.name}: {isle.n}^2 at {isle.step} m, hole {broken.holes * isle.step * isle.step:0} m2, {isle.trees.Count + isle.palms.Count} trees; face {face.tall:0} m tall at {face.foot}");
            var eyes = Scene.Eyes(broken, face);
            foreach (char state in Given("--states", "ab"))
            {
                var scene = new Scene(isle, state == 'a' ? null : broken, RockKind.Of(rock)) { grey = Given("--grey", "0") == "1", why = Given("--why", "0") == "1", eyes = eyes };
                scene.Lay(face.foot, Number("--fine", "0.5"), Number("--within", "90"));
                Console.WriteLine($"  {state}: {scene.triangles} triangles of rock");
                float bearing = Mathf.Atan2(face.outward.x, face.outward.z) * Mathf.Rad2Deg;
                foreach (string light in Given("--light", "noon").Split(','))
                    foreach (char e in Given("--eyes", "123")) scene.Draw(eyes[e - '0'], light == "low", bearing, Path.Combine(args[2], $"{isle.name}-{e}-{light}-{state}.png"), int.Parse(Given("--wide", "900")));
            }
        }
        return 0;
    }
}
