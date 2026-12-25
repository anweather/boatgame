using UnityEngine;

// The kinds of site an island can hold (D28): a site is a place on an island worth going to, in three tiers. A minor site is a thing to find (a shrine on a hill, a spring, a carved rock); a major site is a place with a few rooms or a few people (a small village, a cave of two or three rooms, a ruined keep); a great site is a set piece an island is known for (a city of districts and a port, a tower of many floors, a cave network, a giant castle). Each kind says what ground it needs, how much room it takes, how many rooms or levels it has, which biomes and how strange a sea it belongs to, and what it gives a crew.
public enum SiteTier
{
    Minor,
    Major,
    Great,
}

public enum SiteNeed
{
    Anywhere,
    Summit,
    Slope,
    Flat,
    Shore,
    Landing,
    Cliff,
    Lake,
    Shallows,
    Inland,
}

public enum SiteKind
{
    Sacred,
    Settlement,
    Ruin,
    Underground,
    Stronghold,
    Wonder,
    Wreck,
    Work,
    Lookout,
}

public sealed class SiteType
{
    public string id, name, gives, roomWord = "rooms";
    public SiteTier tier;
    public SiteKind kind;
    public SiteNeed need;
    public float radius = 6f, strangeFrom, strangeTo = 1f;
    public Vector2Int rooms, levels = new Vector2Int(1, 1);
    public string[] parts = System.Array.Empty<string>();
    public string[] maybeParts = System.Array.Empty<string>();
    public string[] biomes = System.Array.Empty<string>();
    public SiteSize smallest = SiteSize.Tiny;
    public float weight = 1f;
    public bool lure = true, peopled;
    public SiteWork work;
    public Vector2Int mouths;

    public bool Suits(Biome biome, float strangeness, SiteSize size)
    {
        if (size < smallest || strangeness < strangeFrom - 0.15f || strangeness > strangeTo + 0.15f) return false;
        if (biomes.Length == 0) return true;
        foreach (var b in biomes)
            if (b == biome.id) return true;
        return false;
    }
}

public enum SiteWork
{
    None,
    City,
    Crag,
    Knoll,
    Platform,
    Farm,
    MarketTown,
    Gorge,
}

public enum SiteSize
{
    Tiny,
    Small,
    Medium,
    Large,
    Broad,
    Vast,
}

public static class SiteTypes
{
    static SiteType Minor(string id, string name, SiteKind kind, SiteNeed need, string gives, params string[] biomes) =>
        new SiteType { id = id, name = name, tier = SiteTier.Minor, kind = kind, need = need, gives = gives, biomes = biomes, radius = 6f, rooms = new Vector2Int(0, 1) };

    static SiteType Major(string id, string name, SiteKind kind, SiteNeed need, float radius, int roomsFrom, int roomsTo, string gives, params string[] biomes) =>
        new SiteType { id = id, name = name, tier = SiteTier.Major, kind = kind, need = need, radius = radius, rooms = new Vector2Int(roomsFrom, roomsTo), gives = gives, biomes = biomes, smallest = SiteSize.Small };

    static SiteType Great(string id, string name, SiteKind kind, SiteNeed need, float radius, int roomsFrom, int roomsTo, int levelsFrom, int levelsTo, string gives, string[] parts, string[] maybeParts, SiteSize smallest, params string[] biomes) =>
        new SiteType { id = id, name = name, tier = SiteTier.Great, kind = kind, need = need, radius = radius, rooms = new Vector2Int(roomsFrom, roomsTo), levels = new Vector2Int(levelsFrom, levelsTo), gives = gives, parts = parts, maybeParts = maybeParts, smallest = smallest, biomes = biomes };

    public const string Spring = "spring";

    public static readonly SiteType[] All =
    {
        Minor("shrine", "a shrine on a hill", SiteKind.Sacred, SiteNeed.Summit, "a view to chart from; an offering asked"),
        Minor("forestshrine", "a shrine in the trees", SiteKind.Sacred, SiteNeed.Inland, "a carved verse, sometimes"),
        Minor("cairn", "a lookout cairn", SiteKind.Lookout, SiteNeed.Summit, "bearings to the next islands"),
        Minor("stone", "a standing stone", SiteKind.Sacred, SiteNeed.Slope, "a line to the solstice sun"),
        Minor(Spring, "a fresh spring", SiteKind.Wonder, SiteNeed.Inland, "water for the crossing"),
        Minor("hermit", "a hermit's hut", SiteKind.Settlement, SiteNeed.Inland, "a story, an ask, a trade"),
        Minor("petroglyph", "a carved rock", SiteKind.Sacred, SiteNeed.Cliff, "a clue to a verse"),
        Minor("beachwreck", "a wreck on the beach", SiteKind.Wreck, SiteNeed.Shore, "salvage, a name to look up"),
        Minor("tidepool", "tide pools", SiteKind.Wonder, SiteNeed.Shore, "crabs, shells, a pearl at low water"),
        Minor("rookery", "a seabird rookery", SiteKind.Wonder, SiteNeed.Cliff, "eggs; a census ask"),
        Minor("camp", "an abandoned camp", SiteKind.Ruin, SiteNeed.Shore, "a journal page, a tool left behind"),
        Minor("beacon", "an old beacon post", SiteKind.Lookout, SiteNeed.Summit, "a light to keep lit"),
        Minor("mound", "a grave mound", SiteKind.Sacred, SiteNeed.Slope, "grave goods, and a reason to leave them"),
        Minor("bigtree", "a giant old tree", SiteKind.Wonder, SiteNeed.Inland, "seen from the sea; climb it to look out"),
        Minor("blowhole", "a blowhole", SiteKind.Wonder, SiteNeed.Shore, "heard from the sea in a swell"),
        Minor("hotspring", "a hot spring", SiteKind.Wonder, SiteNeed.Inland, "rest; spring salts", "cone", "ashgarden", "geode", "rust"),
        Minor("weir", "a stone fish weir", SiteKind.Work, SiteNeed.Shallows, "fish at the ebb"),
        Minor("seacave", "a sea cave", SiteKind.Underground, SiteNeed.Cliff, "shelter; something left inside"),
        Minor("midden", "a shell midden", SiteKind.Ruin, SiteNeed.Shore, "coins in the old heap"),
        Minor("boatshed", "a lone boat shed", SiteKind.Work, SiteNeed.Landing, "a boat part, a canoe to borrow"),
        Minor("well", "an old well", SiteKind.Ruin, SiteNeed.Flat, "water, and what fell in"),
        Minor("waterfall", "a waterfall pool", SiteKind.Wonder, SiteNeed.Slope, "fresh water; behind it, sometimes, a ledge"),
        Minor("statue", "a fallen statue", SiteKind.Ruin, SiteNeed.Slope, "whose face? another island's people"),
        Minor("bones", "a giant's rib arch", SiteKind.Wonder, SiteNeed.Shore, "whalebone", "whalefall", "giant"),
        Minor("fusedtree", "a lightning-glass tree", SiteKind.Wonder, SiteNeed.Inland, "a fulgurite branch", "glass"),
        Minor("glowpool", "a glowing pool", SiteKind.Wonder, SiteNeed.Lake, "a seamark at night", "glowmoss", "fungus"),
        Minor("saltcairn", "a salt-crust cairn", SiteKind.Lookout, SiteNeed.Flat, "salt; a marker on a flat land", "salt"),
        Minor("orchard", "an old orchard", SiteKind.Work, SiteNeed.Inland, "apples and cider", "downs", "pines", "moor", "bamboo", "palms"),
        Minor("sheepfold", "a stone sheepfold", SiteKind.Work, SiteNeed.Slope, "wool; a shepherd's news", "downs", "moor", "pines"),
        Minor("haystacks", "haystacks in a meadow", SiteKind.Work, SiteNeed.Flat, "a dry night out of the wind", "downs"),
        Minor("chalkfigure", "a giant figure cut in the chalk", SiteKind.Sacred, SiteNeed.Slope, "seen from the sea: a landmark to chart by", "downs"),
        Minor("needle", "a spinning compass stone", SiteKind.Wonder, SiteNeed.Summit, "the needle points here: a lodestone", "rust"),

        Major("gorge", "a gorge and its falls", SiteKind.Wonder, SiteNeed.Slope, 60f, 0, 1, "a trail to the rim, a rope bridge, the falls above and the river far below", "jungle", "bamboo", "palms", "pines", "glowmoss", "fungus", "moor"),
        Major("farmstead", "a farmstead and its fields", SiteKind.Settlement, SiteNeed.Flat, 30f, 3, 6, "food, wool and flax; hands for hire at harvest", "downs", "pines", "moor", "palms", "bamboo", "thorn"),
        Major("windmill", "a windmill on the hill", SiteKind.Work, SiteNeed.Summit, 10f, 2, 3, "flour; the miller sees every sail", "downs", "moor", "salt"),
        Major("village", "a small village", SiteKind.Settlement, SiteNeed.Landing, 40f, 5, 10, "people, a stall, asks, hirelings"),
        Major("cave", "a cave of a few rooms", SiteKind.Underground, SiteNeed.Cliff, 20f, 2, 3, "dark rooms, something kept there"),
        Major("keep", "a ruined keep", SiteKind.Stronghold, SiteNeed.Summit, 22f, 2, 4, "a view over the island; a strongroom"),
        Major("ruins", "temple ruins", SiteKind.Ruin, SiteNeed.Slope, 30f, 3, 6, "a verse on a fallen lintel"),
        Major("lighthouse", "a lighthouse", SiteKind.Lookout, SiteNeed.Cliff, 12f, 3, 5, "a light seen 20 km at night; its keeper"),
        Major("monastery", "a cliff monastery", SiteKind.Sacred, SiteNeed.Cliff, 28f, 4, 8, "charts and star lore, for a gift"),
        Major("mine", "an old mine", SiteKind.Underground, SiteNeed.Slope, 18f, 2, 4, "ore, lodestone, a collapsed tunnel"),
        Major("fort", "a harbour fort", SiteKind.Stronghold, SiteNeed.Landing, 26f, 3, 5, "a safe anchorage; who built it?"),
        Major("observatory", "a stargazer's tower", SiteKind.Lookout, SiteNeed.Summit, 10f, 3, 4, "star charts for night crossings"),
        Major("whaling", "an abandoned whaling station", SiteKind.Ruin, SiteNeed.Shore, 34f, 3, 6, "try-pots, a harpoon, ambergris", "whalefall", "ice", "moor"),
        Major("terraces", "terraced gardens", SiteKind.Work, SiteNeed.Slope, 40f, 0, 1, "food for the crossing; seeds for home"),
        Major("quarry", "a quarry", SiteKind.Work, SiteNeed.Cliff, 30f, 0, 1, "cut stone; a carved face half done"),
        Major("sunkentemple", "a drowned temple", SiteKind.Ruin, SiteNeed.Shallows, 24f, 2, 4, "dive for it: idols, a bell"),
        Major("pearlbeds", "pearl beds", SiteKind.Work, SiteNeed.Shallows, 40f, 0, 1, "pearls for the diving", "palms", "dryreef", "salt"),
        Major("craterisle", "an islet in a crater lake", SiteKind.Wonder, SiteNeed.Lake, 26f, 1, 2, "what the old ones hid there", "cone", "geode", "ashgarden"),
        Major("skeleton", "a whale skeleton cathedral", SiteKind.Wonder, SiteNeed.Shore, 36f, 2, 3, "ambergris; a place to shelter", "whalefall"),
        Major("forge", "a vent forge", SiteKind.Work, SiteNeed.Slope, 18f, 2, 3, "fittings forged in the island's own heat", "cone", "ashgarden", "rust"),
        Major("spore", "a spore-hall", SiteKind.Wonder, SiteNeed.Inland, 24f, 2, 3, "lantern caps; the stalker's den", "fungus"),
        Major("icehall", "an ice-carved hall", SiteKind.Underground, SiteNeed.Cliff, 20f, 2, 3, "frozen stores; a frozen crew", "ice"),

        Great("city", "a city with a port", SiteKind.Settlement, SiteNeed.Landing, CityPlans.Radius, 4, 12, 1, 2, "many asks, stalls, hirelings, a shipwright; the region's news",
            new[] { "port", "commercial quarter", "residential quarter", "industrial quarter" }, new[] { "old town", "temple quarter", "shipyards", "market square", "gardens", "citadel" }, SiteSize.Medium),
        Great("markettown", "a market town amid its fields", SiteKind.Settlement, SiteNeed.Flat, 110f, 6, 14, 1, 2, "the fair, stalls of every good, farmers to hire, the harvest festival",
            new[] { "market square", "inn", "mill", "fields" }, new[] { "fairground", "temple", "tannery", "brewery", "wool hall" }, SiteSize.Medium, "downs"),
        Great("tower", "a great tower", SiteKind.Stronghold, SiteNeed.Summit, 40f, 18, 40, 6, 14, "a climb of many floors; from the top, every island in sight",
            new[] { "gate", "stair", "top" }, new[] { "library", "bell room", "vault", "garden floor", "lamp room" }, SiteSize.Small),
        Great("castle", "a giant castle", SiteKind.Stronghold, SiteNeed.Summit, 110f, 15, 40, 2, 5, "halls, towers, a keep, a dungeon under it",
            new[] { "gatehouse", "bailey", "keep", "great hall" }, new[] { "chapel", "dungeon", "towers", "sea gate", "armoury" }, SiteSize.Medium),
        Great("cavenetwork", "a cave network", SiteKind.Underground, SiteNeed.Cliff, 120f, 10, 25, 2, 4, "chambers and passages, a way through to the sea, an underground lake",
            new[] { "sea mouth", "great chamber", "deep passage" }, new[] { "underground lake", "glow grotto", "bone pit", "crystal hall", "smugglers' store" }, SiteSize.Medium),
        Great("temple", "a temple complex", SiteKind.Sacred, SiteNeed.Flat, 120f, 10, 30, 1, 3, "the keepers of a song; a verse earned, not found",
            new[] { "processional way", "sanctuary", "courts" }, new[] { "oracle", "pools", "dormitories", "sky platform" }, SiteSize.Medium),
        Great("sunkencity", "a half-drowned city", SiteKind.Ruin, SiteNeed.Shallows, 160f, 12, 30, 1, 2, "streets under the lagoon, towers above it: dive and climb",
            new[] { "drowned streets", "dry towers", "harbour mouth" }, new[] { "flooded palace", "bell tower", "market under the water" }, SiteSize.Medium),
        Great("library", "the great library", SiteKind.Sacred, SiteNeed.Inland, 60f, 20, 40, 3, 6, "charts of the whole sea, for those who bring something new",
            new[] { "reading halls", "chart room", "stacks" }, new[] { "scriptorium", "map tower", "sealed wing" }, SiteSize.Small),
        Great("labyrinth", "a stone labyrinth", SiteKind.Ruin, SiteNeed.Flat, 90f, 25, 60, 1, 2, "find the middle by its signs, and back",
            new[] { "outer walls", "middle" }, new[] { "fallen sections", "underground half", "watch tower" }, SiteSize.Medium),
        Great("shipgraveyard", "a ship graveyard", SiteKind.Wreck, SiteNeed.Shallows, 150f, 10, 25, 1, 3, "a maze of hulks in the shallows, holds to search",
            new[] { "outer hulks", "the flagship" }, new[] { "beached galleys", "a hulk village", "a drowned cargo" }, SiteSize.Small),
        Great("stiltcity", "a stilt city over the channels", SiteKind.Settlement, SiteNeed.Shore, 160f, 4, 10, 1, 2, "boats for streets; a market on the water",
            new[] { "water market", "stilt houses", "canoe yards" }, new[] { "floating gardens", "tide temple" }, SiteSize.Medium, "mangrove"),
        Great("capcity", "a town in the mushroom caps", SiteKind.Settlement, SiteNeed.Inland, 120f, 4, 10, 2, 4, "rope bridges between the caps; glowing lanterns",
            new[] { "cap houses", "bridges", "spore market" }, new[] { "the low roots", "the queen cap" }, SiteSize.Medium, "fungus"),
        Great("glasscathedral", "a glass cathedral", SiteKind.Wonder, SiteNeed.Inland, 70f, 6, 14, 2, 4, "lightning-made halls that sing in the wind; the lens-makers",
            new[] { "nave", "lightning spire" }, new[] { "lens workshop", "singing gallery" }, SiteSize.Small, "glass"),
        Great("crystalcavern", "the crystal cavern", SiteKind.Underground, SiteNeed.Lake, 90f, 8, 20, 2, 4, "the geode's heart: violet halls under the crater lake",
            new[] { "rim gate", "violet hall" }, new[] { "singing crystals", "drowned geode" }, SiteSize.Small, "geode"),
        Great("calderatown", "a town in the crater", SiteKind.Settlement, SiteNeed.Lake, 140f, 4, 10, 1, 3, "forges, hot baths, and the fire-keepers who read the mountain",
            new[] { "rim road", "forge row", "crater harbour" }, new[] { "baths", "fire temple" }, SiteSize.Medium, "cone", "ashgarden"),
        Great("icefortress", "an ice fortress", SiteKind.Stronghold, SiteNeed.Summit, 90f, 12, 30, 2, 5, "the last outpost before the ice wall",
            new[] { "ice gate", "frozen halls" }, new[] { "seal pens", "watch spire" }, SiteSize.Small, "ice"),
        Great("giantsback", "a village on the giant's back", SiteKind.Settlement, SiteNeed.Flat, 100f, 4, 10, 1, 2, "the people who ride the giant, and know its moods",
            new[] { "back village", "blowhole well" }, new[] { "barnacle market" }, SiteSize.Small, "giant"),
        Great("rookerycity", "the cliff city of the birds", SiteKind.Settlement, SiteNeed.Cliff, 120f, 8, 20, 3, 8, "houses cut in the cliff among a million nests; guano traders",
            new[] { "cliff stairs", "nest galleries" }, new[] { "egg market", "rope lifts" }, SiteSize.Small, "birdmount", "organ"),
    };

    static SiteTypes()
    {
        Find("city").weight = 2.5f;
        Find("tower").weight = 0.7f;
        Find("library").weight = 0.6f;
        Find("shipgraveyard").weight = 0.8f;
        foreach (var id in new[] { "village", "giantsback" }) Find(id).roomWord = "houses";
        foreach (var id in new[] { "city", "calderatown" }) Find(id).roomWord = "streets";
        Find("stiltcity").roomWord = "walkways";
        Find("capcity").roomWord = "bridges";
        Find("rookerycity").roomWord = "galleries";
        Find("labyrinth").roomWord = "turns";
        Find("shipgraveyard").roomWord = "hulks";
        Find("city").work = SiteWork.City;
        Find("farmstead").work = SiteWork.Farm;
        Find("gorge").work = SiteWork.Gorge;
        Find("gorge").weight = 3f;
        Find("farmstead").weight = 2f;
        Find("markettown").work = SiteWork.MarketTown;
        Find("markettown").roomWord = "streets";
        Find("calderatown").work = SiteWork.Platform;
        foreach (var id in new[] { "castle", "icefortress" }) Find(id).work = SiteWork.Crag;
        Find("tower").work = SiteWork.Knoll;
        foreach (var id in new[] { "temple", "labyrinth", "library", "giantsback", "glasscathedral" }) Find(id).work = SiteWork.Platform;
        foreach (var id in new[] { "cavenetwork", "crystalcavern" }) Find(id).mouths = new Vector2Int(2, 4);
        foreach (var id in new[] { "cave", "mine", "icehall", "seacave" }) Find(id).mouths = new Vector2Int(1, 1);
        foreach (var id in new[] { "cairn", "stone", "tidepool", "camp", "beacon", "weir", "midden", "boatshed", "well", "saltcairn" }) Find(id).lure = false;
        foreach (var t in All) t.peopled = t.kind == SiteKind.Settlement;
        foreach (var id in new[] { "windmill", "lighthouse", "monastery", "observatory", "temple", "library", "sheepfold", "glasscathedral" }) Find(id).peopled = true;
    }

    public static SiteType Find(string id)
    {
        foreach (var t in All)
            if (t.id == id) return t;
        return null;
    }

    public static int Points(SiteTier tier) => tier == SiteTier.Great ? 12 : tier == SiteTier.Major ? 4 : 1;
}
