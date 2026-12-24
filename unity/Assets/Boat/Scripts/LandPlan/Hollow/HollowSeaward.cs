using UnityEngine;

// Of the city's rock what the sea has cut away where it stands under a hill (brief 407), in the hall's own metres: the seaward side of the water gate's cove, so that a boat comes in, and what would stand up out of the ground round the hole in the roof. The city alone in the sea keeps both.
public static class HollowSeaward
{
    public const float Past = 8f, FromTheMiddle = 11f, ByTheHole = 24f, OverTheGround = 1.2f, Under = -3.3f;
    static readonly Vector3 Seaward = new Vector3(1f, 0f, -1f).normalized;

    public static bool Gone(Vector3 p, System.Func<float, float, float> ground)
    {
        var cove = p - HollowPlan.Cove;
        cove.y = 0f;
        if (p.z < -138f && p.y > Under && cove.magnitude > FromTheMiddle && Vector3.Dot(cove, Seaward) > Past) return true;
        var hole = p - HollowSun.Mouth;
        return p.y > HollowSun.MouthHigh - 14f && new Vector2(hole.x, hole.z).magnitude < ByTheHole && p.y > ground(p.x, p.z) + OverTheGround;
    }
}
