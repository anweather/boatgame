using UnityEngine;

// Where the Evening Door stands (#1625, D64), the island the old song leads to and the story ends on: one place in every world, due east of home's middle, far enough that no eye on the home island, from the beach or its highest rock, is ever shown it. Its own water is kept for it whether or not its ground is handed in: no other island within Alone of its middle nor in its fairway, the line from the west along which the sun is seen to rise in its arch (Kept: circles, east and north of the world, and their reach), and within Quiet no great city, no one living and no sea lane. The islands' plan, the island maker and the weather read these numbers; nothing in the game says the name to a player.
public static class EveningDoorPlace
{
    public const float Away = 42000f, Bearing = 90f, Half = 640f, LandReach = 560f, Alone = 3000f, Quiet = 18000f, FairwayFrom = 4400f, FairwayTo = 9200f, FairwayEvery = 1600f, FairwayReach = 1300f;

    public static readonly Vector2 Centre = World.HomeCentre + new Vector2(Mathf.Sin(Bearing * Mathf.Deg2Rad), Mathf.Cos(Bearing * Mathf.Deg2Rad)) * Away;

    public static float Off(Vector2 at) => World.Distance(at, Centre);

    public static readonly Vector3[] Kept = KeptCircles();

    static Vector3[] KeptCircles()
    {
        int along = Mathf.RoundToInt((FairwayTo - FairwayFrom) / FairwayEvery) + 1;
        var kept = new Vector3[along + 1];
        kept[0] = new Vector3(Centre.x, Centre.y, Alone);
        for (int k = 0; k < along; k++) kept[k + 1] = new Vector3(Centre.x - FairwayFrom - k * FairwayEvery, Centre.y, FairwayReach);
        return kept;
    }

    public static bool Crowded(Vector2 centre, float reach)
    {
        foreach (var k in Kept)
            if (World.Distance(centre, new Vector2(k.x, k.y)) - reach < k.z) return true;
        return false;
    }

    public static bool InQuiet(Vector2 centre, float reach) => Off(centre) - reach < Quiet;
}
