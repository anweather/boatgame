using System.Collections.Generic;
using UnityEngine;

// The numbers every great city is laid by (C30), and its people: how many homes a city has, the households in each, by the share of one, two and three in a household, and the storeys they want.
public static class CityPlans
{
    public const float Across = 600f, WalkPace = 3.2f, HarbourRadius = 150f, PontoonLongest = 160f, PontoonStep = 2f;
    public const float Radius = Across * 0.5f;
    public const int SizeFrom = 600, SizeTo = 1500, SizeAHouse = 5, MostShops = 5, HouseholdSalt = 1293, LeastHouseholds = 120, HouseholdsAStorey = 2;
    public static readonly int[] HouseholdShares = { 60, 30, 10 };
    public const float PoorShare = 0.25f, HoldsAt = 0.4f, WaterfrontRise = 6f, WaterfrontDeep = 2f;
    public const float Cell = 2f, Margin = 220f, StreetClear = 0.5f, PlotLowest = 0.6f, StreetLowest = 0.4f, WetLowest = 0.45f, CliffSlope = 0.9f, PlotMostRise = 5f, BuildingMostRise = 1.5f;
    public const float LeastStreet = 12f, Densify = 4f, MarketRadius = 30f, QuayLength = 60f, QuayDepth = 12f, PlotGap = 1f, NearPad = 4f;
    public const int Stalls = 12, MostPlaceRings = 40, Bollards = 6, Troughs = 3;
    public const float LampEvery = 25f, BenchEvery = 60f, BerthDepth = 1.2f, Freeboard = 1.5f, FlagshipDepth = 4f;

    public static float DeckAt(float seaHeight, BuildingType berth) => seaHeight + (berth.role == BuildingRole.PoorHouse || berth.role == BuildingRole.Sacred ? Freeboard * 0.3f : Freeboard);

    public static float WalkSeconds(float metres) => metres / WalkPace;

    public static int HousesOf(int seed) => (SizeFrom + (int)(Seeded.Plan(seed, 1290) * (SizeTo - SizeFrom + 1))) / SizeAHouse;

    public static int HouseholdOf(int seed, int home)
    {
        int u = (int)(Seeded.Unit(seed, home, HouseholdSalt) * 100f), sum = 0;
        for (int k = 0; k < HouseholdShares.Length; k++)
        {
            sum += HouseholdShares[k];
            if (u < sum) return k + 1;
        }
        return HouseholdShares.Length;
    }

    public static float HouseholdMean
    {
        get
        {
            int all = 0, people = 0;
            for (int k = 0; k < HouseholdShares.Length; k++)
            {
                all += HouseholdShares[k];
                people += HouseholdShares[k] * (k + 1);
            }
            return people / (float)System.Math.Max(1, all);
        }
    }

    public static bool Home(CityPlot p) => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse;

    public static int[] HouseholdsAHome(List<CityPlot> homes) => HouseholdsAHome(homes, 0, null);

    public static int[] HouseholdsAHome(List<CityPlot> homes, int wanted, System.Func<CityPlot, bool> first)
    {
        int n = homes.Count, all = System.Math.Max(System.Math.Max(n, LeastHouseholds), wanted);
        var order = new List<int>();
        for (int k = 0; k < n; k++) order.Add(k);
        order.Sort((a, b) =>
        {
            if (first != null && first(homes[a]) != first(homes[b])) return first(homes[a]) ? -1 : 1;
            int c = (homes[b].BuildingWidth * homes[b].BuildingDepth).CompareTo(homes[a].BuildingWidth * homes[a].BuildingDepth);
            return c != 0 ? c : a.CompareTo(b);
        });
        var count = new int[n];
        for (int r = 0; r < n; r++) count[order[r]] = all / n + (r < all % n ? 1 : 0);
        return count;
    }

    public static int StoreysOf(CityPlot p) => p.households == null || p.households.Length <= 1 ? p.type.floors : System.Math.Max(p.type.floors, (p.households.Length + HouseholdsAStorey - 1) / HouseholdsAStorey);

    public static bool Holds(CityPlot p) => p.width + 0.01f >= p.type.width && p.depth + 0.01f >= p.type.depth;

    public static bool Tall(CityPlan plan, CityPlot p)
    {
        if (plan.theme == null || plan.Rules.tallFloors <= 0 || p.type.role != BuildingRole.House || !Holds(p) || p.depth + 0.01f < plan.Rules.tallDepth) return false;
        var look = LookAt(plan, p.at);
        if (look != null && look.floors > 0) return look.floors >= plan.Rules.tallFloors;
        return !plan.Rules.tallMiddleOnly || p.standing == Standing.Middle;
    }

    public static CityQuarter QuarterAt(CityPlan plan, Vector2 at)
    {
        CityQuarter best = null;
        foreach (var q in plan.quarters)
            if (best == null || (q.at - at).sqrMagnitude < (best.at - at).sqrMagnitude) best = q;
        return best;
    }

    public static CityQuarterLook LookAt(CityPlan plan, Vector2 at) => plan.theme == null || !plan.Rules.Quartered ? null : plan.Rules.LookOf(QuarterAt(plan, at)?.kind);

    public static int StoreysOf(CityPlan plan, CityPlot p) => Tall(plan, p) ? System.Math.Max(plan.Rules.tallFloors, StoreysOf(p)) : StoreysOf(p);

    public static int HouseholdsWanted(CityPlan plan, int homes) => plan.theme != null && plan.Rules.mostHouseholds > 1 ? System.Math.Min(plan.housesWanted, homes * plan.Rules.mostHouseholds) : 0;

    public static int Households(CityPlan plan, int seed)
    {
        var homes = plan.plots.FindAll(Home);
        int wanted = HouseholdsWanted(plan, homes.Count);
        var count = wanted > 0 ? HouseholdsAHome(homes, wanted, p => Tall(plan, p)) : HouseholdsAHome(homes);
        int household = 0, people = 0;
        for (int k = 0; k < homes.Count; k++)
        {
            var p = homes[k];
            p.households = new int[count[k]];
            p.dwellers = 0;
            for (int h = 0; h < count[k]; h++)
            {
                p.households[h] = HouseholdOf(seed, household++);
                p.dwellers += p.households[h];
            }
            p.storeys = StoreysOf(plan, p);
            people += p.dwellers;
        }
        return people;
    }
}
