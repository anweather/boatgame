using UnityEngine;

// The Valley Island handed what grows on it (#1770, ValleyLife), with the river it grows by: its planting for the world's wind and its ground's colours. Without -worn-valley and -river-to-follow nobody asks for it and the isle keeps the shore plants every island had.
public static class ValleyPlanted
{
    public const float TrackWear = 0.42f;

    public static System.Func<IslandPlan, PlantedIsland> Hand(RiverGround ground, IsleFileGround under, ValleyIsleDress dress)
    {
        var life = new ValleyLife(ground, under, IslandPlan.ValleyHalf);
        under.covers = life.Covered;
        return plan => For(plan, life, dress);
    }

    static PlantedIsland For(IslandPlan plan, ValleyLife life, ValleyIsleDress dress)
    {
        var planted = new PlantedIsland { biome = "downs", seed = ValleyLife.Seed, weatherFrom = ValleyLife.Weather, wind = PrevailingWind.From((plan.seed - 31) / 59, plan.centre), peak = plan.made.Peak, bySquares = true, living = life, rules = PlantRules.Valley, walls = true, lakes = true };
        foreach (var place in dress.places) planted.rounds.Add(new PlantedIsland.Round { at = place.at, reach = place.radius });
        foreach (var t in life.grown.tracks)
        {
            planted.streets.Add(new PlantedIsland.Street { line = t.line, half = t.half, wear = TrackWear });
            for (int k = 1; k < t.line.Count; k++) planted.Add(t.line[k - 1], t.line[k], t.half);
        }
        return planted;
    }
}
