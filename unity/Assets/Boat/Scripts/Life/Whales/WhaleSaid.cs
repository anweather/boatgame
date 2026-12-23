using UnityEngine;

// What an islander says of the whales (#1502): the nearest of their roads to where they stand, which way it lies and at what hour of the day they go by there, true every day since the roads keep their hours. One line, in home's plain way, for the talk to say.
public static class WhaleSaid
{
    static readonly string[] ways = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" };

    public static string Line(WhaleRoads roads, Vector2 place, double world, PaceSettings pace)
    {
        var (road, at) = roads.Nearest(place);
        var off = World.Offset(place, at);
        string way = ways[Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(off.x, off.y) * Mathf.Rad2Deg, 360f) / 45f) % 8];
        return $"The great ones go by to the {way}, where it is dark blue. {Hour(roads.HourAt(at, road, world, pace))}, every day. No reef where they swim.";
    }

    public static string Hour(float hour) =>
        hour < 5f ? "While you sleep" : hour < 7.5f ? "With the first light" : hour < 10.5f ? "Before the sun is high" : hour < 13.5f ? "When shadows are short" : hour < 16.5f ? "When the sun leans over" : hour < 19f ? "As the lamps are lit" : "After dark. Listen, then";
}
