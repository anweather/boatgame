// What ties a city to the hill it stands on (707, -city-on-its-hill, off): the walls either side of its great stair, the walls that hold its terraces, the yards between its houses, what stands on its roofs and on its long walls, and the trodden ground by its quay. A kit that names its HillLooks (KitCity.hill, the bird cliffs' alone) is tied; without the switch nothing of this is asked. The looks are few, and those the city's houses are drawn in already, so that no tile of the city is drawn more often for it.
public sealed class HillLooks
{
    public const string Flag = "-city-on-its-hill";

    public string cheek, cap, worn, tread, pole, board, cloth, rope;
    public string[] walls;

    public static bool On => CommandLine.Has(Flag);

    public static HillLooks Of(CityPlan plan) => On && plan?.theme != null && plan.rock ? CityThemes.KitOf(plan.theme)?.hill : null;

    public static HillLooks Of(string city) => On && city != null ? KitBuildings.City(city)?.hill : null;

    public static readonly HillLooks Cliff = new()
    {
        cheek = CityLooks.LimedCream, walls = new[] { CityLooks.LimedCream, CityLooks.LimedGrey, CityLooks.LimedWhite }, cap = CityLooks.BasaltBlocks, worn = CityLooks.LedgeRock, tread = CityLooks.BasaltBlocks,
        pole = RookeryParts.Scrub, board = RookeryParts.Scrub, cloth = RookeryParts.White, rope = RookeryParts.Scrub,
    };

    public KitRecipe Fewer(KitRecipe r) => r?.Restyled(look => look switch
    {
        CityLooks.AgedOak or CityLooks.HempCord => pole,
        CityLooks.TussockNew => CityLooks.TussockOld,
        CityLooks.BlackCourse => cap,
        _ => look,
    });

    public string OfItsOwn(string look) => look switch
    {
        CityLooks.Tarred or CityLooks.OldPlank or CityLooks.WornPlank => board,
        CityLooks.SailLook or CityLooks.Linen or CityLooks.Cloth or CityLooks.Cob or RookeryParts.Feather or RookeryParts.Yolk or RookeryParts.Egg => cloth,
        CityLooks.Rope or CityLooks.Net => pole,
        CityLooks.Soot or CityLooks.Slate or RookeryParts.Black or RookeryParts.Deep or RookeryParts.Bare => cap,
        RookeryParts.White or RookeryParts.Streak => cheek,
        RookeryParts.Straw or RookeryParts.Turf => CityLooks.TussockOld,
        _ => look,
    };
}
