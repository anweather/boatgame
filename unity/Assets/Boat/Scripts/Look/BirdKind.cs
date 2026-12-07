using UnityEngine;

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
    public bool pirate, hunter;
    public float span, speed, range;
    public float low, high;
    public float leave, home;
    public int fewest, most;
    public bool trees;
    public bool young;
    public float fishHours, nestHours;
    public float wheel, dive, apart;
    public Color top, under;

    public static readonly BirdKind Tern = new()
    {
        name = "tern",
        span = 0.75f,
        speed = 11f,
        range = 2600f,
        low = 3f,
        high = 22f,
        leave = 5.6f,
        home = 18.3f,
        fewest = 26,
        most = 60,
        trees = true,
        young = true,
        fishHours = 3.5f,
        nestHours = 0.375f,
        wheel = 70f,
        dive = 14f,
        apart = 2.2f,
        top = new Color(0.93f, 0.94f, 0.95f),
        under = new Color(1f, 1f, 1f),
    };

    public static readonly BirdKind Booby = new()
    {
        name = "booby",
        span = 1.5f,
        speed = 15f,
        range = 5200f,
        low = 2f,
        high = 16f,
        leave = 5.2f,
        home = 18.4f,
        fewest = 8,
        most = 20,
        trees = false,
        young = true,
        fishHours = 4.3f,
        nestHours = 0.6f,
        wheel = 110f,
        dive = 24f,
        apart = 5f,
        top = new Color(0.33f, 0.26f, 0.2f),
        under = new Color(0.94f, 0.93f, 0.9f),
    };

    public static readonly BirdKind Frigatebird = new()
    {
        name = "frigatebird",
        pirate = true,
        span = 2.2f,
        speed = 13f,
        range = 9000f,
        low = 60f,
        high = 170f,
        leave = 7f,
        home = 18.2f,
        fewest = 2,
        most = 6,
        trees = true,
        young = false,
        wheel = 220f,
        dive = 0f,
        apart = 30f,
        top = new Color(0.06f, 0.06f, 0.07f),
        under = new Color(0.09f, 0.08f, 0.09f),
    };

    public static readonly BirdKind Hawk = new()
    {
        name = "hawk",
        hunter = true,
        span = 1.5f,
        speed = 14f,
        range = 700f,
        low = 28f,
        high = 60f,
        leave = 6.2f,
        home = 18.4f,
        fewest = 1,
        most = 2,
        trees = true,
        young = false,
        wheel = 110f,
        dive = 0f,
        apart = 40f,
        top = new Color(0.3f, 0.22f, 0.15f),
        under = new Color(0.78f, 0.7f, 0.58f),
    };

    public static readonly BirdKind[] All = { Tern, Booby, Frigatebird, Hawk };
}
