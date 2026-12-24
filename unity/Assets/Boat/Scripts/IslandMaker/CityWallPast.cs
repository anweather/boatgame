using System.Collections.Generic;
using UnityEngine;

// A wall's end carried round the outlying homes in its way (C58): the way round them laid again as long as it rings plots it must take back inside, PastTakeMost of them at the most.
public static class CityWallPast
{
    public const float PastNear = 60f;
    public const int PastTakeMost = 4;

    internal static bool NearOutlying(CityWall wall, Vector2 end)
    {
        foreach (var q in wall.outside)
            if ((q.at - end).sqrMagnitude < PastNear * PastNear) return true;
        return false;
    }

    internal static bool PastTheOutlying(CityWallSite site, CityWallRun run, Vector2 end, out List<Vector2> way, out List<object> ringed, out List<Vector2> ring)
    {
        var taken = new List<object>();
        ringed = null;
        ring = null;
        way = null;
        for (int pass = 0; pass <= CityWalls.RootPasses; pass++)
        {
            way = new CityWallWayRound(site, run, end, taken).ToTheWater();
            if (way == null) return false;
            ring = new List<Vector2> { end };
            ring.AddRange(way);
            ringed = Ringed(site.wall, ring);
            var more = ringed.FindAll(t => !taken.Contains(t));
            if (more.Count == 0) return true;
            taken.AddRange(more);
            if (taken.Count > PastTakeMost) return false;
        }
        return false;
    }

    static List<object> Ringed(CityWall wall, List<Vector2> ring)
    {
        var ringed = new List<object>();
        foreach (var q in wall.outside)
            if (CityLines.Within(ring, q.at)) ringed.Add(q);
        foreach (var a in wall.outsideAreas)
            if (CityLines.Within(ring, a.at)) ringed.Add(a);
        return ringed;
    }
}
