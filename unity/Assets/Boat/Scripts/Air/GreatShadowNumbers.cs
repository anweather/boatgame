using UnityEngine;

// The giant bird's shadow as the numbers GreatShadow.hlsl reads (K43): its middle on the sea with its half span and strength; the way it goes and how far a metre of height carries it down the sun's rays; how its wings stand, how soft its edge is at the sea, how that softness falls with height and how much its span has drawn in; and the frame its outline's picture is read in.
public readonly struct GreatShadowNumbers
{
    public const float SunHalfBreadth = 0.00465f;

    public readonly Vector4 at, way, wings;

    public static Vector4 Frame => new(RocSquare.Across, RocSquare.From, RocSquare.Along, 0f);

    public GreatShadowNumbers(Vector2 middle, float halfSpan, float strength, Vector2 goes, Vector3 sun, float birdHigh, float lift, float narrowed)
    {
        float up = Mathf.Max(sun.y, 0.05f);
        at = new Vector4(middle.x, middle.y, halfSpan, strength);
        way = new Vector4(goes.x, goes.y, sun.x / up, sun.z / up);
        wings = new Vector4(lift, SunHalfBreadth * birdHigh / up, 1f / birdHigh, 1f / narrowed);
    }
}
