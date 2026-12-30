using UnityEngine;

// The things a crew finds its way with, as plain sums (#129, #131, H01; brief 535). The sun board: a disc with a pin, the day's line carved in it, a notch cut toward a place; turned until the shadow's end lies on the line it lies as it did when the notch was cut. It never knows where the boat is. The other thing for hands, a peg set in a cut in the rail that a star or a cloud is kept over, needs no sum: it is a place on the rail.
public static class WayTools
{
    public const float Pin = 0.05f, Rim = 0.16f;

    public static Vector2 ShadowEnd(Vector3 sun, float pin) => sun.y <= 0.01f ? Vector2.zero : new Vector2(-sun.x, -sun.z) * (pin / sun.y);

    public static float DayLine(float latitude, float pin) => pin * Mathf.Tan(latitude * Mathf.Deg2Rad);

    public static bool ShadowOnBoard(Vector3 sun) => sun.y > 0.01f && ShadowEnd(sun, Pin).magnitude < Rim;

    public static float OffTheLine(Vector3 sun, float boardNorth, float carvedLatitude)
    {
        var end = ShadowEnd(sun, Pin);
        var north = WayPassage.Way(boardNorth);
        return Vector2.Dot(end, north) - DayLine(carvedLatitude, Pin);
    }

    public static float BoardSettles(Vector3 sun, float carvedLatitude)
    {
        var end = ShadowEnd(sun, Pin);
        float far = end.magnitude, line = DayLine(carvedLatitude, Pin);
        if (far < 1e-4f) return 0f;
        float aside = Mathf.Acos(Mathf.Clamp(line / far, -1f, 1f)) * Mathf.Rad2Deg, way = WayPassage.Bearing(end);
        return Mathf.Repeat(sun.x > 0f ? way + aside : way - aside, 360f);
    }

    public static float BoardSure(Vector3 sun) => !ShadowOnBoard(sun) ? 0f : Mathf.Clamp01((Mathf.Abs(ShadowEnd(sun, Pin).x) / Pin - 0.2f) / 0.6f);
}
