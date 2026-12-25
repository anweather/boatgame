// The island maker's world as the goals module sees it (IAskWorld): places are squares that hold an island, near is by distance, what an island has is its biome's, and what has been sighted and charted is a set the tool fills.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class MadeSea : IAskWorld
{
    readonly int seed;
    readonly Dictionary<int, (int i, int j, IslandRecipe r)> places = new();
    public readonly HashSet<int> sighted = new(), charted = new();

    public MadeSea(int seed)
    {
        this.seed = seed;
        for (int j = -10; j < 10; j++)
            for (int i = -20; i < 20; i++)
                if (IslandPlan.For(seed, i, j) != null) places[IslandRecipe.Key(i, j)] = (i, j, IslandRecipe.Roll(seed, i, j));
    }

    public string Name(int place) => place == IslandRecipe.Key(0, 0) ? "home" : places.TryGetValue(place, out var p) ? $"{p.r.biome.name} ({p.i},{p.j})" : place.ToString();

    Vector2 At(int place) => new Vector2(places[place].i * IslandRecipe.Square, places[place].j * IslandRecipe.Square);

    public IReadOnlyList<int> Near(int place, int most) => places.Keys.Where(k => k != place).OrderBy(k => World.Distance(At(place), At(k))).ThenBy(k => k).Take(most).ToList();

    public bool Charted(int place) => charted.Contains(place);
    public bool Sighted(int place) => sighted.Contains(place);
    public bool Peopled(int place) => true;
    public string[] GoodsOf(int place) => places[place].r.biome.goods;
    public string[] FishOf(int place) => places[place].r.biome.fish;
    public string[] BeastsOf(int place) => IslandNature.For(places[place].r, SiteRules.SizeOf(places[place].r.EstimatedLand)).Beasts;
    public string[] WrecksOf(int place) => places[place].r.biome.wrecks;
    public float KmBetween(int a, int b) => World.Distance(At(a), At(b)) / 1000f;
}
