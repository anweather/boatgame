using UnityEngine;

// The kinds of sight an island can show (D36): a sight is a thing worth seeing, about four to a biome and stranger on the strange islands. Each says where on the island it stands, how big it is in the eye, how far off it is seen at all, what gives it away from further (its tell), when it shows (fixed by the clock, the tide and the weather, never a roll: D2), and which places it is best seen from.
public enum SightPlace
{
    Summit,
    Ridge,
    Slope,
    Hollow,
    Inland,
    Lake,
    River,
    Shore,
    Offshore,
    Cliff,
    Sky,
    GorgeFalls,
    GorgeWall,
}

public enum VantageKind
{
    Summit,
    Ridge,
    Ledge,
    Headland,
    Tree,
    Tower,
    Bridge,
    Deck,
}

public enum TellKind
{
    None,
    Sound,
    Plume,
    Birds,
    Steam,
    Glow,
    Glint,
    Mark,
}

public enum SightShows
{
    Always,
    Dawn,
    Noon,
    Dusk,
    Night,
    LowWater,
    HighWater,
    SetHour,
    Wind,
    Storm,
}

public enum ApproachKind
{
    Trail,
    Track,
    Wild,
}

public sealed class SightType
{
    public string id, name;
    public SightPlace place;
    public float size, seenKm, bearing = -1f, strangeFrom, strangeTo = 1f;
    public TellKind tell;
    public SightShows shows;
    public VantageKind[] from;
    public string[] biomes = System.Array.Empty<string>();
    public bool teaser, flat;

    public float TellReach => tell switch
    {
        TellKind.Sound => 320f,
        TellKind.Plume => 3000f,
        TellKind.Birds => 600f,
        TellKind.Steam => 400f,
        TellKind.Glow => 1500f,
        TellKind.Glint => 1200f,
        TellKind.Mark => 800f,
        _ => 0f,
    };

    public bool Suits(Biome biome, float strangeness)
    {
        if (strangeness < strangeFrom || strangeness > strangeTo) return false;
        if (biomes.Length == 0) return true;
        foreach (var b in biomes)
            if (b == biome.id) return true;
        return false;
    }
}

public static class SightTypes
{
    const VantageKind Su = VantageKind.Summit, Ri = VantageKind.Ridge, Le = VantageKind.Ledge, He = VantageKind.Headland, Tr = VantageKind.Tree, To = VantageKind.Tower, De = VantageKind.Deck;

    static SightType S(string id, string name, SightPlace place, float size, VantageKind[] from, TellKind tell, SightShows shows, params string[] biomes) =>
        new SightType { id = id, name = name, place = place, size = size, from = from, tell = tell, shows = shows, biomes = biomes };

    static VantageKind[] V(params VantageKind[] k) => k;

    public const string Spring = "spring";

    public static readonly SightType[] All =
    {
        S("falls", "the falls from the rope bridge", SightPlace.GorgeFalls, 40f, V(VantageKind.Bridge), TellKind.Sound, SightShows.Always),
        S("gorgecave", "a cave mouth in the gorge wall, with no way down", SightPlace.GorgeWall, 6f, V(VantageKind.Bridge), TellKind.None, SightShows.Always),
        S("cliffcave", "a cave mouth high in a cliff", SightPlace.Cliff, 6f, V(Ri, Le, He, Su), TellKind.None, SightShows.Always),

        S("seaarch", "a sea arch with the surf through it", SightPlace.Offshore, 18f, V(He, De), TellKind.Sound, SightShows.Always, "palms", "organ", "dryreef", "moor"),
        S("lagoonrings", "the lagoon's rings of colour", SightPlace.Offshore, 200f, V(Su, Ri), TellKind.None, SightShows.Noon, "palms", "dryreef"),
        S("clearwreck", "a wreck whole under clear water", SightPlace.Offshore, 12f, V(He, Le), TellKind.Mark, SightShows.LowWater, "palms", "dryreef", "salt"),
        S("greenflash", "the green flash as the sun goes", SightPlace.Sky, 0f, V(He, Su), TellKind.None, SightShows.Dusk, "palms", "thorn", "glass"),

        S("chalkfigure", "a giant figure cut in the chalk", SightPlace.Slope, 40f, V(De, Ri), TellKind.Mark, SightShows.Always, "downs"),
        S("chalkcliff", "a white chalk cliff at the end of a sunken lane", SightPlace.Cliff, 30f, V(He, Le), TellKind.None, SightShows.Always, "downs"),
        S("ringfort", "a ring fort's banks among the fields", SightPlace.Ridge, 60f, V(Su, Ri), TellKind.None, SightShows.Always, "downs", "moor"),
        S("lonetree", "a lone tree on the skyline", SightPlace.Ridge, 15f, V(De, Su), TellKind.Mark, SightShows.Always, "downs", "thorn", "moor"),

        S("fallsstair", "a stair of falls, pool after pool", SightPlace.River, 15f, V(Le, Tr), TellKind.Sound, SightShows.Always, "jungle", "bamboo", "pines", "glowmoss"),
        S("figtemple", "a temple swallowed by a fig tree", SightPlace.Inland, 14f, V(Tr, Ri), TellKind.Birds, SightShows.Always, "jungle", "bamboo"),
        S("cloudsea", "the forest under a sea of cloud, and other peaks standing out", SightPlace.Sky, 0f, V(Su), TellKind.None, SightShows.Dawn, "jungle", "pines", "glowmoss"),
        S("sinkhole", "a sinkhole with light falling into it", SightPlace.Hollow, 25f, V(Le, Tr), TellKind.Birds, SightShows.Noon, "jungle", "dryreef", "thorn"),

        S(Spring, "the one spring, a green dot in the red", SightPlace.Hollow, 8f, V(Su, Ri), TellKind.Birds, SightShows.Always, "thorn", "salt"),
        S("dryfalls", "a dry falls, its pool gone to sand", SightPlace.Slope, 20f, V(Le, Ri), TellKind.None, SightShows.Always, "thorn", "glass"),
        S("pillars", "wind-carved pillars and their long shadows", SightPlace.Slope, 12f, V(Su, Ri), TellKind.None, SightShows.Dusk, "thorn", "rust", "salt"),
        S("stonewindow", "a stone window that frames the sea", SightPlace.Ridge, 8f, V(Le, Ri), TellKind.None, SightShows.Always, "thorn", "dryreef", "organ"),

        S("hiddenlagoon", "a hidden lagoon at the end of a channel", SightPlace.Lake, 60f, V(Tr, Le), TellKind.Birds, SightShows.HighWater, "mangrove"),
        S("mazemap", "the whole maze laid out like a chart", SightPlace.Inland, 150f, V(Tr), TellKind.None, SightShows.Always, "mangrove"),
        S("herontree", "a tree white with herons", SightPlace.Inland, 20f, V(Tr, De), TellKind.Birds, SightShows.Always, "mangrove", "palms"),
        S("fireflies", "trees that blink together", SightPlace.Inland, 20f, V(Tr, De), TellKind.Glow, SightShows.Night, "mangrove", "jungle"),

        S("tarnmirror", "a tarn that mirrors the peak", SightPlace.Lake, 40f, V(Su, Le), TellKind.None, SightShows.Dawn, "pines", "moor"),
        S("knifeedge", "a knife-edge ridge, a drop on both sides", SightPlace.Ridge, 30f, V(Su), TellKind.None, SightShows.Always, "pines", "organ", "ice"),
        S("firetower", "a fire lookout tower over the forest", SightPlace.Summit, 12f, V(De, Ri), TellKind.Mark, SightShows.Always, "pines"),
        S("fjord", "a fjord, the sea far below its rim", SightPlace.Cliff, 60f, V(He, Su), TellKind.None, SightShows.Always, "pines", "ice"),

        S("stoneavenue", "a stone avenue lined up with the midsummer sunset", SightPlace.Sky, 0f, V(Ri, Su), TellKind.None, SightShows.SetHour, "moor", "downs"),
        S("rockingstone", "a rocking stone on a tor", SightPlace.Summit, 6f, V(Ri, Le), TellKind.None, SightShows.Always, "moor", "pines"),
        S("bogcauseway", "a sunken causeway through the bog", SightPlace.Hollow, 40f, V(Ri, Su), TellKind.None, SightShows.LowWater, "moor", "mangrove"),
        S("puffinstack", "a sea stack crowded with puffins", SightPlace.Offshore, 25f, V(He, De), TellKind.Birds, SightShows.Always, "moor", "birdmount", "organ", "pines"),

        S("icewall", "the ice wall at the world's edge", SightPlace.Sky, 0f, V(Su), TellKind.None, SightShows.Always, "ice"),
        S("icecave", "a blue ice cave", SightPlace.Cliff, 10f, V(De, Le), TellKind.None, SightShows.Always, "ice"),
        S("calving", "a glacier front that calves on its hour", SightPlace.Cliff, 30f, V(De, He), TellKind.Sound, SightShows.SetHour, "ice"),
        S("aurora", "the aurora over the north", SightPlace.Sky, 0f, V(Su, He), TellKind.None, SightShows.Night, "ice", "moor"),

        S("craterrim", "the crater from its rim, steam and a glowing floor", SightPlace.Summit, 80f, V(Su), TellKind.Steam, SightShows.Night, "cone"),
        S("craterlake", "a crater lake of milky turquoise", SightPlace.Lake, 60f, V(Su, Ri), TellKind.None, SightShows.Always, "cone", "ashgarden", "geode"),
        S("lavatube", "a lava tube with skylights in its fallen roof", SightPlace.Slope, 10f, V(Le, Ri), TellKind.Steam, SightShows.Always, "cone"),
        S("plume", "the plume over the cone", SightPlace.Summit, 300f, V(De), TellKind.Plume, SightShows.Always, "cone"),

        S("columnstair", "hexagon columns stepping down into the sea", SightPlace.Shore, 20f, V(He, De), TellKind.Sound, SightShows.Always, "organ"),
        S("boomcave", "a sea cave of columns that booms in the swell", SightPlace.Cliff, 15f, V(De, He), TellKind.Sound, SightShows.Always, "organ", "dryreef"),
        S("columnfalls", "a falls over a column cliff", SightPlace.Slope, 25f, V(Le, Ri), TellKind.Sound, SightShows.Always, "organ"),

        S("bambootunnel", "a cliff over the sea at the end of a bamboo tunnel", SightPlace.Cliff, 20f, V(He, Le), TellKind.None, SightShows.Always, "bamboo"),
        S("chordgrove", "a grove that sounds a chord in the right wind", SightPlace.Inland, 20f, V(Le, Ri), TellKind.Sound, SightShows.Wind, "bamboo"),
        S("moonpond", "a moon-viewing pond", SightPlace.Hollow, 20f, V(Le, Ri), TellKind.None, SightShows.Night, "bamboo"),

        S("capring", "a ring of giant caps", SightPlace.Hollow, 40f, V(Tr, Ri), TellKind.None, SightShows.Always, "fungus"),
        S("sporedawn", "spore clouds lit gold at dawn", SightPlace.Hollow, 60f, V(Ri, Su), TellKind.None, SightShows.Dawn, "fungus"),
        S("capbridge", "a fallen cap that bridges a ravine", SightPlace.Slope, 25f, V(Le, Ri), TellKind.None, SightShows.Always, "fungus"),
        S("hollowstem", "a hollow stem you climb up inside", SightPlace.Inland, 30f, V(Ri, De), TellKind.Glow, SightShows.Dusk, "fungus"),

        S("pinklake", "the pink lake in the white", SightPlace.Hollow, 100f, V(Ri, Su), TellKind.None, SightShows.Always, "salt"),
        S("mirrorflat", "a mirror flat, the sky below you", SightPlace.Inland, 200f, V(Ri, Su), TellKind.None, SightShows.HighWater, "salt", "glass"),
        S("saltpillars", "salt pillars like white figures", SightPlace.Inland, 10f, V(Ri, Le), TellKind.Glint, SightShows.Dusk, "salt"),

        S("ribavenue", "an avenue of rib arches", SightPlace.Shore, 20f, V(Ri, De), TellKind.Mark, SightShows.Always, "whalefall"),
        S("skulleye", "a skull with a cave inside, its eye a window", SightPlace.Slope, 15f, V(Le, Ri), TellKind.None, SightShows.Always, "whalefall"),
        S("spinewalk", "the spine ridge to the head", SightPlace.Ridge, 30f, V(Su), TellKind.None, SightShows.Always, "whalefall", "giant"),
        S("whaleblow", "a blowhole that sounds like a whale", SightPlace.Shore, 10f, V(He, De), TellKind.Sound, SightShows.Always, "whalefall", "dryreef"),

        S("lensdune", "a dune that focuses the noon sun to a point", SightPlace.Inland, 20f, V(Ri, Le), TellKind.Glint, SightShows.Noon, "glass"),
        S("mirrorvalley", "a valley of glass with the sky in it", SightPlace.Hollow, 80f, V(Ri, Su), TellKind.Glint, SightShows.Always, "glass"),
        S("greendunes", "the dunes glowing green at sunset", SightPlace.Inland, 100f, V(Su, Ri), TellKind.None, SightShows.Dusk, "glass"),
        S("singingdune", "a dune that sings when you slide down it", SightPlace.Slope, 30f, V(Ri, Le), TellKind.Sound, SightShows.Always, "glass", "thorn"),

        S("floatingstone", "a boulder held in the air by the lodestone", SightPlace.Slope, 10f, V(Le, Ri), TellKind.None, SightShows.Always, "rust"),
        S("lightningspires", "iron spires that draw the lightning", SightPlace.Ridge, 25f, V(De, Ri), TellKind.Glow, SightShows.Storm, "rust"),
        S("redcanyon", "a red canyon with a rust-red stream", SightPlace.Hollow, 40f, V(Ri, Su), TellKind.None, SightShows.Always, "rust"),
        S("needlering", "a ring of needle stones pointing at the heart", SightPlace.Ridge, 20f, V(Su, Ri), TellKind.None, SightShows.Always, "rust"),

        S("bluehole", "the blue hole, a dark circle in white water", SightPlace.Offshore, 60f, V(He, Su), TellKind.None, SightShows.Always, "dryreef", "palms"),
        S("blowholerow", "a row of blowholes firing one after another", SightPlace.Shore, 15f, V(He, De), TellKind.Sound, SightShows.Always, "dryreef"),
        S("clamamph", "a fossil clam shell big as an amphitheatre", SightPlace.Hollow, 30f, V(Ri, Le), TellKind.None, SightShows.Always, "dryreef"),

        S("geodeinside", "inside the geode, crystal all round", SightPlace.Hollow, 60f, V(Le, Ri), TellKind.None, SightShows.Noon, "geode"),
        S("crackcanyon", "the crack, a canyon to walk through", SightPlace.Slope, 40f, V(Ri, Su), TellKind.None, SightShows.Always, "geode"),
        S("crystalspires", "crystal spires on the rim", SightPlace.Ridge, 20f, V(De, Su), TellKind.Glint, SightShows.Always, "geode", "salt"),

        S("giantseye", "the giant's eye, which opens on its hour", SightPlace.Slope, 20f, V(Ri, Le), TellKind.None, SightShows.SetHour, "giant"),
        S("breathvents", "vents that steam in time with its breath", SightPlace.Inland, 10f, V(Le, Ri), TellKind.Steam, SightShows.Always, "giant"),
        S("giantshand", "its hand on the sea floor under clear water", SightPlace.Offshore, 40f, V(He, Ri), TellKind.None, SightShows.Always, "giant"),

        S("terracepools", "warm terraced pools stepping down", SightPlace.Slope, 20f, V(Le, Ri), TellKind.Steam, SightShows.Always, "ashgarden", "cone"),
        S("flowerbands", "the flower slopes in bands of colour", SightPlace.Slope, 120f, V(Ri, Su), TellKind.None, SightShows.Always, "ashgarden"),
        S("clockgeyser", "a geyser that goes up on a clock", SightPlace.Hollow, 30f, V(Ri, Le), TellKind.Steam, SightShows.SetHour, "ashgarden", "cone"),
        S("steamvalley", "a valley full of steam at dawn", SightPlace.Hollow, 80f, V(Ri, Su), TellKind.Steam, SightShows.Dawn, "ashgarden"),

        S("glowriver", "a river that glows at night", SightPlace.River, 60f, V(Ri, Su), TellKind.Glow, SightShows.Night, "glowmoss"),
        S("glowcave", "a cave whose ceiling is a sky of glow-worms", SightPlace.Cliff, 10f, V(Le, Ri), TellKind.Glow, SightShows.Night, "glowmoss", "jungle"),
        S("summitring", "the glowing ring on the summit", SightPlace.Summit, 30f, V(De), TellKind.Glow, SightShows.Night, "glowmoss"),

        S("eveningreturn", "the sky dark with birds coming home", SightPlace.Sky, 0f, V(Su, De), TellKind.Birds, SightShows.Dusk, "birdmount"),
        S("nestcliff", "a cliff of nests in tiers", SightPlace.Cliff, 40f, V(Le, De), TellKind.Birds, SightShows.Always, "birdmount", "organ"),
        S("spirestack", "a spire of rock in the sea", SightPlace.Offshore, 30f, V(He, De), TellKind.Birds, SightShows.Always, "birdmount", "moor", "pines"),
        S("whitesummit", "the white summit", SightPlace.Summit, 40f, V(De), TellKind.Mark, SightShows.Always, "birdmount", "salt"),

        S("throughhole", "a hole through the island, the waves far below", SightPlace.Inland, 15f, V(Le, Ri), TellKind.Sound, SightShows.Always),
        S("stairnowhere", "a stair up to nothing", SightPlace.Ridge, 10f, V(Ri, Le), TellKind.Mark, SightShows.Always),
        S("stonehand", "a stone hand out of the hill", SightPlace.Slope, 15f, V(De, Ri), TellKind.Mark, SightShows.Always),
        S("ghostisle", "an island upside down in a lake that is not there", SightPlace.Inland, 40f, V(Ri, Su), TellKind.None, SightShows.Dusk),
        S("seastack", "a sea stack off the point", SightPlace.Offshore, 20f, V(He, De), TellKind.Birds, SightShows.Always),
        S("strandedberg", "an iceberg aground off the shore", SightPlace.Offshore, 25f, V(He, De, Su), TellKind.Sound, SightShows.Always, "ice"),
        S("upfalls", "a falls that runs upward", SightPlace.Slope, 20f, V(Le, Ri), TellKind.Sound, SightShows.Always, "glowmoss", "giant", "fungus", "geode"),
    };

    static SightTypes()
    {
        foreach (var id in new[] { "falls", "gorgecave", "cliffcave" }) Find(id).teaser = true;
        Find("falls").teaser = false;
        foreach (var id in new[] { "lagoonrings", "clearwreck", "bluehole", "giantshand", "hiddenlagoon", "mazemap", "tarnmirror", "bogcauseway", "craterlake", "pinklake", "mirrorflat", "mirrorvalley", "capring", "glowriver", "flowerbands", "redcanyon", "ringfort", "spring", "sinkhole", "clamamph", "geodeinside", "moonpond", "steamvalley", "sporedawn" }) Find(id).flat = true;
        foreach (var id in new[] { "throughhole", "stairnowhere", "stonehand", "ghostisle", "upfalls" }) Find(id).strangeFrom = 0.7f;
        Find("seastack").strangeTo = 0.5f;
        Find("greenflash").bearing = 270f;
        Find("stoneavenue").bearing = 305f;
        Find("icewall").bearing = 0f;
        Find("aurora").bearing = 0f;
        Find("plume").seenKm = 40f;
        Find("summitring").seenKm = 8f;
        Find("whitesummit").seenKm = 6f;
        Find("lonetree").seenKm = 5f;
        Find("chalkfigure").seenKm = 6f;
        Find("firetower").seenKm = 5f;
        Find("lightningspires").seenKm = 4f;
        Find("crystalspires").seenKm = 3f;
        Find("craterrim").seenKm = 3f;
        Find("hollowstem").seenKm = 3f;
    }

    public static SightType Find(string id)
    {
        foreach (var t in All)
            if (t.id == id) return t;
        return null;
    }
}
