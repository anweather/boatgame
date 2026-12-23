using System;
using System.Collections.Generic;
using System.Linq;

// The cone's landing quarter's kinds of building behind one door: each building of the plan made from its line in ConeLandingData by the kit that knows its kind (ConeHouseKit, ConeWorkKit, ConeTempleKit).
public static class ConeLandingKit
{
    public static bool Has(string kit) => Array.IndexOf(ConeLandingData.Kinds, kit) >= 0;

    public static KitRecipe Make(SettlementBuilding b)
    {
        var h = ConeLandingData.All[b.seed];
        var role = h.kit switch { ConeLandingData.Hut => BuildingRole.PoorHouse, ConeLandingData.House => ConeHouseKit.Shop(h) ? BuildingRole.Shop : BuildingRole.House, ConeLandingData.Temple => BuildingRole.Great, _ => BuildingRole.Works };
        var r = new KitRecipe("plain", h.kit, role, false, h.wide, h.deep, b.seed) { floor = 0f };
        int seed = b.seed + 11;
        switch (h.kit)
        {
            case ConeLandingData.Hut: ConeHouseKit.Hut(r, h, seed); break;
            case ConeLandingData.Works: ConeWorkKit.Vault(r, h, seed); break;
            case ConeLandingData.Kilns: ConeWorkKit.Kilns(r, h, seed); break;
            case ConeLandingData.Store: ConeWorkKit.Store(r, h, seed); break;
            case ConeLandingData.Bath: ConeWorkKit.Bath(r, h, seed); break;
            case ConeLandingData.Temple: ConeTempleKit.Temple(r, h, seed); break;
            case ConeLandingData.Tower: ConeTempleKit.Tower(r, h, seed); break;
            default: ConeHouseKit.House(r, h, seed); break;
        }
        return r;
    }

    public static List<int> Shown(SettlementPlan p, string kind)
    {
        var all = Enumerable.Range(0, p.buildings.Count).Where(i => p.buildings[i].kit == kind).ToList();
        return all.OrderBy(i => all.Take(all.IndexOf(i)).Count(o => ConeLandingData.All[p.buildings[o].seed].front == ConeLandingData.All[p.buildings[i].seed].front)).ToList();
    }
}
