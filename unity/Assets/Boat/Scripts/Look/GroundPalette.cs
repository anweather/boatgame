using UnityEngine;

// The ground's colours by island (B149): the home island's sand, grass and rock as the land's material has them,
// and the forest island's black volcanic sand, deep moss, fern, dark humus and dark wet basalt; how wet the ground
// is (glossy rock, darker earth under the trees, puddles in the hollows), how short and sparse the shell grass, and
// whether its cliffs show the joints of basalt columns; and under a forest's canopy a litter of fallen leaves (L14: the
// forest island's floor, where it was dark wet moss sending back about 4% of the light). A generated island's grass in
// its looks toned as its ground is (F42). The home island planted (#202) has litter only where a crown shades it (litterUnder).
public sealed class GroundPalette
{
    public readonly Color sand, grass, lush, dry, earth, rock, worn;
    public readonly Color litter;
    public readonly float wet, grassTall, grassCover, columns, litterShare, litterUnder;

    public GroundPalette(Color sand, Color grass, Color lush, Color dry, Color earth, Color rock, Color worn, float wet, float grassTall, float grassCover, float columns, Color litter = default, float litterShare = 0f, float litterUnder = 0f)
    {
        this.litter = litter;
        this.litterShare = litterShare;
        this.litterUnder = litterUnder;
        this.sand = sand;
        this.grass = grass;
        this.lush = lush;
        this.dry = dry;
        this.earth = earth;
        this.rock = rock;
        this.worn = worn;
        this.wet = wet;
        this.grassTall = grassTall;
        this.grassCover = grassCover;
        this.columns = columns;
    }

    public static readonly GroundPalette Home = new(
        new Color(0.78f, 0.71f, 0.54f), new Color(0.2f, 0.33f, 0.12f), new Color(0.09f, 0.22f, 0.07f), new Color(0.52f, 0.5f, 0.27f),
        new Color(0.43f, 0.34f, 0.23f), new Color(0.3f, 0.27f, 0.24f), new Color(0.47f, 0.39f, 0.29f), 0f, 1f, 1f, 0f);

    public static readonly GroundPalette Cay = new(
        new Color(0.78f, 0.71f, 0.54f), new Color(0.45f, 0.47f, 0.25f), new Color(0.3f, 0.38f, 0.17f), new Color(0.63f, 0.58f, 0.37f),
        new Color(0.6f, 0.52f, 0.38f), new Color(0.42f, 0.39f, 0.34f), new Color(0.62f, 0.54f, 0.4f), 0f, 0.75f, 0.6f, 0f);

    public static readonly Color ForestLitter = new(0.4f, 0.32f, 0.22f);

    public static readonly GroundPalette Forest = new(
        new Color(0.12f, 0.12f, 0.13f), new Color(0.15f, 0.25f, 0.07f), new Color(0.05f, 0.15f, 0.04f), new Color(0.2f, 0.29f, 0.09f),
        new Color(0.13f, 0.1f, 0.07f), new Color(0.13f, 0.13f, 0.13f), new Color(0.19f, 0.15f, 0.11f), 1f, 0.35f, 0.35f, 1f,
        ForestLitter, 1f);

    public static readonly GroundPalette HomePlanted = new(
        Home.sand, new Color(0.22f, 0.36f, 0.12f), new Color(0.1f, 0.24f, 0.07f), new Color(0.56f, 0.53f, 0.29f),
        new Color(0.36f, 0.28f, 0.19f), Home.rock, Home.worn, 0f, 1f, 1f, 0f,
        new Color(0.36f, 0.28f, 0.17f), 0.85f, 1f);

    public static GroundPalette For(IslandKind kind) => kind == IslandKind.Tall ? Forest : Home;

    public static GroundPalette Of(IMadeGround made) => new(
        made.Look(MadeLook.Beach), Toned(made, MadeLook.Low), Toned(made, MadeLook.Mid), Toned(made, MadeLook.High),
        Toned(made, MadeLook.Road), made.Look(MadeLook.Cliff), made.Look(MadeLook.Road), 0f, 1f, 1f, 0f);

    static Color Toned(IMadeGround made, MadeLook look) => MadeLooks.Toned(made.Look(look)).gamma;

    public static bool OwnColours(IslandKind kind) => For(kind) != Home;

    public static float Brightness(Color c) => 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;

    public static float Greenness(Color c) => c.g - Mathf.Max(c.r, c.b);
}
