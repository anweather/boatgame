using UnityEngine;
using static NatureWords;

// The life of the cold and the high islands' biomes (D37): the pines, the moor, the ice, the cones, the organ rocks, the ash gardens and the mountain of birds.
internal static class NaturesOfHighGround
{
    public static Nature Pines() =>
        Life("pines",
            new[]
            {
                P("scots pine", Ca, Gv, 15f, 30f, "LMH", "pine timber, resin", "juniper", "blaeberry"),
                P("spruce", Ca, Gv, 20f, 40f, "LM", "spars", "moss"),
                P("birch", Un, Sc, 8f, 15f, "LW", "birch bark", "scots pine"),
                P("juniper", Un, Cl, 1f, 3f, "MH", "juniper berries", "scots pine"),
                P("blaeberry", Gr, Cp, 0.2f, 0.5f, "LM", "berries", "scots pine"),
                P("moss", Gr, Cp, 0.05f, 0.2f, "LMH", "", "spruce"),
                P("lichen", Gr, Cp, 0.02f, 0.1f, "HC", "", "juniper"),
            },
            new[]
            {
                S("grey shingle", StoneKind.Shingle, StoneShape.Rounded, StonePlace.Beach, 0.6f, 0.58f, 0.54f),
                S("granite boulders", StoneKind.Boulders, StoneShape.Rounded, StonePlace.Everywhere, 0.62f, 0.58f, 0.56f, false, "left by old ice, perched where no river could carry them"),
                S("slate slabs", StoneKind.Slabs, StoneShape.Flat, StonePlace.Cliff, 0.32f, 0.34f, 0.38f),
                S("scree", StoneKind.Scree, StoneShape.Angular, StonePlace.High, 0.55f, 0.55f, 0.55f, true, "slides underfoot"),
            },
            new[]
            {
                A("raven", Bi, Sm, Dy, "talks from the pine tops; follows hunters"),
                A("osprey", Bi, Me, Dy, "drops feet first into the bay", "", "", "salmon"),
                A("grouse", Py, Sm, Dy, "explodes out of the blaeberry"),
                A("red squirrel", Py, Ti, Dy, "scolds from the pines"),
                A("elk", Py, La, Dk, "browses birch in the wet hollows", "", "hide, antler"),
                A("hare", Py, Sm, Dk, "white in winter"),
                A("wolf", Pr, Me, Dk, "hunts in packs along the ridges", "howls at dusk and big tracks on the shore", "", "elk", "hare"),
                A("lynx", Pr, Me, Nt, "waits above a game path", "a hare's scream and tufted prints", "", "hare", "grouse"),
                A("brown bear", Pr, Hu, Dy, "turns stones on the shore for crabs, fishes the falls", "claw-scored trees and overturned stones", "", "salmon", "elk"),
                A("salmon", Fi, Me, Dy, "runs up the rivers in the autumn", "", "fish"),
            });

    public static Nature Moor() =>
        Life("moor",
            new[]
            {
                P("rowan", Ca, Lo, 5f, 12f, "LM", "rowan berries", "heather"),
                P("stunted birch", Un, Sc, 2f, 6f, "LW", "", "bog cotton"),
                P("gorse", Un, Cl, 1f, 2f, "LM", "", "heather"),
                P("heather", Gr, Cp, 0.2f, 0.6f, "MH", "heather honey", "gorse", "rowan"),
                P("bog cotton", Gr, Sc, 0.2f, 0.5f, "MW", "", "sphagnum"),
                P("sphagnum", Gr, Cp, 0.05f, 0.2f, "LW", "peat for fires", "bog cotton"),
                P("sea pink", Sh, Cp, 0.05f, 0.2f, "BC", "", "heather"),
            },
            new[]
            {
                S("dark sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.42f, 0.4f, 0.36f),
                S("granite tors", StoneKind.Slabs, StoneShape.Rounded, StonePlace.High, 0.56f, 0.54f, 0.5f, false, "rounded slabs stacked like loaves"),
                S("peat", StoneKind.Earth, StoneShape.Fine, StonePlace.Low, 0.25f, 0.18f, 0.12f, false, "soft and black; a foot goes in to the knee"),
                S("standing stones", StoneKind.Boulders, StoneShape.Angular, StonePlace.High, 0.48f, 0.47f, 0.45f),
            },
            new[]
            {
                A("curlew", Bi, Sm, Dy, "its call is the sound of the moor"),
                A("puffin", Bi, Ti, Dy, "rafts below the cliffs, burrows in the turf"),
                A("golden eagle", Bi, Me, Dy, "quarters the moor low", "", "", "hare"),
                A("red grouse", Py, Sm, Dy, "go-back go-back from the heather"),
                A("hare", Py, Sm, Dk, "sits tight in its form"),
                A("moor pony", Py, La, Dy, "small, shaggy, wild; follows the same paths"),
                A("wildcat", Pr, Sm, Nt, "hunts the heather edge", "a striped tail vanishing and torn grouse feathers", "", "red grouse", "hare"),
                A("adder", Pr, Ti, Dy, "basks on the warm stones", "a zigzag in the heather and a hiss", "", "hare"),
                Myth(A("black dog", My, La, Nt, "pads beside walkers on the old track and never leaves a print", "a sudden cold and fog where there was none"), 0.5f),
            });

    public static Nature Ice() =>
        Life("ice",
            new[]
            {
                P("dwarf willow", Un, Cp, 0.05f, 0.3f, "LM", "", "moss campion"),
                P("moss campion", Gr, Cl, 0.02f, 0.1f, "LMH", "", "dwarf willow"),
                P("reindeer lichen", Gr, Cp, 0.02f, 0.1f, "LMH", "", "dwarf willow"),
                P("sea ice algae", Wa, Fr, 0f, 0.05f, "B", "", "reindeer lichen"),
            },
            new[]
            {
                S("ice-grey shingle", StoneKind.Shingle, StoneShape.Rounded, StonePlace.Beach, 0.7f, 0.74f, 0.76f),
                S("blue ice", StoneKind.Ice, StoneShape.Crystalline, StonePlace.High, 0.66f, 0.8f, 0.9f, false, "groans and cracks at night"),
                S("frost-shattered scree", StoneKind.Scree, StoneShape.Jagged, StonePlace.Cliff, 0.55f, 0.56f, 0.58f, true),
                S("glacier erratics", StoneKind.Boulders, StoneShape.Rounded, StonePlace.Low, 0.5f, 0.52f, 0.54f),
            },
            new[]
            {
                A("snow bunting", Bi, Ti, Dy, "flocks swirl like snow"),
                A("skua", Bi, Me, Dy, "robs the terns in the air", "", "", "arctic tern"),
                A("arctic tern", Bi, Sm, Dy, "dives at your head near its nest"),
                A("ringed seal", Py, Me, Dy, "hauls out on the ice edge"),
                A("arctic hare", Py, Sm, Dk, "white on white"),
                A("musk ox", Py, La, Dy, "forms a ring when danger comes"),
                A("walrus", So, La, Dy, "piles on the beach; dangerous in a boat", "a bull's bellow and tusks in the water", "walrus ivory"),
                A("polar bear", Pr, Hu, Al, "walks the ice edge hunting seals; swims well", "huge tracks and the seals all slipping into the water", "", "ringed seal", "musk ox"),
                A("arctic fox", Pr, Sm, Al, "follows the bear for scraps", "a yap and a white tail", "", "arctic hare"),
                Myth(A("frost giant", My, Hu, Nt, "sleeps in the glacier; wakes in the long dark", "a booming under the ice and footprints a metre long"), 0.6f),
            });

    public static Nature Cone() =>
        Life("cone",
            new[]
            {
                P("ohia", Ca, Sc, 5f, 20f, "LM", "red blossoms; hard wood", "tree fern"),
                P("tree fern", Un, Gv, 3f, 8f, "L", "", "ohia"),
                P("pioneer fern", Gr, Cp, 0.3f, 1f, "LM", "", "ohia"),
                P("lava lichen", Gr, Sc, 0.01f, 0.05f, "HC", "", "pioneer fern"),
            },
            new[]
            {
                S("black sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.18f, 0.17f, 0.17f, false, "hot underfoot at noon"),
                S("ropy lava", StoneKind.Slabs, StoneShape.Rounded, StonePlace.Low, 0.22f, 0.2f, 0.2f, false, "smooth folds like poured honey"),
                S("clinker lava", StoneKind.Scree, StoneShape.Jagged, StonePlace.High, 0.3f, 0.24f, 0.22f, true, "ankle-breaking, boot-cutting"),
                S("pumice", StoneKind.Pebbles, StoneShape.Porous, StonePlace.Beach, 0.7f, 0.68f, 0.64f, false, "light enough to float"),
                S("sulphur crust", StoneKind.Crust, StoneShape.Crystalline, StonePlace.High, 0.88f, 0.8f, 0.3f, true, "yellow, stinking, round the vents"),
            },
            new[]
            {
                A("petrel", Bi, Sm, Nt, "nests in old lava tubes, comes in at night"),
                A("lava goose", Bi, Me, Dy, "walks more than it flies, grazes the ferns"),
                A("feral goat", Py, Me, Dy, "nimble on the clinker", "", "goat hide"),
                A("lava lizard", Py, Ti, Dy, "black on black rock"),
                A("hawk", Pr, Sm, Dy, "hunts the lizards from the rim", "a cry from the crater", "", "lava lizard"),
                Myth(A("salamander", My, Sm, Nt, "lives in the glowing cracks; cool to the touch", "embers that move against the wind"), 0.5f),
                Myth(A("phoenix", My, Me, Dy, "burns and rises again on the crater's rim", "a column of sparks at dawn", "phoenix feather"), 0.7f),
            })
            .Tone("ohia", 0.5f, 0.27f, 0.2f)
            .Tone("tree fern", 0.3f, 0.22f, 0.15f)
            .Tone("pioneer fern", 0.56f, 0.43f, 0.25f)
            .Good("obsidian", 0.08f, 0.08f, 0.1f);

    public static Nature Organ() =>
        Life("organ",
            new[]
            {
                P("hazel", Un, Cl, 2f, 5f, "L", "hazelnuts", "bracken"),
                P("bracken", Gr, Cp, 0.6f, 1.5f, "LM", "", "hazel"),
                P("sea pink", Gr, Cp, 0.05f, 0.2f, "MHC", "", "sea campion"),
                P("sea campion", Sh, Cl, 0.1f, 0.3f, "BC", "", "sea pink"),
            },
            new[]
            {
                S("basalt pebbles", StoneKind.Pebbles, StoneShape.Rounded, StonePlace.Beach, 0.3f, 0.3f, 0.32f, false, "black, egg-smooth, ring when knocked together"),
                S("hexagon columns", StoneKind.Columns, StoneShape.Columnar, StonePlace.Cliff, 0.34f, 0.34f, 0.36f, false, "six-sided, stepping like organ pipes"),
                S("column tops", StoneKind.Slabs, StoneShape.Flat, StonePlace.High, 0.36f, 0.36f, 0.38f, false, "a pavement of hexagons"),
            },
            new[]
            {
                A("puffin", Bi, Ti, Dy, "lines the column ledges"),
                A("gannet", Bi, Me, Dy, "dives like a dropped spear", "", "", "mackerel"),
                A("fulmar", Bi, Sm, Dy, "stiff-winged along the cliff; spits oil if you come near its nest"),
                A("rabbit", Py, Sm, Dk, "burrows in the turf above the columns"),
                A("grey seal", So, La, Dy, "hauls out on the lowest columns; sings"),
                A("sea eagle", Pr, Me, Dy, "takes rabbits and fish", "a huge shadow and the gulls mobbing", "", "rabbit", "mackerel"),
                A("otter", Pr, Sm, Dk, "fishes the boulders at the cliff foot", "a fish head on a rock and a whistle", "", "mackerel"),
                A("mackerel", Fi, Sm, Dy, "shoals under the cliffs", "", "fish"),
            });

    public static Nature Ashgarden() =>
        Life("ashgarden",
            new[]
            {
                P("young ohia", Ca, Sc, 3f, 10f, "LM", "", "fire lily"),
                P("fire lily", Gr, Cl, 0.3f, 1f, "LM", "dye", "fireweed"),
                P("fireweed", Gr, Cp, 0.5f, 1.5f, "LMH", "", "fire lily"),
                P("warm-spring moss", Gr, Cp, 0.02f, 0.1f, "W", "", "fireweed"),
            },
            new[]
            {
                S("grey ash sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.5f, 0.48f, 0.46f),
                S("travertine terraces", StoneKind.Slabs, StoneShape.Rounded, StonePlace.Low, 0.88f, 0.84f, 0.74f, false, "layered steps of warm stone"),
                S("ash plain", StoneKind.Earth, StoneShape.Fine, StonePlace.Everywhere, 0.56f, 0.54f, 0.52f),
                S("pumice", StoneKind.Pebbles, StoneShape.Porous, StonePlace.High, 0.7f, 0.68f, 0.64f),
            },
            new[]
            {
                A("hummingbird", Bi, Ti, Dy, "works the fire lilies"),
                A("swallowtail", Bi, Ti, Dy, "clouds of butterflies over the bands of colour"),
                A("ash deer", Py, Me, Dk, "grey, grazes the new growth"),
                A("hare", Py, Sm, Dk, "on the ash plain"),
                A("fox", Pr, Sm, Nt, "hunts the hares at the warm springs", "paw prints in the ash", "", "hare"),
                Myth(A("phoenix", My, Me, Dy, "nests where the ash is warmest", "sparks rising with no fire", "phoenix feather"), 0.6f),
            });

    public static Nature Birdmount() =>
        Life("birdmount",
            new[]
            {
                P("tussock grass", Gr, Cl, 0.5f, 1.5f, "LMH", "", "low scrub"),
                P("low scrub", Un, Sc, 0.5f, 1.5f, "LM", "", "tussock grass"),
                P("scurvy grass", Sh, Cp, 0.05f, 0.2f, "BC", "greens against scurvy", "tussock grass"),
            },
            new[]
            {
                S("guano-white rock", StoneKind.Slabs, StoneShape.Angular, StonePlace.Cliff, 0.9f, 0.88f, 0.8f, false, "white with droppings; reeks"),
                S("burrow earth", StoneKind.Earth, StoneShape.Fine, StonePlace.Low, 0.54f, 0.5f, 0.4f, false, "a foot goes through into a burrow"),
                S("basalt boulders", StoneKind.Boulders, StoneShape.Rounded, StonePlace.Beach, 0.3f, 0.3f, 0.32f),
            },
            new[]
            {
                A("gannet", Bi, Me, Dy, "a million of them on the ledges"),
                A("puffin", Bi, Ti, Dy, "in the burrows"),
                A("booby", Bi, Me, Dy, "nests on the flats"),
                A("skua", Pr, Me, Dy, "takes eggs and chicks", "a dark bird diving at your head", "", "puffin"),
                A("rat", Py, Ti, Nt, "came off a wreck; eats eggs"),
                A("mackerel", Fi, Sm, Dy, "shoals the gannets dive on", "", "fish"),
                Myth(A(Natures.Roc, My, Hu, Dy, "nests on the summit; carries off seals", "a shadow that covers the whole island for a moment", "roc feather", "booby"), 0.55f),
            })
            .Tone("tussock grass", 0.67f, 0.61f, 0.39f)
            .Tone("low scrub", 0.41f, 0.37f, 0.27f)
            .Good("feathers", 0.95f, 0.95f, 0.93f)
            .Good("seabird egg", 0.82f, 0.84f, 0.74f);
}
