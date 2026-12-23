using UnityEngine;

// Whether an island's birds are hushed now (K43): asked by what flies them (Birds) and by what gives them their cries (WorldSound), answered by whatever hushes them; with nobody to answer no bird is ever hushed. A bird flat on its ledge is drawn FlatHigh as high as one sitting and FlatWide as wide.
public static class Hushes
{
    public static System.Func<IslandPlan, double, ColonyHush?> Answer;

    public static ColonyHush? Over(IslandPlan island, double clock) => Answer?.Invoke(island, clock);

    public const float FlatHigh = 0.45f, FlatWide = 1.12f;
}
