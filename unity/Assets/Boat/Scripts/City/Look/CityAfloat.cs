using System.Collections.Generic;
using UnityEngine;

// What a great city lays on the water (#1785): a hull at its own waterline, a sunk one awash and a raft on the sea (Rides); a jetty at the height of the bank it is entered from, as high as JettyHighest over the sea (Jetty); whether a plot of a city of lashed hulls lies over water deep enough to float in (Lashed); and that city's walkways, planks on tarred floats along the plan's ways at the plan's height, wherever the sea is under them (Walkways).
public static class CityAfloat
{
    public const float LashedUnder = 0.5f, Awash = 0.4f, JettyHighest = 3f, WalkPiece = 6f, WalkLeast = 0.5f;

    public static bool Lashed(string city, float ground, float sea) => city != null && ground < sea - LashedUnder && KitBuildings.City(city) is { Lashed: true };

    public static float Rides(KitRecipe r, float sea) => r.Rides ? sea - r.waterline : r.role is BuildingRole.PoorHouse or BuildingRole.Sacred ? sea - Awash : sea;

    public static float Jetty(KitRecipe r, float sea, IEnumerable<Vector2> corners, Vector3 corner, Vector2 front, bool mirrored, System.Func<Vector2, float> ground)
    {
        float low = float.MaxValue;
        foreach (var c in corners) low = Mathf.Min(low, ground(c));
        float at = Mathf.Max(sea, low);
        foreach (var d in r.doors) at = Mathf.Max(at, Mathf.Min(sea + JettyHighest, KitDoorstep.AtTheDoor(r, d, corner, front, mirrored, ground)));
        return at;
    }

    public static List<CityBlocks.Laid> Walkways(CityPlan plan, System.Func<Vector2, float> ground, float sea)
    {
        var laid = new List<CityBlocks.Laid>();
        var city = CityThemes.KitOf(plan.theme);
        foreach (var street in plan.streets)
        {
            var line = street.way.points;
            for (int i = 1; i < line.Count && street.kind == CityStreetKind.Walkway; i++) Run(laid, city, line[i - 1], line[i], street.way.halfWidth * 2f, ground, sea);
        }
        return laid;
    }

    static void Run(List<CityBlocks.Laid> laid, KitCity city, Vector3 a, Vector3 b, float wide, System.Func<Vector2, float> ground, float sea)
    {
        var flat = new Vector2(b.x - a.x, b.z - a.z);
        float run = flat.magnitude;
        if (run < WalkLeast) return;
        int n = Mathf.Max(1, Mathf.CeilToInt(run / WalkPiece));
        float each = run / n;
        var front = new Vector2(-flat.y, flat.x) / run;
        var side = new Vector2(front.y, -front.x);
        for (int k = 0; k < n; k++)
        {
            var mid = Vector3.Lerp(a, b, (k + 0.5f) / n);
            if (ground(new Vector2(mid.x, mid.z)) > sea - LashedUnder) continue;
            var corner = new Vector2(mid.x, mid.z) + side * (each * 0.5f) + front * (wide * 0.5f);
            laid.Add(new CityBlocks.Laid(city.walkway(each, wide, mid.y - sea), new Vector3(corner.x, sea, corner.y), CityBlocks.Facing(front), false));
        }
    }
}
