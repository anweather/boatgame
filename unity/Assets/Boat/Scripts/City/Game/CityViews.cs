using UnityEngine;

// Where the views and films stand in the city's own scene (F36; ViewTaker's quay:<out>,<up>[,<side>]): the game's side of the city, so the views name neither the city's scene nor its look (T111, T114).
public static class CityViews
{
    public static bool In => CityStart.In;

    public static bool Laid => CityScene.Instance != null && CityScene.Instance.Laid;

    public static void Quay(float outward, float up, float side, float seaLevel, out Vector3 eye, out Vector3 way, out Vector3 middle)
    {
        var city = CityScene.Instance;
        var (from, to) = CityPaving.QuayLine(city.Plan);
        var dir = (to - from).normalized;
        var at = to + dir * outward + new Vector2(dir.y, -dir.x) * side;
        eye = city.World(new Vector3(at.x, seaLevel + up, at.y));
        way = new Vector3(dir.x, 0f, dir.y);
        middle = new Vector3(city.Centre.x, 0f, city.Centre.y);
    }
}
