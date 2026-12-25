using System.Collections.Generic;
using UnityEngine;

// The island the old song leads to (S05, D8): out of every island of a world, the one that can take the whole village. Each rule is a number with its reason, in NewHomeRules; an island that fails one costs that rule's weight, each rule weighing more than all those before it, so the rules give way in the order they are written and only when no island passes them all; water and the landing never do. Of the islands that cost the least it is the one nearest home. The islands are looked at best first and only as far as they need to be: the recipe, then the ground, then the sites laid round the village's ground, then who could see it. Plain sums of the seed, the same every time; seconds, so once a world and on a worker.
public sealed class NewHomeGround
{
    public Vector2 fire, grow;
    public float height, growHeight, share, growShare;
    public bool room, roomToGrow;

    public KeptLand Kept()
    {
        var kept = new KeptLand { radius = NewHomeRules.VillageRound };
        if (room) kept.middles.Add(fire);
        if (room && roomToGrow) kept.middles.Add(grow);
        return kept;
    }
}

public sealed class NewHome
{
    public int worldSeed;
    public PlacedIsland island;
    public IslandShape shape;
    public IslandSites sites;
    public Landing landing;
    public Anchorage anchorage;
    public NewHomeGround ground;
    public string water;
    public float km, waterFrom, laneKm, highest;
    public readonly List<NewHomeRule> gaveWay = new();
    public int looked, shaped, settled, neighbours, passing;

    public Vector2 Centre => island.centre;

    public static NewHome Of(int worldSeed, IList<Vector3> avoid = null)
    {
        var placed = IslandLayout.All(worldSeed, avoid);
        return Of(worldSeed, placed, WorldSites.Make(worldSeed, placed));
    }

    public static NewHome On(IslandShape shape, IslandSites sites, int worldSeed) => new NewHomeSearch(worldSeed, null, null, 0f).On(shape, sites);

    public static NewHome Of(int worldSeed, List<PlacedIsland> placed, WorldSites world, float worldRadius = NewHomeRules.SeenOver) => new NewHomeSearch(worldSeed, placed, world, worldRadius).Best();
}
