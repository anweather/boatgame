using UnityEngine;

// How the cliff city of the birds is tied to its hill (707; HillLooks): the looks its walls, stairs, roofs and yards are made of, those its houses wear already; fewer looks for the houses themselves, so that no tile is drawn more often than before; and what lies in a yard and by the quay, the cliff town's own pieces (RookeryLandingWorks) in the city's looks.
public static class RookeryHill
{
    const float Coarse = 0.6f;
    const string Boat = "an egg boat";

    public static readonly HillLooks Looks = new()
    {
        cheek = CityLooks.LimedCream, walls = new[] { CityLooks.LimedCream, CityLooks.LimedGrey, CityLooks.LimedWhite }, cap = CityLooks.BasaltBlocks, worn = CityLooks.LedgeRock, tread = CityLooks.BasaltBlocks,
        pole = RookeryParts.Scrub, board = RookeryParts.Scrub, cloth = RookeryParts.White, rope = RookeryParts.Scrub,
        thing = Thing, longWalled = type => type is "fishmonger" or "feather seller" or "egg seller", openBefore = type => type is "egg seller",
    };

    public static KitRecipe Dressed(KitRecipe r, int street, int house)
    {
        var made = SevenCitiesDress.Cliff.Of(r, street, house);
        if (!HillLooks.On) return made;
        HillHouses.Dress(made, Looks, house);
        return Fewer(made);
    }

    static KitRecipe Fewer(KitRecipe r) => r.Restyled(look => look switch
    {
        CityLooks.AgedOak or CityLooks.HempCord => RookeryParts.Scrub,
        CityLooks.TussockNew => CityLooks.TussockOld,
        CityLooks.BlackCourse => CityLooks.BasaltBlocks,
        _ => look,
    });

    static string OfItsOwn(string look) => look switch
    {
        CityLooks.Tarred or CityLooks.OldPlank or CityLooks.WornPlank or CityLooks.Rope or CityLooks.Net => RookeryParts.Scrub,
        CityLooks.SailLook or CityLooks.Linen or CityLooks.Cloth or CityLooks.Cob or RookeryParts.Feather or RookeryParts.Yolk or RookeryParts.Egg => RookeryParts.White,
        CityLooks.Soot or CityLooks.Slate or RookeryParts.Black or RookeryParts.Deep or RookeryParts.Bare => CityLooks.BasaltBlocks,
        RookeryParts.Streak => CityLooks.LimedCream,
        RookeryParts.Straw or RookeryParts.Turf => CityLooks.TussockOld,
        _ => look,
    };

    static (KitRecipe, Vector3) Thing(HillThing kind, int seed)
    {
        var r = new KitRecipe(RookeryLandingKit.Id, kind is HillThing.Boat or HillThing.BoatOver ? Boat : RookeryLandingWorks.YardThing, BuildingRole.Street, false, 1f, 1f, seed) { coarse = Coarse };
        var g = new Grown(r) { thrifty = true };
        var stops = Vector3.zero;
        switch (kind)
        {
            case HillThing.Hut: RookeryLandingWorks.Cleit(r, g, seed); stops = new Vector3(1.3f, 1.4f, 1.1f); break;
            case HillThing.Rack: RookeryLandingWorks.Birds(r, g, seed); stops = new Vector3(2f, 1.8f, 0.4f); break;
            case HillThing.Frame: RookeryLandingWorks.Feathers(r, g, seed); stops = new Vector3(1.8f, 1.7f, 0.4f); break;
            case HillThing.Sacks: RookeryLandingWorks.Sacks(r, g, seed); stops = new Vector3(1.4f, 0.6f, 1f); break;
            case HillThing.Cistern: RookeryLandingWorks.Cistern(r, g, seed); stops = new Vector3(1.2f, 0.75f, 1.1f); break;
            case HillThing.Nets: RookeryLandingWorks.NetFrame(r, g, seed); stops = new Vector3(3.3f, 1.7f, 0.4f); break;
            case HillThing.Boulders: RookeryLandingWorks.Boulders(r, g, seed); stops = new Vector3(0.8f, 0.45f, 0.8f); break;
            case HillThing.Coils: RookeryLandingWorks.Coils(r, g, seed); stops = new Vector3(0.6f, 0.2f, 0.6f); break;
            default: RookeryLandingWorks.Boat(seed, kind == HillThing.BoatOver, r); stops = new Vector3(1.6f, 0.85f, 5f); break;
        }
        r = r.Restyled(OfItsOwn);
        foreach (var skin in r.grown) skin.uvs.Clear();
        return (r, stops);
    }
}
