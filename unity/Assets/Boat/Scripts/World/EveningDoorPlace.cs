using UnityEngine;

// Where the Evening Door stands (#1625, D64), the island the old song leads to and the story ends on: one place in every world, due east of home's middle, far enough that no eye on the home island, from the beach or its highest rock, is ever shown it. Its own water is kept for it whether or not its ground is handed in: no other island within Alone of its middle, and within Quiet no great city, no one living and no sea lane. The islands' plan, the island maker and the weather read these numbers; nothing in the game says the name to a player.
public static class EveningDoorPlace
{
    public const float Away = 42000f, Bearing = 90f, Half = 640f, Reach = 560f, Alone = 3000f, Quiet = 18000f;

    public static readonly Vector2 Centre = World.HomeCentre + new Vector2(Mathf.Sin(Bearing * Mathf.Deg2Rad), Mathf.Cos(Bearing * Mathf.Deg2Rad)) * Away;

    public static float Off(Vector2 at) => World.Distance(at, Centre);

    public static bool Crowded(Vector2 centre, float reach) => Off(centre) - reach < Alone;

    public static bool InQuiet(Vector2 centre, float reach) => Off(centre) - reach < Quiet;
}
