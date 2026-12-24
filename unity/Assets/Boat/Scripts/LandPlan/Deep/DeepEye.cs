// How an eye gets used to the city under the sea (briefs 316 and 361): the darker the water round it the more of the light it takes, and it takes the water's own colour for white by two thirds; slow, as an eye is. The game's shaders and the page's last picture are multiplied by it.
using UnityEngine;

public static class DeepEye
{
    public const float Takes = 0.62f, Least = 0.006f, Curve = 0.72f, Used = 0.66f, TintLeast = 0.25f, SkyHere = 0.12f, SunHere = 0.16f, LampHere = 0.7f, LooksDown = 24f, Follows = 0.9f, InABell = 1.25f, LampInABell = 0.1f;
    public static readonly Vector3 Red = new(0.2f, 0.6f, 0.35f), White = new(0.25f, 0.55f, 0.2f);

    public static Vector3 Here(float depth, float lookDown, Vector3 sky, Vector3 sun, float open, Vector3 lamp, bool bell)
    {
        var left = DeepWater.Left(depth + Mathf.Max(0f, lookDown) * LooksDown);
        float l = bell ? LampInABell : LampHere, s = SkyHere + open;
        return new Vector3(left.x * (sky.x * s + sun.x * SunHere) + lamp.x * l, left.y * (sky.y * s + sun.y * SunHere) + lamp.y * l, left.z * (sky.z * s + sun.z * SunHere) + lamp.z * l);
    }

    public static float Opens(Vector3 here, bool bell) => Takes / Mathf.Pow(Vector3.Dot(here, Red) + Least, Curve) * (bell ? InABell : 1f);

    public static Vector3 Whites(Vector3 here)
    {
        float grey = Mathf.Max(Vector3.Dot(here, White), 1e-6f);
        float Of(float v) => 1f / (1f - Used + Used * Mathf.Max(v / grey, TintLeast));
        return new Vector3(Of(here.x), Of(here.y), Of(here.z));
    }

    public static float Followed(float was, float wants, float dt) => was + (wants - was) * (1f - Mathf.Exp(-dt * Follows));
}
