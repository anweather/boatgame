using System.Collections.Generic;
using UnityEngine;

// One island's shore as a few straight strokes, for what shows an island beside the chart itself, an ask's token (#1568): the strokes of its coast (ChartCoast) that the crew's chart has, each at the level its side is known at, so a side only glimpsed can be drawn broken and one never seen left out, as the chart leaves it.
public readonly struct CoastStroke
{
    public readonly Vector2 from, to;
    public readonly Charted known;

    public CoastStroke(Vector2 from, Vector2 to, Charted known)
    {
        this.from = from;
        this.to = to;
        this.known = known;
    }
}

public static class ChartOutline
{
    public const int Strokes = ChartedIsland.Sides * 2;

    public static List<CoastStroke> Of(ChartedIsland island, Vector2[] coast)
    {
        var seen = new List<CoastStroke>();
        for (int k = 0; k < coast.Length; k++)
        {
            var known = island.sides[k * ChartedIsland.Sides / coast.Length];
            if (known != Charted.Unseen) seen.Add(new CoastStroke(coast[k], coast[(k + 1) % coast.Length], known));
        }
        return seen;
    }
}
