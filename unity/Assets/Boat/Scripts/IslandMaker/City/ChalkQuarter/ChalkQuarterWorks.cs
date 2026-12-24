using System;
using System.Collections.Generic;
using UnityEngine;
using static ChalkBank;
using static ChalkGreens;
using static ChalkHarbour;
using static ChalkStreets;

// What stands between the chalk quarter's buildings: the quay's stone face, steps, crane, bollards and boats; the ship on her slip with the yard's timber, saw pit, steam box and quote board; the streets' kerbs, flint cobbles, steps and garden walls, the Bourne running in its stone channel beside the main street; lamps, benches, carts and long dyed cloths drying across the way; the market's house, stalls, well and folds; the greens' play things; the hedge on the bank, its gates and towers; the white horse on the hill and the white rocks at the cliffs' feet. Each thing a recipe of its own placed near where it stands, so what is far is drawn plain.
public static class ChalkQuarterWorks
{
    public static IEnumerable<(KitRecipe, Vector3, float)> Of(ChalkQuarterPlan plan, Func<float, float, float> ground, int state)
    {
        var l = new ChalkLaid(plan, ground, state);
        Horse(l);
        Harbour(l);
        Yard(l);
        foreach (var w in plan.ways) Street(l, w);
        Bourne(l);
        Cloths(l);
        Doorsteps(l);
        MarketPlace(l);
        Greens(l);
        HallYard(l);
        Pasture(l);
        Lamps(l);
        Bank(l);
        Cliffs(l);
        return l.all;
    }

    public static void Sheep(KitRecipe r, Vector3 at, float turn, int k) => ChalkGreens.Sheep(r, at, turn, k);
}
