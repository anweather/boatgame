using System.Collections.Generic;
using UnityEngine;

// A sleeping mat that found no room near where it was meant (HomeHouseholds): laid at the nearest place of the whole floor where it fits, turned as it must be, so that nobody of the house sleeps in the sail house for want of a bed.
public static class HomeMats
{
    const float Step = 0.15f, Turn = 15f;

    public static bool Laid(HomeVillagePlan plan, HomeHut h, HomeThing mat, Vector2 meant, float turned)
    {
        var floor = new List<Vector2>(h.Footprint(Step));
        floor.Sort((a, b) => (a - meant).sqrMagnitude.CompareTo((b - meant).sqrMagnitude));
        foreach (var at in floor)
        {
            mat.at = at;
            if (!Fits(plan, h, mat, turned)) continue;
            mat.pushed = (at - meant).magnitude;
            mat.y = h.floor;
            plan.things.Add(mat);
            return true;
        }
        return false;
    }

    static bool Fits(HomeVillagePlan plan, HomeHut h, HomeThing mat, float turned)
    {
        for (float turn = 0f; turn < 180f; turn += Turn)
        {
            mat.turn = turned + turn;
            if (HomeHouseholds.Fits(plan, h, mat)) return true;
        }
        return false;
    }
}
