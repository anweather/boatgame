// The ship's parts that are each a town's own work (docs/design/studies/ship-from-the-towns.md), behind ShipPrice.fromTowns, off: nine parts, one to each kind of great city (CityKinds' ids) and to the grounds (Biomes' ids) whose small places make the same, so a farm on the downs weaves sails as the chalk city does; what hangs over the landing that makes it, and where it is seen on her. A part in hand stands for one of her pieces after the keel at the yard (Shipyard.BuyPart, ShipPrice.partCoins).
public sealed class TownPart
{
    public readonly string id, name, city, hangs, seen;
    public readonly string[] grounds;

    public TownPart(string id, string name, string city, string[] grounds, string hangs, string seen)
    {
        this.id = id;
        this.name = name;
        this.city = city;
        this.grounds = grounds;
        this.hangs = hangs;
        this.seen = seen;
    }
}

public sealed class PartBrought
{
    public readonly string part, ground;
    public readonly int place;
    public readonly double at;

    public PartBrought(string part, int place, string ground, double at)
    {
        this.part = part;
        this.place = place;
        this.ground = ground;
        this.at = at;
    }
}

public static class TownParts
{
    public const string Flag = "-town-parts";
    public const int StandingWanted = 1;

    public static readonly TownPart[] All =
    {
        new("sails", "her sails", "chalk", new[] { "downs", "moor" }, "a great sail drying on two poles", "wool-white sails, a seam of the weaver's own colour down each"),
        new("mast", "her masts", "stilt", new[] { "mangrove", "pines", "jungle", "bamboo" }, "one peeled trunk longer than any house there", "masts of that island's own wood: pale pine, dark hardwood, ringed bamboo, red mangrove"),
        new("rigging", "her rigging", "giant", new[] { "giant", "palms" }, "rope laid along the whole landing and back", "shrouds and stays of a thicker, darker cord, knotted as they knot it"),
        new("bell", "her anchor and bell", "hulks", new[] { "rust" }, "a ship's bell in a frame, rung for every boat that comes", "the anchor at her bow and the bell on the wheel deck's rail"),
        new("ballast", "her ballast", "grid", new[] { "salt", "thorn" }, "blocks of salt stacked at the water, each cut with a goose", "white blocks through the hold's grating, and salt packed between her ribs"),
        new("lantern", "her stern lanterns", "cone", new[] { "cone", "ashgarden", "glass", "geode" }, "a red lantern that burns by day", "red light from three lanterns over her stern"),
        new("figurehead", "her figurehead", "bone", new[] { "whalefall", "ice", "dryreef" }, "a goose's neck in white bone, half cut", "a white goose at her bow, not a painted one"),
        new("nest", "her crow's nest", "cliff", new[] { "birdmount", "organ" }, "a basket as big as a hut on a rope down the cliff", "a woven nest at the main mast's head, feathers in its rim"),
        new("lamps", "her lamps below", "caps", new[] { "fungus", "glowmoss" }, "a string of lamps that grow", "a soft green light out of her oar ports at night"),
    };

    public static TownPart Named(string id) => System.Array.Find(All, p => p.id == id);

    public static TownPart OfGround(string biome) => System.Array.Find(All, p => System.Array.IndexOf(p.grounds, biome) >= 0);

    public static TownPart OfCity(string kind) => System.Array.Find(All, p => p.city == kind);

    public static TownPart Of(string biome, string cityKind = null) => string.IsNullOrEmpty(cityKind) ? OfGround(biome) : OfCity(cityKind);
}
