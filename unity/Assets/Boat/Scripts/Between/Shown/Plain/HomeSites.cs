using System.Collections.Generic;
using UnityEngine;

// The home island handed to BetweenSites (-between-two): its height, its village and where no one may build, what else has its place there (the leading marks, handed in when both are on), and its palms brought from the island's own frame, in which they are kept, to the world's.
public static class HomeSites
{
    public static List<BetweenSites.Trunk> TrunksOf(IslandPlan plan, int seed)
    {
        var trunks = new List<BetweenSites.Trunk>();
        var middle = new Vector3(plan.centre.x, 0f, plan.centre.y);
        foreach (var p in PalmGroves.Place(plan, seed)) trunks.Add(new BetweenSites.Trunk { foot = middle + p.at, height = p.height, crown = plan.centre + p.Crown });
        return trunks;
    }

    public static ThrowingPlace ToThrowAt(int seed)
    {
        var plan = IslandPlan.Home(seed);
        return ThrowingPlace.Near(plan.village, plan.Height, p => PalmGroves.InTheWay(plan, p), TrunksOf(plan, seed));
    }

    public static BetweenSites AtHome(int seed, System.Func<Vector2, bool> taken = null)
    {
        var plan = IslandPlan.Home(seed);
        return BetweenSites.On(plan.village, plan.Height, p => PalmGroves.InTheWay(plan, p) || taken != null && taken(p), TrunksOf(plan, seed));
    }
}
