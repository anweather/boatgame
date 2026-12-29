using System.Collections.Generic;
using UnityEngine;

// Where the names of a city of ships' ways stand (#1794): on the deck itself, at the edge of each named way near its two ends, for beside a way there is only water or a ship.
public static class ShipSigns
{
    public const float From = 1.4f, To = 9f, Every = 0.8f, InFromEdge = 0.22f, Clear = 1.3f;

    public static List<SignPost> Spots(CityPlan plan, ShipsMade made)
    {
        var spots = new List<SignPost>();
        var said = new HashSet<(string, int)>();
        foreach (var s in plan.streets)
        {
            if (s.name == null || s.borrowed || !plan.signs.Exists(g => g.on == "street corner" && g.words == s.name)) continue;
            for (int end = 0; end < 2; end++)
            {
                if (!said.Add((s.name, end)) || Spot(plan, made, s, end == 0) is not { } spot) continue;
                if (SignPost.Shared(spots, spot.at, s.name) is { } shared) shared.Board(s.name, spot.along);
                else spots.Add(new SignPost(spot.at, spot.foot, spot.name, spot.along));
            }
        }
        return spots;
    }

    static (string name, Vector2 at, Vector2 along, float foot)? Spot(CityPlan plan, ShipsMade made, CityStreet s, bool first)
    {
        for (float t = From; t < Mathf.Min(To, s.Length * 0.5f); t += Every)
            foreach (float hand in new[] { 1f, -1f })
            {
                var on = CityLines.Along(s.way, first ? t : s.Length - t, out var way);
                if (!first) way = -way;
                var at = on + new Vector2(way.y, -way.x) * (hand * (s.way.halfWidth - InFromEdge));
                if (plan.plots.Exists(p => (p.Door - at).magnitude < Clear) || made.lamps.Exists(l => (new Vector2(l.at.x, l.at.z) - at).magnitude < 0.8f) || plan.streets.Exists(o => o != s && o.way.Nearest(at, out _) < o.way.halfWidth + 0.3f)) continue;
                s.way.Nearest(at, out float up);
                return (s.name, at, way, up);
            }
        return null;
    }
}
