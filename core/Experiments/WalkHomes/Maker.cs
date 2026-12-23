// How this branch makes a home and names a plan.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public static class Maker
{
    public static bool Solids => false;
    public static KitRecipe Make(SettlementBuilding h) => QuarterPieces.Kinds(h);
    public static SettlementPlan Plan(string key) => TestGroundVillages.Plan(key);
    public static List<(Vector3 lo, Vector3 hi)> Floors(KitRecipe r) => r.storeys.Select(s => (s.lo, s.hi)).ToList();
}
