using UnityEngine;

// What an eye by the greatest sleeping hill may see of the two worlds at its hall (brief 407), in the hall's own metres: shut in rock it sees nothing of the island or the sea (Shut), out of doors nothing of the city but by the hole in its roof and by its water gate (CitySeen). How high the ground lies over or under the eye is told by whoever knows the island.
public static class HollowOutside
{
    public const float Under = 1.2f, ByTheHole = 45f, ByTheGate = 150f, DayInTheCave = 24f, DayInTheCove = -22f, CoveNorth = -40f;
    public static readonly Vector2 Gate = new(144f, -150f);

    public static bool Within(Vector3 hall, float ground) => hall.y < ground - Under && hall.y < HollowSun.MouthHigh - 4f;

    public static bool Shut(Vector3 hall, float ground)
    {
        if (!Within(hall, ground)) return false;
        var p = HollowWays.ToWays(hall);
        if (p.x < DayInTheCave && p.z > CoveNorth || p.x < DayInTheCove) return false;
        return !(hall.x > 60f && hall.z < -62f);
    }

    public static bool CitySeen(Vector3 hall, float ground)
    {
        if (Within(hall, ground)) return true;
        var flat = new Vector2(hall.x, hall.z);
        return (flat - new Vector2(HollowSun.Mouth.x, HollowSun.Mouth.z)).magnitude < ByTheHole && hall.y > HollowSun.MouthHigh - 20f || (flat - Gate).magnitude < ByTheGate && hall.y < 30f;
    }
}
