using UnityEngine;

// What an island must be to take the whole village (S05, D8): each rule by its name, with its number, its weight when one must give way and the words it is told in.
public enum NewHomeRule
{
    NoHermitSeesIt,
    NoVillageSeesIt,
    NoBigHunter,
    AVoyageAway,
    ClearOfTheLanes,
    RoomToGrow,
    LandEnough,
    WarmEnough,
    NotStrange,
    AnchorageForTheShip,
    RoomForTheVillage,
}

public static class NewHomeRules
{
    public const float NearestKm = 20f, FarthestKm = 60f, LaneClearKm = 10f, StrangenessUnder = 0.4f, WarmFrom = 0.5f;
    public const float VillageRound = 55f, SteepestGround = 0.3f, LowestGround = 2.5f, HighestGround = 30f, GentleShare = 0.7f;
    public const float FireFrom = 60f, FireTo = 220f, GrowApart = 2f * VillageRound, GrowWithin = 3f * VillageRound, SteepestWalk = 0.6f, LongestRow = ShipAccess.LongestRow;
    public const float SeenOver = 2000000f;
    public const float SmallestLand = SiteRules.SmallLand;
    public const BodySize BiggestHunter = BodySize.Small;

    static readonly string[] sourWater = { "salt", "rust", "mangrove", "ashgarden", "cone" };

    public static bool FreshLakes(Biome biome) => System.Array.IndexOf(sourWater, biome.id) < 0;

    public static bool FreshSite(SiteType type) => type.id is "spring" or "waterfall";

    public static int Weight(NewHomeRule rule) => 1 << (int)rule;

    public static string Words(NewHomeRule rule) => rule switch
    {
        NewHomeRule.LandEnough => "a small island, under 8 ha",
        NewHomeRule.RoomToGrow => "no room for as much again",
        NewHomeRule.AVoyageAway => "not 20 to 60 km from home",
        NewHomeRule.ClearOfTheLanes => "within 10 km of a sea lane",
        NewHomeRule.WarmEnough => "too cold for what the village grows",
        NewHomeRule.NoBigHunter => "a hunter bigger than a fox",
        NewHomeRule.NotStrange => "a strange biome",
        NewHomeRule.NoHermitSeesIt => "in sight of a hermit's hut",
        NewHomeRule.NoVillageSeesIt => "in sight of a farm, a village or a city",
        NewHomeRule.AnchorageForTheShip => "no anchorage within a row",
        _ => "no room for the village",
    };
}
