using System.Collections.Generic;
using UnityEngine;

// Dry sand that runs in the wind (#1731, -running-sand, one of the new parts everybody has), the half the core holds: what stands on an island low enough and wide enough to keep the wind off its sand (its rocks, its driftwood, the cay's logs, the village's huts), found once off the main thread as the round places SandShelter lays its map from; off, it is not one of the raising steps at all. Handing the numbers and the map to the land's shader is RunningSandStep.cs.
public sealed partial class RunningSandStep : RaisingStep
{
    public const string Flag = "-running-sand";
    public const float HighestFoot = 7f, LogSpacing = 0.5f;

    public static bool On { get; } = CommandLine.Has(Flag);

    public sealed partial class Made
    {
        public List<SandShelter.Stands> stands;
    }

    public override bool Taken => On;
    public override int MakeOrder => 90;
    public override int RaiseOrder => 46;

    public override void Make(RaisedIsland island) => island.Of<Made>().stands = StandsOn(island);

    public static List<SandShelter.Stands> StandsOn(RaisedIsland island)
    {
        var plan = island.plan;
        var stands = new List<SandShelter.Stands>();
        if (island.Of<RocksStep.Made>().rocks?.rocks is { } rocks)
            foreach (var r in rocks)
                if (r.at.y < HighestFoot) stands.Add(new(plan.centre + new Vector2(r.at.x, r.at.z), 0.45f * Mathf.Min(Mathf.Max(r.size.x, r.size.z), 24f), r.size.y * 0.8f));
        if (island.Of<PlantsStep.Made>().beach is { } beach)
            foreach (var p in beach)
                if (p.kind == BeachPlants.Kind.Driftwood) Log(stands, plan.centre + p.Local, p.Way, p.size.z, p.size.x);
        if (plan.cay != null)
            foreach (var spot in CayPlan.LogsLie) stands.Add(new(plan.centre + plan.cay.Local(spot.At), 0.9f, 0.4f));
        if (plan.villageRound > 0f)
            foreach (var hut in HutPlan.All(island.worldSeed, new Vector3(plan.village.x, plan.villageLevel, plan.village.y), Mathf.Atan2(plan.villageWay.x, plan.villageWay.y) * Mathf.Rad2Deg))
                stands.Add(new(new Vector2(hut.middle.x, hut.middle.z), hut.r, hut.wall));
        return stands;
    }

    static void Log(List<SandShelter.Stands> stands, Vector2 from, Vector2 way, float length, float thick)
    {
        int count = Mathf.Max(2, Mathf.CeilToInt(length / LogSpacing));
        for (int k = 0; k < count; k++) stands.Add(new(from + way * (length * (k + 0.5f) / count), 0.5f * length / count + 0.1f, thick * 1.6f));
    }
}
