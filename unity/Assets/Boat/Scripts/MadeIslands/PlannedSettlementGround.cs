using UnityEngine;

// The ground a settlement's maker is handed (D56, C162), filled from the home island's plan (IslandPlan, in the world's frame): its heights, the sea at level 0 as its water, its look by height, its seed and its square, and its village's place, way, round and level and its dock as the site's marks.
public sealed class PlannedSettlementGround : ISettlementGround
{
    readonly IslandPlan plan;

    public PlannedSettlementGround(IslandPlan plan, SiteMarks marks = null)
    {
        this.plan = plan;
        Marks = marks ?? new SiteMarks().Point("village", plan.village).Point("village way", plan.villageWay).Number("village round", plan.villageRound).Number("village level", plan.villageLevel).Point("dock", plan.dockFrom);
        Bounds = new SettlementBounds(plan.centre - new Vector2(plan.half, plan.half), plan.centre + new Vector2(plan.half, plan.half));
    }

    public int Seed => plan.seed;
    public SettlementBounds Bounds { get; }
    public float Water => 0f;
    public Vector2 Weather => WorldSites.WeatherFrom(plan.seed);
    public SiteMarks Marks { get; }

    public float Height(float x, float z) => plan.Height(new Vector2(x, z));

    public float WaterAt(float x, float z) => Height(x, z) < Water ? Water : float.NegativeInfinity;

    public bool Wet(float x, float z) => WaterAt(x, z) >= Height(x, z) - TestSettlementGround.WetWithin;

    public TestLook Look(float x, float z) => SettlementLooks.ByHeight(Height(x, z), Water);
}
