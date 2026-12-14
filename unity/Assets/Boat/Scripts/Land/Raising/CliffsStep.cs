using UnityEngine;

// The forest island's cliffs' model (C185, C184's ForestCliffs) made from the plan alone on a worker before the ground, so the ground's grid can leave out the hole the cut rock takes (ForestRock, made with the ground's heights); -no-cliffs leaves the island's height map as it was.
public sealed class CliffsStep : RaisingStep
{
    public sealed class Made
    {
        public ForestCliffs cliffs;
        public ForestRock rock;
    }

    public static bool Hidden = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-no-cliffs") >= 0;

    public override int MakeOrder => -1;
    public override bool MadeFromThePlanAlone => true;

    public override void Make(RaisedIsland island)
    {
        if (Hidden || island.plan.tall == null) return;
        island.Of<Made>().cliffs = ForestCliffs.Of(island.plan);
    }

    public static System.Func<int, int, bool> Hole(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.cliffs == null) return null;
        g.rock = ForestRock.Of(g.cliffs, island.heights, island.n, island.step, island.plan.half);
        return g.rock.Holds;
    }

    public static ForestRock RockOf(RaisedIsland island) => island.Of<Made>().rock;
}
