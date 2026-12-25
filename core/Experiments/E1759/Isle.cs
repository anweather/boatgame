// The island the five places lie on (#1759): home of seed 1 raised as the game raises it, with its cliffs broken: its ground, today's rocks, its broken cliffs' skin.
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class Isle
{
    public readonly RaisedIsland island;
    public readonly IslandRocks.Made rocks;
    public readonly BrokenCliffs cliffs;
    public readonly IBrokenRock rock;
    public readonly CliffLook look;

    public Isle(string root, int seed)
    {
        IslandWorld.Use(new IslandWorld());
        HomeVillageLaid.Fill();
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Path.Combine(root, "unity/Assets/StreamingAssets", WallSets.FolderName);
        BrokenCliffsStep.On = true;
        island = new RaisedIsland(IslandPlan.Home(seed), seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        rocks = island.Of<RocksStep.Made>().rocks;
        var made = island.Of<BrokenCliffsStep.Made>();
        rock = made.rock;
        cliffs = ((IslandCliffs)rock).cliffs;
        look = made.look;
    }

    public IslandRocks.Made Today() => IslandRocks.Build(IslandWorld.Current.Options, island.plan, island.heights, island.n, island.step, island.standing, GroundLayers.WeatherFrom(island.worldSeed), BrokenCliffsStep.Changed(island));

    public float Height(Vector2 p) => IslandRocks.GroundAt(island.heights, island.n, island.step, island.plan.half, p);

    public float Stream(Vector2 p)
    {
        float least = 1e9f;
        if (island.plan.Grown != null)
            foreach (var s in island.plan.Grown.streams)
                for (int k = 0; k < s.at.Count; k++) least = Mathf.Min(least, (s.at[k] - island.plan.centre - p).magnitude);
        return least;
    }

    public float Top(Vector2 p) => cliffs.InHole(p.x, p.y) ? cliffs.TopAt(p.x, p.y) : Height(p);
}
