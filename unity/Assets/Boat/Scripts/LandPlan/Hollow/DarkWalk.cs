// Where one goes as in a cave (-hollow-ways): narrow, low and under water, on one's feet, knees and belly, by the rules felt out on the ways' own page (PassageBody) over the triangles the game collides with (PassageShape). It is asked of the one cave that is given to the sea (CavesHere), if it can be gone on foot (WaysHere); the sailor asks (Play/SailorCave.cs).
using UnityEngine;

public static class DarkWalk
{
    public static WaysHere Now => CavesHere.Given as WaysHere;

    public static bool At(Vector3 place) => Now is { } ways && ways.Walked(place);
}
