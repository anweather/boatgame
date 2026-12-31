using UnityEngine;

// The lamp line at the landing of the town in the caps (GLOSSARY: a thing between two): a line over the shore that comes down while somebody hauls at its post and runs up again by itself when they let go. Whoever has a lantern hangs it on while the line is low: two at once with a friend at the post, one alone by hauling and then hurrying under it. On the ground, x and z.
public static class LampLine
{
    public const float Takes = 1.9f, Under = 2.1f, Falls = 1.3f, Rises = 7f, Holds = 0.45f, High = 4f, Low = 1.75f;

    public static float Goes(float down, bool hauled, float dt) => Mathf.Clamp01(down + (hauled ? dt / Falls : -dt / Rises));

    public static float HighOf(float down) => Mathf.Lerp(High, Low, Mathf.SmoothStep(0f, 1f, down));

    public static bool Reaches(Vector2 at, Vector2 thing) => (at - thing).magnitude < Takes;

    public static bool Hangs(Vector2 at, Vector2 hook, float down) => down >= Holds && (at - hook).magnitude < Under;
}
