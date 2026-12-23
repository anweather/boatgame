using System;
using System.Collections.Generic;
using UnityEngine;

// The major sites that are built (#1557, D28): a place by its site's id (SiteTypes), each laid whole and plain by its own maker with its block, all from one seed. A place that is laid into its ground (the mine) is handed the natural ground round its middle, in its own frame and measured from its level (x across, y back from its front); the others stand on a level pad. A new place is a new maker and a row here.
public static class SitePlaces
{
    public delegate void Maker(PlaceMason mason, Func<Vector2, float> ground);

    static readonly Dictionary<string, (Maker make, int seed)> makers = new()
    {
        { "windmill", (MillPlace.Lay, 1557) },
        { "mine", (MinePlace.Lay, 1558) },
        { "ruins", (TemplePlace.Lay, 1559) },
        { "observatory", (StargazerPlace.Lay, 1560) },
        { "keep", (KeepPlace.Lay, 1561) },
    };

    public static IEnumerable<string> Built => makers.Keys;

    public static bool Has(string id) => makers.ContainsKey(id);

    public static float FlatOr(Vector2 at) => 0f;

    public static float Hillside(Vector2 at) => 2.6f + at.y * 0.12f;

    public static SitePlace Make(string id, Func<Vector2, float> ground = null, float poleUp = StargazerPlace.PoleUp)
    {
        var (make, seed) = makers[id];
        var place = new SitePlace(SiteTypes.Find(id));
        ground ??= id == "mine" ? Hillside : FlatOr;
        place.whole = Recipe(place, id, seed);
        place.plain = Recipe(place, id, seed);
        place.poleUp = poleUp;
        make(new PlaceMason(place, place.whole, true, seed), ground);
        make(new PlaceMason(place, place.plain, false, seed), ground);
        return place;
    }

    static KitRecipe Recipe(SitePlace place, string id, int seed) => new KitRecipe("site", id, BuildingRole.Great, false, place.side, place.side, seed);
}
