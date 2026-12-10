// The warm islands' plant kinds (F60, docs/design/studies/island-flora/): the eight the home island draws today, then the study's first 27 new ones in its order (tasks B5 to B22), with the words a picture or a player reads them by.
public enum FloraKind
{
    CoconutPalm,
    BeachVine,
    SeaGrassTuft,
    Bush,
    FloweringBush,
    Screwpine,
    Fern,
    Thicket,
    Naupaka,
    MorningGlory,
    TreeHeliotrope,
    TropicalAlmond,
    BeachMahogany,
    Breadfruit,
    Ti,
    Croton,
    RedHibiscus,
    Frangipani,
    Banana,
    BeachHibiscus,
    Kukui,
    Ginger,
    Heliconia,
    BirdsNestFern,
    PiliGrass,
    Aalii,
    Uluhe,
    DwarfOhia,
    Ohelo,
    Amau,
    Lichen,
    Ironwood,
    SeaPurslane,
    SeaGrassMeadow,
    RedMangrove,
}

public static class FloraKinds
{
    public const int TodayCount = 8, NewCount = 27;

    public static readonly FloraKind[] All = (FloraKind[])System.Enum.GetValues(typeof(FloraKind));

    public static bool DrawnToday(FloraKind k) => (int)k < TodayCount;

    public static string Words(FloraKind k) => k switch
    {
        FloraKind.CoconutPalm => "coconut palm",
        FloraKind.BeachVine => "beach vine",
        FloraKind.SeaGrassTuft => "sea grass tuft",
        FloraKind.Bush => "bush",
        FloraKind.FloweringBush => "flowering bush",
        FloraKind.Screwpine => "screwpine",
        FloraKind.Fern => "fern",
        FloraKind.Thicket => "thicket",
        FloraKind.Naupaka => "beach naupaka",
        FloraKind.MorningGlory => "beach morning glory",
        FloraKind.TreeHeliotrope => "tree heliotrope",
        FloraKind.TropicalAlmond => "tropical almond",
        FloraKind.BeachMahogany => "beach mahogany",
        FloraKind.Breadfruit => "breadfruit",
        FloraKind.Ti => "ti",
        FloraKind.Croton => "croton",
        FloraKind.RedHibiscus => "red hibiscus",
        FloraKind.Frangipani => "frangipani",
        FloraKind.Banana => "banana",
        FloraKind.BeachHibiscus => "beach hibiscus (hau)",
        FloraKind.Kukui => "kukui",
        FloraKind.Ginger => "ginger",
        FloraKind.Heliconia => "heliconia",
        FloraKind.BirdsNestFern => "birds-nest fern",
        FloraKind.PiliGrass => "pili grass",
        FloraKind.Aalii => "aalii",
        FloraKind.Uluhe => "uluhe fern",
        FloraKind.DwarfOhia => "dwarf ohia",
        FloraKind.Ohelo => "ohelo",
        FloraKind.Amau => "amau fern",
        FloraKind.Lichen => "lichen on rock",
        FloraKind.Ironwood => "ironwood",
        FloraKind.SeaPurslane => "sea purslane",
        FloraKind.SeaGrassMeadow => "sea grass meadow",
        FloraKind.RedMangrove => "red mangrove",
        _ => k.ToString(),
    };
}
