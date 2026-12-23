// When each lamp of the new village burns (#1631, 206): one after another, by whoever of the home comes by on the way up from the water (NewHomeAlive walks them there; the old ones first, from the fire), each home's own at its hour, the one at the landing before them as the last leave the beach, and out again one by one in the morning. The lamp inside a home is lit as its people go in for the night, so that at the song one counts one lamp a home. The stall, the loom and the shed have none here, so that one counts the homes. Plain hours, so every machine lights the same lamp.
public static class NewHomeEvening
{
    public const float From = 18.45f, Each = 0.16f, WayAt = 18.25f, WayOut = 6.2f, OutFrom = 5.9f, OutEach = 0.07f, InsideFrom = 20.9f;

    static readonly int[] order = { HomeVillageData.Elders, HomeVillageData.NetMender, HomeVillageData.Weaver, HomeVillageData.FisherFamily, HomeVillageData.Kept, HomeVillageData.ReefFamily, HomeVillageData.FisherPair, HomeVillageData.Boatwright };

    public static float Last => From + Each * (order.Length - 1);

    public static float LitAt(int hut) => From + Each * System.Array.IndexOf(order, hut);

    public static float OutAt(int hut) => OutFrom + OutEach * System.Array.IndexOf(order, hut);

    public static bool Lit(Stood s, float hour)
    {
        if (s.slot != null && s.slot == "life " + LifeKind.WayLamp) return hour >= WayAt || hour < WayOut;
        if (s.hut < 0 || s.hut == HomeVillageData.Shed) return false;
        return hour >= LitAt(s.hut) + (s.home ? InsideFrom - From : 0f) || hour < OutAt(s.hut);
    }
}
