// The catalog of city kinds (the user, 2026-12-03, "A city kind composes seven parts"; docs/design/studies/city-kind/, round 1): the nine kinds' records, the one place a city's id is written beside its own kit, and the joins from each part's id to where that part lives today: the plan's shape (CityLayout) and its numbers in the city theme, the kit (KitBuildings), the ground as the theme's terraces and levelling, the hinterland's shares (Hinterland.Kinds), the people's day (CityDays), the night's look (CityNights; one, warm-windows, every city's so far) and the voice (CityVoices); and a city's night as drawn (NightOf, C111: its night's look with its people's day's hours, which the game asks for).
using System.Globalization;

public static class CityKinds
{
    public const string WarmWindows = CityNights.WarmWindows, Level = "level", AsItLies = "as-it-lies", Uncut = "uncut", Afloat = "afloat", Terraces = "terraces-";

    public static readonly CityKind[] All =
    {
        new CityKind("chalk", "the chalk city", "downs", plan: nameof(CityLayout.StreetAndPlots), kit: "chalk", ground: Terraces + "10m", hinterland: "chalk", people: "chalk", night: WarmWindows, voice: "chalk", keepsake: "bells", cloth: "Checks 26392E 32493B E9E6D8 7F9A6B B4552F FFFFFF", lying: "HoledFlint"),
        new CityKind("cone", "the terraced cone", "cone", plan: nameof(CityLayout.ContourTerraces), kit: "cone", ground: Terraces + "4.5m", hinterland: "cone", people: "cone", night: WarmWindows, voice: "cone", keepsake: "fireglass", cloth: "Steps 2B2322 392E2C C2402A E2A33C 8C7A6E FFECD2", lying: "GlassTear"),
        new CityKind("grid", "the white grid", "salt", plan: nameof(CityLayout.DikesAndPans), kit: "salt", ground: Level, hinterland: "grid", people: "salt", night: WarmWindows, voice: "salt", keepsake: "saltlamp", cloth: "Grid 22306A 2D3D7E E79AAE F2EDEA 5C78C4 FFF0F2"),
        new CityKind("bone", "the bone city", "whalefall", plan: nameof(CityLayout.SpineAndRibs), kit: "bone", ground: Terraces + "3m", hinterland: "bone", people: "bone", night: WarmWindows, voice: "bone", keepsake: "ribs", cloth: "Ribs 2E2B28 3B3732 E8DFC8 9C8F78 6E3B2C FBF3DF", lying: "ScratchedTooth"),
        new CityKind("giant", "the city on the giant's back", "giant", plan: nameof(CityLayout.Girths), kit: "giant", ground: Uncut, hinterland: "giant", people: "giant", night: WarmWindows, voice: "giant", keepsake: "scale", cloth: "Scales 17363B 21464C 6FB3A8 C9D8C0 3F7F86 E6F4FF"),
        new CityKind("stilt", "the stilt city", "mangrove", plan: nameof(CityLayout.StiltRings), kit: "stilt", ground: AsItLies, hinterland: "stilt", people: "stilt", night: WarmWindows, voice: "stilt", keepsake: "floats", cloth: "Mirrored 5A1C1E 6B2628 F0B848 2C6A66 E9D9B0 FFF3CF"),
        new CityKind("caps", "the town in the caps", "fungus", plan: nameof(CityLayout.CapsAndBridges), kit: "cap", ground: AsItLies, hinterland: "caps", people: "cap", night: WarmWindows, voice: "cap", keepsake: "grownlamp", cloth: "Rings 33204A 432C60 9FE0B4 8D5AA8 D9A8C8 E4FFE9"),
        new CityKind("cliff", "the cliff city of the birds", "birdmount", plan: nameof(CityLayout.CliffGalleries), kit: "rookery", ground: Terraces + "6m", hinterland: "cliff", people: "rookery", night: WarmWindows, voice: "rookery", keepsake: "bird", cloth: "Chevrons 2A323C 374250 F1F1EC 9AA7B4 E0B23C FFFFFF", lying: "LongFeather"),
        new CityKind("hulks", "the city of lashed hulks", null, plan: nameof(CityLayout.Hulks), kit: "hulks", ground: Afloat, hinterland: "hulks", people: "hulks", night: WarmWindows, voice: "hulks", keepsake: "knot", cloth: "Lashings 2C2620 3A322A D69A35 B9A482 7D3A2A FFF0D6", lying: "PulleyBlock"),
    };

    public static CityKind Find(string id) => System.Array.Find(All, k => k.id == id);

    public static CityTheme Theme(CityKind kind) => System.Array.Find(CityThemes.All, t => t.id == kind.id);

    public static CityLayout? Plan(CityKind kind) => System.Enum.TryParse<CityLayout>(kind.plan, out var layout) ? layout : null;

    public static KitCity Kit(CityKind kind) => System.Array.Find(KitBuildings.All, c => c.id == kind.kit);

    public static string GroundOf(CityTheme theme) =>
        theme.afloat ? Afloat
        : theme.uncut ? Uncut
        : !theme.levels ? AsItLies
        : theme.Rules.terrace > 0f ? Terraces + theme.Rules.terrace.ToString("0.##", CultureInfo.InvariantCulture) + "m"
        : Level;

    public static HinterlandShares Hinterland(CityKind kind) => System.Array.Find(global::Hinterland.Kinds, s => s.kind == kind.hinterland);

    public static CityDay People(CityKind kind) => System.Array.Find(CityDays.All, d => d.id == kind.people);

    public static NightLook Night(CityKind kind) => CityNights.OwnNights ? CityNights.OwnOf(kind.id) : CityNights.Of(kind.night);

    public static CityNight NightOf(CityKind kind) => NightOf(kind, kind != null ? Night(kind) : null);

    public static CityNight NightOf(CityKind kind, NightLook look)
    {
        var day = kind != null ? People(kind) : null;
        return day == null || look == null ? CityNights.Unlit : new CityNight(look, day.lit.from, day.lit.to, day.lightsOut.from, day.lightsOut.to);
    }

    public static CityVoice Voice(CityKind kind) => System.Array.Find(CityVoices.All, v => v.id == kind.voice);

    public static YardOffer Yard(CityKind kind)
    {
        var theme = Theme(kind);
        return theme.buildsShips ? YardOffers.Builds(kind.id) : theme.breaksShips ? YardOffers.Breaks(kind.id) : YardOffers.Mends(kind.id);
    }
}
