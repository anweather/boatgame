using System.Collections.Generic;
using UnityEngine;

// The village's homes as a face (C149): left empty the village is its six old huts (HutPlan.Of); filled (City/Game/HomeVillageDrawn, the starting village laid again fresh) it gives the round huts play walks into, rests in and shelters under, the walk-in hut at index 2, while Village.HomesDrawn draws everything else of the new village under the village's own object. The land names nothing of the island maker or the city; only the filler does.
public static class VillageHomes
{
    public static IVillageHomes Laid;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() => Laid = null;
}

public interface IVillageHomes
{
    IReadOnlyList<HutPlan.Hut> Huts(int seed);
}
