// The world's islands as the goals module asks of them (IAskWorld): every island a place by its key, near is by distance, what it has is its kind's, people live where a city or a home was planned. In play only home's board is up; this is the same rules asked of the other islands.
using System.Collections.Generic;
using System.Linq;

public sealed class PlacedSea : IAskWorld
{
    readonly WorldHeld world;
    readonly Dictionary<int, List<int>> near = new();

    public PlacedSea(WorldHeld world) => this.world = world;

    PlacedIsland Of(int place) => world.byKey[place];

    public IReadOnlyList<int> Near(int place, int most)
    {
        if (!near.TryGetValue(place, out var all))
            near[place] = all = world.placed.Where(p => p.key != place).OrderBy(p => World.Distance(p.centre, Of(place).centre)).ThenBy(p => p.key).Take(24).Select(p => p.key).ToList();
        return all.Take(most).ToList();
    }

    public bool Charted(int place) => false;

    public bool Sighted(int place) => true;

    public string[] GoodsOf(int place) => Of(place).recipe.biome.goods;

    public string[] FishOf(int place) => Of(place).recipe.biome.fish;

    public string[] BeastsOf(int place) => IslandNature.For(Of(place).recipe, SiteRules.SizeOf(Of(place).recipe.EstimatedLand)).Beasts;

    public string[] WrecksOf(int place) => Of(place).recipe.biome.wrecks;

    public bool Peopled(int place) => world.sites.GrantOf(Of(place)) == SiteGrant.City || !WorldSites.Quiet(Of(place));

    public float KmBetween(int a, int b) => World.Distance(Of(a).centre, Of(b).centre) / 1000f;

    public string Named(int place) => world.byKey.ContainsKey(place) ? world.sites.NameOf(place) : null;
}
