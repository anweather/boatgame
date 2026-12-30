using System;
using System.Collections.Generic;
using UnityEngine;

// The places home's asks may name, read from the islands' plan (#1554): home by its dock, the wreck cay, the forest island and the valley isle by a number each, any other island by its square's and, where several share a square (the island maker's world), its order among them, so it is the same however it is reached, with what a hand can bring from there today: coconuts and fish at home, resin on the forest island, flax wherever the land says it grows (handed in, since the land is above this module); and the near village, which has people, flax to give and fish off its reef (its salt is no thing in a hand yet, so nobody is asked to bring it). No timber: the canoe yard takes the first logs landed.
public static class AskPlaces
{
    public const int Home = HomeSea.Home, Wreck = 2, Forest = 3, Valley = 4, Near = 5;
    public const string CoconutGood = "coconut", FishGood = "fish", ResinGood = "resin", FlaxGood = "flax";
    const int SquaresKeyed = 8192, SquaresHalf = SquaresKeyed / 2;

    public static int SquareKey(int i, int j) => (i + SquaresHalf) * SquaresKeyed + j + SquaresHalf;

    static int SquareOf(long island)
    {
        var centre = Chart.CentreOf(island);
        return SquareKey(Mathf.RoundToInt(centre.x / IslandPlan.Square), Mathf.RoundToInt(centre.y / IslandPlan.Square));
    }

    public static int PlaceOf(int worldSeed, long island, Dictionary<long, int> named)
    {
        if (named.TryGetValue(island, out int place)) return place;
        int square = SquareOf(island), before = 0;
        var middle = Chart.CentreOf(island) / IslandPlan.Square;
        var sharing = new List<IslandPlan>();
        IslandPlan.NearInWorld(worldSeed, new Vector2(Mathf.RoundToInt(middle.x), Mathf.RoundToInt(middle.y)) * IslandPlan.Square, IslandPlan.Square * 0.75f, sharing);
        foreach (var plan in sharing)
        {
            long other = Chart.KeyOf(plan.centre);
            if (other < island && !named.ContainsKey(other) && SquareOf(other) == square) before++;
        }
        return square + before * SquaresKeyed * SquaresKeyed;
    }

    public static Dictionary<long, int> Named(int worldSeed) => new()
    {
        [Chart.KeyOf(IslandPlan.Home(worldSeed).centre)] = Home,
        [Chart.KeyOf(IslandPlan.Wreck(worldSeed).centre)] = Wreck,
        [Chart.KeyOf(IslandPlan.Forest(worldSeed).centre)] = Forest,
        [Chart.KeyOf(IslandPlan.ValleyCentre)] = Valley,
        [Chart.KeyOf(IslandPlan.NearIsleCentre)] = Near,
    };

    public static List<AskPlace> Of(int worldSeed, Func<IslandPlan, bool> flaxGrows, float reachKm = 8f)
    {
        var home = IslandPlan.Home(worldSeed);
        var places = new List<AskPlace> { new(Home, home.DockHead, new[] { CoconutGood }, new[] { FishGood }, Chart.KeyOf(home.centre)) };
        var named = Named(worldSeed);
        var near = new List<IslandPlan>();
        IslandPlan.NearInWorld(worldSeed, home.DockHead, reachKm * 1000f, near);
        foreach (var plan in near)
        {
            long island = Chart.KeyOf(plan.centre);
            int key = PlaceOf(worldSeed, island, named);
            if (key == Home) continue;
            var goods = new List<string>();
            if (key == Forest) goods.Add(ResinGood);
            if (key == Near) goods.Add(FlaxGood);
            else if (flaxGrows != null && flaxGrows(plan)) goods.Add(FlaxGood);
            places.Add(new AskPlace(key, plan.centre, goods.ToArray(), key == Near ? new[] { FishGood } : null, island, key == Near, plan.radius * Mathf.Max(1f, plan.stretch), Mathf.Max(0f, plan.Extent.peak)));
        }
        return places;
    }
}
