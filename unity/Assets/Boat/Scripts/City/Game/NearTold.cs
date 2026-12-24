// What the talk is told of the second village (#1724), as plain rows: its places by which its people give the way, each in the village's own frame (u across, v to the sea), who of the twelve is how old and does what (by their numbers, NearVillageFolk), and why somebody is at a place of their day (NearDays), which picks the words they have for it.
public struct NearPlaceTold
{
    public TalkSpotKind kind;
    public TalkZone zone;
    public string building, name;
    public float u, v;

    public NearPlaceTold(TalkSpotKind kind, TalkZone zone, string building, string name, float u, float v)
    {
        this.kind = kind;
        this.zone = zone;
        this.building = building;
        this.name = name;
        this.u = u;
        this.v = v;
    }
}

public struct NearTradeTold
{
    public AgeBand age;
    public Job job;
    public string trade;

    public NearTradeTold(AgeBand age, Job job, string trade)
    {
        this.age = age;
        this.job = job;
        this.trade = trade;
    }
}

public static class NearTold
{
    public const float YardsRestTo = 13.95f;

    public static readonly NearPlaceTold[] Places =
    {
        new NearPlaceTold(TalkSpotKind.Great, TalkZone.Civic, "fire", "the fire", 0f, 0f),
        new NearPlaceTold(TalkSpotKind.Quay, TalkZone.Waterfront, "landing", "the landing", 0f, 38f),
        new NearPlaceTold(TalkSpotKind.Market, TalkZone.Market, "stall", "the stall", 5.5f, 12.5f),
        new NearPlaceTold(TalkSpotKind.Well, TalkZone.Civic, "well", "the well", 9.4f, 1.2f),
        new NearPlaceTold(TalkSpotKind.Inn, TalkZone.Dwelling, "hammock house", "the hammock house", 11.6f, 21.6f),
        new NearPlaceTold(TalkSpotKind.Works, TalkZone.Craft, "salt pans", "the salt pans", -36.45f, -7f),
        new NearPlaceTold(TalkSpotKind.Works, TalkZone.Craft, "dip", "the dip", -36.45f, 20.2f),
        new NearPlaceTold(TalkSpotKind.Works, TalkZone.Craft, "rope walk", "the rope walk", -8f, -29.6f),
        new NearPlaceTold(TalkSpotKind.Works, TalkZone.Craft, "wheel", "the rope wheel", 20.6f, -30.4f),
        new NearPlaceTold(TalkSpotKind.Works, TalkZone.Garden, "flax racks", "the flax racks", 23.6f, -6.5f),
        new NearPlaceTold(TalkSpotKind.Field, TalkZone.Garden, "far flax", "the far flax", 41.6f, -17f),
        new NearPlaceTold(TalkSpotKind.Works, TalkZone.Waterfront, "reef", "the reef", 0f, 142.4f),
        new NearPlaceTold(TalkSpotKind.Sacred, TalkZone.None, "tern", "the tern", 1.6f, -128f),
    };

    public static readonly NearTradeTold[] Trades =
    {
        new NearTradeTold(AgeBand.Grown, Job.Gatherer, "salt raker"),
        new NearTradeTold(AgeBand.Grown, Job.Gatherer, "dip lifter"),
        new NearTradeTold(AgeBand.Child, Job.Child, "child"),
        new NearTradeTold(AgeBand.Child, Job.Child, "child"),
        new NearTradeTold(AgeBand.Grown, Job.Grower, "flax grower"),
        new NearTradeTold(AgeBand.Grown, Job.Grower, "flax comber"),
        new NearTradeTold(AgeBand.Child, Job.Child, "child"),
        new NearTradeTold(AgeBand.Grown, Job.Weaver, "rope-maker"),
        new NearTradeTold(AgeBand.Old, Job.Elder, "wheel turner"),
        new NearTradeTold(AgeBand.Grown, Job.Fisher, "reef gleaner"),
        new NearTradeTold(AgeBand.Grown, Job.Fisher, "reef gleaner"),
        new NearTradeTold(AgeBand.Grown, Job.Cook, "stall-keeper"),
    };

    static bool AYard(string place) => place == "salters' yard" || place == "flax yard" || place == "rope yard" || place == "gleaners' yard";

    public static (Doing doing, string why) Why(string place, float until)
    {
        if (place == "fire") return (Doing.Great, "great");
        if (place == "well") return (Doing.Well, "well");
        if (place == "green" || place == "landing beach") return (Doing.Play, "play");
        if (AYard(place) && until <= YardsRestTo) return (Doing.Rest, "rest");
        return (Doing.Work, "work:" + place);
    }
}
