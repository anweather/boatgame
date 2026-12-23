using System.Collections.Generic;
using UnityEngine;

// Each biome's life (D37): its plants in layers, each naming the plants it grows with; its stone and sand by where they lie and how they break; its animals by role, every hunter with the animals it eats and the sign that warns of it; and the creatures out of myth, kept here as the people tell of them, each marked met (the roc by its shadow, the raptor pack and the long-necked grazer on the one island of dinosaurs, the unicorn by its tracks, the sleeping giant under its city) or told of and never met (the user, 2026-12-22). Read by IslandNature.For to give an island its own share, which holds no creature of myth but the giant.
public static class Natures
{
    static readonly Dictionary<string, Nature> byId = new();

    static IslandGround[] At(string where)
    {
        var list = new List<IslandGround>();
        foreach (char c in where)
            switch (c)
            {
                case 'B': list.Add(IslandGround.Beach); break;
                case 'L': list.Add(IslandGround.Low); break;
                case 'M': list.Add(IslandGround.Mid); break;
                case 'H': list.Add(IslandGround.High); break;
                case 'C': list.Add(IslandGround.Cliff); break;
                case 'W': list.Add(IslandGround.Lake); list.Add(IslandGround.River); break;
                case 'F': list.Add(IslandGround.Field); break;
            }
        return list.ToArray();
    }

    static Plant P(string name, PlantLayer layer, PlantHabit habit, float low, float high, string where, string gives, params string[] with) =>
        new Plant { name = name, layer = layer, habit = habit, height = new Vector2(low, high), grounds = At(where), gives = gives, with = with };

    static Stone S(string name, StoneKind kind, StoneShape shape, StonePlace place, float r, float g, float b, bool sharp = false, string note = "") =>
        new Stone { name = name, kind = kind, shape = shape, place = place, colour = new Color(r, g, b, 1f), sharp = sharp, note = note };

    static Animal A(string name, LifeRole role, BodySize body, ActiveAt active, string ways, string tell = "", string gives = "", params string[] eats) =>
        new Animal { name = name, role = role, body = body, active = active, ways = ways, tell = tell, gives = gives, eats = eats };

    public const string Roc = "roc", Raptors = "raptor pack", LongNeck = "long-necked grazer", Unicorn = "unicorn", Giant = "the giant";

    static readonly string[] Met = { Roc, Raptors, LongNeck, Unicorn, Giant };

    static Animal Myth(Animal a, float from)
    {
        a.strangeFrom = from;
        a.met = System.Array.IndexOf(Met, a.name) >= 0;
        return a;
    }

    static void Add(string id, Plant[] plants, Stone[] stones, Animal[] animals)
    {
        var n = new Nature { biome = id };
        n.plants.AddRange(plants);
        n.stones.AddRange(stones);
        n.animals.AddRange(animals);
        byId[id] = n;
    }

    static void Tone(string biome, string plant, float r, float g, float b) => byId[biome].Plant(plant).colour = new Color(r, g, b, 1f);

    static void Good(string biome, string good, float r, float g, float b) => byId[biome].goods[good] = new Color(r, g, b, 1f);

    static void Made(string biome, string thing, float r, float g, float b) => byId[biome].made[thing] = new Color(r, g, b, 1f);

    public static Nature Of(string id) => byId.TryGetValue(id, out var n) ? n : byId["palms"];

    public static IEnumerable<Nature> All => byId.Values;

    const PlantLayer Ca = PlantLayer.Canopy, Un = PlantLayer.Understory, Gr = PlantLayer.Ground, Sh = PlantLayer.Shore, Wa = PlantLayer.Water;
    const PlantHabit Gv = PlantHabit.Grove, Sc = PlantHabit.Scattered, Cp = PlantHabit.Carpet, Cl = PlantHabit.Clump, Lo = PlantHabit.Lone, Fr = PlantHabit.Fringe;
    const LifeRole Bi = LifeRole.Bird, So = LifeRole.Shore, Fi = LifeRole.Fish, Py = LifeRole.Prey, Pr = LifeRole.Predator, Sv = LifeRole.Scavenger, My = LifeRole.Myth;
    const BodySize Ti = BodySize.Tiny, Sm = BodySize.Small, Me = BodySize.Medium, La = BodySize.Large, Hu = BodySize.Huge;
    const ActiveAt Dy = ActiveAt.Day, Dk = ActiveAt.Dusk, Nt = ActiveAt.Night, Al = ActiveAt.Always;

    static Natures()
    {
        Add("palms",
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

        Add("downs",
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
            });

        Add("jungle",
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
                Myth(A(Raptors, My, Me, Dk, "hunts in threes through the ferns", "clicking calls answering each other, then silence", "", "tapir", "capybara"), 0.5f),
                Myth(A(LongNeck, My, Hu, Dy, "browses the treetops; the ground shakes as it walks", "trees bent and stripped twenty metres up"), 0.5f),
            });

        Add("thorn",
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

        Add("mangrove",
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
            });

        Add("pines",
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

        Add("moor",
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

        Add("ice",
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

        Add("cone",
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
            });

        Add("organ",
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

        Add("bamboo",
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

        Add("fungus",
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
            });

        Add("salt",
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
            });

        Add("whalefall",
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
            });

        Add("glass",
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

        Add("rust",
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

        Add("dryreef",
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

        Add("geode",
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

        Add("giant",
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
                Myth(A(Giant, My, Hu, Al, "sleeps; turns a little each day; opens an eye on its hour", "the ground breathing under you"), 0f),
            });

        Add("ashgarden",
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

        Add("glowmoss",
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
                Myth(A(Unicorn, My, La, Nt, "comes to the glowing pools to drink; never seen by day", "hoofprints that glow after it has gone"), 0.6f),
            });

        Add("birdmount",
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
                Myth(A(Roc, My, Hu, Dy, "nests on the summit; carries off seals", "a shadow that covers the whole island for a moment", "roc feather", "booby"), 0.55f),
            });

        Tone("downs", "oak", 0.46f, 0.34f, 0.2f);
        Tone("downs", "ash", 0.72f, 0.63f, 0.48f);
        Tone("cone", "ohia", 0.5f, 0.27f, 0.2f);
        Tone("cone", "tree fern", 0.3f, 0.22f, 0.15f);
        Tone("cone", "pioneer fern", 0.56f, 0.43f, 0.25f);
        Tone("salt", "date palm", 0.6f, 0.47f, 0.3f);
        Tone("salt", "saltbush", 0.6f, 0.64f, 0.56f);
        Tone("whalefall", "kelp forest", 0.36f, 0.32f, 0.16f);
        Tone("whalefall", "beach rye", 0.73f, 0.67f, 0.45f);
        Tone("giant", "back thicket", 0.42f, 0.36f, 0.26f);
        Tone("giant", "weed meadow", 0.34f, 0.43f, 0.27f);
        Tone("mangrove", "red mangrove", 0.52f, 0.29f, 0.2f);
        Tone("mangrove", "black mangrove", 0.29f, 0.23f, 0.19f);
        Tone("mangrove", "nipa palm", 0.61f, 0.53f, 0.33f);
        Tone("fungus", "giant cap", 0.8f, 0.7f, 0.58f);
        Tone("fungus", "shelf fungus", 0.63f, 0.45f, 0.27f);
        Tone("fungus", "puffball", 0.85f, 0.79f, 0.67f);
        Tone("fungus", "glow moss", 0.56f, 0.86f, 0.61f);
        Tone("birdmount", "tussock grass", 0.67f, 0.61f, 0.39f);
        Tone("birdmount", "low scrub", 0.41f, 0.37f, 0.27f);
        Good("downs", "wool", 0.88f, 0.85f, 0.76f);
        Good("cone", "obsidian", 0.08f, 0.08f, 0.1f);
        Good("salt", "pink pigment", 0.86f, 0.46f, 0.56f);
        Good("whalefall", "baleen", 0.14f, 0.13f, 0.12f);
        Good("whalefall", "whale oil", 0.78f, 0.62f, 0.30f);
        Made("whalefall", "split drying fish", 0.74f, 0.76f, 0.76f);
        Made("mangrove", "weathered nipa thatch", 0.47f, 0.42f, 0.31f);
        Made("mangrove", "old nipa thatch", 0.38f, 0.335f, 0.25f);
        Made("mangrove", "weathered mangrove poles", 0.4f, 0.33f, 0.27f);
        Made("mangrove", "garden leaf", 0.21f, 0.36f, 0.14f);
        Made("mangrove", "young garden leaf", 0.42f, 0.57f, 0.25f);
        Made("whalefall", "soot", 0.05f, 0.05f, 0.05f);
        Made("salt", "weathered salt block", 0.779f, 0.7585f, 0.784f);
        Made("salt", "salt block stained by brine", 0.874f, 0.6882f, 0.69299996f);
        Made("salt", "blue glazed tile", 0.06975f, 0.2376f, 0.624f);
        Made("salt", "weathered palm wood", 0.4746f, 0.39600003f, 0.324f);
        Made("salt", "dry palm fronds", 0.67200005f, 0.56f, 0.363f);
        Made("salt", "cloth twice dyed in the pink", 0.7068f, 0.2088f, 0.3404f);
        Made("salt", "glass of glasswort ash", 0.558f, 0.7568f, 0.75200003f);
        Made("salt", "new brine", 0.9114f, 0.704f, 0.688f);
        Made("salt", "rose brine", 0.9021f, 0.5632f, 0.6f);
        Made("salt", "pink brine", 0.8835f, 0.44f, 0.52f);
        Made("salt", "old brine", 0.837f, 0.3168f, 0.432f);
        Made("salt", "sweet water over blue tile", 0.1488f, 0.44f, 0.76f);
        Good("giant", "giant's scale", 0.58f, 0.63f, 0.61f);
        Good("giant", "barnacle pearl", 0.91f, 0.89f, 0.85f);
        Good("mangrove", "tannin bark", 0.45f, 0.24f, 0.14f);
        Good("mangrove", "honey", 0.87f, 0.65f, 0.25f);
        Good("fungus", "dye", 0.47f, 0.25f, 0.53f);
        Good("fungus", "lantern cap", 0.93f, 0.71f, 0.37f);
        Good("birdmount", "feathers", 0.95f, 0.95f, 0.93f);
        Good("birdmount", "seabird egg", 0.82f, 0.84f, 0.74f);
    }

}
