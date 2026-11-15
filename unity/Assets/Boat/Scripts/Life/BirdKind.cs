using UnityEngine;

/// <summary>What a bird is doing: each comes from a need (D14).</summary>
public enum BirdDoing
{
    /// <summary>At its roost for the night (rest).</summary>
    Roosting,
    /// <summary>Kept ashore by a storm (safety).</summary>
    Sheltering,
    /// <summary>Flying out to where the fish are (food).</summary>
    Outbound,
    /// <summary>Over the fish, wheeling and diving (food).</summary>
    Fishing,
    /// <summary>Flying home with fish for its young (young).</summary>
    Carrying,
    /// <summary>At the nest, feeding its young (young).</summary>
    AtNest,
    /// <summary>Flying home for the night (rest).</summary>
    Homing,
    /// <summary>A pirate high over other birds' fishing, waiting to rob one (food).</summary>
    Soaring,
    /// <summary>A pirate with no one to rob in reach, idling near home (food, unmet).</summary>
    Loitering,
    /// <summary>A hunter circling high over its island, watching the birds below (food, not yet pressing).</summary>
    Patrolling,
    /// <summary>A hunter coming down on the birds at their roost (food).</summary>
    Stooping,
    /// <summary>Up off the roost in a cloud with the others, a hunter overhead (safety).</summary>
    Alarmed,
}

// A kind of sea bird, as numbers (D14): how it flies, how far it will go from land, when it leaves and
// comes home, how it feeds and whether it has young to feed. The numbers are the bird's motivations
// made exact: what it needs, how fast the need grows, and what it does about it.
//
// Three kinds to begin with, chosen because a sailor reads each differently:
//   - the tern: small, white, in flocks; never far from land (prey);
//   - the booby: bigger, flies low in lines, dives from a height; goes twice as far (prey);
//   - the frigatebird: huge, black, soars high and never touches the water. It robs the others of
//     their catch (a pirate), so it goes where they are fishing, and no further than it must;
//   - the hawk: broad wings, brown; one or two to a high island. It hunts the other birds where they
//     gather (a hunter), so it never leaves its island: it circles over it and, every minute or two,
//     comes down on the roost, and the birds there go up in a cloud.
public sealed class BirdKind
{
    public string name;
    /// <summary>Whether it lives by robbing other birds, or by hunting them.</summary>
    public bool pirate, hunter;
    /// <summary>Wing tip to wing tip (m), its cruising speed (m/s), and how far from its roost it will go (m).</summary>
    public float span, speed, range;
    /// <summary>The heights it flies at (m over the sea).</summary>
    public float low, high;
    /// <summary>The hours it leaves its roost and is back by (the earliest leaves and the latest home; each bird a little after and before).</summary>
    public float leave, home;
    /// <summary>How many in a colony, fewest and most.</summary>
    public int fewest, most;
    /// <summary>Whether it roosts among trees (else on open ground or rock).</summary>
    public bool trees;
    /// <summary>Whether it carries fish home to young through the day; how long it fishes to fill up (s) and how long it stays at the nest (s).</summary>
    public bool young;
    public float fishTime, nestTime;
    /// <summary>How wide its flock wheels over the fish (m), how often a bird dives (s, 0: never), and how close flock-mates keep (m).</summary>
    public float wheel, dive, apart;
    /// <summary>Its colours, above and below.</summary>
    public Color top, under;

    public static readonly BirdKind Tern = new()
    {
        name = "tern", span = 0.75f, speed = 11f, range = 2600f, low = 3f, high = 22f, leave = 5.6f, home = 18.6f,
        fewest = 26, most = 60, trees = true, young = true, fishTime = 420f, nestTime = 45f, wheel = 70f, dive = 14f, apart = 2.2f,
        top = new Color(0.93f, 0.94f, 0.95f), under = new Color(1f, 1f, 1f),
    };

    public static readonly BirdKind Booby = new()
    {
        name = "booby", span = 1.5f, speed = 15f, range = 5200f, low = 2f, high = 16f, leave = 5.2f, home = 18.9f,
        fewest = 8, most = 20, trees = false, young = true, fishTime = 520f, nestTime = 70f, wheel = 110f, dive = 24f, apart = 5f,
        top = new Color(0.33f, 0.26f, 0.2f), under = new Color(0.94f, 0.93f, 0.9f),
    };

    public static readonly BirdKind Frigatebird = new()
    {
        name = "frigatebird", pirate = true, span = 2.2f, speed = 13f, range = 9000f, low = 60f, high = 170f, leave = 7f, home = 18.2f,
        fewest = 2, most = 6, trees = true, young = false, wheel = 220f, dive = 0f, apart = 30f,
        top = new Color(0.06f, 0.06f, 0.07f), under = new Color(0.09f, 0.08f, 0.09f),
    };

    public static readonly BirdKind Hawk = new()
    {
        name = "hawk", hunter = true, span = 1.5f, speed = 14f, range = 700f, low = 28f, high = 60f, leave = 6.2f, home = 18.4f,
        fewest = 1, most = 2, trees = true, young = false, wheel = 110f, dive = 0f, apart = 40f,
        top = new Color(0.3f, 0.22f, 0.15f), under = new Color(0.78f, 0.7f, 0.58f),
    };

    public static readonly BirdKind[] All = { Tern, Booby, Frigatebird, Hawk };
}
