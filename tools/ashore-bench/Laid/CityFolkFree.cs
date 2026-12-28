// Whether the people out in a city stand free (#1794): nobody who is shown at that hour has their middle inside a house or in a retaining wall; how many do and where, one line that tools/cities/make-city.mjs reads.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class CityFolkFree
{
    const float WallThick = 0.3f;

    public static string Said(CityCrowd crowd, CityPlan plan, List<EarthRun> runs, int day, float hour)
    {
        var out_ = crowd.Everyone(day, hour).Where(f => f.Shown).ToList();
        var inside = out_.Where(f => InAHouse(plan, f.at) || InAWall(runs, f.at)).ToList();
        return string.Format(CultureInfo.InvariantCulture, "people free: {0} of {1}{2}", out_.Count - inside.Count, out_.Count, string.Concat(inside.Select(f => string.Format(CultureInfo.InvariantCulture, "; somebody {0} inside {1} at {2:0.0},{3:0.0}, by the {4}", f.pose, InAHouse(plan, f.at) ? "a house" : "a wall", f.at.x, f.at.y, plan.plots.OrderBy(p => (p.at - f.at).magnitude).First().type.name))));
    }

    static bool InAHouse(CityPlan plan, Vector2 at) => plan.plots.Any(p => CityClear.Drawn(p) && !CityClear.Open(p) && !p.Open && p.type.role != BuildingRole.Sacred && new SquareOblong(p.Building, p.front, p.BuildingWidth - 0.2f, p.BuildingDepth - 0.2f).Off(at) <= 0f);

    static bool InAWall(List<EarthRun> runs, Vector2 at)
    {
        foreach (var r in runs)
            for (int k = 1; k < r.line.Count; k++)
                if (FreshLines.Off(at, new Vector2(r.line[k - 1].x, r.line[k - 1].z), new Vector2(r.line[k].x, r.line[k].z)) < WallThick) return true;
        return false;
    }
}
