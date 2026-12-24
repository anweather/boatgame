using UnityEngine;

// Where a sound whose loudness is worked out by its owner is heard from (thunder, a whirlpool's roar): its true place on the ear's own side of the world's seam, so its bearing is right everywhere and the same on every machine, with a near and a far so wide that distance takes nothing off it again; and how much of it leans to one ear, less the wider the piece of sky or sea it comes from (the mean lean of a source spread evenly over that many degrees).
public static class HeardFrom
{
    public const float FullWithin = 80000f, Gone = 160000f;

    public static Vector3 Place(Vector3 ear, Vector3 place) => new Vector3(World.Near(place.x, ear.x), place.y, place.z);

    public static float Lean(float degreesWide)
    {
        float half = Mathf.Clamp(degreesWide, 0f, 360f) * 0.5f * Mathf.Deg2Rad;
        return half < 1e-3f ? 1f : Mathf.Max(0f, Mathf.Sin(half) / half);
    }

    public static (Vector3 place, float lean) Round(Vector3 ear, Vector3 middle, float radius)
    {
        var place = Place(ear, middle);
        return (place, Lean(RoundWide(new Vector2(place.x - ear.x, place.z - ear.z).magnitude, radius)));
    }

    public static float RoundWide(float distance, float radius) =>
        distance >= radius ? 2f * Mathf.Asin(radius / distance) * Mathf.Rad2Deg : Mathf.Lerp(360f, 180f, distance / radius);
}
