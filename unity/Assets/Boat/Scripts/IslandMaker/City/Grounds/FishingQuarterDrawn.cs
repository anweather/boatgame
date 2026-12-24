using System.Collections.Generic;
using UnityEngine;

// The valley's fishing quarter (FishingQuarter's plan) as the test grounds draw it (C145, C162): its plan laid on the valley's ground once, its pads cut, its houses and plinths built, its road, its front gardens' paths and its hill ways worn into the ground, a way as wide and as bare as the doors it carries make it; key valley-quarter.
public static class FishingQuarterDrawn
{
    public static WorkedGround Make()
    {
        var ground = new RiverValleyGround();
        return new(FishingQuarter.Key, ground, g => TestGroundVillages.Quarter.pads, Worn, (g, h) => QuarterPieces.Built(TestGroundVillages.Quarter, h), g => QuarterPieces.Trees(TestGroundVillages.Quarter, g.Height), g => FishingQuarter.Footings(TestGroundVillages.Quarter), h => Plinths(TestGroundVillages.Quarter, h), g => FishingQuarter.Floors(TestGroundVillages.Quarter), () => VillageGround.Ways(FishingQuarter.Key), () => FishingQuarter.Climbs(TestGroundVillages.Quarter));
    }

    static TestGroundScatter Plinths(QuarterPlan plan, System.Func<float, float, float> height)
    {
        var s = new TestGroundScatter();
        CottageDress.Plinths(s, plan.houses, height);
        return s;
    }

    static readonly System.Lazy<QuarterWear> worn = new(() => new QuarterWear(TestGroundVillages.Quarter), System.Threading.LazyThreadSafetyMode.PublicationOnly);

    public static float Worn(float x, float z) => TestGroundVillages.QuarterIfLaid == null ? 0f : worn.Value.At(x, z);
}
