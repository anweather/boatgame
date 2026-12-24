using UnityEngine;

// How people meet somebody who stands in their way (D50), as plain sums, in the game's kept towns and on the walking page alike: who walks slows from Slows metres off and stands at Stops, unless they pass Clears aside of them; who stands with somebody nearer than Gives takes half a step once, straight away from them or as far round as there is room, and none where there is nowhere.
public static class FolkManners
{
    public const float Stops = 1.2f, Slows = 1.75f, Clears = 0.9f, Gives = 0.9f, Half = 0.45f, Less = 0.3f, Back = 1.75f, SameFloor = 1.6f, ByPace = 0.03f, Farther = 0.04f;

    static readonly float[] ways = { 0f, 0.6f, -0.6f, 1.15f, -1.15f, 1.6f, -1.6f };

    public static float GoesOn(Vector3 at, Vector2 way, float pace, Vector3 comer)
    {
        var to = new Vector2(comer.x - at.x, comer.z - at.z);
        float far = to.magnitude;
        if (far > Slows + 0.6f || Mathf.Abs(comer.y - at.y) > SameFloor || Vector2.Dot(to, way) <= 0f || Mathf.Abs(to.x * way.y - to.y * way.x) >= Clears) return 1f;
        return Mathf.Clamp01((far - Stops - pace * ByPace) / (Slows - Stops));
    }

    public static Vector2? GivesTo(Vector3 at, Vector3 comer, System.Func<float, float, bool> free)
    {
        var from = new Vector2(at.x - comer.x, at.z - comer.z);
        float away = Mathf.Atan2(from.x, from.y), least = from.magnitude + Farther;
        for (int k = 0; k < 2; k++)
            foreach (float a in ways)
            {
                var by = new Vector2(Mathf.Sin(away + a), Mathf.Cos(away + a)) * (k == 0 ? Half : Less);
                if ((from + by).magnitude > least && free(at.x + by.x * 0.5f, at.z + by.y * 0.5f) && free(at.x + by.x, at.z + by.y)) return by;
            }
        return null;
    }
}
