// What an ordinary island hands the graphics card where somebody stands (brief 572): `ashorelaid.dll isle-where <seed> <key> <x:y:z>x:y:z>,... [switches]`, each eye and what it looks at in metres from the island's middle as `E1770Old eyes` says them: the ground, the rocks and every kind of plant at the levels its distance shows, followed to the screen and to the sun's shadow squares as Counted does, so that two places are told apart by kind.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed partial class Where
{
    static Vector3 Told(string at)
    {
        var v = at.Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        return new Vector3(v[0], v[1], v[2]);
    }

    public static int Isle(int seed, int key, string[] eyes)
    {
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder;
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use();
        source.Only = key;
        var placed = source.PlacedIn(seed).First(p => p.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        var island = new RaisedIsland(into[0], seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        Stands.Sheet = CutLeaves.On ? IslandLeaves.Of(placed.recipe.biome.id) : null;
        MadeWhole.Fill(island);
        var where = new Where(into[0], island);
        foreach (string one in eyes)
        {
            var (eye, at) = (Told(one.Split('>')[0]), Told(one.Split('>')[1]));
            var view = new Counted(eye, at, 60f, Sky.SunDirection(10f, Warmth.Latitude(into[0].centre.y)));
            Console.WriteLine($"\n## {placed.recipe.biome.id} {key}, eye {one}");
            Table(view.Of(where.At(eye, view)));
        }
        return 0;
    }
}
