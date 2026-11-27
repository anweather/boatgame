// What a patch is made of (D38, X11), in seconds and heat: the heat it catches at (a damp patch must first be held at it for dampHolds seconds, smoking, while the heat drives the damp off; a soaked one never catches), how long it burns, the heat it gives each neighbour a second while it burns, and how long sun and a fresh wind take to dry it a step (damp to dry, soaked to damp). The numbers are data (X19): the built-in rows here are the file's first numbers (patches.json, PatchRules), and Patches works them into whole numbers a step for each skin with the rules' paces and the thing's and skin's dials. Its numbers follow the 5e game's materials (docs/design/studies/5e-effects-engine.md) and the deck prototype (issue #79): plank burns about two minutes and gives little heat, so a fire is slow to start and takes the ship in about ten minutes (X20), thatch and canvas fast, a mast's timber long, tar hot; a hut's woven wall (X12) between plank and thatch.
public sealed class PatchMaterial : System.IEquatable<PatchMaterial>
{
    public const int HeatScale = 16, WeightOne = 16;

    public static readonly string[] Numbers = { "catchHeat", "burnSeconds", "heatOut", "dampHolds", "dampDries", "soakedDries" };

    public readonly string name;
    public readonly float catchHeat, burnSeconds, heatOut, dampHolds, dampDries, soakedDries;

    public PatchMaterial(string name, float catchHeat, float burnSeconds, float heatOut, float dampHolds, float dampDries, float soakedDries)
    {
        this.name = name;
        this.catchHeat = catchHeat;
        this.burnSeconds = burnSeconds;
        this.heatOut = heatOut;
        this.dampHolds = dampHolds;
        this.dampDries = dampDries;
        this.soakedDries = soakedDries;
    }

    public static readonly PatchMaterial Plank = new("plank", 100f, 120f, 3.6f, 5f, 600f, 1200f);
    public static readonly PatchMaterial MastTimber = new("mast timber", 140f, 480f, 5.5f, 10f, 900f, 1800f);
    public static readonly PatchMaterial Canvas = new("canvas", 50f, 32f, 10f, 3f, 120f, 300f);
    public static readonly PatchMaterial Thatch = new("thatch", 40f, 15f, 60f, 6f, 300f, 900f);
    public static readonly PatchMaterial TarredPlank = new("tarred plank", 75f, 180f, 10f, 4f, 600f, 1200f);
    public static readonly PatchMaterial Wattle = new("woven wall", 60f, 20f, 30f, 8f, 400f, 900f);

    public static readonly PatchMaterial Pitch = new("pitch", 30f, 240f, 10f, 0f, 600f, 1200f);

    public static readonly PatchMaterial[] All = { Plank, MastTimber, Canvas, Thatch, TarredPlank, Wattle, Pitch };

    public float this[string number] => number switch
    {
        "catchHeat" => catchHeat,
        "burnSeconds" => burnSeconds,
        "heatOut" => heatOut,
        "dampHolds" => dampHolds,
        "dampDries" => dampDries,
        "soakedDries" => soakedDries,
        _ => throw new System.FormatException($"a material has no number \"{number}\"; it has {string.Join(", ", Numbers)}"),
    };

    public PatchMaterial With(string number, float v)
    {
        _ = this[number];
        return new(name,
            number == "catchHeat" ? v : catchHeat,
            number == "burnSeconds" ? v : burnSeconds,
            number == "heatOut" ? v : heatOut,
            number == "dampHolds" ? v : dampHolds,
            number == "dampDries" ? v : dampDries,
            number == "soakedDries" ? v : soakedDries);
    }

    public bool Equals(PatchMaterial o) => o is not null && name == o.name && catchHeat == o.catchHeat && burnSeconds == o.burnSeconds && heatOut == o.heatOut && dampHolds == o.dampHolds && dampDries == o.dampDries && soakedDries == o.soakedDries;

    public override bool Equals(object o) => o is PatchMaterial m && Equals(m);

    public override int GetHashCode() => System.HashCode.Combine(name, catchHeat, burnSeconds, heatOut, dampHolds, dampDries, soakedDries);

    public override string ToString() => name;
}
