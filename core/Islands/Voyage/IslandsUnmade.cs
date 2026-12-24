// The island maker's islands for a crew that never sets foot on their ground (TheVoyage): each island where it is, as wide, as high and of the kind it is when made (its recipe fitted, as the maker fits it), and nothing of it settled or raised, for the weather asks no more of an island than that (AfternoonStorms, Showers, LandAndSeaBreeze); a whole voyage once made every island it passed, cities and all, to be told how wide they are.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class IslandsUnmade : IIslandSource
{
    readonly MadeIslands laid;
    readonly Dictionary<int, ILookup<Vector2Int, PlacedIsland>> worlds = new();
    readonly Dictionary<(int seed, int key), IslandPlan> plans = new();

    IslandsUnmade(MadeIslands laid) => this.laid = laid;

    public static void Use(IslandWorld into) => into.Source = new IslandsUnmade(MadeIslands.Use(into));

    public static IslandPlan Of(PlacedIsland p)
    {
        var r = IslandMaker.Fitted(p.recipe, out _).recipe;
        return new IslandPlan
        {
            kind = r.form == Landform.Shelf ? IslandKind.Cay : IslandKind.High, seed = r.seed, centre = p.centre, half = Mathf.Ceil(r.Reach / 8f) * 8f, radius = r.radius, stretch = r.stretch, turn = r.turn, rough = r.rough, peak = r.peak,
            reefAt = r.reef == ReefKind.None ? 0f : r.radius + r.reefOut, reefWidth = r.reefWidth, lagoon = r.lagoon,
        };
    }

    ILookup<Vector2Int, PlacedIsland> Squares(int seed)
    {
        lock (worlds)
        {
            if (!worlds.TryGetValue(seed, out var squares)) worlds[seed] = squares = laid.PlacedIn(seed).ToLookup(p => new Vector2Int(p.i, p.j));
            return squares;
        }
    }

    IslandPlan Plan(int seed, PlacedIsland p)
    {
        lock (plans)
            if (plans.TryGetValue((seed, p.key), out var known)) return known;
        var plan = Of(p);
        lock (plans) return plans.TryGetValue((seed, p.key), out var raced) ? raced : plans[(seed, p.key)] = plan;
    }

    public void In(int worldSeed, int i, int j, List<IslandPlan> into)
    {
        long round = World.Rounds(i, 0.0, IslandRecipe.Square, World.SquaresAround);
        foreach (var p in Squares(worldSeed)[new Vector2Int((int)(i - round * World.SquaresAround), j)]) into.Add(Plan(worldSeed, p).Moved(round * World.Around));
    }
}
