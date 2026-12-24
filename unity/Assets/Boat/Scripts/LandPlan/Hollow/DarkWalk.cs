// Where one goes as in a cave (-hollow-ways): narrow, low and under water, on one's feet, knees and belly, by the rules felt out on the ways' own page (PassageBody) over the triangles the game collides with (PassageShape). Whoever lays such a cave says where it is and turns the world's metres into its own; the sailor asks (Play/SailorCave.cs).
using System;
using UnityEngine;

public static class DarkWalk
{
    public static Func<Vector3, bool> Here;
    public static Func<Vector3, Vector3> In, Out;
    public static ICaveRock Rock;
    public static float Turned;

    public static bool At(Vector3 place) => Here != null && Here(place);

    public static void Leave() => (Here, In, Out, Rock) = (null, null, null, null);
}
