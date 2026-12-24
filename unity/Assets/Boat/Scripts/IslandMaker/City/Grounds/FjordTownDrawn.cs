using System;

// The fjord town as a place in the one list (PlaceList): its plan laid over the fjord village's, its ground cleared round it, and its own kinds of building.
public static class FjordTownDrawn
{
    static readonly Lazy<FjordTownPlan> plan = new(() => FjordTown.Make(TestGroundVillages.Fjord));

    public static FjordTownPlan Plan => plan.Value;

    public static readonly PlaceKit Kit = new(FjordTownKit.Kinds, FjordTownKit.Make, FjordTownKit.Said, FjordTownKit.Features) { firstShown = b => b.mirrored ? 9 : 0 };

    public static readonly MadePlace[] Places =
    {
        new(FjordTown.Key, () => FjordTownSettled.Settlement(Plan), () => VillageGround.Make(new ClearedGround(new FjordTestGround(), FjordTown.GroundSize, () => TestGroundVillages.Plan(FjordTown.Key)), () => TestGroundVillages.Plan(FjordTown.Key), FjordTown.Key), Kit) { people = () => Plan.People, doorLamps = 0.18f },
    };
}
