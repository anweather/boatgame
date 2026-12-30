using UnityEngine;

// Which animals an island has (#246): for each planted kind the ones that may live there, each with the least island it needs and how often it does; so an islet has birds and crabs, a deer wants a big island, and two islands of a kind differ; frogs and fireflies wherever there is sweet water and nowhere else, or the sign would lie. And what each tells a crew that watches it, how they would find that out alone, and the sound it is to have.
public static class AshoreTable
{
    public struct May
    {
        public AshoreKind kind;
        public float least, share;

        public May(AshoreKind kind, float share, float least)
        {
            this.kind = kind;
            this.share = share;
            this.least = least;
        }
    }

    const AshoreKind Cr = AshoreKind.Crab, Gu = AshoreKind.Gull, Ga = AshoreKind.Goat, Go = AshoreKind.Goose, Ra = AshoreKind.Rabbit, Pu = AshoreKind.Puffin, Ba = AshoreKind.FruitBat, Fr = AshoreKind.Frog, Ff = AshoreKind.Firefly, La = AshoreKind.Lark, De = AshoreKind.Deer, Se = AshoreKind.Seal;

    public static May[] Of(string biome) => biome switch
    {
        "downs" => new May[] { new(Gu, 1f, 0f), new(Ra, 0.9f, 40f), new(La, 0.85f, 50f), new(De, 0.75f, 130f), new(Go, 0.6f, 60f), new(Fr, 1f, 0f), new(Ff, 1f, 0f) },
        "thorn" => new May[] { new(Cr, 1f, 0f), new(Ga, 0.9f, 60f), new(Gu, 0.6f, 0f), new(Ff, 1f, 0f), new(Fr, 1f, 0f), new(La, 0.4f, 80f) },
        "birdmount" => new May[] { new(Gu, 1f, 0f), new(Pu, 1f, 20f), new(Cr, 0.7f, 0f), new(Se, 0.6f, 60f), new(La, 0.5f, 80f), new(Fr, 1f, 0f), new(Ff, 1f, 0f) },
        "pines" => new May[] { new(Gu, 1f, 0f), new(De, 0.9f, 130f), new(Se, 0.75f, 60f), new(Fr, 1f, 0f), new(Ff, 1f, 0f), new(Ra, 0.8f, 60f) },
        "palms" => new May[] { new(Cr, 1f, 0f), new(Ba, 1f, 30f), new(Gu, 0.7f, 0f), new(Fr, 1f, 0f), new(Ff, 1f, 0f) },
        "jungle" => new May[] { new(Cr, 0.95f, 0f), new(Ba, 0.95f, 30f), new(Fr, 1f, 0f), new(Ff, 1f, 0f), new(Gu, 0.4f, 0f) },
        "mangrove" => new May[] { new(Cr, 1f, 0f), new(Ba, 0.7f, 30f), new(Ff, 1f, 0f), new(Fr, 1f, 0f), new(Gu, 0.5f, 0f) },
        "organ" => new May[] { new(Gu, 1f, 0f), new(Pu, 0.9f, 25f), new(Se, 0.9f, 60f), new(Ra, 0.8f, 60f), new(Fr, 1f, 0f), new(Ff, 1f, 0f) },
        PlantRules.ConeBiome => new May[] { new(Gu, 0.8f, 0f), new(Ga, 0.9f, 60f), new(Go, 0.8f, 60f), new(Cr, 0.7f, 0f), new(Fr, 1f, 0f), new(Ff, 1f, 0f) },
        "moor" => new May[] { new(Gu, 0.8f, 0f), new(La, 0.9f, 50f), new(Go, 0.8f, 60f), new(Pu, 0.5f, 40f), new(Se, 0.5f, 60f), new(Fr, 1f, 0f), new(Ff, 1f, 0f) },
        _ => System.Array.Empty<May>(),
    };

    public static int Fewest(float radius) => radius >= 100f ? 3 : 2;

    public struct Sign
    {
        public string tells, learnt, sound;
    }

    public static Sign Tells(AshoreKind kind) => kind switch
    {
        AshoreKind.Crab => new Sign { tells = "the beach empties of crabs before the weather turns", learnt = "a beach you crossed among crabs is bare, and the squall comes a few minutes after", sound = "dry clicks of small feet on sand, a scrape at the hole" },
        AshoreKind.Gull => new Sign { tells = "standing gulls all face the wind; a crowd of them has found fish", learnt = "you look along their bills and your own hair blows back", sound = "a long falling laugh, and a mew when one is walked at" },
        AshoreKind.Goat => new Sign { tells = "the goats' line is the easy way up", learnt = "you puff straight up while they stroll past in file, so next time you follow", sound = "a flat bleat, a kid's higher one, small stones going down" },
        AshoreKind.Goose => new Sign { tells = "after dark geese scold a stranger, whoever it is", learnt = "they scold you as you come home late; another night they scold and it is not you", sound = "a hiss first, then honks that set the others off" },
        AshoreKind.Rabbit => new Sign { tells = "white tails all going under: somebody is walking there", learnt = "it happens at your own step, then once when you are standing still", sound = "one thump of a hind foot, felt more than heard" },
        AshoreKind.Puffin => new Sign { tells = "a puffin with fish in its bill came from where the fish are", learnt = "they all come in along one line; a line dropped out on it gets a bite", sound = "a creaking growl from under the ground, wings like a shuffled pack of cards" },
        AshoreKind.FruitBat => new Sign { tells = "at dusk the bats fly toward the nearest land", learnt = "the island they went toward is on the chart when you have drawn it", sound = "squabbling in the tree at sundown, then leather wings" },
        AshoreKind.Frog => new Sign { tells = "frogs sing where the water is sweet, and stop where somebody stands", learnt = "you walk to the noise with an empty cask; it stops, and you are at the pool", sound = "a creak answered by a creak, thirty to a pool, cut off as one" },
        AshoreKind.Firefly => new Sign { tells = "green sparks hang over sweet water", learnt = "you go to look at the lights and get your feet wet", sound = "none: they are where the crickets are" },
        AshoreKind.Lark => new Sign { tells = "a lark up and singing means nothing is hunting; when it drops and all is still, look behind you", learnt = "the quiet itself is what you notice, and then what made it", sound = "a run of notes that does not stop for breath, from above" },
        AshoreKind.Deer => new Sign { tells = "deer lie by day where the wind does not reach: make camp there", learnt = "you come on their flattened grass and your fire burns straight up", sound = "a bark when they see you, then hooves" },
        AshoreKind.Seal => new Sign { tells = "seals lie where the sea is quiet and deep close in: land there", learnt = "the beach they were on takes the raft without a bump", sound = "a moan like somebody singing far away, a slap and a splash" },
        AshoreKind.SeaLion => new Sign { tells = "where sea lions lie on the rocks, one may lie on your raft's oars; its head in the water off the beach says it is one of those days", learnt = "they get up and bark when you come near, and the big one comes a few steps", sound = "a hoarse bark, over and over, across the water" },
        _ => default,
    };
}
