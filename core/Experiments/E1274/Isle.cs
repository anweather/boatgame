// One made island as the far view holds it (#1274): its coarse shape within MadeIslands.MakeWithin of the eye and its recipe's stand-in past it, both by the game's own IslandFar, as a grid of heights and colours; and a seed's islands, laid out and granted as the game does.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class Grid
{
    public int n;
    public float half, step, highest;
    public float[] h;
    public Color[] c;
    public int points, triangles;

    public static Grid Of(ForestFar.Shape s, float half)
    {
        var g = new Grid { n = s.n, half = half, step = s.step, highest = s.highest, h = new float[s.n * s.n], c = s.colors, triangles = s.tris.Length / 3 };
        for (int k = 0; k < g.h.Length; k++) g.h[k] = s.verts[k].y;
        g.points = s.Packed().verts.Length;
        return g;
    }
}

public sealed class Isle
{
    public World1 world;
    public PlacedIsland placed;
    public IslandShape shape;
    public Grid coarse, standIn;
    public string id;

    public IslandRecipe Recipe => shape.recipe;

    public Grid At(float distance) => distance - placed.recipe.Reach < MadeIslands.MakeWithin ? coarse : standIn;

    public void Make()
    {
        shape ??= IslandMaker.Fitted(placed.recipe, out _);
        Draw();
    }

    public void Draw()
    {
        var made = MadeIslands.CoarseOf(placed, shape);
        coarse = Grid.Of(IslandFar.For(new IslandSeen(made), world.seed), made.half);
        var outline = MadeIslands.Outline(placed);
        standIn = Grid.Of(IslandFar.For(new IslandSeen(outline), world.seed), outline.half);
    }

    public string Line() => $"{id} {Recipe.Line()}";
}

public sealed class World1
{
    public int seed;
    public List<PlacedIsland> placed;
    public WorldSites sites;
    public List<Vector3> handMade;

    public static World1 Of(int seed)
    {
        var w = new World1 { seed = seed, handMade = IslandWorld.Current.HandMade(seed) };
        w.placed = IslandLayout.All(seed, w.handMade);
        w.sites = WorldSites.Make(seed, w.placed);
        w.sites.LayWays(w.handMade);
        return w;
    }

    public Isle Isle(PlacedIsland p) => new Isle { world = this, placed = p, id = $"{seed}:{p.key}" };

    public List<Isle> Sample(int count) => placed.Where(p => !sites.cityKeys.Contains(p.key)).OrderBy(p => Seeded.Unit(seed, p.key, 1274)).Take(count).Select(Isle).ToList();
}

public static class Work
{
    public static void Each<T>(IList<T> items, Action<T> act) => Parallel.ForEach(System.Collections.Concurrent.Partitioner.Create(items, true), new ParallelOptions { MaxDegreeOfParallelism = 4 }, act);
}
