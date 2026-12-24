using UnityEngine;

// A sleeping hill as an island of the island maker's (brief 407): its ground (SleepingHill) in an island's shape, its own looks, dark turf and scrub, heath on the back, pale old limestone where a bed stands out. What grows and lives on it is the downs'.
public sealed class SleepingHillIsle
{
    public const float Edge = 24f, StepGreat = 6f, StepMiddle = 5f, StepSmall = 4f;

    public static readonly Biome Biome = new()
    {
        id = "downs", rock = BiomeRock.Beds, name = "Sleeping hill", warmth = 0.55f, wetness = 0.7f, strangeness = 0.1f,
        beach = Look("grey shingle", 0.62f, 0.6f, 0.54f), low = Look("dark turf", 0.26f, 0.33f, 0.15f), mid = Look("thin turf", 0.33f, 0.36f, 0.18f), high = Look("heath", 0.36f, 0.27f, 0.24f), cliff = Look("old limestone", 0.6f, 0.59f, 0.55f), lake = Look("brown tarn", 0.12f, 0.17f, 0.17f), road = Look("pale track", 0.58f, 0.55f, 0.47f),
        growth = new[] { "heather", "hawthorn", "bog cotton" }, roams = new[] { "hare", "bat" }, fish = new[] { "bass", "mackerel" }, goods = new[] { "flax" }, signs = new[] { "swallows that go into the ground", "a cold breath from a crack on a hot day", "a brook that begins at the beach" },
        oddity = "no brook above its foot: what the rain leaves on top sinks into holes and comes out by the sea",
    };

    public readonly SleepingHill hill;
    public readonly IslandShape shape;
    public readonly float half, step;

    static GroundLook Look(string name, float r, float g, float b) => new(name, new Color(r, g, b, 1f));

    public SleepingHillIsle(SleepingHill hill)
    {
        this.hill = hill;
        half = HalfOf(hill);
        step = StepOf(hill.size);
        shape = new IslandShape(Recipe(hill));
        var most = Vector2.one * (half - Edge);
        shape.site = new SiteGround((x, z) => hill.Height(new Vector2(x, z)), -most, most, 0f, Edge * 0.5f, Vector2.zero, 0f)
        {
            inland = (x, z) => hill.Inland(new Vector2(x, z)),
            wet = (x, z) => hill.InLake(new Vector2(x, z)) || hill.SpringOff(new Vector2(x, z)) < 0f && hill.Height(new Vector2(x, z)) > 0f,
        };
    }

    public static float HalfOf(SleepingHill hill) => Mathf.Ceil(hill.reach / 24f) * 24f;

    public static float StepOf(HillSize size) => size == HillSize.Great ? StepGreat : size == HillSize.Middle ? StepMiddle : StepSmall;

    static IslandRecipe Recipe(SleepingHill hill)
    {
        var r = IslandRecipe.Of(Biome, hill.seed, IslandScale.Large);
        r.form = Landform.Dome;
        r.radius = hill.halfWide;
        r.stretch = 1f;
        r.rough = 0f;
        r.peak = hill.peak;
        r.beaches = 1;
        r.beachBearing = 0f;
        r.beachArc = 360f;
        r.cliffs = 0f;
        r.reef = ReefKind.None;
        r.deep = -SleepingHill.SeaBed;
        return r;
    }
}
