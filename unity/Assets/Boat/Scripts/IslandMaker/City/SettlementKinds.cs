using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The settlements' own kinds of building behind one face (D56): a settlement plan's building names its kind (SettlementBuilding.kit) and this finds the kit that makes it, the fjord town's (FjordTownKit), the stilt quarter's (StiltQuarterKit) , the cap landing's (CapLandingKit), the chalk quarter's (ChalkQuarterKit) or the home village's (HomeVillageKit), so the drawer and the kit bench name neither; which of a plan's buildings of a kind to show side by side, the ones that differ most, and what each is in words.
public static class SettlementKinds
{
    public const float MudUnder = -0.6f;

    public static bool OverMud(string kit) => Stilt(kit);

    static bool Stilt(string kit) => Array.IndexOf(StiltQuarterKit.Kinds, kit) >= 0;

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null) => Stilt(h.kit) ? StiltQuarterKit.Make(h, below) : CapLandingKit.Has(h.kit) ? CapLandingKit.Make(h, below) : ChalkQuarterKit.Has(h.kit) ? ChalkQuarterKit.Make(h, below) : HomeVillageKit.Has(h.kit) ? HomeVillageKit.Make(h, below) : FjordTownKit.Make(h, below);

    public static string Said(SettlementBuilding h) => Stilt(h.kit) ? StiltQuarterKit.Said(h) : CapLandingKit.Has(h.kit) ? CapLandingKit.Said(h) : ChalkQuarterKit.Has(h.kit) ? ChalkQuarterKit.Said(h) : HomeVillageKit.Has(h.kit) ? HomeVillageMade.Said(h) : FjordTownKit.Said(h);

    public static List<int> Shown(SettlementPlan plan, string kind, int count)
    {
        if (HomeVillageKit.Has(kind)) return HomeVillageMade.Shown(plan, kind).Take(count).ToList();
        bool cap = CapLandingKit.Has(kind);
        bool chalk = ChalkQuarterKit.Has(kind);
        if (!Stilt(kind) && !cap && !chalk) return FjordTownKit.Shown(plan, kind, count);
        var all = Enumerable.Range(0, plan.buildings.Count).Where(i => plan.buildings[i].kit == kind).ToList();
        var said = all.ToDictionary(i => i, i => cap ? CapLandingKit.Features(plan.buildings[i]) : chalk ? ChalkQuarterKit.Features(plan.buildings[i]) : StiltQuarterKit.Features(plan.buildings[i]));
        var shown = new List<int>();
        int Apart(int i, int o) => said[i].Where((f, k) => f != said[o][k]).Count();
        while (shown.Count < count && shown.Count < all.Count)
            shown.Add(all.Where(i => !shown.Contains(i)).OrderByDescending(i => shown.Count == 0 ? (cap ? said[i].Count(f => f.StartsWith("+")) : 0) : shown.Min(o => Apart(i, o)) * 10 + shown.Sum(o => Apart(i, o))).First());
        return shown;
    }
}
