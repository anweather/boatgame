using UnityEngine;

// The biomes an island can be (D26): a first set to judge on the island sheet, from the ordinary (palms, pine, moor) through the strange (mushroom wood, salt pans, whale bones) to the bizarre (glass dunes, a magnetic red rock, a sleeping giant). A new biome is a new entry here; each has warmth, wetness and strangeness that place it in the world, and a beach.
public static class Biomes
{
    public static readonly GroundLook DeepWater = new("deep water", C(0.05f, 0.16f, 0.30f));
    public static readonly GroundLook ShallowWater = new("shallow water", C(0.16f, 0.52f, 0.58f));
    public static readonly GroundLook CoralReef = new("reef", C(0.62f, 0.72f, 0.62f));
    public static readonly GroundLook FreshWater = new("fresh water", C(0.20f, 0.38f, 0.48f));
    public static readonly GroundLook RiverWater = new("river", C(0.24f, 0.46f, 0.50f));
    public static readonly GroundLook PackedEarth = new("packed earth", C(0.55f, 0.47f, 0.36f));
    public static readonly GroundLook Hedgerow = new("hedgerow", C(0.12f, 0.24f, 0.10f));
    public static readonly GroundLook[] Crops =
    {
        new("wheat", C(0.80f, 0.68f, 0.34f)), new("barley", C(0.70f, 0.66f, 0.40f)), new("green crop", C(0.36f, 0.54f, 0.20f)),
        new("ploughed earth", C(0.44f, 0.34f, 0.24f)), new("hay meadow", C(0.56f, 0.62f, 0.30f)), new("flax in flower", C(0.48f, 0.56f, 0.72f)),
    };

    static Color C(float r, float g, float b) => new Color(r, g, b, 1f);

    static GroundLook G(string name, float r, float g, float b) => new GroundLook(name, C(r, g, b));

    public static readonly Biome[] All =
    {
        new Biome
        {
            id = "palms", name = "Palm isle", warmth = 0.85f, wetness = 0.7f, strangeness = 0.05f, reefShare = 0.8f, cliffShare = 0.1f,
            forms = new[] { Landform.Dome, Landform.Ridge, Landform.Twins, Landform.Crescent },
            beach = G("white sand", 0.86f, 0.80f, 0.62f), low = G("palm grove", 0.20f, 0.42f, 0.14f), mid = G("tall grass", 0.33f, 0.48f, 0.18f),
            high = G("bare ridge", 0.46f, 0.43f, 0.30f), cliff = G("grey rock", 0.42f, 0.40f, 0.36f), lake = G("green pool", 0.18f, 0.40f, 0.34f),
            growth = new[] { "coconut palm", "flax", "beach vine" }, roams = new[] { "land crab", "fruit bat" }, fish = new[] { "parrotfish", "reef snapper" },
            goods = new[] { "coconut", "flax", "pearl" }, wrecks = new[] { "old canoe" }, signs = new[] { "a still cloud", "noddies at dusk" },
            oddity = "nothing odd: the islands you grew up with",
        },
        new Biome
        {
            id = "downs", rock = BiomeRock.Beds, name = "Green downs", warmth = 0.64f, wetness = 0.58f, strangeness = 0.03f, reefShare = 0.05f, cliffShare = 0.3f,
            peak = new Vector2(18f, 70f), radius = new Vector2(150f, 700f), forms = new[] { Landform.Rolling, Landform.Rolling, Landform.Rolling, Landform.Ridge },
            beach = G("pale sand", 0.84f, 0.80f, 0.66f), low = G("meadow", 0.40f, 0.58f, 0.22f), mid = G("sheep pasture", 0.48f, 0.62f, 0.27f),
            high = G("downland turf", 0.58f, 0.64f, 0.34f), cliff = G("white chalk", 0.92f, 0.92f, 0.86f), lake = G("mill pond", 0.22f, 0.40f, 0.42f),
            road = G("chalk track", 0.82f, 0.80f, 0.70f), fields = Crops,
            growth = new[] { "oak", "hawthorn hedge", "wildflowers", "flax" }, roams = new[] { "sheep", "hare", "skylark" }, fish = new[] { "mackerel", "bass" },
            goods = new[] { "wool", "grain", "cheese", "flax", "cider" }, wrecks = new[] { "grain barge" }, signs = new[] { "green hills on the horizon", "smoke from farm chimneys", "the smell of cut hay" },
            oddity = "nothing odd: rolling green hills, hedged fields and sheep, an easy place to land",
        },
        new Biome
        {
            id = "jungle", rock = BiomeRock.Old, name = "Cloud jungle", warmth = 0.85f, wetness = 0.95f, strangeness = 0.15f, reefShare = 0.4f, cliffShare = 0.45f,
            peak = new Vector2(90f, 260f), radius = new Vector2(220f, 620f), forms = new[] { Landform.Ridge, Landform.Dome, Landform.Mesa },
            beach = G("dark gold sand", 0.66f, 0.56f, 0.36f), low = G("rainforest", 0.10f, 0.32f, 0.10f), mid = G("cloud forest", 0.16f, 0.38f, 0.18f),
            high = G("mossy crags", 0.30f, 0.42f, 0.26f), cliff = G("wet black rock", 0.16f, 0.17f, 0.16f), lake = G("jade pool", 0.18f, 0.46f, 0.38f),
            growth = new[] { "tree fern", "strangler fig", "orchid", "giant liana" }, roams = new[] { "macaw", "tree frog", "tapir" }, hunts = new[] { "jaguar" }, fish = new[] { "river snapper", "grouper" },
            goods = new[] { "vanilla", "rubber sap", "orchid", "hardwood" }, wrecks = new[] { "river trader" }, signs = new[] { "a white thread of falls on a green mountain", "cloud clinging to the peaks all day", "brown river water far out" },
            oddity = "falls everywhere: the rivers cut gorges into the mountains, and the old trails cross them on rope bridges",
        },
        new Biome
        {
            id = "thorn", rock = BiomeRock.Beds, name = "Thorn scrub", warmth = 0.9f, wetness = 0.15f, strangeness = 0.1f, reefShare = 0.5f, cliffShare = 0.35f,
            peak = new Vector2(15f, 70f), forms = new[] { Landform.Mesa, Landform.Ridge, Landform.Dome },
            beach = G("gold sand", 0.88f, 0.72f, 0.46f), low = G("thorn scrub", 0.52f, 0.46f, 0.26f), mid = G("red earth", 0.62f, 0.38f, 0.22f),
            high = G("sun-baked rock", 0.70f, 0.56f, 0.40f), cliff = G("ochre cliff", 0.66f, 0.42f, 0.24f),
            growth = new[] { "thorn tree", "aloe", "saltbush" }, roams = new[] { "wild goat", "monitor lizard" }, fish = new[] { "jack", "needlefish" },
            goods = new[] { "salt", "goat hide", "aloe" }, wrecks = new[] { "trader's dhow" }, signs = new[] { "dust on the wind", "no cloud over it" },
            oddity = "water is the treasure here: one spring, and the goats know where",
        },
        new Biome
        {
            id = "mangrove", name = "Mangrove maze", warmth = 0.9f, wetness = 0.95f, strangeness = 0.2f, reefShare = 0.2f, cliffShare = 0f,
            peak = new Vector2(3f, 10f), radius = new Vector2(150f, 420f), forms = new[] { Landform.Shelf, Landform.Crescent },
            beach = G("grey mud sand", 0.56f, 0.52f, 0.42f), low = G("mangrove", 0.12f, 0.28f, 0.14f), mid = G("swamp", 0.22f, 0.30f, 0.16f),
            lake = G("brown channel", 0.30f, 0.30f, 0.20f),
            growth = new[] { "red mangrove", "nipa palm" }, roams = new[] { "mudskipper", "fiddler crab" }, hunts = new[] { "saltwater crocodile" }, fish = new[] { "mangrove jack", "barramundi" },
            goods = new[] { "mud crab", "tannin bark", "honey" }, wrecks = new[] { "smuggler's skiff" }, signs = new[] { "brown water far out", "mosquitoes at dusk" },
            oddity = "channels that open and close with the tide",
        },
        new Biome
        {
            id = "pines", stonyBeach = true, rock = BiomeRock.Old, name = "Pine fells", warmth = 0.35f, wetness = 0.7f, strangeness = 0.1f, reefShare = 0f, cliffShare = 0.45f,
            peak = new Vector2(60f, 200f), radius = new Vector2(160f, 520f), forms = new[] { Landform.Ridge, Landform.Dome, Landform.Twins },
            beach = G("shingle", 0.60f, 0.58f, 0.54f), low = G("pine wood", 0.10f, 0.24f, 0.14f), mid = G("fell grass", 0.34f, 0.42f, 0.26f),
            high = G("scree", 0.52f, 0.52f, 0.50f), cliff = G("granite", 0.46f, 0.44f, 0.44f), lake = G("tarn", 0.14f, 0.24f, 0.32f),
            growth = new[] { "pine", "birch", "bilberry" }, roams = new[] { "red deer", "eagle" }, hunts = new[] { "wolf" }, fish = new[] { "cod", "salmon" },
            goods = new[] { "timber", "resin", "deer hide" }, wrecks = new[] { "longship" }, signs = new[] { "a smell of pine offshore", "cloud on the tops" },
            oddity = "the colder north: wood for every boat you will build",
        },
        new Biome
        {
            id = "moor", rock = BiomeRock.Old, name = "Wind moor", warmth = 0.2f, wetness = 0.85f, strangeness = 0.15f, reefShare = 0f, cliffShare = 0.6f,
            peak = new Vector2(30f, 110f), forms = new[] { Landform.Mesa, Landform.Dome, Landform.Ridge },
            beach = G("dark sand", 0.42f, 0.40f, 0.36f), low = G("heather", 0.36f, 0.26f, 0.34f), mid = G("peat bog", 0.30f, 0.26f, 0.18f),
            high = G("moss stone", 0.40f, 0.46f, 0.36f), cliff = G("slate cliff", 0.30f, 0.32f, 0.34f), lake = G("black lochan", 0.10f, 0.14f, 0.16f),
            growth = new[] { "heather", "bog cotton" }, roams = new[] { "wild sheep", "puffin" }, fish = new[] { "herring", "pollock" },
            goods = new[] { "peat", "wool", "puffin egg" }, wrecks = new[] { "fishing smack" }, signs = new[] { "puffins carrying fish", "peat smoke smell" },
            oddity = "standing stones that line up with the solstice sun",
        },
        new Biome
        {
            id = "ice", stonyBeach = true, rock = BiomeRock.Old, name = "Ice-bound skerry", warmth = 0.02f, wetness = 0.3f, strangeness = 0.2f, reefShare = 0f, cliffShare = 0.5f,
            peak = new Vector2(10f, 90f), radius = new Vector2(60f, 220f), forms = new[] { Landform.Dome, Landform.Spires, Landform.Shelf },
            dark = G("bare black rock", 0.17f, 0.17f, 0.19f), darkTo = 4.5f, darkShare = 0.25f,
            beach = G("ice-grey shingle", 0.70f, 0.74f, 0.76f), low = G("snow", 0.90f, 0.92f, 0.95f), mid = G("blue ice", 0.66f, 0.80f, 0.90f),
            high = G("glacier", 0.80f, 0.88f, 0.94f), cliff = G("black rock", 0.20f, 0.20f, 0.22f), lake = G("frozen pool", 0.70f, 0.84f, 0.90f),
            growth = new[] { "lichen" }, roams = new[] { "seal", "walrus" }, hunts = new[] { "polar bear" }, fish = new[] { "char", "halibut" },
            goods = new[] { "seal oil", "walrus ivory", "eider down" }, wrecks = new[] { "frozen whaler" }, signs = new[] { "ice blink on the clouds", "growlers in the water" },
            oddity = "near the ice wall: the edge of the world",
        },
        new Biome
        {
            id = "cone", smokes = true, rock = BiomeRock.Fire, name = "Smoking cone", warmth = 0.6f, wetness = 0.4f, strangeness = 0.35f, reefShare = 0.3f, cliffShare = 0.4f,
            peak = new Vector2(120f, 320f), radius = new Vector2(180f, 500f), forms = new[] { Landform.Caldera, Landform.Dome },
            beach = G("black sand", 0.18f, 0.17f, 0.17f), low = G("fern slope", 0.18f, 0.34f, 0.16f), mid = G("ash", 0.42f, 0.40f, 0.38f),
            high = G("cinder", 0.30f, 0.22f, 0.20f), cliff = G("lava rock", 0.16f, 0.14f, 0.14f), lake = G("crater lake", 0.26f, 0.52f, 0.46f),
            growth = new[] { "tree fern", "fire lily" }, roams = new[] { "megapode bird" }, fish = new[] { "tuna" },
            goods = new[] { "obsidian", "sulphur", "pumice" }, wrecks = new[] { "burnt galley" }, signs = new[] { "a plume over the horizon", "pumice rafts" },
            oddity = "a far landmark: its plume is seen from three crossings away",
        },
        new Biome
        {
            id = "organ", stonyBeach = true, rock = BiomeRock.Fire, name = "Organ pipes", warmth = 0.45f, wetness = 0.55f, strangeness = 0.45f, reefShare = 0.1f, cliffShare = 0.85f,
            peak = new Vector2(40f, 140f), forms = new[] { Landform.Mesa, Landform.Spires },
            beach = G("basalt pebbles", 0.30f, 0.30f, 0.32f), low = G("sea pink turf", 0.44f, 0.56f, 0.34f), mid = G("column tops", 0.34f, 0.34f, 0.36f),
            high = G("bird-white rock", 0.84f, 0.84f, 0.80f), cliff = G("basalt columns", 0.22f, 0.22f, 0.24f),
            growth = new[] { "sea pink", "samphire" }, roams = new[] { "gannet", "razorbill" }, fish = new[] { "mackerel", "sand eel" },
            goods = new[] { "seabird egg", "samphire", "guano" }, wrecks = new[] { "merchant cog" }, signs = new[] { "a roar of birds", "white streaks on the cliffs" },
            oddity = "hexagon columns that boom like a drum when the swell hits them",
        },
        new Biome
        {
            id = "bamboo", rock = BiomeRock.Old, name = "Singing bamboo", warmth = 0.7f, wetness = 0.85f, strangeness = 0.4f, reefShare = 0.4f, cliffShare = 0.3f,
            forms = new[] { Landform.Ridge, Landform.Twins, Landform.Dome },
            beach = G("pale sand", 0.84f, 0.80f, 0.66f), low = G("bamboo", 0.46f, 0.60f, 0.20f), mid = G("giant bamboo", 0.36f, 0.52f, 0.16f),
            high = G("mossy rock", 0.30f, 0.40f, 0.28f), cliff = G("wet rock", 0.30f, 0.32f, 0.30f), lake = G("clear pool", 0.30f, 0.56f, 0.56f),
            growth = new[] { "giant bamboo", "ginger" }, roams = new[] { "macaque", "pheasant" }, hunts = new[] { "tiger" }, fish = new[] { "grouper" },
            goods = new[] { "bamboo pole", "ginger", "silk" }, wrecks = new[] { "junk" }, signs = new[] { "a whistling on the wind", "bamboo floating" },
            oddity = "the wind plays the bamboo: you hear the island before you see it",
        },
        new Biome
        {
            id = "fungus", name = "Mushroom wood", warmth = 0.55f, wetness = 0.95f, strangeness = 0.65f, reefShare = 0.2f, cliffShare = 0.2f,
            forms = new[] { Landform.Dome, Landform.Caldera, Landform.Twins },
            beach = G("lilac sand", 0.72f, 0.64f, 0.72f), low = G("cap forest", 0.62f, 0.30f, 0.26f), mid = G("spore moss", 0.52f, 0.46f, 0.30f),
            high = G("puffball hills", 0.86f, 0.80f, 0.70f), cliff = G("rotten rock", 0.36f, 0.30f, 0.30f), lake = G("milky pool", 0.70f, 0.72f, 0.66f),
            growth = new[] { "giant cap", "lantern gill", "puffball" }, roams = new[] { "giant snail", "glow beetle" }, hunts = new[] { "giant centipede" }, fish = new[] { "blind eel" },
            goods = new[] { "lantern cap", "dye", "spore flour" }, wrecks = new[] { "overgrown hulk" }, signs = new[] { "spores glowing on the water at night", "a sweet rot on the wind" },
            oddity = "trees are fungi, and at dusk the whole wood glows",
        },
        new Biome
        {
            id = "salt", name = "Salt pans", warmth = 0.8f, wetness = 0.1f, strangeness = 0.55f, reefShare = 0.3f, cliffShare = 0.05f,
            peak = new Vector2(3f, 18f), radius = new Vector2(140f, 380f), forms = new[] { Landform.Shelf, Landform.Caldera, Landform.Crescent },
            dark = G("salt scrub", 0.30f, 0.16f, 0.14f), darkTo = 2.4f, darkShare = 0.35f,
            beach = G("white salt sand", 0.94f, 0.92f, 0.88f), low = G("salt crust", 0.92f, 0.90f, 0.90f), mid = G("crystal ridges", 0.84f, 0.84f, 0.90f),
            high = G("gypsum dunes", 0.90f, 0.86f, 0.78f), lake = G("pink brine", 0.86f, 0.50f, 0.58f),
            growth = new[] { "glasswort" }, roams = new[] { "flamingo", "brine shrimp" }, fish = new[] { "mullet" },
            goods = new[] { "salt", "pink pigment", "brine shrimp" }, wrecks = new[] { "salt barge" }, signs = new[] { "pink light under the clouds", "salt crust on the spray" },
            oddity = "a pink lake in a white island; salt keeps fish from rotting",
        },
        new Biome
        {
            id = "whalefall", name = "Whalefall", warmth = 0.4f, wetness = 0.5f, strangeness = 0.6f, reefShare = 0.1f, cliffShare = 0.2f,
            peak = new Vector2(8f, 40f), forms = new[] { Landform.Crescent, Landform.Dome, Landform.Shelf },
            dark = G("black wrack", 0.17f, 0.16f, 0.10f), darkTo = 4f, darkShare = 0.25f,
            beach = G("bone sand", 0.88f, 0.86f, 0.78f), low = G("kelp wrack", 0.30f, 0.30f, 0.16f), mid = G("rib arches", 0.80f, 0.78f, 0.70f),
            high = G("skull hill", 0.92f, 0.90f, 0.84f), cliff = G("bone cliff", 0.78f, 0.76f, 0.68f),
            growth = new[] { "bull kelp", "sea kale" }, roams = new[] { "albatross", "elephant seal" }, fish = new[] { "hagfish", "squid" },
            goods = new[] { "whalebone", "ambergris", "baleen", "whale oil" }, wrecks = new[] { "whaling ship" }, signs = new[] { "whales heading the same way", "albatross circling" },
            oddity = "where the old whales come to die: their bones are the hills",
        },
        new Biome
        {
            id = "glass", name = "Glass dunes", warmth = 0.95f, wetness = 0.05f, strangeness = 0.85f, reefShare = 0.2f, cliffShare = 0.1f,
            peak = new Vector2(10f, 60f), forms = new[] { Landform.Dome, Landform.Spires, Landform.Crescent },
            beach = G("black glass sand", 0.14f, 0.16f, 0.18f), low = G("glass dunes", 0.56f, 0.70f, 0.66f), mid = G("fused sand", 0.66f, 0.62f, 0.52f),
            high = G("glass spires", 0.74f, 0.90f, 0.88f), cliff = G("obsidian", 0.10f, 0.10f, 0.12f),
            growth = new[] { "glass grass" }, roams = new[] { "sand skink" }, hunts = new[] { "sand viper" }, fish = new[] { "flying fish" },
            goods = new[] { "glass shard", "lens", "fulgurite" }, wrecks = new[] { "lightning-struck brig" }, signs = new[] { "flashes of sun off the land", "lightning standing over it" },
            oddity = "lightning fused the dunes: a good lens here makes a spyglass at home",
        },
        new Biome
        {
            id = "rust", rock = BiomeRock.Beds, name = "Lodestone red", warmth = 0.6f, wetness = 0.3f, strangeness = 0.8f, reefShare = 0.1f, cliffShare = 0.55f,
            peak = new Vector2(30f, 130f), forms = new[] { Landform.Mesa, Landform.Spires, Landform.Ridge },
            beach = G("red iron sand", 0.56f, 0.24f, 0.16f), low = G("rust scrub", 0.50f, 0.32f, 0.20f), mid = G("iron stone", 0.42f, 0.22f, 0.16f),
            high = G("lodestone tor", 0.24f, 0.18f, 0.18f), cliff = G("red cliff", 0.58f, 0.26f, 0.18f), lake = G("orange pool", 0.70f, 0.40f, 0.16f),
            growth = new[] { "iron grass" }, roams = new[] { "rust beetle" }, fish = new[] { "red bream" },
            goods = new[] { "iron sand", "lodestone", "red ochre" }, wrecks = new[] { "dragged wreck" }, signs = new[] { "the compass swings", "red stain in the sea" },
            oddity = "the island pulls a compass needle toward it: a charting hazard and a prize",
        },
        new Biome
        {
            id = "dryreef", rock = BiomeRock.Beds, name = "Risen reef", warmth = 0.8f, wetness = 0.4f, strangeness = 0.6f, reefShare = 0.9f, cliffShare = 0.5f,
            peak = new Vector2(10f, 45f), forms = new[] { Landform.Mesa, Landform.Crescent, Landform.Caldera },
            dark = G("weathered coral", 0.20f, 0.21f, 0.19f), darkTo = 5f, darkShare = 0.35f,
            beach = G("coral rubble", 0.90f, 0.86f, 0.80f), low = G("white coral heath", 0.84f, 0.82f, 0.76f), mid = G("fossil coral", 0.80f, 0.765f, 0.69f),
            high = G("coral tower", 0.92f, 0.90f, 0.86f), cliff = G("undercut coral", 0.70f, 0.66f, 0.60f), lake = G("blue hole", 0.06f, 0.20f, 0.44f),
            growth = new[] { "pandanus", "succulent" }, roams = new[] { "coconut crab" }, fish = new[] { "giant clam", "trevally" },
            goods = new[] { "coral lime", "giant clam", "pearl" }, wrecks = new[] { "pearling lugger" }, signs = new[] { "blowholes spouting", "white cliffs" },
            oddity = "an old reef lifted into the air, blowholes boom in its sides, and a blue hole goes down forever",
        },
        new Biome
        {
            id = "geode", rock = BiomeRock.Fire, name = "Geode isle", warmth = 0.5f, wetness = 0.35f, strangeness = 0.9f, reefShare = 0.2f, cliffShare = 0.6f,
            peak = new Vector2(40f, 120f), forms = new[] { Landform.Caldera },
            beach = G("lilac grit", 0.66f, 0.58f, 0.70f), low = G("grey shell rock", 0.52f, 0.50f, 0.52f), mid = G("cracked crust", 0.44f, 0.42f, 0.46f),
            high = G("crystal rim", 0.70f, 0.52f, 0.86f), cliff = G("crystal wall", 0.56f, 0.36f, 0.74f), lake = G("violet lake", 0.36f, 0.22f, 0.52f),
            growth = new[] { "crystal lichen" }, roams = new[] { "rock dove" }, fish = new[] { "ghost shrimp" },
            goods = new[] { "amethyst", "quartz", "geode" }, wrecks = new[] { "prospector's sloop" }, signs = new[] { "violet glints at sunrise" },
            oddity = "a stone egg cracked open, lined inside with crystal",
        },
        new Biome
        {
            id = "giant", name = "Sleeping giant", warmth = 0.5f, wetness = 0.6f, strangeness = 1f, reefShare = 0f, cliffShare = 0.1f,
            peak = new Vector2(12f, 40f), radius = new Vector2(120f, 300f), forms = new[] { Landform.Shelf, Landform.Dome },
            beach = G("barnacle shore", 0.60f, 0.58f, 0.52f), low = G("grey hide", 0.44f, 0.46f, 0.46f), mid = G("weed back", 0.32f, 0.40f, 0.26f),
            high = G("the brow", 0.50f, 0.50f, 0.48f), lake = G("blowhole pool", 0.26f, 0.40f, 0.46f),
            growth = new[] { "back weed", "barnacle forest" }, roams = new[] { "remora gulls" }, fish = new[] { "pilot fish" },
            goods = new[] { "barnacle pearl", "giant's scale" }, wrecks = new[] { "boats that tied up to it" }, signs = new[] { "the island is not where the chart says", "a slow spout at dawn" },
            oddity = "not an island: a creature asleep, and it moves a little each day (fixed by the seed)",
        },
        new Biome
        {
            id = "ashgarden", rock = BiomeRock.Fire, name = "Ash garden", warmth = 0.55f, wetness = 0.5f, strangeness = 0.5f, reefShare = 0.2f, cliffShare = 0.2f,
            forms = new[] { Landform.Caldera, Landform.Dome, Landform.Mesa },
            beach = G("grey ash sand", 0.50f, 0.48f, 0.46f), low = G("fire flowers", 0.78f, 0.36f, 0.24f), mid = G("ash plain", 0.56f, 0.54f, 0.52f),
            high = G("steaming vents", 0.70f, 0.68f, 0.62f), cliff = G("tuff", 0.58f, 0.50f, 0.40f), lake = G("hot spring", 0.40f, 0.64f, 0.66f),
            growth = new[] { "fire flower", "ash pine" }, roams = new[] { "fire moth" }, fish = new[] { "warm-water ray" },
            goods = new[] { "spring salts", "red dye", "ash pottery" }, wrecks = new[] { "fleeing raft" }, signs = new[] { "steam on the horizon", "warm water underfoot" },
            oddity = "flowers grow from the ash in every colour, and the springs are warm",
        },
        new Biome
        {
            id = "glowmoss", rock = BiomeRock.Old, name = "Lantern moss", warmth = 0.3f, wetness = 0.9f, strangeness = 0.7f, reefShare = 0f, cliffShare = 0.4f,
            forms = new[] { Landform.Ridge, Landform.Dome, Landform.Twins },
            beach = G("pale shell sand", 0.80f, 0.80f, 0.74f), low = G("glow moss", 0.20f, 0.50f, 0.42f), mid = G("moss forest", 0.14f, 0.36f, 0.30f),
            high = G("cloud stone", 0.56f, 0.60f, 0.60f), cliff = G("dripping rock", 0.26f, 0.32f, 0.32f), lake = G("glowing tarn", 0.16f, 0.56f, 0.50f),
            growth = new[] { "glow moss", "old yew" }, roams = new[] { "owl", "glow worm" }, fish = new[] { "lantern fish" },
            goods = new[] { "glow moss", "yew wood" }, wrecks = new[] { "lost pilgrim boat" }, signs = new[] { "a green glow under the clouds at night" },
            oddity = "it lights itself at night: a seamark for the dark crossing home",
        },
        new Biome
        {
            id = "birdmount", birdsWheel = true, rock = BiomeRock.Old, name = "Bird mountain", warmth = 0.65f, wetness = 0.25f, strangeness = 0.3f, reefShare = 0.3f, cliffShare = 0.7f,
            peak = new Vector2(50f, 160f), radius = new Vector2(70f, 200f), forms = new[] { Landform.Spires, Landform.Dome },
            beach = G("guano-white sand", 0.90f, 0.88f, 0.80f), low = G("nesting flats", 0.72f, 0.70f, 0.60f), mid = G("burrow slopes", 0.54f, 0.50f, 0.40f),
            high = G("white crags", 0.92f, 0.92f, 0.88f), cliff = G("streaked cliff", 0.70f, 0.68f, 0.62f),
            growth = new[] { "saltbush" }, roams = new[] { "booby", "frigatebird", "tern" }, fish = new[] { "anchovy", "skipjack" },
            goods = new[] { "guano", "feathers", "seabird egg" }, wrecks = new[] { "guano clipper" }, signs = new[] { "every bird at sea flies here at dusk", "the smell" },
            oddity = "a million birds; their guano makes the village's gardens grow",
        },
    };

    static Biomes()
    {
        foreach (var id in new[] { "palms", "downs", "pines", "moor" }) Find(id).share = 1.4f;
        foreach (var id in new[] { "giant", "geode", "glass", "rust" }) Find(id).share = 0.7f;
        Find("jungle").canopy = 25f;
        Find("pines").canopy = 18f;
        Find("bamboo").canopy = 14f;
        Find("fungus").canopy = 14f;
        Find("palms").canopy = 12f;
        Find("glowmoss").canopy = 10f;
        Find("mangrove").canopy = 8f;
    }

    public static Biome Find(string id)
    {
        foreach (var b in All)
            if (b.id == id) return b;
        return null;
    }
}
