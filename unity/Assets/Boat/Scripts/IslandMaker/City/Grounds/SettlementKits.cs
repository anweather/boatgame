using System;
using System.Collections.Generic;

// The settlements' own kinds of building by the kind's name (SettlementBuilding.kit): which kit raises it, says it and picks the ones to show, so the drawing of a settlement and the kit bench ask one place and name no town.
public static class SettlementKits
{
    public static KitRecipe Make(SettlementBuilding h, Func<UnityEngine.Vector2, float> below = null) => BoneLandingKit.Has(h.kit) ? BoneLandingKit.Make(h, below) : FjordTownKit.Make(h, below);

    public static string Said(SettlementBuilding h) => BoneLandingKit.Has(h.kit) ? BoneLandingKit.Said(h) : FjordTownKit.Said(h);

    public static List<int> Shown(SettlementPlan plan, string kind, int count) => BoneLandingKit.Has(kind) ? BoneLandingKit.Shown(plan, kind, count) : FjordTownKit.Shown(plan, kind, count);
}
