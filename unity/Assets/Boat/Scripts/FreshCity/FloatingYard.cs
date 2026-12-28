using System.Linq;
using UnityEngine;

// Where a city that builds nothing on its shore takes its ships (#1794): the floating yard of its kit, moored straight out from the landing in water deep enough for them; its landing and its yard are one, and the way out begins at its far end.
public static class FloatingYard
{
    public const float Off = 1f, WayOut = 40f;

    public static void Moor(CityPlan plan)
    {
        var type = plan.theme.buildings.FirstOrDefault(b => b.floating);
        if (type == null) return;
        plan.plots.Add(plan.shipyard = new CityPlot { type = type, zone = type.zone, front = -plan.seaward, width = type.width, depth = type.depth, at = plan.quay + plan.seaward * (type.depth * 0.5f + Off), floor = 0f });
        plan.quayEnd = plan.quay + plan.seaward * (type.depth + Off * 2f);
        plan.anchorage = plan.quayEnd + plan.seaward * WayOut;
    }
}
