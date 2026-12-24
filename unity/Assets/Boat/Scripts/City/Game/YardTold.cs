using UnityEngine;

// What home's people say, in one line, of where a ship is built, to a crew that has done them FromJobs jobs and has laid nothing on the wright's bench yet: the city's name and the way to it by the sun. Nobody else in the world says it, and without it a crew has no reason to save a coin (docs/design/studies/the-whole-voyage.md).
public static class YardTold
{
    public const int FromJobs = 2;
    public const float HomeWithin = 900f;

    public static string Words(ShipCity city, string name, CrewAsks asks)
    {
        if (city == null || string.IsNullOrEmpty(name) || asks?.yard == null || asks.jobs < FromJobs || asks.yard.paidAt.Count > 0 || asks.yard.launched > 0) return null;
        var way = World.Offset(World.HomeCentre, city.at);
        return $"They build ships at {name}. Sail {Directions.Sun(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg)}.";
    }
}
