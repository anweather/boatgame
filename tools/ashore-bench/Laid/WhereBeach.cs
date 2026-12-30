// The same count as Where's on a made island (brief 561): `where-beach <seed> <key>,<key> [-all-new ...]` stands on the beach where the PC timed it (two metres in from the first landing, looking at three quarters of the top's height), and says each kind's triangles, draws and pixels there, and the lines a scripted player follows to that eye (-home-try).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class Where
{
    static Vector3 Top(IslandShape shape)
    {
        var best = Vector3.zero;
        float reach = shape.recipe.OwnLandReach;
        for (float x = -reach; x <= reach; x += 4f)
            for (float z = -reach; z <= reach; z += 4f)
            {
                float h = shape.Height(new Vector2(x, z));
                if (h > best.y) best = new Vector3(x, h, z);
            }
        return best;
    }

    public static void Beach(int seed, int key)
    {
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder;
        MadeIslands.Stop();
        var source = MadeIslands.Use();
        source.Only = key;
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).First(p => p.key == key);
        var into = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, into);
        var island = new RaisedIsland(into[0], seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        MadeWhole.Fill(island);
        Stands.Sheet = island.Of<IslandPlantsStep.Made>().laid?.sheet;
        var shape = HomesLand.Under(into[0].made).shape;
        var top = Top(shape);
        var shore = IslandCheck.Landings(shape)[0].shore;
        var stood = shore - (shore - new Vector2(top.x, top.z)).normalized * 2f;
        var eye = new Vector3(stood.x, Mathf.Max(shape.Height(stood), 0.2f) + 1.7f, stood.y);
        var at = new Vector3(top.x, Mathf.Max(12f, top.y * 0.75f), top.z);
        var where = new Where(into[0], island, Stands.Today(island));
        var view = new Counted(eye, at, 60f, Sky.SunDirection(12f, Warmth.Latitude(into[0].centre.y)));
        Console.WriteLine($"\n## {placed.recipe.biome.id} {key}, the beach: eye {eye}, toward {at}, leaves from {Stands.Sheet}");
        var c = into[0].centre;
        var raft = shore + (shore - new Vector2(top.x, top.z)).normalized * 600f;
        string N(params float[] v) => string.Join(" ", v.Select(x => x.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)));
        Console.WriteLine($"isle {placed.recipe.biome.id} {N(c.x, c.y, raft.x, 2.2f, raft.y)}\nsee {placed.recipe.biome.id}-beach {N(eye.x, eye.y, eye.z, at.x, at.y, at.z, 60f)} 12");
        Table(view.Of(where.At(eye, view)));
    }
}
