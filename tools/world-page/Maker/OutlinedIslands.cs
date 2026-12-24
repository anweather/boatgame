// A world's islands as their outlines (MadeIslands.Outline), for whatever asks the plan where land is (the whales' roads, the breezes, the whirlpools): what the game itself holds of an island not yet made. None is made for the asking, as the game's own source would.
using System.Collections.Generic;
using UnityEngine;

public sealed class OutlinedIslands : IIslandSource
{
    readonly int seed;
    readonly Dictionary<Vector2Int, List<IslandPlan>> bySquare = new();

    public OutlinedIslands(int seed, List<PlacedIsland> placed)
    {
        this.seed = seed;
        foreach (var p in placed)
        {
            var at = new Vector2Int(p.i, p.j);
            if (!bySquare.TryGetValue(at, out var list)) bySquare[at] = list = new List<IslandPlan>();
            list.Add(MadeIslands.Outline(p));
        }
    }

    public void In(int worldSeed, int i, int j, List<IslandPlan> into)
    {
        if (worldSeed != seed) return;
        long round = World.Rounds(i, 0.0, IslandRecipe.Square, World.SquaresAround);
        if (!bySquare.TryGetValue(new Vector2Int((int)(i - round * World.SquaresAround), j), out var list)) return;
        foreach (var p in list) into.Add(p.Moved(round * World.Around));
    }
}
