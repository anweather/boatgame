// The inputs of the ashore bench: a made island raised by the game's own raising steps (their made halves, in the core), and what is before each eye on it: the ground's and the rocks' corners as the game's meshes hold them, the maps its shaders read, the grass's patch round the eye, and where every plant in view stands, each at the level its distance shows. Usage: ashorelaid find <seeds> | lay <folder> <seed> <key | home> <eyes> [options] | film <folder> <seed> <key> <shot> --from <s> --frames <n> --rate <a second> | legends <seeds> | home <seed> [--plants] | home-map <seed> <file.ppm> | counts <seed>:<key> ... (today and planted: things standing, then the dearest triangles near, middle, far and all of five eyes); tools/ashore-bench/README.md.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public static class Program
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = Inv;
        if (args[0] == "find") return Find(args.Skip(1).Select(int.Parse));
        if (args[0] == "home")
        {
            Costs.HomeSaid(int.Parse(args[1]), args.Contains("--plants"));
            return 0;
        }
        if (args[0] == "home-map")
        {
            HomeMap.Said(int.Parse(args[1]), args[2]);
            return 0;
        }
        if (args[0] == "life")
        {
            foreach (string one in args.Skip(1)) AnimalsCounted.Said(int.Parse(one.Split(':')[0]), int.Parse(one.Split(':')[1]));
            return 0;
        }
        if (args[0] == "counts")
        {
            foreach (string one in args.Skip(1))
                foreach (bool plants in new[] { false, true }) Costs.IslandSaid(int.Parse(one.Split(':')[0]), int.Parse(one.Split(':')[1]), plants);
            return 0;
        }
        if (args[0] == "legends")
        {
            Film.Found(args.Skip(1).Select(int.Parse));
            return 0;
        }
        GorgeSwitch.On = args.Contains("--gorge");
        GorgesAnswered.Fill();
        CliffsAnswered.Fill();
        BrokenCliffsStep.On = args.Contains("--cliffs");
        BrokenCliffsStep.Folder = Path.Combine("unity/Assets/StreamingAssets", WallSets.FolderName);
        var folder = args[1];
        Directory.CreateDirectory(folder);
        int seed = int.Parse(args[2]);
        var asked = args[4].Split(',');
        var view = new View { fov = Number(args, "fov", 60f), aspect = Number(args, "aspect", 16f / 9f), wind = Number(args, "wind", 5f), clock = Number(args, "clock", 30f), hour = Number(args, "hour", 10f), day = (long)Number(args, "day", 4f), rate = Number(args, "rate", 10f), film = (int)Number(args, "film", 1f), animals = Word(args, "animals"), beasts = Word(args, "beasts"), look = Word(args, "look"), crew = Word(args, "crew"), leaf = Number(args, "leaf", 0f), sunUp = Number(args, "sun-up", 1f), sunWay = new Vector3(Number(args, "sun-x", -1f), Number(args, "sun-up", 1f), Number(args, "sun-z", 0f)) };
        if (args[0] == "film")
        {
            var film = new Film { shot = args[4], from = Number(args, "from", 0f), rate = Number(args, "rate", 8f), frames = (int)Number(args, "frames", 1f), which = (int)Number(args, "passing", 0f) };
            Scene.Write(folder, seed, IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == int.Parse(args[3])), film.Asked, view, true, film);
            return 0;
        }
        if (args[3] == "home") HomeScene.Write(folder, seed, asked, view, args.Contains("--plants"));
        else Scene.Write(folder, seed, IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == int.Parse(args[3])), asked, view, args.Contains("--plants"));
        return 0;
    }

    static string Word(string[] args, string name)
    {
        int i = Array.IndexOf(args, "--" + name);
        return i < 0 || args[i + 1] == "none" ? null : args[i + 1];
    }

    static float Number(string[] args, string name, float given)
    {
        int i = Array.IndexOf(args, "--" + name);
        return i < 0 ? given : float.Parse(args[i + 1], Inv);
    }

    static int Find(IEnumerable<int> seeds)
    {
        foreach (int seed in seeds)
        {
            var home = World.HomeCentre;
            foreach (var p in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).OrderBy(p => (p.centre - home).magnitude).Take(400))
                Console.WriteLine($"{seed}\t{p.key}\t{p.recipe.biome.id}\t{p.recipe.form}\t{p.recipe.radius:0}\t{p.recipe.peak:0}\t{(p.centre - home).magnitude / 1000f:0.0}");
        }
        return 0;
    }
}

public sealed class View
{
    public float fov, aspect, wind, clock, hour, leaf, sunUp;
    public int film = 1;
    public long day = 4;
    public float rate = 10f;
    public string animals, beasts, look, crew;
    public Vector3 sunWay;
}

public static class Bytes
{
    public static void Write<T>(string file, IList<T> values) where T : struct
    {
        var array = values as T[] ?? values.ToArray();
        using var f = File.Create(file);
        f.Write(MemoryMarshal.AsBytes(array.AsSpan()));
    }
}
