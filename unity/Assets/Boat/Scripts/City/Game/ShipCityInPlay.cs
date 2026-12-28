using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A city of ships once she lies in the world (#1794): among her ships one walks as in a town, by narrow lanes, through doors and under decks, and hauls oneself out of the water onto any raft (TownWalk); and over her fires and stovepipes stand the thin smokes the villages have (SmallPlaceSmokes). It goes with the city's own object. A city on land gets none of it.
public sealed class ShipCityInPlay : MonoBehaviour
{
    public const float Beside = 6f, UnderWater = 4f, Over = 24f;

    CityScene city;
    System.Func<Vector3, bool> here, hereBefore;
    System.Func<Vector3, float> ground, groundBefore;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Fill()
    {
        CityScene.Ready -= Begin;
        CityScene.Ready += Begin;
    }

    static void Begin(CityScene city)
    {
        if (city.Ships == null || !city.Laid || city.GetComponent<ShipCityInPlay>() != null) return;
        city.gameObject.AddComponent<ShipCityInPlay>().Of(city);
    }

    void Of(CityScene laid)
    {
        city = laid;
        (hereBefore, groundBefore) = (TownWalk.Here, TownWalk.Ground);
        TownWalk.Here = here = at => Within(at) || hereBefore != null && hereBefore(at);
        TownWalk.Ground = ground = at => Within(at) || groundBefore == null ? city.Underfoot.At(Local(at)) : groundBefore(at);
        SmallPlaceSmokes.Over(transform, city.Ships.made.fires.Select(city.World), city.Centre);
    }

    Vector2 Local(Vector3 at) => new(at.x - city.Centre.x, at.z - city.Centre.y);

    bool Within(Vector3 at) => at.y > -UnderWater && at.y < Over && city.Ships.Off(Local(at)) < Beside;

    void OnDestroy()
    {
        if (TownWalk.Here == here) TownWalk.Here = hereBefore;
        if (TownWalk.Ground == ground) TownWalk.Ground = groundBefore;
    }
}
