// Where in the world a hand-shaped island could stand, the same place in every world (#1625): on the side of home its first sight asks for (the dawn behind the Door, the dawn on the Sail, the Sisters open to the south), a voyage away, over the horizon from home, and clear of every island and sea lane of the seeds tried, by the fjord island's own clearing (FjordSurvey.Clearance).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using UnityEngine;

public static class Placed
{
    const float Reach = 1000f, Nearest = 36000f, Farthest = 56000f, Step = 500f, Turn = 2.5f, Aside = 15f;

    public static void Find(SongIsland land, int seeds)
    {
        var world = new IslandWorld();
        var all = new (List<PlacedIsland> placed, List<SeaLane> lanes, List<(Vector2, float)> planned)[seeds];
        float toward = land.HomeBearing + 180f;
        float nearest = land.Key == "sisters" ? 18000f : Nearest, farthest = land.Key == "sisters" ? 30000f : Farthest;
        for (int k = 0; k < seeds; k++) all[k].planned = new List<(Vector2, float)>();
        var middle = World.HomeCentre + IslandShape.Compass(toward) * (0.5f * (nearest + farthest));
        int wide = Mathf.CeilToInt(18000f / IslandPlan.Square) + 1, i0 = Mathf.RoundToInt(middle.x / IslandPlan.Square), j0 = Mathf.RoundToInt(middle.y / IslandPlan.Square);
        for (int k = 0; k < seeds; k++)
        {
            for (int j = j0 - wide; j <= j0 + wide; j++)
                for (int i = i0 - wide; i <= i0 + wide; i++)
                {
                    var p = world.For(k + 1, i, j);
                    if (p != null) all[k].planned.Add((p.centre, p.half));
                }
        }
        var hands = new List<Vector3>[seeds];
        for (int k = 0; k < seeds; k++) hands[k] = world.HandMade(k + 1);
        Parallel.For(0, seeds, new ParallelOptions { MaxDegreeOfParallelism = 2 }, k =>
        {
            all[k].placed = IslandLayout.All(k + 1, hands[k]);
            all[k].lanes = WorldSites.Make(k + 1, all[k].placed).lanes;
        });
        var best = (bearing: 0f, away: 0f, clear: float.MinValue, crowded: 0);
        for (float bearing = toward - Aside; bearing <= toward + Aside; bearing += Turn)
            for (float away = nearest; away <= farthest; away += Step)
            {
                var at = World.HomeCentre + IslandShape.Compass(bearing) * away;
                float clear = float.MaxValue;
                int crowded = 0;
                foreach (var (placed, lanes, planned) in all)
                {
                    float c = FjordSurvey.Clearance(placed, lanes, planned, at, Reach, out _);
                    clear = Mathf.Min(clear, c);
                    if (c < 0f) crowded++;
                }
                if (clear > best.clear) best = (bearing, away, clear, crowded);
            }
        var where = World.HomeCentre + IslandShape.Compass(best.bearing) * best.away;
        float top = land.Size().highest + 15f;
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0}: the clearest place over seeds 1 to {1}: {2:0.0} km from home at {3:0.0} degrees, {4:0} m clear of every other island and lane at the least (an island overlaps it in {5} worlds), warmth {6:0.00}, latitude {7:0}, home {8} it",
            land.Name, seeds, best.away / 1000f, Mathf.Repeat(best.bearing, 360f), best.clear, best.crowded, IslandRecipe.WarmthAt(where.y), Warmth.Latitude(where.y), Views.AcrossTheSea(4.7f, top, best.away, NewHomeRules.SeenOver) ? "sees" : "does not see"));
    }
}
