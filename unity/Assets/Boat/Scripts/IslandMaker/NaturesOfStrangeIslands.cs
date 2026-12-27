using UnityEngine;
using static NatureWords;

// The life of the strange islands' biomes (D37): the caps, the salt, the bones, the glass, the rust, the geodes, the giant and the glowing moss.
internal static class NaturesOfStrangeIslands
{
    public static Nature Fungus() =>
        Life("fungus",
            new[]
            {
                P("giant cap", Ca, Gv, 15f, 40f, "LM", "cap flesh, light as cork", "shelf fungus", "glow moss"),
                P("puffball", Un, Cl, 1f, 4f, "LM", "spore dust", "giant cap"),
                P("shelf fungus", Un, Sc, 0.3f, 2f, "M", "tinder", "giant cap"),
                P("glow moss", Gr, Cp, 0.02f, 0.1f, "LMH", "glow moss", "giant cap"),
                P("slime mould", Gr, Sc, 0f, 0.05f, "L", "", "puffball"),
            },
            new[]
            {
                S("lilac sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.72f, 0.64f, 0.72f),
                S("soft tuff", StoneKind.Slabs, StoneShape.Porous, StonePlace.Cliff, 0.62f, 0.56f, 0.5f, false, "crumbles in the hand, full of spore tunnels"),
                S("spore-dusted boulders", StoneKind.Boulders, StoneShape.Rounded, StonePlace.Everywhere, 0.55f, 0.48f, 0.5f),
            },
            new[]
            {
                A("spore moth", Bi, Ti, Nt, "clouds of them rise from the caps at dusk"),
                A("cap bat", Bi, Sm, Nt, "roosts under the giant caps"),
                A("giant snail", Py, Sm, Al, "leaves silver tracks up the stems"),
                A("spore beetle", Py, Ti, Dy, "rolls spore balls"),
                A("truffle boar", Py, Me, Dk, "roots under the caps", "", "boar hide"),
                A("giant centipede", Pr, Me, Nt, "hunts the leaf litter", "a clicking of many legs in the dark", "", "giant snail", "spore beetle"),
                Myth(A("walking cap", My, La, Nt, "a mushroom that walks; herds the snails", "rings of caps that were not there yesterday"), 0.65f),
            })
            .Tone("giant cap", 0.8f, 0.7f, 0.58f)
            .Tone("shelf fungus", 0.63f, 0.45f, 0.27f)
            .Tone("puffball", 0.85f, 0.79f, 0.67f)
            .Tone("glow moss", 0.56f, 0.86f, 0.61f)
            .Good("dye", 0.47f, 0.25f, 0.53f)
            .Good("lantern cap", 0.93f, 0.71f, 0.37f)
            .Made("giant cap skin", 0.43999982f, 0.275f, 0.20499985f)
            .Made("young cap skin", 0.37999982f, 0.23f, 0.16999993f)
            .Made("old cap skin", 0.49000022f, 0.325f, 0.24999985f);

    public static Nature Salt() =>
        Life("salt",
            new[]
            {
                P("date palm", Ca, Lo, 10f, 20f, "W", "dates", "saltbush"),
                P("saltbush", Un, Cl, 0.5f, 1.5f, "LM", "", "glasswort"),
                P("glasswort", Gr, Cp, 0.1f, 0.3f, "LB", "glasswort for glassmaking", "saltbush"),
            },
            new[]
            {
                S("white salt sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.94f, 0.92f, 0.88f),
                S("salt crust", StoneKind.Crust, StoneShape.Flaky, StonePlace.Low, 0.92f, 0.9f, 0.9f, true, "crunches like thin ice; edges cut"),
                S("salt pillars", StoneKind.Columns, StoneShape.Crystalline, StonePlace.Low, 0.95f, 0.94f, 0.94f),
                S("gypsum crystals", StoneKind.Crystals, StoneShape.Crystalline, StonePlace.High, 0.88f, 0.88f, 0.92f, false, "clear blades you can see through"),
            },
            new[]
            {
                A("flamingo", Bi, Me, Dy, "pink flocks on the pink lake"),
                A("avocet", Bi, Sm, Dy, "sweeps the brine"),
                A("brine shrimp", Py, Ti, Al, "turns the lake pink"),
                A("sand gazelle", Py, Me, Dk, "drinks at the one spring"),
                A("salt lizard", Py, Ti, Dy, "white as the crust"),
                A("sand fox", Pr, Sm, Nt, "big ears, takes lizards and eggs", "tracks circling the flamingo colony", "", "salt lizard"),
                A("falcon", Pr, Sm, Dy, "stoops on the avocets", "the flock lifting all at once", "", "avocet"),
                Myth(A("salt wyrm", My, Hu, Nt, "swims through the crust like water", "the crust cracking in a long line at night", "", "sand gazelle"), 0.7f),
            })
            .Tone("date palm", 0.6f, 0.47f, 0.3f)
            .Tone("saltbush", 0.6f, 0.64f, 0.56f)
            .Good("pink pigment", 0.86f, 0.46f, 0.56f)
            .Made("weathered salt block", 0.779f, 0.7585f, 0.784f)
            .Made("salt block stained by brine", 0.874f, 0.6882f, 0.69299996f)
            .Made("blue glazed tile", 0.06975f, 0.2376f, 0.624f)
            .Made("weathered palm wood", 0.4746f, 0.39600003f, 0.324f)
            .Made("dry palm fronds", 0.67200005f, 0.56f, 0.363f)
            .Made("cloth twice dyed in the pink", 0.7068f, 0.2088f, 0.3404f)
            .Made("glass of glasswort ash", 0.558f, 0.7568f, 0.75200003f)
            .Made("new brine", 0.9114f, 0.704f, 0.688f)
            .Made("rose brine", 0.9021f, 0.5632f, 0.6f)
            .Made("pink brine", 0.8835f, 0.44f, 0.52f)
            .Made("old brine", 0.837f, 0.3168f, 0.432f)
            .Made("sweet water over blue tile", 0.1488f, 0.44f, 0.76f);

    public static Nature Whalefall() =>
        Life("whalefall",
            new[]
            {
                P("kelp forest", Wa, Gv, 2f, 15f, "B", "kelp", "sea grass"),
                P("sea grass", Wa, Cp, 0.2f, 1f, "B", "", "kelp forest"),
                P("beach rye", Sh, Cl, 0.5f, 1.2f, "BL", "", "bone lichen"),
                P("bone lichen", Gr, Cp, 0.01f, 0.05f, "LMH", "", "beach rye"),
            },
            new[]
            {
                S("bone sand", StoneKind.Bone, StoneShape.Fine, StonePlace.Beach, 0.88f, 0.86f, 0.78f, false, "white and soft, ground from bone"),
                S("rib arches", StoneKind.Bone, StoneShape.Rounded, StonePlace.Low, 0.84f, 0.82f, 0.74f),
                S("vertebra boulders", StoneKind.Bone, StoneShape.Porous, StonePlace.Everywhere, 0.8f, 0.78f, 0.7f),
                S("grey shingle", StoneKind.Shingle, StoneShape.Rounded, StonePlace.River, 0.6f, 0.58f, 0.54f),
            },
            new[]
            {
                A("great black-backed gull", Bi, Me, Dy, "argues on every rib"),
                A("crow", Sv, Sm, Dy, "picks the bones", "", "", "bone crab"),
                A("bone crab", So, Sm, Nt, "lives inside the vertebrae"),
                A("sea lion", Py, La, Dy, "hauls out between the ribs"),
                A("hagfish", Sv, Sm, Al, "cleans the newest bones underwater"),
                A("orca", Pr, Hu, Al, "hunts the sea lions in the shallows", "tall black fins in a line, close in", "", "sea lion"),
                Myth(A("ghost whale", My, Hu, Nt, "the old ones come back to sing over their bones", "a song through the hull at night"), 0.6f),
            })
            .Tone("kelp forest", 0.36f, 0.32f, 0.16f)
            .Tone("beach rye", 0.73f, 0.67f, 0.45f)
            .Good("baleen", 0.14f, 0.13f, 0.12f)
            .Good("whale oil", 0.78f, 0.62f, 0.30f)
            .Made("split drying fish", 0.74f, 0.76f, 0.76f)
            .Made("soot", 0.05f, 0.05f, 0.05f);

    public static Nature Glass() =>
        Life("glass",
            new[]
            {
                P("glass tree", Ca, Lo, 3f, 8f, "LM", "fulgurite branches", "dune grass"),
                P("dune grass", Gr, Sc, 0.3f, 1f, "LM", "", "glass tree"),
                P("night cactus", Un, Sc, 1f, 3f, "M", "water flesh", "dune grass"),
            },
            new[]
            {
                S("black glass sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.14f, 0.16f, 0.18f),
                S("fused sand slabs", StoneKind.Glass, StoneShape.Flat, StonePlace.Low, 0.66f, 0.62f, 0.52f, true, "smooth tops, edges like knives"),
                S("obsidian shards", StoneKind.Glass, StoneShape.Jagged, StonePlace.High, 0.1f, 0.1f, 0.12f, true, "cuts through a boot"),
                S("glass dunes", StoneKind.Sand, StoneShape.Crystalline, StonePlace.Everywhere, 0.56f, 0.7f, 0.66f, false, "glitters, sings when it slides"),
            },
            new[]
            {
                A("sand martin", Bi, Ti, Dy, "nests in the dune faces"),
                A("glass beetle", Py, Ti, Dy, "clear-shelled, catches the light"),
                A("dune lizard", Py, Sm, Dy, "swims under the sand"),
                A("sand viper", Pr, Sm, Nt, "buried with only its eyes showing", "S-shaped tracks across the dune at dawn", "", "dune lizard"),
                Myth(A("glass serpent", My, La, Dy, "clear as the dunes, seen only by its shadow", "a moving shadow with nothing above it", "", "dune lizard"), 0.75f),
            });

    public static Nature Rust() =>
        Life("rust",
            new[]
            {
                P("ironwood", Ca, Sc, 6f, 15f, "LM", "ironwood, too hard to work without iron", "rust scrub"),
                P("rust scrub", Un, Cl, 0.5f, 2f, "LMH", "", "ironwood"),
                P("red lichen", Gr, Cp, 0.01f, 0.05f, "HC", "", "rust scrub"),
            },
            new[]
            {
                S("red iron sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.56f, 0.24f, 0.16f, false, "clings to a lodestone in beards"),
                S("ironstone", StoneKind.Boulders, StoneShape.Angular, StonePlace.Everywhere, 0.42f, 0.22f, 0.16f, false, "heavy for its size"),
                S("banded iron", StoneKind.Slabs, StoneShape.Flat, StonePlace.Cliff, 0.5f, 0.26f, 0.2f, false, "red and black stripes"),
                S("lodestone", StoneKind.Boulders, StoneShape.Rounded, StonePlace.High, 0.3f, 0.28f, 0.3f, false, "nails jump to it; the compass turns"),
            },
            new[]
            {
                A("kestrel", Bi, Sm, Dy, "hovers over the scrub", "", "", "rust beetle"),
                A("rust beetle", Py, Ti, Dy, "red as the ground"),
                A("wild goat", Py, Me, Dy, "climbs the banded cliffs", "", "goat hide"),
                Myth(A("griffin", My, La, Dy, "nests on the iron spires, hoards bright metal; takes goats", "a scream from above and a shadow too big for an eagle", "griffin feather", "wild goat"), 0.6f),
            });

    public static Nature Geode() =>
        Life("geode",
            new[]
            {
                P("lilac grass", Gr, Cp, 0.2f, 0.6f, "LM", "", "crystal moss"),
                P("crystal moss", Gr, Cl, 0.02f, 0.1f, "HC", "", "lilac grass"),
                P("cave fern", Un, Cl, 0.5f, 1.5f, "C", "", "crystal moss"),
            },
            new[]
            {
                S("lilac grit", StoneKind.Sand, StoneShape.Angular, StonePlace.Beach, 0.66f, 0.58f, 0.7f),
                S("geode shell", StoneKind.Slabs, StoneShape.Rounded, StonePlace.Cliff, 0.52f, 0.5f, 0.52f, false, "grey and dull outside"),
                S("amethyst clusters", StoneKind.Crystals, StoneShape.Crystalline, StonePlace.Low, 0.62f, 0.44f, 0.78f, true, "purple points a hand long"),
                S("cracked crust", StoneKind.Scree, StoneShape.Flaky, StonePlace.High, 0.44f, 0.42f, 0.46f),
            },
            new[]
            {
                A("cliff swift", Bi, Ti, Dy, "screams round the rim"),
                A("rock hyrax", Py, Sm, Dy, "suns on the crust in families"),
                A("crystal bat", Py, Ti, Nt, "roosts in the geode's hollows"),
                A("rock python", Pr, Me, Nt, "waits in the cracks", "a warmth in the stone and a shed skin", "", "rock hyrax"),
                Myth(A("crystal drake", My, Me, Dk, "a small dragon that eats amethyst and guards the hollow", "chiming like struck glass and fresh-broken crystal", "drake scale", "rock hyrax"), 0.75f),
            });

    public static Nature Giant() =>
        Life("giant",
            new[]
            {
                P("back thicket", Un, Cl, 1f, 4f, "LM", "", "weed meadow"),
                P("weed meadow", Gr, Cp, 0.2f, 0.8f, "LMH", "", "back thicket"),
                P("barnacle bed", Sh, Cp, 0f, 0.1f, "B", "barnacles", "weed meadow"),
            },
            new[]
            {
                S("barnacle shore", StoneKind.Crust, StoneShape.Jagged, StonePlace.Beach, 0.6f, 0.58f, 0.52f, true, "shells on grey hide"),
                S("hide plates", StoneKind.Slabs, StoneShape.Flat, StonePlace.Everywhere, 0.44f, 0.46f, 0.46f, false, "warm; something beats far below"),
            },
            new[]
            {
                A("oxpecker", Bi, Ti, Dy, "picks the giant's skin clean"),
                A("gull", Bi, Sm, Dy, "rides along"),
                A("hide crab", So, Sm, Al, "lives in the folds"),
                A("back goat", Py, Me, Dy, "brought by the riders; grazes the weed"),
                Myth(A(Natures.Giant, My, Hu, Al, "sleeps; turns a little each day; opens an eye on its hour", "the ground breathing under you"), 0f),
            })
            .Tone("back thicket", 0.42f, 0.36f, 0.26f)
            .Tone("weed meadow", 0.34f, 0.43f, 0.27f)
            .Good("giant's scale", 0.58f, 0.63f, 0.61f)
            .Good("barnacle pearl", 0.91f, 0.89f, 0.85f);

    public static Nature Glowmoss() =>
        Life("glowmoss",
            new[]
            {
                P("lantern tree", Ca, Gv, 8f, 18f, "LM", "glowing sap", "glow moss", "fern"),
                P("fern", Un, Cp, 0.5f, 2f, "LM", "", "lantern tree"),
                P("glow moss", Gr, Cp, 0.02f, 0.1f, "LMHC", "glow moss", "lantern tree"),
                P("night lily", Wa, Sc, 0.2f, 0.6f, "W", "", "glow moss"),
            },
            new[]
            {
                S("pale shell sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.8f, 0.8f, 0.74f),
                S("mossed boulders", StoneKind.Boulders, StoneShape.Rounded, StonePlace.Everywhere, 0.2f, 0.4f, 0.36f, false, "glow faintly green at night"),
                S("slate", StoneKind.Slabs, StoneShape.Flat, StonePlace.Cliff, 0.3f, 0.32f, 0.34f),
            },
            new[]
            {
                A("owl", Bi, Sm, Nt, "white, silent", "", "", "glow vole"),
                A("glow moth", Bi, Ti, Nt, "trails light"),
                A("glow vole", Py, Ti, Nt, "eats the moss and glows from inside"),
                A("white deer", Py, Me, Dk, "pale shapes between the lantern trees"),
                A("lynx", Pr, Me, Nt, "waits by the deer paths", "eyes that shine back green", "", "white deer", "glow vole"),
                Myth(A(Natures.Unicorn, My, La, Nt, "comes to the glowing pools to drink; never seen by day", "hoofprints that glow after it has gone"), 0.6f),
            });
}
