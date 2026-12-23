// The things a crew's eyes can rest on, as the count names them, and how strongly each draws an eye by the third guess (Pull): people and creatures most, then fire, boats, homes and land on the horizon, then what a hand holds, then plants, and plain sand, sea and sky least.
public enum Thing
{
    FairSky, GreySky, LowSunSky, NightSky, Fog,
    Sea, Shallows, Reef,
    RaftDeck, RaftSail, RaftOar, ShipDeck, ShipSails, OwnBoat,
    Friend, Held, Chart,
    Sand, Grass, Path, Rock, Field, Stream,
    Palm, Tree, Bush, BeachPlant,
    HomeHut, HomeThing, HomeFire, Villager,
    CountryHome, CountryPeople, TownHouse, TownStreet, TownPeople,
    Wreckage, FarIsland, Creature,
}

public static class Things
{
    public static readonly int Count = System.Enum.GetValues(typeof(Thing)).Length;

    public static bool Sky(Thing t) => t <= Thing.Fog;

    public static float Pull(Thing t) => t switch
    {
        Thing.Villager or Thing.TownPeople or Thing.CountryPeople or Thing.Friend or Thing.Creature => 8f,
        Thing.HomeFire => 6f,
        Thing.FarIsland or Thing.OwnBoat or Thing.Wreckage => 5f,
        Thing.HomeHut or Thing.TownHouse or Thing.CountryHome or Thing.HomeThing or Thing.LowSunSky => 3f,
        Thing.Held or Thing.Chart or Thing.RaftOar or Thing.RaftSail or Thing.ShipSails => 2f,
        Thing.Palm or Thing.Tree or Thing.Rock or Thing.Reef or Thing.Stream or Thing.TownStreet => 1f,
        Thing.Fog => 0.4f,
        Thing.FairSky or Thing.GreySky or Thing.NightSky or Thing.Sea => 0.5f,
        _ => 0.6f,
    };
}
