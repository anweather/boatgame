using UnityEngine;

// Leaves with a drawn edge (#1709, -cut-leaves): a few flat pieces, each holding a spray of many leaves cut out of a sheet of pictures (Kit/SprayPaint), eight to a sheet. At the menu's low detail as the game starts every plant is as it was, and not a word of the cut shader is asked for. Here is the switch, which picture lies where on which sheet, which of them stand alone (a single leaf, drawn whole even when seen edge on: the last ones of each sheet), and how a corner says in its two numbers where on the sheet it lies (their fractions), how much of the sky reaches it and how loosely it hangs in the wind (their whole parts, in Steps); Look/Shaders/CutLeaf.shader reads them.
public enum LeafSpray { Flowers, FlowersGold, Fronds, Broad, BroadGold, BroadCoral, Taro, TaroTorn, Breadfruit, Candlenut, HillLeaf, CloudLeaf, GreatLeaf, FernFronds, Blades, FallenPetals, CaneLeaf, Needles, CrotonLeaf, SilverLeaf, Rosettes, GingerStalks, LongBlades, Moss, PalmFrond, PalmOld, Lily, OrchidSpray, Glory, SeaTuft, StormTwig, StrandedWeed }

public static class CutLeaves
{
    public const string Flag = "-cut-leaves";
    public const int Across = 4, Down = 2, Each = Across * Down, Tile = 512, Steps = 15;
    public const float Margin = 3f / Tile;
    public static readonly float[] Rows = { 0f, 0.5f, 1f }, HalfWide = { 0.3f, 0.5f, 0.36f };

    public const float TaroMiddle = 0.45f, TaroHeld = 0.74f;
    public static readonly (float across, float along, float lift)[] TaroCorners =
    {
        (0f, 0.02f, 0f), (0f, -0.32f, 0.02f), (0f, -0.73f, -0.2f), (0.43f, 0.24f, 0.13f), (0.43f, -0.16f, 0.2f), (0.2f, -0.6f, -0.02f), (-0.43f, 0.24f, 0.13f), (-0.43f, -0.16f, 0.2f), (-0.2f, -0.6f, -0.02f),
    };
    public static readonly int[] TaroFaces = { 0, 3, 4, 0, 4, 1, 1, 4, 5, 1, 5, 2, 0, 7, 6, 0, 1, 7, 1, 8, 7, 1, 2, 8 };
    public static readonly (float across, float along, float lift)[] TaroFar = { (-0.43f, 0.22f, 0.1f), (0.43f, 0.22f, 0.1f), (0.36f, -0.3f, 0.1f), (0f, -0.74f, -0.1f), (-0.36f, -0.3f, 0.1f) };
    public static readonly int[] TaroFarFaces = { 0, 1, 2, 0, 2, 4, 4, 2, 3 };

    public static bool On { get; set; } = CommandLine.Has(Flag);

    public static bool Chosen(bool asked, int detail) => asked && detail > 0;

    static readonly int[] AloneFrom = { 6, 5, 5, 0 };

    public static int Sheets => AloneFrom.Length;

    public static int SheetOf(LeafSpray spray) => (int)spray / Each;

    public static int AloneOn(int sheet) => AloneFrom[sheet];

    public static bool Alone(LeafSpray spray) => (int)spray % Each >= AloneFrom[SheetOf(spray)];

    public static Vector2 Corner(LeafSpray spray, float u, float v, float open, float loose)
    {
        int k = (int)spray % Each;
        float x = (k % Across + Mathf.Clamp(u, Margin, 1f - Margin)) / Across, y = (k / Across + Mathf.Clamp(v, Margin, 1f - Margin)) / Down;
        return new Vector2(x + Mathf.Round(Mathf.Clamp01(open) * Steps), y + Mathf.Round(Mathf.Clamp01(loose) * Steps));
    }

    public static Vector2 Stalk(float open, float loose) => Corner(LeafSpray.Taro, 0.975f, 0.5f, open, loose);
}
