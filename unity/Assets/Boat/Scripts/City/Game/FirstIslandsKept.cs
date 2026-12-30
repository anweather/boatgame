using System.Collections.Generic;
using System.Linq;

// The islands a new game comes to first, made while the game is built and not by the player (brief 572, -keep-first-islands <how many>, given by tools/make/island-files.mjs): the ones nearest home, each made to its end on the workers as play would, so that everything kept of them is written and goes out with the build.
public static class FirstIslandsKept
{
    public const string Flag = "-keep-first-islands";

    public static List<PlacedIsland> Nearest(MadeIslands source, int seed, int many)
    {
        var home = IslandWorld.Current.Home(seed).centre;
        return source.PlacedIn(seed).OrderBy(p => World.Distance(p.centre, home) - p.recipe.Reach).Take(many).ToList();
    }

    public static void Keep(MadeIslands source, int seed, IEnumerable<PlacedIsland> which)
    {
        foreach (var p in which)
        {
            var island = new RaisedIsland(source.WholeOf(seed, p), seed);
            RaisingStep.MakeAll(island, () => 0.0);
            if (island.Of<GroundStep.Made>().points is { } points) LowWork.For(0, points.Squares, k => points.SquareOf(k));
            island.Of<BrokenCliffsStep.Made>().later?.Begin().Wait();
            RaisingStep.TakeAllBack(island);
        }
        WorkKept.Written();
    }
}
