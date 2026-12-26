using UnityEngine;
using static NatureWords;

// The life of the warm islands' biomes (D37): the palms, the downs, the jungle, the thorn scrub, the mangrove, the bamboo and the dry reef.
internal static class NaturesOfWarmSeas
{
    public static Nature Palms() =>
        Life("palms",
            new[]
            {
                P("coconut palm", Ca, Gv, 12f, 25f, "BL", "coconut, palm fronds for thatch", "pandanus", "beach morning glory"),
                P("breadfruit", Ca, Lo, 10f, 18f, "LM", "breadfruit", "bird's-nest fern"),
                P("pandanus", Un, Cl, 3f, 8f, "BL", "pandanus leaf for mats and sails", "coconut palm"),
                P("bird's-nest fern", Gr, Cl, 0.5f, 1.5f, "LM", "", "breadfruit"),
                P("tall grass", Gr, Cp, 0.5f, 1.5f, "MH", "", "pandanus"),
                P("beach morning glory", Sh, Cp, 0.1f, 0.3f, "B", "", "coconut palm"),
                P("sea grape", Sh, Cl, 1f, 3f, "B", "sea grapes", "beach morning glory"),
            },
            new[]
            {
                S("white coral sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.92f, 0.88f, 0.76f),
                S("coral rubble", StoneKind.Shingle, StoneShape.Porous, StonePlace.Beach, 0.86f, 0.82f, 0.74f, true, "sharp on bare feet at the tide line"),
                S("black lava boulders", StoneKind.Boulders, StoneShape.Rounded, StonePlace.Cliff, 0.18f, 0.17f, 0.17f, false, "pitted, warm in the sun"),
                S("smooth basalt pebbles", StoneKind.Pebbles, StoneShape.Rounded, StonePlace.River, 0.25f, 0.25f, 0.27f),
            },
            new[]
            {
                A("frigatebird", Bi, Me, Dy, "rides the wind high over the island, never lands on the water", "", "", "flying fish"),
                A("noddy tern", Bi, Sm, Dk, "comes home to the island at dusk in strings", ""),
                A("land crab", So, Sm, Nt, "pours out of burrows after rain", "", "crab meat"),
                A("coconut crab", So, Me, Nt, "climbs palms and cracks coconuts", "", "crab meat"),
                A("fruit bat", Py, Sm, Dk, "hangs in the breadfruit by day, flies at dusk"),
                A("monitor lizard", Pr, Me, Dy, "suns on the rocks, takes crabs and eggs", "a tail-drag track in the sand", "", "land crab", "noddy tern"),
                A("reef shark", Fi, Me, Al, "patrols the reef's edge", "a fin at the lagoon's mouth", "", "parrotfish"),
                A("parrotfish", Fi, Sm, Dy, "crunches coral; you hear it underwater", "", "fish"),
                A("flying fish", Fi, Ti, Dy, "skims off the bow wave", ""),
            });

    public static Nature Downs() =>
        Life("downs",
            new[]
            {
                P("oak", Ca, Lo, 15f, 25f, "LMF", "acorns, oak timber", "hawthorn", "bracken"),
                P("ash", Ca, Gv, 15f, 28f, "LM", "ash poles for oars", "oak"),
                P("hawthorn", Un, Fr, 2f, 5f, "LMF", "haws; the hedges", "oak", "wildflowers"),
                P("gorse", Un, Cl, 1f, 2f, "MH", "", "downland grass"),
                P("wildflowers", Gr, Cp, 0.2f, 0.6f, "LM", "honey", "hawthorn"),
                P("downland grass", Gr, Cp, 0.1f, 0.4f, "MHF", "", "gorse"),
                P("bracken", Gr, Cl, 0.6f, 1.5f, "L", "", "oak"),
                P("sea kale", Sh, Cl, 0.4f, 0.8f, "B", "greens", "downland grass"),
            },
            new[]
            {
                S("shingle", StoneKind.Shingle, StoneShape.Rounded, StonePlace.Beach, 0.62f, 0.6f, 0.56f, false, "rattles in the backwash"),
                S("chalk", StoneKind.Slabs, StoneShape.Flaky, StonePlace.Cliff, 0.93f, 0.92f, 0.87f, false, "soft, white, stains the hands"),
                S("flint nodules", StoneKind.Scree, StoneShape.Jagged, StonePlace.Low, 0.25f, 0.24f, 0.26f, true, "breaks to an edge sharper than a knife"),
                S("sarsen stones", StoneKind.Boulders, StoneShape.Rounded, StonePlace.High, 0.62f, 0.6f, 0.55f, false, "grey, lichened, lying in the grass like sheep"),
            },
            new[]
            {
                A("skylark", Bi, Ti, Dy, "sings straight up from the turf"),
                A("buzzard", Bi, Me, Dy, "circles over the downs mewing", "", "", "rabbit"),
                A("rabbit", Py, Sm, Dk, "warrens in the chalk banks"),
                A("hare", Py, Sm, Dk, "boxes in the spring fields"),
                A("red deer", Py, La, Dk, "herds in the oak copses", "", "venison, hide"),
                A("sheep", Py, Me, Dy, "the farms' flocks", "", "wool"),
                A("fox", Pr, Sm, Nt, "takes rabbits and the odd hen", "a sharp musky smell and a scream at night", "", "rabbit", "hare"),
                A("mackerel", Fi, Sm, Dy, "shoals boil at the surface in summer", "", "fish"),
            })
            .Tone("oak", 0.46f, 0.34f, 0.2f)
            .Tone("ash", 0.72f, 0.63f, 0.48f)
            .Good("wool", 0.88f, 0.85f, 0.76f)
            .Made("weathered wheat thatch", 0.68997604f, 0.58497f, 0.291996f);

    public static Nature Jungle() =>
        Life("jungle",
            new[]
            {
                P("kapok", Ca, Lo, 40f, 60f, "LM", "kapok floss", "strangler fig", "giant liana"),
                P("strangler fig", Ca, Sc, 25f, 40f, "LM", "figs", "kapok", "orchid"),
                P("tree fern", Un, Gv, 4f, 10f, "MH", "", "moss"),
                P("giant liana", Un, Sc, 10f, 40f, "LM", "vines for rope", "kapok"),
                P("heliconia", Gr, Cl, 1f, 3f, "L", "", "tree fern"),
                P("orchid", Gr, Sc, 0.2f, 1f, "MH", "orchid, vanilla", "strangler fig"),
                P("moss", Gr, Cp, 0.05f, 0.3f, "HC", "", "tree fern"),
                P("river reeds", Wa, Fr, 1f, 3f, "W", "", "heliconia"),
            },
            new[]
            {
                S("dark gold sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.66f, 0.56f, 0.36f),
                S("wet black basalt", StoneKind.Slabs, StoneShape.Columnar, StonePlace.Cliff, 0.15f, 0.16f, 0.15f, false, "slick with spray and moss"),
                S("mossy boulders", StoneKind.Boulders, StoneShape.Rounded, StonePlace.Low, 0.3f, 0.4f, 0.26f),
                S("smooth river stones", StoneKind.Pebbles, StoneShape.Rounded, StonePlace.River, 0.4f, 0.38f, 0.34f, false, "polished by the falls"),
                S("red clay", StoneKind.Earth, StoneShape.Fine, StonePlace.Everywhere, 0.55f, 0.28f, 0.18f, false, "slides on a wet trail"),
            },
            new[]
            {
                A("macaw", Bi, Sm, Dy, "pairs cross the gorge screaming at dawn"),
                A("toucan", Bi, Sm, Dy, "hops the high branches"),
                A("tree frog", Py, Ti, Nt, "the whole forest sings with them after rain"),
                A("howler monkey", Py, Sm, Dy, "troops roar at dawn from the canopy"),
                A("tapir", Py, La, Dk, "follows its own paths to the river"),
                A("capybara", Py, Me, Dy, "grazes the riverbanks in families"),
                A("jaguar", Pr, La, Dk, "lies along a branch over a game path", "the monkeys go silent and the birds give alarm calls", "", "tapir", "capybara", "howler monkey"),
                A("harpy eagle", Pr, Me, Dy, "plucks monkeys from the canopy", "a shadow and the troop scattering", "", "howler monkey"),
                A("caiman", Pr, Me, Nt, "waits in the river's slack water", "two eyes at the waterline, red in a torch", "", "capybara"),
                A("river snapper", Fi, Sm, Dy, "holds in the pools under the falls", "", "fish"),
                Myth(A(Natures.Raptors, My, Me, Dk, "hunts in threes through the ferns", "clicking calls answering each other, then silence", "", "tapir", "capybara"), 0.5f),
                Myth(A(Natures.LongNeck, My, Hu, Dy, "browses the treetops; the ground shakes as it walks", "trees bent and stripped twenty metres up"), 0.5f),
            });

    public static Nature Thorn() =>
        Life("thorn",
            new[]
            {
                P("umbrella thorn", Ca, Sc, 5f, 12f, "LM", "gum, thorn fencing", "thornbush", "dry grass"),
                P("baobab", Ca, Lo, 12f, 25f, "L", "baobab fruit; water in its trunk", "aloe"),
                P("thornbush", Un, Cl, 1f, 3f, "LMH", "", "umbrella thorn"),
                P("aloe", Gr, Cl, 0.4f, 1.2f, "MH", "aloe for burns", "baobab"),
                P("dry grass", Gr, Cp, 0.3f, 1f, "LM", "", "umbrella thorn"),
                P("beach morning glory", Sh, Cp, 0.1f, 0.3f, "B", "", "dry grass"),
            },
            new[]
            {
                S("gold sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.88f, 0.72f, 0.46f),
                S("red laterite", StoneKind.Earth, StoneShape.Fine, StonePlace.Everywhere, 0.62f, 0.38f, 0.22f, false, "dust that gets into everything"),
                S("sandstone slabs", StoneKind.Slabs, StoneShape.Flat, StonePlace.High, 0.78f, 0.55f, 0.38f, false, "wind-carved into ledges"),
                S("quartz gravel", StoneKind.Scree, StoneShape.Angular, StonePlace.River, 0.86f, 0.82f, 0.76f),
            },
            new[]
            {
                A("hornbill", Bi, Sm, Dy, "calls from the umbrella thorns"),
                A("vulture", Sv, Me, Dy, "circles where something has died", "", "", "goat"),
                A("goat", Py, Me, Dy, "climbs the thorn trees to browse; knows the spring", "", "goat hide, milk"),
                A("dik-dik", Py, Sm, Dk, "freezes, then bolts zigzag"),
                A("tortoise", Py, Sm, Dy, "plods to the spring at noon"),
                A("leopard", Pr, La, Nt, "hauls its kill up into a baobab", "a carcass in a tree and the goats bunching", "", "goat", "dik-dik"),
                A("puff adder", Pr, Sm, Nt, "lies in the path and does not move", "a loud hiss from the grass", "", "dik-dik"),
                A("trevally", Fi, Me, Dy, "hunts the shallows in packs", "", "fish"),
            });

    public static Nature Mangrove() =>
        Life("mangrove",
            new[]
            {
                P("red mangrove", Ca, Fr, 5f, 15f, "BLW", "mangrove poles", "black mangrove", "oyster beds"),
                P("black mangrove", Un, Gv, 3f, 10f, "LW", "", "red mangrove"),
                P("nipa palm", Un, Cl, 3f, 6f, "W", "nipa thatch", "red mangrove"),
                P("swamp fern", Gr, Cp, 0.5f, 1.5f, "LM", "", "black mangrove"),
                P("oyster beds", Wa, Fr, 0f, 0.3f, "BW", "oysters", "red mangrove"),
            },
            new[]
            {
                S("grey mud", StoneKind.Mud, StoneShape.Fine, StonePlace.Everywhere, 0.4f, 0.38f, 0.32f, false, "sucks at a boot; the smell of rot"),
                S("shell banks", StoneKind.Shingle, StoneShape.Flat, StonePlace.Beach, 0.82f, 0.78f, 0.7f),
                S("oyster-crusted roots", StoneKind.Crust, StoneShape.Jagged, StonePlace.Beach, 0.6f, 0.58f, 0.52f, true, "cuts a hand or a hull"),
            },
            new[]
            {
                A("heron", Bi, Me, Dy, "stands still in the shallows"),
                A("kingfisher", Bi, Ti, Dy, "a blue spark across the channel"),
                A("fiddler crab", So, Ti, Dy, "waves its one big claw at low water"),
                A("mudskipper", Py, Ti, Dy, "skips over the mud on its fins"),
                A("long-nosed monkey", Py, Me, Dy, "leaps between the mangroves, swims the channels"),
                A("saltwater crocodile", Pr, La, Al, "lies still as a log at a channel's turn", "a slide mark down the mud and rings on still water", "", "long-nosed monkey", "mudskipper"),
                A("mangrove snake", Pr, Sm, Nt, "hangs from the branches over the water", "a shape that is not a vine", "", "mudskipper"),
                A("barramundi", Fi, Me, Dy, "strikes at the channels' mouths on the tide", "", "fish"),
            })
            .Tone("red mangrove", 0.52f, 0.29f, 0.2f)
            .Tone("black mangrove", 0.29f, 0.23f, 0.19f)
            .Tone("nipa palm", 0.61f, 0.53f, 0.33f)
            .Made("weathered nipa thatch", 0.47f, 0.42f, 0.31f)
            .Made("old nipa thatch", 0.38f, 0.335f, 0.25f)
            .Made("weathered mangrove poles", 0.4f, 0.33f, 0.27f)
            .Made("garden leaf", 0.21f, 0.36f, 0.14f)
            .Made("young garden leaf", 0.42f, 0.57f, 0.25f)
            .Good("tannin bark", 0.45f, 0.24f, 0.14f)
            .Good("honey", 0.87f, 0.65f, 0.25f);

    public static Nature Bamboo() =>
        Life("bamboo",
            new[]
            {
                P("giant bamboo", Ca, Gv, 15f, 30f, "LM", "bamboo poles, shoots", "banana", "ginger"),
                P("banana", Un, Cl, 3f, 6f, "L", "bananas", "giant bamboo"),
                P("tea bush", Un, Sc, 1f, 2f, "M", "tea", "ginger"),
                P("ginger", Gr, Cl, 0.5f, 1.2f, "LM", "ginger root", "giant bamboo"),
                P("moss", Gr, Cp, 0.05f, 0.2f, "MHC", "", "giant bamboo"),
                P("lotus", Wa, Sc, 0.5f, 1.5f, "W", "lotus root", "ginger"),
            },
            new[]
            {
                S("pale sand", StoneKind.Sand, StoneShape.Fine, StonePlace.Beach, 0.84f, 0.8f, 0.66f),
                S("limestone pinnacles", StoneKind.Columns, StoneShape.Jagged, StonePlace.High, 0.72f, 0.72f, 0.68f, true, "fluted by rain, sharp as teeth"),
                S("smooth river stones", StoneKind.Pebbles, StoneShape.Rounded, StonePlace.River, 0.55f, 0.55f, 0.52f),
            },
            new[]
            {
                A("crane", Bi, Me, Dy, "dances in the lotus ponds"),
                A("golden pheasant", Bi, Sm, Dy, "bursts from the bamboo"),
                A("muntjac", Py, Sm, Dk, "barks when it smells danger"),
                A("bamboo bear", Py, La, Dy, "eats bamboo all day; slow and black-and-white"),
                A("bamboo rat", Py, Ti, Nt, "gnaws roots underground"),
                A("tiger", Pr, La, Dk, "walks the stream beds through the grove", "the muntjac barking and a sudden silence in the bamboo song", "", "muntjac", "bamboo rat"),
                A("python", Pr, Me, Nt, "coils in the ginger by the water", "a wide track through the leaf litter", "", "bamboo rat", "muntjac"),
                A("carp", Fi, Sm, Dy, "gold in the ponds", "", "fish"),
                Myth(A("qilin", My, La, Dk, "walks the grove without bending the grass; seen once in a lifetime", "flowers opening at night where it passed"), 0.6f),
            });

    public static Nature Dryreef() =>
        Life("dryreef",
            new[]
            {
                P("pandanus", Ca, Sc, 4f, 10f, "BL", "pandanus leaf", "coral heath"),
                P("coral heath", Gr, Cp, 0.3f, 1f, "LM", "", "pandanus"),
                P("saltbush", Un, Cl, 0.5f, 1.5f, "MH", "", "coral heath"),
                P("beach spinifex", Sh, Cp, 0.3f, 0.8f, "B", "", "pandanus"),
            },
            new[]
            {
                S("coral rubble", StoneKind.Shingle, StoneShape.Porous, StonePlace.Beach, 0.9f, 0.86f, 0.8f, true),
                S("fossil coral", StoneKind.Slabs, StoneShape.Jagged, StonePlace.Everywhere, 0.78f, 0.74f, 0.66f, true, "razor-edged; shells and fans in the stone"),
                S("blowhole limestone", StoneKind.Slabs, StoneShape.Porous, StonePlace.Cliff, 0.74f, 0.7f, 0.64f),
            },
            new[]
            {
                A("tropicbird", Bi, Sm, Dy, "long white tail streamers over the cliffs"),
                A("frigatebird", Bi, Me, Dy, "robs the tropicbirds", "", "", "flying fish"),
                A("coconut crab", So, Me, Nt, "huge; hides in the fossil holes"),
                A("rock iguana", Py, Me, Dy, "basks on the fossil coral"),
                A("monitor lizard", Pr, Me, Dy, "hunts the iguanas' young", "a forked tongue and a hiss from a crack", "", "rock iguana"),
                A("reef shark", Fi, Me, Al, "in the blue hole's mouth", "a fin", "", "flying fish"),
                A("flying fish", Fi, Ti, Dy, "skims off the bow wave"),
            });
}
