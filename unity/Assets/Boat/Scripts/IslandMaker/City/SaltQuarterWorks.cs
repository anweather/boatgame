using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static SaltHill;
using static SaltMarket;
using static SaltPanYards;
using static SaltQuay;
using static SaltStreets;

// What lies between the buildings of the white salt city's quarter (docs/design/studies/city-from-ground/quarters/salt/plan.md): the quay head and its causeway on arches, the pans with their kerbs, brine and cones, the dikes one walks between them, the paving, the market's arcade, stalls and brine clock, the mats over Shade Lane, the salt hill with its benches, ladders and shoots, the greens' play things, lamps, wells, gates in the dike, boats, flamingos and all that is left lying. Every piece is laid from a datum 10 m down, in the ground's own metres.
public static class SaltQuarterWorks
{
    public static IEnumerable<(KitRecipe recipe, Vector3 corner, float turn)> Of(SaltQuarterPlan p)
    {
        var laid = new List<SaltYard>();
        SaltYard New(string name, float x, float z)
        {
            var y = new SaltYard(name, x, z, 5000 + laid.Count * 13);
            laid.Add(y);
            return y;
        }
        QuayHead(New);
        Causeway(New);
        foreach (var pan in SaltGround.Pans) PanOf(New, pan);
        foreach (var w in p.ways) Walked(New, w);
        MarketSquare(New, p);
        ShadeLane(New);
        WhiteArches(New);
        Hill(New, p);
        Dike(New);
        Lamps(New, p);
        Greens(New, p);
        Wells(New, p);
        SaltPanYards.Flocks(New);
        Boats(New);
        WorksYards(New, p);
        Rows(New);
        Joined(New);
        return laid.Select(y => y.Laid).ToList();
    }

    public static void FlamingoOf(KitRecipe r, int seed) => SaltPanYards.FlamingoOf(r, seed);

    public static void StallOf(KitRecipe r, string goods, int seed) => SaltMarket.StallOf(r, goods, seed);

    public static void BargeOf(KitRecipe r, float length, bool sail, int seed) => SaltQuay.BargeOf(r, length, sail, seed);
}
