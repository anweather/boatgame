using System.Collections.Generic;

// A seed's islands for the plants' and the strewn things' tests: the small island the home was grown from (what grows on the home itself is GrownDressingTests'), the squares round it and the wreck island, shared by BeachPlantTests, InlandPlantTests and StrewnTests, which run in different core test projects.
public static class SeededIslands
{
    public static List<IslandPlan> Plans(int seed, int squares = 2)
    {
        var plans = new List<IslandPlan> { IslandPlan.MakeKeptHome(seed) };
        for (int j = -squares; j <= squares; j++)
            for (int i = -squares; i <= squares; i++)
            {
                if (i == 0 && j == 0) continue;
                var p = IslandPlan.For(seed, i, j);
                if (p != null) plans.Add(p);
            }
        plans.Add(IslandPlan.Wreck(seed));
        return plans;
    }
}
